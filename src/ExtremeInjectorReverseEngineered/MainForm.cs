using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;

public sealed class MainForm : Form
{
	internal sealed class Class21
	{
		[CompilerGenerated]
		private InjectionModule class16_0;

		[SpecialName]
		[CompilerGenerated]
		public InjectionModule method_0()
		{
			return class16_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1(InjectionModule class16_1)
		{
			class16_0 = class16_1;
		}

		public Class21(InjectionModule class16_1)
		{
			method_1(class16_1 ?? new InjectionModule
			{
				bool_0 = true
			});
		}
	}

	[CompilerGenerated]
	internal sealed class Class22
	{
		public Class21 class21_0;

		internal bool method_0(Class152 class152_0)
		{
			return smethod_0(class152_0.method_4(), class21_0.method_0().string_1);
		}

		static bool smethod_0(string string_0, string string_1)
		{
			return string_0 == string_1;
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class Class23
	{
		public static readonly Class23 CacheSlot_GForm0_9 = new Class23();

		public static WaitCallback Delegate_GForm0_9_4_1;

		public static Func<DataGridViewRow, Class21> Delegate_GForm0_9_8_0;

		public static Func<Class21, bool> Delegate_GForm0_9_8_1;

		internal void method_0(object object_0)
		{
			Class171.smethod_401();
		}

		internal Class21 method_1(DataGridViewRow dataGridViewRow_0)
		{
			return (Class21)smethod_0((DataGridViewBand)dataGridViewRow_0);
		}

		internal bool method_2(Class21 class21_0)
		{
			return class21_0.method_0().bool_0;
		}

		static object smethod_0(DataGridViewBand dataGridViewBand_0)
		{
			return dataGridViewBand_0.Tag;
		}
	}

	[CompilerGenerated]
	internal sealed class Class24
	{
		public Class21[] class21_0;

		public Enum3 enum3_0;

		public MainForm gform0_0;

		internal void method_0(object object_0)
		{
			Class26 closure8_0 = new Class26
			{
				class24_0 = this
			};
			Class171.smethod_208(gform0_0, ApplicationSettings.class12_0.class14_0.int_1, "Waiting {0} seconds before injection...");
			closure8_0.bool_0 = false;
			Class21[] array = class21_0;
			IntPtr intptr_ = default(IntPtr);
			InjectionDebugger.Line("Per-DLL loop starting. {0} module(s) queued, initial delay = {1} ms.", array.Length, ApplicationSettings.class12_0.class14_0.int_1);
			InjectionDebugger.Indent();
			foreach (Class21 @class in array)
			{
				Class25 closure8_1 = new Class25
				{
					class26_0 = closure8_0
				};
				if (!smethod_0(Class171.smethod_238(@class)))
				{
					InjectionDebugger.Line("Skipping module — source file not found: {0}", Class171.smethod_238(@class) ?? "<null>");
					continue;
				}
				InjectionDebugger.Section("Process next DLL");
				closure8_1.string_0 = smethod_1(Class171.smethod_238(@class));
				InjectionDebugger.Detail("File name", closure8_1.string_0);
				InjectionDebugger.Detail("Full path", Class171.smethod_238(@class));
				InjectionDebugger.Detail("Export routine configured", @class.method_0().string_1 ?? "<none>");
				smethod_2((Control)gform0_0, new Action(closure8_1.method_0));
				MainForm gForm = gform0_0;
				string string_ = Class171.smethod_238(@class);
				Enum3 @enum = enum3_0;
				if (Class171.smethod_212(ref intptr_, gForm, @enum, string_))
				{
					closure8_1.class26_0.bool_0 = true;
				}
				InjectionDebugger.Detail("Injection succeeded", closure8_1.class26_0.bool_0);
				if (closure8_1.class26_0.bool_0 && !smethod_3(@class.method_0().string_1))
				{
					InjectionDebugger.Line("Injection succeeded and an export routine is configured — invoking it now.");
					smethod_2((Control)gform0_0, new Action(closure8_1.method_1));
					try
					{
						closure8_1.class26_0.bool_0 = Class171.smethod_37(@class, intptr_, gform0_0);
					}
					catch (Exception exception_)
					{
						InjectionDebugger.Failure("Export routine (Class24 loop)", exception_);
						Class171.smethod_157(gform0_0, "An error occurred while running the export routine.", exception_);
						closure8_1.class26_0.bool_0 = false;
					}
				}
				else if (!closure8_1.class26_0.bool_0)
				{
					InjectionDebugger.Line("Injection failed — skipping export routine for this DLL.");
				}
				else
				{
					InjectionDebugger.Line("No export routine configured — moving on to the next module.");
				}
				Class171.smethod_208(gform0_0, ApplicationSettings.class12_0.class14_0.int_2, "Waiting {0} seconds before injecting the next DLL..");
			}
			InjectionDebugger.Outdent();
			InjectionDebugger.Section("Inject — Complete");
			smethod_2((Control)gform0_0, new Action(closure8_0.method_0));
		}

		static bool smethod_0(string string_0)
		{
			return File.Exists(string_0);
		}

		static string smethod_1(string string_0)
		{
			return Path.GetFileName(string_0);
		}

		static object smethod_2(Control control_0, Delegate delegate_0)
		{
			return control_0.Invoke(delegate_0);
		}

		static bool smethod_3(string string_0)
		{
			return string.IsNullOrEmpty(string_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class25
	{
		public string string_0;

		public Class26 class26_0;

		internal void method_0()
		{
			smethod_1((Control)class26_0.class24_0.gform0_0.label_1, smethod_0("Injecting ", string_0, "..."));
		}

		internal void method_1()
		{
			smethod_1((Control)class26_0.class24_0.gform0_0.label_1, smethod_0("Running export routine... (", string_0, ")"));
		}

		static string smethod_0(string string_1, string string_2, string string_3)
		{
			return string_1 + string_2 + string_3;
		}

		static void smethod_1(Control control_0, string string_1)
		{
			control_0.Text = string_1;
		}
	}

	[CompilerGenerated]
	private sealed class Class26
	{
		public bool bool_0;

		public Class24 class24_0;

		internal void method_0()
		{
			MainForm gform0_ = class24_0.gform0_0;
			Class171.smethod_345(bool_0, gform0_);
		}
	}

	[CompilerGenerated]
	internal sealed class Class27
	{
		public string string_0;

		public int int_0;

		public MainForm gform0_0;
	}

	[CompilerGenerated]
	internal sealed class Class28
	{
		public int int_0;

		public Class27 class27_0;

		internal void method_0()
		{
			smethod_1((Control)class27_0.gform0_0.label_1, smethod_0(class27_0.string_0, (object)((float)(class27_0.int_0 - int_0) / 1000f)));
		}

		static string smethod_0(string string_0, object object_0)
		{
			return string.Format(string_0, object_0);
		}

		static void smethod_1(Control control_0, string string_0)
		{
			control_0.Text = string_0;
		}
	}

	[CompilerGenerated]
	internal sealed class Class29
	{
		public string string_0;

		public string string_1;

		public Class30 class30_0;

		internal void method_0()
		{
			smethod_2((IWin32Window)class30_0.gform0_0, smethod_1(new string[9]
			{
				"Platform mismatch detected. You are trying to inject a ",
				string_0, " DLL (",
				smethod_0(class30_0.string_0),
				") into a ",
				string_1, " process (",
				class30_0.gform0_0.gclass2_0.method_2(),
				") which is not supported."
			}), "Extreme Injector v3", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		}

		static string smethod_0(string string_2)
		{
			return Path.GetFileName(string_2);
		}

		static string smethod_1(string[] string_2)
		{
			return string.Concat(string_2);
		}

		static DialogResult smethod_2(IWin32Window iwin32Window_0, string string_2, string string_3, MessageBoxButtons messageBoxButtons_0, MessageBoxIcon messageBoxIcon_0)
		{
			return MessageBox.Show(iwin32Window_0, string_2, string_3, messageBoxButtons_0, messageBoxIcon_0);
		}
	}

	[CompilerGenerated]
	internal sealed class Class30
	{
		public string string_0;

		public MainForm gform0_0;
	}

	[CompilerGenerated]
	internal sealed class Class31
	{
		public string string_0;

		public Exception exception_0;

		public MainForm gform0_0;

		internal void method_0()
		{
			smethod_0((IWin32Window)gform0_0, Class171.smethod_340(string_0, exception_0, bool_0: true), "Extreme Injector v3", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		}

		static DialogResult smethod_0(IWin32Window iwin32Window_0, string string_1, string string_2, MessageBoxButtons messageBoxButtons_0, MessageBoxIcon messageBoxIcon_0)
		{
			return MessageBox.Show(iwin32Window_0, string_1, string_2, messageBoxButtons_0, messageBoxIcon_0);
		}
	}

	internal TargetProcess gclass2_0;

	internal static readonly Dictionary<Enum4, Type> dictionary_0 = new Dictionary<Enum4, Type>
	{
		{
			Enum4.const_0,
			smethod_33(typeof(Class87).TypeHandle)
		},
		{
			Enum4.const_2,
			smethod_33(typeof(Class88).TypeHandle)
		},
		{
			Enum4.const_3,
			smethod_33(typeof(Class86).TypeHandle)
		},
		{
			Enum4.const_1,
			smethod_33(typeof(Class90).TypeHandle)
		},
#if MODDED
		{
			Enum4.const_5,
			smethod_33(typeof(Class187).TypeHandle)
		},
#endif
	};

	internal IContainer icontainer_0;

	internal Label label_0;

	internal TextBox textBox_0;

	internal Button button_0;

	internal PictureBox pictureBox_0;

	internal Label label_1;

	internal System.Windows.Forms.Timer timer_0;

	internal Panel panel_0;

	internal Label label_2;

	internal DataGridView dataGridView_0;

	internal Button button_1;

	internal Button button_2;

	internal Button button_3;

	internal Button button_4;

	internal Button button_5;

	internal Button button_6;

	internal Button button_7;

	internal DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn_0;

	internal DataGridViewTextBoxColumn dataGridViewTextBoxColumn_0;

	internal DataGridViewButtonColumn dataGridViewButtonColumn_0;

	public MainForm()
	{
		Class171.smethod_378(this);
		ModdedAppearance.Apply(this);
		Class171.smethod_336();
		smethod_0(timer_0);
		Class171.smethod_4(FileDropMessageFilter.Instance, smethod_1((Control)dataGridView_0));
		FileDropMessageFilter.Instance.AddFileDroppedHandler(delegate(object sender, FileDropEventArgs e)
		{
			foreach (string item in e.GetFiles())
			{
				Class171.smethod_344(bool_0: true, (InjectionModule)null, bool_1: true, this, item);
			}
			ApplicationSettings.Save();
		});
		if (Class127.bool_1)
		{
			smethod_2(dataGridView_0, DataGridViewHeaderBorderStyle.None);
		}
		foreach (InjectionModule item2 in ApplicationSettings.class12_0.list_0)
		{
			string string_ = item2.string_0;
			Class171.smethod_344(item2.bool_0, item2, bool_1: false, this, string_);
		}
		smethod_3((Control)textBox_0, ApplicationSettings.class12_0.string_0);
		Class171.smethod_284(this);
		#if !MODDED
		if (DateTime.Now.Subtract(ApplicationSettings.class12_0.dateTime_0).TotalDays >= 7.0)
		{
			ApplicationSettings.class12_0.dateTime_0 = DateTime.Now;
			ThreadPool.QueueUserWorkItem(delegate
			{
				Class171.smethod_401();
			});
		}
		#endif
		Class171.smethod_79(this);
		ApplicationSettings.Save();
	}

	internal void method_0(object sender, EventArgs e)
	{
		TargetProcess gClass = Class171.smethod_45();
		if (gClass != null)
		{
			Class171.smethod_375(this, gClass);
			smethod_3((Control)textBox_0, gClass.method_2());
		}
	}

	internal void method_1(object sender, EventArgs e)
	{
		Class171.smethod_422(this);
	}

	internal void method_2(object sender, EventArgs e)
	{
		if (gclass2_0 != null)
		{
			if (ApplicationSettings.class12_0.class14_0.bool_0 && Class171.smethod_153(this).Length != 0)
			{
				smethod_4(timer_0);
				Class171.smethod_10(this);
				return;
			}
			if (!Class171.smethod_297(gclass2_0))
			{
				return;
			}
		}
		smethod_4(timer_0);
		Class171.smethod_422(this);
		smethod_0(timer_0);
	}

	internal void method_3(object sender, PaintEventArgs e)
	{
		if (ModdedAppearance.DrawBackground(e.Graphics, base.ClientRectangle))
		{
			return;
		}
		if (smethod_5((Form)this).IsEmpty)
		{
			return;
		}
		Rectangle rect = new Rectangle(0, 0, base.ClientSize.Width, base.ClientSize.Height);
		using (LinearGradientBrush brush = new LinearGradientBrush(rect, ApplicationSettings.class12_0.class14_0.Color_0, ApplicationSettings.class12_0.class14_0.Color_1, 90f))
		{
			e.Graphics.FillRectangle(brush, rect);
		}
	}

	internal void method_4(object sender, EventArgs e)
	{
		smethod_7(smethod_6(dataGridView_0));
		ApplicationSettings.class12_0.list_0.Clear();
		ApplicationSettings.Save();
	}

	internal void method_5(object sender, EventArgs e)
	{
		if (smethod_9((BaseCollection)smethod_8(dataGridView_0)) > 0)
		{
			DataGridViewRow dataGridViewRow = smethod_10(smethod_8(dataGridView_0), 0);
			smethod_11(smethod_6(dataGridView_0), dataGridViewRow);
			ApplicationSettings.class12_0.list_0.Remove(((Class21)smethod_12((DataGridViewBand)dataGridViewRow)).method_0());
			ApplicationSettings.Save();
		}
	}

	internal void method_6(object sender, EventArgs e)
	{
		if (smethod_9((BaseCollection)smethod_8(dataGridView_0)) != 0)
		{
			Class171.smethod_111(this, smethod_13((DataGridViewBand)smethod_10(smethod_8(dataGridView_0), 0)));
		}
	}

	internal void method_7(object sender, EventArgs e)
	{
		OpenFileDialog openFileDialog = smethod_14();
		try
		{
			smethod_15((FileDialog)openFileDialog, "DLL Files|*.dll");
			if (smethod_16((CommonDialog)openFileDialog) == DialogResult.OK)
			{
				Class171.smethod_344(bool_0: true, (InjectionModule)null, bool_1: true, this, smethod_17((FileDialog)openFileDialog));
				ApplicationSettings.Save();
			}
		}
		finally
		{
			if (openFileDialog != null)
			{
				smethod_18((IDisposable)openFileDialog);
			}
		}
	}

	internal void method_8(object sender, DataGridViewCellMouseEventArgs e)
	{
		if (smethod_19(e) == 0)
		{
			Class171.smethod_111(this, smethod_20(e));
		}
		else if (smethod_19(e) == 2)
		{
			Class171.smethod_6((Class21)smethod_12((DataGridViewBand)smethod_21(smethod_6(dataGridView_0), smethod_20(e))));
		}
	}

	internal void method_9(object sender, EventArgs e)
	{
		if (gclass2_0 != null)
		{
			Class171.smethod_210(gclass2_0);
		}
	}

	internal void method_10(object sender, EventArgs e)
	{
		smethod_22((Control)this);
	}

	internal void method_11(object sender, EventArgs e)
	{
		smethod_23((Form)new AboutForm(), (IWin32Window)this);
	}

	internal void method_12(object sender, EventArgs e)
	{
		Class171.smethod_239(gclass2_0);
		smethod_24((Control)this);
		Class171.smethod_284(this);
		ModdedAppearance.Apply(this);
		Invalidate();
	}

	internal void method_13(object sender, EventArgs e)
	{
		Class171.smethod_10(this);
	}

	internal void method_14(object sender, EventArgs e)
	{
		DoubleBuffered = true;
		if (Program.bool_0)
		{
			smethod_3((Control)this, Class171.smethod_270(smethod_25(Class127.random_0, 10, 25)));
		}
		ModdedAppearance.ApplyWindowTitle(this);
	}

	internal void method_15(object sender, MouseEventArgs e)
	{
		if (smethod_26((Control)button_5) || smethod_28((Control)this, smethod_27(e)) != button_5)
		{
			return;
		}
		if (!smethod_30(smethod_29((Control)textBox_0)))
		{
			if (!ApplicationSettings.class12_0.class14_0.bool_0)
			{
				smethod_31("You have not selected or entered a process that is currently running.", "Extreme Injector v3", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			}
			else
			{
				smethod_31(smethod_32("Extreme Injector is waiting for the specified process (", smethod_29((Control)textBox_0), ") to start because you selected auto-inject. Extreme Injector will automatically inject when the process starts."), "Extreme Injector v3", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
		}
		else
		{
			smethod_31("You have not selected or entered a process to be injected.", "Extreme Injector v3", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		}
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && icontainer_0 != null)
		{
			smethod_18((IDisposable)icontainer_0);
		}
		base.Dispose(disposing);
	}

	[CompilerGenerated]
	private void method_16(object sender, FileDropEventArgs e)
	{
		foreach (string item in e.GetFiles())
		{
			Class171.smethod_344(bool_0: true, (InjectionModule)null, bool_1: true, this, item);
		}
		ApplicationSettings.Save();
	}

	static void smethod_0(System.Windows.Forms.Timer timer_1)
	{
		timer_1.Start();
	}

	static IntPtr smethod_1(Control control_0)
	{
		return control_0.Handle;
	}

	static void smethod_2(DataGridView dataGridView_1, DataGridViewHeaderBorderStyle dataGridViewHeaderBorderStyle_0)
	{
		dataGridView_1.ColumnHeadersBorderStyle = dataGridViewHeaderBorderStyle_0;
	}

	static void smethod_3(Control control_0, string string_0)
	{
		control_0.Text = string_0;
	}

	static void smethod_4(System.Windows.Forms.Timer timer_1)
	{
		timer_1.Stop();
	}

	static Size smethod_5(Form form_0)
	{
		return form_0.ClientSize;
	}

	static DataGridViewRowCollection smethod_6(DataGridView dataGridView_1)
	{
		return dataGridView_1.Rows;
	}

	static void smethod_7(DataGridViewRowCollection dataGridViewRowCollection_0)
	{
		dataGridViewRowCollection_0.Clear();
	}

	static DataGridViewSelectedRowCollection smethod_8(DataGridView dataGridView_1)
	{
		return dataGridView_1.SelectedRows;
	}

	static int smethod_9(BaseCollection baseCollection_0)
	{
		return baseCollection_0.Count;
	}

	static DataGridViewRow smethod_10(DataGridViewSelectedRowCollection dataGridViewSelectedRowCollection_0, int int_0)
	{
		return dataGridViewSelectedRowCollection_0[int_0];
	}

	static void smethod_11(DataGridViewRowCollection dataGridViewRowCollection_0, DataGridViewRow dataGridViewRow_0)
	{
		dataGridViewRowCollection_0.Remove(dataGridViewRow_0);
	}

	static object smethod_12(DataGridViewBand dataGridViewBand_0)
	{
		return dataGridViewBand_0.Tag;
	}

	static int smethod_13(DataGridViewBand dataGridViewBand_0)
	{
		return dataGridViewBand_0.Index;
	}

	static OpenFileDialog smethod_14()
	{
		return new OpenFileDialog();
	}

	static void smethod_15(FileDialog fileDialog_0, string string_0)
	{
		fileDialog_0.Filter = string_0;
	}

	static DialogResult smethod_16(CommonDialog commonDialog_0)
	{
		return commonDialog_0.ShowDialog();
	}

	static string smethod_17(FileDialog fileDialog_0)
	{
		return fileDialog_0.FileName;
	}

	static void smethod_18(IDisposable idisposable_0)
	{
		idisposable_0.Dispose();
	}

	static int smethod_19(DataGridViewCellMouseEventArgs dataGridViewCellMouseEventArgs_0)
	{
		return dataGridViewCellMouseEventArgs_0.ColumnIndex;
	}

	static int smethod_20(DataGridViewCellMouseEventArgs dataGridViewCellMouseEventArgs_0)
	{
		return dataGridViewCellMouseEventArgs_0.RowIndex;
	}

	static DataGridViewRow smethod_21(DataGridViewRowCollection dataGridViewRowCollection_0, int int_0)
	{
		return dataGridViewRowCollection_0[int_0];
	}

	static void smethod_22(Control control_0)
	{
		control_0.Refresh();
	}

	static DialogResult smethod_23(Form form_0, IWin32Window iwin32Window_0)
	{
		return form_0.ShowDialog(iwin32Window_0);
	}

	static void smethod_24(Control control_0)
	{
		control_0.Invalidate();
	}

	static int smethod_25(Random random_0, int int_0, int int_1)
	{
		return random_0.Next(int_0, int_1);
	}

	static bool smethod_26(Control control_0)
	{
		return control_0.Enabled;
	}

	static Point smethod_27(MouseEventArgs mouseEventArgs_0)
	{
		return mouseEventArgs_0.Location;
	}

	static Control smethod_28(Control control_0, Point point_0)
	{
		return control_0.GetChildAtPoint(point_0);
	}

	static string smethod_29(Control control_0)
	{
		return control_0.Text;
	}

	static bool smethod_30(string string_0)
	{
		return string.IsNullOrEmpty(string_0);
	}

	static DialogResult smethod_31(string string_0, string string_1, MessageBoxButtons messageBoxButtons_0, MessageBoxIcon messageBoxIcon_0)
	{
		return MessageBox.Show(string_0, string_1, messageBoxButtons_0, messageBoxIcon_0);
	}

	static string smethod_32(string string_0, string string_1, string string_2)
	{
		return string_0 + string_1 + string_2;
	}

	static Type smethod_33(RuntimeTypeHandle runtimeTypeHandle_0)
	{
		return Type.GetTypeFromHandle(runtimeTypeHandle_0);
	}
}
