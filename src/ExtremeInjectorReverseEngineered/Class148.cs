using System;
using System.Collections.Generic;
using System.IO;

internal class Class148
{
	public GClass0<string, List<string>> gclass0_0 = new GClass0<string, List<string>>(smethod_0());

	public List<Class160> list_0 = new List<Class160>();

	protected List<string> this[string string_0]
	{
		get
		{
			return gclass0_0[string_0];
		}
	}

	public Class148()
	{
	}

	internal Class148(Class5 class5_0, Class154 class154_0)
	{
		while (true)
		{
			Class160 @class = new Class160();
			@class.method_1(smethod_1((BinaryReader)class5_0));
			@class.method_2(smethod_1((BinaryReader)class5_0));
			@class.method_3(smethod_1((BinaryReader)class5_0));
			@class.method_5(smethod_1((BinaryReader)class5_0));
			@class.method_7(smethod_1((BinaryReader)class5_0));
			if (@class.method_0() == 0)
			{
				@class.method_1(@class.method_6());
			}
			if (@class.method_0() == 0)
			{
				break;
			}
			long num = Class171.smethod_134(class154_0, @class.method_0());
			long num2 = Class171.smethod_134(class154_0, @class.method_4());
			long long_ = smethod_3(smethod_2((BinaryReader)class5_0));
			if (num == -1L || num2 == -1L || !class5_0.imethod_0(num) || !class5_0.imethod_0(num2))
			{
				break;
			}
			Class171.smethod_156(class5_0, num2);
			string text = Class171.smethod_397(class5_0);
			@class.method_13(text);
			Class171.smethod_156(class5_0, num);
			List<Class164> collection = Class171.smethod_161(class5_0, this, class154_0);
			@class.method_8().AddRange(collection);
			if (@class.method_0() == @class.method_6())
			{
				@class.method_10().AddRange(collection);
			}
			else
			{
				num = Class171.smethod_134(class154_0, @class.method_6());
				Class171.smethod_156(class5_0, num);
				if (num != -1L)
				{
					@class.method_10().AddRange(Class171.smethod_161(class5_0, this, class154_0));
				}
			}
			if (!gclass0_0.imethod_6(text))
			{
				gclass0_0.imethod_0(text, new List<string>(Class171.smethod_405(text, (IEnumerable<Class164>)@class.method_8(), this)));
			}
			else
			{
				gclass0_0[text].AddRange(Class171.smethod_405(text, (IEnumerable<Class164>)@class.method_8(), this));
			}
			list_0.Add(@class);
			Class171.smethod_156(class5_0, long_);
		}
	}

	static StringComparer smethod_0()
	{
		return StringComparer.OrdinalIgnoreCase;
	}

	static uint smethod_1(BinaryReader binaryReader_0)
	{
		return binaryReader_0.ReadUInt32();
	}

	static Stream smethod_2(BinaryReader binaryReader_0)
	{
		return binaryReader_0.BaseStream;
	}

	static long smethod_3(Stream stream_0)
	{
		return stream_0.Position;
	}
}
