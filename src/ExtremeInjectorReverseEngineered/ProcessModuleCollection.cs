using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;

internal sealed class ProcessModuleCollection : List<ProcessModuleInfo>
{
	[CompilerGenerated]
	private sealed class ModuleLookup
	{
		public string NameOrPath;

		internal bool MatchesPath(ProcessModuleInfo module)
		{
			return EqualsIgnoreCase(module.method_6(), NameOrPath, StringComparison.OrdinalIgnoreCase);
		}

		internal bool MatchesName(ProcessModuleInfo module)
		{
			return EqualsIgnoreCase(module.method_8(), NameOrPath, StringComparison.OrdinalIgnoreCase);
		}

		static bool EqualsIgnoreCase(string left, string right, StringComparison comparison)
		{
			return left.Equals(right, comparison);
		}
	}

	[CompilerGenerated]
	internal sealed class BaseAddressLookup
	{
		public IntPtr BaseAddress;

		internal bool Matches(ProcessModuleInfo module)
		{
			return module.method_0() == BaseAddress;
		}
	}

	[CompilerGenerated]
	private sealed class ModuleNameLookup
	{
		public string ModuleName;

		internal bool Matches(ProcessModuleInfo module)
		{
			return EqualsIgnoreCase(module.method_8(), ModuleName, StringComparison.OrdinalIgnoreCase);
		}

		static bool EqualsIgnoreCase(string left, string right, StringComparison comparison)
		{
			return left.Equals(right, comparison);
		}
	}

	internal TargetProcess TargetProcess;

	public ProcessModuleInfo this[string moduleName]
	{
		get
		{
			ModuleNameLookup lookup = new ModuleNameLookup();
			lookup.ModuleName = moduleName;
			return Find(new Predicate<ProcessModuleInfo>(lookup.Matches));
		}
	}

	public ProcessModuleCollection(TargetProcess targetProcess)
	{
		TargetProcess = targetProcess;
	}

	public IntPtr FindBaseAddress(string nameOrPath)
	{
		ModuleLookup lookup = new ModuleLookup();
		lookup.NameOrPath = nameOrPath;
		int moduleIndex;
		if (!IsPathRooted(lookup.NameOrPath))
		{
			moduleIndex = FindIndex(new Predicate<ProcessModuleInfo>(lookup.MatchesName));
		}
		else
		{
			moduleIndex = FindIndex(new Predicate<ProcessModuleInfo>(lookup.MatchesPath));
		}
		if (moduleIndex < 0)
		{
			return IntPtr.Zero;
		}
		return base[moduleIndex].method_0();
	}

	static bool IsPathRooted(string path)
	{
		return Path.IsPathRooted(path);
	}
}
