using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public sealed class ProcessModuleInfo
{
	[CompilerGenerated]
	private IntPtr intptr_0;

	[CompilerGenerated]
	private IntPtr intptr_1;

	[CompilerGenerated]
	private uint uint_0;

	[CompilerGenerated]
	private string string_0;

	[CompilerGenerated]
	private string string_1;

	[CompilerGenerated]
	private bool bool_0;

	[CompilerGenerated]
	private bool bool_1;

	internal List<Class152> list_0;

	internal TargetProcess gclass2_0;

	private ProcessModuleCollection class69_0;

	[SpecialName]
	[CompilerGenerated]
	public IntPtr method_0()
	{
		return intptr_0;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void method_1(IntPtr intptr_2)
	{
		intptr_0 = intptr_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public IntPtr method_2()
	{
		return intptr_1;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void method_3(IntPtr intptr_2)
	{
		intptr_1 = intptr_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint method_4()
	{
		return uint_0;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void method_5(uint uint_1)
	{
		uint_0 = uint_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public string method_6()
	{
		return string_0;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void method_7(string string_2)
	{
		string_0 = string_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public string method_8()
	{
		return string_1;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void method_9(string string_2)
	{
		string_1 = string_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool method_10()
	{
		return bool_0;
	}

	[SpecialName]
	[CompilerGenerated]
	private void method_11(bool bool_2)
	{
		bool_0 = bool_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool method_12()
	{
		return bool_1;
	}

	[SpecialName]
	[CompilerGenerated]
	private void method_13(bool bool_2)
	{
		bool_1 = bool_2;
	}

	internal ProcessModuleInfo(TargetProcess gclass2_1, ProcessModuleCollection class69_1, IntPtr intptr_2, bool bool_2)
		: this(gclass2_1, class69_1, intptr_2, bool_2, bool_3: false)
	{
	}

	internal ProcessModuleInfo(TargetProcess gclass2_1, ProcessModuleCollection class69_1, IntPtr intptr_2, bool bool_2, bool bool_3)
	{
		method_1(intptr_2);
		method_11(bool_2);
		method_13(bool_3);
		gclass2_0 = gclass2_1;
		class69_0 = class69_1;
	}

	internal IntPtr method_14(object object_0, bool bool_2 = false)
	{
		bool flag;
		ushort num = (ushort)((flag = object_0 is ushort) ? ((ushort)object_0) : 0);
		string string_ = ((object_0 is string) ? ((string)object_0) : null);
		if (list_0 == null)
		{
			foreach (KeyValuePair<ProcessModuleInfo, List<Class152>> item in gclass2_0.dictionary_0)
			{
				if (!(item.Key.method_0() == method_0()) || item.Key.method_4() != method_4() || !smethod_0(item.Key.method_6(), method_6()) || !(item.Key.method_2() == method_2()))
				{
					continue;
				}
				list_0 = item.Value;
				break;
			}
		}
		if (list_0 == null && Class171.smethod_130(this).Count == 0)
		{
			return IntPtr.Zero;
		}
		if (list_0 != null)
		{
			foreach (Class152 item2 in list_0)
			{
				if ((flag && item2.method_2() != num) || (!flag && (!item2.method_0() || smethod_1(item2.method_4(), string_))))
				{
					continue;
				}
				if (Class171.smethod_85(item2))
				{
					ProcessModuleCollection @class = ((class69_0 == null || !bool_2) ? Class171.EnumerateProcessModules(gclass2_0) : class69_0);
					ProcessModuleInfo gClass = @class[item2.method_8().method_0()];
					if (gClass == null)
					{
						if (smethod_2(item2.method_8().method_0(), "-ms", StringComparison.OrdinalIgnoreCase) == -1)
						{
							gClass = Class171.smethod_226(this, item2.method_8().method_0());
							if (gClass == null)
							{
								return IntPtr.Zero;
							}
							return Class171.smethod_221(gClass, item2.method_8().method_6(), bool_0: false);
						}
						string string_2 = Class171.smethod_432(item2.method_8().method_0(), method_8(), (string)null, Enum43.flag_1, 0, IntPtr.Zero);
						if (!smethod_3(string_2))
						{
							gClass = @class[string_2];
						}
						if (gClass == null)
						{
							return IntPtr.Zero;
						}
					}
					return item2.method_8().method_2() ? Class171.smethod_221(gClass, item2.method_8().method_6(), bool_0: false) : Class171.smethod_243(gClass, item2.method_8().method_4(), bool_0: false);
				}
				return method_0().smethod_9(item2.method_6());
			}
		}
		return IntPtr.Zero;
	}

	static bool smethod_0(string string_2, string string_3)
	{
		return string_2 == string_3;
	}

	static bool smethod_1(string string_2, string string_3)
	{
		return string_2 != string_3;
	}

	static int smethod_2(string string_2, string string_3, StringComparison stringComparison_0)
	{
		return string_2.IndexOf(string_3, stringComparison_0);
	}

	static bool smethod_3(string string_2)
	{
		return string.IsNullOrEmpty(string_2);
	}
}
