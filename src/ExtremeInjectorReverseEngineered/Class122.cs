using System;
using System.Runtime.InteropServices;

internal static class Class122
{
	internal struct Struct35
	{
		public IntPtr intptr_0;

		public int int_0;

		public uint uint_0;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
		public string string_0;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 80)]
		public string string_1;
	}

	[Flags]
	internal enum Enum19 : uint
	{
		flag_0 = 0x100u,
		flag_1 = 0x200u,
		flag_2 = 0x400u,
		flag_3 = 0x800u,
		flag_4 = 0x1000u,
		flag_5 = 0x2000u,
		flag_6 = 0x4000u,
		flag_7 = 0x8000u,
		flag_8 = 0x10000u,
		flag_9 = 0x20000u,
		flag_10 = 0u,
		flag_11 = 1u,
		flag_12 = 2u,
		flag_13 = 4u,
		flag_14 = 8u,
		flag_15 = 0x10u,
		flag_16 = 0x20u,
		flag_17 = 0x40u
	}
}
