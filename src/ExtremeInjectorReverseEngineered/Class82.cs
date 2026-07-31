using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

internal abstract class Class82
{
	[CompilerGenerated]
	private int int_0;

	[CompilerGenerated]
	private IntPtr intptr_0;

	[CompilerGenerated]
	private bool bool_0;

	[CompilerGenerated]
	private Interface4 interface4_0;

	[SpecialName]
	[CompilerGenerated]
	public int method_0()
	{
		return int_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_1(int int_1)
	{
		int_0 = int_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public IntPtr method_2()
	{
		return intptr_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_3(IntPtr intptr_1)
	{
		intptr_0 = intptr_1;
	}

	[SpecialName]
	[CompilerGenerated]
	protected bool method_4()
	{
		return bool_0;
	}

	[SpecialName]
	[CompilerGenerated]
	protected void method_5(bool bool_1)
	{
		bool_0 = bool_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public Interface4 method_6()
	{
		return interface4_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_7(Interface4 interface4_1)
	{
		interface4_0 = interface4_1;
	}

	protected Class82()
	{
	}

	protected Class82(int int_1)
	{
		method_1(int_1);
	}

	protected Class82(IntPtr intptr_1)
	{
		method_1(-1);
		method_3(intptr_1);
	}

	protected internal bool method_8(int int_1)
	{
		if (method_0() != int_1 || method_2() == IntPtr.Zero)
		{
			method_1(int_1);
			if (method_2() != IntPtr.Zero)
			{
				Class171.smethod_383(this);
			}
			________________________________________();
		}
		return method_2() != IntPtr.Zero;
	}

	protected virtual void ________________________________________()
	{
		if (method_6() != null)
		{
			method_3(method_6().imethod_0(method_2(), method_0()));
		}
		else if (method_2() == IntPtr.Zero && method_0() != -1)
		{
			method_3(Class171.OpenProcess(Class124.Enum32.flag_3 | Class124.Enum32.flag_4 | Class124.Enum32.flag_5 | Class124.Enum32.flag_9, bool_0: false, method_0()));
		}
	}

	protected virtual void vmethod_0(IntPtr intptr_1, IntPtr intptr_2, UIntPtr uintptr_0, out UIntPtr uintptr_1)
	{
		if (method_6() != null)
		{
			method_6().imethod_1(method_2(), intptr_1, intptr_2, uintptr_0, out uintptr_1);
			return;
		}
		if (Class171.ReadProcessMemory(method_2(), intptr_1, intptr_2, uintptr_0, out uintptr_1))
		{
			if (!(uintptr_0 != uintptr_1))
			{
				return;
			}
			throw smethod_0("Unable to read entire buffer from the specified pointer.");
		}
		throw smethod_0("Unable to read memory from the specified pointer.");
	}

	protected void method_9(IntPtr intptr_1, IntPtr intptr_2, UIntPtr uintptr_0)
	{
		vmethod_0(intptr_1, intptr_2, uintptr_0, out var _);
	}

	protected internal unsafe T[] method_10<T>(IntPtr intptr_1, int int_1)
	{
		________________________________________();
		Type type = smethod_1(typeof(T).TypeHandle);
		if ((object)type != smethod_1(typeof(byte).TypeHandle))
		{
			int num = Class127.smethod_1<T>();
			int num2 = num * int_1;
			IntPtr intPtr = smethod_2(num2);
			method_9(intptr_1, intPtr, (UIntPtr)(ulong)num2);
			T[] array = new T[int_1];
			for (int i = 0; i < int_1; i++)
			{
				array[i] = (T)smethod_3(intPtr.smethod_8(i * num), type);
			}
			smethod_4(intPtr);
			return array;
		}
		byte[] array2 = new byte[int_1];
		fixed (byte* ptr = array2)
		{
			method_9(intptr_1, (IntPtr)ptr, (UIntPtr)(ulong)int_1);
		}
		return (T[])(object)array2;
	}

	protected internal T method_11<T>(IntPtr intptr_1)
	{
		return (T)method_12(smethod_1(typeof(T).TypeHandle), intptr_1);
	}

	protected object method_12(Type type_0, IntPtr intptr_1)
	{
		________________________________________();
		int num = Class171.smethod_227(type_0);
		IntPtr intPtr = smethod_2(num);
		method_9(intptr_1, intPtr, (UIntPtr)(ulong)num);
		object result = smethod_3(intPtr, type_0);
		smethod_4(intPtr);
		return result;
	}

	protected internal bool method_13<T>(IntPtr intptr_1, T gparam_0)
	{
		________________________________________();
		int num = Class127.smethod_1<T>();
		IntPtr intptr_2 = smethod_2(num);
		smethod_5((object)gparam_0, intptr_2, bool_1: false);
		bool result = vmethod_2(intptr_2, intptr_1, (UIntPtr)(ulong)num);
		smethod_4(intptr_2);
		return result;
	}

	protected virtual bool vmethod_1(IntPtr intptr_1, IntPtr intptr_2, UIntPtr uintptr_0)
	{
		if (method_6() != null)
		{
			return method_6().imethod_2(method_2(), intptr_1, intptr_2, uintptr_0);
		}
		UIntPtr uintptr_;
		return Class171.WriteProcessMemory(method_2(), intptr_2, intptr_1, uintptr_0, out uintptr_);
	}

	protected virtual bool vmethod_2(IntPtr intptr_1, IntPtr intptr_2, UIntPtr uintptr_0)
	{
		bool result;
		if (!(result = vmethod_1(intptr_1, intptr_2, uintptr_0)) && method_4())
		{
			if (!vmethod_3(intptr_2, (long)(ulong)uintptr_0, Class124.Enum34.flag_2, out var enum34_) || !vmethod_1(intptr_1, intptr_2, uintptr_0) || !method_14(intptr_2, (long)(ulong)uintptr_0, enum34_))
			{
				throw smethod_0("Unable to write buffer to the specified pointer.");
			}
			result = true;
		}
		return result;
	}

	protected virtual bool vmethod_3(IntPtr intptr_1, long long_0, Class124.Enum34 enum34_0, out Class124.Enum34 enum34_1)
	{
		if (method_6() != null)
		{
			return method_6().imethod_3(method_2(), intptr_1, long_0, enum34_0, out enum34_1);
		}
		return Class171.VirtualProtectEx(method_2(), intptr_1, (UIntPtr)(ulong)long_0, enum34_0, out enum34_1);
	}

	protected bool method_14(IntPtr intptr_1, long long_0, Class124.Enum34 enum34_0)
	{
		Class124.Enum34 enum34_;
		return vmethod_3(intptr_1, long_0, enum34_0, out enum34_);
	}

	protected virtual IntPtr vmethod_4(IntPtr intptr_1, long long_0, Class124.Enum34 enum34_0)
	{
		if (method_6() != null)
		{
			return method_6().imethod_4(method_2(), intptr_1, long_0, enum34_0);
		}
		return Class171.VirtualAllocEx(method_2(), intptr_1, (UIntPtr)(ulong)long_0, Class124.Enum33.flag_0 | Class124.Enum33.flag_1, enum34_0);
	}

	protected internal IntPtr method_15(IntPtr intptr_1, long long_0, Class124.Enum34 enum34_0)
	{
		IntPtr result;
		if ((result = vmethod_4(intptr_1, long_0, enum34_0)) == IntPtr.Zero && intptr_1 != IntPtr.Zero)
		{
			return method_15(IntPtr.Zero, long_0, enum34_0);
		}
		return result;
	}

	protected virtual bool vmethod_5(IntPtr intptr_1, long long_0, Class124.Enum28 enum28_0)
	{
		if (method_6() != null)
		{
			return method_6().imethod_5(method_2(), intptr_1, long_0, enum28_0);
		}
		return Class171.VirtualFreeEx(method_2(), intptr_1, (UIntPtr)(ulong)long_0, enum28_0);
	}

	protected virtual bool vmethod_6(IntPtr intptr_1)
	{
		return Class171.VirtualFreeEx(method_2(), intptr_1, UIntPtr.Zero, Class124.Enum28.const_1);
	}

	protected internal unsafe bool method_16<T>(IntPtr intptr_1, T[] gparam_0)
	{
		________________________________________();
		int num = gparam_0.Length;
		int num2 = Class127.smethod_1<T>();
		if ((object)smethod_1(typeof(T).TypeHandle) != smethod_1(typeof(byte).TypeHandle))
		{
			int num3 = num2 * num;
			IntPtr intptr_2 = smethod_2(num3);
			for (int i = 0; i < num; i++)
			{
				smethod_5((object)gparam_0[i], intptr_2.smethod_8(i * num2), bool_1: false);
			}
			bool result = vmethod_2(intptr_2, intptr_1, (UIntPtr)(ulong)num3);
			smethod_4(intptr_2);
			return result;
		}
		byte[] array = (byte[])(object)gparam_0;
		if (array.Length != 0)
		{
			fixed (byte* ptr = array)
			{
				return vmethod_2((IntPtr)ptr, intptr_1, (UIntPtr)(ulong)array.Length);
			}
		}
		return true;
	}

	static AccessViolationException smethod_0(string string_0)
	{
		return new AccessViolationException(string_0);
	}

	static Type smethod_1(RuntimeTypeHandle runtimeTypeHandle_0)
	{
		return Type.GetTypeFromHandle(runtimeTypeHandle_0);
	}

	static IntPtr smethod_2(int int_1)
	{
		return Marshal.AllocHGlobal(int_1);
	}

	static object smethod_3(IntPtr intptr_1, Type type_0)
	{
		return Marshal.PtrToStructure(intptr_1, type_0);
	}

	static void smethod_4(IntPtr intptr_1)
	{
		Marshal.FreeHGlobal(intptr_1);
	}

	static void smethod_5(object object_0, IntPtr intptr_1, bool bool_1)
	{
		Marshal.StructureToPtr(object_0, intptr_1, bool_1);
	}
}
