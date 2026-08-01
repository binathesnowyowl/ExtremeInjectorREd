using System.Runtime.Serialization;

[DataContract(Name = "\u206F\u200D\u202E\u202B\u206A\u206C\u202B\u200D\u202B\u200E\u202C\u202D\u200B\u200F\u202D\u200B\u200B\u200C\u206A\u200B\u206C\u202B\u206A\u206A\u206F\u206C\u206E\u202B\u206D\u206D\u202C\u200F\u200C\u202D\u202C\u200F\u206B\u202D\u206F\u200C\u202E", Namespace = "")]
internal sealed class WarningSettings
{
	[DataMember(Name = "LdrpLoadDll")]
	public bool bool_0;

	[DataMember(Name = "ManualMap")]
	public bool bool_1;

	[DataMember(Name = "Scramble")]
	public bool bool_2;
}
