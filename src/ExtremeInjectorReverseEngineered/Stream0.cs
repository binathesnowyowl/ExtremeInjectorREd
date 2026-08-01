using System;
using System.IO;
using System.Runtime.CompilerServices;

internal sealed class Stream0 : Stream, Interface0
{
	private Enum15 enum15_0;

	private long long_0;

	private long long_1;

	internal IntPtr intptr_0;

	private IntPtr intptr_1;

	internal bool bool_0;

	private bool bool_1 = true;

	[CompilerGenerated]
	private bool bool_2;

	public override bool CanRead { get
		{
			if (bool_0)
			{
				if (enum15_0 != 0)
				{
					return enum15_0 == Enum15.const_2;
				}
				return true;
			}
			return false;
		}
	}

	public override bool CanSeek { get
		{
			return bool_0;
		}
	}

	public override bool CanWrite { get
		{
			if (bool_0)
			{
				if (enum15_0 != Enum15.const_1)
				{
					return enum15_0 == Enum15.const_2;
				}
				return true;
			}
			return false;
		}
	}

	public override long Length { get
		{
			Class171.smethod_155(this);
			return long_0;
		}
	}

	public override long Position { get
		{
			Class171.smethod_155(this);
			return long_1;
		}
		set
		{
			Class171.smethod_155(this);
			long_1 = value;
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public bool method_0()
	{
		return bool_2;
	}

	public Stream0(TargetProcess gclass2_0, IntPtr intptr_2, Enum15 enum15_1, long long_2 = -1L)
		: this((gclass2_0.method_10() != IntPtr.Zero) ? gclass2_0.method_10() : Class171.smethod_248(gclass2_0.method_0(), enum15_1), intptr_2, enum15_1, long_2)
	{
		if (gclass2_0.method_10() != IntPtr.Zero)
		{
			bool_1 = false;
		}
	}

	public Stream0(IntPtr intptr_2, IntPtr intptr_3, Enum15 enum15_1, long long_2 = -1L)
	{
		if (intptr_2 == IntPtr.Zero)
		{
			throw smethod_0("hProcess cannot be IntPtr.Zero. Ensure the process or handle is valid.", "hProcess");
		}
		if (long_2 < -1L)
		{
			throw smethod_0("length cannot be less than -1.", "length");
		}
		enum15_0 = enum15_1;
		long_0 = ((long_2 == -1L) ? Class171.smethod_400(this, intptr_3) : long_2);
		intptr_0 = intptr_2;
		intptr_1 = intptr_3;
		bool_0 = true;
	}

	protected override void Dispose(bool disposing)
	{
		if (intptr_0 != IntPtr.Zero && bool_1)
		{
			Class171.CloseHandle(intptr_0);
			intptr_0 = IntPtr.Zero;
		}
		bool_0 = false;
		base.Dispose(disposing);
	}

	public override void Flush()
	{
		Class171.smethod_155(this);
	}

	public override long Seek(long offset, SeekOrigin origin)
	{
		Class171.smethod_155(this);
		switch (origin)
		{
		case SeekOrigin.Begin:
			if (offset >= 0L)
			{
				long_1 = offset;
				break;
			}
			throw smethod_1("An attempt was made to move the position before the beginning of the stream.");
		case SeekOrigin.Current:
			if (long_1 + offset >= 0L)
			{
				long_1 += offset;
				break;
			}
			throw smethod_1("An attempt was made to move the position before the beginning of the stream.");
		case SeekOrigin.End:
			if (long_0 + offset < 0L)
			{
				throw smethod_1("An attempt was made to move the position before the beginning of the stream.");
			}
			long_1 = long_0 + offset;
			break;
		}
		return long_1;
	}

	public override void SetLength(long value)
	{
		Class171.smethod_155(this);
		long_0 = value;
	}

	public override unsafe int Read(byte[] buffer, int offset, int count)
	{
		if (buffer == null)
		{
			throw smethod_2("buffer");
		}
		if (offset < 0)
		{
			throw smethod_3("offset");
		}
		if (count < 0)
		{
			throw smethod_3("count");
		}
		if (buffer.Length - offset >= count)
		{
			if (smethod_5((Stream)this))
			{
				Class171.smethod_155(this);
				int num = count;
				if (long_1 >= long_0)
				{
					return 0;
				}
				if (long_1 + num >= long_0)
				{
					num = (int)(long_0 - long_1);
				}
				UIntPtr uIntPtr = default(UIntPtr);
				fixed (byte* ptr = buffer)
				{
					if (!Class171.ReadProcessMemory_1(intptr_0, intptr_1.smethod_9(long_1), ptr + offset, (UIntPtr)(ulong)num, &uIntPtr))
					{
						return 0;
					}
				}
				int num2 = (int)uIntPtr.ToUInt32();
				long_1 += num2;
				return num2;
			}
			throw smethod_6("Read is currently not supported.");
		}
		throw smethod_4("Offset and length are out of the bounds of the array.");
	}

	public override unsafe void Write(byte[] buffer, int offset, int count)
	{
		if (buffer == null)
		{
			throw smethod_2("buffer");
		}
		if (offset >= 0)
		{
			if (count < 0)
			{
				throw smethod_3("count");
			}
			if (buffer.Length - offset >= count)
			{
				if (smethod_7((Stream)this))
				{
					Class171.smethod_155(this);
					fixed (byte* ptr = buffer)
					{
						bool flag;
						UIntPtr uIntPtr = default(UIntPtr);
						if (!(flag = Class171.WriteProcessMemory_1(intptr_0, intptr_1.smethod_9(long_1), ptr + offset, (UIntPtr)(ulong)count, &uIntPtr)) && method_0() && Class171.VirtualProtectEx(intptr_0, intptr_1.smethod_9(long_1), (UIntPtr)(ulong)count, Class124.Enum34.flag_2, out Class124.Enum34 enum34_))
						{
							flag = Class171.WriteProcessMemory_1(intptr_0, intptr_1.smethod_9(long_1), ptr + offset, (UIntPtr)(ulong)count, &uIntPtr);
							Class171.VirtualProtectEx(intptr_0, intptr_1.smethod_9(long_1), (UIntPtr)(ulong)count, enum34_, out enum34_);
						}
						if (!flag)
						{
							throw smethod_8();
						}
						long_1 += (long)uIntPtr.ToUInt64();
					}
					return;
				}
				throw smethod_6("Write is currently not supported.");
			}
			throw smethod_4("Offset and length are out of the bounds of the array.");
		}
		throw smethod_3("offset");
	}

	public bool imethod_0(long long_2)
	{
		if (long_2 >= 0L)
		{
			return long_2 <= long_0;
		}
		return false;
	}

	static ArgumentException smethod_0(string string_0, string string_1)
	{
		return new ArgumentException(string_0, string_1);
	}

	static IOException smethod_1(string string_0)
	{
		return new IOException(string_0);
	}

	static ArgumentNullException smethod_2(string string_0)
	{
		return new ArgumentNullException(string_0);
	}

	static ArgumentOutOfRangeException smethod_3(string string_0)
	{
		return new ArgumentOutOfRangeException(string_0);
	}

	static ArgumentException smethod_4(string string_0)
	{
		return new ArgumentException(string_0);
	}

	static bool smethod_5(Stream stream_0)
	{
		return stream_0.CanRead;
	}

	static InvalidOperationException smethod_6(string string_0)
	{
		return new InvalidOperationException(string_0);
	}

	static bool smethod_7(Stream stream_0)
	{
		return stream_0.CanWrite;
	}

	static AccessViolationException smethod_8()
	{
		return new AccessViolationException();
	}
}
