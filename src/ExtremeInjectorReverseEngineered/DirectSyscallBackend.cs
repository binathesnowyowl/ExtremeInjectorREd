#if MODDED
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

internal sealed class DirectSyscallBackend : Interface4
{
	// ── Win32 / NT structures ──────────────────────────────────────

	[StructLayout(LayoutKind.Sequential)]
	private struct OBJECT_ATTRIBUTES
	{
		public uint Length;
		public IntPtr RootDirectory;
		public IntPtr ObjectName;
		public uint Attributes;
		public IntPtr SecurityDescriptor;
		public IntPtr SecurityQualityOfService;
	}

	[StructLayout(LayoutKind.Sequential)]
	private struct CLIENT_ID
	{
		public IntPtr UniqueProcess;
		public IntPtr UniqueThread;
	}

	// ── Syscall delegate types (Win64 calling convention) ──────────

	[UnmanagedFunctionPointer(CallingConvention.Winapi)]
	private delegate uint NtOpenProcessD(out IntPtr h, uint access, ref OBJECT_ATTRIBUTES oa, ref CLIENT_ID cid);

	[UnmanagedFunctionPointer(CallingConvention.Winapi)]
	private delegate uint NtReadVirtualMemoryD(IntPtr h, IntPtr baseAddr, IntPtr buffer, UIntPtr size, out UIntPtr done);

	[UnmanagedFunctionPointer(CallingConvention.Winapi)]
	private delegate uint NtWriteVirtualMemoryD(IntPtr h, IntPtr baseAddr, IntPtr buffer, UIntPtr size, out UIntPtr done);

	[UnmanagedFunctionPointer(CallingConvention.Winapi)]
	private delegate uint NtProtectVirtualMemoryD(IntPtr h, ref IntPtr baseAddr, ref UIntPtr regionSize, uint newProt, out uint oldProt);

	[UnmanagedFunctionPointer(CallingConvention.Winapi)]
	private delegate uint NtAllocateVirtualMemoryD(IntPtr h, ref IntPtr baseAddr, UIntPtr zeroBits, ref UIntPtr regionSize, uint allocType, uint prot);

	[UnmanagedFunctionPointer(CallingConvention.Winapi)]
	private delegate uint NtFreeVirtualMemoryD(IntPtr h, ref IntPtr baseAddr, ref UIntPtr regionSize, uint freeType);

	[UnmanagedFunctionPointer(CallingConvention.Winapi)]
	private delegate uint NtCloseD(IntPtr h);

	// ── Local kernel helpers (bootstrap, NOT remote ops) ───────────

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern IntPtr GetModuleHandle(string name);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern IntPtr VirtualAlloc(IntPtr addr, UIntPtr size, uint allocType, uint prot);

	// ── Constants ──────────────────────────────────────────────────

	private const uint STATUS_SUCCESS = 0;
	private const uint MEM_COMMIT = 0x1000;
	private const uint MEM_RESERVE = 0x2000;
	private const uint PAGE_EXECUTE_READWRITE = 0x40;
	private const uint OBJ_CASE_INSENSITIVE = 0x40;
	private const uint PROCESS_ALL_ACCESS = 0x1F0FFF;

	// x64 syscall stub:  mov r10, rcx  ;  mov eax, SSN  ;  syscall  ;  ret
	//   4C 8B D1          B8 XX XX 00 00   0F 05          C3

	// ── Lazy singleton (SSNs do not change within a boot session) ──

	private static readonly Lazy<DirectSyscallBackend> _instance =
		new Lazy<DirectSyscallBackend>(CreateInstance, true);

	internal static DirectSyscallBackend Instance => _instance.Value;

	private static DirectSyscallBackend CreateInstance()
	{
		return new DirectSyscallBackend();
	}

	// ── Resolved syscall delegates ─────────────────────────────────

	private readonly NtOpenProcessD _ntOpenProcess;
	private readonly NtReadVirtualMemoryD _ntRead;
	private readonly NtWriteVirtualMemoryD _ntWrite;
	private readonly NtProtectVirtualMemoryD _ntProtect;
	private readonly NtAllocateVirtualMemoryD _ntAlloc;
	private readonly NtFreeVirtualMemoryD _ntFree;
	private readonly NtCloseD _ntClose;
	private readonly IntPtr _stubPage;
	private int _stubOffset;

