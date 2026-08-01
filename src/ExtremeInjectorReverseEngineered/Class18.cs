using System;
using System.Diagnostics;
using System.Reflection;
using System.Windows.Forms;

internal static class Program
{
	internal static bool bool_0;

	[STAThread]
	private static void Main(string[] args)
	{
		Class171.smethod_28();
		Class171.smethod_190();
		Class171.smethod_354();
		if (!Class171.smethod_267() && Class171.smethod_69())
		{
			ProcessStartInfo startInfo = new ProcessStartInfo(Assembly.GetExecutingAssembly().Location)
			{
				Verb = "runas",
				UseShellExecute = true
			};
			try
			{
				Process.Start(startInfo);
				Environment.Exit(0);
			}
			catch (Exception)
			{
			}
		}
		Application.EnableVisualStyles();
		Application.SetCompatibleTextRenderingDefault(defaultValue: false);
		MainForm mainForm = new MainForm();
		if (args.Length == 1)
		{
			Class171.smethod_349(args);
		}
		Application.Run(mainForm);
	}
}
