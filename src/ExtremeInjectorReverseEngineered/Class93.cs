using System;
using System.Runtime.CompilerServices;

internal sealed class Class93 : Class83
{
	[CompilerGenerated]
	internal sealed class Class120
	{
		public ProcessModuleInfo gclass1_0;

		internal bool method_0(ProcessModuleInfo gclass1_1)
		{
			if (smethod_0(gclass1_1.method_8(), "ntdll.dll", StringComparison.OrdinalIgnoreCase))
			{
				return gclass1_1.method_10() == gclass1_0.method_10();
			}
			return false;
		}

		internal bool method_1(ProcessModuleInfo gclass1_1)
		{
			return gclass1_1.method_0() != gclass1_0.method_0();
		}

		static bool smethod_0(string string_0, string string_1, StringComparison stringComparison_0)
		{
			return string_0.Equals(string_1, stringComparison_0);
		}
	}

	public Class93(TargetProcess gclass2_1)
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
}
