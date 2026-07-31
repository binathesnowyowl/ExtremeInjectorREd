using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

internal sealed class Class53 : IDisposable
{
	internal Struct18 struct18_0;

	[CompilerGenerated]
	private bool bool_0;

	[SpecialName]
	[CompilerGenerated]
	public bool method_0()
	{
		return bool_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_1(bool bool_1)
	{
		bool_0 = bool_1;
	}

	public Class53()
	{
		struct18_0 = default(Struct18);
		if (Class49.bool_0)
		{
			Class52.smethod_2()(ref struct18_0, IntPtr.Zero);
		}
		else
		{
			Class52.smethod_0()(ref struct18_0, IntPtr.Zero);
		}
	}

	~Class53()
	{
		try
		{
			((IDisposable)this).Dispose();
		}
		finally
		{
			base.Finalize();
		}
	}

	void IDisposable.Dispose()
	{
		Class171.smethod_114(this);
	}

	public void method_2<T>(T gparam_0) where T : struct
	{
		Class171.smethod_303((long)smethod_1(smethod_0(typeof(T).TypeHandle)), (object)gparam_0, this);
	}

	static Type smethod_0(RuntimeTypeHandle runtimeTypeHandle_0)
	{
		return Type.GetTypeFromHandle(runtimeTypeHandle_0);
	}

	static int smethod_1(Type type_0)
	{
		return Marshal.SizeOf(type_0);
	}
}
