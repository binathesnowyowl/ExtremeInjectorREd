using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Text;

internal sealed class Class175
{
	internal struct Struct78
	{
		public string string_0;

		public Version version_0;

		public string string_1;

		public string string_2;

		public string method_0(bool bool_0)
		{
			StringBuilder stringBuilder = smethod_0();
			smethod_1(stringBuilder, string_0);
			if (bool_0 && smethod_2(version_0, (Version)null))
			{
				smethod_1(stringBuilder, ", Version=");
				smethod_3(stringBuilder, (object)version_0);
			}
			smethod_1(stringBuilder, ", Culture=");
			smethod_1(stringBuilder, (smethod_4(string_1) == 0) ? "neutral" : string_1);
			smethod_1(stringBuilder, ", PublicKeyToken=");
			smethod_1(stringBuilder, (smethod_4(string_2) == 0) ? "null" : string_2);
			return smethod_5((object)stringBuilder);
		}

		public Struct78(string string_3)
		{
			version_0 = null;
			string_1 = string.Empty;
			string_2 = string.Empty;
			string_0 = string.Empty;
			string[] array = smethod_6(string_3, new char[1] { ',' });
			foreach (string string_4 in array)
			{
				string string_5 = smethod_7(string_4);
				if (smethod_8(string_5, "Version="))
				{
					version_0 = smethod_10(smethod_9(string_5, 8));
				}
				else if (smethod_8(string_5, "Culture="))
				{
					string_1 = smethod_9(string_5, 8);
					if (smethod_11(string_1, "neutral"))
					{
						string_1 = string.Empty;
					}
				}
				else if (smethod_8(string_5, "PublicKeyToken="))
				{
					string_2 = smethod_9(string_5, 15);
					if (smethod_11(string_2, "null"))
					{
						string_2 = string.Empty;
					}
				}
				else
				{
					string_0 = string_5;
				}
			}
		}

		static StringBuilder smethod_0()
		{
			return new StringBuilder();
		}

		static StringBuilder smethod_1(StringBuilder stringBuilder_0, string string_3)
		{
			return stringBuilder_0.Append(string_3);
		}

		static bool smethod_2(Version version_1, Version version_2)
		{
			return version_1 != version_2;
		}

		static StringBuilder smethod_3(StringBuilder stringBuilder_0, object object_0)
		{
			return stringBuilder_0.Append(object_0);
		}

		static int smethod_4(string string_3)
		{
			return string_3.Length;
		}

		static string smethod_5(object object_0)
		{
			return object_0.ToString();
		}

		static string[] smethod_6(string string_3, char[] char_0)
		{
			return string_3.Split(char_0);
		}

		static string smethod_7(string string_3)
		{
			return string_3.Trim();
		}

		static bool smethod_8(string string_3, string string_4)
		{
			return string_3.StartsWith(string_4);
		}

		static string smethod_9(string string_3, int int_0)
		{
			return string_3.Substring(int_0);
		}

		static Version smethod_10(string string_3)
		{
			return new Version(string_3);
		}

		static bool smethod_11(string string_3, string string_4)
		{
			return string_3 == string_4;
		}
	}

	internal const string string_0 = "{71461f04-2faa-4bb9-a0dd-28a79101b599}";

	private const int int_0 = 4;

	internal static Dictionary<string, Assembly> dictionary_0 = new Dictionary<string, Assembly>();

	internal static bool Boolean_0
	{
		get
		{
			try
			{
				string string_ = smethod_3(smethod_2(smethod_1(smethod_0())));
				if (smethod_4(string_, "w3wp.exe"))
				{
					return true;
				}
				if (smethod_4(string_, "aspnet_wp.exe"))
				{
					return true;
				}
			}
			catch
			{
			}
			return false;
		}
	}

	static Process smethod_0()
	{
		return Process.GetCurrentProcess();
	}

	static ProcessModule smethod_1(Process process_0)
	{
		return process_0.MainModule;
	}

	static string smethod_2(ProcessModule processModule_0)
	{
		return processModule_0.ModuleName;
	}

	static string smethod_3(string string_1)
	{
		return string_1.ToLower();
	}

	static bool smethod_4(string string_1, string string_2)
	{
		return string_1 == string_2;
	}
}
