using System;
using System.Runtime.InteropServices;

internal abstract class AsmJitMemoryManager
{
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	internal delegate IntPtr GetGlobalMemoryManagerDelegate();

	internal static GetGlobalMemoryManagerDelegate GetGlobalMemoryManager;

	static AsmJitMemoryManager()
	{
		GetGlobalMemoryManager = Class51.smethod_0<GetGlobalMemoryManagerDelegate>(Class49.bool_0 ? "?getGlobal@MemoryManager@AsmJit@@SAPEAU12@XZ" : "?getGlobal@MemoryManager@AsmJit@@SAPAU12@XZ");
	}

	public abstract void Free(IntPtr address);
}
