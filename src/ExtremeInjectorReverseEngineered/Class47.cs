using System;
using System.Runtime.CompilerServices;

internal sealed class Class47
{
	internal sealed class Class48
	{
		[CompilerGenerated]
		private Class58 class58_0;

		[SpecialName]
		[CompilerGenerated]
		public Class58 method_0()
		{
			return class58_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1(Class58 class58_1)
		{
			class58_0 = class58_1;
		}

		public Class48(Class58 class58_1)
		{
			method_1(class58_1);
		}
	}

	internal enum Enum6
	{
		const_0,
		const_1,
		const_2
	}

	internal Class53 class53_0;

	internal bool bool_0;

	internal bool bool_1;

	internal Class58 class58_0;

	internal Class58 class58_1;

	internal int int_0;

	[CompilerGenerated]
	private bool bool_2;

	[CompilerGenerated]
	private int int_1;

	[SpecialName]
	[CompilerGenerated]
	public bool method_0()
	{
		return bool_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_1(bool bool_3)
	{
		bool_2 = bool_3;
	}

	[SpecialName]
	[CompilerGenerated]
	public int method_2()
	{
		return int_1;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void method_3(int int_2)
	{
		int_1 = int_2;
	}

	public Class47(Class53 class53_1, TargetProcess gclass2_0)
	{
		class53_0 = class53_1;
		bool_0 = Class171.smethod_419(gclass2_0);
		bool_1 = gclass2_0.bool_2;
	}

	public void method_4<T>()
	{
		class58_0 = Class171.smethod_48(class53_0);
		int_0 = Class127.smethod_1<T>();
		if ((object)smethod_0(typeof(T).TypeHandle) != smethod_0(typeof(IntPtr).TypeHandle) && (object)smethod_0(typeof(T).TypeHandle) != smethod_0(typeof(UIntPtr).TypeHandle))
		{
			if (int_0 != 4)
			{
				if (int_0 != 2)
				{
					if (int_0 != 1)
					{
						throw smethod_1("Unknown return type.");
					}
					Class171.smethod_75(class53_0, Class171.smethod_285(class58_0, 0L, this), Class49.class63_37);
				}
				else
				{
					Class171.smethod_75(class53_0, Class171.smethod_115(class58_0, 0L, this), Class49.class63_21);
				}
			}
			else
			{
				Class171.smethod_75(class53_0, Class171.smethod_80(0L, this, class58_0), Class49.class63_37);
			}
		}
		else
		{
			Class171.smethod_75(class53_0, Class171.smethod_217(this, class58_0, 0L), bool_0 ? Class49.class63_37 : Class49.class63_53);
			int_0 = (bool_0 ? 4 : 8);
		}
	}

	static Type smethod_0(RuntimeTypeHandle runtimeTypeHandle_0)
	{
		return Type.GetTypeFromHandle(runtimeTypeHandle_0);
	}

	static InvalidOperationException smethod_1(string string_0)
	{
		return new InvalidOperationException(string_0);
	}
}
