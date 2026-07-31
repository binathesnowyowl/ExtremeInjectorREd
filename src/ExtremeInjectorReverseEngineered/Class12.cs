using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using System.Xml;

[DataContract(Name = "\u206A\u200F\u202D\u206B\u206C\u202A\u202E\u200F\u200F\u206F\u202D\u200E\u206A\u200E\u206C\u200B\u202C\u206F\u206B\u202A\u206A\u206C\u202B\u200C\u200F\u200D\u200C\u202C\u202A\u200B\u200D\u200D\u206B\u206C\u202C\u200D\u206A\u202B\u202B\u206F\u202E", Namespace = "")]
internal sealed class Class12
{
	[DataMember(Name = "ProcessName")]
	public string string_0;

	[DataMember(Name = "Modules")]
	public List<Class16> list_0;

	[DataMember(Name = "Warnings")]
	public Class15 class15_0;

	[DataMember(Name = "Options")]
	public Class14 class14_0;

	[DataMember(Name = "LastUpdateCheck")]
	public DateTime dateTime_0;

	public static Class12 class12_0;

	private const string string_1 = "settings.xml";

	public Class12()
	{
		list_0 = new List<Class16>();
		class14_0 = new Class14();
		class15_0 = new Class15();
	}

	static Class12()
	{
		class12_0 = smethod_0("settings.xml");
	}

	public static Class12 smethod_0(string string_2)
	{
		if (!smethod_2(string_2))
		{
			return new Class12();
		}
		try
		{
			DataContractSerializer xmlObjectSerializer_ = smethod_4(smethod_3(typeof(Class12).TypeHandle));
			XmlReader xmlReader = smethod_5(string_2);
			try
			{
				return (Class12)smethod_6((XmlObjectSerializer)xmlObjectSerializer_, xmlReader);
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
			return new Class12();
		}
	}

	public static void smethod_1()
	{
		DataContractSerializer xmlObjectSerializer_ = smethod_4(smethod_3(typeof(Class12).TypeHandle));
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
