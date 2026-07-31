using System;
using System.Runtime.InteropServices;

internal struct Struct14
{
	public IntPtr intptr_0;

	public IntPtr intptr_1;

	public IntPtr intptr_2;

	public void method_0()
	{
		IntPtr intPtr = intptr_0;
		intptr_0 = (intptr_1 = IntPtr.Zero);
		while (intPtr != IntPtr.Zero)
		{
			IntPtr intPtr2 = ((Struct15)smethod_1(intPtr, smethod_0(typeof(Struct15).TypeHandle))).intptr_0;
			Class171.smethod_188(intPtr);
			intPtr = intPtr2;
		}
	}

	static Type smethod_0(RuntimeTypeHandle runtimeTypeHandle_0)
	{
		return Type.GetTypeFromHandle(runtimeTypeHandle_0);
	}

	static object smethod_1(IntPtr intptr_3, Type type_0)
	{
		return Marshal.PtrToStructure(intptr_3, type_0);
	}
}
