using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using ExtremeInjector;

internal static class ModdedSettingsPanel
{
#if MODDED
	internal static void Attach(SettingsForm form)
	{
		new PanelController(form).Attach();
	}

	private sealed class PanelController
	{
		private readonly SettingsForm form;
		private TextBox backgroundPath;
		private ComboBox backgroundLayout;
		private TextBox protectedTitle;
			private CheckBox replaceO;
			private CheckBox replaceI;
			private CheckBox replaceE;
			private CheckBox replaceA;
			private CheckBox replaceS;
			private CheckBox replaceT;
			private CheckBox useDirectSyscalls;

		private CheckBox enableDebugConsole;

		internal PanelController(SettingsForm form)
		{
			this.form = form;
		}

		internal void Attach()
		{
			form.ClientSize = new Size(710, 565);
			form.button_2.Location = new Point(12, 515);
			form.button_3.Location = new Point(588, 515);

			GroupBox backgroundGroup = new GroupBox
			{
				Location = new Point(396, 12),
				Size = new Size(302, 130),
				Text = "Background Picture"
			};
			backgroundPath = new TextBox { Location = new Point(10, 24), Size = new Size(245, 22), Text = ApplicationSettings.class12_0.class14_0.BackgroundImagePath ?? string.Empty };
			Button browse = new Button { Location = new Point(261, 23), Size = new Size(31, 23), Text = "..." };
			Button clear = new Button { Location = new Point(217, 55), Size = new Size(75, 23), Text = "Clear" };
			backgroundLayout = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(92, 56), Size = new Size(119, 21) };
			backgroundLayout.Items.AddRange(new object[] { "Normal", "Stretch", "Fill", "Fit", "Center", "Tile" });
			backgroundLayout.SelectedIndex = Math.Max(0, Math.Min(5, ApplicationSettings.class12_0.class14_0.BackgroundImageLayout));
			Label layoutLabel = new Label { AutoSize = true, Location = new Point(10, 59), Text = "Layout mode:" };
			Label hint = new Label { AutoSize = false, Location = new Point(10, 86), Size = new Size(282, 34), Text = "The image path and layout are saved in settings.xml." };
			browse.Click += BrowseBackground;
			clear.Click += delegate { backgroundPath.Clear(); };
			backgroundGroup.Controls.AddRange(new Control[] { backgroundPath, browse, layoutLabel, backgroundLayout, clear, hint });

			GroupBox protectionGroup = new GroupBox
			{
				Location = new Point(396, 148),
				Size = new Size(302, 205),
				Text = "Protected Display Strings"
			};
			Label titleLabel = new Label { AutoSize = true, Location = new Point(10, 24), Text = "Window title:" };
			protectedTitle = new TextBox { Location = new Point(87, 21), Size = new Size(205, 22), Text = ApplicationSettings.class12_0.class14_0.ProtectedTitle ?? string.Empty };
			replaceO = CreateRule("O/o → 0", 10, ApplicationSettings.class12_0.class14_0.ReplaceOWithZero);
			replaceI = CreateRule("I/i/L/l → 1", 101, ApplicationSettings.class12_0.class14_0.ReplaceIWithOne);
			replaceE = CreateRule("E/e → 3", 194, ApplicationSettings.class12_0.class14_0.ReplaceEWithThree);
			replaceA = CreateRule("A/a → 4", 10, ApplicationSettings.class12_0.class14_0.ReplaceAWithFour);
			replaceA.Top = 69;
			replaceS = CreateRule("S/s → 5", 101, ApplicationSettings.class12_0.class14_0.ReplaceSWithFive);
			replaceS.Top = 69;
			replaceT = CreateRule("T/t → 7", 194, ApplicationSettings.class12_0.class14_0.ReplaceTWithSeven);
			replaceT.Top = 69;
			Label automaticLabel = new Label
			{
				AutoSize = false,
				Location = new Point(10, 96),
				Size = new Size(282, 43),
				Text = "Every visible caption, menu, tab, list item, and grid header is protected automatically."
			};
			Button protect = new Button { Location = new Point(10, 147), Size = new Size(282, 45), Text = "Protect All GUI Strings && Restart" };
			protect.Click += ProtectAndRestart;
			protectionGroup.Controls.AddRange(new Control[] { titleLabel, protectedTitle, replaceO, replaceI, replaceE, replaceA, replaceS, replaceT, automaticLabel, protect });

