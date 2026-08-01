using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;

internal sealed class Class75
{
	[CompilerGenerated]
	private int int_0;

	[CompilerGenerated]
	private IntPtr intptr_0;

	[CompilerGenerated]
	private int int_1;

	[CompilerGenerated]
	private int int_2;

	[CompilerGenerated]
	private IntPtr intptr_1;

	[CompilerGenerated]
	private ThreadPriorityLevel threadPriorityLevel_0;

	private TargetProcess gclass2_0;

	[SpecialName]
	[CompilerGenerated]
	public int method_0()
	{
		return int_0;
	}

	[SpecialName]
	[CompilerGenerated]
	private void method_1(int int_3)
	{
		int_0 = int_3;
	}

	[SpecialName]
	[CompilerGenerated]
	public IntPtr method_2()
	{
		return intptr_0;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void method_3(IntPtr intptr_2)
	{
		intptr_0 = intptr_2;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void method_4(int int_3)
	{
		int_1 = int_3;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void method_5(int int_3)
	{
		int_2 = int_3;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void method_6(IntPtr intptr_2)
	{
		intptr_1 = intptr_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public ThreadPriorityLevel method_7()
	{
		return threadPriorityLevel_0;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void method_8(ThreadPriorityLevel threadPriorityLevel_1)
	{
		threadPriorityLevel_0 = threadPriorityLevel_1;
	}

	[SpecialName]
	public Class76 method_9()
	{
		foreach (Class79 item in Class171.smethod_21())
		{
			if (item.method_0().intptr_0.ToInt64() != gclass2_0.method_0())
			{
				continue;
			}
			foreach (Class124.Struct39 item2 in item.method_2())
			{
				if (item2.struct47_0.intptr_1.ToInt64() == method_0())
				{
					return new Class76(item2);
				}
			}
		}
		return null;
	}

	internal Class75(TargetProcess gclass2_1, int int_3)
	{
		gclass2_0 = gclass2_1;
		method_1(int_3);
	}
}
