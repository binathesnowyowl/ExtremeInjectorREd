using System;
using System.Runtime.InteropServices;

internal static class Class67
{
	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	internal delegate int Delegate44(ref Struct30 struct30_0);

	internal static Delegate44 delegate44_0;

	static Class67()
	{
		delegate44_0 = (Delegate44)smethod_1(new Class123(Class127.bool_0 ? Class171.smethod_99() : Class171.smethod_179()).method_2(Class127.bool_0 ? Class178.smethod_0(8489) : Class178.smethod_0(8476)), smethod_0(typeof(Delegate44).TypeHandle));
	}

	static Type smethod_0(RuntimeTypeHandle runtimeTypeHandle_0)
	{
		return Type.GetTypeFromHandle(runtimeTypeHandle_0);
	}

	static Delegate smethod_1(IntPtr intptr_0, Type type_0)
	{
		return Marshal.GetDelegateForFunctionPointer(intptr_0, type_0);
	}
}
