#if MODDED
using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

internal sealed class Class187 : Class85
{
	public Class187(TargetProcess gclass2_1)
		: base(gclass2_1)
	{
	}

	protected override void ________________________________________()
	{
		if (method_2() == IntPtr.Zero && method_0() != -1)
		{
			method_3(Class171.OpenProcess(Class124.Enum32.flag_2 | Class124.Enum32.flag_3 | Class124.Enum32.flag_4 | Class124.Enum32.flag_5 | Class124.Enum32.flag_9, bool_0: false, method_0()));
		}
	}

	public override IntPtr vmethod_7(string string_0)
	{
		InjectionDebugger.Section("Class187.vmethod_7 — APC Injection");
		InjectionDebugger.Detail("APC: requested DLL path", string_0);
		if (!smethod_7(string_0))
		{
			string_0 = smethod_8(string_0);
		}
		if (!smethod_9(string_0))
		{
			InjectionDebugger.Line("!! APC: the specified file for injection could not be found.");
			throw smethod_11(smethod_10("Unable to find the specified file for injection. (", string_0, ")"));
		}
		InjectionDebugger.Detail("APC: resolved absolute path", string_0);
		if (!method_8(method_19().method_0()))
		{
			InjectionDebugger.Line("!! APC: unable to open the target process handle.");
			throw smethod_12("Unable to open the specified process for injection.");
		}
		InjectionDebugger.Line("APC: process handle acquired.");

		IntPtr ldrLoadDll = Class171.smethod_221(
			Class171.EnumerateProcessModules(method_19())["ntdll.dll"] ?? throw smethod_11("Unable to find ntdll.dll in the specified process."),
			"LdrLoadDll",
			bool_0: false);
		if (ldrLoadDll == IntPtr.Zero)
		{
			throw smethod_13("Unable to find the LdrLoadDll function inside the specified process.");
		}
		InjectionDebugger.Line("APC: resolved remote LdrLoadDll export.");
		InjectionDebugger.Detail("APC: LdrLoadDll address", ldrLoadDll);

		int statusOffset;
		int moduleOffset;
		IntPtr stubBase = BuildLoadStub(ldrLoadDll, string_0, out statusOffset, out moduleOffset);
		InjectionDebugger.Detail("APC: built load stub base", stubBase);
		InjectionDebugger.Detail("APC: status slot offset", statusOffset);
		InjectionDebugger.Detail("APC: module handle slot offset", moduleOffset);

		try
		{
			int threadId = Class171.PickApcCandidateThread(method_19());
			if (threadId == 0)
			{
				throw smethod_15("There are no threads in the target process that can receive an APC.");
			}
			InjectionDebugger.Detail("APC: candidate thread id", threadId);

			// THREAD_SET_INFORMATION (0x20) for NtTestAlert,
			// THREAD_SET_CONTEXT  (0x10) for NtQueueApcThread.
			IntPtr threadHandle = Class171.OpenThread(
				Class124.Enum31.flag_4 | Class124.Enum31.flag_3,
				bool_0: false,
				threadId);
			if (threadHandle == IntPtr.Zero)
			{
				throw smethod_13("Unable to open a thread in the target process for APC scheduling.");
			}
			InjectionDebugger.Detail("APC: opened thread handle", threadHandle);

			try
			{
				Class171.NtTestAlert(threadHandle);
				InjectionDebugger.Line("APC: NtTestAlert issued — forcing the thread into an alertable state.");

				// Queue the load stub as the APC routine.  The stub ignores
				// its APC parameters (it is a self-contained LdrLoadDll
				// caller) so passing zeros is fine.
				uint queueStatus = Class171.NtQueueApcThread(threadHandle, stubBase, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero);
				InjectionDebugger.Detail("APC: NtQueueApcThread NTSTATUS", "0x" + queueStatus.ToString("X8"));
				if (queueStatus != 0)
				{
					throw smethod_14("Unable to queue the APC on the target thread.");
				}
				InjectionDebugger.Line("APC: load stub queued. Waiting (up to 5s) for the thread to process it...");

				if (!WaitForCompletion(method_19(), stubBase, statusOffset))
				{
					InjectionDebugger.Line("!! APC: the target thread did not service the APC within the timeout.");
					throw smethod_15("The target thread did not process the APC within the timeout. It may never enter an alertable wait.");
				}

				uint status = method_11<uint>(stubBase.smethod_8(statusOffset));
				InjectionDebugger.Detail("APC: LdrLoadDll returned NTSTATUS", "0x" + status.ToString("X8"));
				if (status != 0)
				{
					throw new Exception("LdrLoadDll failed to load the specified DLL. (NT Status: 0x" + status.ToString("X8") + ")", Class171.smethod_209(status, (Class84)this));
				}

				IntPtr moduleBase = Class171.smethod_419(method_19())
					? (IntPtr)method_11<uint>(stubBase.smethod_8(moduleOffset))
					: method_11<IntPtr>(stubBase.smethod_8(moduleOffset));
				InjectionDebugger.Detail("APC: loaded module base address", moduleBase);
				return moduleBase;
			}
			finally
			{
				Class171.smethod_108((Class83)this, threadHandle);
			}
		}
		finally
		{
			vmethod_6(stubBase);
		}
	}

