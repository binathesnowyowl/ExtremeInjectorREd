using System;
using System.IO;
using System.Runtime.CompilerServices;

internal static class Class179
{
	internal sealed class Class180
	{
		internal static readonly int[] int_0;

		internal static readonly int[] int_1;

		internal static readonly int[] int_2;

		internal static readonly int[] int_3;

		internal int int_4;

		internal int int_5;

		internal int int_6;

		internal int int_7;

		internal int int_8;

		internal bool bool_0;

		internal Class181 class181_0;

		internal Class182 class182_0;

		internal Class184 class184_0;

		internal Class183 class183_0;

		internal Class183 class183_1;

		public Class180(byte[] byte_0)
		{
			class181_0 = new Class181();
			class182_0 = new Class182();
			int_4 = 2;
			Class171.smethod_246(byte_0.Length, byte_0, 0, class181_0);
		}

		static Class180()
		{
			int[] array_ = new int[29];
			smethod_0((Array)array_, (RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/);
			int_0 = array_;
			int[] array_2 = new int[29];
			smethod_0((Array)array_2, (RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/);
			int_1 = array_2;
			int[] array_3 = new int[30];
			smethod_0((Array)array_3, (RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/);
			int_2 = array_3;
			int[] array_4 = new int[30];
			smethod_0((Array)array_4, (RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/);
			int_3 = array_4;
		}

		static void smethod_0(Array array_0, RuntimeFieldHandle runtimeFieldHandle_0)
		{
			RuntimeHelpers.InitializeArray(array_0, runtimeFieldHandle_0);
		}
	}

	internal sealed class Class181
	{
		internal byte[] byte_0;

		internal int int_0;

		internal int int_1;

		internal uint uint_0;

		internal int int_2;
	}

	internal sealed class Class182
	{
		internal byte[] byte_0 = new byte[32768];

		internal int int_0;

		internal int int_1;
	}

	internal sealed class Class183
	{
		internal short[] short_0;

		public static readonly Class183 class183_0;

		public static readonly Class183 class183_1;

		static Class183()
		{
			byte[] array = new byte[288];
			int num = 0;
			while (num < 144)
			{
				array[num++] = 8;
			}
			while (num < 256)
			{
				array[num++] = 9;
			}
			while (num < 280)
			{
				array[num++] = 7;
			}
			while (num < 288)
			{
				array[num++] = 8;
			}
			class183_0 = new Class183(array);
			array = new byte[32];
			num = 0;
			while (num < 32)
			{
				array[num++] = 5;
			}
			class183_1 = new Class183(array);
		}

		public Class183(byte[] byte_0)
		{
			Class171.smethod_244(byte_0, this);
		}
	}

	internal sealed class Class184
	{
		internal static readonly int[] int_0;

		internal static readonly int[] int_1;

		internal byte[] byte_0;

		internal byte[] byte_1;

		internal Class183 class183_0;

		internal int int_2;

		internal int int_3;

		internal int int_4;

		internal int int_5;

		internal int int_6;

		internal int int_7;

		internal byte byte_2;

		internal int int_8;

		internal static readonly int[] int_9;

		static Class184()
		{
			int[] array_ = new int[3];
			smethod_0((Array)array_, (RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/);
			int_0 = array_;
			int[] array_2 = new int[3];
			smethod_0((Array)array_2, (RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/);
			int_1 = array_2;
			int[] array_3 = new int[19];
			smethod_0((Array)array_3, (RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/);
			int_9 = array_3;
		}

		static void smethod_0(Array array_0, RuntimeFieldHandle runtimeFieldHandle_0)
		{
			RuntimeHelpers.InitializeArray(array_0, runtimeFieldHandle_0);
		}
	}

	internal sealed class Class185
	{
		private static readonly int[] int_0;

		internal static readonly byte[] byte_0;

		private static readonly short[] short_0;

		private static readonly byte[] byte_1;

		private static readonly short[] short_1;

		private static readonly byte[] byte_2;

		static Class185()
		{
			int[] array_ = new int[19];
			smethod_0((Array)array_, (RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/);
			int_0 = array_;
			byte[] array_2 = new byte[16];
			smethod_0((Array)array_2, (RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/);
			byte_0 = array_2;
			short_0 = new short[286];
			byte_1 = new byte[286];
			int num = 0;
			while (num < 144)
			{
				short_0[num] = Class171.smethod_317(48 + num << 8);
				byte_1[num++] = 8;
			}
			while (num < 256)
			{
				short_0[num] = Class171.smethod_317(256 + num << 7);
				byte_1[num++] = 9;
			}
			while (num < 280)
			{
				short_0[num] = Class171.smethod_317(-256 + num << 9);
				byte_1[num++] = 7;
			}
			while (num < 286)
			{
				short_0[num] = Class171.smethod_317(-88 + num << 8);
				byte_1[num++] = 8;
			}
			short_1 = new short[30];
			byte_2 = new byte[30];
			for (num = 0; num < 30; num++)
			{
				short_1[num] = Class171.smethod_317(num << 11);
				byte_2[num] = 5;
			}
		}

		static void smethod_0(Array array_0, RuntimeFieldHandle runtimeFieldHandle_0)
		{
			RuntimeHelpers.InitializeArray(array_0, runtimeFieldHandle_0);
		}
	}

	internal sealed class Stream1 : MemoryStream
	{
		public Stream1(byte[] byte_0)
			: base(byte_0, writable: false)
		{
		}
	}
}
