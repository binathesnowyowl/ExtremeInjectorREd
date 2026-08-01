using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

internal static class ModdedAppearance
{
#if MODDED
	private static readonly object BackgroundLock = new object();
	private static Image cachedBackground;
	private static string cachedBackgroundPath;
	private static DateTime cachedBackgroundWriteTime;

	internal static void Apply(Form form)
	{
		if (form == null)
		{
			return;
		}

		ApplyWindowTitle(form);
	}

	internal static void ApplyWindowTitle(Form form)
	{
		InjectorOptions options = ApplicationSettings.class12_0.class14_0;
		if (form is MainForm && !string.IsNullOrEmpty(options.ProtectedTitle))
		{
			form.Text = options.ProtectedTitle;
		}
	}

	internal static void ApplyAboutCredit(AboutForm form)
	{
		form.ClientSize = new Size(570, form.ClientSize.Height);
		form.panel_0.Width = 574;
		form.label_2.Left = (form.ClientSize.Width - form.label_2.Width) / 2;
		form.label_3.Left = (form.ClientSize.Width - form.label_3.Width) / 2;
		form.linkLabel_0.Left = (form.ClientSize.Width - form.linkLabel_0.Width) / 2;
		form.label_4.Width = form.ClientSize.Width;
		form.label_4.Text = "Copyright © 2011-2017 master131 | RE by HUTAOSHUSBAND | Modded by Bina The Snowy Owl (binathesnowyowl)";
	}

	internal static void ApplyVersionSuffix(Label label)
	{
		if (label != null && !label.Text.EndsWith("-modded", StringComparison.OrdinalIgnoreCase))
		{
			label.Text += "-modded";
		}
	}

	internal static string Transform(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return value;
		}

		InjectorOptions options = ApplicationSettings.class12_0.class14_0;
		char[] transformed = value.ToCharArray();
		for (int index = 0; index < transformed.Length; index++)
		{
			char character = transformed[index];
			if (options.ReplaceOWithZero && (character == 'O' || character == 'o')) transformed[index] = '0';
			else if (options.ReplaceIWithOne && (character == 'I' || character == 'i' || character == 'L' || character == 'l')) transformed[index] = '1';
			else if (options.ReplaceEWithThree && (character == 'E' || character == 'e')) transformed[index] = '3';
			else if (options.ReplaceAWithFour && (character == 'A' || character == 'a')) transformed[index] = '4';
			else if (options.ReplaceSWithFive && (character == 'S' || character == 's')) transformed[index] = '5';
			else if (options.ReplaceTWithSeven && (character == 'T' || character == 't')) transformed[index] = '7';
		}
		return new string(transformed);
	}

	internal static bool DrawBackground(Graphics graphics, Rectangle bounds)
	{
		InjectorOptions options = ApplicationSettings.class12_0.class14_0;
		Image image = GetBackground(options.BackgroundImagePath);
		if (image == null || bounds.Width <= 0 || bounds.Height <= 0)
		{
			return false;
		}

		graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
		switch (options.BackgroundImageLayout)
		{
			case 1:
				graphics.DrawImage(image, bounds);
				break;
			case 2:
				DrawScaled(graphics, image, bounds, true);
				break;
			case 3:
				DrawScaled(graphics, image, bounds, false);
				break;
			case 4:
				graphics.DrawImageUnscaled(image, bounds.X + (bounds.Width - image.Width) / 2, bounds.Y + (bounds.Height - image.Height) / 2);
				break;
			case 5:
				using (TextureBrush brush = new TextureBrush(image, WrapMode.Tile))
				{
					graphics.FillRectangle(brush, bounds);
				}
				break;
			default:
				graphics.DrawImageUnscaled(image, bounds.Location);
				break;
		}
		return true;
	}

	private static Image GetBackground(string path)
	{
		if (string.IsNullOrEmpty(path) || !File.Exists(path))
		{
			return null;
		}

		DateTime writeTime = File.GetLastWriteTimeUtc(path);
		lock (BackgroundLock)
		{
			if (cachedBackground != null && string.Equals(cachedBackgroundPath, path, StringComparison.OrdinalIgnoreCase) && cachedBackgroundWriteTime == writeTime)
			{
				return cachedBackground;
			}

			try
			{
				using (FileStream stream = File.Open(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
				using (Image source = Image.FromStream(stream))
				{
					Image replacement = new Bitmap(source);
					if (cachedBackground != null) cachedBackground.Dispose();
					cachedBackground = replacement;
					cachedBackgroundPath = path;
					cachedBackgroundWriteTime = writeTime;
				}
			}
			catch (ArgumentException)
			{
				return null;
			}
			catch (IOException)
			{
				return null;
			}
			return cachedBackground;
		}
	}

	private static void DrawScaled(Graphics graphics, Image image, Rectangle bounds, bool fill)
	{
		double widthScale = (double)bounds.Width / image.Width;
		double heightScale = (double)bounds.Height / image.Height;
		double scale = fill ? Math.Max(widthScale, heightScale) : Math.Min(widthScale, heightScale);
		int width = Math.Max(1, (int)Math.Round(image.Width * scale));
		int height = Math.Max(1, (int)Math.Round(image.Height * scale));
		Rectangle destination = new Rectangle(bounds.X + (bounds.Width - width) / 2, bounds.Y + (bounds.Height - height) / 2, width, height);
		graphics.DrawImage(image, destination);
	}
#else
	internal static void Apply(Form form) { }
	internal static void ApplyWindowTitle(Form form) { }
	internal static void ApplyAboutCredit(AboutForm form) { }
	internal static void ApplyVersionSuffix(Label label) { }
	internal static bool DrawBackground(Graphics graphics, Rectangle bounds) { return false; }
#endif
}
