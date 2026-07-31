using System.CodeDom.Compiler;
using System.Configuration;
using System.Runtime.CompilerServices;

namespace ExtremeInjector.Properties
{
	[GeneratedCode("Microsoft.VisualStudio.Editors.SettingsDesigner.SettingsSingleFileGenerator", "12.0.0.0")]
	[CompilerGenerated]
	internal sealed class Settings : ApplicationSettingsBase
	{
		private static Settings settings_0 = (Settings)smethod_0((SettingsBase)new Settings());

		public static Settings Default
		{
			get
			{
				return settings_0;
			}
		}

		static SettingsBase smethod_0(SettingsBase settingsBase_0)
		{
			return SettingsBase.Synchronized(settingsBase_0);
		}
	}
}