	private DirectSyscallBackend()
	{
		if (!Environment.Is64BitProcess)
		{
			throw new InvalidOperationException("DirectSyscallBackend requires a 64-bit process.");
		}

		Dictionary<string, ushort> ssns = ResolveSyscallTable();

		_stubPage = VirtualAlloc(IntPtr.Zero, (UIntPtr)4096, MEM_COMMIT | MEM_RESERVE, PAGE_EXECUTE_READWRITE);
		if (_stubPage == IntPtr.Zero)
		{
			throw new InvalidOperationException("Could not allocate the syscall stub page.");
		}

		_ntOpenProcess = CreateDelegate<NtOpenProcessD>(ssns, "NtOpenProcess");
		_ntRead = CreateDelegate<NtReadVirtualMemoryD>(ssns, "NtReadVirtualMemory");
		_ntWrite = CreateDelegate<NtWriteVirtualMemoryD>(ssns, "NtWriteVirtualMemory");
		_ntProtect = CreateDelegate<NtProtectVirtualMemoryD>(ssns, "NtProtectVirtualMemory");
		_ntAlloc = CreateDelegate<NtAllocateVirtualMemoryD>(ssns, "NtAllocateVirtualMemory");
		_ntFree = CreateDelegate<NtFreeVirtualMemoryD>(ssns, "NtFreeVirtualMemory");
		_ntClose = CreateDelegate<NtCloseD>(ssns, "NtClose");
	}

	// ── Stub emission ──────────────────────────────────────────────

	private T CreateDelegate<T>(Dictionary<string, ushort> ssns, string name) where T : class
	{
		if (!ssns.TryGetValue(name, out ushort ssn))
		{
			throw new InvalidOperationException("Could not resolve the System Service Number for " + name + ".");
		}
		IntPtr stub = EmitStub(ssn);
		return (T)(object)Marshal.GetDelegateForFunctionPointer(stub, typeof(T));
	}

	private unsafe IntPtr EmitStub(ushort ssn)
	{
		IntPtr addr = (IntPtr)((byte*)_stubPage + _stubOffset);
		_stubOffset += 16; // 16-byte alignment; 11 bytes used, 5 padding

		byte* p = (byte*)addr;
		p[0] = 0x4C; // \  mov r10, rcx
		p[1] = 0x8B; //  \
		p[2] = 0xD1; // /
		p[3] = 0xB8; // mov eax, imm32
		*(uint*)(p + 4) = (uint)ssn;
		p[8] = 0x0F; // \  syscall
		p[9] = 0x05; // /
		p[10] = 0xC3; // ret
		return addr;
	}

	// ── SSN resolution (HellsGate + HalosGate fallback) ────────────

	private unsafe static Dictionary<string, ushort> ResolveSyscallTable()
	{
		IntPtr ntdll = GetModuleHandle("ntdll.dll");
		byte* basePtr = (byte*)ntdll;

		int e_lfanew = *(int*)(basePtr + 0x3C);
		byte* peHdr = basePtr + e_lfanew;

		byte* optHdr = peHdr + 24;
		uint exportRva = *(uint*)(optHdr + 112);
		byte* exportDir = basePtr + exportRva;

		uint numberOfNames = *(uint*)(exportDir + 0x18);
		uint* namesRva = (uint*)(basePtr + *(uint*)(exportDir + 0x20));
		ushort* ordinals = (ushort*)(basePtr + *(uint*)(exportDir + 0x24));
		uint* functionsRva = (uint*)(basePtr + *(uint*)(exportDir + 0x1C));

		List<SyscallEntry> entries = new List<SyscallEntry>();
		for (uint i = 0; i < numberOfNames; i++)
		{
			string name = Marshal.PtrToStringAnsi((IntPtr)(basePtr + namesRva[i]));
			if (name == null || !name.StartsWith("Nt", StringComparison.Ordinal))
			{
				continue;
			}

			ushort ord = ordinals[i];
			byte* fn = basePtr + functionsRva[ord];

			bool unhooked = fn[0] == 0x4C && fn[1] == 0x8B && fn[2] == 0xD1 && fn[3] == 0xB8;
			ushort ssn = unhooked ? *(ushort*)(fn + 4) : (ushort)0;
			entries.Add(new SyscallEntry { Name = name, Ssn = ssn, Unhooked = unhooked });
		}

		// Export name pointers are sorted alphabetically by the PE format,
		// and the kernel assigns sequential SSNs in that same order.  Sort
		// defensively in case a future linker changes the on-disk order.
		entries.Sort((a, b) => string.CompareOrdinal(a.Name, b.Name));

		Dictionary<string, ushort> result = new Dictionary<string, ushort>(StringComparer.Ordinal);

		foreach (SyscallEntry entry in entries)
		{
			if (entry.Unhooked)
			{
				result[entry.Name] = entry.Ssn;
			}
		}

		for (int i = 0; i < entries.Count; i++)
		{
			if (entries[i].Unhooked)
			{
				continue;
			}

			ushort? resolved = null;
			for (int j = i - 1; j >= 0; j--)
			{
				if (entries[j].Unhooked)
				{
					resolved = (ushort)(entries[j].Ssn + (i - j));
					break;
				}
			}
			if (!resolved.HasValue)
			{
				for (int j = i + 1; j < entries.Count; j++)
				{
					if (entries[j].Unhooked)
					{
						resolved = (ushort)(entries[j].Ssn - (j - i));
						break;
					}
				}
			}
			if (resolved.HasValue)
			{
				result[entries[i].Name] = resolved.Value;
			}
		}

		return result;
	}

