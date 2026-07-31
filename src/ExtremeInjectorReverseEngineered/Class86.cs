using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

internal sealed class Class86 : Class85
{
	public Class86(GClass2 gclass2_1)
		: base(gclass2_1)
	{
	}

	void ________________________________________()
	{
		if (method_2() == IntPtr.Zero && method_0() != -1)
		{
			method_3(Class171.OpenProcess(Class124.Enum32.flag_2 | Class124.Enum32.flag_3 | Class124.Enum32.flag_4 | Class124.Enum32.flag_5 | Class124.Enum32.flag_9, bool_0: false, method_0()));
		}
	}

	public override IntPtr vmethod_7(string string_0)
	{
		if (!smethod_7(string_0))
		{
			string_0 = smethod_8(string_0);
		}
		if (smethod_9(string_0))
		{
			if (method_8(method_19().method_0()))
			{
				GClass1 gClass = Class171.smethod_42(method_19())[Class178.smethod_0(8549)];
				if (gClass == null)
				{
					throw smethod_11(Class178.smethod_0(12731));
				}
				IntPtr intPtr = Class171.smethod_221(gClass, Class178.smethod_0(28220), bool_0: false);
				if (!(intPtr == IntPtr.Zero))
				{
					IntPtr intptr_ = (Class171.smethod_419(method_19()) ? Class171.smethod_195(this, intPtr, gClass) : Class171.smethod_330(intPtr, this, gClass));
					int int_;
					int int_2;
					IntPtr intptr_2 = method_24(intptr_, string_0, out int_, out int_2);
					IntPtr intPtr2 = Class171.smethod_316((Class83)this, intptr_2, IntPtr.Zero);
					if (intPtr2 == IntPtr.Zero)
					{
						vmethod_6(intptr_2);
						throw smethod_14(Class178.smethod_0(12914));
					}
					Class171.smethod_152((Class83)this, intPtr2, -1);
					if (Class171.smethod_297(method_19()))
					{
						vmethod_6(intptr_2);
						throw smethod_15(Class178.smethod_0(28330));
					}
					uint num = method_11<uint>(intptr_2.smethod_8(int_2));
					if (num != 0)
					{
						vmethod_6(intptr_2);
						throw new Exception(Class178.smethod_0(28411) + num.ToString(Class178.smethod_0(28492)) + Class178.smethod_0(3656), Class171.smethod_209(num, (Class84)this));
					}
					IntPtr result = (Class171.smethod_419(method_19()) ? ((IntPtr)method_11<uint>(intptr_2.smethod_8(int_))) : method_11<IntPtr>(intptr_2.smethod_8(int_)));
					vmethod_6(intptr_2);
					Class171.smethod_108((Class83)this, intPtr2);
					return result;
				}
				throw smethod_13(Class178.smethod_0(28237));
			}
			throw smethod_12(Class178.smethod_0(12662));
		}
		throw smethod_11(smethod_10(Class178.smethod_0(28151), string_0, Class178.smethod_0(3656)));
	}

