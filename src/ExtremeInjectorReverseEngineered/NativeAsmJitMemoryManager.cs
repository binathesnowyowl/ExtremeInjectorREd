using System;
using System.Runtime.InteropServices;

internal sealed class NativeAsmJitMemoryManager : AsmJitMemoryManager
{
	[UnmanagedFunctionPointer(CallingConvention.ThisCall)]
	private delegate void FreeThisCallDelegate(IntPtr instance, IntPtr address);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate void FreeCdeclDelegate(IntPtr instance, IntPtr address);

	internal IntPtr NativeInstance;

	internal NativeAsmJitMemoryManager(IntPtr nativeInstance)
	{
		NativeInstance = nativeInstance;
	}

	private T GetVirtualMethod<T>(int slot)
	{
		return (T)(object)GetDelegate(ReadPointer(ReadPointer(NativeInstance), slot * IntPtr.Size), GetType(typeof(T).TypeHandle));
	}

	public override void Free(IntPtr address)
	{
		if (Class49.bool_0)
		{
			GetVirtualMethod<FreeCdeclDelegate>(2)(NativeInstance, address);
		}
		else
		{
			GetVirtualMethod<FreeThisCallDelegate>(2)(NativeInstance, address);
		}
	}

	static IntPtr ReadPointer(IntPtr address)
	{
		return Marshal.ReadIntPtr(address);
	}

	static IntPtr ReadPointer(IntPtr address, int offset)
	{
		return Marshal.ReadIntPtr(address, offset);
	}

	static Type GetType(RuntimeTypeHandle typeHandle)
	{
		return Type.GetTypeFromHandle(typeHandle);
	}

	static Delegate GetDelegate(IntPtr functionPointer, Type delegateType)
	{
		return Marshal.GetDelegateForFunctionPointer(functionPointer, delegateType);
	}
}
