using System;
using System.Runtime.CompilerServices;

internal sealed class Class129
{
	[CompilerGenerated]
	internal sealed class Class130
	{
		public IntPtr intptr_0;

		internal bool method_0(ProcessModuleInfo gclass1_0)
		{
			return gclass1_0.method_0() == intptr_0;
		}
	}

	[CompilerGenerated]
	private TargetProcess gclass2_0;

	[SpecialName]
	[CompilerGenerated]
	public TargetProcess method_0()
	{
		return gclass2_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_1(TargetProcess gclass2_1)
	{
		gclass2_0 = gclass2_1;
	}

	public Class129(TargetProcess gclass2_1)
	{
		method_1(gclass2_1);
	}
}
