using System.IO;

internal class Class5 : BinaryReader, Interface0
{
	private Interface0 interface0_0;

	public Class5(Stream stream_0)
		: base(stream_0)
	{
		interface0_0 = stream_0 as Interface0;
	}

	public bool imethod_0(long long_0)
	{
		if (interface0_0 != null)
		{
			return interface0_0.imethod_0(long_0);
		}
		if (long_0 <= 0L)
		{
			return false;
		}
		return long_0 <= smethod_1(smethod_0((BinaryReader)this));
	}

	static Stream smethod_0(BinaryReader binaryReader_0)
	{
		return binaryReader_0.BaseStream;
	}

	static long smethod_1(Stream stream_0)
	{
		return stream_0.Length;
	}
}
