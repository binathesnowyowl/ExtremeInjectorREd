using System;
using System.Drawing;
using System.Runtime.Serialization;
using ExtremeInjector;

[DataContract(Namespace = "")]
internal sealed class Class14
{
	[DataMember(Name = "Method")]
	public int int_0;

	[DataMember(Name = "Advanced")]
	public Class13 class13_0;

	[DataMember(Name = "Scramble")]
	public InjectorScrambleOptions injectorScrambleOptions_0;

	[DataMember(Name = "AutoInject")]
	public bool bool_0;

	[DataMember(Name = "CloseOnInject")]
	public bool bool_1;

	[DataMember(Name = "StealthInject")]
	public bool bool_2;

	[DataMember(Name = "Delay")]
	public int int_1;

	[DataMember(Name = "DelayBetween")]
	public int int_2;

	[DataMember(Name = "ErasePE")]
	public bool bool_3;

	[DataMember(Name = "HideModule")]
	public bool bool_4;

	[DataMember(Name = "Background1")]
	public string string_0;

	[DataMember(Name = "Background2")]
	public string string_1;

	[DataMember(Name = "TextColor")]
	public string string_2;

	[IgnoreDataMember]
	public Enum4 Enum4_0
	{
		get
		{
			if (smethod_1(smethod_0(typeof(Enum4).TypeHandle), (object)int_0))
			{
				return (Enum4)int_0;
			}
			return Enum4.const_0;
		}
		set
		{
			int_0 = (int)value;
		}
	}

	[IgnoreDataMember]
	public Color Color_0
	{
		get
		{
			return smethod_2(string_0);
		}
		set
		{
			string_0 = smethod_3(value);
		}
	}

	[IgnoreDataMember]
	public Color Color_1
	{
		get
		{
			return smethod_2(string_1);
		}
		set
		{
			string_1 = smethod_3(value);
		}
	}

	[IgnoreDataMember]
	public Color Color_2
	{
		get
		{
			return smethod_2(string_2);
		}
		set
		{
			string_2 = smethod_3(value);
		}
	}

	public Class14()
	{
		Color_0 = Color.DodgerBlue;
		Color_1 = Color.DeepSkyBlue;
		Color_2 = Color.White;
		class13_0 = new Class13();
		injectorScrambleOptions_0 = new InjectorScrambleOptions();
	}

	static Type smethod_0(RuntimeTypeHandle runtimeTypeHandle_0)
	{
		return Type.GetTypeFromHandle(runtimeTypeHandle_0);
	}

	static bool smethod_1(Type type_0, object object_0)
	{
		return Enum.IsDefined(type_0, object_0);
	}

	static Color smethod_2(string string_3)
	{
		return ColorTranslator.FromHtml(string_3);
	}

	static string smethod_3(Color color_0)
	{
		return ColorTranslator.ToHtml(color_0);
	}
}
