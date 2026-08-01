using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

internal sealed class ProcessToolsForm : Form
{
	[CompilerGenerated]
	private TargetProcess gclass2_0;

	internal IContainer icontainer_0;

	internal Button button_0;

	internal DataGridView dataGridView_0;

	internal Label label_0;

	internal GroupBox groupBox_0;

	internal PictureBox pictureBox_0;

	internal Button button_1;

	internal Timer timer_0;

	internal DataGridViewTextBoxColumn dataGridViewTextBoxColumn_0;

	internal DataGridViewTextBoxColumn dataGridViewTextBoxColumn_1;

	internal DataGridViewTextBoxColumn dataGridViewTextBoxColumn_2;

	internal Button button_2;

	internal TabControl tabControl_0;

	internal TabPage tabPage_0;

	internal TabPage tabPage_1;

	internal DataGridView dataGridView_1;

	internal DataGridViewTextBoxColumn dataGridViewTextBoxColumn_3;

	internal DataGridViewTextBoxColumn dataGridViewTextBoxColumn_4;

	internal DataGridViewTextBoxColumn dataGridViewTextBoxColumn_5;

	internal Button button_3;

	internal Button button_4;

	[SpecialName]
	[CompilerGenerated]
	private TargetProcess method_0()
	{
		return gclass2_0;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void method_1(TargetProcess gclass2_1)
	{
		gclass2_0 = gclass2_1;
	}

	public ProcessToolsForm()
	{
		Class171.smethod_399(this);
		ModdedAppearance.Apply(this);
		new TabControlPaddingNativeWindow(tabControl_0);
	}

	private void method_2()
	{
		smethod_2(smethod_1(dataGridView_0));
		smethod_2(smethod_1(dataGridView_1));
		ProcessModuleCollection @class = Class171.EnumerateProcessModules(method_0());
		foreach (ProcessModuleInfo item in @class)
		{
			if (!item.method_12())
			{
				DataGridViewRow dataGridViewRow = smethod_3();
				smethod_4((DataGridViewBand)dataGridViewRow, (object)item);
				DataGridViewRow dataGridViewRow2 = dataGridViewRow;
				DataGridViewCellCollection dataGridViewCellCollection_ = smethod_5(dataGridViewRow2);
				DataGridViewTextBoxCell dataGridViewCell_ = smethod_6();
				smethod_7((DataGridViewCell)dataGridViewCell_, (object)item.method_8());
				smethod_8((DataGridViewCell)dataGridViewCell_, (object)item.method_8());
				smethod_9(dataGridViewCellCollection_, (DataGridViewCell)dataGridViewCell_);
				DataGridViewCellCollection dataGridViewCellCollection = smethod_5(dataGridViewRow2);
				DataGridViewTextBoxCell dataGridViewTextBoxCell = smethod_6();
				dataGridViewTextBoxCell.Value = "0x" + item.method_0().ToString("X");
				dataGridViewTextBoxCell.Tag = item.method_0().ToInt64();
				dataGridViewCellCollection.Add(dataGridViewTextBoxCell);
				dataGridViewRow2.Cells.Add(new DataGridViewTextBoxCell
				{
					Value = Class171.smethod_434((long)item.method_4()),
					Tag = item.method_4()
				});
				dataGridView_0.Rows.Add(dataGridViewRow2);
			}
		}
		using (Icon icon = Class171.smethod_11(method_0().method_4(), Enum18.const_1))
		{
			pictureBox_0.BackgroundImage = icon?.ToBitmap();
		}
		label_0.Text = string.Format("{0}\n\n{1}\n\nProcess ID: 0x{2:X} ({2})\n\nModules: {3}    Threads: {4}", method_0().method_2(), method_0().method_4(), method_0().method_0(), Class171.EnumerateProcessModules(method_0()).Count, Class171.EnumerateProcessThreads(method_0()).Count);
		foreach (ProcessThreadInfo item2 in Class171.EnumerateProcessThreads(method_0()))
		{
			DataGridViewRow dataGridViewRow3 = new DataGridViewRow
			{
				Tag = item2
			};
			dataGridViewRow3.Cells.Add(new DataGridViewTextBoxCell
			{
				Value = item2.GetThreadId().ToString(),
				Tag = item2.GetThreadId()
			});
			dataGridViewRow3.Cells.Add(new DataGridViewTextBoxCell
			{
				Value = smethod_0(@class, item2.GetStartAddress()),
				Tag = item2.GetStartAddress()
			});
			dataGridViewRow3.Cells.Add(new DataGridViewTextBoxCell
			{
				Value = Class171.smethod_181(item2.GetPriorityLevel()),
				Tag = item2.GetPriorityLevel()
			});
			dataGridView_1.Rows.Add(dataGridViewRow3);
		}
	}

	private static string smethod_0(IEnumerable<ProcessModuleInfo> ienumerable_0, IntPtr intptr_0)
	{
		foreach (ProcessModuleInfo item in ienumerable_0)
		{
			if ((ulong)(long)intptr_0 < (ulong)(long)item.method_0() || (ulong)(long)intptr_0 > (ulong)((long)item.method_0() + item.method_4()))
			{
				continue;
			}
			List<Class152> list = Class171.smethod_130(item);
			uint num = (uint)((long)intptr_0 - (long)item.method_0());
			Class152 @class = null;
			foreach (Class152 item2 in list)
			{
				if (num > item2.method_6() && (@class == null || item2.method_6() > @class.method_6()))
				{
					@class = item2;
				}
			}
			if (@class == null)
			{
				return item.method_8() + "+0x" + num.ToString("X");
			}
			uint num2 = num - @class.method_6();
			return item.method_8() + "!" + (@class.method_0() ? @class.method_4() : @class.method_2().ToString()) + "+0x" + num2.ToString("X");
		}
		return "0x" + intptr_0.ToString("X");
	}

	internal void method_3(object sender, EventArgs e)
	{
		smethod_10((Form)this);
	}

	internal void method_4(object sender, EventArgs e)
	{
		try
		{
			Class171.smethod_404(method_0());
			smethod_11("The process has been successfully terminated.", "Extreme Injector v3", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		catch (Exception)
		{
			smethod_11("Extreme Injector was unable to terminate the specified process.", "Extreme Injector v3", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		}
	}

	internal void method_5(object sender, EventArgs e)
	{
		if (Class171.smethod_297(method_0()))
		{
			smethod_12(timer_0);
			Button control_ = button_0;
			Button control_2 = button_1;
			Button control_3 = button_3;
			smethod_13((Control)button_4, bool_0: false);
			smethod_13((Control)control_3, bool_0: false);
			smethod_13((Control)control_2, bool_0: false);
			smethod_13((Control)control_, bool_0: false);
		}
	}

	internal void method_6(object sender, EventArgs e)
	{
		smethod_13((Control)button_1, smethod_14(timer_0));
	}

	internal void method_7(object sender, DataGridViewSortCompareEventArgs e)
	{
		DataGridView dataGridView_ = (DataGridView)sender;
		DataGridViewCell dataGridViewCell_ = smethod_18(dataGridView_, smethod_16((DataGridViewBand)smethod_15(e)), smethod_17(e));
		DataGridViewCell dataGridViewCell_2 = smethod_18(dataGridView_, smethod_16((DataGridViewBand)smethod_15(e)), smethod_19(e));
		if (smethod_20(dataGridViewCell_) is IComparable icomparable_)
		{
			smethod_22(e, smethod_21(icomparable_, smethod_20(dataGridViewCell_2)));
			smethod_23((HandledEventArgs)e, bool_0: true);
		}
	}

	internal void method_8(object sender, EventArgs e)
	{
		method_2();
		smethod_24(timer_0);
	}

	internal void method_9(object sender, EventArgs e)
	{
		try
		{
			ProcessModuleInfo gClass = (ProcessModuleInfo)smethod_27((DataGridViewBand)smethod_26(smethod_25(dataGridView_0), 0));
			if (Class171.smethod_103(gClass, new Class93(method_0())))
			{
				method_2();
				smethod_11(smethod_28(gClass.method_8(), " has been successfully unloaded from the process."), "Extreme Injector v3", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
			else
			{
				smethod_11(smethod_28(gClass.method_8(), " could not be unloaded from the process."), "Extreme Injector v3", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			}
		}
		catch (Exception exception_)
		{
			smethod_11(smethod_28("An error occurred when attempting to unload the specified module:\n\n", smethod_29(exception_)), "Extreme Injector v3", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		}
	}

	internal void method_10(object sender, EventArgs e)
	{
		Button control_ = button_3;
		bool bool_;
		smethod_13((Control)button_4, bool_ = smethod_14(timer_0));
		smethod_13((Control)control_, bool_);
		if (smethod_14(timer_0))
		{
			Class171.UpdateThreadActionButton(this);
		}
	}

	internal void method_11(object sender, EventArgs e)
	{
		ProcessThreadInfo class75_ = (ProcessThreadInfo)smethod_27((DataGridViewBand)smethod_26(smethod_25(dataGridView_1), 0));
		bool flag;
		if (!((flag = smethod_31(smethod_30((Control)button_3), "Resume")) ? Class171.ResumeProcessThread(class75_) : Class171.SuspendProcessThread(class75_)))
		{
			smethod_11(smethod_32("Unable to ", flag ? "resume" : "suspend", " the selected thread."), "Extreme Injector v3", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		}
		else
		{
			smethod_11(smethod_32("The selected thread has been ", flag ? "resumed" : "suspended", " successfully."), "Extreme Injector v3", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		Class171.UpdateThreadActionButton(this);
	}

	internal void method_12(object sender, EventArgs e)
	{
		if (!Class171.TerminateProcessThread((ProcessThreadInfo)smethod_27((DataGridViewBand)smethod_26(smethod_25(dataGridView_1), 0))))
		{
			smethod_11("Extreme Injector was unable to terminate the selected thread.", "Extreme Injector v3", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		}
		else
		{
			smethod_11("The selected thread has been terminated successfully.", "Extreme Injector v3", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && icontainer_0 != null)
		{
			smethod_33((IDisposable)icontainer_0);
		}
		base.Dispose(disposing);
	}

	static DataGridViewRowCollection smethod_1(DataGridView dataGridView_2)
	{
		return dataGridView_2.Rows;
	}

	static void smethod_2(DataGridViewRowCollection dataGridViewRowCollection_0)
	{
		dataGridViewRowCollection_0.Clear();
	}

	static DataGridViewRow smethod_3()
	{
		return new DataGridViewRow();
	}

	static void smethod_4(DataGridViewBand dataGridViewBand_0, object object_0)
	{
		dataGridViewBand_0.Tag = object_0;
	}

	static DataGridViewCellCollection smethod_5(DataGridViewRow dataGridViewRow_0)
	{
		return dataGridViewRow_0.Cells;
	}

	static DataGridViewTextBoxCell smethod_6()
	{
		return new DataGridViewTextBoxCell();
	}

	static void smethod_7(DataGridViewCell dataGridViewCell_0, object object_0)
	{
		dataGridViewCell_0.Value = object_0;
	}

	static void smethod_8(DataGridViewCell dataGridViewCell_0, object object_0)
	{
		dataGridViewCell_0.Tag = object_0;
	}

	static int smethod_9(DataGridViewCellCollection dataGridViewCellCollection_0, DataGridViewCell dataGridViewCell_0)
	{
		return dataGridViewCellCollection_0.Add(dataGridViewCell_0);
	}

	static void smethod_10(Form form_0)
	{
		form_0.Close();
	}

	static DialogResult smethod_11(string string_0, string string_1, MessageBoxButtons messageBoxButtons_0, MessageBoxIcon messageBoxIcon_0)
	{
		return MessageBox.Show(string_0, string_1, messageBoxButtons_0, messageBoxIcon_0);
	}

	static void smethod_12(Timer timer_1)
	{
		timer_1.Stop();
	}

	static void smethod_13(Control control_0, bool bool_0)
	{
		control_0.Enabled = bool_0;
	}

	static bool smethod_14(Timer timer_1)
	{
		return timer_1.Enabled;
	}

	static DataGridViewColumn smethod_15(DataGridViewSortCompareEventArgs dataGridViewSortCompareEventArgs_0)
	{
		return dataGridViewSortCompareEventArgs_0.Column;
	}

	static int smethod_16(DataGridViewBand dataGridViewBand_0)
	{
		return dataGridViewBand_0.Index;
	}

	static int smethod_17(DataGridViewSortCompareEventArgs dataGridViewSortCompareEventArgs_0)
	{
		return dataGridViewSortCompareEventArgs_0.RowIndex1;
	}

	static DataGridViewCell smethod_18(DataGridView dataGridView_2, int int_0, int int_1)
	{
		return dataGridView_2[int_0, int_1];
	}

	static int smethod_19(DataGridViewSortCompareEventArgs dataGridViewSortCompareEventArgs_0)
	{
		return dataGridViewSortCompareEventArgs_0.RowIndex2;
	}

	static object smethod_20(DataGridViewCell dataGridViewCell_0)
	{
		return dataGridViewCell_0.Tag;
	}

	static int smethod_21(IComparable icomparable_0, object object_0)
	{
		return icomparable_0.CompareTo(object_0);
	}

	static void smethod_22(DataGridViewSortCompareEventArgs dataGridViewSortCompareEventArgs_0, int int_0)
	{
		dataGridViewSortCompareEventArgs_0.SortResult = int_0;
	}

	static void smethod_23(HandledEventArgs handledEventArgs_0, bool bool_0)
	{
		handledEventArgs_0.Handled = bool_0;
	}

	static void smethod_24(Timer timer_1)
	{
		timer_1.Start();
	}

	static DataGridViewSelectedRowCollection smethod_25(DataGridView dataGridView_2)
	{
		return dataGridView_2.SelectedRows;
	}

	static DataGridViewRow smethod_26(DataGridViewSelectedRowCollection dataGridViewSelectedRowCollection_0, int int_0)
	{
		return dataGridViewSelectedRowCollection_0[int_0];
	}

	static object smethod_27(DataGridViewBand dataGridViewBand_0)
	{
		return dataGridViewBand_0.Tag;
	}

	static string smethod_28(string string_0, string string_1)
	{
		return string_0 + string_1;
	}

	static string smethod_29(Exception exception_0)
	{
		return exception_0.Message;
	}

	static string smethod_30(Control control_0)
	{
		return control_0.Text;
	}

	static bool smethod_31(string string_0, string string_1)
	{
		return string_0 == string_1;
	}

	static string smethod_32(string string_0, string string_1, string string_2)
	{
		return string_0 + string_1 + string_2;
	}

	static void smethod_33(IDisposable idisposable_0)
	{
		idisposable_0.Dispose();
	}
}
