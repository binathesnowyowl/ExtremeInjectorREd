using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

internal sealed class FileDropEventArgs : EventArgs
{
	[CompilerGenerated]
	private IntPtr intptr_0;

	[CompilerGenerated]
	private List<string> list_0;

	[CompilerGenerated]
	private int int_0;

	[CompilerGenerated]
	private int int_1;

	[SpecialName]
	[CompilerGenerated]
	public void SetWindowHandle(IntPtr intptr_1)
	{
		intptr_0 = intptr_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public List<string> GetFiles()
	{
		return list_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void SetFiles(List<string> list_1)
	{
		list_0 = list_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public void SetDropX(int int_2)
	{
		int_0 = int_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public void SetDropY(int int_2)
	{
		int_1 = int_2;
	}

	public FileDropEventArgs()
	{
		SetFiles(new List<string>());
	}
}
