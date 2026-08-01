using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

internal sealed class GClass3 : Class84
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class Class81
	{
		public static readonly Class81 CacheSlot_GClass3_9 = new Class81();

		public static Func<GClass5, bool> Delegate_GClass3_9_14_0;

		internal bool method_0(GClass5 gclass5_0)
		{
			return smethod_0(gclass5_0.method_0(), ".text");
		}

		static bool smethod_0(string string_0, string string_1)
		{
			return string_0 == string_1;
		}
	}

	[CompilerGenerated]
	private IntPtr intptr_1;

	[CompilerGenerated]
	private IntPtr intptr_2;

	[CompilerGenerated]
	private IntPtr intptr_3;

	[SpecialName]
	[CompilerGenerated]
	public IntPtr method_24()
	{
		return intptr_1;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void method_25(IntPtr intptr_4)
	{
		intptr_1 = intptr_4;
	}

	[SpecialName]
	[CompilerGenerated]
	public IntPtr method_26()
	{
		return intptr_2;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void method_27(IntPtr intptr_4)
	{
		intptr_2 = intptr_4;
	}

	[SpecialName]
	[CompilerGenerated]
	public IntPtr method_28()
	{
		return intptr_3;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void method_29(IntPtr intptr_4)
	{
		intptr_3 = intptr_4;
	}

	internal GClass3(TargetProcess gclass2_1)
		: base(gclass2_1)
	{
		method_8(gclass2_1.method_0());
		Class171.smethod_352(this);
	}

	protected override void ________________________________________()
	{
		if (method_2() == IntPtr.Zero && method_0() != -1)
		{
			method_3(Class171.OpenProcess(Class124.Enum32.flag_2 | Class124.Enum32.flag_3 | Class124.Enum32.flag_4 | Class124.Enum32.flag_5 | Class124.Enum32.flag_9, bool_0: false, method_0()));
		}
	}

	public bool method_30(IntPtr intptr_4, ulong ulong_0, out bool bool_2)
	{
		bool_2 = false;
		if (!(method_24() == IntPtr.Zero) && !(method_26() == IntPtr.Zero))
		{
			Class112 class112_ = new Class112(method_26(), method_2());
			int num = 0;
			while (true)
			{
				if (num < Class171.smethod_361(class112_))
				{
					if (Class171.smethod_318(Class171.smethod_164(class112_)[num]) == intptr_4)
					{
						break;
					}
					num++;
					continue;
				}
				Class53 @class = new Class53();
				Class47 class2 = new Class47(@class, method_19());
				class2.method_1(bool_3: true);
				Class47 class3 = class2;
				Class171.smethod_15(class3);
				if (!Class127.bool_6)
				{
					if (Class127.bool_5)
					{
						Class171.smethod_54(class3, new Class57(method_24()), CallingConvention.StdCall, new object[2]
						{
							intptr_4,
							(IntPtr)(long)ulong_0
						});
					}
					else
					{
						Class171.smethod_54(class3, new Class57(method_24()), CallingConvention.StdCall, new object[3]
						{
							method_26(),
							intptr_4,
							(IntPtr)(long)ulong_0
						});
					}
				}
				else
				{
					Class171.smethod_54(class3, new Class57(method_24()), CallingConvention.FastCall, new object[2]
					{
						intptr_4,
						(IntPtr)(long)ulong_0
					});
				}
				Class171.smethod_222(class3, -1);
				if (Class171.smethod_234(@class, (Class84)this))
				{
					for (int i = 0; i < Class171.smethod_361(class112_); i++)
					{
						Class113 class4 = Class171.smethod_164(class112_)[i];
						if (!(Class171.smethod_318(class4) != intptr_4))
						{
							if (Class171.smethod_417(class4) != 0)
							{
								bool_2 = true;
								return true;
							}
							IntPtr intPtr = Class171.smethod_174((Class82)this, 2048L, Class124.Enum34.flag_6);
							if (intPtr == IntPtr.Zero)
							{
								return false;
							}
							Class171.smethod_114(@class);
							Class171.smethod_15(class3);
							Class171.smethod_54(class3, new Class57(Class171.smethod_221(Class171.EnumerateProcessModules(method_19())["ntdll.dll"], "RtlEncodeSystemPointer", bool_0: false)), CallingConvention.StdCall, new object[1] { intPtr });
							class3.method_4<IntPtr>();
							Class171.smethod_222(class3, -1);
							IntPtr intPtr2 = method_21<IntPtr>(class3);
							vmethod_3(class4.method_17(), Class171.smethod_73(method_19()), Class124.Enum34.flag_2, out var enum34_);
							bool result = method_13(class4.method_17(), intPtr2.ToInt32());
							vmethod_3(class4.method_17(), Class171.smethod_73(method_19()), enum34_, out enum34_);
							return result;
						}
					}
					return false;
				}
				return false;
			}
			return true;
		}
		return false;
	}
}
