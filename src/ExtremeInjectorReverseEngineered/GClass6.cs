using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows.Forms;

public sealed class GClass6
{
	internal static GClass6 gclass6_0;

	private long long_0 = DateTime.Now.Ticks;

	[DllImport("kernel32")]
	private static extern int SetProcessWorkingSetSize(IntPtr intptr_0, IntPtr intptr_1, IntPtr intptr_2);

	private void method_0()
	{
		try
		{
			using (Process process_ = smethod_0())
			{
				SetProcessWorkingSetSize(smethod_1(process_), new IntPtr(-1), new IntPtr(-1));
			}
		}
		catch
		{
		}
	}

	private void method_1(object sender, EventArgs e)
	{
		try
		{
			long ticks = DateTime.Now.Ticks;
			if (ticks - long_0 > 10000000L)
			{
				long_0 = ticks;
				method_0();
			}
		}
		catch
		{
		}
	}

	internal GClass6()
	{
		Application.Idle += new EventHandler(method_1);
		method_0();
	}

	static Process smethod_0()
	{
		return Process.GetCurrentProcess();
	}

	static IntPtr smethod_1(Process process_0)
	{
		return process_0.Handle;
	}
}
