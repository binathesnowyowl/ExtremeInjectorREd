using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential, Pack = 1)]
internal struct Struct26
{
	[StructLayout(LayoutKind.Sequential, Size = 16)]
	[UnsafeValueType]
	[CompilerGenerated]
	public struct Struct27
	{
		public sbyte sbyte_0;
	}

	public int int_0;

	public int int_1;

	public Struct27 struct27_0;

	public int int_2;

	public Struct24 struct24_0;

	public ulong ulong_0;

	public long long_0;

	public uint uint_0;

	[SpecialName]
	public unsafe string method_0()
	{
		fixed (sbyte* pSbyte_ = &struct27_0.sbyte_0)
		{
			return smethod_0(pSbyte_);
		}
	}

	unsafe static string smethod_0(sbyte* pSbyte_0)
	{
		return new string(pSbyte_0);
	}
}
