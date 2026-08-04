using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

internal static class InjectionDebugger
{
	[Conditional("MODDED")]
	internal static void OpenConsole()
	{
#if MODDED
		Impl.Open();
#endif
	}

	[Conditional("MODDED")]
	internal static void CloseConsole()
	{
#if MODDED
		Impl.Close();
#endif
	}

	[Conditional("MODDED")]
	internal static void Section(string title)
	{
#if MODDED
		Impl.WriteSection(title);
#endif
	}

	[Conditional("MODDED")]
	internal static void Line(string message)
	{
#if MODDED
		Impl.WriteLine(message);
#endif
	}

	[Conditional("MODDED")]
	internal static void Line(string format, params object[] args)
	{
#if MODDED
		Impl.WriteLine(string.Format(format, args));
#endif
	}

	[Conditional("MODDED")]
	internal static void Detail(string label, object value)
	{
#if MODDED
		Impl.WriteDetail(label, value);
#endif
	}

	[Conditional("MODDED")]
	internal static void Failure(string stage, Exception exception)
	{
#if MODDED
		Impl.WriteFailure(stage, exception);
#endif
	}

	[Conditional("MODDED")]
	internal static void Indent()
	{
#if MODDED
		Impl.PushIndent();
#endif
	}

	[Conditional("MODDED")]
	internal static void Outdent()
	{
#if MODDED
		Impl.PopIndent();
#endif
	}

#if MODDED
	private static class Impl
	{
		private static readonly object _lock = new object();
		private static int _depth;
		private static bool _open;

		internal static void Open()
		{
			lock (_lock)
			{
				if (_open) return;
				if (!NativeMethods.AllocConsole())
				{
					NativeMethods.AttachConsole(-1);
				}
				_open = true;

				try
				{
					Console.Title = "Extreme Injector Modded — Debug Console";
					Console.SetWindowSize(Math.Min(140, Console.LargestWindowWidth),
										  Math.Min(45, Console.LargestWindowHeight));
					Console.BufferWidth = Math.Max(Console.BufferWidth, 512);
				}
				catch
				{
				}

				Console.ForegroundColor = ConsoleColor.Cyan;
				Console.WriteLine("════════════════════════════════════════════════════════════════");
				Console.WriteLine(" Extreme Injector Modded — Debug Console");
				Console.WriteLine(" Injection calls and options are mirrored here verbatim.");
				Console.WriteLine("════════════════════════════════════════════════════════════════");
				Console.ResetColor();
			}
		}

		internal static void Close()
		{
			lock (_lock)
			{
				if (!_open) return;
				_open = false;
			}
		}

		internal static void WriteSection(string title)
		{
			lock (_lock)
			{
				EnsureOpen();
				Console.ForegroundColor = ConsoleColor.Yellow;
				Console.WriteLine();
				Console.WriteLine("[{0}] === {1} ===", Stamp(), title);
				Console.ResetColor();
			}
		}

		internal static void WriteLine(string message)
		{
			lock (_lock)
			{
				EnsureOpen();
				Console.ForegroundColor = ConsoleColor.DarkGray;
				Console.Write("[{0}] ", Stamp());
				Console.ResetColor();
				Console.Write(new string(' ', _depth * 2));
				Console.WriteLine(message);
			}
		}

		internal static void WriteDetail(string label, object value)
		{
			string text;
			if (value == null)
			{
				text = "<null>";
			}
			else if (value is IntPtr ptr)
			{
				text = "0x" + ptr.ToInt64().ToString("X");
			}
			else if (value is bool b)
			{
				text = b ? "yes" : "no";
			}
			else
			{
				text = value.ToString();
			}

			lock (_lock)
			{
				EnsureOpen();
				Console.ForegroundColor = ConsoleColor.DarkGray;
				Console.Write("[{0}] ", Stamp());
				Console.ResetColor();
				Console.Write(new string(' ', _depth * 2));
				Console.ForegroundColor = ConsoleColor.Gray;
				Console.Write(label + ": ");
				Console.ForegroundColor = ConsoleColor.White;
				Console.WriteLine(text);
				Console.ResetColor();
			}
		}

		internal static void WriteFailure(string stage, Exception exception)
		{
			lock (_lock)
			{
				EnsureOpen();
				Console.ForegroundColor = ConsoleColor.DarkGray;
				Console.Write("[{0}] ", Stamp());
				Console.ForegroundColor = ConsoleColor.Red;
				Console.Write(new string(' ', _depth * 2));
				Console.WriteLine("!! {0}: {1}", stage, exception == null ? "<unknown>" : exception.Message);
				if (exception != null && exception.StackTrace != null)
				{
					Console.ForegroundColor = ConsoleColor.DarkRed;
					string[] lines = exception.StackTrace.Split('\n');
					int max = Math.Min(lines.Length, 12);
					for (int i = 0; i < max; i++)
					{
						Console.WriteLine("   " + lines[i].TrimEnd('\r'));
					}
				}
				Console.ResetColor();
			}
		}

		internal static void PushIndent()
		{
			lock (_lock) { _depth++; }
		}

		internal static void PopIndent()
		{
			lock (_lock) { if (_depth > 0) _depth--; }
		}

		private static string Stamp()
		{
			DateTime now = DateTime.Now;
			return string.Format("{0:00}:{1:00}:{2:00}.{3:000} t{4}",
				now.Hour, now.Minute, now.Second, now.Millisecond,
				Thread.CurrentThread.ManagedThreadId);
		}

		private static void EnsureOpen()
		{
			if (!_open) Open();
		}

		private static class NativeMethods
		{
			[DllImport("kernel32.dll", SetLastError = true)]
			internal static extern bool AllocConsole();

			[DllImport("kernel32.dll", SetLastError = true)]
			internal static extern bool AttachConsole(int processId);

			[DllImport("kernel32.dll", SetLastError = true)]
			internal static extern IntPtr GetStdHandle(int handle);

			[DllImport("kernel32.dll", SetLastError = true)]
			internal static extern bool SetConsoleTitle(string title);
		}
	}
#endif
}

internal static class InjectionDebuggerNames
{
	internal static string MethodName(Enum4 method)
	{
		switch (method)
		{
			case Enum4.const_0: return "Standard Injection (CreateRemoteThread)";
			case Enum4.const_1: return "Thread Hijacking";
			case Enum4.const_2: return "LdrLoadDll Stub";
			case Enum4.const_3: return "LdrpLoadDll Stub";
			case Enum4.const_4: return "Manual Map";
#if MODDED
			case Enum4.const_5: return "APC Injection (NtQueueApcThread + NtTestAlert)";
#endif
			default: return "Unknown (" + (int)method + ")";
		}
	}

	internal static string PresetName(Enum3 preset)
	{
		switch (preset)
		{
			case Enum3.const_0: return "None";
			case Enum3.const_1: return "Basic";
			case Enum3.const_2: return "Normal";
			case Enum3.const_3: return "Standard";
			case Enum3.const_4: return "Extreme";
			default: return "Unknown (" + (int)preset + ")";
		}
	}
}
