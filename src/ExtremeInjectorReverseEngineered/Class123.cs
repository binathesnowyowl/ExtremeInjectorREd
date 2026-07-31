using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

internal sealed class Class123
{
	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private delegate bool Delegate45(IntPtr intptr_0, uint uint_0, IntPtr intptr_1);

	private readonly Class154 class154_0;

	private byte[] byte_0;

	private Delegate45 delegate45_0;

	private readonly List<Delegate45> list_0 = new List<Delegate45>();

	private readonly List<IntPtr> list_1 = new List<IntPtr>();

	[CompilerGenerated]
	private IntPtr intptr_0;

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

	[SpecialName]
	[CompilerGenerated]
	public IntPtr method_0()
	{
		return intptr_0;
	}

	[SpecialName]
	[CompilerGenerated]
	private void method_1(IntPtr intptr_1)
	{
		intptr_0 = intptr_1;
	}

	public Class123(Class154 class154_1, bool bool_0 = true)
	{
		class154_0 = class154_1;
		if (class154_0 == null)
		{
			throw smethod_0("The module bytes do not represent a valid portable executable image.");
		}
		if ((Class171.smethod_19(class154_0) && IntPtr.Size != 4) || (!Class171.smethod_19(class154_0) && IntPtr.Size != 8))
		{
			throw smethod_0("The image format of the module bytes does not match the process.");
		}
		method_3(bool_0);
	}

	public Class123(byte[] byte_1, bool bool_0 = true)
		: this(Class171.smethod_351(byte_1, Enum39.const_0), bool_0)
	{
		((IDisposable)class154_0).Dispose();
	}

	public IntPtr method_2(string string_0)
	{
		if (class154_0.method_14() != null && !(method_0() == IntPtr.Zero))
		{
			foreach (Class152 item in class154_0.method_14().list_1)
			{
				if (item.method_0() && smethod_1(item.method_4(), string_0))
				{
					return method_0().smethod_9(item.method_6());
				}
			}
			return IntPtr.Zero;
		}
		return IntPtr.Zero;
	}

	private void method_3(bool bool_0)
	{
		method_1(Class171.VirtualAlloc((IntPtr)(long)class154_0.method_6().method_3().imethod_17(), (UIntPtr)class154_0.method_6().method_3().imethod_29(), Class124.Enum33.flag_0 | Class124.Enum33.flag_1, Class124.Enum34.flag_6));
		if (method_0() == IntPtr.Zero)
		{
			method_1(Class171.VirtualAlloc(IntPtr.Zero, (UIntPtr)class154_0.method_6().method_3().imethod_29(), Class124.Enum33.flag_0 | Class124.Enum33.flag_1, Class124.Enum34.flag_6));
		}
		if (bool_0)
		{
			int num = (int)(class154_0.method_4().method_0() + class154_0.method_6().method_3().imethod_31());
			Stream stream = Class171.smethod_259(class154_0, 0L, num);
			try
			{
				byte[] array = new byte[num];
				smethod_2(stream, array, 0, num);
				smethod_3(array, 0, method_0(), array.Length);
			}
			finally
			{
				if (stream != null)
				{
					smethod_4((IDisposable)stream);
				}
			}
		}
		method_8();
		if (class154_0.method_16() != null)
		{
			IntPtr intPtr = method_0().smethod_11((IntPtr)(long)class154_0.method_6().method_3().imethod_17());
			if (intPtr != IntPtr.Zero)
			{
				method_7(intPtr);
			}
		}
		method_5(class154_0.method_10());
		if (class154_0.method_12() != null)
		{
			method_5(class154_0.method_12());
		}
		method_4();
		if (class154_0.method_20() != null)
		{
			foreach (ulong item in class154_0.method_20().list_0)
			{
				long long_ = (long)(item - class154_0.method_6().method_3().imethod_17());
				IntPtr intptr_ = method_0().smethod_9(long_);
				Delegate45 @delegate = (Delegate45)smethod_6(intptr_, smethod_5(typeof(Delegate45).TypeHandle));
				if (@delegate(method_0(), 1u, IntPtr.Zero))
				{
					list_0.Add(@delegate);
					continue;
				}
				throw new Exception("The TLS callback function at 0x" + intptr_.ToString("X") + " returned FALSE.");
			}
		}
		if (class154_0.method_6().method_3().imethod_11() != 0)
		{
			IntPtr ptr = method_0().smethod_9(class154_0.method_6().method_3().imethod_11());
			delegate45_0 = (Delegate45)Marshal.GetDelegateForFunctionPointer(ptr, typeof(Delegate45));
			if (!delegate45_0(method_0(), 1u, IntPtr.Zero))
			{
				throw new Exception("The entry point function returned FALSE.");
			}
		}
	}

