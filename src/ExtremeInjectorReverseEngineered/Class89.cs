using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

internal sealed class Class89 : Class85
{
	[Flags]
	internal enum Enum44
	{
		flag_0 = 1,
		flag_1 = 2,
		flag_2 = 4,
		flag_3 = 8,
		flag_4 = 0x10,
		flag_5 = 0x20,
		flag_6 = 0x40,
		flag_7 = 0x80
	}

	internal sealed class Class172
	{
		[CompilerGenerated]
		private Class154 class154_0;

		[CompilerGenerated]
		private IntPtr intptr_0;

		[CompilerGenerated]
		private string string_0;

		[CompilerGenerated]
		private string string_1;

		[CompilerGenerated]
		private Enum44 enum44_0;

		[CompilerGenerated]
		private IntPtr intptr_1;

		[CompilerGenerated]
		private IntPtr intptr_2;

		[CompilerGenerated]
		private List<int> list_0;

		[SpecialName]
		[CompilerGenerated]
		public Class154 method_0()
		{
			return class154_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1(Class154 class154_1)
		{
			class154_0 = class154_1;
		}

		[SpecialName]
		[CompilerGenerated]
		public IntPtr method_2()
		{
			return intptr_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_3(IntPtr intptr_3)
		{
			intptr_0 = intptr_3;
		}

		[SpecialName]
		[CompilerGenerated]
		public string method_4()
		{
			return string_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_5(string string_2)
		{
			string_0 = string_2;
		}

		[SpecialName]
		[CompilerGenerated]
		public string method_6()
		{
			return string_1;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_7(string string_2)
		{
			string_1 = string_2;
		}

		[SpecialName]
		[CompilerGenerated]
		public Enum44 method_8()
		{
			return enum44_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_9(Enum44 enum44_1)
		{
			enum44_0 = enum44_1;
		}

		[SpecialName]
		[CompilerGenerated]
		public IntPtr method_10()
		{
			return intptr_1;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_11(IntPtr intptr_3)
		{
			intptr_1 = intptr_3;
		}

		[SpecialName]
		[CompilerGenerated]
		public IntPtr method_12()
		{
			return intptr_2;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_13(IntPtr intptr_3)
		{
			intptr_2 = intptr_3;
		}

		[SpecialName]
		[CompilerGenerated]
		public List<int> method_14()
		{
			return list_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_15(List<int> list_1)
		{
			list_0 = list_1;
		}

		public Class172()
		{
			IntPtr intptr_;
			method_13(intptr_ = Class124.intptr_0);
			method_11(intptr_);
			method_15(new List<int>());
		}
	}

	[CompilerGenerated]
	private bool bool_2;

	[CompilerGenerated]
	private bool bool_3;

	[CompilerGenerated]
	private bool bool_4;

	[CompilerGenerated]
	private bool bool_5;

	[CompilerGenerated]
	private bool bool_6;

	[CompilerGenerated]
	private Exception exception_0;

	private static readonly Class124.Enum34[][][] enum34_0 = new Class124.Enum34[2][][]
	{
		new Class124.Enum34[2][]
		{
			new Class124.Enum34[2]
			{
				Class124.Enum34.flag_4,
				Class124.Enum34.flag_7
			},
			new Class124.Enum34[2]
			{
				Class124.Enum34.flag_5,
				Class124.Enum34.flag_6
			}
		},
		new Class124.Enum34[2][]
		{
			new Class124.Enum34[2]
			{
				Class124.Enum34.flag_0,
				Class124.Enum34.flag_3
			},
			new Class124.Enum34[2]
			{
				Class124.Enum34.flag_1,
				Class124.Enum34.flag_2
			}
		}
	};

	private List<Class172> list_0 = new List<Class172>();

	public Class89(TargetProcess gclass2_1)
		: base(gclass2_1)
	{
	}

	[SpecialName]
	[CompilerGenerated]
	public bool method_24()
	{
		return bool_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_25(bool bool_7)
	{
		bool_2 = bool_7;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool method_26()
	{
		return bool_3;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_27(bool bool_7)
	{
		bool_3 = bool_7;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool method_28()
	{
		return bool_4;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_29(bool bool_7)
	{
		bool_4 = bool_7;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool method_30()
	{
		return bool_5;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_31(bool bool_7)
	{
		bool_5 = bool_7;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool method_32()
	{
		return bool_6;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_33(bool bool_7)
	{
		bool_6 = bool_7;
	}

	[SpecialName]
	[CompilerGenerated]
	public Exception method_34()
	{
		return exception_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_35(Exception exception_1)
	{
		exception_0 = exception_1;
	}

	protected override void ________________________________________()
	{
		if (method_2() == IntPtr.Zero && method_0() != -1)
		{
			method_3(Class171.OpenProcess(Class124.Enum32.flag_2 | Class124.Enum32.flag_3 | Class124.Enum32.flag_4 | Class124.Enum32.flag_5 | Class124.Enum32.flag_9, bool_0: false, method_0()));
		}
	}

	public override IntPtr vmethod_7(string string_0)
	{
		InjectionDebugger.Section("Class89.vmethod_7 — Manual Map");
		InjectionDebugger.Detail("DLL path", string_0);
		method_35(null);
		if (!smethod_8(string_0))
		{
			string_0 = smethod_9(string_0);
		}
		Enum44 enum44_ = Class171.smethod_203(this);
		InjectionDebugger.Detail("Initial manual-map flags", (int)enum44_);
		return method_36(string_0, enum44_);
	}

	internal IntPtr method_36(string string_0, Enum44 enum44_0)
	{
		if (!smethod_10(string_0))
		{
			Class171.smethod_254(this);
			throw smethod_12(smethod_11("Unable to find the specified file for injection. (", string_0, ")"));
		}
		if (!method_8(method_19().method_0()))
		{
			Class171.smethod_254(this);
			throw smethod_13("Unable to open the specified process for injection.");
		}
		if (!method_19().method_8())
		{
			InjectionDebugger.Line("Target is a Wow64 process — adjusting manual-map flags accordingly.");
			enum44_0 |= Enum44.flag_1;
		}
		InjectionDebugger.Line("Mapping the image into the target process...");
		IntPtr intPtr = method_38(string_0, enum44_0);
		InjectionDebugger.Detail("Mapped image base", intPtr);
		if (!(intPtr == IntPtr.Zero))
		{
			InjectionDebugger.Line("Image mapped — resolving imports and running initializers for " + list_0.Count + " module(s).");
			foreach (Class172 item in list_0)
			{
				if (method_37(item, 1u))
				{
					if (method_26())
					{
						uint num = item.method_0().method_6().method_3()
							.imethod_31();
						if (!vmethod_5(item.method_2(), num, Class124.Enum28.const_1))
						{
							method_14(item.method_2(), num, Class124.Enum34.flag_4);
						}
						Class171.smethod_363(item);
					}
					else
					{
						Class171.smethod_363(item);
					}
					continue;
				}
				InjectionDebugger.Line("!! Manual Map: a dependent module failed to initialize.");
				Class171.smethod_363(item);
				return IntPtr.Zero;
			}
			list_0.Clear();
			InjectionDebugger.Detail("Manual Map — final base address", intPtr);
			return intPtr;
		}
		InjectionDebugger.Line("!! Manual Map: method_38 returned a null base — mapping failed.");
		Class171.smethod_254(this);
		return IntPtr.Zero;
	}

	private bool method_37(Class172 class172_0, uint uint_0)
	{
		ProcessModuleInfo gClass = Class171.EnumerateProcessModules(method_19())["ntdll.dll"];
		if (gClass != null)
		{
			IntPtr intPtr = Class171.smethod_221(gClass, "RtlActivateActivationContext", bool_0: false);
			IntPtr intPtr2 = Class171.smethod_221(gClass, "RtlDeactivateActivationContext", bool_0: false);
			Class53 @class = new Class53();
			Class47 class47_ = new Class47(@class, method_19());
			Class58 class58_ = Class171.smethod_48(@class);
			Class63 class2 = (Class171.smethod_419(method_19()) ? Class49.class63_37 : Class49.class63_53);
			Class171.smethod_15(class47_);
			if (class172_0.method_12() != Class124.intptr_0)
			{
				Class171.smethod_54(class47_, new Class57(intPtr), CallingConvention.StdCall, new object[3]
				{
					IntPtr.Zero,
					class172_0.method_12(),
					Class171.smethod_84(class47_, class58_)
				});
			}
			uint num = class172_0.method_0().method_6().method_3()
				.imethod_11();
			if (uint_0 == 1 || uint_0 == 2)
			{
				foreach (int item in class172_0.method_14())
				{
					Class171.smethod_54(class47_, new Class57(class172_0.method_2().smethod_8(item)), CallingConvention.StdCall, new object[3]
					{
						class172_0.method_2(),
						uint_0,
						IntPtr.Zero
					});
				}
				if (num != 0)
				{
					Class171.smethod_54(class47_, new Class57(class172_0.method_2().smethod_9(num)), CallingConvention.StdCall, new object[3]
					{
						class172_0.method_2(),
						uint_0,
						IntPtr.Zero
					});
				}
			}
			else
			{
				if (num != 0)
				{
					Class171.smethod_54(class47_, new Class57(class172_0.method_2().smethod_9(num)), CallingConvention.StdCall, new object[3]
					{
						class172_0.method_2(),
						uint_0,
						IntPtr.Zero
					});
				}
				foreach (int item2 in class172_0.method_14())
				{
					Class171.smethod_54(class47_, new Class57(class172_0.method_2().smethod_8(item2)), CallingConvention.StdCall, new object[3]
					{
						class172_0.method_2(),
						uint_0,
						IntPtr.Zero
					});
				}
			}
			if (class172_0.method_12() != Class124.intptr_0)
			{
				Class171.smethod_421(@class, class2, Class171.smethod_217(class47_, class58_, 0L));
				Class171.smethod_54(class47_, new Class57(intPtr2), CallingConvention.StdCall, new object[2]
				{
					IntPtr.Zero,
					class2
				});
			}
			Class171.smethod_222(class47_, -1);
			Class171.smethod_223(class47_);
			Class171.smethod_36(@class, class58_);
			Class171.smethod_331(class47_);
			if (!Class171.smethod_234(@class, (Class84)this))
			{
				return Class171.smethod_127(this, (Exception)smethod_14("Unable to call the entrypoint(s) of the DLL."));
			}
			return true;
		}
		return Class171.smethod_127(this, (Exception)smethod_12("Unable to find ntdll.dll in the specified process."));
	}

	private IntPtr method_38(string string_0, Enum44 enum44_0)
	{
		Class172 @class = new Class172();
		@class.method_5(string_0);
		@class.method_7(smethod_15(string_0));
		@class.method_9(enum44_0);
		@class.method_3(Class171.EnumerateProcessModules(method_19()).FindBaseAddress(string_0));
		Class172 class2 = @class;
		if (class2.method_2() != IntPtr.Zero)
		{
			return class2.method_2();
		}
		try
		{
			class2.method_1(Class171.smethod_81(Enum39.const_0, string_0));
			if (class2.method_0() == null)
			{
				return IntPtr.Zero;
			}
		}
		catch (Exception)
		{
			return IntPtr.Zero;
		}
		class2.method_3(method_15((IntPtr)(long)class2.method_0().method_6().method_3()
			.imethod_17(), class2.method_0().method_6().method_3()
			.imethod_29(), Class124.Enum34.flag_2));
		if (class2.method_2() == IntPtr.Zero)
		{
			return IntPtr.Zero;
		}
		Class154 class3 = class2.method_0();
		IntPtr intPtr = class2.method_2();
		Class171.smethod_237(this, class2);
		if ((enum44_0 & Enum44.flag_6) == 0 && !Class171.smethod_26(this, class2))
		{
			Class171.smethod_363(class2);
			vmethod_6(class2.method_2());
			return IntPtr.Zero;
		}
		if (method_44(class2) && method_43(class2))
		{
			Class171.TrackMappedModule(Class171.EnumerateProcessModules(method_19()), class3, intPtr, Class171.smethod_419(method_19()));
			if (method_42(class2, class3.method_10()))
			{
				if ((enum44_0 & Enum44.flag_7) == 0 && class3.method_12() != null && !method_42(class2, class3.method_12()))
				{
					Class171.UntrackMappedModule(intPtr, Class171.EnumerateProcessModules(method_19()));
					Class171.smethod_363(class2);
					vmethod_6(class2.method_2());
					return IntPtr.Zero;
				}
				if (!method_41(class2))
				{
					Class171.UntrackMappedModule(intPtr, Class171.EnumerateProcessModules(method_19()));
					Class171.smethod_363(class2);
					vmethod_6(class2.method_2());
					return IntPtr.Zero;
				}
				if ((enum44_0 & Enum44.flag_1) == 0 && !Class171.smethod_416(this, class2))
				{
					Class171.UntrackMappedModule(intPtr, Class171.EnumerateProcessModules(method_19()));
					Class171.smethod_363(class2);
					vmethod_6(class2.method_2());
					return IntPtr.Zero;
				}
				method_39(class2);
				list_0.Add(class2);
				return class2.method_2();
			}
			Class171.UntrackMappedModule(intPtr, Class171.EnumerateProcessModules(method_19()));
			Class171.smethod_363(class2);
			vmethod_6(class2.method_2());
			return IntPtr.Zero;
		}
		Class171.smethod_363(class2);
		vmethod_6(class2.method_2());
		return IntPtr.Zero;
	}

	private void method_39(Class172 class172_0)
	{
		if (class172_0.method_0().method_20() == null)
		{
			return;
		}
		foreach (ulong item2 in class172_0.method_0().method_20().list_0)
		{
			int item = (int)(item2 - class172_0.method_0().method_6().method_3()
				.imethod_17());
			class172_0.method_14().Add(item);
		}
	}

	internal bool method_40()
	{
		if (!Class127.bool_1)
		{
			return true;
		}
		ProcessModuleInfo gClass = Class171.EnumerateProcessModules(method_19())["ntdll.dll"];
		if (gClass != null)
		{
			IntPtr intPtr = Class171.smethod_221(gClass, "RtlUnwind", bool_0: false);
			if (intPtr == IntPtr.Zero)
			{
				return Class171.smethod_127(this, (Exception)smethod_16("Unable to find RtlUnwind inside ntdll.dll."));
			}
			byte[] byte_ = method_10<byte>(intPtr, 300);
			int num = Class171.smethod_412(byte_, "P\u00E8\u0000\u0000\u0000\u0000\u0084\u00C0\u000F\u0084", "xx????xxxx", 0);
			if (num != -1)
			{
				num += 2;
				int num2 = method_11<int>(intPtr.smethod_8(num));
				IntPtr intptr_ = intPtr.smethod_8(num + num2 + 4);
				byte_ = method_10<byte>(intptr_, 2);
				if (Class171.smethod_335("\u008B\u00FF", 0, byte_))
				{
					byte_ = method_10<byte>(intptr_, 200);
					if ((num = Class171.smethod_373(byte_, "\u00B0\u0001", 0)) != -1)
					{
						if (num == 0)
						{
							return true;
						}
						byte_ = method_10<byte>(intptr_.smethod_8(num), 50);
						if ((num = Class171.smethod_412(byte_, "\u00C2\u0000\u0000", "x?x", 0)) == -1)
						{
							return Class171.smethod_127(this, (Exception)smethod_17("Unable to find return size when patching SafeSEH."));
						}
						ushort ushort_ = smethod_18(byte_, num + 1);
						if (!vmethod_3(intptr_, 5L, Class124.Enum34.flag_2, out var enum34_))
						{
							return Class171.smethod_127(this, (Exception)smethod_14("Unable to unprotect the code required to disable SafeSEH."));
						}
						byte[] array = new byte[5];
						smethod_19((Array)array, Class173.struct72_0);
						byte[] array2 = array;
						smethod_21((Array)smethod_20(ushort_), 0, (Array)array2, 3, 2);
						bool flag = method_16(intptr_, array2);
						if (!(!method_14(intptr_, 5L, enum34_) && flag))
						{
							return true;
						}
						return Class171.smethod_127(this, (Exception)smethod_14("Unable to write or protect the code required to disable SafeSEH."));
					}
					return Class171.smethod_127(this, (Exception)smethod_17("Incorrect method detected when patching SafeSEH."));
				}
				return Class171.smethod_127(this, (Exception)smethod_17("Incorrect method detected when patching SafeSEH."));
			}
			return Class171.smethod_127(this, (Exception)smethod_17("Unable to find the pattern required to patch SafeSEH."));
		}
		return Class171.smethod_127(this, (Exception)smethod_12("Unable to find ntdll.dll in the specified process."));
	}

	private bool method_41(Class172 class172_0)
	{
		foreach (GClass5 item in class172_0.method_0().method_8())
		{
			IntPtr intptr_ = class172_0.method_2().smethod_9(item.method_4());
			if ((item.method_18() & Enum41.flag_28) == Enum41.flag_28)
			{
				vmethod_5(intptr_, item.method_2(), Class124.Enum28.const_0);
				continue;
			}
			bool flag = ((uint)item.method_18() & 0x80000000u) == 2147483648u;
			bool flag2 = (item.method_18() & Enum41.flag_33) == Enum41.flag_33;
			bool flag3 = (item.method_18() & Enum41.flag_32) == Enum41.flag_32;
			Class124.Enum34 @enum = enum34_0[flag3 ? 1 : 0][flag2 ? 1 : 0][flag ? 1 : 0];
			if ((item.method_18() & Enum41.flag_29) == Enum41.flag_29)
			{
				@enum |= Class124.Enum34.flag_9;
			}
			if (method_14(intptr_, item.method_2(), @enum))
			{
				continue;
			}
			return Class171.smethod_127(this, (Exception)smethod_14("Unable to apply proper protection to the image sections."));
		}
		return true;
	}

	private bool method_42(Class172 class172_0, Class148 class148_0)
	{
		if (class148_0 == null)
		{
			return true;
		}
		int num = 0;
		while (true)
		{
			if (num < class148_0.list_0.Count)
			{
				Class160 @class = class148_0.list_0[num];
				string text = @class.method_12();
				IntPtr intPtr = Class171.smethod_67(class172_0, this, text);
				if (intPtr == IntPtr.Zero)
				{
					break;
				}
				ProcessModuleInfo gClass = Class171.FindModuleByBaseAddress(Class171.EnumerateProcessModules(method_19()), intPtr);
				if (gClass != null)
				{
					IntPtr intptr_ = class172_0.method_2().smethod_9(@class.method_6());
					foreach (Class164 item in @class.method_8())
					{
						IntPtr intPtr2 = (item.method_7() ? Class171.smethod_243(gClass, item.method_2(), bool_0: false) : Class171.smethod_221(gClass, item.method_4(), bool_0: false));
						if (!(intPtr2 == IntPtr.Zero))
						{
							if (Class171.smethod_419(method_19()) ? method_13(intptr_, (uint)(int)intPtr2) : method_13(intptr_, intPtr2))
							{
								intptr_ = intptr_.smethod_8(Class171.smethod_73(method_19()));
								continue;
							}
							return Class171.smethod_127(this, (Exception)new AccessViolationException("Unable to write the address into the import address table."));
						}
						return Class171.smethod_127(this, (Exception)new MissingMethodException("Unable to resolve the function '" + (item.method_7() ? item.method_2().ToString() : item.method_4()) + "' inside the module: " + text));
					}
					num++;
					continue;
				}
				return Class171.smethod_127(this, smethod_23(smethod_22("Unable to find the specified module: ", text)));
			}
			return true;
		}
		return false;
	}

	private bool method_43(Class172 class172_0)
	{
		Class154 @class = class172_0.method_0();
		IntPtr intPtr = class172_0.method_2();
		long num = intPtr.ToInt64() - (long)@class.method_6().method_3().imethod_17();
		if (num == 0L)
		{
			return true;
		}
		if (@class.method_16() == null && (IntPtr)(long)class172_0.method_0().method_6().method_3()
			.imethod_17() != intPtr)
		{
			return Class171.smethod_127(this, (Exception)new InvalidOperationException("Unable to relocate image because base relocation directory is not present in: " + class172_0.method_6()));
		}
		if (@class.method_16() != null)
		{
			foreach (Class145 item in @class.method_16().list_0)
			{
				foreach (Class144 item2 in item.list_0)
				{
					if (item2.method_2() == GEnum0.Absolute)
					{
						continue;
					}
					IntPtr intptr_ = intPtr.smethod_9(item.method_0() + item2.method_0());
					if (item2.method_2() != GEnum0.HighLow)
					{
						if (item2.method_2() != GEnum0.Dir64)
						{
							return Class171.smethod_127(this, (Exception)new InvalidOperationException("Unrecognised base relocation type encountered: " + item2.method_2()));
						}
						IntPtr intPtr2 = method_11<IntPtr>(intptr_);
						if (!method_13(intptr_, intPtr2.smethod_9(num)))
						{
							return Class171.smethod_127(this, (Exception)new AccessViolationException("Unable to write memory for relocated block."));
						}
					}
					else
					{
						uint num2 = method_11<uint>(intptr_);
						if (!method_13(intptr_, (uint)(num2 + num)))
						{
							return Class171.smethod_127(this, (Exception)new AccessViolationException("Unable to write memory for relocated block."));
						}
					}
				}
			}
			return true;
		}
		return true;
	}

	private bool method_44(Class172 class172_0)
	{
		IntPtr intptr_ = class172_0.method_2();
		Class154 @class = class172_0.method_0();
		if (!method_16(intptr_, Class171.smethod_8((long)@class.method_6().method_3().imethod_31(), @class, 0L)))
		{
			return Class171.smethod_127(this, (Exception)smethod_14("Unable to write the PE header to the process."));
		}
		if (!method_14(intptr_, @class.method_6().method_3().imethod_31(), Class124.Enum34.flag_5))
		{
			return Class171.smethod_127(this, (Exception)smethod_14("Unable to set protection for the PE header."));
		}
		foreach (GClass5 item in @class.method_8())
		{
			if ((item.method_18() & (Enum41.flag_32 | Enum41.flag_33 | Enum41.flag_34)) != 0 && (item.method_18() & Enum41.flag_28) == 0)
			{
				IntPtr intptr_2 = intptr_.smethod_9(item.method_4());
				long long_ = item.method_8();
				long long_2 = item.method_6();
				if (!method_16(intptr_2, Class171.smethod_8(long_2, @class, long_)))
				{
					return Class171.smethod_127(this, (Exception)smethod_14("Unable to write memory for the PE section."));
				}
			}
		}
		return true;
	}

	internal static byte[] smethod_7(Class154 class154_0)
	{
		if (class154_0.method_23() == null)
		{
			return null;
		}
		foreach (Class138 item in class154_0.method_23().method_0().method_6())
		{
			if (!Class171.smethod_89((Class137)item) || item.method_2() != 24 || item.method_6().Count != 1 || item.method_6()[0].method_4().Count != 1)
			{
				continue;
			}
			Class139 @class = item.method_6()[0].method_4()[0];
			long num = Class171.smethod_134(class154_0, @class.method_4());
			if (num == -1L)
			{
				continue;
			}
			byte[] array = new byte[@class.method_6()];
			Stream stream = Class171.smethod_259(class154_0, num, (int)@class.method_6());
			try
			{
				smethod_24(stream, array, 0, array.Length);
			}
			finally
			{
				if (stream != null)
				{
					smethod_25((IDisposable)stream);
				}
			}
			return array;
		}
		return null;
	}

	static bool smethod_8(string string_0)
	{
		return Path.IsPathRooted(string_0);
	}

	static string smethod_9(string string_0)
	{
		return Path.GetFullPath(string_0);
	}

	static bool smethod_10(string string_0)
	{
		return File.Exists(string_0);
	}

	static string smethod_11(string string_0, string string_1, string string_2)
	{
		return string_0 + string_1 + string_2;
	}

	static FileNotFoundException smethod_12(string string_0)
	{
		return new FileNotFoundException(string_0);
	}

	static UnauthorizedAccessException smethod_13(string string_0)
	{
		return new UnauthorizedAccessException(string_0);
	}

	static AccessViolationException smethod_14(string string_0)
	{
		return new AccessViolationException(string_0);
	}

	static string smethod_15(string string_0)
	{
		return Path.GetFileName(string_0);
	}

	static MissingMethodException smethod_16(string string_0)
	{
		return new MissingMethodException(string_0);
	}

	static InvalidOperationException smethod_17(string string_0)
	{
		return new InvalidOperationException(string_0);
	}

	static ushort smethod_18(byte[] byte_0, int int_1)
	{
		return BitConverter.ToUInt16(byte_0, int_1);
	}

	static void smethod_19(Array array_0, byte[] byte_0)
	{
		Buffer.BlockCopy(byte_0, 0, array_0, 0, byte_0.Length);
	}

	static byte[] smethod_20(ushort ushort_0)
	{
		return BitConverter.GetBytes(ushort_0);
	}

	static void smethod_21(Array array_0, int int_1, Array array_1, int int_2, int int_3)
	{
		Array.Copy(array_0, int_1, array_1, int_2, int_3);
	}

	static string smethod_22(string string_0, string string_1)
	{
		return string_0 + string_1;
	}

	static Exception smethod_23(string string_0)
	{
		return new Exception(string_0);
	}

	static int smethod_24(Stream stream_0, byte[] byte_0, int int_1, int int_2)
	{
		return stream_0.Read(byte_0, int_1, int_2);
	}

	static void smethod_25(IDisposable idisposable_0)
	{
		idisposable_0.Dispose();
	}
}
