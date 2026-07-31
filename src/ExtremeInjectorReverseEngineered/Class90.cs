using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Text;
using System.Threading;

internal sealed class Class90 : Class85
{
	public Class90(GClass2 gclass2_1)
		: base(gclass2_1)
	{
	}

	void ________________________________________()
	{
		if (method_2() == IntPtr.Zero && method_0() != -1)
		{
			method_3(Class171.OpenProcess(Class124.Enum32.flag_3 | Class124.Enum32.flag_4 | Class124.Enum32.flag_5, bool_0: false, method_0()));
		}
	}

	public override IntPtr vmethod_7(string string_0)
	{
		if (Class127.bool_0 && !Class127.bool_1)
		{
			throw smethod_7(Class178.smethod_0(30373));
		}
		if (!smethod_8(string_0))
		{
			string_0 = smethod_9(string_0);
		}
		if (smethod_10(string_0))
		{
			if (method_8(method_19().method_0()))
			{
				GClass1 gclass1_ = Class171.smethod_42(method_19())[Class178.smethod_0(8503)] ?? throw smethod_12(Class178.smethod_0(28636));
				IntPtr intPtr = Class171.smethod_221(gclass1_, Class178.smethod_0(28709), bool_0: false);
				if (intPtr == IntPtr.Zero)
				{
					throw smethod_14(Class178.smethod_0(28726));
				}
				IntPtr intPtr2 = Class171.smethod_221(gclass1_, Class178.smethod_0(30450), bool_0: false);
				if (intPtr2 == IntPtr.Zero)
				{
					throw smethod_14(Class178.smethod_0(30467));
				}
				List<Class75> list = Class171.smethod_178(method_19());
				if (list.Count == 0)
				{
					throw smethod_15(Class178.smethod_0(30564));
				}
				Class75 @class = list[0];
				Class124.Enum31 @enum = Class124.Enum31.flag_1 | Class124.Enum31.flag_2 | Class124.Enum31.flag_3;
				if (Class127.bool_0 && Class171.smethod_419(method_19()))
				{
					@enum |= Class124.Enum31.flag_5;
				}
				IntPtr intPtr3 = Class171.OpenThread(@enum, bool_0: false, @class.method_0());
				if (intPtr3 == IntPtr.Zero)
				{
					throw smethod_13(Class178.smethod_0(30617));
				}
				if (Class171.SuspendThread(intPtr3) != -1)
				{
					byte[] byte_ = smethod_18(smethod_16(), smethod_17(string_0, Class178.smethod_0(12219)));
					int int_;
					int int_2;
					int int_3;
					IntPtr intptr_ = ((!Class171.smethod_419(method_19())) ? method_25(intPtr3, intPtr, intPtr2, byte_, out int_, out int_2, out int_3) : method_24(intPtr3, intPtr, intPtr2, byte_, out int_, out int_2, out int_3));
					if (Class171.ResumeThread(intPtr3) == -1)
					{
						Class171.smethod_108((Class83)this, intPtr3);
						throw smethod_13(Class178.smethod_0(30775));
					}
					bool flag;
					while (!(flag = Class171.smethod_297(method_19())) && method_11<uint>(intptr_.smethod_8(int_)) == 0)
					{
						smethod_19(100);
					}
					if (flag)
					{
						throw smethod_20(Class178.smethod_0(28330));
					}
					int num = method_11<int>(intptr_.smethod_8(int_3));
					if (num != 0)
					{
						vmethod_6(intptr_);
						Class171.smethod_108((Class83)this, intPtr3);
						throw smethod_22(Class178.smethod_0(30909), (Exception)smethod_21(num));
					}
					IntPtr result = (Class171.smethod_419(method_19()) ? ((IntPtr)method_11<uint>(intptr_.smethod_8(int_2))) : method_11<IntPtr>(intptr_.smethod_8(int_2)));
					vmethod_6(intptr_);
					Class171.smethod_108((Class83)this, intPtr3);
					return result;
				}
				Class171.smethod_108((Class83)this, intPtr3);
				throw smethod_13(Class178.smethod_0(30694));
			}
			throw smethod_13(Class178.smethod_0(12662));
		}
		throw smethod_12(smethod_11(Class178.smethod_0(28151), string_0, Class178.smethod_0(3656)));
	}

