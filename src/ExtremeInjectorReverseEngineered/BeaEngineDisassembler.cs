using System;
using System.Runtime.InteropServices;

internal static class BeaEngineDisassembler
{
	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	internal delegate int DisassembleDelegate(ref Struct30 disassembly);

	internal static DisassembleDelegate Disassemble;

	static BeaEngineDisassembler()
	{
		Disassemble = (DisassembleDelegate)GetDelegate(new Class123(Class127.bool_0 ? Class171.LoadBeaEngineX64() : Class171.LoadBeaEngineX86()).method_2(Class127.bool_0 ? "Disasm" : "_Disasm@4"), GetType(typeof(DisassembleDelegate).TypeHandle));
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
