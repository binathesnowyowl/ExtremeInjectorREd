using System;

internal sealed class Class98 : Class97
{
	static Class98()
	{
		Class96.smethod_6<Class98>(new Class168[5]
		{
			Class171.smethod_311(smethod_11(typeof(Class104).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle))
		});
	}

	public Class98(IntPtr intptr_2, IntPtr intptr_3)
		: base(intptr_2, intptr_3, bool_2: true)
	{
	}

	static Type smethod_11(RuntimeTypeHandle runtimeTypeHandle_0)
	{
		return Type.GetTypeFromHandle(runtimeTypeHandle_0);
	}
}
