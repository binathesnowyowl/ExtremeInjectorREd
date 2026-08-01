using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

internal sealed class ProcessSelectorForm : Form
{
	[CompilerGenerated]
	private TargetProcess gclass2_0;

	private IContainer icontainer_0;

	internal DataGridView dataGridView_0;

	internal DataGridViewImageColumn dataGridViewImageColumn_0;

	internal DataGridViewTextBoxColumn dataGridViewTextBoxColumn_0;

	internal Button button_0;

	internal Button button_1;

	internal Button button_2;

	internal Button button_3;

	[SpecialName]
	[CompilerGenerated]
	internal TargetProcess method_0()
	{
		return gclass2_0;
	}

	[SpecialName]
	[CompilerGenerated]
	private void method_1(TargetProcess gclass2_1)
	{
		gclass2_0 = gclass2_1;
	}

	public ProcessSelectorForm()
	{
		Class171.smethod_329(this);
		ModdedAppearance.Apply(this);
		Class171.smethod_25(this);
	}

	internal void method_2(object sender, EventArgs e)
	{
		smethod_0((Form)this, DialogResult.Cancel);
		smethod_1((Form)this);
	}

	internal void method_3(object sender, EventArgs e)
	{
		method_1((TargetProcess)smethod_4((DataGridViewBand)smethod_3(smethod_2(dataGridView_0), 0)));
		smethod_0((Form)this, DialogResult.OK);
		smethod_1((Form)this);
	}

	internal void method_4(object sender, EventArgs e)
	{
		Class171.smethod_25(this);
	}

	internal void method_5(object sender, DataGridViewCellEventArgs e)
	{
		smethod_5(button_2);
	}

	internal void method_6(object sender, EventArgs e)
	{
		Class171.smethod_144(this);
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && icontainer_0 != null)
		{
			smethod_6((IDisposable)icontainer_0);
		}
		base.Dispose(disposing);
	}

	static void smethod_0(Form form_0, DialogResult dialogResult_0)
	{
		form_0.DialogResult = dialogResult_0;
	}

	static void smethod_1(Form form_0)
	{
		form_0.Close();
	}

	static DataGridViewSelectedRowCollection smethod_2(DataGridView dataGridView_1)
	{
		return dataGridView_1.SelectedRows;
	}

	static DataGridViewRow smethod_3(DataGridViewSelectedRowCollection dataGridViewSelectedRowCollection_0, int int_0)
	{
		return dataGridViewSelectedRowCollection_0[int_0];
	}

	static object smethod_4(DataGridViewBand dataGridViewBand_0)
	{
		return dataGridViewBand_0.Tag;
	}

	static void smethod_5(Button button_4)
	{
		button_4.PerformClick();
	}

	static void smethod_6(IDisposable idisposable_0)
	{
		idisposable_0.Dispose();
	}
}
