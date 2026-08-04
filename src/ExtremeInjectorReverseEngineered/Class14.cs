using System;
using System.Drawing;
using System.Runtime.Serialization;
using ExtremeInjector;

[DataContract(Name = "\u206B\u202E\u200F\u200E\u206D\u202A\u200D\u206A\u206B\u200E\u206C\u206B\u206D\u200D\u200F\u206C\u200E\u202C\u200F\u202E\u200F\u200C\u206E\u202D\u202A\u206B\u206D\u202C\u200F\u202D\u200C\u202A\u202D\u200E\u206A\u202D\u202E\u202A\u200E\u202E\u202E", Namespace = "")]
internal sealed class InjectorOptions
{
	[DataMember(Name = "Method")]
	public int int_0;

	[DataMember(Name = "Advanced")]
	public ManualMapAdvancedOptions class13_0;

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

#if MODDED
	[DataMember(Name = "BackgroundImagePath", EmitDefaultValue = false)]
	public string BackgroundImagePath;

	[DataMember(Name = "BackgroundImageLayout")]
	public int BackgroundImageLayout;

	[DataMember(Name = "ProtectedTitle", EmitDefaultValue = false)]
	public string ProtectedTitle;

	[DataMember(Name = "ReplaceOWithZero")]
	public bool ReplaceOWithZero;

	[DataMember(Name = "ReplaceIWithOne")]
	public bool ReplaceIWithOne;

	[DataMember(Name = "ReplaceEWithThree")]
	public bool ReplaceEWithThree;

	[DataMember(Name = "ReplaceAWithFour")]
	public bool ReplaceAWithFour;

	[DataMember(Name = "ReplaceSWithFive")]
	public bool ReplaceSWithFive;

	[DataMember(Name = "ReplaceTWithSeven")]
	public bool ReplaceTWithSeven;

	[DataMember(Name = "UseDirectSyscalls")]
	public bool UseDirectSyscalls;

	[DataMember(Name = "EnableDebugConsole")]
	public bool EnableDebugConsole;
#endif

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

	public InjectorOptions()
	{
		Color_0 = Color.DodgerBlue;
		Color_1 = Color.DeepSkyBlue;
		Color_2 = Color.White;
		class13_0 = new ManualMapAdvancedOptions();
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
