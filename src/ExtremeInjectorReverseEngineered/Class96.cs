using System;
using System.Collections.Generic;

internal abstract class Class96 : Class95
{
	protected internal sealed class Class168
	{
		public int int_0;

		public bool bool_0;

		internal Class168()
		{
		}
	}

	internal static Dictionary<Type, int[]> dictionary_0 = new Dictionary<Type, int[]>();

	internal static Dictionary<Type, int[]> dictionary_1 = new Dictionary<Type, int[]>();

	internal int[] int_1;

	private bool bool_1;

	protected Class96(int int_2, bool bool_2)
		: base(int_2)
	{
		bool_1 = bool_2;
		int_1 = (bool_2 ? dictionary_0[smethod_9((object)this)] : dictionary_1[smethod_9((object)this)]);
	}

	protected Class96(IntPtr intptr_2, bool bool_2)
		: base(intptr_2)
	{
		bool_1 = bool_2;
		int_1 = (bool_2 ? dictionary_0[smethod_9((object)this)] : dictionary_1[smethod_9((object)this)]);
	}

	protected static void smethod_6<T>(Class168[] class168_0)
	{
		smethod_8<T>(bool_2: true, class168_0);
	}

	protected static void smethod_7<T>(Class168[] class168_0)
	{
		smethod_8<T>(bool_2: false, class168_0);
	}

	private static void smethod_8<T>(bool bool_2, IList<Class168> ilist_0)
	{
		int[] array = new int[ilist_0.Count + 1];
		int num = 0;
		for (int i = 0; i < ilist_0.Count + 1; i++)
		{
			if (i < ilist_0.Count && !ilist_0[i].bool_0)
			{
				int num2 = ilist_0[i].int_0;
				int num3 = (bool_2 ? 4 : 8);
				if (num2 > num3)
				{
					num2 = num3;
				}
				int num4 = -num & (num2 - 1);
				if (num4 > 0)
				{
					num += num4;
				}
			}
			array[i] = num;
			if (i < ilist_0.Count)
			{
				num += ilist_0[i].int_0;
			}
		}
		Dictionary<Type, int[]> dictionary = (bool_2 ? dictionary_0 : dictionary_1);
		if (!dictionary.ContainsKey(smethod_10(typeof(T).TypeHandle)))
		{
			dictionary.Add(smethod_10(typeof(T).TypeHandle), array);
		}
		else
		{
			dictionary[smethod_10(typeof(T).TypeHandle)] = array;
		}
	}

	protected internal T method_21<T>(int int_2)
	{
		int num = int_1[int_2];
		if (bool_1 && (object)smethod_10(typeof(T).TypeHandle) == smethod_10(typeof(IntPtr).TypeHandle))
		{
			return (T)(object)(IntPtr)method_19<int>(num);
		}
		return method_19<T>(num);
	}

	protected void method_22<T>(int int_2, T gparam_0)
	{
		int num = int_1[int_2];
		if (bool_1 && (object)smethod_10(typeof(T).TypeHandle) == smethod_10(typeof(IntPtr).TypeHandle))
		{
			method_20((int)(IntPtr)(object)gparam_0, num);
		}
		else
		{
			method_20(gparam_0, num);
		}
	}

	static Type smethod_9(object object_0)
	{
		return object_0.GetType();
	}

	static Type smethod_10(RuntimeTypeHandle runtimeTypeHandle_0)
	{
		return Type.GetTypeFromHandle(runtimeTypeHandle_0);
	}
}
