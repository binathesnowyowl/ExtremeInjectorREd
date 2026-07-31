using System;
using System.IO;

internal static class Class46
{
	private static readonly bool bool_0 = IntPtr.Size == 4;

	public static uint smethod_0(this Random random_0)
	{
		return (uint)smethod_12(random_0);
	}

	public static uint smethod_1(this Random random_0, uint uint_0, uint uint_1)
	{
		if ((int)uint_1 <= (int)uint_0)
		{
			return (uint)smethod_13(random_0, (int)uint_1, (int)uint_0);
		}
		return (uint)smethod_13(random_0, (int)uint_0, (int)uint_1);
	}

	public static ushort smethod_2(this Random random_0)
	{
		return (ushort)smethod_13(random_0, 0, 65536);
	}

	public static byte smethod_3(this Random random_0)
	{
		byte[] array = new byte[1];
		smethod_14(random_0, array);
		return array[0];
	}

	public static string smethod_4(this Stream stream_0)
	{
		if (stream_0 is FileStream fileStream_)
		{
			return smethod_16(smethod_15(fileStream_));
		}
		return string.Empty;
	}

	public static void smethod_5(this Stream stream_0, Stream stream_1, int int_0)
	{
		byte[] array = new byte[int_0];
		int num = 0;
		while (int_0 > 0)
		{
			int num2 = smethod_17(stream_0, array, num, int_0);
			if (num2 == 0)
			{
				break;
			}
			num += num2;
			int_0 -= num2;
		}
		smethod_18(stream_1, array, 0, array.Length);
	}

	public static void smethod_6(this Stream stream_0, Stream stream_1)
	{
		if (stream_1 == null)
		{
			throw smethod_19(Class178.smethod_0(4456));
		}
		if (!smethod_20(stream_0) && !smethod_21(stream_0))
		{
			throw smethod_22((string)null);
		}
		if (!smethod_20(stream_1) && !smethod_21(stream_1))
		{
			throw smethod_22(Class178.smethod_0(4456));
		}
		if (smethod_20(stream_0))
		{
			if (!smethod_21(stream_1))
			{
				throw smethod_23();
			}
			byte[] array = new byte[81920];
			int int_;
			while ((int_ = smethod_17(stream_0, array, 0, array.Length)) != 0)
			{
				smethod_18(stream_1, array, 0, int_);
			}
			return;
		}
		throw smethod_23();
	}

	public static int smethod_7(this Type type_0)
	{
		return Class171.smethod_227(type_0);
	}

	public unsafe static IntPtr smethod_8(this IntPtr intptr_0, int int_0)
	{
		return (IntPtr)((byte*)(void*)intptr_0 + int_0);
	}

	public unsafe static IntPtr smethod_9(this IntPtr intptr_0, long long_0)
	{
		return (IntPtr)((byte*)(void*)intptr_0 + long_0);
	}

	public static IntPtr smethod_10(this IntPtr intptr_0, IntPtr intptr_1)
	{
		if (bool_0)
		{
			return (IntPtr)(intptr_0.ToInt32() + intptr_1.ToInt32());
		}
		return (IntPtr)(intptr_0.ToInt64() + intptr_1.ToInt64());
	}

	public static IntPtr smethod_11(this IntPtr intptr_0, IntPtr intptr_1)
	{
		if (bool_0)
		{
			return (IntPtr)(intptr_0.ToInt32() - intptr_1.ToInt32());
		}
		return (IntPtr)(intptr_0.ToInt64() - intptr_1.ToInt64());
	}

	static int smethod_12(Random random_0)
	{
		return random_0.Next();
	}

	static int smethod_13(Random random_0, int int_0, int int_1)
	{
		return random_0.Next(int_0, int_1);
	}

	static void smethod_14(Random random_0, byte[] byte_0)
	{
		random_0.NextBytes(byte_0);
	}

	static string smethod_15(FileStream fileStream_0)
	{
		return fileStream_0.Name;
	}

	static string smethod_16(string string_0)
	{
		return Path.GetFullPath(string_0);
	}

	static int smethod_17(Stream stream_0, byte[] byte_0, int int_0, int int_1)
	{
		return stream_0.Read(byte_0, int_0, int_1);
	}

	static void smethod_18(Stream stream_0, byte[] byte_0, int int_0, int int_1)
	{
		stream_0.Write(byte_0, int_0, int_1);
	}

	static ArgumentNullException smethod_19(string string_0)
	{
		return new ArgumentNullException(string_0);
	}

	static bool smethod_20(Stream stream_0)
	{
		return stream_0.CanRead;
	}

	static bool smethod_21(Stream stream_0)
	{
		return stream_0.CanWrite;
	}

	static ObjectDisposedException smethod_22(string string_0)
	{
		return new ObjectDisposedException(string_0);
	}

	static NotSupportedException smethod_23()
	{
		return new NotSupportedException();
	}
}
