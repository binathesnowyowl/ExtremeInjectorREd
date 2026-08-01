using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using ExtremeInjector;

public sealed class SettingsForm : Form
{
	[Serializable]
	[CompilerGenerated]
	private sealed class Class37
	{
		public static readonly Class37 CacheSlot_GForm2_9 = new Class37();

		public static Func<object, bool> Delegate_GForm2_9_11_0;

		internal bool method_0(object object_0)
		{
			return smethod_2(smethod_0(object_0), smethod_1(typeof(Attribute0).TypeHandle));
		}

		static Type smethod_0(object object_0)
		{
			return object_0.GetType();
		}

		static Type smethod_1(RuntimeTypeHandle runtimeTypeHandle_0)
		{
			return Type.GetTypeFromHandle(runtimeTypeHandle_0);
		}

		static bool smethod_2(Type type_0, Type type_1)
		{
			return type_0 == type_1;
		}
	}

	[CompilerGenerated]
	private TargetProcess gclass2_0;

	private IContainer icontainer_0;

	internal GroupBox groupBox_0;

	internal ComboBox comboBox_0;

	internal Button button_0;

	internal GroupBox groupBox_1;

	internal CheckBox checkBox_0;

	internal CheckBox checkBox_1;

	internal CheckBox checkBox_2;

	internal GroupBox groupBox_2;

	internal Button button_1;

	internal ComboBox comboBox_1;

	internal NumericUpDown numericUpDown_0;

	internal Label label_0;

	internal NumericUpDown numericUpDown_1;

	internal Label label_1;

	internal GroupBox groupBox_3;

	internal CheckBox checkBox_3;

	internal CheckBox checkBox_4;

	internal GroupBox groupBox_4;

	internal Label label_2;

	internal Panel panel_0;

	internal Panel panel_1;

	internal Label label_3;

	internal Label label_4;

	internal Panel panel_2;

	internal Button button_2;

	internal Button button_3;

	internal GroupBox groupBox_5;

	internal Button button_4;

	internal Button button_5;

	internal Button button_6;

	internal ColorDialog colorDialog_0;

	public SettingsForm()
	{
		Class171.smethod_289(this);
		ModdedSettingsPanel.Attach(this);
		ModdedAppearance.Apply(this);
		smethod_3((Control)button_4, !smethod_2(smethod_1(smethod_0())));
		Class171.smethod_253(this);
	}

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

	internal void method_2(object sender, EventArgs e)
	{
		smethod_3((Control)checkBox_1, !smethod_4(checkBox_2));
	}

	internal void method_3(object sender, EventArgs e)
	{
		smethod_5((Form)new ScrambleOptionsForm());
		Class171.smethod_414(this);
	}

	internal void method_4(object sender, EventArgs e)
	{
		smethod_5((Form)new ManualMapOptionsForm());
	}

	private void method_5()
	{
		FieldInfo[] array = typeof(InjectorScrambleOptions).GetFields();
		if (smethod_7((ListControl)comboBox_1) == 0)
		{
			FieldInfo[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				smethod_8(array2[i], (object)ApplicationSettings.class12_0.class14_0.injectorScrambleOptions_0, (object)false);
			}
			smethod_3((Control)button_5, bool_0: false);
		}
		else
		{
			if (smethod_7((ListControl)comboBox_1) >= smethod_10(smethod_9(comboBox_1)) - 1)
			{
				return;
			}
			smethod_3((Control)button_5, bool_0: true);
			int num = 2 + smethod_7((ListControl)comboBox_1) - 1;
			FieldInfo[] array2 = array;
			foreach (FieldInfo fieldInfo in array2)
			{
				object obj = smethod_11((MemberInfo)fieldInfo, bool_0: false).FirstOrDefault((object object_0) => object_0.GetType() == typeof(Attribute0));
				if (obj != null)
				{
					int num2 = (int)((Attribute0)obj).method_0();
					smethod_8(fieldInfo, (object)ApplicationSettings.class12_0.class14_0.injectorScrambleOptions_0, (object)(num >= num2));
				}
			}
		}
	}

