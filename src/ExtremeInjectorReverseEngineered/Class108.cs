using System;
using System.Runtime.CompilerServices;

internal sealed class Class108 : Class106
{
	static Class108()
	{
		Class96.smethod_7<Class108>(new Class168[16]
		{
			Class171.smethod_311(smethod_11(typeof(Class105).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(Class105).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(Class105).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(IntPtr).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(IntPtr).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(Class116).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(Class116).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(short).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(short).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(Class102).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(IntPtr).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(IntPtr).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(Class99).TypeHandle))
		});
	}

	internal Class108(IntPtr intptr_2, IntPtr intptr_3)
		: base(intptr_2, intptr_3, bool_2: false)
	{
	}

	[SpecialName]
	public override Class103 vmethod_7()
	{
		Class105 @class = new Class105(Class171.smethod_219((Class96)this, 0), method_2());
		@class.method_7(method_6());
		return @class;
	}

	[SpecialName]
	public override Class103 vmethod_8()
	{
		Class105 @class = new Class105(Class171.smethod_219((Class96)this, 1), method_2());
		@class.method_7(method_6());
		return @class;
	}

	[SpecialName]
	public override Class103 vmethod_9()
	{
		Class105 @class = new Class105(Class171.smethod_219((Class96)this, 2), method_2());
		@class.method_7(method_6());
		return @class;
	}

	[SpecialName]
	public override IntPtr vmethod_10()
	{
		return method_21<IntPtr>(3);
	}

	[SpecialName]
	public override short vmethod_11()
	{
		return method_21<short>(9);
	}

	[SpecialName]
	public override Class100 vmethod_12()
	{
		Class102 @class = new Class102(Class171.smethod_219((Class96)this, 11), method_2());
		@class.method_7(method_6());
		return @class;
	}

	[SpecialName]
	public override IntPtr vmethod_13()
	{
		return method_21<IntPtr>(15);
	}

	public override Class97 vmethod_14()
	{
		Class99 @class = new Class99(vmethod_13(), method_2());
		@class.method_7(method_6());
		return @class;
	}

	static Type smethod_11(RuntimeTypeHandle runtimeTypeHandle_0)
	{
		return Type.GetTypeFromHandle(runtimeTypeHandle_0);
	}
}