			GroupBox nativeCallGroup = new GroupBox
			{
				Location = new Point(12, 363),
				Size = new Size(686, 80),
				Text = "Native Call Backend"
			};
			useDirectSyscalls = new CheckBox
			{
				AutoCheck = true,
				Checked = ApplicationSettings.class12_0.class14_0.UseDirectSyscalls,
				Location = new Point(10, 24),
				Size = new Size(660, 24),
				Text = "Use direct kernel syscalls (x64 only)"
			};
			nativeCallGroup.Controls.Add(useDirectSyscalls);

			form.groupBox_5.Size = new Size(180, 121);
			enableDebugConsole = new CheckBox
			{
				AutoCheck = true,
				AutoSize = false,
				Checked = ApplicationSettings.class12_0.class14_0.EnableDebugConsole,
				Location = new Point(9, 91),
				Size = new Size(162, 22),
				Name = "enableDebugConsoleCheckBox",
				Text = "Enable Debug Console",
				TextAlign = ContentAlignment.MiddleLeft
			};
			enableDebugConsole.CheckedChanged += delegate
			{
				ApplicationSettings.class12_0.class14_0.EnableDebugConsole = enableDebugConsole.Checked;
				ApplicationSettings.Save();
				if (enableDebugConsole.Checked)
				{
					InjectionDebugger.OpenConsole();
					InjectionDebugger.Line("Debug console enabled at runtime.");
				}
				else
				{
					InjectionDebugger.Line("Debug console disabled — further calls will be silent until re-enabled.");
				}
			};
			form.groupBox_5.Controls.Add(enableDebugConsole);

			Button elevateButton = new Button
			{
				Location = new Point(12, 453),
				Size = new Size(686, 50),
				FlatStyle = FlatStyle.Standard,
				TextAlign = ContentAlignment.MiddleCenter,
				Text = string.Empty,
				Font = new Font(SystemFonts.DefaultFont.FontFamily, 10f, FontStyle.Bold)
			};
			bool isElevated = TrustedInstallerElevation.IsElevated();
			elevateButton.Paint += delegate(object sender, PaintEventArgs e)
			{
				Button b = (Button)sender;

				using (Font font = new Font(b.Font.FontFamily, b.Font.SizeInPoints, b.Font.Style))
				using (StringFormat fmt = new StringFormat
				{
					Alignment = StringAlignment.Center,
					LineAlignment = StringAlignment.Center,
					Trimming = StringTrimming.None,
					FormatFlags = StringFormatFlags.NoWrap
				})
				{
					string prefix, accent;
					Color accentColor;
					if (isElevated)
					{
						prefix = "Degrade to ";
						accent = "Administrator";
						accentColor = b.ForeColor;
					}
					else
					{
						prefix = "Elevate to ";
						accent = "TrustedInstaller";
						accentColor = Color.Firebrick;
					}

					SizeF prefixSize = e.Graphics.MeasureString(prefix, font, b.ClientRectangle.Size, fmt);
					SizeF accentSize = e.Graphics.MeasureString(accent, font, b.ClientRectangle.Size, fmt);
					float total = prefixSize.Width + accentSize.Width;
					float startX = (b.Width - total) / 2f;
					float y = (b.Height - Math.Max(prefixSize.Height, accentSize.Height)) / 2f;

					using (Brush fore = new SolidBrush(b.ForeColor))
					{
						e.Graphics.DrawString(prefix, font, fore, new RectangleF(startX, y, prefixSize.Width, prefixSize.Height), fmt);
					}
					using (Brush accentBrush = new SolidBrush(accentColor))
					{
						e.Graphics.DrawString(accent, font, accentBrush, new RectangleF(startX + prefixSize.Width, y, accentSize.Width, accentSize.Height), fmt);
					}
				}
			};
			elevateButton.Click += delegate
			{
				bool ok = isElevated ? TrustedInstallerElevation.Degrade() : TrustedInstallerElevation.Elevate();
				if (!ok)
				{
					MessageBox.Show(form,
						TrustedInstallerElevation.LastError ?? "Unknown error.",
						isElevated ? "Degrade failed" : "TrustedInstaller elevation failed",
						MessageBoxButtons.OK, MessageBoxIcon.Error);
					return;
				}
				Environment.Exit(0);
			};

			form.Controls.Add(backgroundGroup);
			form.Controls.Add(protectionGroup);
			form.Controls.Add(nativeCallGroup);
			form.Controls.Add(elevateButton);
			form.FormClosing += SaveSettings;
		}

		private CheckBox CreateRule(string text, int left, bool value)
		{
			return new CheckBox { AutoSize = true, Checked = value, Location = new Point(left, 47), Text = text };
		}

