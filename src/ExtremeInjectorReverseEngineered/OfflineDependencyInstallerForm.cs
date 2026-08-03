#if MODDED
using System;
using System.ComponentModel;
using System.IO;
using System.Windows.Forms;

internal sealed class DependencyDownloaderForm : Form
{
	internal bool bool_0;

	internal string string_0;

	internal string string_1;

	internal string string_2;

	private bool operationStarted;

	private IContainer icontainer_0;

	internal Label label_0;

	internal ProgressBar progressBar_0;

	public DependencyDownloaderForm()
	{
		Class171.smethod_113(this);
		ModdedAppearance.Apply(this);
	}

	internal void method_2(object sender, EventArgs e)
	{
		if (operationStarted)
		{
			return;
		}

		operationStarted = true;
		BeginInvoke(new MethodInvoker(InstallFromLocalPackage));
	}

	internal void method_3(object sender, FormClosingEventArgs e)
	{
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && icontainer_0 != null)
		{
			icontainer_0.Dispose();
		}
		base.Dispose(disposing);
	}

	private void InstallFromLocalPackage()
	{
		try
		{
			if (bool_0)
			{
				SelectOfflineInstaller();
			}
			else
			{
				SelectAndCopyDependency();
			}
		}
		catch (Exception exception)
		{
			MessageBox.Show(this, "The local dependency could not be installed:\r\n\r\n" + exception.Message, "Extreme Injector v3", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		}
		finally
		{
			Close();
		}
	}

	private void SelectOfflineInstaller()
	{
		label_0.Text = "Select a previously downloaded offline installer...";

		using (OpenFileDialog dialog = new OpenFileDialog())
		{
			dialog.Title = "Select offline installer for " + string_0;
			dialog.CheckFileExists = true;
			dialog.CheckPathExists = true;
			dialog.Multiselect = false;
			dialog.FileName = string_2;
			dialog.Filter = "Offline installer (*.exe)|*.exe|All files (*.*)|*.*";

			if (dialog.ShowDialog(this) != DialogResult.OK)
			{
				return;
			}

			string selectedPath = ValidateLocalPath(dialog.FileName);
			if (!string.Equals(Path.GetExtension(selectedPath), ".exe", StringComparison.OrdinalIgnoreCase))
			{
				throw new InvalidOperationException("Select a local .exe installer.");
			}
			if (string.Equals(Path.GetFileName(selectedPath), "dxwebsetup.exe", StringComparison.OrdinalIgnoreCase))
			{
				throw new InvalidOperationException("dxwebsetup.exe is a web installer. Select DXSETUP.exe from the offline DirectX End-User Runtimes package instead.");
			}

			progressBar_0.Value = 100;
			MessageBox.Show(this,
				"Selected local installer:\r\n\r\n" + selectedPath +
				"\r\n\r\nFor strict offline operation, Extreme Injector will not launch external installers. Close Extreme Injector, run this trusted offline installer manually, then reopen Extreme Injector and retry the injection.",
				"Run Offline Installer Manually", MessageBoxButtons.OK, MessageBoxIcon.Information);
		}
	}

	private void SelectAndCopyDependency()
	{
		if (string.IsNullOrEmpty(string_0) || string.IsNullOrEmpty(string_1))
		{
			throw new InvalidOperationException("The required dependency name or destination path is missing.");
		}

		label_0.Text = "Select the manually downloaded dependency file...";
		using (OpenFileDialog dialog = new OpenFileDialog())
		{
			dialog.Title = "Select " + string_0;
			dialog.CheckFileExists = true;
			dialog.CheckPathExists = true;
			dialog.Multiselect = false;
			dialog.FileName = string_0;
			dialog.Filter = "Required dependency (" + string_0 + ")|" + string_0 + "|DLL files (*.dll)|*.dll";

			if (dialog.ShowDialog(this) != DialogResult.OK)
			{
				return;
			}

			string selectedPath = ValidateLocalPath(dialog.FileName);
			if (!string.Equals(Path.GetFileName(selectedPath), string_0, StringComparison.OrdinalIgnoreCase))
			{
				throw new InvalidOperationException("The selected file must be named " + string_0 + ".");
			}
			CopyValidatedDependency(selectedPath);
		}

		progressBar_0.Value = 100;
		MessageBox.Show(this, string_0 + " was installed from the local file. Retry the injection.", "Extreme Injector v3", MessageBoxButtons.OK, MessageBoxIcon.Information);
	}

	private void CopyValidatedDependency(string selectedPath)
	{
		string destinationDirectory = NormalizeDirectory(string_1);
		string system32Directory = NormalizeDirectory(Class127.string_1);
		string sysWow64Directory = NormalizeDirectory(Class127.string_2);
		bool expectedX86;
		if (string.Equals(destinationDirectory, sysWow64Directory, StringComparison.OrdinalIgnoreCase))
		{
			expectedX86 = true;
		}
		else if (string.Equals(destinationDirectory, system32Directory, StringComparison.OrdinalIgnoreCase))
		{
			expectedX86 = !Class127.bool_0;
		}
		else
		{
			throw new InvalidOperationException("The dependency destination is not a Windows system directory.");
		}

		string destinationPath = Path.GetFullPath(Path.Combine(destinationDirectory, string_0));
		using (FileStream source = new FileStream(selectedPath, FileMode.Open, FileAccess.Read, FileShare.Read))
		{
			ValidateNativeDependencyImage(source, expectedX86);
			if (string.Equals(selectedPath, destinationPath, StringComparison.OrdinalIgnoreCase))
			{
				return;
			}

			Directory.CreateDirectory(destinationDirectory);
			string stagingPath = Path.Combine(destinationDirectory, ".ExtremeInjector-" + Guid.NewGuid().ToString("N") + ".tmp");
			try
			{
				using (FileStream staging = new FileStream(stagingPath, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, FileOptions.WriteThrough))
				{
					source.Position = 0L;
					source.CopyTo(staging);
					staging.Flush(true);
				}

				if (File.Exists(destinationPath))
				{
					File.Replace(stagingPath, destinationPath, null, true);
				}
				else
				{
					File.Move(stagingPath, destinationPath);
				}
			}
			finally
			{
				if (File.Exists(stagingPath))
				{
					File.Delete(stagingPath);
				}
			}
		}
	}

	private static void ValidateNativeDependencyImage(FileStream stream, bool expectedX86)
	{
		if (stream.Length < 64L)
		{
			throw new InvalidOperationException("The selected dependency is not a valid Windows PE DLL.");
		}

		stream.Position = 0L;
		if (ReadUInt16(stream) != 23117)
		{
			throw new InvalidOperationException("The selected dependency is not a valid Windows PE DLL.");
		}
		stream.Position = 60L;
		uint peOffset = ReadUInt32(stream);
		if (peOffset > stream.Length - 24L)
		{
			throw new InvalidOperationException("The selected dependency has an invalid PE header offset.");
		}

		stream.Position = peOffset;
		if (ReadUInt32(stream) != 17744u)
		{
			throw new InvalidOperationException("The selected dependency has an invalid PE signature.");
		}
		ushort machine = ReadUInt16(stream);
		ushort expectedMachine = expectedX86 ? (ushort)332 : (ushort)34404;
		if (machine != expectedMachine)
		{
			throw new InvalidOperationException("The selected dependency has PE machine 0x" + machine.ToString("X4") +
				", but this target requires " + (expectedX86 ? "I386 (32-bit)" : "AMD64 (64-bit)") + ". Nothing was copied.");
		}

		stream.Position = peOffset + 20L;
		ushort optionalHeaderSize = ReadUInt16(stream);
		ushort characteristics = ReadUInt16(stream);
		if ((characteristics & 8192) == 0)
		{
			throw new InvalidOperationException("The selected PE image is not marked as a DLL. Nothing was copied.");
		}

		long optionalHeaderOffset = peOffset + 24L;
		long optionalHeaderEnd = optionalHeaderOffset + optionalHeaderSize;
		if (optionalHeaderEnd > stream.Length)
		{
			throw new InvalidOperationException("The selected dependency has a truncated optional header.");
		}
		stream.Position = optionalHeaderOffset;
		ushort optionalHeaderMagic = ReadUInt16(stream);
		ushort expectedMagic = expectedX86 ? (ushort)267 : (ushort)523;
		if (optionalHeaderMagic != expectedMagic)
		{
			throw new InvalidOperationException("The selected dependency has an inconsistent PE architecture. Nothing was copied.");
		}

		long directoryCountOffset = optionalHeaderOffset + (expectedX86 ? 92L : 108L);
		long dataDirectoriesOffset = optionalHeaderOffset + (expectedX86 ? 96L : 112L);
		if (directoryCountOffset + 4L > optionalHeaderEnd)
		{
			throw new InvalidOperationException("The selected dependency has an incomplete PE optional header.");
		}
		stream.Position = directoryCountOffset;
		uint directoryCount = ReadUInt32(stream);
		if (directoryCount > 14u)
		{
			long clrDirectoryOffset = dataDirectoriesOffset + 112L;
			if (clrDirectoryOffset + 8L > optionalHeaderEnd)
			{
				throw new InvalidOperationException("The selected dependency has an incomplete PE data directory.");
			}
			stream.Position = clrDirectoryOffset;
			if (ReadUInt32(stream) != 0u || ReadUInt32(stream) != 0u)
			{
				throw new InvalidOperationException("Managed CLR images cannot be installed as native runtime dependencies. Nothing was copied.");
			}
		}
	}

	private static ushort ReadUInt16(Stream stream)
	{
		int low = stream.ReadByte();
		int high = stream.ReadByte();
		if (low < 0 || high < 0)
		{
			throw new EndOfStreamException();
		}
		return (ushort)(low | high << 8);
	}

	private static uint ReadUInt32(Stream stream)
	{
		uint low = ReadUInt16(stream);
		uint high = ReadUInt16(stream);
		return low | high << 16;
	}

	private static string ValidateLocalPath(string path)
	{
		string fullPath = Path.GetFullPath(path);
		if (fullPath.StartsWith("\\\\", StringComparison.Ordinal))
		{
			throw new InvalidOperationException("Select a file on a local drive. Network paths are disabled in the MODDED build.");
		}

		string root = Path.GetPathRoot(fullPath);
		if (string.IsNullOrEmpty(root) || new DriveInfo(root).DriveType == DriveType.Network)
		{
			throw new InvalidOperationException("Select a file on a local drive. Network paths are disabled in the MODDED build.");
		}

		string currentPath = fullPath;
		while (!string.IsNullOrEmpty(currentPath) && !string.Equals(NormalizeDirectory(currentPath), NormalizeDirectory(root), StringComparison.OrdinalIgnoreCase))
		{
			FileAttributes attributes = File.GetAttributes(currentPath);
			if ((attributes & (FileAttributes.ReparsePoint | FileAttributes.Offline)) != 0)
			{
				throw new InvalidOperationException("Select a fully local file that is not a network, cloud-placeholder, or reparse-point path.");
			}
			currentPath = Path.GetDirectoryName(currentPath);
		}
		return fullPath;
	}

	private static string NormalizeDirectory(string path)
	{
		return Path.GetFullPath(path).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
	}
}
#endif
