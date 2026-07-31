using System.Collections.Generic;
using System.IO;

internal sealed class Class146
{
	public List<Class145> list_0 = new List<Class145>();

	public Class146()
	{
		list_0 = new List<Class145>();
	}

	public Class146(Class5 class5_0, Class154 class154_0)
	{
		uint num = 0u;
		Class145 class2;
		for (uint num2 = class154_0.method_6().method_3().imethod_49()[5].method_2(); num < num2; num += class2.method_2())
		{
			Class145 @class = new Class145();
			@class.method_1(smethod_0((BinaryReader)class5_0));
			@class.method_3(smethod_0((BinaryReader)class5_0));
			class2 = @class;
			if (class2.method_2() != 0)
			{
				uint num3 = (class2.method_2() - 8) / 2;
				if (smethod_2(smethod_1((BinaryReader)class5_0)) + num3 * 2 < smethod_3(smethod_1((BinaryReader)class5_0)))
				{
					for (int i = 0; i < num3; i++)
					{
						ushort num4 = smethod_4((BinaryReader)class5_0);
						List<Class144> list = class2.list_0;
						Class144 class3 = new Class144();
						class3.method_1(num4 & 0xFFFu);
						class3.method_3((GEnum0)(num4 >> 12));
						list.Add(class3);
					}
					list_0.Add(class2);
					continue;
				}
				break;
			}
			break;
		}
	}

	static uint smethod_0(BinaryReader binaryReader_0)
	{
		return binaryReader_0.ReadUInt32();
	}

	static Stream smethod_1(BinaryReader binaryReader_0)
	{
		return binaryReader_0.BaseStream;
	}

	static long smethod_2(Stream stream_0)
	{
		return stream_0.Position;
	}

	static long smethod_3(Stream stream_0)
	{
		return stream_0.Length;
	}

	static ushort smethod_4(BinaryReader binaryReader_0)
	{
		return binaryReader_0.ReadUInt16();
	}
}
