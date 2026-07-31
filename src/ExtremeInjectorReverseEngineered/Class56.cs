using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential)]
internal class Class56
{
	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	internal struct Struct6
	{
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] uint_0;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
		public IntPtr[] intptr_0;
	}

	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	internal struct Struct7
	{
		public Enum8 enum8_0;

		public byte byte_0;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
		public byte[] byte_1;

		public uint uint_0;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
		private uint[] uint_1;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
		private IntPtr[] intptr_0;
	}

	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	internal struct Struct8
	{
		public Enum8 enum8_0;

		public byte byte_0;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
		public byte[] byte_1;

		public uint uint_0;

		public uint uint_1;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
		private uint[] uint_2;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
		private IntPtr[] intptr_0;
	}

	internal struct Struct9
	{
		private byte byte_0;

		private static byte[] byte_1;

		public void method_0(int int_0, int int_1, byte byte_2)
		{
			byte b = byte_1[int_1];
			if (byte_2 > b)
			{
				throw smethod_0();
			}
			byte_0 = (byte)(byte_0 & ~(b << int_0));
			byte_0 = (byte)(byte_0 | (byte_2 << int_0));
		}

		static Struct9()
		{
			byte[] array_ = new byte[9];
			smethod_1((Array)array_, (RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/);
			byte_1 = array_;
		}

		static ArgumentOutOfRangeException smethod_0()
		{
			return new ArgumentOutOfRangeException();
		}

		static void smethod_1(Array array_0, RuntimeFieldHandle runtimeFieldHandle_0)
		{
			RuntimeHelpers.InitializeArray(array_0, runtimeFieldHandle_0);
		}
	}

	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	internal struct Struct10
	{
		public Enum8 enum8_0;

		public byte byte_0;

		public Enum9 enum9_0;

		private Struct9 struct9_0;

		public uint uint_0;

		public uint uint_1;

		public uint uint_2;

		public IntPtr intptr_0;

		public IntPtr intptr_1;

		[SpecialName]
		public void method_0(bool bool_0)
		{
			struct9_0.method_0(4, 1, (byte)(bool_0 ? 1 : 0));
		}

		[SpecialName]
		public void method_1(byte byte_1)
		{
			struct9_0.method_0(5, 3, byte_1);
		}
	}

	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	internal struct Struct11
	{
		public Enum8 enum8_0;

		public byte byte_0;

		[MarshalAs(UnmanagedType.U1)]
		public bool bool_0;

		public byte byte_1;

		public uint uint_0;

		public IntPtr intptr_0;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
		private uint[] uint_1;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
		private IntPtr[] intptr_1;
	}

	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	internal struct Struct12
	{
		public Enum8 enum8_0;

		public byte byte_0;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
		public byte[] byte_1;

		public uint uint_0;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
		private uint[] uint_1;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
		private IntPtr[] intptr_0;
	}

	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	internal struct Struct13
	{
		public Enum8 enum8_0;

		public byte byte_0;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
		public byte[] byte_1;

		public uint uint_0;

		public uint uint_1;

		public Enum11 enum11_0;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
		private IntPtr[] intptr_0;
	}

	[CompilerGenerated]
	private Struct6 struct6_0;

	[SpecialName]
	[CompilerGenerated]
	internal Struct6 method_0()
	{
		return struct6_0;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void method_1(Struct6 struct6_1)
	{
		struct6_0 = struct6_1;
	}

	internal static U smethod_0<T, U>(T gparam_0) where T : struct where U : struct
	{
		IntPtr intptr_ = smethod_3(smethod_2(smethod_1(typeof(T).TypeHandle)));
		smethod_4((object)gparam_0, intptr_, bool_0: false);
		U result = (U)smethod_5(intptr_, smethod_1(typeof(U).TypeHandle));
		smethod_6(intptr_);
		return result;
	}

	public Class56()
	{
		method_1(new Struct6
		{
			uint_0 = new uint[4],
			intptr_0 = new IntPtr[2]
		});
		Struct7 struct7_ = Class171.smethod_214(this);
		struct7_.uint_0 = Class49.uint_0;
		Class171.smethod_274(this, struct7_);
	}

	internal Class56(Struct19 struct19_0)
	{
		method_1(new Struct6
		{
			uint_0 = new uint[4],
			intptr_0 = new IntPtr[2]
		});
	}

	bool Equals(object obj)
	{
		if (!(obj is Class56 class56_))
		{
			return false;
		}
		Struct7 @struct = Class171.smethod_214(this);
		if (Class171.smethod_214(class56_).enum8_0 != @struct.enum8_0)
		{
			return false;
		}
		if (Class171.smethod_214(class56_).byte_0 != @struct.byte_0)
		{
			return false;
		}
		return @struct.uint_0 == Class171.smethod_214(class56_).uint_0;
	}

	int GetHashCode()
	{
		Struct7 @struct = Class171.smethod_214(this);
		return (@struct.uint_0.GetHashCode() * 397 + @struct.enum8_0.GetHashCode()) * 397 + @struct.byte_0.GetHashCode();
	}

	static Type smethod_1(RuntimeTypeHandle runtimeTypeHandle_0)
	{
		return Type.GetTypeFromHandle(runtimeTypeHandle_0);
	}

	static int smethod_2(Type type_0)
	{
		return Marshal.SizeOf(type_0);
	}

	static IntPtr smethod_3(int int_0)
	{
		return Marshal.AllocHGlobal(int_0);
	}

	static void smethod_4(object object_0, IntPtr intptr_0, bool bool_0)
	{
		Marshal.StructureToPtr(object_0, intptr_0, bool_0);
	}

	static object smethod_5(IntPtr intptr_0, Type type_0)
	{
		return Marshal.PtrToStructure(intptr_0, type_0);
	}

	static void smethod_6(IntPtr intptr_0)
	{
		Marshal.FreeHGlobal(intptr_0);
	}
}
