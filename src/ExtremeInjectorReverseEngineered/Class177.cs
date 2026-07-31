using System;
using System.Diagnostics;
using System.Reflection;
using System.Threading;

internal sealed class Class177
{
	private static Assembly assembly_0 = null;

	private static string[] string_0 = new string[0];

	internal static void smethod_0()
	{
		try
		{
			smethod_4(smethod_3(), new ResolveEventHandler(smethod_1));
		}
		catch (Exception)
		{
		}
	}

	private static Assembly smethod_1(object object_0, ResolveEventArgs resolveEventArgs_0)
	{
		if ((object)assembly_0 == null)
		{
			string[] object_;
			smethod_5((object)(object_ = string_0));
			try
			{
				assembly_0 = smethod_6("{9e3cbe08-1702-4f9b-b2bd-b3e7a1898aa8}, PublicKeyToken=3e56350693f7355e");
				if ((object)assembly_0 != null)
				{
					string_0 = smethod_7(assembly_0);
				}
			}
			finally
			{
				smethod_8((object)object_);
			}
		}
		string string_ = smethod_9(resolveEventArgs_0);
		int num = 0;
		while (true)
		{
			if (num < string_0.Length)
			{
				if (smethod_10(string_0[num], string_))
				{
					break;
				}
				num++;
				continue;
			}
			return null;
		}
		if (smethod_2())
		{
			return assembly_0;
		}
		return null;
	}

	private static bool smethod_2()
	{
		try
		{
			StackFrame[] array = smethod_12(smethod_11());
			int num = 2;
			while (true)
			{
				if (num < array.Length)
				{
					StackFrame stackFrame_ = array[num];
					if ((object)smethod_15(smethod_14((MemberInfo)smethod_13(stackFrame_))) == smethod_16())
					{
						break;
					}
					num++;
					continue;
				}
				return false;
			}
			return true;
		}
		catch
		{
			return true;
		}
	}

	static AppDomain smethod_3()
	{
		return AppDomain.CurrentDomain;
	}

	static void smethod_4(AppDomain appDomain_0, ResolveEventHandler resolveEventHandler_0)
	{
		appDomain_0.ResourceResolve += resolveEventHandler_0;
	}

	static void smethod_5(object object_0)
	{
		Monitor.Enter(object_0);
	}

	static Assembly smethod_6(string string_1)
	{
		return Assembly.Load(string_1);
	}

	static string[] smethod_7(Assembly assembly_1)
	{
		return assembly_1.GetManifestResourceNames();
	}

	static void smethod_8(object object_0)
	{
		Monitor.Exit(object_0);
	}

	static string smethod_9(ResolveEventArgs resolveEventArgs_0)
	{
		return resolveEventArgs_0.Name;
	}

	static bool smethod_10(string string_1, string string_2)
	{
		return string_1 == string_2;
	}

	static StackTrace smethod_11()
	{
		return new StackTrace();
	}

	static StackFrame[] smethod_12(StackTrace stackTrace_0)
	{
		return stackTrace_0.GetFrames();
	}

	static MethodBase smethod_13(StackFrame stackFrame_0)
	{
		return stackFrame_0.GetMethod();
	}

	static Module smethod_14(MemberInfo memberInfo_0)
	{
		return memberInfo_0.Module;
	}

	static Assembly smethod_15(Module module_0)
	{
		return module_0.Assembly;
	}

	static Assembly smethod_16()
	{
		return Assembly.GetExecutingAssembly();
	}
}
