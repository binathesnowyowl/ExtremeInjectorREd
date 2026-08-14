using System;
using System.ComponentModel;
using System.Windows.Forms;

internal sealed class ManualMapOptionsForm : Form
{
	private IContainer icontainer_0;

	internal GroupBox groupBox_0;

	internal CheckBox checkBox_0;

	internal CheckBox checkBox_1;

	internal GroupBox groupBox_1;

	internal CheckBox checkBox_2;

	internal CheckBox checkBox_3;

	public ManualMapOptionsForm()
	{
		Class171.smethod_228(this);
		ModdedAppearance.Apply(this);
		smethod_0(checkBox_2, ApplicationSettings.class12_0.class14_0.class13_0.HideFromDebugger);
		smethod_0(checkBox_1, ApplicationSettings.class12_0.class14_0.class13_0.ManualResolveImports);
		smethod_0(checkBox_0, ApplicationSettings.class12_0.class14_0.class13_0.DisableExceptionSupport);
		smethod_0(checkBox_3, ApplicationSettings.class12_0.class14_0.class13_0.DisableSehValidation);
	}

	internal void method_0(object sender, EventArgs e)
	{
		if (smethod_1((Control)this))
		{
			ApplicationSettings.class12_0.class14_0.class13_0.HideFromDebugger = smethod_2(checkBox_2);
		}
	}

	internal void method_1(object sender, EventArgs e)
	{
		if (smethod_1((Control)this))
		{
			ApplicationSettings.class12_0.class14_0.class13_0.ManualResolveImports = smethod_2(checkBox_1);
		}
	}

	internal void method_2(object sender, EventArgs e)
	{
		if (smethod_1((Control)this))
		{
			if (smethod_2(checkBox_0) && smethod_3("Are you sure you want to disable exception support? Disabling it might cause some DLLs to crash when they are manual mapped.", "Extreme Injector v3", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.No)
			{
				smethod_0(checkBox_0, bool_0: false);
			}
			ApplicationSettings.class12_0.class14_0.class13_0.DisableExceptionSupport = smethod_2(checkBox_0);
		}
	}

	internal void method_3(object sender, EventArgs e)
	{
		if (smethod_1((Control)this))
		{
			if (smethod_2(checkBox_3) && smethod_3("Are you sure you want to disable SEH handler validation? Disabling it is only recommended on OSes that are not supported officially yet that might not be compatible with the manual map code (eg. anything newer than Windows 10).", "Extreme Injector v3", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.No)
			{
				smethod_0(checkBox_3, bool_0: false);
			}
			ApplicationSettings.class12_0.class14_0.class13_0.DisableSehValidation = smethod_2(checkBox_3);
		}
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && icontainer_0 != null)
		{
			smethod_4((IDisposable)icontainer_0);
		}
		base.Dispose(disposing);
	}

	static void smethod_0(CheckBox checkBox_4, bool bool_0)
	{
		checkBox_4.Checked = bool_0;
	}

	static bool smethod_1(Control control_0)
	{
		return control_0.Visible;
	}

	static bool smethod_2(CheckBox checkBox_4)
	{
		return checkBox_4.Checked;
	}

	static DialogResult smethod_3(string string_0, string string_1, MessageBoxButtons messageBoxButtons_0, MessageBoxIcon messageBoxIcon_0)
	{
		return MessageBox.Show(string_0, string_1, messageBoxButtons_0, messageBoxIcon_0);
	}

	static void smethod_4(IDisposable idisposable_0)
	{
		idisposable_0.Dispose();
	}
}
