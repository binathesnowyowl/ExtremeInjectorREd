using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;

internal sealed class Class154 : IDisposable
{
	internal interface Interface3
	{
		long imethod_0(Class154 class154_0, uint uint_0);
	}

	private sealed class Class155 : Interface3
	{
		public long imethod_0(Class154 class154_0, uint uint_0)
		{
			foreach (GClass5 item in class154_0.method_8())
			{
				if (uint_0 >= item.method_4() && uint_0 < item.method_4() + item.method_6())
				{
					return uint_0 - item.method_4() + item.method_8();
				}
			}
			return -1L;
		}
	}

	private sealed class Class156 : Interface3
	{
		public long imethod_0(Class154 class154_0, uint uint_0)
		{
			return uint_0;
		}
	}

	[CompilerGenerated]
	private string string_0;

	[CompilerGenerated]
	private string string_1;

	[CompilerGenerated]
	private Class158 class158_0;

	[CompilerGenerated]
	private Class161 class161_0;

	[CompilerGenerated]
	private List<GClass5> list_0;

	[CompilerGenerated]
	private Class148 class148_0;

	[CompilerGenerated]
	private Class149 class149_0;

	[CompilerGenerated]
	private Class151 class151_0;

	[CompilerGenerated]
	private Class146 class146_0;

	[CompilerGenerated]
	private Class147 class147_0;

	[CompilerGenerated]
	private Class167 class167_0;

	[CompilerGenerated]
	private Class143 class143_0;

	[CompilerGenerated]
	private Class166 class166_0;

	[CompilerGenerated]
	private Class141 class141_0;

	[CompilerGenerated]
	private Class142 class142_0;

	[CompilerGenerated]
	private Stream stream_0;

	[CompilerGenerated]
	private Enum39 enum39_0;

	private readonly bool bool_0;

	internal readonly Interface3 interface3_0;

	[SpecialName]
	[CompilerGenerated]
	public string method_0()
	{
		return string_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_1(string string_2)
	{
		string_0 = string_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public string method_2()
	{
		return string_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_3(string string_2)
	{
		string_1 = string_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public Class158 method_4()
	{
		return class158_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_5(Class158 class158_1)
	{
		class158_0 = class158_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public Class161 method_6()
	{
		return class161_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_7(Class161 class161_1)
	{
		class161_0 = class161_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public List<GClass5> method_8()
	{
		return list_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_9(List<GClass5> list_1)
	{
		list_0 = list_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public Class148 method_10()
	{
		return class148_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_11(Class148 class148_1)
	{
		class148_0 = class148_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public Class149 method_12()
	{
		return class149_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_13(Class149 class149_1)
	{
		class149_0 = class149_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public Class151 method_14()
	{
		return class151_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_15(Class151 class151_1)
	{
		class151_0 = class151_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public Class146 method_16()
	{
		return class146_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_17(Class146 class146_1)
	{
		class146_0 = class146_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public Class147 method_18()
	{
		return class147_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_19(Class147 class147_1)
	{
		class147_0 = class147_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public Class167 method_20()
	{
		return class167_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_21(Class167 class167_1)
	{
		class167_0 = class167_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_22(Class143 class143_1)
	{
		class143_0 = class143_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public Class166 method_23()
	{
		return class166_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_24(Class166 class166_1)
	{
		class166_0 = class166_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public Class141 method_25()
	{
		return class141_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_26(Class141 class141_1)
	{
		class141_0 = class141_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_27(Class142 class142_1)
	{
		class142_0 = class142_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public Stream method_28()
	{
		return stream_0;
	}

	[SpecialName]
	[CompilerGenerated]
	private void method_29(Stream stream_1)
	{
		stream_0 = stream_1;
	}

	[SpecialName]
	[CompilerGenerated]
	private void method_30(Enum39 enum39_1)
	{
		enum39_0 = enum39_1;
	}

	public Class154(Stream stream_1, Enum39 enum39_1)
	{
		method_30(enum39_1);
		method_29(stream_1);
		if (enum39_1 != 0)
		{
			interface3_0 = new Class156();
		}
		else
		{
			interface3_0 = new Class155();
		}
	}

	public Class154(Stream stream_1, bool bool_1, Enum39 enum39_1)
		: this(stream_1, enum39_1)
	{
		bool_0 = bool_1;
	}

	~Class154()
	{
		try
		{
			if (bool_0)
			{
				((IDisposable)this).Dispose();
			}
		}
		finally
		{
			base.Finalize();
		}
	}

	void IDisposable.Dispose()
	{
		if (bool_0 && method_28() != null)
		{
			smethod_0(method_28());
			method_29(null);
		}
	}

	static void smethod_0(Stream stream_1)
	{
		stream_1.Dispose();
	}
}
