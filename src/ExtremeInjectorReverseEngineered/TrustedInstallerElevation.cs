#if MODDED
using System.ComponentModel;
using System.Runtime.InteropServices;

internal static class TrustedInstallerElevation
{
	private const string NativeLibrary = "TiElevate.dll";

	[DllImport(NativeLibrary, CallingConvention = CallingConvention.StdCall)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool IsRunningAsTrustedInstaller();

	[DllImport(NativeLibrary, CallingConvention = CallingConvention.StdCall)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool IsRunningAsSystem();

	[DllImport(NativeLibrary, CallingConvention = CallingConvention.StdCall)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool IsElevatedIdentity();

	[DllImport(NativeLibrary, CallingConvention = CallingConvention.StdCall)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool ElevateToTrustedInstaller();

	[DllImport(NativeLibrary, CallingConvention = CallingConvention.StdCall)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool DegradeToInteractiveUser();

	[DllImport(NativeLibrary, CallingConvention = CallingConvention.StdCall)]
	private static extern uint TiGetLastError();

	[DllImport(NativeLibrary, CallingConvention = CallingConvention.StdCall)]
	private static extern uint TiGetFailStep();

	private static string DescribeStep(uint step)
	{
		switch (step)
		{
			case 1:  return "enable privileges";
			case 2:  return "obtain winlogon PID";
			case 3:  return "OpenProcess(winlogon)";
			case 4:  return "impersonate SYSTEM token";
			case 5:  return "obtain TrustedInstaller PID";
			case 6:  return "obtain TrustedInstaller TID";
			case 7:  return "OpenThread(TI)";
			case 8:  return "NtImpersonateThread";
			case 9:  return "OpenThreadToken";
			case 10: return "DuplicateTokenEx";
			case 11: return "CreateProcess (launch)";
			case 12: return "degrade: obtain shell PID";
			case 13: return "degrade: OpenProcess(explorer)";
			case 14: return "degrade: OpenProcessToken";
			case 15: return "degrade: DuplicateTokenEx";
			case 16: return "degrade: CreateProcess (launch)";
			default: return "unknown stage";
		}
	}

	internal static string LastError { get; private set; }

	internal static bool IsElevated()
	{
		try { return IsElevatedIdentity(); }
		catch { return false; }
	}

	internal static bool Elevate()
	{
		LastError = null;
		bool ok = ElevateToTrustedInstaller();
		if (!ok)
		{
			uint err = TiGetLastError();
			uint step = TiGetFailStep();
			LastError = "Failed at: " + DescribeStep(step) +
			            "\r\nWin32: " + new Win32Exception((int)err).Message +
			            " (0x" + err.ToString("X8") + ")";
		}
		return ok;
	}

	internal static bool Degrade()
	{
		LastError = null;
		bool ok = DegradeToInteractiveUser();
		if (!ok)
		{
			uint err = TiGetLastError();
			uint step = TiGetFailStep();
			LastError = "Failed at: " + DescribeStep(step) +
			            "\r\nWin32: " + new Win32Exception((int)err).Message +
			            " (0x" + err.ToString("X8") + ")";
		}
		return ok;
	}
}
#endif
