using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Text;
using System.Threading;

internal sealed class Class90 : Class85
{
	public Class90(TargetProcess gclass2_1)
		: base(gclass2_1)
	{
	}

	protected override void ________________________________________()
	{
		if (method_2() == IntPtr.Zero && method_0() != -1)
		{
			method_3(Class171.OpenProcess(Class124.Enum32.flag_3 | Class124.Enum32.flag_4 | Class124.Enum32.flag_5, bool_0: false, method_0()));
		}
	}

	public override IntPtr vmethod_7(string string_0)
	{
		InjectionDebugger.Section("Class90.vmethod_7 — Thread Hijacking (SetThreadContext + resume)");
		InjectionDebugger.Detail("DLL path", string_0);
		if (Class127.bool_0 && !Class127.bool_1)
		{
			throw smethod_7("Thread hijack is not supported on 64-bit versions of XP.");
		}
		if (!smethod_8(string_0))
		{
			string_0 = smethod_9(string_0);
		}
		if (smethod_10(string_0))
		{
			if (method_8(method_19().method_0()))
			{
				ProcessModuleInfo gclass1_ = Class171.EnumerateProcessModules(method_19())["kernel32.dll"] ?? throw smethod_12("Unable to find kernel32.dll in the specified process.");
				IntPtr intPtr = Class171.smethod_221(gclass1_, "LoadLibraryW", bool_0: false);
				if (intPtr == IntPtr.Zero)
				{
					throw smethod_14("Unable to find the LoadLibraryW function inside the specified process.");
				}
				IntPtr intPtr2 = Class171.smethod_221(gclass1_, "GetLastError", bool_0: false);
				if (intPtr2 == IntPtr.Zero)
				{
					throw smethod_14("Unable to find the GetLastError function inside the specified process.");
				}
				InjectionDebugger.Detail("LoadLibraryW address", intPtr);
				InjectionDebugger.Detail("GetLastError address", intPtr2);
				List<ProcessThreadInfo> list = Class171.EnumerateProcessThreads(method_19());
				if (list.Count == 0)
				{
					throw smethod_15("There are no valid threads to hijack.");
				}
				ProcessThreadInfo @class = list[0];
				InjectionDebugger.Detail("Thread to hijack (tid)", @class.GetThreadId());
				Class124.Enum31 @enum = Class124.Enum31.flag_1 | Class124.Enum31.flag_2 | Class124.Enum31.flag_3;
				if (Class127.bool_0 && Class171.smethod_419(method_19()))
				{
					@enum |= Class124.Enum31.flag_5;
				}
				IntPtr intPtr3 = Class171.OpenThread(@enum, bool_0: false, @class.GetThreadId());
				if (intPtr3 == IntPtr.Zero)
				{
					throw smethod_13("Unable to open the main thread of the specified process.");
				}
				InjectionDebugger.Detail("Opened thread handle", intPtr3);
				if (Class171.SuspendThread(intPtr3) != -1)
				{
					InjectionDebugger.Line("Thread suspended — capturing context and writing the LoadLibraryW trampoline.");
					byte[] byte_ = smethod_18(smethod_16(), smethod_17(string_0, "\u0000"));
					int int_;
					int int_2;
					int int_3;
					IntPtr intptr_ = ((!Class171.smethod_419(method_19())) ? method_25(intPtr3, intPtr, intPtr2, byte_, out int_, out int_2, out int_3) : method_24(intPtr3, intPtr, intPtr2, byte_, out int_, out int_2, out int_3));
					InjectionDebugger.Detail("Trampoline base", intptr_);
					if (Class171.ResumeThread(intPtr3) == -1)
					{
						Class171.smethod_108((Class83)this, intPtr3);
						throw smethod_13("Unable to resume the main thread of the specified process, it may be in a corrupt/broken state now.");
					}
					InjectionDebugger.Line("Thread resumed — waiting for the hijacked LoadLibraryW call to complete...");
					bool flag;
					while (!(flag = Class171.smethod_297(method_19())) && method_11<uint>(intptr_.smethod_8(int_)) == 0)
					{
						smethod_19(100);
					}
					if (flag)
					{
						throw smethod_20("The target process exited before injection could complete.");
					}
					int num = method_11<int>(intptr_.smethod_8(int_3));
					InjectionDebugger.Detail("GetLastError from hijacked call", num);
					if (num != 0)
					{
						vmethod_6(intptr_);
						Class171.smethod_108((Class83)this, intPtr3);
						throw smethod_22("LoadLibrary returned NULL in the target process.", (Exception)smethod_21(num));
					}
					IntPtr result = (Class171.smethod_419(method_19()) ? ((IntPtr)method_11<uint>(intptr_.smethod_8(int_2))) : method_11<IntPtr>(intptr_.smethod_8(int_2)));
					InjectionDebugger.Detail("Loaded module base address", result);
					vmethod_6(intptr_);
					Class171.smethod_108((Class83)this, intPtr3);
					return result;
				}
				Class171.smethod_108((Class83)this, intPtr3);
				throw smethod_13("Unable to suspend the main thread of the specified process.");
			}
			throw smethod_13("Unable to open the specified process for injection.");
		}
		throw smethod_12(smethod_11("Unable to find the specified file for injection. (", string_0, ")"));
	}

