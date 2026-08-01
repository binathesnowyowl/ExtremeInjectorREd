using System;
using System.Runtime.CompilerServices;

internal sealed class Class94 : Class82, IDisposable
{
	[CompilerGenerated]
	private TargetProcess gclass2_0;

	[SpecialName]
	[CompilerGenerated]
	public TargetProcess method_17()
	{
		return gclass2_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_18(TargetProcess gclass2_1)
	{
		gclass2_0 = gclass2_1;
	}

	public Class94(TargetProcess gclass2_1)
	{
		method_18(gclass2_1);
	}

	protected override void ________________________________________()
	{
		if (method_2() == IntPtr.Zero && method_0() != -1)
		{
			method_3(Class171.OpenProcess(Class124.Enum32.flag_3 | Class124.Enum32.flag_4 | Class124.Enum32.flag_5 | Class124.Enum32.flag_9, bool_0: false, method_0()));
		}
	}

	public void method_19(IntPtr intptr_1)
	{
		if (!method_8(method_17().method_0()))
		{
			throw smethod_6("Unable to open the specified process for module hiding.");
		}
		if (Class124.VirtualQueryEx(method_2(), intptr_1, out var struct46_, (uint)Class124.int_0) == 0)
		{
			throw smethod_7("Unable to query the memory for the module in order to hide it.");
		}
		if (vmethod_3(intptr_1, struct46_.intptr_2.ToInt64(), Class124.Enum34.flag_6, out var enum34_))
		{
			byte[] array = new byte[struct46_.intptr_2.ToInt64()];
			Class127.random_0.NextBytes(array);
			if (method_16(intptr_1, array))
			{
				if (!method_14(intptr_1, struct46_.intptr_2.ToInt64(), enum34_))
				{
					throw new AccessViolationException("Unable to restore the memory protection for the module.");
				}
				return;
			}
			throw new AccessViolationException("Unable to write the new PE header.");
		}
		throw new AccessViolationException("Unable to change the memory protection for the module.");
	}

	void IDisposable.Dispose()
	{
		Class171.smethod_383((Class82)this);
	}

	static UnauthorizedAccessException smethod_6(string string_0)
	{
		return new UnauthorizedAccessException(string_0);
	}

	static AccessViolationException smethod_7(string string_0)
	{
		return new AccessViolationException(string_0);
	}
}
