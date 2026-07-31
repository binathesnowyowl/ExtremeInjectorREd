using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;

public sealed class GClass5
{
	[CompilerGenerated]
	private string string_0;

	[CompilerGenerated]
	private uint uint_0;

	[CompilerGenerated]
	private uint uint_1;

	[CompilerGenerated]
	private uint uint_2;

	[CompilerGenerated]
	private uint uint_3;

	[CompilerGenerated]
	private uint uint_4;

	[CompilerGenerated]
	private uint uint_5;

	[CompilerGenerated]
	private ushort ushort_0;

	[CompilerGenerated]
	private ushort ushort_1;

	[CompilerGenerated]
	private Enum41 enum41_0;

	[SpecialName]
	[CompilerGenerated]
	public string method_0()
	{
		return string_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_1(string string_1)
	{
		string_0 = string_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint method_2()
	{
		return uint_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_3(uint uint_6)
	{
		uint_0 = uint_6;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint method_4()
	{
		return uint_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_5(uint uint_6)
	{
		uint_1 = uint_6;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint method_6()
	{
		return uint_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_7(uint uint_6)
	{
		uint_2 = uint_6;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint method_8()
	{
		return uint_3;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_9(uint uint_6)
	{
		uint_3 = uint_6;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint method_10()
	{
		return uint_4;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_11(uint uint_6)
	{
		uint_4 = uint_6;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint method_12()
	{
		return uint_5;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_13(uint uint_6)
	{
		uint_5 = uint_6;
	}

	[SpecialName]
	[CompilerGenerated]
	public ushort method_14()
	{
		return ushort_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_15(ushort ushort_2)
	{
		ushort_0 = ushort_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public ushort method_16()
	{
		return ushort_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_17(ushort ushort_2)
	{
		ushort_1 = ushort_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public Enum41 method_18()
	{
		return enum41_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_19(Enum41 enum41_1)
	{
		enum41_0 = enum41_1;
	}

	public GClass5()
	{
	}

	public GClass5(BinaryReader binaryReader_0)
	{
		byte[] ienumerable_ = smethod_0(binaryReader_0, 8);
		method_1(Class171.smethod_185((IEnumerable<byte>)ienumerable_));
		method_3(smethod_1(binaryReader_0));
		method_5(smethod_1(binaryReader_0));
		method_7(smethod_1(binaryReader_0));
		method_9(smethod_1(binaryReader_0));
		method_11(smethod_1(binaryReader_0));
		method_13(smethod_1(binaryReader_0));
		method_15(smethod_2(binaryReader_0));
		method_17(smethod_2(binaryReader_0));
		method_19((Enum41)smethod_1(binaryReader_0));
	}

	static byte[] smethod_0(BinaryReader binaryReader_0, int int_0)
	{
		return binaryReader_0.ReadBytes(int_0);
	}

	static uint smethod_1(BinaryReader binaryReader_0)
	{
		return binaryReader_0.ReadUInt32();
	}

	static ushort smethod_2(BinaryReader binaryReader_0)
	{
		return binaryReader_0.ReadUInt16();
	}
}
