using System;
using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Sequential)]
internal sealed class Class59 : Class56
{
	public Class59()
		: base(Class49.struct19_0)
	{
		Struct10 struct10_ = Class171.smethod_381((Class56)this);
		struct10_.enum8_0 = Enum8.flag_2;
		struct10_.byte_0 = 0;
		struct10_.enum9_0 = Enum9.const_0;
		struct10_.method_0(bool_0: false);
		struct10_.method_1(0);
		struct10_.uint_0 = Class49.uint_0;
		struct10_.uint_1 = Class49.uint_0;
		struct10_.uint_2 = Class49.uint_0;
		struct10_.intptr_0 = IntPtr.Zero;
		struct10_.intptr_1 = IntPtr.Zero;
		Class171.smethod_424(struct10_, (Class56)this);
	}

	public override bool Equals(object obj)
	{
		Class59 @class = obj as Class59;
		if (Class171.smethod_314(@class, (Class59)null))
		{
			return false;
		}
		Struct6 @struct = method_0();
		Struct6 struct2 = @class.method_0();
		if (@struct.uint_0[0] != struct2.uint_0[0] || @struct.uint_0[1] != struct2.uint_0[1] || @struct.uint_0[2] != struct2.uint_0[2] || @struct.uint_0[3] != struct2.uint_0[3] || !(@struct.intptr_0[0] == struct2.intptr_0[0]))
		{
			return false;
		}
		return @struct.intptr_0[1] == struct2.intptr_0[1];
	}

	public override int GetHashCode()
	{
		Struct6 @struct = method_0();
		return ((int)((((@struct.uint_0[0] * 397 + @struct.uint_0[1]) * 397 + @struct.uint_0[2]) * 397 + @struct.uint_0[3]) * 397) + (int)@struct.intptr_0[0]) * 397 + (int)@struct.intptr_0[1];
	}
}
