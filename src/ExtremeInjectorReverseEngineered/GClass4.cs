using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;

public sealed class GClass4 : IDisposable
{
	internal delegate T Delegate48<out T>();

	internal sealed class Class132
	{
		[CompilerGenerated]
		private uint uint_0;

		[CompilerGenerated]
		private uint uint_1;

		[CompilerGenerated]
		private GClass5 gclass5_0;

		[CompilerGenerated]
		private GClass5 gclass5_1;

		[SpecialName]
		[CompilerGenerated]
		public uint method_0()
		{
			return uint_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1(uint uint_2)
		{
			uint_0 = uint_2;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_2(uint uint_2)
		{
			uint_1 = uint_2;
		}

		[SpecialName]
		[CompilerGenerated]
		public GClass5 method_3()
		{
			return gclass5_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_4(GClass5 gclass5_2)
		{
			gclass5_0 = gclass5_2;
		}

		[SpecialName]
		[CompilerGenerated]
		public GClass5 method_5()
		{
			return gclass5_1;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_6(GClass5 gclass5_2)
		{
			gclass5_1 = gclass5_2;
		}

		public Class132(GClass5 gclass5_2, uint uint_2, uint uint_3)
		{
			method_6(gclass5_2);
			method_2(uint_2);
			method_1(uint_3);
			GClass5 gClass = new GClass5();
			gClass.method_19(gclass5_2.method_18());
			gClass.method_1(gclass5_2.method_0());
			gClass.method_17(gclass5_2.method_16());
			gClass.method_15(gclass5_2.method_14());
			gClass.method_13(gclass5_2.method_12());
			gClass.method_9(gclass5_2.method_8());
			gClass.method_11(gclass5_2.method_10());
			gClass.method_7(gclass5_2.method_6());
			gClass.method_5(gclass5_2.method_4() + uint_2);
			gClass.method_3(gclass5_2.method_2());
			method_4(gClass);
			if (method_3().method_2() != 0 && method_3().method_6() != 0)
			{
				GClass5 gClass2 = method_3();
				gClass2.method_3(gClass2.method_2() + uint_3);
			}
			if (method_3().method_6() != 0)
			{
				GClass5 gClass3 = method_3();
				gClass3.method_7(gClass3.method_6() + uint_3);
			}
		}
	}

	[CompilerGenerated]
	private sealed class Class133
	{
		public string string_0;

		internal bool method_0(GClass5 gclass5_0)
		{
			return smethod_0(gclass5_0.method_0(), string_0);
		}

		static bool smethod_0(string string_1, string string_2)
		{
			return string_1 == string_2;
		}
	}

	[CompilerGenerated]
	private sealed class Class134
	{
		public string string_0;

		internal bool method_0(GClass5 gclass5_0)
		{
			return smethod_0(gclass5_0.method_0(), string_0);
		}

		static bool smethod_0(string string_1, string string_2)
		{
			return string_1 == string_2;
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class Class135
	{
		public static readonly Class135 CacheSlot_GClass4_9 = new Class135();

		public static Converter<ulong, uint> Delegate_GClass4_9_36_0;

		public static Func<Class132, GClass5> Delegate_GClass4_9_53_0;

		internal uint method_0(ulong ulong_0)
		{
			return (uint)ulong_0;
		}

		internal GClass5 method_1(Class132 class132_0)
		{
			return class132_0.method_3();
		}
	}

	internal readonly Class154 class154_0;

	internal readonly Random random_0 = smethod_1();

	internal readonly BinaryWriter binaryWriter_0;

	internal readonly Class131 class131_0;

	public GClass4(Class154 class154_1, Class131 class131_1)
	{
		MemoryStream memoryStream = smethod_2();
		smethod_3(class154_1.method_28(), 0L);
		class154_1.method_28().smethod_6(memoryStream);
		smethod_3((Stream)memoryStream, 0L);
		class154_0 = Class6.smethod_4(memoryStream, bool_0: true);
		binaryWriter_0 = smethod_4(class154_0.method_28());
		class131_0 = class131_1;
	}

	internal void method_0()
	{
		foreach (GClass5 item in class154_0.method_8())
		{
			item.method_19(item.method_18() & ~(Enum41.flag_1 | Enum41.flag_2 | Enum41.flag_3));
		}
	}

	internal void method_1()
	{
		Class171.smethod_107(this);
		foreach (GClass5 item in class154_0.method_8())
		{
			string string_ = Class171.smethod_268(this);
			string string_0 = Class171.smethod_268(this);
			while (class154_0.method_8().FindIndex((GClass5 gclass5_0) => Class133.smethod_0(gclass5_0.method_0(), string_0)) != -1)
			{
				string_0 = Class171.smethod_268(this);
			}
			item.method_1(string_);
		}
	}

	internal void method_2()
	{
		uint num = 0u;
		foreach (GClass5 item in class154_0.method_8())
		{
			if (item.method_8() == 0)
			{
				continue;
			}
			if (num == 0)
			{
				Stream stream = Class171.smethod_259(class154_0, (long)item.method_8(), (int)(smethod_5(class154_0.method_28()) - item.method_8()));
				byte[] byte_;
				try
				{
					BinaryReader binaryReader = smethod_6(stream);
					try
					{
						byte_ = smethod_7(binaryReader, (int)smethod_5(stream));
					}
					finally
					{
						if (binaryReader != null)
						{
							smethod_8((IDisposable)binaryReader);
						}
					}
				}
				finally
				{
					if (stream != null)
					{
						smethod_8((IDisposable)stream);
					}
				}
				num = random_0.smethod_1(5u, 40u) * class154_0.method_6().method_3().imethod_19();
				Class171.smethod_429(this, (long)item.method_8(), (long)num);
				smethod_3(class154_0.method_28(), (long)(item.method_8() + num));
				smethod_9(binaryWriter_0, byte_);
			}
			item.method_9(item.method_8() + num);
		}
	}

	internal void method_3()
	{
		foreach (GClass5 item in class154_0.method_8())
		{
			if (item.method_8() == 0 || item.method_6() == 0 || item.method_2() == 0 || (item.method_18() & Enum41.flag_32) != Enum41.flag_32)
			{
				continue;
			}
			Stream stream = Class171.smethod_259(class154_0, (long)item.method_8(), (int)item.method_6());
			try
			{
				BinaryReader binaryReader = smethod_6(stream);
				try
				{
					smethod_3(class154_0.method_28(), (long)item.method_8());
					byte[] array = smethod_7(binaryReader, (int)item.method_6());
					int num = 0;
					Dictionary<long, int> dictionary = new Dictionary<long, int>();
					for (int i = 0; i < array.Length; i++)
					{
						if (i % 16 != 0)
						{
							int num2 = 0;
							while (i + num2 < array.Length && array[i + num2++] == 204)
							{
								num++;
							}
							if (num >= 6 && (i + num) % 16 == 0)
							{
								dictionary.Add(item.method_8() + i, num);
							}
							i += num;
							num = 0;
						}
					}
					foreach (KeyValuePair<long, int> item2 in dictionary)
					{
						Class171.smethod_429(this, item2.Key, (long)item2.Value);
					}
				}
				finally
				{
					if (binaryReader != null)
					{
						smethod_8((IDisposable)binaryReader);
					}
				}
			}
			finally
			{
				if (stream != null)
				{
					smethod_8((IDisposable)stream);
				}
			}
		}
	}

	void IDisposable.Dispose()
	{
		smethod_10(binaryWriter_0);
		class154_0.System.IDisposable.Dispose();
	}

	internal void method_4()
	{
		Class171.smethod_107(this);
		bool flag = class131_0.method_14() && class154_0.method_6().method_3().imethod_49()[5].method_0() != 0 && class154_0.method_6().method_3().imethod_49()[5].method_2() != 0;
		bool flag2 = class131_0.method_20() && Class171.smethod_19(class154_0) && class154_0.method_6().method_3().imethod_11() != 0;
		bool flag3 = Class171.smethod_19(class154_0) && class131_0.method_22();
		int num = 1;
		if (flag)
		{
			num++;
		}
		if (flag2)
		{
			num++;
		}
		if (flag3)
		{
			num++;
		}
		int num2 = smethod_11(random_0, num, 10);
		int num3 = num2 * 40;
		uint num4 = uint.MaxValue;
		foreach (GClass5 item in class154_0.method_8())
		{
			if (item.method_8() != 0 && item.method_8() < num4)
			{
				num4 = item.method_8();
			}
		}
		if (num4 == uint.MaxValue)
		{
			return;
		}
		uint num5 = (uint)(class154_0.method_4().method_0() + 24 + class154_0.method_6().method_1().method_10() + class154_0.method_8().Count * 40);
		uint num6 = num4;
		for (uint num7 = num4 - num5; num7 < num3; num7 += class154_0.method_6().method_3().imethod_18())
		{
			num6 += class154_0.method_6().method_3().imethod_18();
		}
		Stream stream = Class171.smethod_259(class154_0, (long)num4, (int)(smethod_5(class154_0.method_28()) - num4));
		byte[] byte_;
		try
		{
			BinaryReader binaryReader = smethod_6(stream);
			try
			{
				byte_ = smethod_7(binaryReader, (int)smethod_5(stream));
			}
			finally
			{
				if (binaryReader != null)
				{
					smethod_8((IDisposable)binaryReader);
				}
			}
		}
		finally
		{
			if (stream != null)
			{
				smethod_8((IDisposable)stream);
			}
		}
		Class171.smethod_372(this, (long)num5, (long)(num6 - num5));
		smethod_3(class154_0.method_28(), (long)num6);
		smethod_9(binaryWriter_0, byte_);
		uint num8 = 0u;
		uint uint_ = 0u;
		foreach (GClass5 item2 in class154_0.method_8())
		{
			if (item2.method_8() != 0)
			{
				item2.method_9(item2.method_8() + (num6 - num4));
			}
			if (item2.method_8() + item2.method_6() > num8)
			{
				num8 = item2.method_8() + item2.method_6();
				uint_ = item2.method_4() + item2.method_2();
			}
		}
		byte_ = new byte[0];
		if (num8 < smethod_5(class154_0.method_28()))
		{
			Stream stream2 = Class171.smethod_259(class154_0, (long)num8, (int)(smethod_5(class154_0.method_28()) - num8));
			try
			{
				BinaryReader binaryReader2 = smethod_6(stream2);
				try
				{
					byte_ = smethod_7(binaryReader2, (int)smethod_5(stream2));
				}
				finally
				{
					if (binaryReader2 != null)
					{
						smethod_8((IDisposable)binaryReader2);
					}
				}
			}
			finally
			{
				if (stream2 != null)
				{
					smethod_8((IDisposable)stream2);
				}
			}
		}
		uint uint_2 = class154_0.method_6().method_3().imethod_18();
		uint_ = Class171.smethod_199(uint_2, uint_);
		int num9 = smethod_12(random_0, num2);
		int num10 = -1;
		while (flag && (num10 == -1 || num10 == num9))
		{
			num10 = smethod_12(random_0, num2);
		}
		int num11 = -1;
		while (flag2 && (num11 == -1 || num11 == num10 || num11 == num9))
		{
			num11 = smethod_12(random_0, num2);
		}
		int num12 = -1;
		while (flag3 && (num12 == -1 || num12 == num10 || num12 == num9 || num12 == num11))
		{
			num12 = smethod_12(random_0, num2);
		}
		for (int i = 0; i < num2; i++)
		{
			string string_0 = Class171.smethod_268(this);
			while (class154_0.method_8().FindIndex((GClass5 gclass5_0) => Class134.smethod_0(gclass5_0.method_0(), string_0)) != -1)
			{
				string_0 = Class171.smethod_268(this);
			}
			GClass5 gClass = new GClass5();
			gClass.method_1(string_0);
			gClass.method_19(Enum41.flag_33);
			gClass.method_9(num8);
			gClass.method_3(random_0.smethod_1(10u, 100u) * 50);
			gClass.method_5(uint_);
			GClass5 gClass2 = gClass;
			uint uint_3 = class154_0.method_6().method_3().imethod_19();
			uint num13 = Class171.smethod_199(uint_2, gClass2.method_2());
			gClass2.method_7(Class171.smethod_199(uint_3, num13));
			Enum41[] array = new Enum41[4]
			{
				Enum41.flag_34,
				Enum41.flag_32,
				Enum41.flag_28,
				Enum41.flag_2
			};
			for (int j = 0; j < smethod_12(random_0, array.Length); j++)
			{
				Enum41 @enum = array[smethod_12(random_0, array.Length)];
				if ((gClass2.method_18() & @enum) == @enum)
				{
					j--;
				}
				else
				{
					gClass2.method_19(gClass2.method_18() | @enum);
				}
			}
			Class171.smethod_429(this, (long)gClass2.method_8(), (long)gClass2.method_6());
			if (class131_0.method_6() && num9 == i)
			{
				Class171.smethod_41(gClass2, this);
			}
			if (flag && num10 == i)
			{
				Class171.smethod_299(this, gClass2);
			}
			if (flag2 && num11 == i)
			{
				Class171.smethod_279(this, gClass2);
			}
			if (flag3 && num12 == i)
			{
				method_5(gClass2);
			}
			class154_0.method_8().Add(gClass2);
			num8 += gClass2.method_6();
			uint_ += num13;
		}
		GClass5 gClass3 = class154_0.method_8()[class154_0.method_8().Count - 1];
		class154_0.method_6().method_3().imethod_30(Class171.smethod_199(uint_2, gClass3.method_4() + gClass3.method_2()));
		class154_0.method_6().method_1().method_3((ushort)class154_0.method_8().Count);
		smethod_3(class154_0.method_28(), (long)num8);
		smethod_9(binaryWriter_0, byte_);
	}

	private void method_5(GClass5 gclass5_0)
	{
		gclass5_0.method_19(Enum41.flag_32 | Enum41.flag_33 | Enum41.flag_34);
		Class171.smethod_429(this, (long)gclass5_0.method_8(), (long)gclass5_0.method_6());
		Class157 @class = class154_0.method_6().method_3().imethod_49()[9];
		List<uint> list = new List<uint>();
		uint num = (uint)class154_0.method_6().method_3().imethod_17();
		uint num2 = num + gclass5_0.method_4();
		uint num3;
		uint num4;
		uint num5;
		uint num6;
		uint uint_;
		uint uint_2;
		if (class154_0.method_20() == null)
		{
			num3 = num + gclass5_0.method_4() + 24;
			num4 = num3 + random_0.smethod_1(1u, 5u) * 4;
			num5 = num4 + random_0.smethod_1(1u, 5u) * 4;
			num6 = num5 + random_0.smethod_1(1u, 5u) * 4;
			uint_ = 0u;
			uint_2 = 0u;
			num2 = num6 + random_0.smethod_1(2u, 5u) * 4;
		}
		else
		{
			num3 = (uint)class154_0.method_20().method_0();
			num4 = (uint)class154_0.method_20().method_2();
			num5 = (uint)class154_0.method_20().method_4();
			num6 = num + gclass5_0.method_4() + 24;
			uint_2 = class154_0.method_20().method_8();
			uint_ = class154_0.method_20().method_10();
			list.AddRange(Array.ConvertAll(class154_0.method_20().list_0.ToArray(), (ulong ulong_0) => (uint)ulong_0));
		}
		list.Add(num2);
		smethod_3(class154_0.method_28(), (long)(gclass5_0.method_8() + (num2 - num - gclass5_0.method_4())));
		BinaryWriter binaryWriter_ = binaryWriter_0;
		byte[] array = new byte[6];
		smethod_13((Array)array, (RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/);
		smethod_9(binaryWriter_, array);
		@class.method_1(gclass5_0.method_4());
		@class.method_3(24u);
		smethod_3(class154_0.method_28(), (long)gclass5_0.method_8());
		smethod_14(binaryWriter_0, num3);
		smethod_14(binaryWriter_0, num4);
		smethod_14(binaryWriter_0, num5);
		smethod_14(binaryWriter_0, num6);
		smethod_14(binaryWriter_0, uint_2);
		smethod_14(binaryWriter_0, uint_);
		smethod_3(class154_0.method_28(), (long)(gclass5_0.method_8() + (num6 - num - gclass5_0.method_4())));
		foreach (uint item in list)
		{
			smethod_14(binaryWriter_0, item);
		}
		smethod_15(binaryWriter_0, 0);
	}

	internal static T smethod_0<T>(T gparam_0, Delegate48<T> delegate48_0)
	{
		T result = delegate48_0();
		while (result.Equals(gparam_0))
		{
			result = delegate48_0();
		}
		return result;
	}

	internal List<Class132> method_6()
	{
		List<Class132> list = new List<Class132>();
		uint num = random_0.smethod_1(1u, 10u);
		uint num2 = num * class154_0.method_6().method_3().imethod_18();
		uint num3 = (Class171.smethod_19(class154_0) ? (random_0.smethod_1(1u, num + 1) * class154_0.method_6().method_3().imethod_19()) : 0u);
		uint num4 = 0u;
		uint num5 = class154_0.method_8()[0].method_4() + num2;
		foreach (GClass5 item in class154_0.method_8())
		{
			Class132 @class = new Class132(item, num2, num3);
			@class.method_3().method_5(num5);
			uint uint_ = num5 + @class.method_3().method_2();
			uint uint_2 = class154_0.method_6().method_3().imethod_18();
			num5 = Class171.smethod_199(uint_2, uint_);
			if (item.method_6() != 0)
			{
				GClass5 gClass = @class.method_3();
				gClass.method_9(gClass.method_8() + num4);
				num4 += num3;
			}
			list.Add(@class);
		}
		GClass5 gClass2 = new GClass5();
		gClass2.method_19(Enum41.flag_33);
		gClass2.method_5(class154_0.method_8()[0].method_4());
		gClass2.method_3(num2);
		gClass2.method_1(Class171.smethod_268(this));
		list.Insert(0, new Class132(gClass2, 0u, 0u));
		return list;
	}

	internal void method_7(List<Class132> list_0)
	{
		if (class154_0.method_10() == null)
		{
			return;
		}
		BinaryWriter binaryWriter_ = smethod_4(class154_0.method_28());
		smethod_3(class154_0.method_28(), Class171.smethod_134(class154_0, class154_0.method_6().method_3().imethod_49()[1].method_0()));
		foreach (Class160 item in class154_0.method_10().list_0)
		{
			smethod_14(binaryWriter_, Class171.smethod_33((IEnumerable<Class132>)list_0, item.method_0()));
			Stream stream_ = class154_0.method_28();
			smethod_3(stream_, smethod_16(stream_) + 8L);
			smethod_14(binaryWriter_, Class171.smethod_33((IEnumerable<Class132>)list_0, item.method_4()));
			smethod_14(binaryWriter_, Class171.smethod_33((IEnumerable<Class132>)list_0, item.method_6()));
			long long_ = smethod_16(class154_0.method_28());
			smethod_3(class154_0.method_28(), Class171.smethod_134(class154_0, item.method_0()));
			foreach (Class164 item2 in item.method_8())
			{
				if (!item2.method_7())
				{
					if (!Class171.smethod_19(class154_0))
					{
						ulong ulong_;
						item2.method_1(ulong_ = Class171.smethod_33((IEnumerable<Class132>)list_0, (uint)item2.method_0()));
						smethod_17(binaryWriter_, ulong_);
					}
					else
					{
						ulong ulong_;
						item2.method_1(ulong_ = Class171.smethod_33((IEnumerable<Class132>)list_0, (uint)item2.method_0()));
						smethod_14(binaryWriter_, (uint)ulong_);
					}
				}
				else
				{
					Stream stream_2 = class154_0.method_28();
					smethod_3(stream_2, smethod_16(stream_2) + (Class171.smethod_19(class154_0) ? 4 : 8));
				}
			}
			if (item.method_6() != item.method_0())
			{
				smethod_3(class154_0.method_28(), Class171.smethod_134(class154_0, item.method_6()));
				foreach (Class164 item3 in item.method_10())
				{
					if (!item3.method_7())
					{
						if (Class171.smethod_19(class154_0))
						{
							ulong ulong_;
							item3.method_1(ulong_ = Class171.smethod_33((IEnumerable<Class132>)list_0, (uint)item3.method_0()));
							smethod_14(binaryWriter_, (uint)ulong_);
						}
						else
						{
							ulong ulong_;
							item3.method_1(ulong_ = Class171.smethod_33((IEnumerable<Class132>)list_0, (uint)item3.method_0()));
							smethod_17(binaryWriter_, ulong_);
						}
					}
					else
					{
						Stream stream_3 = class154_0.method_28();
						smethod_3(stream_3, smethod_16(stream_3) + (Class171.smethod_19(class154_0) ? 4 : 8));
					}
				}
			}
			item.method_1(Class171.smethod_33((IEnumerable<Class132>)list_0, item.method_0()));
			item.method_5(Class171.smethod_33((IEnumerable<Class132>)list_0, item.method_4()));
			item.method_7(Class171.smethod_33((IEnumerable<Class132>)list_0, item.method_6()));
			smethod_3(class154_0.method_28(), long_);
		}
	}

	internal void method_8(List<Class132> list_0)
	{
		if (class154_0.method_25() == null)
		{
			return;
		}
		BinaryWriter binaryWriter_ = smethod_4(class154_0.method_28());
		smethod_3(class154_0.method_28(), Class171.smethod_134(class154_0, class154_0.method_6().method_3().imethod_49()[3].method_0()));
		foreach (Class140 item in class154_0.method_25().list_0)
		{
			uint uint_;
			item.method_1(uint_ = Class171.smethod_33((IEnumerable<Class132>)list_0, item.method_0()));
			smethod_14(binaryWriter_, uint_);
			item.method_3(uint_ = Class171.smethod_33((IEnumerable<Class132>)list_0, item.method_2()));
			smethod_14(binaryWriter_, uint_);
			item.method_5(uint_ = Class171.smethod_33((IEnumerable<Class132>)list_0, item.method_4()));
			smethod_14(binaryWriter_, uint_);
		}
	}

	internal void method_9(List<Class132> list_0)
	{
		if (class154_0.method_16() == null)
		{
			return;
		}
		BinaryReader binaryReader_ = smethod_6(class154_0.method_28());
		BinaryWriter binaryWriter_ = smethod_4(class154_0.method_28());
		long num = Class171.smethod_134(class154_0, class154_0.method_6().method_3().imethod_49()[5].method_0());
		ulong num2 = class154_0.method_6().method_3().imethod_17();
		foreach (Class145 item in class154_0.method_16().list_0)
		{
			smethod_3(class154_0.method_28(), num);
			smethod_14(binaryWriter_, Class171.smethod_33((IEnumerable<Class132>)list_0, item.method_0()));
			foreach (Class144 item2 in item.list_0)
			{
				smethod_3(class154_0.method_28(), Class171.smethod_134(class154_0, item.method_0() + item2.method_0()));
				if (item2.method_2() == GEnum0.HighLow)
				{
					uint num3 = smethod_18(binaryReader_);
					Stream stream_ = class154_0.method_28();
					smethod_3(stream_, smethod_16(stream_) - 4L);
					smethod_14(binaryWriter_, (uint)(int)num2 + Class171.smethod_33((IEnumerable<Class132>)list_0, num3 - (uint)(int)num2));
				}
				else if (item2.method_2() == GEnum0.Dir64)
				{
					ulong num4 = smethod_19(binaryReader_);
					Stream stream_2 = class154_0.method_28();
					smethod_3(stream_2, smethod_16(stream_2) - 8L);
					smethod_17(binaryWriter_, num2 + Class171.smethod_33((IEnumerable<Class132>)list_0, (uint)(num4 - num2)));
				}
			}
			item.method_1(Class171.smethod_33((IEnumerable<Class132>)list_0, item.method_0()));
			num += item.method_2();
		}
	}

	[CompilerGenerated]
	internal int method_10()
	{
		return smethod_12(random_0, 53);
	}

	[CompilerGenerated]
	internal uint method_11()
	{
		return random_0.smethod_0();
	}

	[CompilerGenerated]
	internal uint method_12()
	{
		return random_0.smethod_0();
	}

	[CompilerGenerated]
	internal uint method_13()
	{
		return random_0.smethod_0();
	}

	[CompilerGenerated]
	internal uint method_14()
	{
		return random_0.smethod_0();
	}

	[CompilerGenerated]
	internal uint method_15()
	{
		return random_0.smethod_0();
	}

	[CompilerGenerated]
	internal uint method_16()
	{
		return random_0.smethod_0();
	}

	[CompilerGenerated]
	internal uint method_17()
	{
		return random_0.smethod_0();
	}

	static Random smethod_1()
	{
		return new Random();
	}

	static MemoryStream smethod_2()
	{
		return new MemoryStream();
	}

	static void smethod_3(Stream stream_0, long long_0)
	{
		stream_0.Position = long_0;
	}

	static BinaryWriter smethod_4(Stream stream_0)
	{
		return new BinaryWriter(stream_0);
	}

	static long smethod_5(Stream stream_0)
	{
		return stream_0.Length;
	}

	static BinaryReader smethod_6(Stream stream_0)
	{
		return new BinaryReader(stream_0);
	}

	static byte[] smethod_7(BinaryReader binaryReader_0, int int_0)
	{
		return binaryReader_0.ReadBytes(int_0);
	}

	static void smethod_8(IDisposable idisposable_0)
	{
		idisposable_0.Dispose();
	}

	static void smethod_9(BinaryWriter binaryWriter_1, byte[] byte_0)
	{
		binaryWriter_1.Write(byte_0);
	}

	static void smethod_10(BinaryWriter binaryWriter_1)
	{
		binaryWriter_1.Close();
	}

	static int smethod_11(Random random_1, int int_0, int int_1)
	{
		return random_1.Next(int_0, int_1);
	}

	static int smethod_12(Random random_1, int int_0)
	{
		return random_1.Next(int_0);
	}

	static void smethod_13(Array array_0, RuntimeFieldHandle runtimeFieldHandle_0)
	{
		RuntimeHelpers.InitializeArray(array_0, runtimeFieldHandle_0);
	}

	static void smethod_14(BinaryWriter binaryWriter_1, uint uint_0)
	{
		binaryWriter_1.Write(uint_0);
	}

	static void smethod_15(BinaryWriter binaryWriter_1, int int_0)
	{
		binaryWriter_1.Write(int_0);
	}

	static long smethod_16(Stream stream_0)
	{
		return stream_0.Position;
	}

	static void smethod_17(BinaryWriter binaryWriter_1, ulong ulong_0)
	{
		binaryWriter_1.Write(ulong_0);
	}

	static uint smethod_18(BinaryReader binaryReader_0)
	{
		return binaryReader_0.ReadUInt32();
	}

	static ulong smethod_19(BinaryReader binaryReader_0)
	{
		return binaryReader_0.ReadUInt64();
	}
}
