using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;

internal sealed class Class167
{
	[CompilerGenerated]
	private ulong ulong_0;

	[CompilerGenerated]
	private ulong ulong_1;

	[CompilerGenerated]
	private ulong ulong_2;

	[CompilerGenerated]
	private ulong ulong_3;

	[CompilerGenerated]
	private uint uint_0;

	[CompilerGenerated]
	private uint uint_1;

	public List<ulong> list_0 = new List<ulong>();

	[SpecialName]
	[CompilerGenerated]
	public ulong method_0()
	{
		return ulong_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_1(ulong ulong_4)
	{
		ulong_0 = ulong_4;
	}

	[SpecialName]
	[CompilerGenerated]
	public ulong method_2()
	{
		return ulong_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_3(ulong ulong_4)
	{
		ulong_1 = ulong_4;
	}

	[SpecialName]
	[CompilerGenerated]
	public ulong method_4()
	{
		return ulong_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_5(ulong ulong_4)
	{
		ulong_2 = ulong_4;
	}

	[SpecialName]
	[CompilerGenerated]
	public ulong method_6()
	{
		return ulong_3;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_7(ulong ulong_4)
	{
		ulong_3 = ulong_4;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint method_8()
	{
		return uint_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_9(uint uint_2)
	{
		uint_0 = uint_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint method_10()
	{
		return uint_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_11(uint uint_2)
	{
		uint_1 = uint_2;
	}

	internal Class167(Class5 class5_0, Class154 class154_0)
	{
		method_1(Class171.smethod_19(class154_0) ? smethod_1((BinaryReader)class5_0) : smethod_0((BinaryReader)class5_0));
		method_3(Class171.smethod_19(class154_0) ? smethod_1((BinaryReader)class5_0) : smethod_0((BinaryReader)class5_0));
		method_5(Class171.smethod_19(class154_0) ? smethod_1((BinaryReader)class5_0) : smethod_0((BinaryReader)class5_0));
		method_7(Class171.smethod_19(class154_0) ? smethod_1((BinaryReader)class5_0) : smethod_0((BinaryReader)class5_0));
		method_9(smethod_1((BinaryReader)class5_0));
		method_11(smethod_1((BinaryReader)class5_0));
		long num = Class171.smethod_64(class154_0, method_6());
		if (num != -1L)
		{
			Class171.smethod_156(class5_0, num);
			ulong item;
			while ((item = ((!Class171.smethod_19(class154_0)) ? smethod_0((BinaryReader)class5_0) : smethod_1((BinaryReader)class5_0))) != 0L)
			{
				list_0.Add(item);
			}
		}
	}

	static ulong smethod_0(BinaryReader binaryReader_0)
	{
		return binaryReader_0.ReadUInt64();
	}

	static uint smethod_1(BinaryReader binaryReader_0)
	{
		return binaryReader_0.ReadUInt32();
	}
}
