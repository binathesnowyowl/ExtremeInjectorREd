using System.Collections.Generic;
using System.IO;

internal sealed class Class149 : Class148
{
	internal Class149(Class5 class5_0, Class154 class154_0)
	{
		while (true)
		{
			uint num = smethod_4((BinaryReader)class5_0);
			uint uint_ = smethod_4((BinaryReader)class5_0);
			Class171.smethod_213(class5_0, 8);
			uint num2 = smethod_4((BinaryReader)class5_0);
			num2 = (uint)((num != 0) ? num2 : (num2 - class154_0.method_6().method_3().imethod_17()));
			if (num2 != 0)
			{
				long num3 = Class171.smethod_134(class154_0, num2);
				long num4 = Class171.smethod_134(class154_0, uint_);
				Class171.smethod_213(class5_0, 12);
				long long_ = smethod_6(smethod_5((BinaryReader)class5_0));
				if (num3 != -1L && num4 != -1L && class5_0.imethod_0(num3) && class5_0.imethod_0(num4))
				{
					Class171.smethod_156(class5_0, num4);
					string text = Class171.smethod_397(class5_0);
					Class171.smethod_156(class5_0, num3);
					List<Class164> ienumerable_ = Class171.smethod_161(class5_0, (Class148)this, class154_0);
					if (gclass0_0.imethod_6(text))
					{
						gclass0_0[text].AddRange(Class171.smethod_405(text, (IEnumerable<Class164>)ienumerable_, (Class148)this));
					}
					else
					{
						gclass0_0.imethod_0(text, new List<string>(Class171.smethod_405(text, (IEnumerable<Class164>)ienumerable_, (Class148)this)));
					}
					Class171.smethod_156(class5_0, long_);
					continue;
				}
				break;
			}
			break;
		}
	}

	static uint smethod_4(BinaryReader binaryReader_0)
	{
		return binaryReader_0.ReadUInt32();
	}

	static Stream smethod_5(BinaryReader binaryReader_0)
	{
		return binaryReader_0.BaseStream;
	}

	static long smethod_6(Stream stream_0)
	{
		return stream_0.Position;
	}
}
