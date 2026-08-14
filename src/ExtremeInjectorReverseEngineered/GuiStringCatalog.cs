using System;
using System.Collections.Generic;
using System.Windows.Forms;

internal static class GuiStringCatalog
{
#if MODDED
	internal static List<string> Collect(Form settingsForm)
	{
		HashSet<string> values = new HashSet<string>(StringComparer.Ordinal);
		HashSet<Form> visited = new HashSet<Form>();
		foreach (Form openForm in Application.OpenForms)
		{
			CollectForm(openForm, values, visited);
		}
		CollectForm(settingsForm, values, visited);

		Func<Form>[] factories = new Func<Form>[]
		{
			delegate { return new MainForm(); },
			delegate { return new AboutForm(); },
			delegate { return new DependencyDownloaderForm(); },
			delegate { return new ExportedFunctionsForm(); },
			delegate { return new ManualMapOptionsForm(); },
			delegate { return new ProcessSelectorForm(); },
			delegate { return new ProcessToolsForm(); },
			delegate { return new ScrambleOptionsForm(); }
		};

		foreach (Func<Form> factory in factories)
		{
			Form form = null;
			try
			{
				form = factory();
				CollectForm(form, values, visited);
			}
			catch (Exception exception)
			{
				throw new InvalidOperationException("Could not enumerate all GUI strings from " + factory.Method.ReturnType.Name + ".", exception);
			}
			finally
			{
				if (form != null) form.Dispose();
			}
		}

		List<string> result = new List<string>();
		foreach (string value in values)
		{
			if (!string.Equals(value, ModdedAppearance.Transform(value), StringComparison.Ordinal)) result.Add(value);
		}
		result.Sort(StringComparer.Ordinal);
		return result;
	}

	private static void CollectForm(Form form, HashSet<string> values, HashSet<Form> visited)
	{
		if (form == null || !visited.Add(form)) return;
		CollectControl(form, values);
	}

	private static void CollectControl(Control control, HashSet<string> values)
	{
		// User-entered paths and values are not executable literals. The exact required
		// mod credit remains readable even when every other GUI string is protected.
		if (!(control is TextBoxBase) && !string.Equals(control.Name, "copyrightLabel", StringComparison.Ordinal))
		{
			Add(control.Text, values);
		}

		ComboBox comboBox = control as ComboBox;
		if (comboBox != null)
		{
			foreach (object item in comboBox.Items) Add(comboBox.GetItemText(item), values);
		}

		ListBox listBox = control as ListBox;
		if (listBox != null)
		{
			foreach (object item in listBox.Items) Add(listBox.GetItemText(item), values);
		}

		DataGridView grid = control as DataGridView;
		if (grid != null)
		{
			foreach (DataGridViewColumn column in grid.Columns) Add(column.HeaderText, values);
		}

		ListView listView = control as ListView;
		if (listView != null)
		{
			foreach (ColumnHeader column in listView.Columns) Add(column.Text, values);
			foreach (ListViewItem item in listView.Items)
			{
				foreach (ListViewItem.ListViewSubItem subItem in item.SubItems) Add(subItem.Text, values);
			}
		}

		ToolStrip toolStrip = control as ToolStrip;
		if (toolStrip != null) CollectToolStripItems(toolStrip.Items, values);
		if (control.ContextMenuStrip != null) CollectToolStripItems(control.ContextMenuStrip.Items, values);

		foreach (Control child in control.Controls) CollectControl(child, values);
	}

	private static void CollectToolStripItems(ToolStripItemCollection items, HashSet<string> values)
	{
		foreach (ToolStripItem item in items)
		{
			Add(item.Text, values);
			ToolStripDropDownItem dropDown = item as ToolStripDropDownItem;
			if (dropDown != null) CollectToolStripItems(dropDown.DropDownItems, values);
		}
	}

	private static void Add(string value, HashSet<string> values)
	{
		if (!string.IsNullOrEmpty(value)) values.Add(value);
	}
#else
	internal static List<string> Collect(Form settingsForm) { return new List<string>(); }
#endif
}
