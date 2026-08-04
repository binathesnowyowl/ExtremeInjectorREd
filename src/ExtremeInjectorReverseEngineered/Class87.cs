using System;
using System.IO;
using System.Text;

internal sealed class Class87 : Class85
{
	public Class87(TargetProcess gclass2_1)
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
		InjectionDebugger.Section("Class87.vmethod_7 — Standard Injection (LoadLibraryW + CreateRemoteThread)");
		InjectionDebugger.Detail("DLL path", string_0);
		if (!method_8(method_19().method_0()))
		{
			throw smethod_7("Unable to open the specified process for injection.");
		}
		IntPtr intPtr = Class171.smethod_221(Class171.EnumerateProcessModules(method_19())["kernel32.dll"] ?? throw smethod_8("Unable to find kernel32.dll in the specified process."), "LoadLibraryW", bool_0: false);
		InjectionDebugger.Detail("LoadLibraryW address", intPtr);
		if (!(intPtr == IntPtr.Zero))
		{
			byte[] array = smethod_12(smethod_10(), smethod_11(string_0, "\u0000"));
			IntPtr intPtr2 = Class171.smethod_174((Class82)this, (long)array.Length, Class124.Enum34.flag_6);
			InjectionDebugger.Detail("Allocated DLL-path buffer", intPtr2);
			if (!(intPtr2 == IntPtr.Zero))
			{
				if (!method_16(intPtr2, array))
				{
					throw smethod_13("Unable to write memory for the injection path.");
				}
				InjectionDebugger.Line("DLL path written to target process.");
				IntPtr intPtr3 = Class171.CreateInjectionThread((Class83)this, intPtr, intPtr2);
				InjectionDebugger.Detail("Remote thread handle", intPtr3);
				if (intPtr3 == IntPtr.Zero)
				{
					vmethod_6(intPtr2);
					throw smethod_13("Unable to create thread in the specified process.");
				}
				Class171.smethod_152((Class83)this, intPtr3, -1);
				InjectionDebugger.Line("Remote thread executed LoadLibraryW and has been joined.");
				vmethod_6(intPtr2);
				Class171.smethod_108((Class83)this, intPtr3);
				IntPtr moduleBase = Class171.EnumerateProcessModules(method_19()).FindBaseAddress(smethod_14(string_0));
				InjectionDebugger.Detail("Resolved loaded module base", moduleBase);
				return moduleBase;
			}
			throw smethod_13("Unable to allocate memory for the injection path.");
		}
		throw smethod_9("Unable to find the LoadLibraryW function inside the specified process.");
	}

	static UnauthorizedAccessException smethod_7(string string_0)
	{
		return new UnauthorizedAccessException(string_0);
	}

	static FileNotFoundException smethod_8(string string_0)
	{
		return new FileNotFoundException(string_0);
	}

	static MissingMethodException smethod_9(string string_0)
	{
		return new MissingMethodException(string_0);
	}

	static Encoding smethod_10()
	{
		return Encoding.Unicode;
	}

	static string smethod_11(string string_0, string string_1)
	{
		return string_0 + string_1;
	}

	static byte[] smethod_12(Encoding encoding_0, string string_0)
	{
		return encoding_0.GetBytes(string_0);
	}

	static AccessViolationException smethod_13(string string_0)
	{
		return new AccessViolationException(string_0);
	}

	static string smethod_14(string string_0)
	{
		return Path.GetFileName(string_0);
	}
}
