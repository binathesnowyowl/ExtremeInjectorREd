using System;
using System.Runtime.InteropServices;

internal abstract class Class54
{
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	internal delegate IntPtr Delegate41();

	internal static Delegate41 delegate41_0;

	static Class54()
	{
		delegate41_0 = Class51.smethod_0<Delegate41>(Class49.bool_0 ? Class178.smethod_0(8415) : Class178.smethod_0(8354));
	}

	public abstract void vmethod_0(IntPtr intptr_0);
}
