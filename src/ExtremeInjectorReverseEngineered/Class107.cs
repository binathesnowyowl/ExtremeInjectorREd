using System;
using System.Runtime.CompilerServices;

internal sealed class Class107 : Class106
{
	static Class107()
	{
		Class96.smethod_6<Class107>(new Class168[16]
		{
			Class171.smethod_311(smethod_11(typeof(Class104).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(Class104).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(Class104).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(Class115).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(Class115).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(short).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(short).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(Class101).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(Class98).TypeHandle))
		});
	}

	internal Class107(IntPtr intptr_2, IntPtr intptr_3)
		: base(intptr_2, intptr_3, bool_2: true)
	{
	}

	[SpecialName]
	public override Class103 vmethod_7()
	{
		Class104 @class = new Class104(Class171.smethod_219((Class96)this, 0), method_2());
		@class.method_7(method_6());
		return @class;
	}

	[SpecialName]
	public override Class103 vmethod_8()
	{
		Class104 @class = new Class104(Class171.smethod_219((Class96)this, 1), method_2());
		@class.method_7(method_6());
		return @class;
	}

	[SpecialName]
	public override Class103 vmethod_9()
	{
		Class104 @class = new Class104(Class171.smethod_219((Class96)this, 2), method_2());
		@class.method_7(method_6());
		return @class;
	}

	[SpecialName]
	public override IntPtr vmethod_10()
	{
		return (IntPtr)method_21<uint>(3);
	}

	[SpecialName]
	public override short vmethod_11()
	{
		return method_21<short>(9);
	}

	[SpecialName]
	public override Class100 vmethod_12()
	{
		Class101 @class = new Class101(Class171.smethod_219((Class96)this, 11), method_2());
		@class.method_7(method_6());
		return @class;
	}

	[SpecialName]
	public override IntPtr vmethod_13()
	{
		return (IntPtr)method_21<uint>(15);
	}

	public override Class97 vmethod_14()
	{
		Class98 @class = new Class98(vmethod_13(), method_2());
		@class.method_7(method_6());
		return @class;
	}

	static Type smethod_11(RuntimeTypeHandle runtimeTypeHandle_0)
	{
		return Type.GetTypeFromHandle(runtimeTypeHandle_0);
	}
}
