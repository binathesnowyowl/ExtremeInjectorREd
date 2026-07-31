using System;
using System.Runtime.CompilerServices;

internal abstract class Class83 : Class82, IDisposable
{
	[CompilerGenerated]
	private bool bool_1;

	[CompilerGenerated]
	private GClass2 gclass2_0;

	[SpecialName]
	[CompilerGenerated]
	public bool method_17()
	{
		return bool_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_18(bool bool_2)
	{
		bool_1 = bool_2;
	}

	[SpecialName]
	[CompilerGenerated]
	protected internal GClass2 method_19()
	{
		return gclass2_0;
	}

	[SpecialName]
	[CompilerGenerated]
	protected internal void method_20(GClass2 gclass2_1)
	{
		gclass2_0 = gclass2_1;
	}

	protected Class83(GClass2 gclass2_1)
	{
		method_20(gclass2_1);
		method_5(bool_1: false);
	}

	void IDisposable.Dispose()
	{
		Class171.smethod_383((Class82)this);
	}
}
