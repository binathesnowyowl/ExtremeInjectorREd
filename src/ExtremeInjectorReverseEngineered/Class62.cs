using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential)]
internal class Class62 : Class56
{
	public Class62(uint uint_0, uint uint_1)
		: base(Class49.struct19_0)
	{
		Struct8 struct8_ = Class171.smethod_187((Class56)this);
		struct8_.enum8_0 = Enum8.flag_1;
		struct8_.byte_0 = (byte)uint_1;
		struct8_.uint_0 = Class49.uint_0;
		struct8_.uint_1 = uint_0;
		Class171.smethod_275((Class56)this, struct8_);
	}

	public override bool Equals(object obj)
	{
		Class62 @class = obj as Class62;
		if (Class171.smethod_133((Class62)null, @class))
		{
			return false;
		}
		return Class171.smethod_333(this) == Class171.smethod_333(@class);
	}

	public override int GetHashCode()
	{
		return Class171.smethod_333(this).GetHashCode();
	}
}
