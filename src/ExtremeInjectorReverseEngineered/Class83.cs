using System;
using System.Runtime.CompilerServices;

internal abstract class Class83 : Class82, IDisposable
{
	[CompilerGenerated]
	private bool hideFromDebugger;

	[CompilerGenerated]
	private TargetProcess gclass2_0;

	public bool HideFromDebugger
	{
		get { return hideFromDebugger; }
		set { hideFromDebugger = value; }
	}

	[SpecialName]
	[CompilerGenerated]
	protected internal TargetProcess method_19()
	{
		return gclass2_0;
	}

	[SpecialName]
	[CompilerGenerated]
	protected internal void method_20(TargetProcess gclass2_1)
	{
		gclass2_0 = gclass2_1;
	}

	protected Class83(TargetProcess gclass2_1)
	{
		method_20(gclass2_1);
		method_5(bool_1: false);
	}

	void IDisposable.Dispose()
	{
		Class171.smethod_383((Class82)this);
	}
}
