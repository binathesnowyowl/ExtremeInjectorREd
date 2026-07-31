using System;
using System.Runtime.CompilerServices;

[AttributeUsage(AttributeTargets.Field)]
internal sealed class Attribute0 : Attribute
{
	[CompilerGenerated]
	private Enum3 enum3_0;

	[SpecialName]
	[CompilerGenerated]
	public Enum3 method_0()
	{
		return enum3_0;
	}

	[SpecialName]
	[CompilerGenerated]
	private void method_1(Enum3 enum3_1)
	{
		enum3_0 = enum3_1;
	}

	public Attribute0(Enum3 enum3_1)
	{
		method_1(enum3_1);
	}
}
