using System.IO;
using System.Text;

internal sealed class Class165
{
	internal Class154 class154_0;

	internal BinaryWriter binaryWriter_0;

	internal Stream stream_0;

	public Class165(Class154 class154_1)
	{
		class154_0 = class154_1;
	}

	internal void method_0()
	{
		foreach (GClass5 item in class154_0.method_8())
		{
			smethod_3(binaryWriter_0, smethod_2(smethod_0(), smethod_1(item.method_0(), 8, '\0')));
			smethod_4(binaryWriter_0, item.method_2());
			smethod_4(binaryWriter_0, item.method_4());
			smethod_4(binaryWriter_0, item.method_6());
			smethod_4(binaryWriter_0, item.method_8());
			smethod_4(binaryWriter_0, item.method_10());
			smethod_4(binaryWriter_0, item.method_12());
			smethod_5(binaryWriter_0, item.method_14());
			smethod_5(binaryWriter_0, item.method_16());
			smethod_4(binaryWriter_0, (uint)item.method_18());
		}
	}

	static Encoding smethod_0()
	{
		return Encoding.ASCII;
	}

	static string smethod_1(string string_0, int int_0, char char_0)
	{
		return string_0.PadRight(int_0, char_0);
	}

	static byte[] smethod_2(Encoding encoding_0, string string_0)
	{
		return encoding_0.GetBytes(string_0);
	}

	static void smethod_3(BinaryWriter binaryWriter_1, byte[] byte_0)
	{
		binaryWriter_1.Write(byte_0);
	}

	static void smethod_4(BinaryWriter binaryWriter_1, uint uint_0)
	{
		binaryWriter_1.Write(uint_0);
	}

	static void smethod_5(BinaryWriter binaryWriter_1, ushort ushort_0)
	{
		binaryWriter_1.Write(ushort_0);
	}
}
