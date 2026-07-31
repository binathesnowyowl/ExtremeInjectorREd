using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

internal sealed class Class11 : NativeWindow
{
	private readonly TabControl tabControl_0;

	public Class11(TabControl tabControl_1)
	{
		tabControl_0 = tabControl_1;
		smethod_0((Control)tabControl_1, new EventHandler(method_0));
		smethod_2((NativeWindow)this, smethod_1((Control)tabControl_1));
	}

	protected override void WndProc(ref Message m)
	{
		if (m.Msg == 4904)
		{
			Class124.Struct36 @struct = (Class124.Struct36)m.GetLParam(typeof(Class124.Struct36));
			@struct.int_0 -= 3;
			@struct.int_2++;
			@struct.int_1--;
			@struct.int_3++;
			Marshal.StructureToPtr((object)@struct, m.LParam, fDeleteOld: true);
		}
		base.WndProc(ref m);
	}

	private void method_0(object sender, EventArgs e)
	{
		smethod_3((Control)tabControl_0, new EventHandler(method_0));
		smethod_4((NativeWindow)this);
	}

	static void smethod_0(Control control_0, EventHandler eventHandler_0)
	{
		control_0.HandleDestroyed += eventHandler_0;
	}

	static IntPtr smethod_1(Control control_0)
	{
		return control_0.Handle;
	}

	static void smethod_2(NativeWindow nativeWindow_0, IntPtr intptr_0)
	{
		nativeWindow_0.AssignHandle(intptr_0);
	}

	static void smethod_3(Control control_0, EventHandler eventHandler_0)
	{
		control_0.HandleDestroyed -= eventHandler_0;
	}

	static void smethod_4(NativeWindow nativeWindow_0)
	{
		nativeWindow_0.ReleaseHandle();
	}
}
