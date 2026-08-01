using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

internal sealed class Class92 : Class84
{
	internal struct Struct69
	{
		public IntPtr intptr_0;

		public IntPtr intptr_1;
	}

	internal struct Struct70
	{
		public IntPtr intptr_0;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 250)]
		public Struct69[] struct69_0;
	}

	internal byte[] byte_0 = smethod_8();

	internal IntPtr intptr_1;

	internal IntPtr intptr_2;

	internal IntPtr intptr_3;

	public Class92(TargetProcess gclass2_1)
		: base(gclass2_1)
	{
		method_8(gclass2_1.method_0());
	}

	static byte[] smethod_8()
	{
		byte[] array = new byte[366];
		smethod_7(array, Class173.struct77_0);
		return array;
	}

	protected override void ________________________________________()
	{
		if (method_2() == IntPtr.Zero && method_0() != -1)
		{
			method_3(Class171.OpenProcess(Class124.Enum32.flag_2 | Class124.Enum32.flag_3 | Class124.Enum32.flag_4 | Class124.Enum32.flag_5 | Class124.Enum32.flag_9, bool_0: false, method_0()));
		}
	}

	static void smethod_7(Array array_0, byte[] byte_0)
	{
		Buffer.BlockCopy(byte_0, 0, array_0, 0, byte_0.Length);
	}
}
