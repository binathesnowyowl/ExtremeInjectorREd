using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

internal sealed class Class77
{
	[CompilerGenerated]
	internal sealed class Class78
	{
		public List<Class77> list_0;

		internal bool method_0(IntPtr intptr_0, IntPtr intptr_1)
		{
			Class77 @class = new Class77(intptr_0);
			if (Class171.smethod_150(@class))
			{
				list_0.Add(@class);
			}
			return true;
		}
	}

	[CompilerGenerated]
	private IntPtr intptr_0;

	[CompilerGenerated]
	private int int_0;

	[CompilerGenerated]
	private int int_1;

	[SpecialName]
	[CompilerGenerated]
	public IntPtr method_0()
	{
		return intptr_0;
	}

	[SpecialName]
	[CompilerGenerated]
	private void method_1(IntPtr intptr_1)
	{
		intptr_0 = intptr_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public int method_2()
	{
		return int_0;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void method_3(int int_2)
	{
		int_0 = int_2;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void method_4(int int_2)
	{
		int_1 = int_2;
	}

	private Class77(IntPtr intptr_1)
	{
		method_1(intptr_1);
	}
}