	private IntPtr method_24(IntPtr intptr_1, IntPtr intptr_2, IntPtr intptr_3, byte[] byte_0, out int int_1, out int int_2, out int int_3)
	{
		int_3 = 0;
		Class124.Struct53 @struct = default(Class124.Struct53);
		@struct.enum21_0 = Class124.Enum21.flag_2;
		Class124.Struct53 struct53_ = @struct;
		if (!(Class127.bool_0 ? Class171.Wow64GetThreadContext(intptr_1, ref struct53_) : Class171.GetThreadContext(intptr_1, ref struct53_)))
		{
			Class171.ResumeThread(intptr_1);
			Class171.smethod_108((Class83)this, intptr_1);
			throw smethod_13("Unable to obtain the context of the main thread.");
		}
		if (struct53_.uint_18 != 51)
		{
			IntPtr intPtr = Class171.smethod_141(this, intptr_2, intptr_3, byte_0, ref struct53_, out int_1, out int_2, ref int_3);
			if (intPtr == IntPtr.Zero)
			{
				vmethod_6(intPtr);
				Class171.ResumeThread(intptr_1);
				Class171.smethod_108((Class83)this, intptr_1);
				throw smethod_15("Unable to allocate memory in the target process or code generation failed.");
			}
			struct53_.uint_17 = (uint)(int)intPtr;
			if (!(Class127.bool_0 ? Class171.Wow64SetThreadContext(intptr_1, ref struct53_) : Class171.SetThreadContext_1(intptr_1, ref struct53_)))
			{
				vmethod_6(intPtr);
				Class171.ResumeThread(intptr_1);
				Class171.smethod_108((Class83)this, intptr_1);
				throw smethod_13("Unable to set the context of the main thread.");
			}
			return intPtr;
		}
		Class171.ResumeThread(intptr_1);
		smethod_19(1);
		Class171.SuspendThread(intptr_1);
		return method_24(intptr_1, intptr_2, intptr_3, byte_0, out int_1, out int_2, out int_3);
	}

	private IntPtr method_25(IntPtr intptr_1, IntPtr intptr_2, IntPtr intptr_3, byte[] byte_0, out int int_1, out int int_2, out int int_3)
	{
		int_3 = 0;
		Class124.Struct54 @struct = default(Class124.Struct54);
		@struct.enum22_0 = Class124.Enum22.flag_1;
		Class124.Struct54 struct54_ = @struct;
		if (!Class171.smethod_387(ref struct54_, intptr_1))
		{
			Class171.ResumeThread(intptr_1);
			Class171.smethod_108((Class83)this, intptr_1);
			throw smethod_13("Unable to obtain the context of the main thread.");
		}
		IntPtr intPtr = Class171.smethod_177(this, intptr_2, intptr_3, byte_0, ref struct54_, out int_1, out int_2, ref int_3);
		if (!(intPtr == IntPtr.Zero))
		{
			struct54_.ulong_28 = (ulong)(long)intPtr;
			if (!Class171.smethod_368(ref struct54_, intptr_1))
			{
				vmethod_6(intPtr);
				Class171.ResumeThread(intptr_1);
				Class171.smethod_108((Class83)this, intptr_1);
				throw smethod_13("Unable to set the context of the main thread.");
			}
			return intPtr;
		}
		vmethod_6(intPtr);
		Class171.ResumeThread(intptr_1);
		Class171.smethod_108((Class83)this, intptr_1);
		throw smethod_15("Unable to allocate memory in the target process or code generation failed.");
	}

	static PlatformNotSupportedException smethod_7(string string_0)
	{
		return new PlatformNotSupportedException(string_0);
	}

	static bool smethod_8(string string_0)
	{
		return Path.IsPathRooted(string_0);
	}

	static string smethod_9(string string_0)
	{
		return Path.GetFullPath(string_0);
	}

	static bool smethod_10(string string_0)
	{
		return File.Exists(string_0);
	}

	static string smethod_11(string string_0, string string_1, string string_2)
	{
		return string_0 + string_1 + string_2;
	}

	static FileNotFoundException smethod_12(string string_0)
	{
		return new FileNotFoundException(string_0);
	}

	static UnauthorizedAccessException smethod_13(string string_0)
	{
		return new UnauthorizedAccessException(string_0);
	}

	static MissingMethodException smethod_14(string string_0)
	{
		return new MissingMethodException(string_0);
	}

	static InvalidOperationException smethod_15(string string_0)
	{
		return new InvalidOperationException(string_0);
	}

	static Encoding smethod_16()
	{
		return Encoding.Unicode;
	}

	static string smethod_17(string string_0, string string_1)
	{
		return string_0 + string_1;
	}

	static byte[] smethod_18(Encoding encoding_0, string string_0)
	{
		return encoding_0.GetBytes(string_0);
	}

	static void smethod_19(int int_1)
	{
		Thread.Sleep(int_1);
	}

	static Exception smethod_20(string string_0)
	{
		return new Exception(string_0);
	}

	static Win32Exception smethod_21(int int_1)
	{
		return new Win32Exception(int_1);
	}

	static Exception smethod_22(string string_0, Exception exception_0)
	{
		return new Exception(string_0, exception_0);
	}
}
