using System.Collections.Generic;
using System.Runtime.CompilerServices;

internal sealed class NativeProcessInfo
{
	[CompilerGenerated]
	private Class124.SystemProcessInformation processRecord;

	[CompilerGenerated]
	private List<Class124.SystemThreadInformation> threadRecords;

	[SpecialName]
	[CompilerGenerated]
	public Class124.SystemProcessInformation GetProcessRecord()
	{
		return processRecord;
	}

	[SpecialName]
	[CompilerGenerated]
	public void SetProcessRecord(Class124.SystemProcessInformation value)
	{
		processRecord = value;
	}

	[SpecialName]
	[CompilerGenerated]
	public List<Class124.SystemThreadInformation> GetThreadRecords()
	{
		return threadRecords;
	}

	[SpecialName]
	[CompilerGenerated]
	public void SetThreadRecords(List<Class124.SystemThreadInformation> value)
	{
		threadRecords = value;
	}

	public NativeProcessInfo()
	{
		SetThreadRecords(new List<Class124.SystemThreadInformation>());
	}
}
