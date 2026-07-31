using System;

internal sealed class Class112 : Class96
{
	private static int int_2;

	static Class112()
	{
		int_2 = ((!Class127.bool_5) ? 1 : 2);
		Class96.smethod_6<Class112>(new Class168[3]
		{
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_192(smethod_11(typeof(uint).TypeHandle), int_2)
		});
	}

	public Class112(IntPtr intptr_2, IntPtr intptr_3)
		: base(intptr_3, bool_2: true)
	{
		method_18(intptr_2);
	}

	static Type smethod_11(RuntimeTypeHandle runtimeTypeHandle_0)
	{
		return Type.GetTypeFromHandle(runtimeTypeHandle_0);
	}
}
