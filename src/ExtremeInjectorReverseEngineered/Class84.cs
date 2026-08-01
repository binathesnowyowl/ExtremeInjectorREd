using System;

internal abstract class Class84 : Class83
{
	protected Class84(TargetProcess gclass2_1)
		: base(gclass2_1)
	{
	}

	protected internal T method_21<T>(Class47 class47_0)
	{
		return method_23<T>(class47_0.class53_0, IntPtr.Zero, class47_0.method_2());
	}

	protected internal T method_22<T>(Class47 class47_0, IntPtr intptr_1, bool bool_2 = true)
	{
		return method_23<T>(class47_0.class53_0, intptr_1, class47_0.method_2(), bool_2);
	}

	protected T method_23<T>(Class53 class53_0, IntPtr intptr_1, int int_1, bool bool_2 = true)
	{
		intptr_1 = Class171.smethod_435(intptr_1, class53_0, this);
		IntPtr intPtr = Class171.CreateInjectionThread((Class83)this, intptr_1, IntPtr.Zero);
		Class171.smethod_152((Class83)this, intPtr, -1);
		Class171.smethod_108((Class83)this, intPtr);
		T result = ((!Class171.smethod_419(method_19()) || (object)smethod_6(typeof(T).TypeHandle) != smethod_6(typeof(IntPtr).TypeHandle)) ? method_11<T>(intptr_1.smethod_8(int_1)) : ((T)(object)(IntPtr)method_11<int>(intptr_1.smethod_8(int_1))));
		if (bool_2)
		{
			vmethod_6(intptr_1);
		}
		return result;
	}

	static Type smethod_6(RuntimeTypeHandle runtimeTypeHandle_0)
	{
		return Type.GetTypeFromHandle(runtimeTypeHandle_0);
	}
}
