using System;
using System.Runtime.InteropServices;

internal sealed class Class55 : Class54
{
	[UnmanagedFunctionPointer(CallingConvention.ThisCall)]
	private delegate void Delegate42(IntPtr intptr_0, IntPtr intptr_1);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate void Delegate43(IntPtr intptr_0, IntPtr intptr_1);

	internal IntPtr intptr_0;

	internal Class55(IntPtr intptr_1)
	{
		intptr_0 = intptr_1;
	}

	private T method_0<T>(int int_0)
	{
		return (T)(object)smethod_3(smethod_1(smethod_0(intptr_0), int_0 * IntPtr.Size), smethod_2(typeof(T).TypeHandle));
	}

	public override void vmethod_0(IntPtr intptr_1)
	{
		if (Class49.bool_0)
		{
			method_0<Delegate43>(2)(intptr_0, intptr_1);
		}
		else
		{
			method_0<Delegate42>(2)(intptr_0, intptr_1);
		}
	}

	static IntPtr smethod_0(IntPtr intptr_1)
	{
		return Marshal.ReadIntPtr(intptr_1);
	}

	static IntPtr smethod_1(IntPtr intptr_1, int int_0)
	{
		return Marshal.ReadIntPtr(intptr_1, int_0);
	}

	static Type smethod_2(RuntimeTypeHandle runtimeTypeHandle_0)
	{
		return Type.GetTypeFromHandle(runtimeTypeHandle_0);
	}

	static Delegate smethod_3(IntPtr intptr_1, Type type_0)
	{
		return Marshal.GetDelegateForFunctionPointer(intptr_1, type_0);
	}
}