		private void BrowseBackground(object sender, EventArgs e)
		{
			using (OpenFileDialog dialog = new OpenFileDialog())
			{
				dialog.Filter = "Image Files|*.bmp;*.gif;*.jpg;*.jpeg;*.png;*.tif;*.tiff|All Files|*.*";
				if (dialog.ShowDialog(form) == DialogResult.OK) backgroundPath.Text = dialog.FileName;
			}
		}

		private void SaveSettings(object sender, FormClosingEventArgs e)
		{
			SaveValues(false);
		}

		private void SaveValues(bool transformTitle)
		{
			InjectorOptions options = ApplicationSettings.class12_0.class14_0;
			options.BackgroundImagePath = backgroundPath.Text.Trim();
			options.BackgroundImageLayout = backgroundLayout.SelectedIndex;
			options.ReplaceOWithZero = replaceO.Checked;
			options.ReplaceIWithOne = replaceI.Checked;
			options.ReplaceEWithThree = replaceE.Checked;
			options.ReplaceAWithFour = replaceA.Checked;
			options.ReplaceSWithFive = replaceS.Checked;
			options.ReplaceTWithSeven = replaceT.Checked;
			options.ProtectedTitle = transformTitle ? ModdedAppearance.Transform(protectedTitle.Text) : protectedTitle.Text;
			options.UseDirectSyscalls = useDirectSyscalls.Checked;
			options.EnableDebugConsole = enableDebugConsole != null && enableDebugConsole.Checked;
			ApplicationSettings.Save();
		}

		private void ProtectAndRestart(object sender, EventArgs e)
		{
			if (!replaceO.Checked && !replaceI.Checked && !replaceE.Checked && !replaceA.Checked && !replaceS.Checked && !replaceT.Checked)
			{
				MessageBox.Show(form, "Select at least one character substitution.", "Protected Display Strings", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			try
			{
				SaveValues(true);
				List<string> visibleStrings = GuiStringCatalog.Collect(form);
				if (visibleStrings.Count == 0) throw new InvalidOperationException("No transformable GUI strings were discovered.");
				protectedTitle.Clear();
				ProtectedBuildLauncher.CreateAndRestart(visibleStrings);
			}
			catch (Exception exception)
			{
				MessageBox.Show(form, "Could not create the protected modded executable:\r\n\r\n" + exception.Message, "Protected Display Strings", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}
	}

	private static class ProtectedBuildLauncher
	{
		internal static void CreateAndRestart(IEnumerable<string> targets)
		{
			string outputPath = CreateProtectedCopy(targets);
			Process.Start(new ProcessStartInfo(outputPath) { WorkingDirectory = Path.GetDirectoryName(outputPath), UseShellExecute = true });
			Environment.Exit(0);
		}

		internal static string CreateProtectedCopy(IEnumerable<string> visibleStrings)
		{
			string sourcePath = Assembly.GetExecutingAssembly().Location;
			string protectedDirectory = Path.Combine(Path.GetDirectoryName(sourcePath), "Protected");
			Directory.CreateDirectory(protectedDirectory);
			string outputPath = Path.Combine(protectedDirectory, "BinaModded.exe");
			Class131 protectionOptions = new Class131();
			protectionOptions.method_1(bool_14: true);
			protectionOptions.method_19(bool_14: true);
			protectionOptions.method_5(bool_14: true);
			protectionOptions.method_9(bool_14: true);
			protectionOptions.method_13(bool_14: true);
			using (Class154 module = Class171.smethod_81(Enum39.const_0, sourcePath))
			using (GClass4 output = new GClass4(module, protectionOptions))
			{
				Class171.smethod_95(output);
				using (MemoryStream stream = new MemoryStream())
				{
					Class171.smethod_58(output, stream);
					byte[] image = stream.ToArray();
					ManagedGuiStringRewriter.Rewrite(image, visibleStrings);
					ManagedPayloadWrapperBuilder.BuildExecutable(image, outputPath);
					Array.Clear(image, 0, image.Length);
				}
			}

			Class171.smethod_286(outputPath);
			CopyRuntimeFile(sourcePath, protectedDirectory, "settings.xml");
			return outputPath;
		}

		private static void CopyRuntimeFile(string sourceExecutable, string protectedDirectory, string fileName)
		{
			string source = Path.Combine(Path.GetDirectoryName(sourceExecutable), fileName);
			if (File.Exists(source))
			{
				File.Copy(source, Path.Combine(protectedDirectory, fileName), true);
			}
		}

	}
#else
	internal static void Attach(SettingsForm form) { }
#endif
}