	private IntPtr method_24(IntPtr intptr_1, IntPtr intptr_2, IntPtr intptr_3, byte[] byte_0, out int int_1, out int int_2, out int int_3)
	{
		Class124.Struct53 @struct = default(Class124.Struct53);
		@struct.enum21_0 = Class124.Enum21.flag_2;
		Class124.Struct53 struct53_ = @struct;
		if (!(Class127.bool_0 ? Class171.Wow64GetThreadContext(intptr_1, ref struct53_) : Class171.GetThreadContext(intptr_1, ref struct53_)))
		{
			Class171.ResumeThread(intptr_1);
			Class171.smethod_108((Class83)this, intptr_1);
			throw smethod_13(Class178.smethod_0(30974));
		}
		if (struct53_.uint_18 != 51)
		{
			IntPtr intPtr = Class171.smethod_141(this, intptr_2, intptr_3, byte_0, out struct53_, out int_1, out int_2, ref int_3);
			if (intPtr == IntPtr.Zero)
			{
				vmethod_6(intPtr);
				Class171.ResumeThread(intptr_1);
				Class171.smethod_108((Class83)this, intptr_1);
				throw smethod_15(Class178.smethod_0(31039));
			}
			struct53_.uint_17 = (uint)(int)intPtr;
			if (!(Class127.bool_0 ? Class171.Wow64SetThreadContext(intptr_1, ref struct53_) : Class171.SetThreadContext_1(intptr_1, ref struct53_)))
			{
				vmethod_6(intPtr);
				Class171.ResumeThread(intptr_1);
				Class171.smethod_108((Class83)this, intptr_1);
				throw smethod_13(Class178.smethod_0(31140));
			}
			return intPtr;
		}
		Class171.ResumeThread(intptr_1);
		smethod_19(1);
		Class171.SuspendThread(intptr_1);
		return method_24(intptr_1, intptr_2, intptr_3, byte_0, out int_1, out int_2, out int_3);
	}

	private IntPtr method_25(IntPtr intptr_1, IntPtr intptr_2, IntPtr intptr_3, byte[] byte_0, out int int_1, out int int_2, out int int_3)
	{
		Class124.Struct54 @struct = default(Class124.Struct54);
		@struct.enum22_0 = Class124.Enum22.flag_1;
		Class124.Struct54 struct54_ = @struct;
		if (!Class171.smethod_387(ref struct54_, intptr_1))
		{
			Class171.ResumeThread(intptr_1);
			Class171.smethod_108((Class83)this, intptr_1);
			throw smethod_13(Class178.smethod_0(30974));
		}
		IntPtr intPtr = Class171.smethod_177(this, intptr_2, intptr_3, byte_0, out struct54_, out int_1, out int_2, ref int_3);
		if (!(intPtr == IntPtr.Zero))
		{
			struct54_.ulong_28 = (ulong)(long)intPtr;
			if (!Class171.smethod_368(ref struct54_, intptr_1))
			{
				vmethod_6(intPtr);
				Class171.ResumeThread(intptr_1);
				Class171.smethod_108((Class83)this, intptr_1);
				throw smethod_13(Class178.smethod_0(31140));
			}
			return intPtr;
		}
		vmethod_6(intPtr);
		Class171.ResumeThread(intptr_1);
		Class171.smethod_108((Class83)this, intptr_1);
		throw smethod_15(Class178.smethod_0(31039));
	}

	static PlatformNotSupportedException smethod_7(string string_0)
	{
		return new PlatformNotSupportedException(string_0);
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

	static MissingMethodException smethod_14(string string_0)
	{
		return new MissingMethodException(string_0);
	}

	static InvalidOperationException smethod_15(string string_0)
	{
		return new InvalidOperationException(string_0);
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

	static void smethod_19(int int_1)
	{
		Thread.Sleep(int_1);
	}

	static Exception smethod_20(string string_0)
	{
		return new Exception(string_0);
	}

	static Win32Exception smethod_21(int int_1)
	{
		return new Win32Exception(int_1);
	}

	static Exception smethod_22(string string_0, Exception exception_0)
	{
		return new Exception(string_0, exception_0);
	}
}
