using System.IO;
using System.Runtime.CompilerServices;

internal sealed class Class157
{
	[CompilerGenerated]
	private uint uint_0;

	[CompilerGenerated]
	private uint uint_1;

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
	public uint method_2()
	{
		return uint_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_3(uint uint_2)
	{
		uint_1 = uint_2;
	}

	public Class157()
	{
	}

	public Class157(BinaryReader binaryReader_0)
	{
		method_1(smethod_0(binaryReader_0));
		method_3(smethod_0(binaryReader_0));
	}

	static uint smethod_0(BinaryReader binaryReader_0)
	{
		return binaryReader_0.ReadUInt32();
	}
}