	private struct SyscallEntry
	{
		public string Name;
		public ushort Ssn;
		public bool Unhooked;
	}

	// ════════════════════════════════════════════════════════════════
	//  Interface4 implementation
	// ════════════════════════════════════════════════════════════════

	public IntPtr imethod_0(IntPtr existingHandle, int pid)
	{
		OBJECT_ATTRIBUTES oa = new OBJECT_ATTRIBUTES
		{
			Length = (uint)Marshal.SizeOf(typeof(OBJECT_ATTRIBUTES)),
			Attributes = OBJ_CASE_INSENSITIVE
		};
		CLIENT_ID cid = new CLIENT_ID { UniqueProcess = (IntPtr)pid };
		uint status = _ntOpenProcess(out IntPtr handle, PROCESS_ALL_ACCESS, ref oa, ref cid);
		return status == STATUS_SUCCESS ? handle : IntPtr.Zero;
	}

	public void imethod_1(IntPtr hProcess, IntPtr remoteBase, IntPtr localBuffer, UIntPtr size, out UIntPtr done)
	{
		uint status = _ntRead(hProcess, remoteBase, localBuffer, size, out done);
		if (status != STATUS_SUCCESS)
		{
			throw new AccessViolationException("NtReadVirtualMemory failed: 0x" + status.ToString("X8"));
		}
	}

	public bool imethod_2(IntPtr hProcess, IntPtr localBuffer, IntPtr remoteBase, UIntPtr size)
	{
		// Interface4 signature is (hProcess, buffer, baseAddress, size).
		// NtWriteVirtualMemory wants (ProcessHandle, BaseAddress, Buffer, size).
		uint status = _ntWrite(hProcess, remoteBase, localBuffer, size, out _);
		return status == STATUS_SUCCESS;
	}

	public bool imethod_3(IntPtr hProcess, IntPtr address, long size, Class124.Enum34 newProt, out Class124.Enum34 oldProt)
	{
		IntPtr baseAddr = address;
		UIntPtr regionSize = (UIntPtr)(ulong)size;
		uint status = _ntProtect(hProcess, ref baseAddr, ref regionSize, (uint)newProt, out uint oldP);
		oldProt = (Class124.Enum34)oldP;
		return status == STATUS_SUCCESS;
	}

	public IntPtr imethod_4(IntPtr hProcess, IntPtr address, long size, Class124.Enum34 prot)
	{
		IntPtr baseAddr = address;
		UIntPtr regionSize = (UIntPtr)(ulong)size;
		uint status = _ntAlloc(hProcess, ref baseAddr, UIntPtr.Zero, ref regionSize, MEM_COMMIT | MEM_RESERVE, (uint)prot);
		return status == STATUS_SUCCESS ? baseAddr : IntPtr.Zero;
	}

	public bool imethod_5(IntPtr hProcess, IntPtr address, long size, Class124.Enum28 freeType)
	{
		IntPtr baseAddr = address;
		UIntPtr regionSize = (UIntPtr)(ulong)size;
		uint status = _ntFree(hProcess, ref baseAddr, ref regionSize, (uint)freeType);
		return status == STATUS_SUCCESS;
	}

	public void imethod_6(IntPtr handle)
	{
		_ntClose(handle);
	}
}
#endif