	private void method_4()
	{
		foreach (GClass5 item in class154_0.method_8())
		{
			IntPtr intPtr = method_0().smethod_9(item.method_4());
			if ((item.method_18() & Enum41.flag_28) != Enum41.flag_28)
			{
				bool flag = ((uint)item.method_18() & 0x80000000u) == 2147483648u;
				bool flag2 = (item.method_18() & Enum41.flag_33) == Enum41.flag_33;
				bool flag3 = (item.method_18() & Enum41.flag_32) == Enum41.flag_32;
				Class124.Enum34 @enum = enum34_0[flag3 ? 1 : 0][flag2 ? 1 : 0][flag ? 1 : 0];
				if ((item.method_18() & Enum41.flag_29) == Enum41.flag_29)
				{
					@enum |= Class124.Enum34.flag_9;
				}
				if (!Class171.VirtualProtect(intPtr, (UIntPtr)item.method_2(), @enum, out Class124.Enum34 _))
				{
					throw smethod_8(smethod_7("Unable to change the protection of the section, '", item.method_0(), "'."));
				}
			}
			else
			{
				Class171.VirtualFree(intPtr, (UIntPtr)item.method_2(), Class124.Enum28.const_0);
			}
		}
	}

	private void method_5(Class148 class148_0)
	{
		if (byte_0 == null)
		{
			byte_0 = method_6();
		}
		IntPtr intPtr = Class124.intptr_0;
		IntPtr intptr_ = IntPtr.Zero;
		if (byte_0 != null)
		{
			string string_ = smethod_9();
			smethod_10(string_, byte_0);
			Class124.Struct49 @struct = default(Class124.Struct49);
			@struct.int_0 = smethod_11(smethod_5(typeof(Class124.Struct49).TypeHandle));
			@struct.string_0 = string_;
			Class124.Struct49 struct49_ = @struct;
			intPtr = Class171.CreateActCtx(ref struct49_);
			Class171.ActivateActCtx(intPtr, out intptr_);
			smethod_12(string_);
		}
		int num = 0;
		while (true)
		{
			if (num < class148_0.list_0.Count)
			{
				Class160 @class = class148_0.list_0[num];
				IntPtr ptr = method_0().smethod_9(@class.method_6());
				string text = @class.method_12();
				IntPtr intPtr2 = Class171.LoadLibrary(text);
				if (!(intPtr2 == IntPtr.Zero))
				{
					list_1.Add(intPtr2);
					foreach (Class164 item in @class.method_8())
					{
						string text2 = (item.method_7() ? ((char)item.method_2()).ToString() : item.method_4());
						IntPtr procAddress = Class171.GetProcAddress(intPtr2, text2);
						if (!(procAddress == IntPtr.Zero) || item.method_7())
						{
							Marshal.WriteIntPtr(ptr, procAddress);
							ptr = ptr.smethod_8(IntPtr.Size);
							continue;
						}
						throw new MissingMethodException("Unable to find the function '" + text2 + "' inside the module, '" + text + "'.");
					}
					num++;
					continue;
				}
				throw smethod_13(smethod_7("Unable to load the module '", text, "'. Make sure the file exists and try again."));
			}
			if (intPtr != Class124.intptr_0)
			{
				Class171.DeactivateActCtx(0, intptr_);
				Class171.ReleaseActCtx(intPtr);
			}
			break;
		}
	}

