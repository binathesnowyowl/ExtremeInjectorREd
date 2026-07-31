using System.IO;
using System.Runtime.CompilerServices;

internal sealed class Class142
{
	[CompilerGenerated]
	private uint uint_0;

	[CompilerGenerated]
	private ushort ushort_0;

	[CompilerGenerated]
	private ushort ushort_1;

	[CompilerGenerated]
	private Class157 class157_0;

	[CompilerGenerated]
	private Enum35 enum35_0;

	[CompilerGenerated]
	private uint uint_1;

	[CompilerGenerated]
	private Class157 class157_1;

	[CompilerGenerated]
	private Class157 class157_2;

	[CompilerGenerated]
	private Class157 class157_3;

	[CompilerGenerated]
	private Class157 class157_4;

	[CompilerGenerated]
	private Class157 class157_5;

	[CompilerGenerated]
	private Class157 class157_6;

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
	public void method_4(Class157 class157_7)
	{
		class157_0 = class157_7;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_5(Enum35 enum35_1)
	{
		enum35_0 = enum35_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_6(uint uint_2)
	{
		uint_1 = uint_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_7(Class157 class157_7)
	{
		class157_1 = class157_7;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_8(Class157 class157_7)
	{
		class157_2 = class157_7;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_9(Class157 class157_7)
	{
		class157_3 = class157_7;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_10(Class157 class157_7)
	{
		class157_4 = class157_7;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_11(Class157 class157_7)
	{
		class157_5 = class157_7;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_12(Class157 class157_7)
	{
		class157_6 = class157_7;
	}

	public Class142()
	{
	}

	internal Class142(Class5 class5_0)
	{
		method_1(smethod_0((BinaryReader)class5_0));
		method_2(smethod_1((BinaryReader)class5_0));
		method_3(smethod_1((BinaryReader)class5_0));
		method_4(new Class157(class5_0));
		method_5((Enum35)smethod_0((BinaryReader)class5_0));
		method_6(smethod_0((BinaryReader)class5_0));
		method_7(new Class157(class5_0));
		method_8(new Class157(class5_0));
		method_9(new Class157(class5_0));
		method_10(new Class157(class5_0));
		method_11(new Class157(class5_0));
		method_12(new Class157(class5_0));
	}

	static uint smethod_0(BinaryReader binaryReader_0)
	{
		return binaryReader_0.ReadUInt32();
	}

	static ushort smethod_1(BinaryReader binaryReader_0)
	{
		return binaryReader_0.ReadUInt16();
	}
}