	private IntPtr method_24(IntPtr intptr_1, string string_0, out int int_1, out int int_2)
	{
		IntPtr intPtr = Class171.smethod_174((Class82)this, 4096L, Class124.Enum34.flag_2);
		if (!(intPtr == IntPtr.Zero))
		{
			Class53 @class = new Class53();
			Class47 class2 = new Class47(@class, method_19());
			class2.method_1(bool_3: true);
			Class47 class47_ = class2;
			Class58 class58_ = Class171.smethod_48(@class);
			Class58 class58_2 = Class171.smethod_48(@class);
			Class58 class3 = Class171.smethod_48(@class);
			Class58 class4 = Class171.smethod_48(@class);
			Class58 class58_3 = Class171.smethod_48(@class);
			Class58 class58_4 = Class171.smethod_48(@class);
			Class171.smethod_15(class47_);
			if (!Class127.bool_7)
			{
				if (!Class127.bool_5)
				{
					if (!Class127.bool_2)
					{
						Class171.smethod_54(class47_, new Class57(intptr_1), CallingConvention.StdCall, new object[6]
						{
							0,
							IntPtr.Zero,
							IntPtr.Zero,
							Class171.smethod_84(class47_, class58_2),
							Class171.smethod_84(class47_, class58_),
							1
						});
					}
					else
					{
						Class171.smethod_54(class47_, new Class57(intptr_1), CallingConvention.StdCall, new object[6]
						{
							Class171.smethod_84(class47_, class58_2),
							Class171.smethod_84(class47_, class58_4),
							0,
							1,
							0,
							Class171.smethod_84(class47_, class3)
						});
					}
				}
				else
				{
					CallingConvention callingConvention_ = (Class127.bool_6 ? CallingConvention.FastCall : CallingConvention.StdCall);
					Class171.smethod_54(class47_, new Class57(intptr_1), callingConvention_, new object[6]
					{
						Class171.smethod_84(class47_, class58_2),
						Class171.smethod_84(class47_, class58_4),
						0,
						1,
						Class171.smethod_84(class47_, class3),
						Class171.smethod_84(class47_, class4)
					});
				}
			}
			else
			{
				Class171.smethod_54(class47_, new Class57(intptr_1), CallingConvention.FastCall, new object[5]
				{
					Class171.smethod_84(class47_, class58_2),
					Class171.smethod_84(class47_, class58_4),
					0,
					1,
					Class171.smethod_84(class47_, class4)
				});
			}
			if (Class171.smethod_419(method_19()))
			{
				@class.struct18_0.uint_2 |= 8u;
			}
			Class171.smethod_75(@class, Class171.smethod_125(class58_3, 0L), Class49.class63_37);
			if (Class127.bool_2)
			{
				int num = (Class171.smethod_419(method_19()) ? 24 : 48);
				Class63 class63_ = (Class171.smethod_419(method_19()) ? Class49.class63_38 : Class49.class63_54);
				Class171.smethod_421(@class, class63_, Class171.smethod_217(class47_, Class127.bool_7 ? class4 : class3, 0L));
				Class171.smethod_421(@class, class63_, Class171.smethod_410(class63_, (long)num, class47_));
				Class171.smethod_75(@class, Class171.smethod_217(class47_, class58_, 0L), class63_);
			}
			Class171.smethod_222(class47_, -1);
			Class171.smethod_223(class47_);
			Class171.smethod_36(@class, class58_);
			int_1 = Class171.smethod_247(@class);
			Class171.smethod_331(class47_);
			Class171.smethod_223(class47_);
			Class171.smethod_36(@class, class58_3);
			int_2 = Class171.smethod_247(@class);
			Class171.smethod_431(@class, 0u);
			Class171.smethod_223(class47_);
			IntPtr intPtr2 = intPtr.smethod_8(Class171.smethod_247(@class));
			byte[] array = smethod_18(smethod_16(), smethod_17(string_0, Class178.smethod_0(12219)));
			Class171.smethod_315(@class, array);
			Class171.smethod_223(class47_);
			if (!Class127.bool_7)
			{
				if (Class127.bool_6)
				{
					Class171.smethod_36(@class, class58_4);
					Class171.smethod_331(class47_);
					Class171.smethod_331(class47_);
					Class171.smethod_331(class47_);
					Class171.smethod_281(class47_, intPtr2);
					Class171.smethod_331(class47_);
					Class171.smethod_331(class47_);
				}
				else if (Class127.bool_5)
				{
					Class171.smethod_36(@class, class58_4);
					Class171.smethod_331(class47_);
					Class171.smethod_281(class47_, intPtr2);
					Class171.smethod_105((ushort)1, @class);
				}
				else if (Class127.bool_2)
				{
					string string_ = smethod_20(new string[8]
					{
						smethod_19(method_19().method_4()),
						Class178.smethod_0(28566),
						Class127.string_1,
						Class178.smethod_0(28566),
						Class127.string_3,
						Class178.smethod_0(28566),
						Class127.string_0,
						Class178.smethod_0(12219)
					});
					Class171.smethod_223(class47_);
					IntPtr intPtr3 = intPtr.smethod_8(Class171.smethod_247(@class));
					byte[] array2 = smethod_18(smethod_16(), string_);
					Class171.smethod_315(@class, array2);
					Class171.smethod_223(class47_);
					Class171.smethod_36(@class, class58_4);
					Class171.smethod_52(@class, (ushort)(array2.Length - 2));
					Class171.smethod_52(@class, (ushort)array2.Length);
					Class171.smethod_223(class47_);
					Class171.smethod_281(class47_, intPtr3);
				}
			}
			else if (Class127.bool_8)
			{
				Class171.smethod_36(@class, class58_4);
				Class171.smethod_36(@class, class58_4);
				Class171.smethod_331(class47_);
				Class171.smethod_331(class47_);
				Class171.smethod_331(class47_);
				Class171.smethod_331(class47_);
				Class171.smethod_281(class47_, intPtr2);
				for (int i = 0; i < 7; i++)
				{
					Class171.smethod_331(class47_);
				}
				for (int j = 0; j < 8; j++)
				{
					Class171.smethod_431(@class, 0u);
				}
			}
			else
			{
				Class171.smethod_36(@class, class58_4);
				Class171.smethod_331(class47_);
				Class171.smethod_331(class47_);
				Class171.smethod_331(class47_);
				Class171.smethod_281(class47_, intPtr2);
				for (int k = 0; k < 7; k++)
				{
					Class171.smethod_331(class47_);
				}
				for (int l = 0; l < 8; l++)
				{
					Class171.smethod_431(@class, 0u);
				}
			}
			if (Class127.bool_5)
			{
				Class171.smethod_223(class47_);
				Class171.smethod_36(@class, class4);
				Class171.smethod_281(class47_, (IntPtr)1);
				if (Class127.bool_7)
				{
					for (int m = 0; m < 6; m++)
					{
						Class171.smethod_331(class47_);
					}
				}
			}
			Class171.smethod_223(class47_);
			int num2 = Class171.smethod_247(@class);
			Class171.smethod_36(@class, class58_2);
			Class171.smethod_52(@class, (ushort)(array.Length - 2));
			Class171.smethod_52(@class, (ushort)array.Length);
			Class171.smethod_223(class47_);
			Class171.smethod_281(class47_, intPtr2);
			Class171.smethod_223(class47_);
			Class171.smethod_36(@class, class3);
			Class171.smethod_281(class47_, intPtr.smethod_8(num2));
			if (Class171.smethod_435(intPtr, @class, (Class84)this) == IntPtr.Zero)
			{
				vmethod_6(intPtr);
				throw smethod_21(Class178.smethod_0(28571));
			}
			return intPtr;
		}
		throw smethod_14(Class178.smethod_0(28497));
	}

