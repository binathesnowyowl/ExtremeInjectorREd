using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;

internal sealed class Class69 : List<GClass1>
{
	[CompilerGenerated]
	private sealed class Class70
	{
		public string string_0;

		internal bool method_0(GClass1 gclass1_0)
		{
			return smethod_0(gclass1_0.method_6(), string_0, StringComparison.OrdinalIgnoreCase);
		}

		internal bool method_1(GClass1 gclass1_0)
		{
			return smethod_0(gclass1_0.method_8(), string_0, StringComparison.OrdinalIgnoreCase);
		}

		static bool smethod_0(string string_1, string string_2, StringComparison stringComparison_0)
		{
			return string_1.Equals(string_2, stringComparison_0);
		}
	}

	[CompilerGenerated]
	internal sealed class Class71
	{
		public IntPtr intptr_0;

		internal bool method_0(GClass1 gclass1_0)
		{
			return gclass1_0.method_0() == intptr_0;
		}
	}

	[CompilerGenerated]
	private sealed class Class72
	{
		public string string_0;

		internal bool method_0(GClass1 gclass1_0)
		{
			return smethod_0(gclass1_0.method_8(), string_0, StringComparison.OrdinalIgnoreCase);
		}

		static bool smethod_0(string string_1, string string_2, StringComparison stringComparison_0)
		{
			return string_1.Equals(string_2, stringComparison_0);
		}
	}

	internal GClass2 gclass2_0;

	public GClass1 this[string string_0]
	{
		get
		{
			return Find((GClass1 gclass1_0) => Class72.smethod_0(gclass1_0.method_8(), string_0, StringComparison.OrdinalIgnoreCase));
		}
	}

	public Class69(GClass2 gclass2_1)
	{
		gclass2_0 = gclass2_1;
	}

	public IntPtr method_0(string string_0)
	{
		int num = (smethod_0(string_0) ? FindIndex((GClass1 gclass1_0) => Class70.smethod_0(gclass1_0.method_6(), string_0, StringComparison.OrdinalIgnoreCase)) : FindIndex((GClass1 gclass1_0) => Class70.smethod_0(gclass1_0.method_8(), string_0, StringComparison.OrdinalIgnoreCase)));
		if (num < 0)
		{
			return IntPtr.Zero;
		}
		return base[num].method_0();
	}

	static bool smethod_0(string string_0)
	{
		return Path.IsPathRooted(string_0);
	}
}
