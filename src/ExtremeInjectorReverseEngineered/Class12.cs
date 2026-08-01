using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using System.Xml;

[DataContract(Name = "\u206A\u200F\u202D\u206B\u206C\u202A\u202E\u200F\u200F\u206F\u202D\u200E\u206A\u200E\u206C\u200B\u202C\u206F\u206B\u202A\u206A\u206C\u202B\u200C\u200F\u200D\u200C\u202C\u202A\u200B\u200D\u200D\u206B\u206C\u202C\u200D\u206A\u202B\u202B\u206F\u202E", Namespace = "")]
internal sealed class ApplicationSettings
{
	[DataMember(Name = "ProcessName")]
	public string string_0;

	[DataMember(Name = "Modules")]
	public List<InjectionModule> list_0;

	[DataMember(Name = "Warnings")]
	public WarningSettings class15_0;

	[DataMember(Name = "Options")]
	public InjectorOptions class14_0;

	[DataMember(Name = "LastUpdateCheck")]
	public DateTime dateTime_0;

	public static ApplicationSettings class12_0;

	private const string string_1 = "settings.xml";

	public ApplicationSettings()
	{
		list_0 = new List<InjectionModule>();
		class14_0 = new InjectorOptions();
		class15_0 = new WarningSettings();
	}

	static ApplicationSettings()
	{
		class12_0 = Load("settings.xml");
	}

	public static ApplicationSettings Load(string string_2)
	{
		if (!smethod_2(string_2))
		{
			return new ApplicationSettings();
		}
		try
		{
			DataContractSerializer xmlObjectSerializer_ = smethod_4(smethod_3(typeof(ApplicationSettings).TypeHandle));
			XmlReader xmlReader = smethod_5(string_2);
			try
			{
				return (ApplicationSettings)smethod_6((XmlObjectSerializer)xmlObjectSerializer_, xmlReader);
			}
			finally
			{
				if (xmlReader != null)
				{
					smethod_7((IDisposable)xmlReader);
				}
			}
		}
		catch (Exception)
		{
			return new ApplicationSettings();
		}
	}

	public static void Save()
	{
		DataContractSerializer xmlObjectSerializer_ = smethod_4(smethod_3(typeof(ApplicationSettings).TypeHandle));
		string string_ = "settings.xml";
		XmlWriterSettings xmlWriterSettings_ = smethod_8();
		smethod_9(xmlWriterSettings_, bool_0: true);
		XmlWriter xmlWriter = smethod_10(string_, xmlWriterSettings_);
		try
		{
			smethod_11((XmlObjectSerializer)xmlObjectSerializer_, xmlWriter, (object)class12_0);
		}
		finally
		{
			if (xmlWriter != null)
			{
				smethod_7((IDisposable)xmlWriter);
			}
		}
	}

	static bool smethod_2(string string_2)
	{
		return File.Exists(string_2);
	}

	static Type smethod_3(RuntimeTypeHandle runtimeTypeHandle_0)
	{
		return Type.GetTypeFromHandle(runtimeTypeHandle_0);
	}

	static DataContractSerializer smethod_4(Type type_0)
	{
		return new DataContractSerializer(type_0);
	}

	static XmlReader smethod_5(string string_2)
	{
		return XmlReader.Create(string_2);
	}

	static object smethod_6(XmlObjectSerializer xmlObjectSerializer_0, XmlReader xmlReader_0)
	{
		return xmlObjectSerializer_0.ReadObject(xmlReader_0);
	}

	static void smethod_7(IDisposable idisposable_0)
	{
		idisposable_0.Dispose();
	}

	static XmlWriterSettings smethod_8()
	{
		return new XmlWriterSettings();
	}

	static void smethod_9(XmlWriterSettings xmlWriterSettings_0, bool bool_0)
	{
		xmlWriterSettings_0.Indent = bool_0;
	}

	static XmlWriter smethod_10(string string_2, XmlWriterSettings xmlWriterSettings_0)
	{
		return XmlWriter.Create(string_2, xmlWriterSettings_0);
	}

	static void smethod_11(XmlObjectSerializer xmlObjectSerializer_0, XmlWriter xmlWriter_0, object object_0)
	{
		xmlObjectSerializer_0.WriteObject(xmlWriter_0, object_0);
	}
}
