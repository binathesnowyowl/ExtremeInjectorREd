using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;

internal sealed class Class151
{
	public List<string> list_0 = new List<string>();

	public List<Class152> list_1 = new List<Class152>();

	[CompilerGenerated]
	private uint uint_0;

	[CompilerGenerated]
	private uint uint_1;

	[CompilerGenerated]
	private ushort ushort_0;

	[CompilerGenerated]
	private ushort ushort_1;

	[CompilerGenerated]
	private uint uint_2;

	[CompilerGenerated]
	private uint uint_3;

	[CompilerGenerated]
	private uint uint_4;

	[CompilerGenerated]
	private uint uint_5;

	[CompilerGenerated]
	private uint uint_6;

	[CompilerGenerated]
	private uint uint_7;

	[CompilerGenerated]
	private uint uint_8;

	[SpecialName]
	[CompilerGenerated]
	public void method_0(uint uint_9)
	{
		uint_0 = uint_9;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_1(uint uint_9)
	{
		uint_1 = uint_9;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_2(ushort ushort_2)
	{
		ushort_0 = ushort_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_3(ushort ushort_2)
	{
		ushort_1 = ushort_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_4(uint uint_9)
	{
		uint_2 = uint_9;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint method_5()
	{
		return uint_3;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_6(uint uint_9)
	{
		uint_3 = uint_9;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint method_7()
	{
		return uint_4;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_8(uint uint_9)
	{
		uint_4 = uint_9;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint method_9()
	{
		return uint_5;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_10(uint uint_9)
	{
		uint_5 = uint_9;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint method_11()
	{
		return uint_6;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_12(uint uint_9)
	{
		uint_6 = uint_9;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint method_13()
	{
		return uint_7;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_14(uint uint_9)
	{
		uint_7 = uint_9;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint method_15()
	{
		return uint_8;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_16(uint uint_9)
	{
		uint_8 = uint_9;
	}

	internal Class151(Class5 class5_0, Class154 class154_0, Class157 class157_0)
	{
		method_0(smethod_0((BinaryReader)class5_0));
		method_1(smethod_0((BinaryReader)class5_0));
		method_2(smethod_1((BinaryReader)class5_0));
		method_3(smethod_1((BinaryReader)class5_0));
		method_4(smethod_0((BinaryReader)class5_0));
		method_6(smethod_0((BinaryReader)class5_0));
		method_8(smethod_0((BinaryReader)class5_0));
		method_10(smethod_0((BinaryReader)class5_0));
		method_12(smethod_0((BinaryReader)class5_0));
		method_14(smethod_0((BinaryReader)class5_0));
		method_16(smethod_0((BinaryReader)class5_0));
		long num = Class171.smethod_134(class154_0, method_13());
		long num2 = Class171.smethod_134(class154_0, method_15());
		long num3 = Class171.smethod_134(class154_0, method_11());
		if (num == -1L || num2 == -1L || num3 == -1L || !class5_0.imethod_0(num) || !class5_0.imethod_0(num2) || !class5_0.imethod_0(num3))
		{
			return;
		}
		Class171.smethod_156(class5_0, num);
		bool[] array = new bool[method_7()];
		for (uint num4 = 0u; num4 < method_9(); num4++)
		{
			Class171.smethod_156(class5_0, num + num4 * 4);
			long num5 = Class171.smethod_134(class154_0, smethod_0((BinaryReader)class5_0));
			if (num5 == -1L || !class5_0.imethod_0(num5))
			{
				continue;
			}
			Class171.smethod_156(class5_0, num5);
			string text = Class171.smethod_397(class5_0);
			list_0.Add(text);
			Class171.smethod_156(class5_0, num2 + num4 * 2);
			ushort num6 = smethod_1((BinaryReader)class5_0);
			Class171.smethod_156(class5_0, num3 + num6 * 4);
			uint num7 = smethod_0((BinaryReader)class5_0);
			Class153 @class = null;
			long num8 = -1L;
			if (num7 >= class157_0.method_0() && num7 < class157_0.method_0() + class157_0.method_2())
			{
				num8 = smethod_3(smethod_2((BinaryReader)class5_0));
				long long_ = Class171.smethod_134(class154_0, num7);
				Class171.smethod_156(class5_0, long_);
				@class = new Class153();
				string string_ = Class171.smethod_397(class5_0);
				@class.method_1(smethod_6(smethod_5(string_, 0, smethod_4(string_, '.')), Class178.smethod_0(10075)));
				int num9 = smethod_4(string_, '.') + 1;
				string text2 = smethod_5(string_, num9, smethod_7(string_) - num9);
				if (smethod_8(string_, Class178.smethod_0(10084)))
				{
					@class.method_5(ushort.Parse(smethod_9(text2, 1)));
				}
				else
				{
					@class.method_7(text2);
					@class.method_3(bool_1: true);
				}
			}
			if (num8 != -1L)
			{
				Class171.smethod_156(class5_0, num8);
			}
			array[num6] = true;
			Class152 class2 = new Class152();
			class2.method_1(bool_1: true);
			class2.method_5(text);
			class2.method_3((ushort)(num6 + method_5()));
			class2.method_7(num7);
			class2.method_9(@class);
			Class152 item = class2;
			list_1.Add(item);
		}
		for (uint num10 = 0u; num10 < method_7(); num10++)
		{
			if (!array[num10])
			{
				Class171.smethod_156(class5_0, num3 + num10 * 4);
				uint num11 = smethod_0((BinaryReader)class5_0);
				Class152 class3 = new Class152();
				class3.method_3((ushort)(num10 + method_5()));
				class3.method_7(num11);
				Class152 item2 = class3;
				list_1.Add(item2);
			}
		}
	}

	static uint smethod_0(BinaryReader binaryReader_0)
	{
		return binaryReader_0.ReadUInt32();
	}

	static ushort smethod_1(BinaryReader binaryReader_0)
	{
		return binaryReader_0.ReadUInt16();
	}

	static Stream smethod_2(BinaryReader binaryReader_0)
	{
		return binaryReader_0.BaseStream;
	}

	static long smethod_3(Stream stream_0)
	{
		return stream_0.Position;
	}

	static int smethod_4(string string_0, char char_0)
	{
		return string_0.LastIndexOf(char_0);
	}

	static string smethod_5(string string_0, int int_0, int int_1)
	{
		return string_0.Substring(int_0, int_1);
	}

	static string smethod_6(string string_0, string string_1)
	{
		return string_0 + string_1;
	}

	static int smethod_7(string string_0)
	{
		return string_0.Length;
	}

	static bool smethod_8(string string_0, string string_1)
	{
		return string_0.Contains(string_1);
	}

	static string smethod_9(string string_0, int int_0)
	{
		return string_0.Substring(int_0);
	}
}
