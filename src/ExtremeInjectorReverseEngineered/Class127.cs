using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;

internal static class Class127
{
	internal delegate void Delegate47(IntPtr intptr_0, IntPtr intptr_1, uint uint_0);

	private static class Class128<T>
	{
		public static readonly int int_0 = Class171.smethod_18(Class128<T>._________________________________________(typeof(T).TypeHandle));
	}

	public static readonly bool bool_0;

	internal static Dictionary<Type, int> dictionary_0;

	public static readonly Random random_0;

	public static readonly Random random_1;

	public static readonly bool bool_1;

	public static readonly bool bool_2;

	public static readonly bool bool_3;

	public static readonly bool bool_4;

	public static readonly bool bool_5;

	public static readonly bool bool_6;

	public static readonly bool bool_7;

	public static readonly bool bool_8;

	public static readonly bool bool_9;

	public static readonly bool bool_10;

	public static readonly bool bool_11;

	public static readonly string string_0;

	public static readonly string string_1;

	public static readonly string string_2;

	public static readonly string string_3;

	private static Delegate47 delegate47_0;

	private static Delegate47 delegate47_1;

	private static Delegate47 delegate47_2;

	private static Delegate47 delegate47_3;

	static Class127()
	{
		bool_0 = IntPtr.Size == 8;
		dictionary_0 = new Dictionary<Type, int>();
		random_0 = smethod_5();
		random_1 = new Class126<RNGCryptoServiceProvider>();
		bool_1 = Class171.smethod_290(0, (ushort)0, 6, -1);
		bool_2 = Class171.smethod_290(1, (ushort)0, 6, -1);
		bool_3 = Class171.smethod_290(1, (ushort)2, 5, -1);
		bool_4 = Class171.smethod_290(1, (ushort)3, 5, -1);
		bool_5 = Class171.smethod_290(2, (ushort)0, 6, -1);
		bool_6 = Class171.smethod_290(3, (ushort)0, 6, -1);
		bool_7 = Class171.smethod_290(0, (ushort)0, 10, -1);
		bool_8 = Class171.smethod_290(0, (ushort)0, 10, 14393);
		bool_9 = Class171.smethod_290(0, (ushort)0, 10, 15063);
		bool_10 = Class171.smethod_290(0, (ushort)0, 10, 16299);
		bool_11 = Class171.smethod_290(1, (ushort)0, 10, -1);
		string_0 = Class171.smethod_263();
		string_1 = smethod_6(string_0, Class178.smethod_0(9674));
		string_2 = smethod_6(string_0, Class178.smethod_0(9687));
		string_3 = smethod_6(string_0, Class178.smethod_0(9700));
		delegate47_0 = Class171.smethod_271(-1);
		delegate47_1 = Class171.smethod_271(1);
		delegate47_2 = Class171.smethod_271(2);
		delegate47_3 = Class171.smethod_271(4);
	}

	public static string smethod_0(string string_4)
	{
		StringBuilder stringBuilder = smethod_7(255);
		int num = 65;
		string text;
		while (true)
		{
			if (num <= 90)
			{
				if (Class171.QueryDosDevice((char)num + Class178.smethod_0(9709), stringBuilder, stringBuilder.Capacity) != 0)
				{
					text = stringBuilder.ToString();
					if (string_4.StartsWith(text, StringComparison.OrdinalIgnoreCase))
					{
						break;
					}
				}
				num++;
				continue;
			}
			return string.Empty;
		}
		return (char)num + Class178.smethod_0(9709) + string_4.Substring(text.Length, string_4.Length - text.Length);
	}

	public static int smethod_1<T>()
	{
		return Class128<T>.int_0;
	}

	public static T smethod_2<T>(this T[] gparam_0)
	{
		return gparam_0[smethod_8(random_0, gparam_0.Length)];
	}

	public static int smethod_3<T>(this T[] gparam_0)
	{
		return smethod_8(random_0, gparam_0.Length);
	}

	public static void smethod_4<T>(this IList<T> ilist_0)
	{
		int num = ilist_0.Count;
		while (num > 1)
		{
			num--;
			int index = smethod_8(random_0, num + 1);
			T value = ilist_0[index];
			ilist_0[index] = ilist_0[num];
			ilist_0[num] = value;
		}
	}

	static Random smethod_5()
	{
		return new Random();
	}

	static string smethod_6(string string_4, string string_5)
	{
		return Path.Combine(string_4, string_5);
	}

	static StringBuilder smethod_7(int int_0)
	{
		return new StringBuilder(int_0);
	}

	static int smethod_8(Random random_2, int int_0)
	{
		return random_2.Next(int_0);
	}
}