	private byte[] method_6()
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
				smethod_2(stream, array, 0, array.Length);
			}
			finally
			{
				if (stream != null)
				{
					smethod_4((IDisposable)stream);
				}
			}
			return array;
		}
		return null;
	}

	private void method_7(IntPtr intptr_1)
	{
		foreach (Class145 item in class154_0.method_16().list_0)
		{
			foreach (Class144 item2 in item.list_0)
			{
				if (item2.method_2() == GEnum0.Dir64 || item2.method_2() == GEnum0.HighLow)
				{
					IntPtr intptr_2 = method_0().smethod_9(item.method_0() + item2.method_0());
					IntPtr intPtr = smethod_14(intptr_2);
					smethod_15(intptr_2, intPtr.smethod_10(intptr_1));
				}
			}
		}
	}

	private void method_8()
	{
		foreach (GClass5 item in class154_0.method_8())
		{
			if (item.method_6() != 0)
			{
				IntPtr intptr_ = Class171.VirtualAlloc(method_0().smethod_9(item.method_4()), (UIntPtr)item.method_6(), Class124.Enum33.flag_0, Class124.Enum34.flag_6);
				Stream stream = Class171.smethod_259(class154_0, (long)item.method_8(), (int)item.method_6());
				try
				{
					byte[] array = new byte[item.method_6()];
					smethod_2(stream, array, 0, array.Length);
					smethod_3(array, 0, intptr_, array.Length);
				}
				finally
				{
					if (stream != null)
					{
						smethod_4((IDisposable)stream);
					}
				}
			}
			else
			{
				IntPtr intPtr = Class171.VirtualAlloc(method_0().smethod_9(item.method_4()), (UIntPtr)item.method_2(), Class124.Enum33.flag_0, Class124.Enum34.flag_6);
				long long_ = item.method_2();
				Class171.smethod_356(long_, intPtr, (byte)0);
			}
		}
	}

	static BadImageFormatException smethod_0(string string_0)
	{
		return new BadImageFormatException(string_0);
	}

	static bool smethod_1(string string_0, string string_1)
	{
		return string_0 == string_1;
	}

	static int smethod_2(Stream stream_0, byte[] byte_1, int int_0, int int_1)
	{
		return stream_0.Read(byte_1, int_0, int_1);
	}

	static void smethod_3(byte[] byte_1, int int_0, IntPtr intptr_1, int int_1)
	{
		Marshal.Copy(byte_1, int_0, intptr_1, int_1);
	}

	static void smethod_4(IDisposable idisposable_0)
	{
		idisposable_0.Dispose();
	}

	static Type smethod_5(RuntimeTypeHandle runtimeTypeHandle_0)
	{
		return Type.GetTypeFromHandle(runtimeTypeHandle_0);
	}

	static Delegate smethod_6(IntPtr intptr_1, Type type_0)
	{
		return Marshal.GetDelegateForFunctionPointer(intptr_1, type_0);
	}

	static string smethod_7(string string_0, string string_1, string string_2)
	{
		return string_0 + string_1 + string_2;
	}

	static AccessViolationException smethod_8(string string_0)
	{
		return new AccessViolationException(string_0);
	}

	static string smethod_9()
	{
		return Path.GetTempFileName();
	}

	static void smethod_10(string string_0, byte[] byte_1)
	{
		File.WriteAllBytes(string_0, byte_1);
	}

	static int smethod_11(Type type_0)
	{
		return Marshal.SizeOf(type_0);
	}

	static void smethod_12(string string_0)
	{
		File.Delete(string_0);
	}

	static DllNotFoundException smethod_13(string string_0)
	{
		return new DllNotFoundException(string_0);
	}

	static IntPtr smethod_14(IntPtr intptr_1)
	{
		return Marshal.ReadIntPtr(intptr_1);
	}

	static void smethod_15(IntPtr intptr_1, IntPtr intptr_2)
	{
		Marshal.WriteIntPtr(intptr_1, intptr_2);
	}
}
