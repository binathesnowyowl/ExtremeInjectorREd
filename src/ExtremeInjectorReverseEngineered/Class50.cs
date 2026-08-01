using System.ComponentModel;

internal static class ImmediateOperandConversionExtensions
{
	public static Class57 smethod_0(this object object_0)
	{
		return (Class57)smethod_1((TypeConverter)new ImmediateOperandConverter(), object_0);
	}

	static object smethod_1(TypeConverter typeConverter_0, object object_0)
	{
		return typeConverter_0.ConvertFrom(object_0);
	}
}
