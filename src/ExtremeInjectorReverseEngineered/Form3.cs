using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Mime;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;
using Ionic.Zip;

internal sealed class Form3 : Form
{
	[CompilerGenerated]
	private sealed class Class35
	{
		public DownloadProgressChangedEventArgs downloadProgressChangedEventArgs_0;

		public Form3 form3_0;

		internal void method_0()
		{
			smethod_1(form3_0.progressBar_0, smethod_0((ProgressChangedEventArgs)downloadProgressChangedEventArgs_0));
			string text = null;
			if (smethod_3((NameValueCollection)smethod_2((WebClient)form3_0.class20_0), Class178.smethod_0(3814)) != null)
			{
				text = smethod_5(smethod_4(smethod_3((NameValueCollection)smethod_2((WebClient)form3_0.class20_0), Class178.smethod_0(3814))));
			}
			if (smethod_6(text))
			{
				text = form3_0.string_2;
			}
			if (smethod_6(text))
			{
				text = smethod_10(smethod_9(smethod_8(smethod_7(form3_0.string_0))));
			}
			smethod_14((Control)form3_0.label_0, smethod_13(new string[7]
			{
				Class178.smethod_0(3843),
				text, smethod_0(3860),
				Class171.smethod_434(smethod_11(downloadProgressChangedEventArgs_0)),
				Class178.smethod_0(3869),
				Class171.smethod_434(smethod_12(downloadProgressChangedEventArgs_0)),
				Class178.smethod_0(3874)
			}));
		}

		static int smethod_0(ProgressChangedEventArgs progressChangedEventArgs_0)
		{
			return progressChangedEventArgs_0.ProgressPercentage;
		}

		static void smethod_1(ProgressBar progressBar_0, int int_0)
		{
			progressBar_0.Value = int_0;
		}

		static WebHeaderCollection smethod_2(WebClient webClient_0)
		{
			return webClient_0.ResponseHeaders;
		}

		static string smethod_3(NameValueCollection nameValueCollection_0, string string_0)
		{
			return nameValueCollection_0[string_0];
		}

		static ContentDisposition smethod_4(string string_0)
		{
			return new ContentDisposition(string_0);
		}

		static string smethod_5(ContentDisposition contentDisposition_0)
		{
			return contentDisposition_0.FileName;
		}

		static bool smethod_6(string string_0)
		{
			return string.IsNullOrEmpty(string_0);
		}

		static Uri smethod_7(string string_0)
		{
			return new Uri(string_0);
		}

		static string smethod_8(Uri uri_0)
		{
			return uri_0.AbsolutePath;
		}

		static string smethod_9(string string_0)
		{
			return Path.GetFileName(string_0);
		}

		static string smethod_10(string string_0)
		{
			return Uri.UnescapeDataString(string_0);
		}

		static long smethod_11(DownloadProgressChangedEventArgs downloadProgressChangedEventArgs_1)
		{
			return downloadProgressChangedEventArgs_1.BytesReceived;
		}

		static long smethod_12(DownloadProgressChangedEventArgs downloadProgressChangedEventArgs_1)
		{
			return downloadProgressChangedEventArgs_1.TotalBytesToReceive;
		}

		static string smethod_13(string[] string_0)
		{
			return string.Concat(string_0);
		}

		static void smethod_14(Control control_0, string string_0)
		{
			control_0.Text = string_0;
		}
	}

	[CompilerGenerated]
	private sealed class Class36
	{
		public DownloadDataCompletedEventArgs downloadDataCompletedEventArgs_0;

		public Form3 form3_0;

		public WaitCallback waitCallback_0;

