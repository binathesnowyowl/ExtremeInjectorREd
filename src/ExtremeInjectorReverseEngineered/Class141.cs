using System.Collections.Generic;
using System.IO;

internal sealed class Class141
{
	public List<Class140> list_0 = new List<Class140>();

	internal Class141(Class5 class5_0, Class157 class157_0)
	{
		for (int i = 0; i < class157_0.method_2() / 12; i++)
		{
			List<Class140> list = list_0;
			Class140 @class = new Class140();
			@class.method_1(smethod_0((BinaryReader)class5_0));
			@class.method_3(smethod_0((BinaryReader)class5_0));
			@class.method_5(smethod_0((BinaryReader)class5_0));
			list.Add(@class);
		}
	}

	static uint smethod_0(BinaryReader binaryReader_0)
	{
		return binaryReader_0.ReadUInt32();
	}
}
