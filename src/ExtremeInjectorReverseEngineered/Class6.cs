using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;

internal class Class6 : Class5
{
	protected readonly Class154 class154_0;

	protected Class6(Stream stream_0, bool bool_0, Enum39 enum39_0)
		: base(stream_0)
	{
		class154_0 = new Class154(stream_0, bool_0, enum39_0);
	}

	protected Class6(Stream stream_0, string string_0, bool bool_0, Enum39 enum39_0)
		: base(stream_0)
	{
		Class154 @class = new Class154(stream_0, bool_0, enum39_0);
		@class.method_1(smethod_6(string_0));
		@class.method_3(smethod_7(string_0));
		class154_0 = @class;
	}

	protected virtual bool vmethod_0()
	{
		if (vmethod_1())
		{
			Class6.________________________________________();
			return true;
		}
		return false;
	}

	protected virtual bool vmethod_1()
	{
		long long_ = smethod_9(smethod_8((BinaryReader)this));
		Class158 class158_ = default(Class158);
		if (!Class171.smethod_436(ref class158_, (Class5)this))
		{
			return false;
		}
		class154_0.method_5(class158_);
		smethod_10(smethod_8((BinaryReader)this), long_);
		Class171.smethod_200((Class5)this, class158_.method_0());
		Class161 class161_ = default(Class161);
		if (Class171.smethod_266(ref class161_, (Class5)this))
		{
			class154_0.method_7(class161_);
			class154_0.method_9(new List<GClass5>());
			for (int i = 0; i < class161_.method_1().method_2(); i++)
			{
				class154_0.method_8().Add(new GClass5(this));
			}
			return true;
		}
		return false;
	}

	protected virtual void ________________________________________()
	{
		class154_0.method_11(Class171.smethod_24(class154_0, (Class5)this));
		class154_0.method_13(Class171.smethod_288((Class5)this, class154_0));
		class154_0.method_15(Class171.smethod_350(class154_0, (Class5)this));
		class154_0.method_17(Class171.smethod_225(class154_0, (Class5)this));
		class154_0.method_24(Class171.smethod_384(class154_0, (Class5)this));
		class154_0.method_19(Class171.smethod_3(class154_0, (Class5)this));
		class154_0.method_21(Class171.smethod_159(class154_0, (Class5)this));
		class154_0.method_22(Class171.smethod_92((Class5)this, class154_0));
		class154_0.method_26(Class171.smethod_298(class154_0, (Class5)this));
		class154_0.method_27(Class171.smethod_307(class154_0, (Class5)this));
	}

	public static Class154 smethod_2<T>(Stream stream_0, bool bool_0 = false, Enum39 enum39_0 = Enum39.const_0) where T : Class6
	{
		T val = (T)smethod_12(smethod_11(typeof(T).TypeHandle), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, (Binder)null, new object[3] { stream_0, bool_0, enum39_0 }, (CultureInfo)null);
		if (val.vmethod_0())
		{
			return val.class154_0;
		}
		return null;
	}

	public static Class154 smethod_3<T>(Stream stream_0, string string_0, bool bool_0 = false, Enum39 enum39_0 = Enum39.const_0) where T : Class6
	{
		T val = (T)smethod_12(smethod_11(typeof(T).TypeHandle), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, (Binder)null, new object[4] { stream_0, string_0, bool_0, enum39_0 }, (CultureInfo)null);
		if (val.vmethod_0())
		{
			return val.class154_0;
		}
		return null;
	}

	public static Class154 smethod_4(Stream stream_0, bool bool_0 = false, Enum39 enum39_0 = Enum39.const_0)
	{
		Class6 @class = new Class6(stream_0, bool_0, enum39_0);
		if (!@class.vmethod_0())
		{
			return null;
		}
		return @class.class154_0;
	}

	public static Class154 smethod_5(Stream stream_0, string string_0, bool bool_0 = false, Enum39 enum39_0 = Enum39.const_0)
	{
		Class6 @class = new Class6(stream_0, string_0, bool_0, enum39_0);
		if (!@class.vmethod_0())
		{
			return null;
		}
		return @class.class154_0;
	}

	static string smethod_6(string string_0)
	{
		return Path.GetFullPath(string_0);
	}

	static string smethod_7(string string_0)
	{
		return Path.GetFileName(string_0);
	}

	static Stream smethod_8(BinaryReader binaryReader_0)
	{
		return binaryReader_0.BaseStream;
	}

	static long smethod_9(Stream stream_0)
	{
		return stream_0.Position;
	}

	static void smethod_10(Stream stream_0, long long_0)
	{
		stream_0.Position = long_0;
	}

	static Type smethod_11(RuntimeTypeHandle runtimeTypeHandle_0)
	{
		return Type.GetTypeFromHandle(runtimeTypeHandle_0);
	}

	static object smethod_12(Type type_0, BindingFlags bindingFlags_0, Binder binder_0, object[] object_0, CultureInfo cultureInfo_0)
	{
		return Activator.CreateInstance(type_0, bindingFlags_0, binder_0, object_0, cultureInfo_0);
	}
}
