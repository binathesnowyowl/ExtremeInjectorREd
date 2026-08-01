using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

internal static class Class169
{
	internal struct Struct58
	{
		public uint uint_0;

		public uint uint_1;

		private uint uint_2;

		public uint uint_3;

		public uint uint_4;

		public uint uint_5;
	}

	internal struct Struct59
	{
		public uint uint_0;

		public uint uint_1;
	}

	internal struct Struct60
	{
		public uint uint_0;

		public uint uint_1;

		public uint uint_2;

		public uint uint_3;

		public uint uint_4;

		public uint uint_5;

		private uint uint_6;

		private uint uint_7;
	}

	internal struct Struct61
	{
		public uint uint_0;

		public uint uint_1;

		public uint uint_2;

		public uint uint_3;

		public uint uint_4;
	}

	internal struct Struct62
	{
		public uint uint_0;

		public uint uint_1;
	}

	internal struct Struct63
	{
		public uint uint_0;

		public uint uint_1;

		public uint uint_2;

		public uint uint_3;

		public uint uint_4;

		public uint uint_5;
	}

	internal struct Struct64
	{
		public uint uint_0;

		public uint uint_1;

		public uint uint_2;

		public uint uint_3;
	}

	internal struct Struct65
	{
		public uint uint_0;

		public uint uint_1;

		public uint uint_2;

		public uint uint_3;
	}

	internal struct Struct66
	{
		public uint uint_0;
	}

	internal struct Struct67
	{
		public uint uint_0;

		public uint uint_1;

		public uint uint_2;
	}

	internal struct Struct68
	{
		public uint uint_0;

		public uint uint_1;
	}

	[CompilerGenerated]
	internal sealed class Class170
	{
		public string string_0;

		internal bool method_0(KeyValuePair<string, List<string>> keyValuePair_0)
		{
			return smethod_0(string_0, keyValuePair_0.Key) != -1;
		}

		static int smethod_0(string string_1, string string_2)
		{
			return string_1.IndexOf(string_2);
		}
	}

	internal static Dictionary<string, List<string>> dictionary_0;

	static Class169()
	{
		dictionary_0 = new Dictionary<string, List<string>>();
		try
		{
			if (!Class127.bool_2)
			{
				return;
			}
			TargetProcess gclass2_ = Class171.smethod_207();
			IntPtr intPtr = (Class171.smethod_419(gclass2_) ? ((Class117)Class171.smethod_250(gclass2_)) : ((Class117)Class171.smethod_364(gclass2_))).vmethod_8();
			if (intPtr == IntPtr.Zero || !Class171.smethod_183(intPtr))
			{
				return;
			}
			if (Class127.bool_7)
			{
				Class171.smethod_236(intPtr);
			}
			else if (!Class127.bool_6)
			{
				if (Class127.bool_2)
				{
					Class171.smethod_119(intPtr);
				}
			}
			else
			{
				Class171.smethod_341(intPtr);
			}
		}
		catch
		{
		}
	}

	internal static U[] smethod_0<T, U>(IntPtr intptr_0) where T : struct where U : struct
	{
		int num = smethod_1(typeof(T).TypeHandle).smethod_7();
		IntPtr intptr_ = intptr_0.smethod_8(num - 4);
		if (Class171.smethod_183(intptr_))
		{
			int num2 = smethod_2(intptr_);
			intptr_0 = intptr_0.smethod_8(num);
			int num3 = smethod_1(typeof(U).TypeHandle).smethod_7();
			U[] array = new U[num2];
			for (int i = 0; i < num2; i++)
			{
				IntPtr intptr_2 = intptr_0.smethod_8(num3 * i);
				if (Class171.smethod_183(intptr_2))
				{
					array[i] = (U)smethod_3(intptr_2, smethod_1(typeof(U).TypeHandle));
					continue;
				}
				return new U[0];
			}
			return array;
		}
		return new U[0];
	}

	static Type smethod_1(RuntimeTypeHandle runtimeTypeHandle_0)
	{
		return Type.GetTypeFromHandle(runtimeTypeHandle_0);
	}

	static int smethod_2(IntPtr intptr_0)
	{
		return Marshal.ReadInt32(intptr_0);
	}

	static object smethod_3(IntPtr intptr_0, Type type_0)
	{
		return Marshal.PtrToStructure(intptr_0, type_0);
	}
}
