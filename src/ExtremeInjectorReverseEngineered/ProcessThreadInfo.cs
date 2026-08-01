using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;

internal sealed class ProcessThreadInfo
{
	[CompilerGenerated]
	private int threadId;

	[CompilerGenerated]
	private IntPtr startAddress;

	[CompilerGenerated]
	private int basePriority;

	[CompilerGenerated]
	private int priority;

	[CompilerGenerated]
	private IntPtr tebAddress;

	[CompilerGenerated]
	private ThreadPriorityLevel priorityLevel;

	private TargetProcess targetProcess;

	[SpecialName]
	[CompilerGenerated]
	public int GetThreadId()
	{
		return threadId;
	}

	[SpecialName]
	[CompilerGenerated]
	private void SetThreadId(int value)
	{
		threadId = value;
	}

	[SpecialName]
	[CompilerGenerated]
	public IntPtr GetStartAddress()
	{
		return startAddress;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void SetStartAddress(IntPtr value)
	{
		startAddress = value;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void SetBasePriority(int value)
	{
		basePriority = value;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void SetPriority(int value)
	{
		priority = value;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void SetTebAddress(IntPtr value)
	{
		tebAddress = value;
	}

	[SpecialName]
	[CompilerGenerated]
	public ThreadPriorityLevel GetPriorityLevel()
	{
		return priorityLevel;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void SetPriorityLevel(ThreadPriorityLevel value)
	{
		priorityLevel = value;
	}

	[SpecialName]
	public NativeThreadInfo GetNativeThreadInfo()
	{
		foreach (NativeProcessInfo processInfo in Class171.EnumerateNativeProcesses())
		{
			if (processInfo.GetProcessRecord().UniqueProcessId.ToInt64() != targetProcess.method_0())
			{
				continue;
			}
			foreach (Class124.SystemThreadInformation threadRecord in processInfo.GetThreadRecords())
			{
				if (threadRecord.ClientId.intptr_1.ToInt64() == GetThreadId())
				{
					return new NativeThreadInfo(threadRecord);
				}
			}
		}
		return null;
	}

	internal ProcessThreadInfo(TargetProcess targetProcess, int threadId)
	{
		this.targetProcess = targetProcess;
		SetThreadId(threadId);
	}
}
