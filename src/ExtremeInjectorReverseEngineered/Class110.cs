using System;
using System.Runtime.CompilerServices;

internal sealed class Class110 : Class109
{
	static Class110()
	{
		Class96.smethod_6<Class110>(new Class168[7]
		{
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(Class104).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(Class104).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(Class104).TypeHandle))
		});
	}

	internal Class110(IntPtr intptr_2, IntPtr intptr_3)
		: base(intptr_3, bool_2: true)
	{
		Class171.smethod_393(intptr_2, (Class109)this);
	}

	[SpecialName]
	public override Class103 vmethod_7()
	{
		Class104 @class = new Class104(Class171.smethod_219((Class96)this, 3), method_2());
		@class.method_7(method_6());
		return @class;
	}

	static Type smethod_11(RuntimeTypeHandle runtimeTypeHandle_0)
	{
		return Type.GetTypeFromHandle(runtimeTypeHandle_0);
	}
}