	private bool WaitForCompletion(TargetProcess target, IntPtr stubBase, int statusOffset)
	{
		IntPtr slot = stubBase.smethod_8(statusOffset);
		long deadline = DateTime.UtcNow.Ticks + 50000000L; // 5 seconds
		while (DateTime.UtcNow.Ticks < deadline)
		{
			if (Class171.smethod_297(target))
			{
				return false;
			}
			if (method_11<uint>(slot) != 0)
			{
				return true;
			}
			System.Threading.Thread.Sleep(25);
		}
		return false;
	}

	private IntPtr BuildLoadStub(IntPtr ldrLoadDll, string path, out int statusOffset, out int moduleOffset)
	{
		IntPtr page = Class171.smethod_174((Class82)this, 4096L, Class124.Enum34.flag_2);
		if (page == IntPtr.Zero)
		{
			throw smethod_14("Unable to allocate memory for the APC load stub.");
		}

		Class53 asm = new Class53();
		Class47 builder = new Class47(asm, method_19());
		builder.method_1(bool_3: true);

		Class58 strArg = Class171.smethod_48(asm);
		Class58 handleArg = Class171.smethod_48(asm);
		Class58 statusSlot = Class171.smethod_48(asm);

		Class171.smethod_15(builder);
		Class171.smethod_54(builder, new Class57(ldrLoadDll), CallingConvention.StdCall, new object[4]
		{
			IntPtr.Zero,
			IntPtr.Zero,
			Class171.smethod_84(builder, strArg),
			Class171.smethod_84(builder, handleArg)
		});

		if (Class171.smethod_419(method_19()))
		{
			asm.struct18_0.uint_2 |= 8u;
		}

		Class171.smethod_75(asm, Class171.smethod_125(statusSlot, 0L), Class49.class63_37);
		Class171.smethod_222(builder, -1);
		Class171.smethod_223(builder);

		Class171.smethod_36(asm, handleArg);
		moduleOffset = Class171.smethod_247(asm);

		Class171.smethod_331(builder);
		Class171.smethod_223(builder);
		Class171.smethod_36(asm, statusSlot);
		statusOffset = Class171.smethod_247(asm);

		Class171.smethod_431(asm, 0u);
		Class171.smethod_223(builder);

		IntPtr stringBase = page.smethod_8(Class171.smethod_247(asm));
		byte[] raw = Encoding.Unicode.GetBytes(path + "\u0000");
		Class171.smethod_315(asm, raw);

		Class171.smethod_223(builder);
		Class171.smethod_36(asm, strArg);
		Class171.smethod_52(asm, (ushort)(raw.Length - 2));
		Class171.smethod_52(asm, (ushort)raw.Length);
		Class171.smethod_223(builder);
		Class171.smethod_281(builder, stringBase);

		if (Class171.smethod_435(page, asm, (Class84)this) == IntPtr.Zero)
		{
			vmethod_6(page);
			throw smethod_19("Unable to generate code for the APC load stub.");
		}
		return page;
	}

	static bool smethod_7(string s) { return Path.IsPathRooted(s); }
	static string smethod_8(string s) { return Path.GetFullPath(s); }
	static bool smethod_9(string s) { return File.Exists(s); }
	static string smethod_10(string a, string b, string c) { return a + b + c; }
	static FileNotFoundException smethod_11(string s) { return new FileNotFoundException(s); }
	static UnauthorizedAccessException smethod_12(string s) { return new UnauthorizedAccessException(s); }
	static MissingMethodException smethod_13(string s) { return new MissingMethodException(s); }
	static AccessViolationException smethod_14(string s) { return new AccessViolationException(s); }
	static Exception smethod_15(string s) { return new Exception(s); }
	static InvalidOperationException smethod_19(string s) { return new InvalidOperationException(s); }
}
#endif
