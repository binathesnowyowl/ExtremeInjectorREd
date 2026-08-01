using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using Microsoft.Win32.SafeHandles;

public sealed class TargetProcess
{
	private sealed class Class73 : WaitHandle
	{
		public Class73(IntPtr intptr_0)
		{
			smethod_1((WaitHandle)this, smethod_0(intptr_0, bool_0: true));
		}

		static SafeWaitHandle smethod_0(IntPtr intptr_0, bool bool_0)
		{
			return new SafeWaitHandle(intptr_0, bool_0);
		}

		static void smethod_1(WaitHandle waitHandle_0, SafeWaitHandle safeWaitHandle_0)
		{
			waitHandle_0.SafeWaitHandle = safeWaitHandle_0;
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class Class74
	{
		public static readonly Class74 CacheSlot_GClass2_9 = new Class74();

		public static Func<ProcessModuleInfo, bool> Delegate_GClass2_9_57_0;

		public static Func<ProcessModuleInfo, bool> Delegate_GClass2_9_57_1;

		internal bool method_0(ProcessModuleInfo gclass1_0)
		{
			return gclass1_0.method_10();
		}

		internal bool method_1(ProcessModuleInfo gclass1_0)
		{
			return Class171.smethod_109(gclass1_0);
		}
	}

	[CompilerGenerated]
	private int int_0;

	[CompilerGenerated]
	private string string_0;

	[CompilerGenerated]
	private string string_1;

	[CompilerGenerated]
	private bool bool_0;

	[CompilerGenerated]
	private bool bool_1;

	[CompilerGenerated]
	private IntPtr intptr_0;

	internal bool bool_2;

	internal bool bool_3 = true;

	internal bool bool_4;

	private List<Class82> list_0 = new List<Class82>();

	internal List<ProcessModuleInfo> list_1 = new List<ProcessModuleInfo>();

	internal Dictionary<ProcessModuleInfo, List<Class152>> dictionary_0 = new Dictionary<ProcessModuleInfo, List<Class152>>();

	internal GClass3 gclass3_0;

	internal static readonly bool bool_5 = Class171.GetProcAddress(Class171.GetModuleHandle("kernel32.dll"), "GetProcessDEPPolicy") != IntPtr.Zero;

	[SpecialName]
	[CompilerGenerated]
	public int method_0()
	{
		return int_0;
	}

	[SpecialName]
	[CompilerGenerated]
	private void method_1(int int_1)
	{
		int_0 = int_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public string method_2()
	{
		return string_0;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void method_3(string string_2)
	{
		string_0 = string_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public string method_4()
	{
		return string_1;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void method_5(string string_2)
	{
		string_1 = string_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool method_6()
	{
		return bool_0;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void method_7(bool bool_6)
	{
		bool_0 = bool_6;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool method_8()
	{
		return bool_1;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void method_9(bool bool_6)
	{
		bool_1 = bool_6;
	}

	[SpecialName]
	[CompilerGenerated]
	public IntPtr method_10()
	{
		return intptr_0;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void method_11(IntPtr intptr_1)
	{
		intptr_0 = intptr_1;
	}

	internal T method_12<T>(T gparam_0) where T : Class82
	{
		if (gparam_0.method_0() == Class171.GetCurrentProcessId())
		{
			return gparam_0;
		}
		list_0.Add(gparam_0);
		if (!bool_4)
		{
			IntPtr intPtr = Class171.smethod_245(this, Class124.Enum32.flag_11, bool_0: false, method_0());
			if (intPtr != IntPtr.Zero)
			{
				smethod_0((WaitHandle)new Class73(intPtr), new WaitOrTimerCallback(method_13), (object)null, -1, bool_6: true);
				bool_4 = true;
			}
		}
		return gparam_0;
	}

	private void method_13(object object_0, bool bool_6)
	{
		foreach (Class82 item in list_0)
		{
			Class171.smethod_383(item);
		}
		if (method_10() != IntPtr.Zero)
		{
			Class171.CloseHandle(method_10());
		}
		method_11(IntPtr.Zero);
		list_0.Clear();
		bool_3 = false;
	}

	internal TargetProcess(uint uint_0)
	{
		method_1((int)uint_0);
	}

	static RegisteredWaitHandle smethod_0(WaitHandle waitHandle_0, WaitOrTimerCallback waitOrTimerCallback_0, object object_0, int int_1, bool bool_6)
	{
		return ThreadPool.RegisterWaitForSingleObject(waitHandle_0, waitOrTimerCallback_0, object_0, int_1, bool_6);
	}
}
