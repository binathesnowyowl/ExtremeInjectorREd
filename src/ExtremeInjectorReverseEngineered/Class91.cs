using System;

internal sealed class Class91 : Class84
{
	public Class91(TargetProcess gclass2_1)
		: base(gclass2_1)
	{
		method_8(gclass2_1.method_0());
	}

	protected override void ________________________________________()
	{
		if (method_2() == IntPtr.Zero && method_0() != -1)
		{
			method_3(Class171.OpenProcess(Class124.Enum32.flag_2 | Class124.Enum32.flag_3 | Class124.Enum32.flag_4 | Class124.Enum32.flag_5 | Class124.Enum32.flag_9, bool_0: false, method_0()));
		}
	}
}