		internal void method_0()
		{
			if (smethod_0((AsyncCompletedEventArgs)downloadDataCompletedEventArgs_0) != null)
			{
				smethod_3((IWin32Window)form3_0, smethod_2(Class178.smethod_0(3879), smethod_1(smethod_0((AsyncCompletedEventArgs)downloadDataCompletedEventArgs_0))), Class178.smethod_0(599), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				smethod_4((Form)form3_0);
				return;
			}
			smethod_5(form3_0.progressBar_0, 100);
			smethod_6((WaitCallback)delegate
			{
				bool flag = true;
				if (form3_0.bool_0)
				{
					smethod_7((Control)form3_0, (Delegate)(MethodInvoker)delegate
					{
						Form3.smethod_7((Control)form3_0.label_0, Form3.smethod_6(Class178.smethod_0(1847), form3_0.string_2, Class178.smethod_0(1864)));
					});
					try
					{
						string string_ = smethod_10(smethod_8(), smethod_9());
						if (!smethod_11(string_))
						{
							smethod_12(string_);
						}
						string_ = smethod_10(string_, form3_0.string_2);
						smethod_14(string_, smethod_13(downloadDataCompletedEventArgs_0));
						Process process = smethod_15(string_);
						if (process != null)
						{
							smethod_16(process);
							if (smethod_17(process) != 0)
							{
								throw smethod_19(smethod_18((object)Class178.smethod_0(3956), (object)smethod_17(process)));
							}
							smethod_20(100);
							smethod_21(string_);
						}
					}
					catch (Exception exception_)
					{
						smethod_22(smethod_2(Class178.smethod_0(4029), smethod_1(exception_)), Class178.smethod_0(599), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
						flag = false;
					}
				}
				else
				{
					smethod_7((Control)form3_0, (Delegate)(MethodInvoker)delegate
					{
						Form3.smethod_7((Control)form3_0.label_0, Class178.smethod_0(1869));
					});
					MemoryStream memoryStream = smethod_23(smethod_13(downloadDataCompletedEventArgs_0));
					try
					{
						ZipFile val = smethod_24((Stream)memoryStream);
						try
						{
							IEnumerator<ZipEntry> enumerator = smethod_25(val);
							try
							{
								while (smethod_27((IEnumerator)enumerator))
								{
									ZipEntry current = enumerator.Current;
									try
									{
										smethod_26(current, form3_0.string_1, (ExtractExistingFileAction)1);
									}
									catch
									{
									}
								}
							}
							finally
							{
								if (enumerator != null)
								{
									smethod_28((IDisposable)enumerator);
								}
							}
						}
						finally
						{
							if (val != null)
							{
								smethod_28((IDisposable)val);
							}
						}
					}
					finally
					{
						if (memoryStream != null)
						{
							smethod_28((IDisposable)memoryStream);
						}
					}
				}
				if (flag)
				{
					smethod_22(Class178.smethod_0(4102), Class178.smethod_0(599), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				}
				smethod_7((Control)form3_0, (Delegate)new MethodInvoker(form3_0.Close));
			});
		}

		internal void method_1(object object_0)
		{
			bool flag = true;
			if (form3_0.bool_0)
			{
				smethod_7((Control)form3_0, (Delegate)(MethodInvoker)delegate
				{
					Form3.smethod_7((Control)form3_0.label_0, Form3.smethod_6(Class178.smethod_0(1847), form3_0.string_2, Class178.smethod_0(1864)));
				});
				try
				{
					string string_ = smethod_10(smethod_8(), smethod_9());
					if (!smethod_11(string_))
					{
						smethod_12(string_);
					}
					string_ = smethod_10(string_, form3_0.string_2);
					smethod_14(string_, smethod_13(downloadDataCompletedEventArgs_0));
					Process process = smethod_15(string_);
					if (process != null)
					{
						smethod_16(process);
						if (smethod_17(process) != 0)
						{
							throw smethod_19(smethod_18((object)Class178.smethod_0(3956), (object)smethod_17(process)));
						}
						smethod_20(100);
						smethod_21(string_);
					}
				}
				catch (Exception exception_)
				{
					smethod_22(smethod_2(Class178.smethod_0(4029), smethod_1(exception_)), Class178.smethod_0(599), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					flag = false;
				}
			}
			else
			{
				smethod_7((Control)form3_0, (Delegate)(MethodInvoker)delegate
				{
					Form3.smethod_7((Control)form3_0.label_0, Class178.smethod_0(1869));
				});
				MemoryStream memoryStream = smethod_23(smethod_13(downloadDataCompletedEventArgs_0));
				try
				{
					ZipFile val = smethod_24((Stream)memoryStream);
					try
					{
						IEnumerator<ZipEntry> enumerator = smethod_25(val);
						try
						{
							while (smethod_27((IEnumerator)enumerator))
							{
								ZipEntry current = enumerator.Current;
								try
								{
									smethod_26(current, form3_0.string_1, (ExtractExistingFileAction)1);
								}
								catch
								{
								}
							}
						}
						finally
						{
							if (enumerator != null)
							{
								smethod_28((IDisposable)enumerator);
							}
						}
					}
					finally
					{
						if (val != null)
						{
							smethod_28((IDisposable)val);
						}
					}
				}
				finally
				{
					if (memoryStream != null)
					{
						smethod_28((IDisposable)memoryStream);
					}
				}
			}
			if (flag)
			{
				smethod_22(Class178.smethod_0(4102), Class178.smethod_0(599), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
			smethod_7((Control)form3_0, (Delegate)new MethodInvoker(form3_0.Close));
		}

		static Exception smethod_0(AsyncCompletedEventArgs asyncCompletedEventArgs_0)
		{
			return asyncCompletedEventArgs_0.Error;
		}

		static string smethod_1(Exception exception_0)
		{
			return exception_0.Message;
		}

		static string smethod_2(string string_0, string string_1)
		{
			return string_0 + string_1;
		}

		static DialogResult smethod_3(IWin32Window iwin32Window_0, string string_0, string string_1, MessageBoxButtons messageBoxButtons_0, MessageBoxIcon messageBoxIcon_0)
		{
			return MessageBox.Show(iwin32Window_0, string_0, string_1, messageBoxButtons_0, messageBoxIcon_0);
		}

		static void smethod_4(Form form_0)
		{
			form_0.Close();
		}

		static void smethod_5(ProgressBar progressBar_0, int int_0)
		{
			progressBar_0.Value = int_0;
		}

		static bool smethod_6(WaitCallback waitCallback_1)
		{
			return ThreadPool.QueueUserWorkItem(waitCallback_1);
		}

		static object smethod_7(Control control_0, Delegate delegate_0)
		{
			return control_0.Invoke(delegate_0);
		}

		static string smethod_8()
		{
			return Path.GetTempPath();
		}

		static string smethod_9()
		{
			return Path.GetRandomFileName();
		}

		static string smethod_10(string string_0, string string_1)
		{
			return Path.Combine(string_0, string_1);
		}

		static bool smethod_11(string string_0)
		{
			return Directory.Exists(string_0);
		}

		static DirectoryInfo smethod_12(string string_0)
		{
			return Directory.CreateDirectory(string_0);
		}

		static byte[] smethod_13(DownloadDataCompletedEventArgs downloadDataCompletedEventArgs_1)
		{
			return downloadDataCompletedEventArgs_1.Result;
		}

		static void smethod_14(string string_0, byte[] byte_0)
		{
			File.WriteAllBytes(string_0, byte_0);
		}

		static Process smethod_15(string string_0)
		{
			return Process.Start(string_0);
		}

		static void smethod_16(Process process_0)
		{
			process_0.WaitForExit();
		}

		static int smethod_17(Process process_0)
		{
			return process_0.ExitCode;
		}

		static string smethod_18(object object_0, object object_1)
		{
			return string.Concat(object_0, object_1);
		}

		static Exception smethod_19(string string_0)
		{
			return new Exception(string_0);
		}

		static void smethod_20(int int_0)
		{
			Thread.Sleep(int_0);
		}

		static void smethod_21(string string_0)
		{
			File.Delete(string_0);
		}

		static DialogResult smethod_22(string string_0, string string_1, MessageBoxButtons messageBoxButtons_0, MessageBoxIcon messageBoxIcon_0)
		{
			return MessageBox.Show(string_0, string_1, messageBoxButtons_0, messageBoxIcon_0);
		}

		static MemoryStream smethod_23(byte[] byte_0)
		{
			return new MemoryStream(byte_0);
		}

		static ZipFile smethod_24(Stream stream_0)
		{
			return ZipFile.Read(stream_0);
		}

		static IEnumerator<ZipEntry> smethod_25(ZipFile zipFile_0)
		{
			return zipFile_0.GetEnumerator();
		}

		static void smethod_26(ZipEntry zipEntry_0, string string_0, ExtractExistingFileAction extractExistingFileAction_0)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			zipEntry_0.Extract(string_0, extractExistingFileAction_0);
		}

		static bool smethod_27(IEnumerator ienumerator_0)
		{
			return ienumerator_0.MoveNext();
		}

		static void smethod_28(IDisposable idisposable_0)
		{
			idisposable_0.Dispose();
		}
	}

	internal bool bool_0;

	internal string string_0;

	internal string string_1;

	internal string string_2;

	private Class20 class20_0 = new Class20();

	private IContainer icontainer_0;

	internal Label label_0;

	internal ProgressBar progressBar_0;

	public Form3()
	{
		Class171.smethod_113(this);
		smethod_0((WebClient)class20_0, new DownloadDataCompletedEventHandler(method_1));
		smethod_1((WebClient)class20_0, new DownloadProgressChangedEventHandler(method_0));
	}

	private void method_0(object sender, DownloadProgressChangedEventArgs e)
	{
		smethod_2((Control)this, (Delegate)(MethodInvoker)delegate
		{
			Class35.smethod_1(progressBar_0, Class35.smethod_0((ProgressChangedEventArgs)e));
			string text = null;
			if (Class35.smethod_3((NameValueCollection)Class35.smethod_2((WebClient)class20_0), Class178.smethod_0(3814)) != null)
			{
				text = Class35.smethod_5(Class35.smethod_4(Class35.smethod_3((NameValueCollection)Class35.smethod_2((WebClient)class20_0), Class178.smethod_0(3814))));
			}
			if (Class35.smethod_6(text))
			{
				text = string_2;
			}
			if (Class35.smethod_6(text))
			{
				text = Class35.smethod_10(Class35.smethod_9(Class35.smethod_8(Class35.smethod_7(string_0))));
			}
			Class35.smethod_14((Control)label_0, Class35.smethod_13(new string[7]
			{
				Class178.smethod_0(3843),
				text, smethod_0(3860),
				Class171.smethod_434(Class35.smethod_11(e)),
				Class178.smethod_0(3869),
				Class171.smethod_434(Class35.smethod_12(e)),
				Class178.smethod_0(3874)
			}));
		});
	}

	private void method_1(object sender, DownloadDataCompletedEventArgs e)
	{
		smethod_2((Control)this, (Delegate)(MethodInvoker)delegate
		{
			if (Class36.smethod_0((AsyncCompletedEventArgs)e) != null)
			{
				Class36.smethod_3((IWin32Window)this, Class36.smethod_2(Class178.smethod_0(3879), Class36.smethod_1(Class36.smethod_0((AsyncCompletedEventArgs)e))), Class178.smethod_0(599), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				Class36.smethod_4((Form)this);
			}
			else
			{
				Class36.smethod_5(progressBar_0, 100);
				Class36.smethod_6((WaitCallback)delegate
				{
					bool flag = true;
					if (bool_0)
					{
						Class36.smethod_7((Control)this, (Delegate)(MethodInvoker)delegate
						{
							smethod_7((Control)label_0, smethod_6(Class178.smethod_0(1847), string_2, Class178.smethod_0(1864)));
						});
						try
						{
							string text = Class36.smethod_10(Class36.smethod_8(), Class36.smethod_9());
							if (!Class36.smethod_11(text))
							{
								Class36.smethod_12(text);
							}
							text = Class36.smethod_10(text, string_2);
							Class36.smethod_14(text, Class36.smethod_13(e));
							Process process = Class36.smethod_15(text);
							if (process != null)
							{
								Class36.smethod_16(process);
								if (Class36.smethod_17(process) != 0)
								{
									throw Class36.smethod_19(Class36.smethod_18((object)Class178.smethod_0(3956), (object)Class36.smethod_17(process)));
								}
								Class36.smethod_20(100);
								Class36.smethod_21(text);
							}
						}
						catch (Exception exception_)
						{
							Class36.smethod_22(Class36.smethod_2(Class178.smethod_0(4029), Class36.smethod_1(exception_)), Class178.smethod_0(599), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
							flag = false;
						}
					}
					else
					{
						Class36.smethod_7((Control)this, (Delegate)(MethodInvoker)delegate
						{
							smethod_7((Control)label_0, Class178.smethod_0(1869));
						});
						MemoryStream memoryStream = Class36.smethod_23(Class36.smethod_13(e));
						try
						{
							ZipFile val = Class36.smethod_24((Stream)memoryStream);
							try
							{
								IEnumerator<ZipEntry> enumerator = Class36.smethod_25(val);
								try
								{
									while (Class36.smethod_27((IEnumerator)enumerator))
									{
										ZipEntry current = enumerator.Current;
										try
										{
											Class36.smethod_26(current, string_1, (ExtractExistingFileAction)1);
										}
										catch
										{
										}
									}
								}
								finally
								{
									if (enumerator != null)
									{
										Class36.smethod_28((IDisposable)enumerator);
									}
								}
							}
							finally
							{
								if (val != null)
								{
									Class36.smethod_28((IDisposable)val);
								}
							}
						}
						finally
						{
							if (memoryStream != null)
							{
								Class36.smethod_28((IDisposable)memoryStream);
							}
						}
					}
					if (flag)
					{
						Class36.smethod_22(Class178.smethod_0(4102), Class178.smethod_0(599), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					}
					Class36.smethod_7((Control)this, (Delegate)new MethodInvoker(base.Close));
				});
			}
		});
	}

	internal void method_2(object sender, EventArgs e)
	{
		smethod_3((WaitCallback)delegate
		{
			if (bool_0)
			{
				bool flag = false;
				try
				{
					string string_ = smethod_8(string_0, Class178.smethod_0(1902), Class178.smethod_0(1915));
					IEnumerator enumerator = smethod_11(smethod_10(smethod_9((WebClient)class20_0, string_), Class178.smethod_0(1936)));
					try
					{
						while (smethod_19(enumerator))
						{
							string string_2 = smethod_15((Capture)smethod_14(smethod_13((Match)smethod_12(enumerator)), Class178.smethod_0(1969)));
							if (smethod_16(string_2, this.string_2, StringComparison.OrdinalIgnoreCase) != -1)
							{
								flag = true;
								smethod_18((WebClient)class20_0, smethod_17(string_2));
								break;
							}
						}
					}
					finally
					{
						if (enumerator is IDisposable idisposable_)
						{
							smethod_5(idisposable_);
						}
					}
				}
				catch
				{
				}
				if (!flag)
				{
					smethod_20(smethod_6(Class178.smethod_0(1978), this.string_2, Class178.smethod_0(2023)), Class178.smethod_0(599), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					smethod_21(string_0);
				}
			}
			else
			{
				smethod_18((WebClient)class20_0, smethod_17(string_0));
			}
		});
	}

	internal void method_3(object sender, FormClosingEventArgs e)
	{
		smethod_4((WebClient)class20_0);
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && icontainer_0 != null)
		{
			smethod_5((IDisposable)icontainer_0);
		}
		Dispose(disposing);
	}

	[CompilerGenerated]
	private void method_4()
	{
		smethod_7((Control)label_0, smethod_6(Class178.smethod_0(1847), string_2, Class178.smethod_0(1864)));
	}

	[CompilerGenerated]
	private void method_5()
	{
		smethod_7((Control)label_0, Class178.smethod_0(1869));
	}

	[CompilerGenerated]
	private void method_6(object object_0)
	{
		if (bool_0)
		{
			bool flag = false;
			try
			{
				string string_ = smethod_8(string_0, Class178.smethod_0(1902), Class178.smethod_0(1915));
				IEnumerator enumerator = smethod_11(smethod_10(smethod_9((WebClient)class20_0, string_), Class178.smethod_0(1936)));
				try
				{
					while (smethod_19(enumerator))
					{
						string string_2 = smethod_15((Capture)smethod_14(smethod_13((Match)smethod_12(enumerator)), Class178.smethod_0(1969)));
						if (smethod_16(string_2, this.string_2, StringComparison.OrdinalIgnoreCase) != -1)
						{
							flag = true;
							smethod_18((WebClient)class20_0, smethod_17(string_2));
							break;
						}
					}
				}
				finally
				{
					if (enumerator is IDisposable idisposable_)
					{
						smethod_5(idisposable_);
					}
				}
			}
			catch
			{
			}
			if (!flag)
			{
				smethod_20(smethod_6(Class178.smethod_0(1978), this.string_2, Class178.smethod_0(2023)), Class178.smethod_0(599), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				smethod_21(string_0);
			}
		}
		else
		{
			smethod_18((WebClient)class20_0, smethod_17(string_0));
		}
	}

	static void smethod_0(WebClient webClient_0, DownloadDataCompletedEventHandler downloadDataCompletedEventHandler_0)
	{
		webClient_0.DownloadDataCompleted += downloadDataCompletedEventHandler_0;
	}

	static void smethod_1(WebClient webClient_0, DownloadProgressChangedEventHandler downloadProgressChangedEventHandler_0)
	{
		webClient_0.DownloadProgressChanged += downloadProgressChangedEventHandler_0;
	}

	static object smethod_2(Control control_0, Delegate delegate_0)
	{
		return control_0.Invoke(delegate_0);
	}

	static bool smethod_3(WaitCallback waitCallback_0)
	{
		return ThreadPool.QueueUserWorkItem(waitCallback_0);
	}

	static void smethod_4(WebClient webClient_0)
	{
		webClient_0.CancelAsync();
	}

	static void smethod_5(IDisposable idisposable_0)
	{
		idisposable_0.Dispose();
	}

	static string smethod_6(string string_3, string string_4, string string_5)
	{
		return string_3 + string_4 + string_5;
	}

	static void smethod_7(Control control_0, string string_3)
	{
		control_0.Text = string_3;
	}

	static string smethod_8(string string_3, string string_4, string string_5)
	{
		return string_3.Replace(string_4, string_5);
	}

	static string smethod_9(WebClient webClient_0, string string_3)
	{
		return webClient_0.DownloadString(string_3);
	}

	static MatchCollection smethod_10(string string_3, string string_4)
	{
		return Regex.Matches(string_3, string_4);
	}

	static IEnumerator smethod_11(MatchCollection matchCollection_0)
	{
		return matchCollection_0.GetEnumerator();
	}

	static object smethod_12(IEnumerator ienumerator_0)
	{
		return ienumerator_0.Current;
	}

	static GroupCollection smethod_13(Match match_0)
	{
		return match_0.Groups;
	}

	static Group smethod_14(GroupCollection groupCollection_0, string string_3)
	{
		return groupCollection_0[string_3];
	}

	static string smethod_15(Capture capture_0)
	{
		return capture_0.Value;
	}

	static int smethod_16(string string_3, string string_4, StringComparison stringComparison_0)
	{
		return string_3.IndexOf(string_4, stringComparison_0);
	}

	static Uri smethod_17(string string_3)
	{
		return new Uri(string_3);
	}

	static void smethod_18(WebClient webClient_0, Uri uri_0)
	{
		webClient_0.DownloadDataAsync(uri_0);
	}

	static bool smethod_19(IEnumerator ienumerator_0)
	{
		return ienumerator_0.MoveNext();
	}

	static DialogResult smethod_20(string string_3, string string_4, MessageBoxButtons messageBoxButtons_0, MessageBoxIcon messageBoxIcon_0)
	{
		return MessageBox.Show(string_3, string_4, messageBoxButtons_0, messageBoxIcon_0);
	}

	static Process smethod_21(string string_3)
	{
		return Process.Start(string_3);
	}
}