	static bool smethod_7(string string_0)
	{
		return Path.IsPathRooted(string_0);
	}

	static string smethod_8(string string_0)
	{
		return Path.GetFullPath(string_0);
	}

	static bool smethod_9(string string_0)
	{
		return File.Exists(string_0);
	}

	static string smethod_10(string string_0, string string_1, string string_2)
	{
		return string_0 + string_1 + string_2;
	}

	static FileNotFoundException smethod_11(string string_0)
	{
		return new FileNotFoundException(string_0);
	}

	static UnauthorizedAccessException smethod_12(string string_0)
	{
		return new UnauthorizedAccessException(string_0);
	}

	static MissingMethodException smethod_13(string string_0)
	{
		return new MissingMethodException(string_0);
	}

	static AccessViolationException smethod_14(string string_0)
	{
		return new AccessViolationException(string_0);
	}

	static Exception smethod_15(string string_0)
	{
		return new Exception(string_0);
	}

	static Encoding smethod_16()
	{
		return Encoding.Unicode;
	}

	static string smethod_17(string string_0, string string_1)
	{
		return string_0 + string_1;
	}

	static byte[] smethod_18(Encoding encoding_0, string string_0)
	{
		return encoding_0.GetBytes(string_0);
	}

	static string smethod_19(string string_0)
	{
		return Path.GetDirectoryName(string_0);
	}

	static string smethod_20(string[] string_0)
	{
		return string.Concat(string_0);
	}

	static InvalidOperationException smethod_21(string string_0)
	{
		return new InvalidOperationException(string_0);
	}
}
