using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

[DataContract(Name = "\u206A\u206F\u206B\u206A\u202B\u206E\u200C\u206F\u200F\u202A\u200B\u202E\u206E\u206E\u206B\u202C\u200F\u202D\u202B\u202B\u200F\u200B\u206D\u200F\u200C\u206F\u200F\u202D\u206F\u206A\u206F\u200E\u202C\u202C\u202B\u202A\u202C\u202B\u202A\u202A\u202E", Namespace = "")]
internal sealed class InjectionModule
{
	[DataMember(Name = "Path")]
	public string string_0;

	[DataMember(Name = "Enable")]
	public bool bool_0;

	[DataMember(Name = "Export")]
	public string string_1;

	[DataMember(Name = "CallingConvention", EmitDefaultValue = false)]
	public CallingConvention callingConvention_0;

	[DataMember(Name = "Parameters")]
	public List<ExportParameter> list_0;
}
