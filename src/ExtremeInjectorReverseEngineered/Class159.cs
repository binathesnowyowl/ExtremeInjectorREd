using System.IO;
using System.Runtime.CompilerServices;

internal sealed class Class159
{
	[CompilerGenerated]
	private Enum40 enum40_0;

	[CompilerGenerated]
	private ushort ushort_0;

	[CompilerGenerated]
	private uint uint_0;

	[CompilerGenerated]
	private uint uint_1;

	[CompilerGenerated]
	private uint uint_2;

	[CompilerGenerated]
	private ushort ushort_1;

	[CompilerGenerated]
	private Enum36 enum36_0;

	[SpecialName]
	[CompilerGenerated]
	public Enum40 method_0()
	{
		return enum40_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_1(Enum40 enum40_1)
	{
		enum40_0 = enum40_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public ushort method_2()
	{
		return ushort_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_3(ushort ushort_2)
	{
		ushort_0 = ushort_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint method_4()
	{
		return uint_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_5(uint uint_3)
	{
		uint_0 = uint_3;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint method_6()
	{
		return uint_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_7(uint uint_3)
	{
		uint_1 = uint_3;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint method_8()
	{
		return uint_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_9(uint uint_3)
	{
		uint_2 = uint_3;
	}

	[SpecialName]
	[CompilerGenerated]
	public ushort method_10()
	{
		return ushort_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_11(ushort ushort_2)
	{
		ushort_1 = ushort_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public Enum36 method_12()
	{
		return enum36_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_13(Enum36 enum36_1)
	{
		enum36_0 = enum36_1;
	}

	public Class159()
	{
	}

	public Class159(BinaryReader binaryReader_0)
	{
		method_1((Enum40)smethod_0(binaryReader_0));
		method_3(smethod_0(binaryReader_0));
		method_5(smethod_1(binaryReader_0));
		method_7(smethod_1(binaryReader_0));
		method_9(smethod_1(binaryReader_0));
		method_11(smethod_0(binaryReader_0));
		method_13((Enum36)smethod_0(binaryReader_0));
	}

	static ushort smethod_0(BinaryReader binaryReader_0)
	{
		return binaryReader_0.ReadUInt16();
	}

	static uint smethod_1(BinaryReader binaryReader_0)
	{
		return binaryReader_0.ReadUInt32();
	}
}
