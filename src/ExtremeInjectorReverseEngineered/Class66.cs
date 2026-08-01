using System;
using System.ComponentModel;
using System.Globalization;
using System.Linq;

internal sealed class ImmediateOperandConverter : TypeConverter
{
	public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
	{
		if (!new Type[14]
		{
			smethod_0(typeof(IntPtr).TypeHandle),
			smethod_0(typeof(UIntPtr).TypeHandle),
			smethod_0(typeof(int).TypeHandle),
			smethod_0(typeof(uint).TypeHandle),
			smethod_0(typeof(long).TypeHandle),
			smethod_0(typeof(ulong).TypeHandle),
			smethod_0(typeof(ushort).TypeHandle),
			smethod_0(typeof(short).TypeHandle),
			smethod_0(typeof(float).TypeHandle),
			smethod_0(typeof(double).TypeHandle),
			smethod_0(typeof(bool).TypeHandle),
			smethod_0(typeof(byte).TypeHandle),
			smethod_0(typeof(sbyte).TypeHandle),
			smethod_0(typeof(Class57).TypeHandle)
		}.Contains(sourceType))
		{
			return method_0(context, sourceType);
		}
		return true;
	}

	public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
	{
		if (value is Class57)
		{
			return value;
		}
		if (value is IntPtr)
		{
			return new Class57((IntPtr)value);
		}
		if (value is UIntPtr)
		{
			return Class171.smethod_296((UIntPtr)value);
		}
		if (value is sbyte)
		{
			return Class171.smethod_59((sbyte)value);
		}
		if (!(value is byte))
		{
			if (value is short)
			{
				return Class171.smethod_339((short)value);
			}
			if (!(value is ushort))
			{
				if (value is int)
				{
					return Class171.smethod_166((int)value);
				}
				if (value is uint)
				{
					return Class171.smethod_369((uint)value);
				}
				if (!(value is long))
				{
					if (value is ulong)
					{
						return Class171.smethod_124((ulong)value);
					}
					if (!(value is float))
					{
						if (value is double)
						{
							return Class171.smethod_438((double)value);
						}
						if (value is bool)
						{
							return new Class57((IntPtr)(((bool)value) ? 1 : 0));
						}
						return null;
					}
					return Class171.smethod_415((float)value);
				}
				return Class171.smethod_193((long)value);
			}
			return Class171.smethod_379((ushort)value);
		}
		return Class171.smethod_72((byte)value);
	}

	static Type smethod_0(RuntimeTypeHandle runtimeTypeHandle_0)
	{
		return Type.GetTypeFromHandle(runtimeTypeHandle_0);
	}

	bool method_0(ITypeDescriptorContext itypeDescriptorContext_0, Type type_0)
	{
		return base.CanConvertFrom(itypeDescriptorContext_0, type_0);
	}
}
