using System;
using System.ComponentModel;
#if !MODDED
using System.Diagnostics;
#endif
using System.Reflection;
using System.Windows.Forms;

internal sealed class AboutForm : Form
{
	private IContainer icontainer_0;

	internal Panel panel_0;

	internal Label label_0;

	internal Label label_1;

	internal Label label_2;

	internal Label label_3;

	internal PictureBox pictureBox_0;

	internal LinkLabel linkLabel_0;

	internal Label label_4;

	public AboutForm()
	{
		Class171.smethod_302(this);
		ModdedAppearance.Apply(this);
		ModdedAppearance.ApplyAboutCredit(this);
		Version version_ = smethod_2(smethod_1(smethod_0()));
		smethod_6((Control)label_0, smethod_5((object)smethod_3(version_), (object)".", (object)smethod_4(version_)));
		if (smethod_7(version_) != 0)
		{
			Label control_ = label_0;
			smethod_6((Control)control_, smethod_5((object)smethod_8((Control)control_), (object)".", (object)smethod_7(version_)));
		}
		ModdedAppearance.ApplyVersionSuffix(label_0);
	}

	internal void method_0(object sender, LinkLabelLinkClickedEventArgs e)
	{
		#if MODDED
		MessageBox.Show(this, "Network access is disabled in the MODDED build. Repository links are shown as text only and are never opened automatically.", "Extreme Injector Modded", MessageBoxButtons.OK, MessageBoxIcon.Information);
		#else
		smethod_9("https://github.com/master131/ExtremeInjector");
		#endif
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && icontainer_0 != null)
		{
			smethod_10((IDisposable)icontainer_0);
		}
		base.Dispose(disposing);
	}

	static Assembly smethod_0()
	{
		return Assembly.GetExecutingAssembly();
	}

	static AssemblyName smethod_1(Assembly assembly_0)
	{
		return assembly_0.GetName();
	}

	static Version smethod_2(AssemblyName assemblyName_0)
	{
		return assemblyName_0.Version;
	}

	static int smethod_3(Version version_0)
	{
		return version_0.Major;
	}

	static int smethod_4(Version version_0)
	{
		return version_0.Minor;
	}

	static string smethod_5(object object_0, object object_1, object object_2)
	{
		return string.Concat(object_0, object_1, object_2);
	}

	static void smethod_6(Control control_0, string string_0)
	{
		control_0.Text = string_0;
	}

	static int smethod_7(Version version_0)
	{
		return version_0.Build;
	}

	static string smethod_8(Control control_0)
	{
		return control_0.Text;
	}

	#if !MODDED
	static Process smethod_9(string string_0)
	{
		return Process.Start(string_0);
	}
	#endif

	static void smethod_10(IDisposable idisposable_0)
	{
		idisposable_0.Dispose();
	}
}
