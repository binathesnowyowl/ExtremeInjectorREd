using System;
using System.Collections;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;

internal sealed class Form0 : Form
{
	[CompilerGenerated]
	private Class16 class16_0;

	[CompilerGenerated]
	private Class154 class154_0;

	private IContainer icontainer_0;

	internal GroupBox groupBox_0;

	internal ComboBox comboBox_0;

	internal Label label_0;

	internal Label label_1;

	internal DataGridView dataGridView_0;

	internal Label label_2;

	internal ComboBox comboBox_1;

	internal Button button_0;

	internal TextBox textBox_0;

	internal ComboBox comboBox_2;

	internal DataGridViewTextBoxColumn dataGridViewTextBoxColumn_0;

	internal DataGridViewTextBoxColumn dataGridViewTextBoxColumn_1;

	internal DataGridViewTextBoxColumn dataGridViewTextBoxColumn_2;

	[SpecialName]
	[CompilerGenerated]
	internal Class16 method_0()
	{
		return class16_0;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void method_1(Class16 class16_1)
	{
		class16_0 = class16_1;
	}

	[SpecialName]
	[CompilerGenerated]
	private Class154 method_2()
	{
		return class154_0;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void method_3(Class154 class154_1)
	{
		class154_0 = class154_1;
	}

	public Form0()
	{
		Class171.smethod_22(this);
	}

	internal void method_4(object sender, EventArgs e)
	{
		smethod_1(smethod_0(comboBox_0), (object)Class178.smethod_0(394));
		int int_ = 0;
		if (method_2().method_14() != null)
		{
			foreach (Class152 item in method_2().method_14().list_1)
			{
				if (item.method_0())
				{
					smethod_1(smethod_0(comboBox_0), (object)item.method_4());
					if (smethod_2(item.method_4(), method_0().string_1))
					{
						int_ = smethod_3(smethod_0(comboBox_0)) - 1;
					}
				}
			}
		}
		smethod_4((ListControl)comboBox_0, int_);
		smethod_1(smethod_0(comboBox_1), (object)Class178.smethod_0(395));
		smethod_1(smethod_0(comboBox_1), (object)Class178.smethod_0(408));
		smethod_1(smethod_0(comboBox_1), (object)Class178.smethod_0(417));
		if (method_0().callingConvention_0 != 0)
		{
			if (method_0().callingConvention_0 == CallingConvention.StdCall)
			{
				smethod_4((ListControl)comboBox_1, 0);
			}
			else if (method_0().callingConvention_0 == CallingConvention.Cdecl)
			{
				smethod_4((ListControl)comboBox_1, 1);
			}
			else if (method_0().callingConvention_0 == CallingConvention.FastCall)
			{
				smethod_4((ListControl)comboBox_1, 2);
			}
		}
		else
		{
			smethod_4((ListControl)comboBox_1, 0);
		}
		smethod_1(smethod_0(comboBox_2), (object)Class178.smethod_0(430));
		smethod_1(smethod_0(comboBox_2), (object)Class178.smethod_0(439));
		smethod_1(smethod_0(comboBox_2), (object)Class178.smethod_0(452));
		smethod_1(smethod_0(comboBox_2), (object)Class178.smethod_0(461));
		smethod_1(smethod_0(comboBox_2), (object)Class178.smethod_0(470));
		smethod_1(smethod_0(comboBox_2), (object)Class178.smethod_0(479));
		smethod_1(smethod_0(comboBox_2), (object)Class178.smethod_0(488));
		if (method_0().list_0 == null)
		{
			return;
		}
		foreach (Class17 item2 in method_0().list_0)
		{
			Class171.smethod_337(this, item2.string_0, item2.enum5_0, bool_0: false);
		}
	}

	internal void method_5(object sender, EventArgs e)
	{
		bool flag = smethod_5((ListControl)comboBox_0) != 0;
		ComboBox control_ = comboBox_1;
		DataGridView control_2 = dataGridView_0;
		ComboBox control_3 = comboBox_2;
		TextBox control_4 = textBox_0;
		bool flag2;
		smethod_6((Control)button_0, flag2 = flag);
		bool flag3;
		smethod_6((Control)control_4, flag3 = flag2);
		bool flag4;
		smethod_6((Control)control_3, flag4 = flag3);
		bool bool_;
		smethod_6((Control)control_2, bool_ = flag4);
		smethod_6((Control)control_, bool_);
		method_0().string_1 = ((smethod_5((ListControl)comboBox_0) != 0) ? smethod_8(smethod_7(comboBox_0)) : string.Empty);
	}

	internal void method_6(object sender, EventArgs e)
	{
		if (smethod_5((ListControl)comboBox_1) == 0)
		{
			method_0().callingConvention_0 = CallingConvention.StdCall;
		}
		else if (smethod_5((ListControl)comboBox_1) == 1)
		{
			method_0().callingConvention_0 = CallingConvention.Cdecl;
		}
		else if (smethod_5((ListControl)comboBox_1) == 2)
		{
			method_0().callingConvention_0 = CallingConvention.FastCall;
		}
	}

	internal void method_7(object sender, EventArgs e)
	{
		if (smethod_5((ListControl)comboBox_2) != -1 && Class171.smethod_337(this, smethod_9((Control)textBox_0), (Enum5)smethod_5((ListControl)comboBox_2), bool_0: true))
		{
			smethod_10((Control)textBox_0);
		}
	}

	internal void method_8(object sender, DataGridViewRowsAddedEventArgs e)
	{
		int num = 0;
		IEnumerator enumerator = smethod_12((IEnumerable)smethod_11(dataGridView_0));
		try
		{
			while (enumerator.MoveNext())
			{
				DataGridViewCell dataGridViewCell = smethod_15(smethod_14((DataGridViewRow)smethod_13(enumerator)), 0);
				int num2 = num + 1;
				num = num2;
				dataGridViewCell.Value = num2.ToString();
			}
		}
		finally
		{
			IDisposable disposable = enumerator as IDisposable;
			if (disposable != null)
			{
				disposable.Dispose();
			}
		}
	}

	internal void method_9(object sender, DataGridViewRowsRemovedEventArgs e)
	{
		method_0().list_0.RemoveAt(smethod_16(e));
		int num = 0;
		IEnumerator enumerator = smethod_12((IEnumerable)smethod_11(dataGridView_0));
		try
		{
			while (enumerator.MoveNext())
			{
				DataGridViewCell dataGridViewCell = smethod_15(smethod_14((DataGridViewRow)smethod_13(enumerator)), 0);
				int num2 = num + 1;
				num = num2;
				dataGridViewCell.Value = num2.ToString();
			}
		}
		finally
		{
			IDisposable disposable = enumerator as IDisposable;
			if (disposable != null)
			{
				disposable.Dispose();
			}
		}
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && icontainer_0 != null)
		{
			smethod_17((IDisposable)icontainer_0);
		}
		Dispose(disposing);
	}

	static ComboBox.ObjectCollection smethod_0(ComboBox comboBox_3)
	{
		return comboBox_3.Items;
	}

	static int smethod_1(ComboBox.ObjectCollection objectCollection_0, object object_0)
	{
		return objectCollection_0.Add(object_0);
	}

	static bool smethod_2(string string_0, string string_1)
	{
		return string_0 == string_1;
	}

	static int smethod_3(ComboBox.ObjectCollection objectCollection_0)
	{
		return objectCollection_0.Count;
	}

	static void smethod_4(ListControl listControl_0, int int_0)
	{
		listControl_0.SelectedIndex = int_0;
	}

	static int smethod_5(ListControl listControl_0)
	{
		return listControl_0.SelectedIndex;
	}

	static void smethod_6(Control control_0, bool bool_0)
	{
		control_0.Enabled = bool_0;
	}

	static object smethod_7(ComboBox comboBox_3)
	{
		return comboBox_3.SelectedItem;
	}

	static string smethod_8(object object_0)
	{
		return object_0.ToString();
	}

	static string smethod_9(Control control_0)
	{
		return control_0.Text;
	}

	static void smethod_10(Control control_0)
	{
		control_0.ResetText();
	}

	static DataGridViewRowCollection smethod_11(DataGridView dataGridView_1)
	{
		return dataGridView_1.Rows;
	}

	static IEnumerator smethod_12(IEnumerable ienumerable_0)
	{
		return ienumerable_0.GetEnumerator();
	}

	static object smethod_13(IEnumerator ienumerator_0)
	{
		return ienumerator_0.Current;
	}

	static DataGridViewCellCollection smethod_14(DataGridViewRow dataGridViewRow_0)
	{
		return dataGridViewRow_0.Cells;
	}

	static DataGridViewCell smethod_15(DataGridViewCellCollection dataGridViewCellCollection_0, int int_0)
	{
		return dataGridViewCellCollection_0[int_0];
	}

	static int smethod_16(DataGridViewRowsRemovedEventArgs dataGridViewRowsRemovedEventArgs_0)
	{
		return dataGridViewRowsRemovedEventArgs_0.RowIndex;
	}

	static void smethod_17(IDisposable idisposable_0)
	{
		idisposable_0.Dispose();
	}
}