	internal void method_6(object sender, EventArgs e)
	{
		method_5();
	}

	internal void method_7(object sender, EventArgs e)
	{
		if (smethod_12("Are you sure you want to reset the settings?", "Extreme Injector v3", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.Yes)
		{
			ApplicationSettings.class12_0 = new ApplicationSettings();
			ApplicationSettings.Save();
			Class171.smethod_253(this);
		}
	}

	internal void method_8(object sender, EventArgs e)
	{
		smethod_13((Form)this);
	}

	internal void method_9(object sender, FormClosingEventArgs e)
	{
		Class171.smethod_325(this);
	}

	internal void method_10(object sender, EventArgs e)
	{
		Class171.smethod_210(method_0());
	}

	internal void method_11(object sender, EventArgs e)
	{
		if (!ApplicationSettings.class12_0.class15_0.bool_2)
		{
			ApplicationSettings.class12_0.class15_0.bool_2 = true;
			smethod_12("Extreme Injector v3 automatically scrambles DLLs on injection. You only need to use this if you are using another injector.", "Extreme Injector v3", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		OpenFileDialog openFileDialog = smethod_14();
		try
		{
			smethod_15((FileDialog)openFileDialog, "DLL Files|*.dll");
			if (smethod_16((CommonDialog)openFileDialog) != DialogResult.OK)
			{
				return;
			}
			try
			{
				Class154 @class = Class171.smethod_81(Enum39.const_0, smethod_17((FileDialog)openFileDialog));
				try
				{
					if (@class == null || (@class.method_6().method_1().method_12() & Enum36.flag_12) == 0)
					{
						return;
					}
					SaveFileDialog saveFileDialog = smethod_18();
					try
					{
						smethod_15((FileDialog)saveFileDialog, smethod_19((FileDialog)openFileDialog));
						smethod_21((FileDialog)saveFileDialog, smethod_20(smethod_17((FileDialog)openFileDialog)));
						smethod_24((FileDialog)saveFileDialog, smethod_23(smethod_22(smethod_17((FileDialog)openFileDialog)), "_Scrambled.dll"));
						if (smethod_16((CommonDialog)saveFileDialog) != DialogResult.OK)
						{
							return;
						}
						InjectorScrambleOptions injectorScrambleOptions_ = ApplicationSettings.class12_0.class14_0.injectorScrambleOptions_0;
						Class131 class2 = new Class131();
						class2.method_21(injectorScrambleOptions_.CreateNewEntryPoint);
						class2.method_3(injectorScrambleOptions_.InsertExtraSections);
						class2.method_11(injectorScrambleOptions_.ModifyAssemblyCode);
						class2.method_1(injectorScrambleOptions_.ScrambleHeaderFields);
						class2.method_19(injectorScrambleOptions_.ModifyImportTable);
						class2.method_17(injectorScrambleOptions_.RenameSections);
						class2.method_15(injectorScrambleOptions_.MoveRelocationTable);
						class2.method_5(injectorScrambleOptions_.RemoveDebugData);
						class2.method_9(injectorScrambleOptions_.ShiftSectionData);
						class2.method_13(injectorScrambleOptions_.RemoveUselessData);
						class2.method_7(injectorScrambleOptions_.CreateFakeDebugDirectory);
						class2.method_24(injectorScrambleOptions_.ShiftSectionMemory);
						class2.method_26(injectorScrambleOptions_.StripSectionCharacteristics);
						Class131 class131_ = class2;
						GClass4 gClass = new GClass4(@class, class131_);
						try
						{
							Class171.smethod_95(gClass);
							Class171.smethod_362(smethod_17((FileDialog)saveFileDialog), gClass);
							smethod_12("The specified DLL has been successfully scrambled!", "Extreme Injector v3", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						}
						finally
						{
							if (gClass != null)
							{
								smethod_25((IDisposable)gClass);
							}
						}
					}
					finally
					{
						if (saveFileDialog != null)
						{
							smethod_25((IDisposable)saveFileDialog);
						}
					}
				}
				finally
				{
					if (@class != null)
					{
						smethod_25((IDisposable)@class);
					}
				}
			}
			catch (Exception exception_)
			{
				smethod_12(smethod_23("An error occurred while trying to scramble the specified file:\n\n", smethod_26(exception_)), "Extreme Injector v3", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			}
		}
		finally
		{
			if (openFileDialog != null)
			{
				smethod_25((IDisposable)openFileDialog);
			}
		}
	}

	internal void method_12(object sender, EventArgs e)
	{
		Class154 @class = Class171.smethod_81(Enum39.const_0, smethod_1(smethod_0()));
		try
		{
			Class131 class2 = new Class131();
			class2.method_1(bool_14: true);
			class2.method_19(bool_14: true);
			class2.method_5(bool_14: true);
			class2.method_9(bool_14: true);
			class2.method_13(bool_14: true);
			Class131 class131_ = class2;
			GClass4 gClass = new GClass4(@class, class131_);
			try
			{
				Class171.smethod_95(gClass);
				string string_ = "Extreme Injector";
				Encoding encoding_ = smethod_27();
				Class171.smethod_262(encoding_, gClass, string_);
				string_ = "ExtremeInjector";
				encoding_ = smethod_27();
				Class171.smethod_262(encoding_, gClass, string_);
				string string_2 = "master131";
				Encoding encoding_2 = smethod_27();
				Class171.smethod_184(encoding_2, gClass, string_2);
				string_2 = "master131";
				encoding_2 = smethod_28();
				Class171.smethod_184(encoding_2, gClass, string_2);
				string_2 = "Extreme Injector";
				encoding_2 = smethod_28();
				Class171.smethod_184(encoding_2, gClass, string_2);
				string string_3 = Class171.smethod_146(".exe");
				ApplicationSettings.Save();
				MemoryStream memoryStream = smethod_29();
				Class171.smethod_58(gClass, (Stream)memoryStream);
				ManagedPayloadWrapperBuilder.BuildExecutable(smethod_30(memoryStream), string_3);
				Class171.smethod_286(string_3);
				smethod_31(string_3, Class171.smethod_312());
				smethod_32(0);
			}
			catch (Exception exception_)
			{
				smethod_12(smethod_23("An error occurred while trying to start in secure mode:\n\n", smethod_26(exception_)), "Extreme Injector v3", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			}
			finally
			{
				if (gClass != null)
				{
					smethod_25((IDisposable)gClass);
				}
			}
		}
		finally
		{
			if (@class != null)
			{
				smethod_25((IDisposable)@class);
			}
		}
	}

	internal void method_13(object sender, EventArgs e)
	{
		smethod_33(colorDialog_0, ApplicationSettings.class12_0.class14_0.Color_2);
		if (smethod_16((CommonDialog)colorDialog_0) == DialogResult.OK)
		{
			ApplicationSettings.class12_0.class14_0.Color_2 = smethod_34(colorDialog_0);
		}
		Class171.smethod_253(this);
	}

	internal void method_14(object sender, EventArgs e)
	{
		smethod_33(colorDialog_0, ApplicationSettings.class12_0.class14_0.Color_0);
		if (smethod_16((CommonDialog)colorDialog_0) == DialogResult.OK)
		{
			ApplicationSettings.class12_0.class14_0.Color_0 = smethod_34(colorDialog_0);
		}
		Class171.smethod_253(this);
	}

	internal void method_15(object sender, EventArgs e)
	{
		smethod_33(colorDialog_0, ApplicationSettings.class12_0.class14_0.Color_1);
		if (smethod_16((CommonDialog)colorDialog_0) == DialogResult.OK)
		{
			ApplicationSettings.class12_0.class14_0.Color_1 = smethod_34(colorDialog_0);
		}
		Class171.smethod_253(this);
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && icontainer_0 != null)
		{
			smethod_25((IDisposable)icontainer_0);
		}
		base.Dispose(disposing);
	}

	static Assembly smethod_0()
	{
		return Assembly.GetExecutingAssembly();
	}

	static string smethod_1(Assembly assembly_0)
	{
		return assembly_0.Location;
	}

	static bool smethod_2(string string_0)
	{
		return string.IsNullOrEmpty(string_0);
	}

	static void smethod_3(Control control_0, bool bool_0)
	{
		control_0.Enabled = bool_0;
	}

	static bool smethod_4(CheckBox checkBox_5)
	{
		return checkBox_5.Checked;
	}

	static DialogResult smethod_5(Form form_0)
	{
		return form_0.ShowDialog();
	}

	static Type smethod_6(RuntimeTypeHandle runtimeTypeHandle_0)
	{
		return Type.GetTypeFromHandle(runtimeTypeHandle_0);
	}

	static int smethod_7(ListControl listControl_0)
	{
		return listControl_0.SelectedIndex;
	}

	static void smethod_8(FieldInfo fieldInfo_0, object object_0, object object_1)
	{
		fieldInfo_0.SetValue(object_0, object_1);
	}

	static ComboBox.ObjectCollection smethod_9(ComboBox comboBox_2)
	{
		return comboBox_2.Items;
	}

	static int smethod_10(ComboBox.ObjectCollection objectCollection_0)
	{
		return objectCollection_0.Count;
	}

	static object[] smethod_11(MemberInfo memberInfo_0, bool bool_0)
	{
		return memberInfo_0.GetCustomAttributes(bool_0);
	}

	static DialogResult smethod_12(string string_0, string string_1, MessageBoxButtons messageBoxButtons_0, MessageBoxIcon messageBoxIcon_0)
	{
		return MessageBox.Show(string_0, string_1, messageBoxButtons_0, messageBoxIcon_0);
	}

	static void smethod_13(Form form_0)
	{
		form_0.Close();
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

	static SaveFileDialog smethod_18()
	{
		return new SaveFileDialog();
	}

	static string smethod_19(FileDialog fileDialog_0)
	{
		return fileDialog_0.Filter;
	}

	static string smethod_20(string string_0)
	{
		return Path.GetDirectoryName(string_0);
	}

	static void smethod_21(FileDialog fileDialog_0, string string_0)
	{
		fileDialog_0.InitialDirectory = string_0;
	}

	static string smethod_22(string string_0)
	{
		return Path.GetFileNameWithoutExtension(string_0);
	}

	static string smethod_23(string string_0, string string_1)
	{
		return string_0 + string_1;
	}

	static void smethod_24(FileDialog fileDialog_0, string string_0)
	{
		fileDialog_0.FileName = string_0;
	}

	static void smethod_25(IDisposable idisposable_0)
	{
		idisposable_0.Dispose();
	}

	static string smethod_26(Exception exception_0)
	{
		return exception_0.Message;
	}

	static Encoding smethod_27()
	{
		return Encoding.ASCII;
	}

	static Encoding smethod_28()
	{
		return Encoding.Unicode;
	}

	static MemoryStream smethod_29()
	{
		return new MemoryStream();
	}

	static byte[] smethod_30(MemoryStream memoryStream_0)
	{
		return memoryStream_0.ToArray();
	}

	static Process smethod_31(string string_0, string string_1)
	{
		return Process.Start(string_0, string_1);
	}

	static void smethod_32(int int_0)
	{
		Environment.Exit(int_0);
	}

	static void smethod_33(ColorDialog colorDialog_1, Color color_0)
	{
		colorDialog_1.Color = color_0;
	}

	static Color smethod_34(ColorDialog colorDialog_1)
	{
		return colorDialog_1.Color;
	}
}
