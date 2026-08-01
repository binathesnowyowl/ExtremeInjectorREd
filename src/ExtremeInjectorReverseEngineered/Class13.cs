using System.Runtime.Serialization;

[DataContract(Name = "\u200B\u206C\u206D\u202A\u206A\u206C\u200F\u206C\u202D\u200C\u200F\u202A\u202C\u202C\u206D\u200C\u202E\u202C\u202C\u202D\u206A\u202B\u200D\u200E\u200F\u200F\u202B\u206D\u202A\u206B\u200C\u206C\u206F\u200E\u202C\u202E\u200D\u200C\u206E\u200C\u202E", Namespace = "")]
internal sealed class ManualMapAdvancedOptions
{
	[DataMember(Name = "HideFromDebugger")]
	public bool HideFromDebugger;

	[DataMember(Name = "ManualResolveImports")]
	public bool ManualResolveImports;

	[DataMember(Name = "DisableExceptionSupport")]
	public bool DisableExceptionSupport;

	[DataMember(Name = "DisableSEHValidation")]
	public bool DisableSehValidation;
}
