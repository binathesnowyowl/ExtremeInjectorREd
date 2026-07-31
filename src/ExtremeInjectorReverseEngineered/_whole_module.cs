using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Configuration;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mime;
using System.Net.NetworkInformation;
using System.Reflection;
using System.Reflection.Emit;
using System.Resources;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Runtime.Versioning;
using System.Security;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;
using System.Xml;
using ExtremeInjector;
using Ionic.Zip;
using Microsoft.Win32;
using Microsoft.Win32.SafeHandles;
using ns0;
using ns1;

[assembly: AssemblyCompany("master131")]
[assembly: AssemblyTitle("Extreme Injector")]
[assembly: CompilationRelaxations(8)]
[assembly: AssemblyProduct("Extreme Injector")]
[assembly: Guid("7447e695-485b-4cc8-ab57-4205be79ef7a")]
[assembly: AssemblyConfiguration("")]
[assembly: AssemblyDescription("")]
[assembly: AssemblyFileVersion("3.7.3.0")]
[assembly: AssemblyTrademark("master131")]
[assembly: ComVisible(false)]
[assembly: RuntimeCompatibility(WrapNonExceptionThrows = true)]
[assembly: Debuggable(DebuggableAttribute.DebuggingModes.IgnoreSymbolStoreSequencePoints)]
[assembly: AssemblyCopyright("Copyright © 2017")]
[assembly: TargetFramework(".NETFramework,Version=v4.0", FrameworkDisplayName = ".NET Framework 4")]
[assembly: AssemblyVersion("3.7.3.0")]
[module: global::<Module>.Class1.Class2(/*Could not decode attribute arguments.*/)]
[module: ObfuscatedByGoliath("Goliath .NET Obfuscator rel. 2.2.0")]
[module: UnverifiableCode]
internal class <Module>
{
	internal struct Struct0
	{
		internal uint uint_0;

		internal void method_0()
		{
			uint_0 = 1024u;
		}

		internal uint method_1(Class0 class0_0)
		{
			uint num = (class0_0.uint_1 >> 11) * uint_0;
			if (class0_0.uint_0 >= num)
			{
				class0_0.uint_1 -= num;
				class0_0.uint_0 -= num;
				uint_0 -= uint_0 >> 5;
				if (class0_0.uint_1 < 16777216)
				{
					class0_0.uint_0 = (class0_0.uint_0 << 8) | (byte)class0_0.stream_0.ReadByte();
					class0_0.uint_1 <<= 8;
				}
				return 1u;
			}
			class0_0.uint_1 = num;
			uint_0 += 2048 - uint_0 >> 5;
			if (class0_0.uint_1 < 16777216)
			{
				class0_0.uint_0 = (class0_0.uint_0 << 8) | (byte)class0_0.stream_0.ReadByte();
				class0_0.uint_1 <<= 8;
			}
			return 0u;
		}
	}

	internal struct Struct1
	{
		internal readonly Struct0[] struct0_0;

		internal readonly int int_0;

		internal Struct1(int int_1)
		{
			int_0 = int_1;
			struct0_0 = new Struct0[1 << int_1];
		}

		internal void method_0()
		{
			for (uint num = 1u; num < 1 << int_0; num++)
			{
				struct0_0[num].method_0();
			}
		}

		internal uint method_1(Class0 class0_0)
		{
			uint num = 1u;
			for (int num2 = int_0; num2 > 0; num2--)
			{
				num = (num << 1) + struct0_0[num].method_1(class0_0);
			}
			return num - (uint)(1 << int_0);
		}

		internal uint method_2(Class0 class0_0)
		{
			uint num = 1u;
			uint num2 = 0u;
			for (int i = 0; i < int_0; i++)
			{
				uint num3 = struct0_0[num].method_1(class0_0);
				num <<= 1;
				num += num3;
				num2 |= num3 << i;
			}
			return num2;
		}

		internal static uint smethod_0(Struct0[] struct0_1, uint uint_0, Class0 class0_0, int int_1)
		{
			uint num = 1u;
			uint num2 = 0u;
			for (int i = 0; i < int_1; i++)
			{
				uint num3 = struct0_1[uint_0 + num].method_1(class0_0);
				num <<= 1;
				num += num3;
				num2 |= num3 << i;
			}
			return num2;
		}
	}

	internal class Class0
	{
		internal uint uint_0;

		internal uint uint_1;

		internal Stream stream_0;

		internal void method_0(Stream stream_1)
		{
			stream_0 = stream_1;
			uint_0 = 0u;
			uint_1 = uint.MaxValue;
			for (int i = 0; i < 5; i++)
			{
				uint_0 = (uint_0 << 8) | (byte)stream_0.ReadByte();
			}
		}

		internal void method_1()
		{
			stream_0 = null;
		}

		internal void method_2()
		{
			while (uint_1 < 16777216)
			{
				uint_0 = (uint_0 << 8) | (byte)stream_0.ReadByte();
				uint_1 <<= 8;
			}
		}

		internal uint method_3(int int_0)
		{
			uint num = uint_1;
			uint num2 = uint_0;
			uint num3 = 0u;
			for (int num4 = int_0; num4 > 0; num4--)
			{
				num >>= 1;
				uint num5 = num2 - num >> 31;
				num2 -= num & (num5 - 1);
				num3 = (num3 << 1) | (1 - num5);
				if (num < 16777216)
				{
					num2 = (num2 << 8) | (byte)stream_0.ReadByte();
					num <<= 8;
				}
			}
			uint_1 = num;
			uint_0 = num2;
			return num3;
		}

		internal Class0()
		{
		}
	}

	internal class Class1
	{
		internal class Class2
		{
			internal readonly Struct1[] struct1_0 = new Struct1[16];

			internal readonly Struct1[] struct1_1 = new Struct1[16];

			internal Struct0 struct0_0 = default(Struct0);

			internal Struct0 struct0_1 = default(Struct0);

			internal Struct1 struct1_2 = new Struct1(8);

			internal uint uint_0;

			internal void method_0(uint uint_1)
			{
				for (uint num = uint_0; num < uint_1; num++)
				{
					struct1_0[num] = new Struct1(3);
					struct1_1[num] = new Struct1(3);
				}
				uint_0 = uint_1;
			}

			internal void method_1()
			{
				struct0_0.method_0();
				for (uint num = 0u; num < uint_0; num++)
				{
					struct1_0[num].method_0();
					struct1_1[num].method_0();
				}
				struct0_1.method_0();
				struct1_2.method_0();
			}

			internal uint method_2(Class0 class0_0, uint uint_1)
			{
				if (struct0_0.method_1(class0_0) == 0)
				{
					return struct1_0[uint_1].method_1(class0_0);
				}
				uint num = 8u;
				if (struct0_1.method_1(class0_0) != 0)
				{
					num += 8;
					return num + struct1_2.method_1(class0_0);
				}
				return num + struct1_1[uint_1].method_1(class0_0);
			}

			internal Class2()
			{
			}
		}

		internal class Class3
		{
			internal struct Struct2
			{
				internal Struct0[] struct0_0;

				internal void method_0()
				{
					struct0_0 = new Struct0[768];
				}

				internal void method_1()
				{
					for (int i = 0; i < 768; i++)
					{
						struct0_0[i].method_0();
					}
				}

				internal byte method_2(Class0 class0_0)
				{
					uint num = 1u;
					do
					{
						num = (num << 1) | struct0_0[num].method_1(class0_0);
					}
					while (num < 256);
					return (byte)num;
				}

				internal byte method_3(Class0 class0_0, byte byte_0)
				{
					uint num = 1u;
					do
					{
						uint num2 = (uint)(byte_0 >> 7) & 1u;
						byte_0 <<= 1;
						uint num3 = struct0_0[(1 + num2 << 8) + num].method_1(class0_0);
						num = (num << 1) | num3;
						if (num2 != num3)
						{
							while (num < 256)
							{
								num = (num << 1) | struct0_0[num].method_1(class0_0);
							}
							break;
						}
					}
					while (num < 256);
					return (byte)num;
				}
			}

			internal Struct2[] struct2_0;

			internal int int_0;

			internal int int_1;

			internal uint uint_0;

			internal void method_0(int int_2, int int_3)
			{
				if (struct2_0 == null || int_1 != int_3 || int_0 != int_2)
				{
					int_0 = int_2;
					uint_0 = (uint)((1 << int_2) - 1);
					int_1 = int_3;
					uint num = (uint)(1 << int_1 + int_0);
					struct2_0 = new Struct2[num];
					for (uint num2 = 0u; num2 < num; num2++)
					{
						struct2_0[num2].method_0();
					}
				}
			}

			internal void method_1()
			{
				uint num = (uint)(1 << int_1 + int_0);
				for (uint num2 = 0u; num2 < num; num2++)
				{
					struct2_0[num2].method_1();
				}
			}

			internal uint method_2(uint uint_1, byte byte_0)
			{
				return ((uint_1 & uint_0) << int_1) + (uint)(byte_0 >> 8 - int_1);
			}

			internal byte method_3(Class0 class0_0, uint uint_1, byte byte_0)
			{
				return struct2_0[method_2(uint_1, byte_0)].method_2(class0_0);
			}

			internal byte method_4(Class0 class0_0, uint uint_1, byte byte_0, byte byte_1)
			{
				return struct2_0[method_2(uint_1, byte_0)].method_3(class0_0, byte_1);
			}

			internal Class3()
			{
			}
		}

		internal readonly Struct0[] struct0_0 = new Struct0[192];

		internal readonly Struct0[] struct0_1 = new Struct0[192];

		internal readonly Struct0[] struct0_2 = new Struct0[12];

		internal readonly Struct0[] struct0_3 = new Struct0[12];

		internal readonly Struct0[] struct0_4 = new Struct0[12];

		internal readonly Struct0[] struct0_5 = new Struct0[12];

		internal readonly Class2 class2_0 = new Class2();

		internal readonly Class3 class3_0 = new Class3();

		internal readonly Class4 class4_0 = new Class4();

		internal readonly Struct0[] struct0_6 = new Struct0[114];

		internal readonly Struct1[] struct1_0 = new Struct1[4];

		internal readonly Class0 class0_0 = new Class0();

		internal readonly Class2 class2_1 = new Class2();

		internal bool bool_0;

		internal uint uint_0;

		internal uint uint_1;

		internal Struct1 struct1_1 = new Struct1(4);

		internal uint uint_2;

		internal Class1()
		{
			uint_0 = uint.MaxValue;
			for (int i = 0; i < 4L; i++)
			{
				struct1_0[i] = new Struct1(6);
			}
		}

		internal void method_0(uint uint_3)
		{
			if (uint_0 != uint_3)
			{
				uint_0 = uint_3;
				uint_1 = Math.Max(uint_0, 1u);
				uint uint_4 = Math.Max(uint_1, 4096u);
				class4_0.method_0(uint_4);
			}
		}

		internal void method_1(int int_0, int int_1)
		{
			class3_0.method_0(int_0, int_1);
		}

		internal void method_2(int int_0)
		{
			uint num = (uint)(1 << int_0);
			class2_0.method_0(num);
			class2_1.method_0(num);
			uint_2 = num - 1;
		}

		internal void method_3(Stream stream_0, Stream stream_1)
		{
			class0_0.method_0(stream_0);
			class4_0.method_1(stream_1, bool_0);
			for (uint num = 0u; num < 12; num++)
			{
				for (uint num2 = 0u; num2 <= uint_2; num2++)
				{
					uint num3 = (num << 4) + num2;
					struct0_0[num3].method_0();
					struct0_1[num3].method_0();
				}
				struct0_2[num].method_0();
				struct0_3[num].method_0();
				struct0_4[num].method_0();
				struct0_5[num].method_0();
			}
			class3_0.method_1();
			for (uint num = 0u; num < 4; num++)
			{
				struct1_0[num].method_0();
			}
			for (uint num = 0u; num < 114; num++)
			{
				struct0_6[num].method_0();
			}
			class2_0.method_1();
			class2_1.method_1();
			struct1_1.method_0();
		}

		internal void method_4(Stream stream_0, Stream stream_1, long long_0, long long_1)
		{
			method_3(stream_0, stream_1);
			Struct3 @struct = default(Struct3);
			@struct.method_0();
			uint num = 0u;
			uint num2 = 0u;
			uint num3 = 0u;
			uint num4 = 0u;
			ulong num5 = 0uL;
			if (0uL < (ulong)long_1)
			{
				struct0_0[@struct.uint_0 << 4].method_1(class0_0);
				@struct.method_1();
				byte byte_ = class3_0.method_3(class0_0, 0u, 0);
				class4_0.method_5(byte_);
				num5++;
			}
			while (num5 < (ulong)long_1)
			{
				uint num6 = (uint)(int)num5 & uint_2;
				if (struct0_0[(@struct.uint_0 << 4) + num6].method_1(class0_0) != 0)
				{
					uint num7;
					if (struct0_2[@struct.uint_0].method_1(class0_0) != 1)
					{
						num4 = num3;
						num3 = num2;
						num2 = num;
						num7 = 2 + class2_0.method_2(class0_0, num6);
						@struct.method_2();
						uint num8 = struct1_0[smethod_0(num7)].method_1(class0_0);
						if (num8 < 4)
						{
							num = num8;
						}
						else
						{
							int num9 = (int)((num8 >> 1) - 1);
							num = (2 | (num8 & 1)) << num9;
							if (num8 < 14)
							{
								num += Struct1.smethod_0(struct0_6, num - num8 - 1, class0_0, num9);
							}
							else
							{
								num += class0_0.method_3(num9 - 4) << 4;
								num += struct1_1.method_2(class0_0);
							}
						}
					}
					else
					{
						if (struct0_3[@struct.uint_0].method_1(class0_0) == 0)
						{
							if (struct0_1[(@struct.uint_0 << 4) + num6].method_1(class0_0) == 0)
							{
								@struct.method_4();
								class4_0.method_5(class4_0.method_6(num));
								num5++;
								continue;
							}
						}
						else
						{
							uint num10;
							if (struct0_4[@struct.uint_0].method_1(class0_0) != 0)
							{
								if (struct0_5[@struct.uint_0].method_1(class0_0) != 0)
								{
									num10 = num4;
									num4 = num3;
								}
								else
								{
									num10 = num3;
								}
								num3 = num2;
							}
							else
							{
								num10 = num2;
							}
							num2 = num;
							num = num10;
						}
						num7 = class2_1.method_2(class0_0, num6) + 2;
						@struct.method_3();
					}
					if ((num >= num5 || num >= uint_1) && num == uint.MaxValue)
					{
						break;
					}
					class4_0.method_4(num, num7);
					num5 += num7;
				}
				else
				{
					byte byte_2 = class4_0.method_6(0u);
					byte byte_3 = (@struct.method_5() ? class3_0.method_3(class0_0, (uint)num5, byte_2) : class3_0.method_4(class0_0, (uint)num5, byte_2, class4_0.method_6(num)));
					class4_0.method_5(byte_3);
					@struct.method_1();
					num5++;
				}
			}
			class4_0.method_3();
			class4_0.method_2();
			class0_0.method_1();
		}

		internal void method_5(byte[] byte_0)
		{
			int int_ = byte_0[0] % 9;
			int num = byte_0[0] / 9;
			int int_2 = num % 5;
			int int_3 = num / 5;
			uint num2 = 0u;
			for (int i = 0; i < 4; i++)
			{
				num2 += (uint)(byte_0[1 + i] << i * 8);
			}
			method_0(num2);
			method_1(int_2, int_);
			method_2(int_3);
		}

		internal static uint smethod_0(uint uint_3)
		{
			uint_3 -= 2;
			if (uint_3 < 4)
			{
				return uint_3;
			}
			return 3u;
		}
	}

	internal class Class4
	{
		internal byte[] byte_0;

		internal uint uint_0;

		internal Stream stream_0;

		internal uint uint_1;

		internal uint uint_2;

		internal void method_0(uint uint_3)
		{
			if (uint_2 != uint_3)
			{
				byte_0 = new byte[uint_3];
			}
			uint_2 = uint_3;
			uint_0 = 0u;
			uint_1 = 0u;
		}

		internal void method_1(Stream stream_1, bool bool_0)
		{
			method_2();
			stream_0 = stream_1;
			if (!bool_0)
			{
				uint_1 = 0u;
				uint_0 = 0u;
			}
		}

		internal void method_2()
		{
			method_3();
			stream_0 = null;
			Buffer.BlockCopy(new byte[byte_0.Length], 0, byte_0, 0, byte_0.Length);
		}

		internal void method_3()
		{
			uint num = uint_0 - uint_1;
			if (num != 0)
			{
				stream_0.Write(byte_0, (int)uint_1, (int)num);
				if (uint_0 >= uint_2)
				{
					uint_0 = 0u;
				}
				uint_1 = uint_0;
			}
		}

		internal void method_4(uint uint_3, uint uint_4)
		{
			uint num = uint_0 - uint_3 - 1;
			if (num >= uint_2)
			{
				num += uint_2;
			}
			while (uint_4 != 0)
			{
				if (num >= uint_2)
				{
					num = 0u;
				}
				byte_0[uint_0++] = byte_0[num++];
				if (uint_0 >= uint_2)
				{
					method_3();
				}
				uint_4--;
			}
		}

		internal void method_5(byte byte_1)
		{
			byte_0[uint_0++] = byte_1;
			if (uint_0 >= uint_2)
			{
				method_3();
			}
		}

		internal byte method_6(uint uint_3)
		{
			uint num = uint_0 - uint_3 - 1;
			if (num >= uint_2)
			{
				num += uint_2;
			}
			return byte_0[num];
		}

		internal Class4()
		{
		}
	}

	internal struct Struct3
	{
		internal uint uint_0;

		internal void method_0()
		{
			uint_0 = 0u;
		}

		internal void method_1()
		{
			if (uint_0 < 4)
			{
				uint_0 = 0u;
			}
			else if (uint_0 < 10)
			{
				uint_0 -= 3u;
			}
			else
			{
				uint_0 -= 6u;
			}
		}

		internal void method_2()
		{
			uint_0 = ((uint_0 < 7) ? 7u : 10u);
		}

		internal void method_3()
		{
			uint_0 = ((uint_0 < 7) ? 8u : 11u);
		}

		internal void method_4()
		{
			uint_0 = ((uint_0 < 7) ? 9u : 11u);
		}

		internal bool method_5()
		{
			return uint_0 < 7;
		}
	}

	static <Module>()
	{
		GClass7.smethod_0();
		Class171.smethod_28();
		Class171.smethod_190();
	}

	internal static byte[] smethod_0(byte[] byte_0)
	{
		MemoryStream memoryStream = new MemoryStream(byte_0);
		Class1 @class = new Class1();
		byte[] array = new byte[5];
		memoryStream.Read(array, 0, 5);
		@class.method_5(array);
		long num = 0L;
		for (int i = 0; i < 8; i++)
		{
			int num2 = memoryStream.ReadByte();
			num |= (long)((ulong)(byte)num2 << 8 * i);
		}
		byte[] array2 = new byte[(int)num];
		MemoryStream stream_ = new MemoryStream(array2, writable: true);
		long long_ = memoryStream.Length - 13L;
		@class.method_4(memoryStream, stream_, long_, num);
		return array2;
	}
}
internal sealed class Class7 : Class6
{
	private Class7(Stream stream_0, string string_0, bool bool_0, Enum39 enum39_0)
		: base(stream_0, string_0, bool_0, enum39_0)
	{
	}

	void Class6.________________________________________()
	{
		class154_0.method_11(Class171.smethod_24(class154_0, (Class5)this));
	}

	public static Class154 smethod_13(Stream stream_0, string string_0, bool bool_0 = false, Enum39 enum39_0 = Enum39.const_0)
	{
		Class7 @class = new Class7(stream_0, string_0, bool_0, enum39_0);
		if (!@class.vmethod_0())
		{
			return null;
		}
		return @class.class154_0;
	}
}
internal class Class6 : Class5
{
	protected readonly Class154 class154_0;

	protected Class6(Stream stream_0, bool bool_0, Enum39 enum39_0)
		: base(stream_0)
	{
		class154_0 = new Class154(stream_0, bool_0, enum39_0);
	}

	protected Class6(Stream stream_0, string string_0, bool bool_0, Enum39 enum39_0)
		: base(stream_0)
	{
		Class154 @class = new Class154(stream_0, bool_0, enum39_0);
		@class.method_1(smethod_6(string_0));
		@class.method_3(smethod_7(string_0));
		class154_0 = @class;
	}

	protected virtual bool vmethod_0()
	{
		if (vmethod_1())
		{
			Class6.________________________________________();
			return true;
		}
		return false;
	}

	protected virtual bool vmethod_1()
	{
		long long_ = smethod_9(smethod_8((BinaryReader)this));
		Class158 class158_ = default(Class158);
		if (!Class171.smethod_436(ref class158_, (Class5)this))
		{
			return false;
		}
		class154_0.method_5(class158_);
		smethod_10(smethod_8((BinaryReader)this), long_);
		Class171.smethod_200((Class5)this, class158_.method_0());
		Class161 class161_ = default(Class161);
		if (Class171.smethod_266(ref class161_, (Class5)this))
		{
			class154_0.method_7(class161_);
			class154_0.method_9(new List<GClass5>());
			for (int i = 0; i < class161_.method_1().method_2(); i++)
			{
				class154_0.method_8().Add(new GClass5(this));
			}
			return true;
		}
		return false;
	}

	protected virtual void Class6.________________________________________()
	{
		class154_0.method_11(Class171.smethod_24(class154_0, (Class5)this));
		class154_0.method_13(Class171.smethod_288((Class5)this, class154_0));
		class154_0.method_15(Class171.smethod_350(class154_0, (Class5)this));
		class154_0.method_17(Class171.smethod_225(class154_0, (Class5)this));
		class154_0.method_24(Class171.smethod_384(class154_0, (Class5)this));
		class154_0.method_19(Class171.smethod_3(class154_0, (Class5)this));
		class154_0.method_21(Class171.smethod_159(class154_0, (Class5)this));
		class154_0.method_22(Class171.smethod_92((Class5)this, class154_0));
		class154_0.method_26(Class171.smethod_298(class154_0, (Class5)this));
		class154_0.method_27(Class171.smethod_307(class154_0, (Class5)this));
	}

	public static Class154 smethod_2<T>(Stream stream_0, bool bool_0 = false, Enum39 enum39_0 = Enum39.const_0) where T : Class6
	{
		T val = (T)smethod_12(smethod_11(typeof(T).TypeHandle), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, (Binder)null, new object[3] { stream_0, bool_0, enum39_0 }, (CultureInfo)null);
		if (val.vmethod_0())
		{
			return val.class154_0;
		}
		return null;
	}

	public static Class154 smethod_3<T>(Stream stream_0, string string_0, bool bool_0 = false, Enum39 enum39_0 = Enum39.const_0) where T : Class6
	{
		T val = (T)smethod_12(smethod_11(typeof(T).TypeHandle), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, (Binder)null, new object[4] { stream_0, string_0, bool_0, enum39_0 }, (CultureInfo)null);
		if (val.vmethod_0())
		{
			return val.class154_0;
		}
		return null;
	}

	public static Class154 smethod_4(Stream stream_0, bool bool_0 = false, Enum39 enum39_0 = Enum39.const_0)
	{
		Class6 @class = new Class6(stream_0, bool_0, enum39_0);
		if (!@class.vmethod_0())
		{
			return null;
		}
		return @class.class154_0;
	}

	public static Class154 smethod_5(Stream stream_0, string string_0, bool bool_0 = false, Enum39 enum39_0 = Enum39.const_0)
	{
		Class6 @class = new Class6(stream_0, string_0, bool_0, enum39_0);
		if (!@class.vmethod_0())
		{
			return null;
		}
		return @class.class154_0;
	}

	static string smethod_6(string string_0)
	{
		return Path.GetFullPath(string_0);
	}

	static string smethod_7(string string_0)
	{
		return Path.GetFileName(string_0);
	}

	static Stream smethod_8(BinaryReader binaryReader_0)
	{
		return binaryReader_0.BaseStream;
	}

	static long smethod_9(Stream stream_0)
	{
		return stream_0.Position;
	}

	static void smethod_10(Stream stream_0, long long_0)
	{
		stream_0.Position = long_0;
	}

	static Type smethod_11(RuntimeTypeHandle runtimeTypeHandle_0)
	{
		return Type.GetTypeFromHandle(runtimeTypeHandle_0);
	}

	static object smethod_12(Type type_0, BindingFlags bindingFlags_0, Binder binder_0, object[] object_0, CultureInfo cultureInfo_0)
	{
		return Activator.CreateInstance(type_0, bindingFlags_0, binder_0, object_0, cultureInfo_0);
	}
}
internal class Class5 : BinaryReader, Interface0
{
	private Interface0 interface0_0;

	public Class5(Stream stream_0)
		: base(stream_0)
	{
		interface0_0 = stream_0 as Interface0;
	}

	public bool imethod_0(long long_0)
	{
		if (interface0_0 != null)
		{
			return interface0_0.imethod_0(long_0);
		}
		if (long_0 <= 0L)
		{
			return false;
		}
		return long_0 <= smethod_1(smethod_0((BinaryReader)this));
	}

	static Stream smethod_0(BinaryReader binaryReader_0)
	{
		return binaryReader_0.BaseStream;
	}

	static long smethod_1(Stream stream_0)
	{
		return stream_0.Length;
	}
}
internal interface Interface0
{
	bool imethod_0(long long_0);
}
internal static class Class9
{
	internal static readonly Random random_0 = smethod_35();

	internal static readonly Type[] type_0 = new Type[10]
	{
		smethod_9(typeof(void).TypeHandle),
		smethod_9(typeof(int).TypeHandle),
		smethod_9(typeof(uint).TypeHandle),
		smethod_9(typeof(long).TypeHandle),
		smethod_9(typeof(ulong).TypeHandle),
		smethod_9(typeof(short).TypeHandle),
		smethod_9(typeof(ushort).TypeHandle),
		smethod_9(typeof(float).TypeHandle),
		smethod_9(typeof(double).TypeHandle),
		smethod_9(typeof(bool).TypeHandle)
	};

	private static void smethod_0(ILGenerator ilgenerator_0, byte[] byte_0)
	{
		byte b = (byte)smethod_4(random_0, 1, 256);
		StringBuilder stringBuilder = smethod_5(byte_0.Length);
		for (int i = 0; i < byte_0.Length; i++)
		{
			smethod_6(stringBuilder, (char)(byte_0[i] ^ b));
		}
		string string_ = smethod_7((object)stringBuilder);
		LocalBuilder localBuilder_4;
		LocalBuilder localBuilder_2;
		LocalBuilder localBuilder_;
		LocalBuilder localBuilder_3;
		switch (smethod_8(random_0, 3))
		{
		case 1:
			localBuilder_4 = smethod_10(ilgenerator_0, smethod_9(typeof(object[]).TypeHandle));
			localBuilder_2 = smethod_10(ilgenerator_0, smethod_9(typeof(byte[]).TypeHandle));
			localBuilder_ = smethod_10(ilgenerator_0, smethod_9(typeof(string).TypeHandle));
			localBuilder_3 = smethod_10(ilgenerator_0, smethod_9(typeof(int).TypeHandle));
			break;
		default:
			localBuilder_3 = smethod_10(ilgenerator_0, smethod_9(typeof(int).TypeHandle));
			localBuilder_4 = smethod_10(ilgenerator_0, smethod_9(typeof(object[]).TypeHandle));
			localBuilder_ = smethod_10(ilgenerator_0, smethod_9(typeof(string).TypeHandle));
			localBuilder_2 = smethod_10(ilgenerator_0, smethod_9(typeof(byte[]).TypeHandle));
			break;
		case 0:
			localBuilder_ = smethod_10(ilgenerator_0, smethod_9(typeof(string).TypeHandle));
			localBuilder_2 = smethod_10(ilgenerator_0, smethod_9(typeof(byte[]).TypeHandle));
			localBuilder_3 = smethod_10(ilgenerator_0, smethod_9(typeof(int).TypeHandle));
			localBuilder_4 = smethod_10(ilgenerator_0, smethod_9(typeof(object[]).TypeHandle));
			break;
		}
		System.Reflection.Emit.Label label_ = smethod_11(ilgenerator_0);
		System.Reflection.Emit.Label label_2 = smethod_11(ilgenerator_0);
		smethod_12(ilgenerator_0, OpCodes.Ldstr, string_);
		ilgenerator_0.smethod_2(localBuilder_);
		ilgenerator_0.smethod_1(localBuilder_);
		smethod_13(ilgenerator_0, OpCodes.Callvirt, ((Class9)(object)smethod_9(typeof(string).TypeHandle)).method_0(Class178.smethod_0(24)));
		smethod_14(ilgenerator_0, OpCodes.Newarr, smethod_9(typeof(byte).TypeHandle));
		ilgenerator_0.smethod_2(localBuilder_2);
		smethod_15(ilgenerator_0, OpCodes.Ldc_I4_0);
		ilgenerator_0.smethod_2(localBuilder_3);
		smethod_16(ilgenerator_0, OpCodes.Br_S, label_);
		smethod_17(ilgenerator_0, label_2);
		ilgenerator_0.smethod_1(localBuilder_2);
		ilgenerator_0.smethod_1(localBuilder_3);
		ilgenerator_0.smethod_1(localBuilder_);
		ilgenerator_0.smethod_1(localBuilder_3);
		smethod_13(ilgenerator_0, OpCodes.Callvirt, ((Class9)(object)smethod_9(typeof(string).TypeHandle)).method_0(Class178.smethod_0(41)));
		smethod_18(ilgenerator_0, OpCodes.Ldc_I4_S, b);
		smethod_15(ilgenerator_0, OpCodes.Xor);
		smethod_15(ilgenerator_0, OpCodes.Conv_U1);
		smethod_15(ilgenerator_0, OpCodes.Stelem_I1);
		ilgenerator_0.smethod_1(localBuilder_3);
		smethod_15(ilgenerator_0, OpCodes.Ldc_I4_1);
		smethod_15(ilgenerator_0, OpCodes.Add);
		ilgenerator_0.smethod_2(localBuilder_3);
		smethod_17(ilgenerator_0, label_);
		ilgenerator_0.smethod_1(localBuilder_3);
		ilgenerator_0.smethod_1(localBuilder_);
		smethod_13(ilgenerator_0, OpCodes.Callvirt, ((Class9)(object)smethod_9(typeof(string).TypeHandle)).method_0(Class178.smethod_0(24)));
		smethod_16(ilgenerator_0, OpCodes.Blt_S, label_2);
		ilgenerator_0.smethod_1(localBuilder_2);
		smethod_13(ilgenerator_0, OpCodes.Call, ((Class9)(object)smethod_9(typeof(Assembly).TypeHandle)).method_1(Class178.smethod_0(54), new Type[1] { smethod_9(typeof(byte[]).TypeHandle) }));
		smethod_13(ilgenerator_0, OpCodes.Callvirt, ((Class9)(object)smethod_9(typeof(Assembly).TypeHandle)).method_0(Class178.smethod_0(63)));
		smethod_15(ilgenerator_0, OpCodes.Ldnull);
		smethod_15(ilgenerator_0, OpCodes.Ldc_I4_1);
		smethod_14(ilgenerator_0, OpCodes.Newarr, smethod_9(typeof(object).TypeHandle));
		smethod_19(ilgenerator_0, OpCodes.Stloc, localBuilder_4);
		smethod_19(ilgenerator_0, OpCodes.Ldloc, localBuilder_4);
		smethod_15(ilgenerator_0, OpCodes.Ldc_I4_0);
		smethod_15(ilgenerator_0, OpCodes.Ldarg_0);
		smethod_15(ilgenerator_0, OpCodes.Stelem_Ref);
		smethod_19(ilgenerator_0, OpCodes.Ldloc, localBuilder_4);
		smethod_13(ilgenerator_0, OpCodes.Callvirt, ((Class9)(object)smethod_9(typeof(MethodBase).TypeHandle)).method_1(Class178.smethod_0(84), new Type[2]
		{
			smethod_9(typeof(object).TypeHandle),
			smethod_9(typeof(object[]).TypeHandle)
		}));
		smethod_15(ilgenerator_0, OpCodes.Pop);
		smethod_15(ilgenerator_0, OpCodes.Ret);
	}

	private static void smethod_1(this ILGenerator ilgenerator_0, LocalBuilder localBuilder_0)
	{
		if (smethod_20((LocalVariableInfo)localBuilder_0) == 0)
		{
			smethod_15(ilgenerator_0, OpCodes.Ldloc_0);
		}
		else if (smethod_20((LocalVariableInfo)localBuilder_0) == 1)
		{
			smethod_15(ilgenerator_0, OpCodes.Ldloc_1);
		}
		else if (smethod_20((LocalVariableInfo)localBuilder_0) != 2)
		{
			if (smethod_20((LocalVariableInfo)localBuilder_0) == 3)
			{
				smethod_15(ilgenerator_0, OpCodes.Ldloc_3);
			}
			else
			{
				smethod_19(ilgenerator_0, OpCodes.Ldloc, localBuilder_0);
			}
		}
		else
		{
			smethod_15(ilgenerator_0, OpCodes.Ldloc_2);
		}
	}

	private static void smethod_2(this ILGenerator ilgenerator_0, LocalBuilder localBuilder_0)
	{
		if (smethod_20((LocalVariableInfo)localBuilder_0) == 0)
		{
			smethod_15(ilgenerator_0, OpCodes.Stloc_0);
		}
		else if (smethod_20((LocalVariableInfo)localBuilder_0) == 1)
		{
			smethod_15(ilgenerator_0, OpCodes.Stloc_1);
		}
		else if (smethod_20((LocalVariableInfo)localBuilder_0) == 2)
		{
			smethod_15(ilgenerator_0, OpCodes.Stloc_2);
		}
		else if (smethod_20((LocalVariableInfo)localBuilder_0) != 3)
		{
			smethod_19(ilgenerator_0, OpCodes.Stloc, localBuilder_0);
		}
		else
		{
			smethod_15(ilgenerator_0, OpCodes.Stloc_3);
		}
	}

	public static void smethod_3(byte[] byte_0, string string_0, PEFileKinds pefileKinds_0 = PEFileKinds.WindowApplication)
	{
		AssemblyName assemblyName_ = smethod_21(Class171.smethod_418());
		AssemblyBuilder assemblyBuilder_ = smethod_23(smethod_22(), assemblyName_, AssemblyBuilderAccess.Save);
		ModuleBuilder moduleBuilder_ = smethod_26(assemblyBuilder_, smethod_24(assemblyName_), smethod_25(smethod_24(assemblyName_), Class178.smethod_0(93)));
		int num = smethod_4(random_0, 5, 30);
		int num2 = smethod_8(random_0, num);
		MethodBuilder methodBuilder = null;
		for (int i = 0; i < num; i++)
		{
			TypeBuilder typeBuilder_ = Class171.smethod_5(moduleBuilder_);
			if (num2 == i)
			{
				methodBuilder = smethod_27(typeBuilder_, Class171.smethod_418(), MethodAttributes.Public | MethodAttributes.Static, smethod_9(typeof(void).TypeHandle), new Type[1] { smethod_9(typeof(string[]).TypeHandle) });
				smethod_0(smethod_28(methodBuilder), byte_0);
				smethod_30(methodBuilder, smethod_29(((Class9)(object)smethod_9(typeof(STAThreadAttribute).TypeHandle)).method_2(new Type[0]), new object[0]));
			}
			smethod_31(typeBuilder_);
		}
		smethod_32(assemblyBuilder_, (MethodInfo)methodBuilder, pefileKinds_0);
		smethod_33(assemblyBuilder_, smethod_25(smethod_24(assemblyName_), Class178.smethod_0(93)));
		smethod_34(smethod_25(smethod_24(assemblyName_), Class178.smethod_0(93)), string_0);
	}

	static int smethod_4(Random random_1, int int_0, int int_1)
	{
		return random_1.Next(int_0, int_1);
	}

	static StringBuilder smethod_5(int int_0)
	{
		return new StringBuilder(int_0);
	}

	static StringBuilder smethod_6(StringBuilder stringBuilder_0, char char_0)
	{
		return stringBuilder_0.Append(char_0);
	}

	static string smethod_7(object object_0)
	{
		return object_0.ToString();
	}

	static int smethod_8(Random random_1, int int_0)
	{
		return random_1.Next(int_0);
	}

	static Type smethod_9(RuntimeTypeHandle runtimeTypeHandle_0)
	{
		return Type.GetTypeFromHandle(runtimeTypeHandle_0);
	}

	static LocalBuilder smethod_10(ILGenerator ilgenerator_0, Type type_1)
	{
		return ilgenerator_0.DeclareLocal(type_1);
	}

	static System.Reflection.Emit.Label smethod_11(ILGenerator ilgenerator_0)
	{
		return ilgenerator_0.DefineLabel();
	}

	static void smethod_12(ILGenerator ilgenerator_0, OpCode opCode_0, string string_0)
	{
		ilgenerator_0.Emit(opCode_0, string_0);
	}

	MethodInfo method_0(string string_0)
	{
		return ((Type)this).GetMethod(string_0);
	}

	static void smethod_13(ILGenerator ilgenerator_0, OpCode opCode_0, MethodInfo methodInfo_0)
	{
		ilgenerator_0.Emit(opCode_0, methodInfo_0);
	}

	static void smethod_14(ILGenerator ilgenerator_0, OpCode opCode_0, Type type_1)
	{
		ilgenerator_0.Emit(opCode_0, type_1);
	}

	static void smethod_15(ILGenerator ilgenerator_0, OpCode opCode_0)
	{
		ilgenerator_0.Emit(opCode_0);
	}

	static void smethod_16(ILGenerator ilgenerator_0, OpCode opCode_0, System.Reflection.Emit.Label label_0)
	{
		ilgenerator_0.Emit(opCode_0, label_0);
	}

	static void smethod_17(ILGenerator ilgenerator_0, System.Reflection.Emit.Label label_0)
	{
		ilgenerator_0.MarkLabel(label_0);
	}

	static void smethod_18(ILGenerator ilgenerator_0, OpCode opCode_0, byte byte_0)
	{
		ilgenerator_0.Emit(opCode_0, byte_0);
	}

	MethodInfo method_1(string string_0, Type[] type_1)
	{
		return ((Type)this).GetMethod(string_0, type_1);
	}

	static void smethod_19(ILGenerator ilgenerator_0, OpCode opCode_0, LocalBuilder localBuilder_0)
	{
		ilgenerator_0.Emit(opCode_0, localBuilder_0);
	}

	static int smethod_20(LocalVariableInfo localVariableInfo_0)
	{
		return localVariableInfo_0.LocalIndex;
	}

	static AssemblyName smethod_21(string string_0)
	{
		return new AssemblyName(string_0);
	}

	static AppDomain smethod_22()
	{
		return AppDomain.CurrentDomain;
	}

	static AssemblyBuilder smethod_23(AppDomain appDomain_0, AssemblyName assemblyName_0, AssemblyBuilderAccess assemblyBuilderAccess_0)
	{
		return appDomain_0.DefineDynamicAssembly(assemblyName_0, assemblyBuilderAccess_0);
	}

	static string smethod_24(AssemblyName assemblyName_0)
	{
		return assemblyName_0.Name;
	}

	static string smethod_25(string string_0, string string_1)
	{
		return string_0 + string_1;
	}

	static ModuleBuilder smethod_26(AssemblyBuilder assemblyBuilder_0, string string_0, string string_1)
	{
		return assemblyBuilder_0.DefineDynamicModule(string_0, string_1);
	}

	static MethodBuilder smethod_27(TypeBuilder typeBuilder_0, string string_0, MethodAttributes methodAttributes_0, Type type_1, Type[] type_2)
	{
		return typeBuilder_0.DefineMethod(string_0, methodAttributes_0, type_1, type_2);
	}

	static ILGenerator smethod_28(MethodBuilder methodBuilder_0)
	{
		return methodBuilder_0.GetILGenerator();
	}

	ConstructorInfo method_2(Type[] type_1)
	{
		return ((Type)this).GetConstructor(type_1);
	}

	static CustomAttributeBuilder smethod_29(ConstructorInfo constructorInfo_0, object[] object_0)
	{
		return new CustomAttributeBuilder(constructorInfo_0, object_0);
	}

	static void smethod_30(MethodBuilder methodBuilder_0, CustomAttributeBuilder customAttributeBuilder_0)
	{
		methodBuilder_0.SetCustomAttribute(customAttributeBuilder_0);
	}

	static Type smethod_31(TypeBuilder typeBuilder_0)
	{
		return typeBuilder_0.CreateType();
	}

	static void smethod_32(AssemblyBuilder assemblyBuilder_0, MethodInfo methodInfo_0, PEFileKinds pefileKinds_0)
	{
		assemblyBuilder_0.SetEntryPoint(methodInfo_0, pefileKinds_0);
	}

	static void smethod_33(AssemblyBuilder assemblyBuilder_0, string string_0)
	{
		assemblyBuilder_0.Save(string_0);
	}

	static void smethod_34(string string_0, string string_1)
	{
		File.Move(string_0, string_1);
	}

	static Random smethod_35()
	{
		return new Random();
	}
}
internal sealed class Class10 : IMessageFilter
{
	internal struct Struct4
	{
		public int int_0;

		public int int_1;
	}

	private enum Enum0 : uint
	{
		const_0,
		const_1,
		const_2,
		const_3
	}

	internal enum Enum1 : uint
	{
		const_0,
		const_1,
		const_2
	}

	internal enum Enum2 : uint
	{
		const_0 = 1u,
		const_1
	}

	internal struct Struct5
	{
		public uint uint_0;

		public Enum0 enum0_0;
	}

	public static Class10 class10_0 = new Class10();

	[CompilerGenerated]
	internal EventHandler<EventArgs0> eventHandler_0;

	[SpecialName]
	[CompilerGenerated]
	public void method_0(EventHandler<EventArgs0> eventHandler_1)
	{
		EventHandler<EventArgs0> eventHandler = eventHandler_0;
		EventHandler<EventArgs0> eventHandler2;
		do
		{
			eventHandler2 = eventHandler;
			EventHandler<EventArgs0> value = (EventHandler<EventArgs0>)smethod_0((Delegate)eventHandler2, (Delegate)eventHandler_1);
			eventHandler = Interlocked.CompareExchange(ref eventHandler_0, value, eventHandler2);
		}
		while ((object)eventHandler != eventHandler2);
	}

	protected Class10()
	{
		smethod_1((IMessageFilter)this);
	}

	bool IMessageFilter.PreFilterMessage(ref Message m)
	{
		if (m.Msg == 563L)
		{
			Class171.smethod_249(this, m);
			return true;
		}
		return false;
	}

	static Delegate smethod_0(Delegate delegate_0, Delegate delegate_1)
	{
		return Delegate.Combine(delegate_0, delegate_1);
	}

	static void smethod_1(IMessageFilter imessageFilter_0)
	{
		Application.AddMessageFilter(imessageFilter_0);
	}
}
internal sealed class EventArgs0 : EventArgs
{
	[CompilerGenerated]
	private IntPtr intptr_0;

	[CompilerGenerated]
	private List<string> list_0;

	[CompilerGenerated]
	private int int_0;

	[CompilerGenerated]
	private int int_1;

	[SpecialName]
	[CompilerGenerated]
	public void method_0(IntPtr intptr_1)
	{
		intptr_0 = intptr_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public List<string> method_1()
	{
		return list_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_2(List<string> list_1)
	{
		list_0 = list_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_3(int int_2)
	{
		int_0 = int_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_4(int int_2)
	{
		int_1 = int_2;
	}

	public EventArgs0()
	{
		method_2(new List<string>());
	}
}
internal sealed class Class11 : NativeWindow
{
	private readonly TabControl tabControl_0;

	public Class11(TabControl tabControl_1)
	{
		tabControl_0 = tabControl_1;
		smethod_0((Control)tabControl_1, new EventHandler(method_0));
		smethod_2((NativeWindow)this, smethod_1((Control)tabControl_1));
	}

	void NativeWindow.WndProc(ref Message m)
	{
		if (m.Msg == 4904)
		{
			Class124.Struct36 @struct = (Class124.Struct36)m.GetLParam(typeof(Class124.Struct36));
			@struct.int_0 -= 3;
			@struct.int_2++;
			@struct.int_1--;
			@struct.int_3++;
			Marshal.StructureToPtr((object)@struct, m.LParam, fDeleteOld: true);
		}
		base.WndProc(ref m);
	}

	private void method_0(object sender, EventArgs e)
	{
		smethod_3((Control)tabControl_0, new EventHandler(method_0));
		smethod_4((NativeWindow)this);
	}

	static void smethod_0(Control control_0, EventHandler eventHandler_0)
	{
		control_0.HandleDestroyed += eventHandler_0;
	}

	static IntPtr smethod_1(Control control_0)
	{
		return control_0.Handle;
	}

	static void smethod_2(NativeWindow nativeWindow_0, IntPtr intptr_0)
	{
		nativeWindow_0.AssignHandle(intptr_0);
	}

	static void smethod_3(Control control_0, EventHandler eventHandler_0)
	{
		control_0.HandleDestroyed -= eventHandler_0;
	}

	static void smethod_4(NativeWindow nativeWindow_0)
	{
		nativeWindow_0.ReleaseHandle();
	}
}
[DataContract(Namespace = "")]
internal sealed class Class12
{
	[DataMember(Name = "ProcessName")]
	public string string_0;

	[DataMember(Name = "Modules")]
	public List<Class16> list_0;

	[DataMember(Name = "Warnings")]
	public Class15 class15_0;

	[DataMember(Name = "Options")]
	public Class14 class14_0;

	[DataMember(Name = "LastUpdateCheck")]
	public DateTime dateTime_0;

	public static Class12 class12_0;

	private const string string_1 = "settings.xml";

	public Class12()
	{
		list_0 = new List<Class16>();
		class14_0 = new Class14();
		class15_0 = new Class15();
	}

	static Class12()
	{
		class12_0 = smethod_0(Class178.smethod_0(102));
	}

	public static Class12 smethod_0(string string_2)
	{
		if (!smethod_2(string_2))
		{
			return new Class12();
		}
		try
		{
			DataContractSerializer xmlObjectSerializer_ = smethod_4(smethod_3(typeof(Class12).TypeHandle));
			XmlReader xmlReader = smethod_5(string_2);
			try
			{
				return (Class12)smethod_6((XmlObjectSerializer)xmlObjectSerializer_, xmlReader);
			}
			finally
			{
				if (xmlReader != null)
				{
					smethod_7((IDisposable)xmlReader);
				}
			}
		}
		catch (Exception)
		{
			return new Class12();
		}
	}

	public static void smethod_1()
	{
		DataContractSerializer xmlObjectSerializer_ = smethod_4(smethod_3(typeof(Class12).TypeHandle));
		string string_ = Class178.smethod_0(102);
		XmlWriterSettings xmlWriterSettings_ = smethod_8();
		smethod_9(xmlWriterSettings_, bool_0: true);
		XmlWriter xmlWriter = smethod_10(string_, xmlWriterSettings_);
		try
		{
			smethod_11((XmlObjectSerializer)xmlObjectSerializer_, xmlWriter, (object)class12_0);
		}
		finally
		{
			if (xmlWriter != null)
			{
				smethod_7((IDisposable)xmlWriter);
			}
		}
	}

	static bool smethod_2(string string_2)
	{
		return File.Exists(string_2);
	}

	static Type smethod_3(RuntimeTypeHandle runtimeTypeHandle_0)
	{
		return Type.GetTypeFromHandle(runtimeTypeHandle_0);
	}

	static DataContractSerializer smethod_4(Type type_0)
	{
		return new DataContractSerializer(type_0);
	}

	static XmlReader smethod_5(string string_2)
	{
		return XmlReader.Create(string_2);
	}

	static object smethod_6(XmlObjectSerializer xmlObjectSerializer_0, XmlReader xmlReader_0)
	{
		return xmlObjectSerializer_0.ReadObject(xmlReader_0);
	}

	static void smethod_7(IDisposable idisposable_0)
	{
		idisposable_0.Dispose();
	}

	static XmlWriterSettings smethod_8()
	{
		return new XmlWriterSettings();
	}

	static void smethod_9(XmlWriterSettings xmlWriterSettings_0, bool bool_0)
	{
		xmlWriterSettings_0.Indent = bool_0;
	}

	static XmlWriter smethod_10(string string_2, XmlWriterSettings xmlWriterSettings_0)
	{
		return XmlWriter.Create(string_2, xmlWriterSettings_0);
	}

	static void smethod_11(XmlObjectSerializer xmlObjectSerializer_0, XmlWriter xmlWriter_0, object object_0)
	{
		xmlObjectSerializer_0.WriteObject(xmlWriter_0, object_0);
	}
}
[DataContract(Namespace = "")]
internal sealed class Class13
{
	[DataMember(Name = "HideFromDebugger")]
	public bool bool_0;

	[DataMember(Name = "ManualResolveImports")]
	public bool bool_1;

	[DataMember(Name = "DisableExceptionSupport")]
	public bool bool_2;

	[DataMember(Name = "DisableSEHValidation")]
	public bool bool_3;
}
internal enum Enum3
{
	const_0,
	const_1,
	const_2,
	const_3,
	const_4
}
[AttributeUsage(AttributeTargets.Field)]
internal sealed class Attribute0 : Attribute
{
	[CompilerGenerated]
	private Enum3 enum3_0;

	[SpecialName]
	[CompilerGenerated]
	public Enum3 method_0()
	{
		return enum3_0;
	}

	[SpecialName]
	[CompilerGenerated]
	private void method_1(Enum3 enum3_1)
	{
		enum3_0 = enum3_1;
	}

	public Attribute0(Enum3 enum3_1)
	{
		method_1(enum3_1);
	}
}
namespace ExtremeInjector
{
	[DataContract(Namespace = "")]
	internal sealed class InjectorScrambleOptions
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class ClosureCache__whole_module
		{
			public static readonly ClosureCache__whole_module CacheSlot__whole_module_9 = new ClosureCache__whole_module();

			public static Func<int, int> Delegate__whole_module_9_13_0;

			public static Func<object, bool> Delegate__whole_module_9_13_1;

			internal int Lambda__whole_module_Detect_13_0(int int_0)
			{
				return int_0;
			}

			internal bool Lambda__whole_module_Detect_13_1(object object_0)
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

		[Attribute0(Enum3.const_2)]
		[DataMember(Name = "ScrambleHeaderFields")]
		public bool ScrambleHeaderFields;

		[Attribute0(Enum3.const_2)]
		[DataMember(Name = "RemoveUselessData")]
		public bool RemoveUselessData;

		[Attribute0(Enum3.const_4)]
		[DataMember(Name = "InsertExtraSections")]
		public bool InsertExtraSections;

		[DataMember(Name = "ShiftSectionData")]
		[Attribute0(Enum3.const_3)]
		public bool ShiftSectionData;

		[DataMember(Name = "ModifyAssemblyCode")]
		[Attribute0(Enum3.const_3)]
		public bool ModifyAssemblyCode;

		[Attribute0(Enum3.const_3)]
		[DataMember(Name = "RenameSections")]
		public bool RenameSections;

		[DataMember(Name = "CreateNewEntryPoint")]
		[Attribute0(Enum3.const_4)]
		public bool CreateNewEntryPoint;

		[Attribute0(Enum3.const_2)]
		[DataMember(Name = "ModifyImportTable")]
		public bool ModifyImportTable;

		[Attribute0(Enum3.const_2)]
		[DataMember(Name = "RemoveDebugData")]
		public bool RemoveDebugData;

		[Attribute0(Enum3.const_4)]
		[DataMember(Name = "MoveRelocationTable")]
		public bool MoveRelocationTable;

		[Attribute0(Enum3.const_4)]
		[DataMember(Name = "CreateFakeDebugDirectory")]
		public bool CreateFakeDebugDirectory;

		[DataMember(Name = "StripSectionCharacteristics")]
		[Attribute0(Enum3.const_4)]
		public bool StripSectionCharacteristics;

		[DataMember(Name = "ShiftSectionMemory")]
		[Attribute0(Enum3.const_4)]
		public bool ShiftSectionMemory;

		public Enum3 Detect()
		{
			FieldInfo[] array = ((InjectorScrambleOptions)(object)smethod_0(typeof(InjectorScrambleOptions).TypeHandle)).method_0();
			bool flag = true;
			IEnumerator<int> enumerator = ((int[])smethod_1(smethod_0(typeof(Enum3).TypeHandle))).OrderByDescending((int int_0) => int_0).GetEnumerator();
			try
			{
				while (smethod_4((IEnumerator)enumerator))
				{
					int current = enumerator.Current;
					if (current < 2)
					{
						continue;
					}
					bool flag2 = true;
					FieldInfo[] array2 = array;
					foreach (FieldInfo fieldInfo in array2)
					{
						object obj = smethod_2((MemberInfo)fieldInfo, bool_0: false).FirstOrDefault((object object_0) => ClosureCache__whole_module.smethod_2(ClosureCache__whole_module.smethod_0(object_0), ClosureCache__whole_module.smethod_1(typeof(Attribute0).TypeHandle)));
						if (obj != null)
						{
							int num = (int)((Attribute0)obj).method_0();
							bool num2 = (bool)smethod_3(fieldInfo, (object)this);
							bool flag3 = num2;
							if (num2)
							{
								flag = false;
							}
							if ((current >= num && !flag3) || (current < num && flag3))
							{
								flag2 = false;
							}
						}
					}
					if (flag2)
					{
						return (Enum3)current;
					}
				}
			}
			finally
			{
				if (enumerator != null)
				{
					smethod_5((IDisposable)enumerator);
				}
			}
			if (!flag)
			{
				return Enum3.const_1;
			}
			return Enum3.const_0;
		}

		static Type smethod_0(RuntimeTypeHandle runtimeTypeHandle_0)
		{
			return Type.GetTypeFromHandle(runtimeTypeHandle_0);
		}

		FieldInfo[] method_0()
		{
			return ((Type)this).GetFields();
		}

		static Array smethod_1(Type type_0)
		{
			return Enum.GetValues(type_0);
		}

		static object[] smethod_2(MemberInfo memberInfo_0, bool bool_0)
		{
			return memberInfo_0.GetCustomAttributes(bool_0);
		}

		static object smethod_3(FieldInfo fieldInfo_0, object object_0)
		{
			return fieldInfo_0.GetValue(object_0);
		}

		static bool smethod_4(IEnumerator ienumerator_0)
		{
			return ienumerator_0.MoveNext();
		}

		static void smethod_5(IDisposable idisposable_0)
		{
			idisposable_0.Dispose();
		}
	}
}
[DataContract(Namespace = "")]
internal sealed class Class14
{
	[DataMember(Name = "Method")]
	public int int_0;

	[DataMember(Name = "Advanced")]
	public Class13 class13_0;

	[DataMember(Name = "Scramble")]
	public InjectorScrambleOptions injectorScrambleOptions_0;

	[DataMember(Name = "AutoInject")]
	public bool bool_0;

	[DataMember(Name = "CloseOnInject")]
	public bool bool_1;

	[DataMember(Name = "StealthInject")]
	public bool bool_2;

	[DataMember(Name = "Delay")]
	public int int_1;

	[DataMember(Name = "DelayBetween")]
	public int int_2;

	[DataMember(Name = "ErasePE")]
	public bool bool_3;

	[DataMember(Name = "HideModule")]
	public bool bool_4;

	[DataMember(Name = "Background1")]
	public string string_0;

	[DataMember(Name = "Background2")]
	public string string_1;

	[DataMember(Name = "TextColor")]
	public string string_2;

	[IgnoreDataMember]
	public Enum4 Enum4_0
	{
		get
		{
			if (smethod_1(smethod_0(typeof(Enum4).TypeHandle), (object)int_0))
			{
				return (Enum4)int_0;
			}
			return Enum4.const_0;
		}
		set
		{
			int_0 = (int)value;
		}
	}

	[IgnoreDataMember]
	public Color Color_0
	{
		get
		{
			return smethod_2(string_0);
		}
		set
		{
			string_0 = smethod_3(value);
		}
	}

	[IgnoreDataMember]
	public Color Color_1
	{
		get
		{
			return smethod_2(string_1);
		}
		set
		{
			string_1 = smethod_3(value);
		}
	}

	[IgnoreDataMember]
	public Color Color_2
	{
		get
		{
			return smethod_2(string_2);
		}
		set
		{
			string_2 = smethod_3(value);
		}
	}

	public Class14()
	{
		Color_0 = Color.DodgerBlue;
		Color_1 = Color.DeepSkyBlue;
		Color_2 = Color.White;
		class13_0 = new Class13();
		injectorScrambleOptions_0 = new InjectorScrambleOptions();
	}

	static Type smethod_0(RuntimeTypeHandle runtimeTypeHandle_0)
	{
		return Type.GetTypeFromHandle(runtimeTypeHandle_0);
	}

	static bool smethod_1(Type type_0, object object_0)
	{
		return Enum.IsDefined(type_0, object_0);
	}

	static Color smethod_2(string string_3)
	{
		return ColorTranslator.FromHtml(string_3);
	}

	static string smethod_3(Color color_0)
	{
		return ColorTranslator.ToHtml(color_0);
	}
}
internal enum Enum4
{
	const_0,
	const_1,
	const_2,
	const_3,
	const_4
}
[DataContract(Namespace = "")]
internal sealed class Class15
{
	[DataMember(Name = "LdrpLoadDll")]
	public bool bool_0;

	[DataMember(Name = "ManualMap")]
	public bool bool_1;

	[DataMember(Name = "Scramble")]
	public bool bool_2;
}
[DataContract(Namespace = "")]
internal sealed class Class16
{
	[DataMember(Name = "Path")]
	public string string_0;

	[DataMember(Name = "Enable")]
	public bool bool_0;

	[DataMember(Name = "Export")]
	public string string_1;

	[DataMember(Name = "CallingConvention", EmitDefaultValue = false)]
	public CallingConvention callingConvention_0;

	[DataMember(Name = "Parameters")]
	public List<Class17> list_0;
}
[DataContract(Namespace = "")]
internal sealed class Class17
{
	[DataMember(Name = "Type")]
	public Enum5 enum5_0;

	[DataMember(Name = "Value")]
	public string string_0;
}
[DataContract(Namespace = "")]
internal enum Enum5
{
	[EnumMember(Value = "LPCSTR")]
	LPCSTR,
	[EnumMember(Value = "LPCWSTR")]
	LPCWSTR,
	[EnumMember(Value = "BYTE")]
	BYTE,
	[EnumMember(Value = "WORD")]
	WORD,
	[EnumMember(Value = "DWORD")]
	DWORD,
	[EnumMember(Value = "QWORD")]
	QWORD,
	[EnumMember(Value = "FLOAT")]
	FLOAT
}
internal static class Class18
{
	internal static bool bool_0;

	[STAThread]
	private static void Main(string[] args)
	{
		Class171.smethod_354();
		if (!Class171.smethod_267() && Class171.smethod_69())
		{
			ProcessStartInfo startInfo = new ProcessStartInfo(Assembly.GetExecutingAssembly().Location)
			{
				Verb = Class178.smethod_0(119),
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
		GForm0 mainForm = new GForm0();
		if (args.Length == 1)
		{
			Class171.smethod_349(args);
		}
		Application.Run(mainForm);
	}
}
internal static class Class19
{
}
internal sealed class Class20 : WebClient
{
	[CompilerGenerated]
	private CookieContainer cookieContainer_0;

	public Class20()
	{
		method_1(smethod_0());
	}

	[SpecialName]
	[CompilerGenerated]
	public CookieContainer method_0()
	{
		return cookieContainer_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_1(CookieContainer cookieContainer_1)
	{
		cookieContainer_0 = cookieContainer_1;
	}

	WebRequest WebClient.GetWebRequest(Uri address)
	{
		WebRequest webRequest = base.GetWebRequest(address);
		if (webRequest is HttpWebRequest httpWebRequest)
		{
			smethod_1(httpWebRequest, Class178.smethod_0(128));
			smethod_2(httpWebRequest, Class178.smethod_0(225));
			smethod_4((NameValueCollection)smethod_3((WebRequest)httpWebRequest), Class178.smethod_0(310), Class178.smethod_0(331));
			smethod_4((NameValueCollection)smethod_3((WebRequest)httpWebRequest), Class178.smethod_0(352), Class178.smethod_0(373));
			smethod_5(httpWebRequest, method_0());
			smethod_7(smethod_6(httpWebRequest), bool_0: false);
			smethod_8(httpWebRequest, bool_0: true);
			smethod_9(httpWebRequest, DecompressionMethods.GZip | DecompressionMethods.Deflate);
		}
		return webRequest;
	}

	WebResponse WebClient.GetWebResponse(WebRequest request, IAsyncResult result)
	{
		WebResponse webResponse = base.GetWebResponse(request, result);
		Class171.smethod_334(this, webResponse);
		return webResponse;
	}

	WebResponse WebClient.GetWebResponse(WebRequest request)
	{
		WebResponse webResponse = base.GetWebResponse(request);
		Class171.smethod_334(this, webResponse);
		return webResponse;
	}

	static CookieContainer smethod_0()
	{
		return new CookieContainer();
	}

	static void smethod_1(HttpWebRequest httpWebRequest_0, string string_0)
	{
		httpWebRequest_0.UserAgent = string_0;
	}

	static void smethod_2(HttpWebRequest httpWebRequest_0, string string_0)
	{
		httpWebRequest_0.Accept = string_0;
	}

	static WebHeaderCollection smethod_3(WebRequest webRequest_0)
	{
		return webRequest_0.Headers;
	}

	static void smethod_4(NameValueCollection nameValueCollection_0, string string_0, string string_1)
	{
		nameValueCollection_0.Add(string_0, string_1);
	}

	static void smethod_5(HttpWebRequest httpWebRequest_0, CookieContainer cookieContainer_1)
	{
		httpWebRequest_0.CookieContainer = cookieContainer_1;
	}

	static ServicePoint smethod_6(HttpWebRequest httpWebRequest_0)
	{
		return httpWebRequest_0.ServicePoint;
	}

	static void smethod_7(ServicePoint servicePoint_0, bool bool_0)
	{
		servicePoint_0.Expect100Continue = bool_0;
	}

	static void smethod_8(HttpWebRequest httpWebRequest_0, bool bool_0)
	{
		httpWebRequest_0.AllowAutoRedirect = bool_0;
	}

	static void smethod_9(HttpWebRequest httpWebRequest_0, DecompressionMethods decompressionMethods_0)
	{
		httpWebRequest_0.AutomaticDecompression = decompressionMethods_0;
	}
}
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
internal sealed class Form0 : Form
{
	[CompilerGenerated]
	private Class16 class16_0;

	[CompilerGenerated]
	private Class154 class154_0;

	private IContainer icontainer_0;

	internal GroupBox groupBox_0;

	internal ComboBox comboBox_0;

	internal System.Windows.Forms.Label label_0;

	internal System.Windows.Forms.Label label_1;

	internal DataGridView dataGridView_0;

	internal System.Windows.Forms.Label label_2;

	internal ComboBox comboBox_1;

	internal Button button_0;

	internal TextBox textBox_0;

	internal ComboBox comboBox_2;

	internal DataGridViewTextBoxColumn dataGridViewTextBoxColumn_0;

	internal DataGridViewTextBoxColumn dataGridViewTextBoxColumn_1;

	internal DataGridViewTextBoxColumn dataGridViewTextBoxColumn_2;

	[SpecialName]
	[CompilerGenerated]
	internal Class16 method_0()
	{
		return class16_0;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void method_1(Class16 class16_1)
	{
		class16_0 = class16_1;
	}

	[SpecialName]
	[CompilerGenerated]
	private Class154 method_2()
	{
		return class154_0;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void method_3(Class154 class154_1)
	{
		class154_0 = class154_1;
	}

	public Form0()
	{
		Class171.smethod_22(this);
	}

	internal void method_4(object sender, EventArgs e)
	{
		smethod_1(smethod_0(comboBox_0), (object)Class178.smethod_0(394));
		int int_ = 0;
		if (method_2().method_14() != null)
		{
			foreach (Class152 item in method_2().method_14().list_1)
			{
				if (item.method_0())
				{
					smethod_1(smethod_0(comboBox_0), (object)item.method_4());
					if (smethod_2(item.method_4(), method_0().string_1))
					{
						int_ = smethod_3(smethod_0(comboBox_0)) - 1;
					}
				}
			}
		}
		smethod_4((ListControl)comboBox_0, int_);
		smethod_1(smethod_0(comboBox_1), (object)Class178.smethod_0(395));
		smethod_1(smethod_0(comboBox_1), (object)Class178.smethod_0(408));
		smethod_1(smethod_0(comboBox_1), (object)Class178.smethod_0(417));
		if (method_0().callingConvention_0 != 0)
		{
			if (method_0().callingConvention_0 == CallingConvention.StdCall)
			{
				smethod_4((ListControl)comboBox_1, 0);
			}
			else if (method_0().callingConvention_0 == CallingConvention.Cdecl)
			{
				smethod_4((ListControl)comboBox_1, 1);
			}
			else if (method_0().callingConvention_0 == CallingConvention.FastCall)
			{
				smethod_4((ListControl)comboBox_1, 2);
			}
		}
		else
		{
			smethod_4((ListControl)comboBox_1, 0);
		}
		smethod_1(smethod_0(comboBox_2), (object)Class178.smethod_0(430));
		smethod_1(smethod_0(comboBox_2), (object)Class178.smethod_0(439));
		smethod_1(smethod_0(comboBox_2), (object)Class178.smethod_0(452));
		smethod_1(smethod_0(comboBox_2), (object)Class178.smethod_0(461));
		smethod_1(smethod_0(comboBox_2), (object)Class178.smethod_0(470));
		smethod_1(smethod_0(comboBox_2), (object)Class178.smethod_0(479));
		smethod_1(smethod_0(comboBox_2), (object)Class178.smethod_0(488));
		if (method_0().list_0 == null)
		{
			return;
		}
		foreach (Class17 item2 in method_0().list_0)
		{
			Class171.smethod_337(this, item2.string_0, item2.enum5_0, bool_0: false);
		}
	}

	internal void method_5(object sender, EventArgs e)
	{
		bool flag = smethod_5((ListControl)comboBox_0) != 0;
		ComboBox control_ = comboBox_1;
		DataGridView control_2 = dataGridView_0;
		ComboBox control_3 = comboBox_2;
		TextBox control_4 = textBox_0;
		bool flag2;
		smethod_6((Control)button_0, flag2 = flag);
		bool flag3;
		smethod_6((Control)control_4, flag3 = flag2);
		bool flag4;
		smethod_6((Control)control_3, flag4 = flag3);
		bool bool_;
		smethod_6((Control)control_2, bool_ = flag4);
		smethod_6((Control)control_, bool_);
		method_0().string_1 = ((smethod_5((ListControl)comboBox_0) != 0) ? smethod_8(smethod_7(comboBox_0)) : string.Empty);
	}

	internal void method_6(object sender, EventArgs e)
	{
		if (smethod_5((ListControl)comboBox_1) == 0)
		{
			method_0().callingConvention_0 = CallingConvention.StdCall;
		}
		else if (smethod_5((ListControl)comboBox_1) == 1)
		{
			method_0().callingConvention_0 = CallingConvention.Cdecl;
		}
		else if (smethod_5((ListControl)comboBox_1) == 2)
		{
			method_0().callingConvention_0 = CallingConvention.FastCall;
		}
	}

	internal void method_7(object sender, EventArgs e)
	{
		if (smethod_5((ListControl)comboBox_2) != -1 && Class171.smethod_337(this, smethod_9((Control)textBox_0), (Enum5)smethod_5((ListControl)comboBox_2), bool_0: true))
		{
			smethod_10((Control)textBox_0);
		}
	}

	internal void method_8(object sender, DataGridViewRowsAddedEventArgs e)
	{
		int num = 0;
		IEnumerator enumerator = smethod_12((IEnumerable)smethod_11(dataGridView_0));
		try
		{
			while (enumerator.MoveNext())
			{
				DataGridViewCell dataGridViewCell = smethod_15(smethod_14((DataGridViewRow)smethod_13(enumerator)), 0);
				int num2 = num + 1;
				num = num2;
				dataGridViewCell.Value = num2.ToString();
			}
		}
		finally
		{
			IDisposable disposable = enumerator as IDisposable;
			if (disposable != null)
			{
				disposable.Dispose();
			}
		}
	}

	internal void method_9(object sender, DataGridViewRowsRemovedEventArgs e)
	{
		method_0().list_0.RemoveAt(smethod_16(e));
		int num = 0;
		IEnumerator enumerator = smethod_12((IEnumerable)smethod_11(dataGridView_0));
		try
		{
			while (enumerator.MoveNext())
			{
				DataGridViewCell dataGridViewCell = smethod_15(smethod_14((DataGridViewRow)smethod_13(enumerator)), 0);
				int num2 = num + 1;
				num = num2;
				dataGridViewCell.Value = num2.ToString();
			}
		}
		finally
		{
			IDisposable disposable = enumerator as IDisposable;
			if (disposable != null)
			{
				disposable.Dispose();
			}
		}
	}

	void Form.Dispose(bool disposing)
	{
		if (disposing && icontainer_0 != null)
		{
			smethod_17((IDisposable)icontainer_0);
		}
		Dispose(disposing);
	}

	static ComboBox.ObjectCollection smethod_0(ComboBox comboBox_3)
	{
		return comboBox_3.Items;
	}

	static int smethod_1(ComboBox.ObjectCollection objectCollection_0, object object_0)
	{
		return objectCollection_0.Add(object_0);
	}

	static bool smethod_2(string string_0, string string_1)
	{
		return string_0 == string_1;
	}

	static int smethod_3(ComboBox.ObjectCollection objectCollection_0)
	{
		return objectCollection_0.Count;
	}

	static void smethod_4(ListControl listControl_0, int int_0)
	{
		listControl_0.SelectedIndex = int_0;
	}

	static int smethod_5(ListControl listControl_0)
	{
		return listControl_0.SelectedIndex;
	}

	static void smethod_6(Control control_0, bool bool_0)
	{
		control_0.Enabled = bool_0;
	}

	static object smethod_7(ComboBox comboBox_3)
	{
		return comboBox_3.SelectedItem;
	}

	static string smethod_8(object object_0)
	{
		return object_0.ToString();
	}

	static string smethod_9(Control control_0)
	{
		return control_0.Text;
	}

	static void smethod_10(Control control_0)
	{
		control_0.ResetText();
	}

	static DataGridViewRowCollection smethod_11(DataGridView dataGridView_1)
	{
		return dataGridView_1.Rows;
	}

	static IEnumerator smethod_12(IEnumerable ienumerable_0)
	{
		return ienumerable_0.GetEnumerator();
	}

	static object smethod_13(IEnumerator ienumerator_0)
	{
		return ienumerator_0.Current;
	}

	static DataGridViewCellCollection smethod_14(DataGridViewRow dataGridViewRow_0)
	{
		return dataGridViewRow_0.Cells;
	}

	static DataGridViewCell smethod_15(DataGridViewCellCollection dataGridViewCellCollection_0, int int_0)
	{
		return dataGridViewCellCollection_0[int_0];
	}

	static int smethod_16(DataGridViewRowsRemovedEventArgs dataGridViewRowsRemovedEventArgs_0)
	{
		return dataGridViewRowsRemovedEventArgs_0.RowIndex;
	}

	static void smethod_17(IDisposable idisposable_0)
	{
		idisposable_0.Dispose();
	}
}
public sealed class GForm0 : Form
{
	internal sealed class Class21
	{
		[CompilerGenerated]
		private Class16 class16_0;

		[SpecialName]
		[CompilerGenerated]
		public Class16 method_0()
		{
			return class16_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1(Class16 class16_1)
		{
			class16_0 = class16_1;
		}

		public Class21(Class16 class16_1)
		{
			method_1(class16_1 ?? new Class16
			{
				bool_0 = true
			});
		}
	}

	[CompilerGenerated]
	internal sealed class Class22
	{
		public Class21 class21_0;

		internal bool method_0(Class152 class152_0)
		{
			return smethod_0(class152_0.method_4(), class21_0.method_0().string_1);
		}

		static bool smethod_0(string string_0, string string_1)
		{
			return string_0 == string_1;
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class Class23
	{
		public static readonly Class23 CacheSlot__whole_module_9 = new Class23();

		public static WaitCallback Delegate__whole_module_9_4_1;

		public static Func<DataGridViewRow, Class21> Delegate__whole_module_9_8_0;

		public static Func<Class21, bool> Delegate__whole_module_9_8_1;

		internal void method_0(object object_0)
		{
			Class171.smethod_401();
		}

		internal Class21 method_1(DataGridViewRow dataGridViewRow_0)
		{
			return (Class21)smethod_0((DataGridViewBand)dataGridViewRow_0);
		}

		internal bool method_2(Class21 class21_0)
		{
			return class21_0.method_0().bool_0;
		}

		static object smethod_0(DataGridViewBand dataGridViewBand_0)
		{
			return dataGridViewBand_0.Tag;
		}
	}

	[CompilerGenerated]
	internal sealed class Class24
	{
		public Class21[] class21_0;

		public Enum3 enum3_0;

		public GForm0 gform0_0;

		internal void method_0(object object_0)
		{
			Class26 closure8_0 = new Class26
			{
				class24_0 = this
			};
			Class171.smethod_208(gform0_0, Class12.class12_0.class14_0.int_1, Class178.smethod_0(3411));
			closure8_0.bool_0 = false;
			Class21[] array = class21_0;
			IntPtr intptr_ = default(IntPtr);
			foreach (Class21 @class in array)
			{
				Class25 closure8_1 = new Class25
				{
					class26_0 = closure8_0
				};
				if (!smethod_0(Class171.smethod_238(@class)))
				{
					continue;
				}
				closure8_1.string_0 = smethod_1(Class171.smethod_238(@class));
				smethod_2((Control)gform0_0, (Delegate)(Action)delegate
				{
					Class25.smethod_1((Control)closure8_1.class26_0.class24_0.gform0_0.label_1, Class25.smethod_0(Class178.smethod_0(3602), closure8_1.string_0, Class178.smethod_0(1864)));
				});
				GForm0 gForm = gform0_0;
				string string_ = Class171.smethod_238(@class);
				Enum3 @enum = enum3_0;
				if (Class171.smethod_212(ref intptr_, gForm, @enum, string_))
				{
					closure8_1.class26_0.bool_0 = true;
				}
				if (closure8_1.class26_0.bool_0 && !smethod_3(@class.method_0().string_1))
				{
					smethod_2((Control)gform0_0, (Delegate)(Action)delegate
					{
						Class25.smethod_1((Control)closure8_1.class26_0.class24_0.gform0_0.label_1, Class25.smethod_0(Class178.smethod_0(3619), closure8_1.string_0, Class178.smethod_0(3656)));
					});
					try
					{
						closure8_1.class26_0.bool_0 = Class171.smethod_37(@class, intptr_, gform0_0);
					}
					catch (Exception exception_)
					{
						Class171.smethod_157(gform0_0, Class178.smethod_0(3464), exception_);
						closure8_1.class26_0.bool_0 = false;
					}
				}
				Class171.smethod_208(gform0_0, Class12.class12_0.class14_0.int_2, Class178.smethod_0(3533));
			}
			smethod_2((Control)gform0_0, (Delegate)(Action)delegate
			{
				GForm0 gForm2 = closure8_0.class24_0.gform0_0;
				Class171.smethod_345(closure8_0.bool_0, gForm2);
			});
		}

		static bool smethod_0(string string_0)
		{
			return File.Exists(string_0);
		}

		static string smethod_1(string string_0)
		{
			return Path.GetFileName(string_0);
		}

		static object smethod_2(Control control_0, Delegate delegate_0)
		{
			return control_0.Invoke(delegate_0);
		}

		static bool smethod_3(string string_0)
		{
			return string.IsNullOrEmpty(string_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class25
	{
		public string string_0;

		public Class26 class26_0;

		internal void method_0()
		{
			smethod_1((Control)class26_0.class24_0.gform0_0.label_1, smethod_0(Class178.smethod_0(3602), string_0, Class178.smethod_0(1864)));
		}

		internal void method_1()
		{
			smethod_1((Control)class26_0.class24_0.gform0_0.label_1, smethod_0(Class178.smethod_0(3619), string_0, Class178.smethod_0(3656)));
		}

		static string smethod_0(string string_1, string string_2, string string_3)
		{
			return string_1 + string_2 + string_3;
		}

		static void smethod_1(Control control_0, string string_1)
		{
			control_0.Text = string_1;
		}
	}

	[CompilerGenerated]
	private sealed class Class26
	{
		public bool bool_0;

		public Class24 class24_0;

		internal void method_0()
		{
			GForm0 gform0_ = class24_0.gform0_0;
			Class171.smethod_345(bool_0, gform0_);
		}
	}

	[CompilerGenerated]
	internal sealed class Class27
	{
		public string string_0;

		public int int_0;

		public GForm0 gform0_0;
	}

	[CompilerGenerated]
	internal sealed class Class28
	{
		public int int_0;

		public Class27 class27_0;

		internal void method_0()
		{
			smethod_1((Control)class27_0.gform0_0.label_1, smethod_0(class27_0.string_0, (object)((float)(class27_0.int_0 - int_0) / 1000f)));
		}

		static string smethod_0(string string_0, object object_0)
		{
			return string.Format(string_0, object_0);
		}

		static void smethod_1(Control control_0, string string_0)
		{
			control_0.Text = string_0;
		}
	}

	[CompilerGenerated]
	internal sealed class Class29
	{
		public string string_0;

		public string string_1;

		public Class30 class30_0;

		internal void method_0()
		{
			smethod_2((IWin32Window)class30_0.gform0_0, smethod_1(new string[9]
			{
				Class178.smethod_0(3661),
				string_0,
				Class178.smethod_0(3738),
				smethod_0(class30_0.string_0),
				Class178.smethod_0(3747),
				string_1,
				Class178.smethod_0(3760),
				class30_0.gform0_0.gclass2_0.method_2(),
				Class178.smethod_0(3777)
			}), Class178.smethod_0(599), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		}

		static string smethod_0(string string_2)
		{
			return Path.GetFileName(string_2);
		}

		static string smethod_1(string[] string_2)
		{
			return string.Concat(string_2);
		}

		static DialogResult smethod_2(IWin32Window iwin32Window_0, string string_2, string string_3, MessageBoxButtons messageBoxButtons_0, MessageBoxIcon messageBoxIcon_0)
		{
			return MessageBox.Show(iwin32Window_0, string_2, string_3, messageBoxButtons_0, messageBoxIcon_0);
		}
	}

	[CompilerGenerated]
	internal sealed class Class30
	{
		public string string_0;

		public GForm0 gform0_0;
	}

	[CompilerGenerated]
	internal sealed class Class31
	{
		public string string_0;

		public Exception exception_0;

		public GForm0 gform0_0;

		internal void method_0()
		{
			smethod_0((IWin32Window)gform0_0, Class171.smethod_340(string_0, exception_0, bool_0: true), Class178.smethod_0(599), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		}

		static DialogResult smethod_0(IWin32Window iwin32Window_0, string string_1, string string_2, MessageBoxButtons messageBoxButtons_0, MessageBoxIcon messageBoxIcon_0)
		{
			return MessageBox.Show(iwin32Window_0, string_1, string_2, messageBoxButtons_0, messageBoxIcon_0);
		}
	}

	internal GClass2 gclass2_0;

	internal static readonly Dictionary<Enum4, Type> dictionary_0 = new Dictionary<Enum4, Type>
	{
		{
			Enum4.const_0,
			smethod_33(typeof(Class87).TypeHandle)
		},
		{
			Enum4.const_2,
			smethod_33(typeof(Class88).TypeHandle)
		},
		{
			Enum4.const_3,
			smethod_33(typeof(Class86).TypeHandle)
		},
		{
			Enum4.const_1,
			smethod_33(typeof(Class90).TypeHandle)
		}
	};

	internal IContainer icontainer_0;

	internal System.Windows.Forms.Label label_0;

	internal TextBox textBox_0;

	internal Button button_0;

	internal PictureBox pictureBox_0;

	internal System.Windows.Forms.Label label_1;

	internal System.Windows.Forms.Timer timer_0;

	internal Panel panel_0;

	internal System.Windows.Forms.Label label_2;

	internal DataGridView dataGridView_0;

	internal Button button_1;

	internal Button button_2;

	internal Button button_3;

	internal Button button_4;

	internal Button button_5;

	internal Button button_6;

	internal Button button_7;

	internal DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn_0;

	internal DataGridViewTextBoxColumn dataGridViewTextBoxColumn_0;

	internal DataGridViewButtonColumn dataGridViewButtonColumn_0;

	public GForm0()
	{
		Class171.smethod_378(this);
		Class171.smethod_336();
		smethod_0(timer_0);
		Class171.smethod_4(Class10.class10_0, smethod_1((Control)dataGridView_0));
		Class10.class10_0.method_0(delegate(object sender, EventArgs0 e)
		{
			foreach (string item in e.method_1())
			{
				Class171.smethod_344(bool_0: true, (Class16)null, bool_1: true, this, item);
			}
			Class12.smethod_1();
		});
		if (Class127.bool_1)
		{
			smethod_2(dataGridView_0, DataGridViewHeaderBorderStyle.None);
		}
		foreach (Class16 item2 in Class12.class12_0.list_0)
		{
			string string_ = item2.string_0;
			Class171.smethod_344(item2.bool_0, item2, bool_1: false, this, string_);
		}
		smethod_3((Control)textBox_0, Class12.class12_0.string_0);
		Class171.smethod_284(this);
		if (DateTime.Now.Subtract(Class12.class12_0.dateTime_0).TotalDays >= 7.0)
		{
			Class12.class12_0.dateTime_0 = DateTime.Now;
			ThreadPool.QueueUserWorkItem(delegate
			{
				Class171.smethod_401();
			});
		}
		Class171.smethod_79(this);
		Class12.smethod_1();
	}

	internal void method_0(object sender, EventArgs e)
	{
		GClass2 gClass = Class171.smethod_45();
		if (gClass != null)
		{
			Class171.smethod_375(this, gClass);
			smethod_3((Control)textBox_0, gClass.method_2());
		}
	}

	internal void method_1(object sender, EventArgs e)
	{
		Class171.smethod_422(this);
	}

	internal void method_2(object sender, EventArgs e)
	{
		if (gclass2_0 != null)
		{
			if (Class12.class12_0.class14_0.bool_0 && Class171.smethod_153(this).Length != 0)
			{
				smethod_4(timer_0);
				Class171.smethod_10(this);
				return;
			}
			if (!Class171.smethod_297(gclass2_0))
			{
				return;
			}
		}
		smethod_4(timer_0);
		Class171.smethod_422(this);
		smethod_0(timer_0);
	}

	internal void method_3(object sender, PaintEventArgs e)
	{
		if (smethod_5((Form)this).IsEmpty)
		{
			return;
		}
		Rectangle rect = new Rectangle(0, 0, base.ClientSize.Width, base.ClientSize.Height);
		using (LinearGradientBrush brush = new LinearGradientBrush(rect, Class12.class12_0.class14_0.Color_0, Class12.class12_0.class14_0.Color_1, 90f))
		{
			e.Graphics.FillRectangle(brush, rect);
		}
	}

	internal void method_4(object sender, EventArgs e)
	{
		smethod_7(smethod_6(dataGridView_0));
		Class12.class12_0.list_0.Clear();
		Class12.smethod_1();
	}

	internal void method_5(object sender, EventArgs e)
	{
		if (smethod_9((BaseCollection)smethod_8(dataGridView_0)) > 0)
		{
			DataGridViewRow dataGridViewRow = smethod_10(smethod_8(dataGridView_0), 0);
			smethod_11(smethod_6(dataGridView_0), dataGridViewRow);
			Class12.class12_0.list_0.Remove(((Class21)smethod_12((DataGridViewBand)dataGridViewRow)).method_0());
			Class12.smethod_1();
		}
	}

	internal void method_6(object sender, EventArgs e)
	{
		if (smethod_9((BaseCollection)smethod_8(dataGridView_0)) != 0)
		{
			Class171.smethod_111(this, smethod_13((DataGridViewBand)smethod_10(smethod_8(dataGridView_0), 0)));
		}
	}

	internal void method_7(object sender, EventArgs e)
	{
		OpenFileDialog openFileDialog = smethod_14();
		try
		{
			smethod_15((FileDialog)openFileDialog, Class178.smethod_0(497));
			if (smethod_16((CommonDialog)openFileDialog) == DialogResult.OK)
			{
				Class171.smethod_344(bool_0: true, (Class16)null, bool_1: true, this, smethod_17((FileDialog)openFileDialog));
				Class12.smethod_1();
			}
		}
		finally
		{
			if (openFileDialog != null)
			{
				smethod_18((IDisposable)openFileDialog);
			}
		}
	}

	internal void method_8(object sender, DataGridViewCellMouseEventArgs e)
	{
		if (smethod_19(e) == 0)
		{
			Class171.smethod_111(this, smethod_20(e));
		}
		else if (smethod_19(e) == 2)
		{
			Class171.smethod_6((Class21)smethod_12((DataGridViewBand)smethod_21(smethod_6(dataGridView_0), smethod_20(e))));
		}
	}

	internal void method_9(object sender, EventArgs e)
	{
		if (gclass2_0 != null)
		{
			Class171.smethod_210(gclass2_0);
		}
	}

	internal void method_10(object sender, EventArgs e)
	{
		smethod_22((Control)this);
	}

	internal void method_11(object sender, EventArgs e)
	{
		smethod_23((Form)new Form1(), (IWin32Window)this);
	}

	internal void method_12(object sender, EventArgs e)
	{
		Class171.smethod_239(gclass2_0);
		smethod_24((Control)this);
		Class171.smethod_284(this);
	}

	internal void method_13(object sender, EventArgs e)
	{
		Class171.smethod_10(this);
	}

	internal void method_14(object sender, EventArgs e)
	{
		DoubleBuffered = true;
		if (Class18.bool_0)
		{
			smethod_3((Control)this, Class171.smethod_270(smethod_25(Class127.random_0, 10, 25)));
		}
	}

	internal void method_15(object sender, MouseEventArgs e)
	{
		if (smethod_26((Control)button_5) || smethod_28((Control)this, smethod_27(e)) != button_5)
		{
			return;
		}
		if (!smethod_30(smethod_29((Control)textBox_0)))
		{
			if (!Class12.class12_0.class14_0.bool_0)
			{
				smethod_31(Class178.smethod_0(859), Class178.smethod_0(599), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			}
			else
			{
				smethod_31(smethod_32(Class178.smethod_0(628), smethod_29((Control)textBox_0), Class178.smethod_0(705)), Class178.smethod_0(599), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
		}
		else
		{
			smethod_31(Class178.smethod_0(518), Class178.smethod_0(599), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		}
	}

	void Form.Dispose(bool disposing)
	{
		if (disposing && icontainer_0 != null)
		{
			smethod_18((IDisposable)icontainer_0);
		}
		Dispose(disposing);
	}

	[CompilerGenerated]
	private void method_16(object sender, EventArgs0 e)
	{
		foreach (string item in e.method_1())
		{
			Class171.smethod_344(bool_0: true, (Class16)null, bool_1: true, this, item);
		}
		Class12.smethod_1();
	}

	static void smethod_0(System.Windows.Forms.Timer timer_1)
	{
		timer_1.Start();
	}

	static IntPtr smethod_1(Control control_0)
	{
		return control_0.Handle;
	}

	static void smethod_2(DataGridView dataGridView_1, DataGridViewHeaderBorderStyle dataGridViewHeaderBorderStyle_0)
	{
		dataGridView_1.ColumnHeadersBorderStyle = dataGridViewHeaderBorderStyle_0;
	}

	static void smethod_3(Control control_0, string string_0)
	{
		control_0.Text = string_0;
	}

	static void smethod_4(System.Windows.Forms.Timer timer_1)
	{
		timer_1.Stop();
	}

	static Size smethod_5(Form form_0)
	{
		return form_0.ClientSize;
	}

	static DataGridViewRowCollection smethod_6(DataGridView dataGridView_1)
	{
		return dataGridView_1.Rows;
	}

	static void smethod_7(DataGridViewRowCollection dataGridViewRowCollection_0)
	{
		dataGridViewRowCollection_0.Clear();
	}

	static DataGridViewSelectedRowCollection smethod_8(DataGridView dataGridView_1)
	{
		return dataGridView_1.SelectedRows;
	}

	static int smethod_9(BaseCollection baseCollection_0)
	{
		return baseCollection_0.Count;
	}

	static DataGridViewRow smethod_10(DataGridViewSelectedRowCollection dataGridViewSelectedRowCollection_0, int int_0)
	{
		return dataGridViewSelectedRowCollection_0[int_0];
	}

	static void smethod_11(DataGridViewRowCollection dataGridViewRowCollection_0, DataGridViewRow dataGridViewRow_0)
	{
		dataGridViewRowCollection_0.Remove(dataGridViewRow_0);
	}

	static object smethod_12(DataGridViewBand dataGridViewBand_0)
	{
		return dataGridViewBand_0.Tag;
	}

	static int smethod_13(DataGridViewBand dataGridViewBand_0)
	{
		return dataGridViewBand_0.Index;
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

	static void smethod_18(IDisposable idisposable_0)
	{
		idisposable_0.Dispose();
	}

	static int smethod_19(DataGridViewCellMouseEventArgs dataGridViewCellMouseEventArgs_0)
	{
		return dataGridViewCellMouseEventArgs_0.ColumnIndex;
	}

	static int smethod_20(DataGridViewCellMouseEventArgs dataGridViewCellMouseEventArgs_0)
	{
		return dataGridViewCellMouseEventArgs_0.RowIndex;
	}

	static DataGridViewRow smethod_21(DataGridViewRowCollection dataGridViewRowCollection_0, int int_0)
	{
		return dataGridViewRowCollection_0[int_0];
	}

	static void smethod_22(Control control_0)
	{
		control_0.Refresh();
	}

	static DialogResult smethod_23(Form form_0, IWin32Window iwin32Window_0)
	{
		return form_0.ShowDialog(iwin32Window_0);
	}

	static void smethod_24(Control control_0)
	{
		control_0.Invalidate();
	}

	static int smethod_25(Random random_0, int int_0, int int_1)
	{
		return random_0.Next(int_0, int_1);
	}

	static bool smethod_26(Control control_0)
	{
		return control_0.Enabled;
	}

	static Point smethod_27(MouseEventArgs mouseEventArgs_0)
	{
		return mouseEventArgs_0.Location;
	}

	static Control smethod_28(Control control_0, Point point_0)
	{
		return control_0.GetChildAtPoint(point_0);
	}

	static string smethod_29(Control control_0)
	{
		return control_0.Text;
	}

	static bool smethod_30(string string_0)
	{
		return string.IsNullOrEmpty(string_0);
	}

	static DialogResult smethod_31(string string_0, string string_1, MessageBoxButtons messageBoxButtons_0, MessageBoxIcon messageBoxIcon_0)
	{
		return MessageBox.Show(string_0, string_1, messageBoxButtons_0, messageBoxIcon_0);
	}

	static string smethod_32(string string_0, string string_1, string string_2)
	{
		return string_0 + string_1 + string_2;
	}

	static Type smethod_33(RuntimeTypeHandle runtimeTypeHandle_0)
	{
		return Type.GetTypeFromHandle(runtimeTypeHandle_0);
	}
}
internal sealed class Form1 : Form
{
	private IContainer icontainer_0;

	internal Panel panel_0;

	internal System.Windows.Forms.Label label_0;

	internal System.Windows.Forms.Label label_1;

	internal System.Windows.Forms.Label label_2;

	internal System.Windows.Forms.Label label_3;

	internal PictureBox pictureBox_0;

	internal LinkLabel linkLabel_0;

	internal System.Windows.Forms.Label label_4;

	public Form1()
	{
		Class171.smethod_302(this);
		Version version_ = smethod_2(smethod_1(smethod_0()));
		smethod_6((Control)label_0, smethod_5((object)smethod_3(version_), (object)Class178.smethod_0(952), (object)smethod_4(version_)));
		if (smethod_7(version_) != 0)
		{
			System.Windows.Forms.Label control_ = label_0;
			smethod_6((Control)control_, smethod_5((object)smethod_8((Control)control_), (object)Class178.smethod_0(952), (object)smethod_7(version_)));
		}
	}

	internal void method_0(object sender, LinkLabelLinkClickedEventArgs e)
	{
		smethod_9(Class178.smethod_0(957));
	}

	void Form.Dispose(bool disposing)
	{
		if (disposing && icontainer_0 != null)
		{
			smethod_10((IDisposable)icontainer_0);
		}
		Dispose(disposing);
	}

	static Assembly smethod_0()
	{
		return Assembly.GetExecutingAssembly();
	}

	static AssemblyName smethod_1(Assembly assembly_0)
	{
		return assembly_0.GetName();
	}

	static Version smethod_2(AssemblyName assemblyName_0)
	{
		return assemblyName_0.Version;
	}

	static int smethod_3(Version version_0)
	{
		return version_0.Major;
	}

	static int smethod_4(Version version_0)
	{
		return version_0.Minor;
	}

	static string smethod_5(object object_0, object object_1, object object_2)
	{
		return string.Concat(object_0, object_1, object_2);
	}

	static void smethod_6(Control control_0, string string_0)
	{
		control_0.Text = string_0;
	}

	static int smethod_7(Version version_0)
	{
		return version_0.Build;
	}

	static string smethod_8(Control control_0)
	{
		return control_0.Text;
	}

	static Process smethod_9(string string_0)
	{
		return Process.Start(string_0);
	}

	static void smethod_10(IDisposable idisposable_0)
	{
		idisposable_0.Dispose();
	}
}
public sealed class GForm1 : Form
{
	internal sealed class Class32
	{
		[CompilerGenerated]
		private sealed class Class33
		{
			public string string_0;

			public Func<object, bool> func_0;

			internal bool method_0(FieldInfo fieldInfo_0)
			{
				return smethod_0((MemberInfo)fieldInfo_0, bool_0: false).Any((object object_0) => object_0 is DataMemberAttribute && smethod_2(smethod_1((DataMemberAttribute)object_0), string_0));
			}

			internal bool method_1(object object_0)
			{
				if (object_0 is DataMemberAttribute)
				{
					return smethod_2(smethod_1((DataMemberAttribute)object_0), string_0);
				}
				return false;
			}

			static object[] smethod_0(MemberInfo memberInfo_0, bool bool_0)
			{
				return memberInfo_0.GetCustomAttributes(bool_0);
			}

			static string smethod_1(DataMemberAttribute dataMemberAttribute_0)
			{
				return dataMemberAttribute_0.Name;
			}

			static bool smethod_2(string string_1, string string_2)
			{
				return string_1 == string_2;
			}
		}

		[CompilerGenerated]
		private CheckBox checkBox_0;

		[CompilerGenerated]
		private FieldInfo fieldInfo_0;

		[SpecialName]
		[CompilerGenerated]
		public CheckBox method_0()
		{
			return checkBox_0;
		}

		[SpecialName]
		[CompilerGenerated]
		private void method_1(CheckBox checkBox_1)
		{
			checkBox_0 = checkBox_1;
		}

		[SpecialName]
		[CompilerGenerated]
		public FieldInfo method_2()
		{
			return fieldInfo_0;
		}

		[SpecialName]
		[CompilerGenerated]
		private void method_3(FieldInfo fieldInfo_1)
		{
			fieldInfo_0 = fieldInfo_1;
		}

		public Class32(string string_0, CheckBox checkBox_1)
		{
			method_1(checkBox_1);
			method_3(((Class32)(object)smethod_0(typeof(InjectorScrambleOptions).TypeHandle)).method_4().First((FieldInfo fieldInfo_0) => Class33.smethod_0((MemberInfo)fieldInfo_0, bool_0: false).Any((object object_0) => object_0 is DataMemberAttribute && Class33.smethod_2(Class33.smethod_1((DataMemberAttribute)object_0), string_0))));
		}

		static Type smethod_0(RuntimeTypeHandle runtimeTypeHandle_0)
		{
			return Type.GetTypeFromHandle(runtimeTypeHandle_0);
		}

		FieldInfo[] method_4()
		{
			return ((Type)this).GetFields();
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class Class34
	{
		public static readonly Class34 CacheSlot__whole_module_9 = new Class34();

		public static EventHandler Delegate__whole_module_9_3_0;

		internal void method_0(object sender, EventArgs e)
		{
			if (sender is CheckBox checkBox)
			{
				FieldInfo fieldInfo_ = smethod_0((Control)checkBox) as FieldInfo;
				if (!smethod_1(fieldInfo_, (FieldInfo)null))
				{
					smethod_3(fieldInfo_, (object)Class12.class12_0.class14_0.injectorScrambleOptions_0, (object)smethod_2(checkBox));
				}
			}
		}

		static object smethod_0(Control control_0)
		{
			return control_0.Tag;
		}

		static bool smethod_1(FieldInfo fieldInfo_0, FieldInfo fieldInfo_1)
		{
			return fieldInfo_0 == fieldInfo_1;
		}

		static bool smethod_2(CheckBox checkBox_0)
		{
			return checkBox_0.Checked;
		}

		static void smethod_3(FieldInfo fieldInfo_0, object object_0, object object_1)
		{
			fieldInfo_0.SetValue(object_0, object_1);
		}
	}

	private IContainer icontainer_0;

	internal GroupBox groupBox_0;

	internal CheckBox checkBox_0;

	internal CheckBox checkBox_1;

	internal GroupBox groupBox_1;

	internal CheckBox checkBox_2;

	internal CheckBox checkBox_3;

	internal CheckBox checkBox_4;

	internal CheckBox checkBox_5;

	internal CheckBox checkBox_6;

	internal GroupBox groupBox_2;

	internal CheckBox checkBox_7;

	internal CheckBox checkBox_8;

	internal CheckBox checkBox_9;

	internal CheckBox checkBox_10;

	internal CheckBox checkBox_11;

	internal CheckBox checkBox_12;

	public GForm1()
	{
		Class171.smethod_229(this);
		smethod_0(checkBox_3, (EventHandler)delegate
		{
			Class171.smethod_232(this);
		});
		Class171.smethod_104(this, (IEnumerable<Class32>)new Class32[13]
		{
			new Class32(Class178.smethod_0(1018), checkBox_0),
			new Class32(Class178.smethod_0(1047), checkBox_1),
			new Class32(Class178.smethod_0(1072), checkBox_3),
			new Class32(Class178.smethod_0(1101), checkBox_2),
			new Class32(Class178.smethod_0(1126), checkBox_4),
			new Class32(Class178.smethod_0(1151), checkBox_5),
			new Class32(Class178.smethod_0(1172), checkBox_6),
			new Class32(Class178.smethod_0(1201), checkBox_8),
			new Class32(Class178.smethod_0(1226), checkBox_10),
			new Class32(Class178.smethod_0(1247), checkBox_7),
			new Class32(Class178.smethod_0(1276), checkBox_9),
			new Class32(Class178.smethod_0(1309), checkBox_12),
			new Class32(Class178.smethod_0(1334), checkBox_11)
		});
		Class171.smethod_232(this);
	}

	void Form.Dispose(bool disposing)
	{
		if (disposing && icontainer_0 != null)
		{
			smethod_1((IDisposable)icontainer_0);
		}
		Dispose(disposing);
	}

	[CompilerGenerated]
	private void method_0(object sender, EventArgs e)
	{
		Class171.smethod_232(this);
	}

	static void smethod_0(CheckBox checkBox_13, EventHandler eventHandler_0)
	{
		checkBox_13.CheckedChanged += eventHandler_0;
	}

	static void smethod_1(IDisposable idisposable_0)
	{
		idisposable_0.Dispose();
	}
}
internal sealed class Form2 : Form
{
	private IContainer icontainer_0;

	internal GroupBox groupBox_0;

	internal CheckBox checkBox_0;

	internal CheckBox checkBox_1;

	internal GroupBox groupBox_1;

	internal CheckBox checkBox_2;

	internal CheckBox checkBox_3;

	public Form2()
	{
		Class171.smethod_228(this);
		smethod_0(checkBox_2, Class12.class12_0.class14_0.class13_0.bool_0);
		smethod_0(checkBox_1, Class12.class12_0.class14_0.class13_0.bool_1);
		smethod_0(checkBox_0, Class12.class12_0.class14_0.class13_0.bool_2);
		smethod_0(checkBox_3, Class12.class12_0.class14_0.class13_0.bool_3);
	}

	internal void method_0(object sender, EventArgs e)
	{
		if (smethod_1((Control)this))
		{
			Class12.class12_0.class14_0.class13_0.bool_0 = smethod_2(checkBox_2);
		}
	}

	internal void method_1(object sender, EventArgs e)
	{
		if (smethod_1((Control)this))
		{
			Class12.class12_0.class14_0.class13_0.bool_1 = smethod_2(checkBox_1);
		}
	}

	internal void method_2(object sender, EventArgs e)
	{
		if (smethod_1((Control)this))
		{
			if (smethod_2(checkBox_0) && smethod_3(Class178.smethod_0(1371), Class178.smethod_0(599), MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.No)
			{
				smethod_0(checkBox_0, bool_0: false);
			}
			Class12.class12_0.class14_0.class13_0.bool_2 = smethod_2(checkBox_0);
		}
	}

	internal void method_3(object sender, EventArgs e)
	{
		if (smethod_1((Control)this))
		{
			if (smethod_2(checkBox_3) && smethod_3(Class178.smethod_0(1541), Class178.smethod_0(599), MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.No)
			{
				smethod_0(checkBox_3, bool_0: false);
			}
			Class12.class12_0.class14_0.class13_0.bool_3 = smethod_2(checkBox_3);
		}
	}

	void Form.Dispose(bool disposing)
	{
		if (disposing && icontainer_0 != null)
		{
			smethod_4((IDisposable)icontainer_0);
		}
		Dispose(disposing);
	}

	static void smethod_0(CheckBox checkBox_4, bool bool_0)
	{
		checkBox_4.Checked = bool_0;
	}

	static bool smethod_1(Control control_0)
	{
		return control_0.Visible;
	}

	static bool smethod_2(CheckBox checkBox_4)
	{
		return checkBox_4.Checked;
	}

	static DialogResult smethod_3(string string_0, string string_1, MessageBoxButtons messageBoxButtons_0, MessageBoxIcon messageBoxIcon_0)
	{
		return MessageBox.Show(string_0, string_1, messageBoxButtons_0, messageBoxIcon_0);
	}

	static void smethod_4(IDisposable idisposable_0)
	{
		idisposable_0.Dispose();
	}
}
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
				text,
				Class178.smethod_0(3860),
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

	internal System.Windows.Forms.Label label_0;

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
				text,
				Class178.smethod_0(3860),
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

	void Form.Dispose(bool disposing)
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
internal sealed class Form4 : Form
{
	[CompilerGenerated]
	private GClass2 gclass2_0;

	internal IContainer icontainer_0;

	internal Button button_0;

	internal DataGridView dataGridView_0;

	internal System.Windows.Forms.Label label_0;

	internal GroupBox groupBox_0;

	internal PictureBox pictureBox_0;

	internal Button button_1;

	internal System.Windows.Forms.Timer timer_0;

	internal DataGridViewTextBoxColumn dataGridViewTextBoxColumn_0;

	internal DataGridViewTextBoxColumn dataGridViewTextBoxColumn_1;

	internal DataGridViewTextBoxColumn dataGridViewTextBoxColumn_2;

	internal Button button_2;

	internal TabControl tabControl_0;

	internal TabPage tabPage_0;

	internal TabPage tabPage_1;

	internal DataGridView dataGridView_1;

	internal DataGridViewTextBoxColumn dataGridViewTextBoxColumn_3;

	internal DataGridViewTextBoxColumn dataGridViewTextBoxColumn_4;

	internal DataGridViewTextBoxColumn dataGridViewTextBoxColumn_5;

	internal Button button_3;

	internal Button button_4;

	[SpecialName]
	[CompilerGenerated]
	private GClass2 method_0()
	{
		return gclass2_0;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void method_1(GClass2 gclass2_1)
	{
		gclass2_0 = gclass2_1;
	}

	public Form4()
	{
		Class171.smethod_399(this);
		new Class11(tabControl_0);
	}

	private void method_2()
	{
		smethod_2(smethod_1(dataGridView_0));
		smethod_2(smethod_1(dataGridView_1));
		Class69 @class = Class171.smethod_42(method_0());
		foreach (GClass1 item in @class)
		{
			if (!item.method_12())
			{
				DataGridViewRow dataGridViewRow = smethod_3();
				smethod_4((DataGridViewBand)dataGridViewRow, (object)item);
				DataGridViewRow dataGridViewRow2 = dataGridViewRow;
				DataGridViewCellCollection dataGridViewCellCollection_ = smethod_5(dataGridViewRow2);
				DataGridViewTextBoxCell dataGridViewCell_ = smethod_6();
				smethod_7((DataGridViewCell)dataGridViewCell_, (object)item.method_8());
				smethod_8((DataGridViewCell)dataGridViewCell_, (object)item.method_8());
				smethod_9(dataGridViewCellCollection_, (DataGridViewCell)dataGridViewCell_);
				DataGridViewCellCollection dataGridViewCellCollection = smethod_5(dataGridViewRow2);
				DataGridViewTextBoxCell dataGridViewTextBoxCell = smethod_6();
				dataGridViewTextBoxCell.Value = Class178.smethod_0(2072) + item.method_0().ToString(Class178.smethod_0(2077));
				dataGridViewTextBoxCell.Tag = item.method_0().ToInt64();
				dataGridViewCellCollection.Add(dataGridViewTextBoxCell);
				dataGridViewRow2.Cells.Add(new DataGridViewTextBoxCell
				{
					Value = Class171.smethod_434((long)item.method_4()),
					Tag = item.method_4()
				});
				dataGridView_0.Rows.Add(dataGridViewRow2);
			}
		}
		using (Icon icon = Class171.smethod_11(method_0().method_4(), Enum18.const_1))
		{
			pictureBox_0.BackgroundImage = icon?.ToBitmap();
		}
		label_0.Text = string.Format(Class178.smethod_0(2082), method_0().method_2(), method_0().method_4(), method_0().method_0(), Class171.smethod_42(method_0()).Count, Class171.smethod_178(method_0()).Count);
		foreach (Class75 item2 in Class171.smethod_178(method_0()))
		{
			DataGridViewRow dataGridViewRow3 = new DataGridViewRow
			{
				Tag = item2
			};
			dataGridViewRow3.Cells.Add(new DataGridViewTextBoxCell
			{
				Value = item2.method_0().ToString(),
				Tag = item2.method_0()
			});
			dataGridViewRow3.Cells.Add(new DataGridViewTextBoxCell
			{
				Value = smethod_0(@class, item2.method_2()),
				Tag = item2.method_2()
			});
			dataGridViewRow3.Cells.Add(new DataGridViewTextBoxCell
			{
				Value = Class171.smethod_181(item2.method_7()),
				Tag = item2.method_7()
			});
			dataGridView_1.Rows.Add(dataGridViewRow3);
		}
	}

	private static string smethod_0(IEnumerable<GClass1> ienumerable_0, IntPtr intptr_0)
	{
		foreach (GClass1 item in ienumerable_0)
		{
			if ((ulong)(long)intptr_0 < (ulong)(long)item.method_0() || (ulong)(long)intptr_0 > (ulong)((long)item.method_0() + item.method_4()))
			{
				continue;
			}
			List<Class152> list = Class171.smethod_130(item);
			uint num = (uint)((long)intptr_0 - (long)item.method_0());
			Class152 @class = null;
			foreach (Class152 item2 in list)
			{
				if (num > item2.method_6() && (@class == null || item2.method_6() > @class.method_6()))
				{
					@class = item2;
				}
			}
			if (@class == null)
			{
				return item.method_8() + Class178.smethod_0(2171) + num.ToString(Class178.smethod_0(2077));
			}
			uint num2 = num - @class.method_6();
			return item.method_8() + Class178.smethod_0(2176) + (@class.method_0() ? @class.method_4() : @class.method_2().ToString()) + Class178.smethod_0(2171) + num2.ToString(Class178.smethod_0(2077));
		}
		return Class178.smethod_0(2072) + intptr_0.ToString(Class178.smethod_0(2077));
	}

	internal void method_3(object sender, EventArgs e)
	{
		smethod_10((Form)this);
	}

	internal void method_4(object sender, EventArgs e)
	{
		try
		{
			Class171.smethod_404(method_0());
			smethod_11(Class178.smethod_0(2181), Class178.smethod_0(599), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		catch (Exception)
		{
			smethod_11(Class178.smethod_0(2242), Class178.smethod_0(599), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		}
	}

	internal void method_5(object sender, EventArgs e)
	{
		if (Class171.smethod_297(method_0()))
		{
			smethod_12(timer_0);
			Button control_ = button_0;
			Button control_2 = button_1;
			Button control_3 = button_3;
			smethod_13((Control)button_4, bool_0: false);
			smethod_13((Control)control_3, bool_0: false);
			smethod_13((Control)control_2, bool_0: false);
			smethod_13((Control)control_, bool_0: false);
		}
	}

	internal void method_6(object sender, EventArgs e)
	{
		smethod_13((Control)button_1, smethod_14(timer_0));
	}

	internal void method_7(object sender, DataGridViewSortCompareEventArgs e)
	{
		DataGridView dataGridView_ = (DataGridView)sender;
		DataGridViewCell dataGridViewCell_ = smethod_18(dataGridView_, smethod_16((DataGridViewBand)smethod_15(e)), smethod_17(e));
		DataGridViewCell dataGridViewCell_2 = smethod_18(dataGridView_, smethod_16((DataGridViewBand)smethod_15(e)), smethod_19(e));
		if (smethod_20(dataGridViewCell_) is IComparable icomparable_)
		{
			smethod_22(e, smethod_21(icomparable_, smethod_20(dataGridViewCell_2)));
			smethod_23((HandledEventArgs)e, bool_0: true);
		}
	}

	internal void method_8(object sender, EventArgs e)
	{
		method_2();
		smethod_24(timer_0);
	}

	internal void method_9(object sender, EventArgs e)
	{
		try
		{
			GClass1 gClass = (GClass1)smethod_27((DataGridViewBand)smethod_26(smethod_25(dataGridView_0), 0));
			if (Class171.smethod_103(gClass, new Class93(method_0())))
			{
				method_2();
				smethod_11(smethod_28(gClass.method_8(), Class178.smethod_0(2327)), Class178.smethod_0(599), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
			else
			{
				smethod_11(smethod_28(gClass.method_8(), Class178.smethod_0(2396)), Class178.smethod_0(599), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			}
		}
		catch (Exception exception_)
		{
			smethod_11(smethod_28(Class178.smethod_0(2453), smethod_29(exception_)), Class178.smethod_0(599), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		}
	}

	internal void method_10(object sender, EventArgs e)
	{
		Button control_ = button_3;
		bool bool_;
		smethod_13((Control)button_4, bool_ = smethod_14(timer_0));
		smethod_13((Control)control_, bool_);
		if (smethod_14(timer_0))
		{
			Class171.smethod_88(this);
		}
	}

	internal void method_11(object sender, EventArgs e)
	{
		Class75 class75_ = (Class75)smethod_27((DataGridViewBand)smethod_26(smethod_25(dataGridView_1), 0));
		bool flag;
		if (!((flag = smethod_31(smethod_30((Control)button_3), Class178.smethod_0(2546))) ? Class171.smethod_97(class75_) : Class171.smethod_295(class75_)))
		{
			smethod_11(smethod_32(Class178.smethod_0(2555), flag ? Class178.smethod_0(2585) : Class178.smethod_0(2572), Class178.smethod_0(2594)), Class178.smethod_0(599), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		}
		else
		{
			smethod_11(smethod_32(Class178.smethod_0(2623), flag ? Class178.smethod_0(2677) : Class178.smethod_0(2664), Class178.smethod_0(2690)), Class178.smethod_0(599), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		Class171.smethod_88(this);
	}

	internal void method_12(object sender, EventArgs e)
	{
		if (!Class171.smethod_74((Class75)smethod_27((DataGridViewBand)smethod_26(smethod_25(dataGridView_1), 0))))
		{
			smethod_11(Class178.smethod_0(2711), Class178.smethod_0(599), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		}
		else
		{
			smethod_11(Class178.smethod_0(2796), Class178.smethod_0(599), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
	}

	void Form.Dispose(bool disposing)
	{
		if (disposing && icontainer_0 != null)
		{
			smethod_33((IDisposable)icontainer_0);
		}
		Dispose(disposing);
	}

	static DataGridViewRowCollection smethod_1(DataGridView dataGridView_2)
	{
		return dataGridView_2.Rows;
	}

	static void smethod_2(DataGridViewRowCollection dataGridViewRowCollection_0)
	{
		dataGridViewRowCollection_0.Clear();
	}

	static DataGridViewRow smethod_3()
	{
		return new DataGridViewRow();
	}

	static void smethod_4(DataGridViewBand dataGridViewBand_0, object object_0)
	{
		dataGridViewBand_0.Tag = object_0;
	}

	static DataGridViewCellCollection smethod_5(DataGridViewRow dataGridViewRow_0)
	{
		return dataGridViewRow_0.Cells;
	}

	static DataGridViewTextBoxCell smethod_6()
	{
		return new DataGridViewTextBoxCell();
	}

	static void smethod_7(DataGridViewCell dataGridViewCell_0, object object_0)
	{
		dataGridViewCell_0.Value = object_0;
	}

	static void smethod_8(DataGridViewCell dataGridViewCell_0, object object_0)
	{
		dataGridViewCell_0.Tag = object_0;
	}

	static int smethod_9(DataGridViewCellCollection dataGridViewCellCollection_0, DataGridViewCell dataGridViewCell_0)
	{
		return dataGridViewCellCollection_0.Add(dataGridViewCell_0);
	}

	static void smethod_10(Form form_0)
	{
		form_0.Close();
	}

	static DialogResult smethod_11(string string_0, string string_1, MessageBoxButtons messageBoxButtons_0, MessageBoxIcon messageBoxIcon_0)
	{
		return MessageBox.Show(string_0, string_1, messageBoxButtons_0, messageBoxIcon_0);
	}

	static void smethod_12(System.Windows.Forms.Timer timer_1)
	{
		timer_1.Stop();
	}

	static void smethod_13(Control control_0, bool bool_0)
	{
		control_0.Enabled = bool_0;
	}

	static bool smethod_14(System.Windows.Forms.Timer timer_1)
	{
		return timer_1.Enabled;
	}

	static DataGridViewColumn smethod_15(DataGridViewSortCompareEventArgs dataGridViewSortCompareEventArgs_0)
	{
		return dataGridViewSortCompareEventArgs_0.Column;
	}

	static int smethod_16(DataGridViewBand dataGridViewBand_0)
	{
		return dataGridViewBand_0.Index;
	}

	static int smethod_17(DataGridViewSortCompareEventArgs dataGridViewSortCompareEventArgs_0)
	{
		return dataGridViewSortCompareEventArgs_0.RowIndex1;
	}

	static DataGridViewCell smethod_18(DataGridView dataGridView_2, int int_0, int int_1)
	{
		return dataGridView_2[int_0, int_1];
	}

	static int smethod_19(DataGridViewSortCompareEventArgs dataGridViewSortCompareEventArgs_0)
	{
		return dataGridViewSortCompareEventArgs_0.RowIndex2;
	}

	static object smethod_20(DataGridViewCell dataGridViewCell_0)
	{
		return dataGridViewCell_0.Tag;
	}

	static int smethod_21(IComparable icomparable_0, object object_0)
	{
		return icomparable_0.CompareTo(object_0);
	}

	static void smethod_22(DataGridViewSortCompareEventArgs dataGridViewSortCompareEventArgs_0, int int_0)
	{
		dataGridViewSortCompareEventArgs_0.SortResult = int_0;
	}

	static void smethod_23(HandledEventArgs handledEventArgs_0, bool bool_0)
	{
		handledEventArgs_0.Handled = bool_0;
	}

	static void smethod_24(System.Windows.Forms.Timer timer_1)
	{
		timer_1.Start();
	}

	static DataGridViewSelectedRowCollection smethod_25(DataGridView dataGridView_2)
	{
		return dataGridView_2.SelectedRows;
	}

	static DataGridViewRow smethod_26(DataGridViewSelectedRowCollection dataGridViewSelectedRowCollection_0, int int_0)
	{
		return dataGridViewSelectedRowCollection_0[int_0];
	}

	static object smethod_27(DataGridViewBand dataGridViewBand_0)
	{
		return dataGridViewBand_0.Tag;
	}

	static string smethod_28(string string_0, string string_1)
	{
		return string_0 + string_1;
	}

	static string smethod_29(Exception exception_0)
	{
		return exception_0.Message;
	}

	static string smethod_30(Control control_0)
	{
		return control_0.Text;
	}

	static bool smethod_31(string string_0, string string_1)
	{
		return string_0 == string_1;
	}

	static string smethod_32(string string_0, string string_1, string string_2)
	{
		return string_0 + string_1 + string_2;
	}

	static void smethod_33(IDisposable idisposable_0)
	{
		idisposable_0.Dispose();
	}
}
internal sealed class Form5 : Form
{
	[CompilerGenerated]
	private GClass2 gclass2_0;

	private IContainer icontainer_0;

	internal DataGridView dataGridView_0;

	internal DataGridViewImageColumn dataGridViewImageColumn_0;

	internal DataGridViewTextBoxColumn dataGridViewTextBoxColumn_0;

	internal Button button_0;

	internal Button button_1;

	internal Button button_2;

	internal Button button_3;

	[SpecialName]
	[CompilerGenerated]
	internal GClass2 method_0()
	{
		return gclass2_0;
	}

	[SpecialName]
	[CompilerGenerated]
	private void method_1(GClass2 gclass2_1)
	{
		gclass2_0 = gclass2_1;
	}

	public Form5()
	{
		Class171.smethod_329(this);
		Class171.smethod_25(this);
	}

	internal void method_2(object sender, EventArgs e)
	{
		smethod_0((Form)this, DialogResult.Cancel);
		smethod_1((Form)this);
	}

	internal void method_3(object sender, EventArgs e)
	{
		method_1((GClass2)smethod_4((DataGridViewBand)smethod_3(smethod_2(dataGridView_0), 0)));
		smethod_0((Form)this, DialogResult.OK);
		smethod_1((Form)this);
	}

	internal void method_4(object sender, EventArgs e)
	{
		Class171.smethod_25(this);
	}

	internal void method_5(object sender, DataGridViewCellEventArgs e)
	{
		smethod_5(button_2);
	}

	internal void method_6(object sender, EventArgs e)
	{
		Class171.smethod_144(this);
	}

	void Form.Dispose(bool disposing)
	{
		if (disposing && icontainer_0 != null)
		{
			smethod_6((IDisposable)icontainer_0);
		}
		Dispose(disposing);
	}

	static void smethod_0(Form form_0, DialogResult dialogResult_0)
	{
		form_0.DialogResult = dialogResult_0;
	}

	static void smethod_1(Form form_0)
	{
		form_0.Close();
	}

	static DataGridViewSelectedRowCollection smethod_2(DataGridView dataGridView_1)
	{
		return dataGridView_1.SelectedRows;
	}

	static DataGridViewRow smethod_3(DataGridViewSelectedRowCollection dataGridViewSelectedRowCollection_0, int int_0)
	{
		return dataGridViewSelectedRowCollection_0[int_0];
	}

	static object smethod_4(DataGridViewBand dataGridViewBand_0)
	{
		return dataGridViewBand_0.Tag;
	}

	static void smethod_5(Button button_4)
	{
		button_4.PerformClick();
	}

	static void smethod_6(IDisposable idisposable_0)
	{
		idisposable_0.Dispose();
	}
}
public sealed class GForm2 : Form
{
	[Serializable]
	[CompilerGenerated]
	private sealed class Class37
	{
		public static readonly Class37 CacheSlot__whole_module_9 = new Class37();

		public static Func<object, bool> Delegate__whole_module_9_11_0;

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
	private GClass2 gclass2_0;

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

	internal System.Windows.Forms.Label label_0;

	internal NumericUpDown numericUpDown_1;

	internal System.Windows.Forms.Label label_1;

	internal GroupBox groupBox_3;

	internal CheckBox checkBox_3;

	internal CheckBox checkBox_4;

	internal GroupBox groupBox_4;

	internal System.Windows.Forms.Label label_2;

	internal Panel panel_0;

	internal Panel panel_1;

	internal System.Windows.Forms.Label label_3;

	internal System.Windows.Forms.Label label_4;

	internal Panel panel_2;

	internal Button button_2;

	internal Button button_3;

	internal GroupBox groupBox_5;

	internal Button button_4;

	internal Button button_5;

	internal Button button_6;

	internal ColorDialog colorDialog_0;

	public GForm2()
	{
		Class171.smethod_289(this);
		smethod_3((Control)button_4, !smethod_2(smethod_1(smethod_0())));
		Class171.smethod_253(this);
	}

	[SpecialName]
	[CompilerGenerated]
	private GClass2 method_0()
	{
		return gclass2_0;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void method_1(GClass2 gclass2_1)
	{
		gclass2_0 = gclass2_1;
	}

	internal void method_2(object sender, EventArgs e)
	{
		smethod_3((Control)checkBox_1, !smethod_4(checkBox_2));
	}

	internal void method_3(object sender, EventArgs e)
	{
		smethod_5((Form)new GForm1());
		Class171.smethod_414(this);
	}

	internal void method_4(object sender, EventArgs e)
	{
		smethod_5((Form)new Form2());
	}

	private void method_5()
	{
		FieldInfo[] array = ((GForm2)(object)smethod_6(typeof(InjectorScrambleOptions).TypeHandle)).method_16();
		if (smethod_7((ListControl)comboBox_1) == 0)
		{
			FieldInfo[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				smethod_8(array2[i], (object)Class12.class12_0.class14_0.injectorScrambleOptions_0, (object)false);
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
				object obj = smethod_11((MemberInfo)fieldInfo, bool_0: false).FirstOrDefault((object object_0) => Class37.smethod_2(Class37.smethod_0(object_0), Class37.smethod_1(typeof(Attribute0).TypeHandle)));
				if (obj != null)
				{
					int num2 = (int)((Attribute0)obj).method_0();
					smethod_8(fieldInfo, (object)Class12.class12_0.class14_0.injectorScrambleOptions_0, (object)(num >= num2));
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
		if (smethod_12(Class178.smethod_0(2869), Class178.smethod_0(599), MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.Yes)
		{
			Class12.class12_0 = new Class12();
			Class12.smethod_1();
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
		if (!Class12.class12_0.class15_0.bool_2)
		{
			Class12.class12_0.class15_0.bool_2 = true;
			smethod_12(Class178.smethod_0(2930), Class178.smethod_0(599), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		OpenFileDialog openFileDialog = smethod_14();
		try
		{
			smethod_15((FileDialog)openFileDialog, Class178.smethod_0(497));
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
						smethod_24((FileDialog)saveFileDialog, smethod_23(smethod_22(smethod_17((FileDialog)openFileDialog)), Class178.smethod_0(3096)));
						if (smethod_16((CommonDialog)saveFileDialog) != DialogResult.OK)
						{
							return;
						}
						InjectorScrambleOptions injectorScrambleOptions_ = Class12.class12_0.class14_0.injectorScrambleOptions_0;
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
							smethod_12(Class178.smethod_0(3117), Class178.smethod_0(599), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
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
				smethod_12(smethod_23(Class178.smethod_0(3186), smethod_26(exception_)), Class178.smethod_0(599), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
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
				string string_ = Class178.smethod_0(3275);
				Encoding encoding_ = smethod_27();
				Class171.smethod_262(encoding_, gClass, string_);
				string_ = Class178.smethod_0(3300);
				encoding_ = smethod_27();
				Class171.smethod_262(encoding_, gClass, string_);
				string string_2 = Class178.smethod_0(3321);
				Encoding encoding_2 = smethod_27();
				Class171.smethod_184(encoding_2, gClass, string_2);
				string_2 = Class178.smethod_0(3321);
				encoding_2 = smethod_28();
				Class171.smethod_184(encoding_2, gClass, string_2);
				string_2 = Class178.smethod_0(3275);
				encoding_2 = smethod_28();
				Class171.smethod_184(encoding_2, gClass, string_2);
				string string_3 = Class171.smethod_146(Class178.smethod_0(93));
				Class12.smethod_1();
				MemoryStream memoryStream = smethod_29();
				Class171.smethod_58(gClass, (Stream)memoryStream);
				Class9.smethod_3(smethod_30(memoryStream), string_3);
				Class171.smethod_286(string_3);
				smethod_31(string_3, Class171.smethod_312());
				smethod_32(0);
			}
			catch (Exception exception_)
			{
				smethod_12(smethod_23(Class178.smethod_0(3334), smethod_26(exception_)), Class178.smethod_0(599), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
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
		smethod_33(colorDialog_0, Class12.class12_0.class14_0.Color_2);
		if (smethod_16((CommonDialog)colorDialog_0) == DialogResult.OK)
		{
			Class12.class12_0.class14_0.Color_2 = smethod_34(colorDialog_0);
		}
		Class171.smethod_253(this);
	}

	internal void method_14(object sender, EventArgs e)
	{
		smethod_33(colorDialog_0, Class12.class12_0.class14_0.Color_0);
		if (smethod_16((CommonDialog)colorDialog_0) == DialogResult.OK)
		{
			Class12.class12_0.class14_0.Color_0 = smethod_34(colorDialog_0);
		}
		Class171.smethod_253(this);
	}

	internal void method_15(object sender, EventArgs e)
	{
		smethod_33(colorDialog_0, Class12.class12_0.class14_0.Color_1);
		if (smethod_16((CommonDialog)colorDialog_0) == DialogResult.OK)
		{
			Class12.class12_0.class14_0.Color_1 = smethod_34(colorDialog_0);
		}
		Class171.smethod_253(this);
	}

	void Form.Dispose(bool disposing)
	{
		if (disposing && icontainer_0 != null)
		{
			smethod_25((IDisposable)icontainer_0);
		}
		Dispose(disposing);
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

	FieldInfo[] method_16()
	{
		return ((Type)(object)this).GetFields();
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
internal interface Interface1<T, U> : IDictionary<T, U>, ICollection<KeyValuePair<T, U>>, IEnumerable<KeyValuePair<T, U>>, IEnumerable, IOrderedDictionary, IDictionary, ICollection
{
	new U this[int int_0] { get; set; }

	new U this[T key] { get; set; }

	int Int32_0 { get; }

	ICollection<T> Prop_0 { get; }

	ICollection<U> Prop_1 { get; }

	bool Boolean_0 { get; }

	void imethod_0(T key, U value);

	void IDictionary<T, U>.Add(T key, U value)
	{
		//ILSpy generated this explicit interface implementation from .override directive in imethod_0
		this.imethod_0(key, value);
	}

	void imethod_1();

	void ICollection<KeyValuePair<T, U>>.Clear()
	{
		//ILSpy generated this explicit interface implementation from .override directive in imethod_1
		this.imethod_1();
	}

	void IDictionary.Clear()
	{
		//ILSpy generated this explicit interface implementation from .override directive in imethod_1
		this.imethod_1();
	}

	void imethod_2(int int_0, T gparam_0, U gparam_1);

	int imethod_3(T gparam_0);

	bool imethod_4(U gparam_0);

	bool imethod_5(U gparam_0, IEqualityComparer<U> iequalityComparer_0);

	bool imethod_6(T key);

	bool IDictionary<T, U>.ContainsKey(T key)
	{
		//ILSpy generated this explicit interface implementation from .override directive in imethod_6
		return this.imethod_6(key);
	}

	KeyValuePair<T, U> imethod_7(int int_0);

	IEnumerator<KeyValuePair<T, U>> imethod_8();

	IEnumerator<KeyValuePair<T, U>> IEnumerable<KeyValuePair<T, U>>.GetEnumerator()
	{
		//ILSpy generated this explicit interface implementation from .override directive in imethod_8
		return this.imethod_8();
	}

	bool imethod_9(T key);

	bool IDictionary<T, U>.Remove(T key)
	{
		//ILSpy generated this explicit interface implementation from .override directive in imethod_9
		return this.imethod_9(key);
	}

	void imethod_10(int index);

	void IOrderedDictionary.RemoveAt(int index)
	{
		//ILSpy generated this explicit interface implementation from .override directive in imethod_10
		this.imethod_10(index);
	}

	bool imethod_11(T key, out U value);

	bool IDictionary<T, U>.TryGetValue(T key, out U value)
	{
		//ILSpy generated this explicit interface implementation from .override directive in imethod_11
		return this.imethod_11(key, out value);
	}
}
public sealed class GClass0<T, U> : IDictionary<T, U>, ICollection<KeyValuePair<T, U>>, IEnumerable<KeyValuePair<T, U>>, Interface1<T, U>, IEnumerable, IOrderedDictionary, IDictionary, ICollection
{
	[Serializable]
	[CompilerGenerated]
	private sealed class Class38
	{
		public static readonly Class38 CacheSlot__whole_module_9 = new Class38();

		public static Func<KeyValuePair<T, U>, T> Delegate__whole_module_9_10_0;

		public static Func<KeyValuePair<T, U>, U> Delegate__whole_module_9_12_0;

		public static Func<KeyValuePair<T, U>, T> Delegate__whole_module_9_21_0;

		public static Func<KeyValuePair<T, U>, T> Delegate__whole_module_9_21_1;

		internal T method_0(KeyValuePair<T, U> keyValuePair_0)
		{
			return keyValuePair_0.Key;
		}

		internal U method_1(KeyValuePair<T, U> keyValuePair_0)
		{
			return keyValuePair_0.Value;
		}

		internal T method_2(KeyValuePair<T, U> keyValuePair_0)
		{
			return keyValuePair_0.Key;
		}

		internal T method_3(KeyValuePair<T, U> keyValuePair_0)
		{
			return keyValuePair_0.Key;
		}
	}

	[CompilerGenerated]
	private sealed class Class39
	{
		public IComparer<U> icomparer_0;

		internal int method_0(KeyValuePair<T, U> keyValuePair_0, KeyValuePair<T, U> keyValuePair_1)
		{
			return icomparer_0.Compare(keyValuePair_0.Value, keyValuePair_1.Value);
		}
	}

	[CompilerGenerated]
	private sealed class Class40
	{
		public Comparison<U> comparison_0;

		internal int method_0(KeyValuePair<T, U> keyValuePair_0, KeyValuePair<T, U> keyValuePair_1)
		{
			return comparison_0(keyValuePair_0.Value, keyValuePair_1.Value);
		}
	}

	private Class41<T, KeyValuePair<T, U>> class41_0;

	[CompilerGenerated]
	private IEqualityComparer<T> iequalityComparer_0;

	public U this[int int_0]
	{
		get
		{
			if (int_0 < 0 || int_0 >= class41_0.Count)
			{
				throw GClass0<T, U>._________________________________________(GClass0<T, U>._________________________________________(Class178.smethod_0(4179), (object)int_0));
			}
			return class41_0[int_0].Value;
		}
		set
		{
			if (int_0 < 0 || int_0 >= class41_0.Count)
			{
				throw GClass0<T, U>._________________________________________(GClass0<T, U>._________________________________________(Class178.smethod_0(4179), (object)int_0));
			}
			KeyValuePair<T, U> value2 = new KeyValuePair<T, U>(class41_0[int_0].Key, value);
			class41_0[int_0] = value2;
		}
	}

	public U this[T key]
	{
		get
		{
			if (!class41_0.Contains(key))
			{
				throw GClass0<T, U>._________________________________________(GClass0<T, U>._________________________________________(Class178.smethod_0(4252), (object)key));
			}
			return class41_0[key].Value;
		}
		set
		{
			KeyValuePair<T, U> keyValuePair = new KeyValuePair<T, U>(key, value);
			int num = imethod_3(key);
			if (num > -1)
			{
				class41_0[num] = keyValuePair;
			}
			else
			{
				class41_0.Add(keyValuePair);
			}
		}
	}

	public int Int32_0
	{
		get
		{
			return class41_0.Count;
		}
	}

	public ICollection<T> Prop_0
	{
		get
		{
			return class41_0.Select((KeyValuePair<T, U> keyValuePair_0) => keyValuePair_0.Key).ToList();
		}
	}

	public ICollection<U> Prop_1
	{
		get
		{
			return class41_0.Select((KeyValuePair<T, U> keyValuePair_0) => keyValuePair_0.Value).ToList();
		}
	}

	public IEqualityComparer<T> IEqualityComparer_0
	{
		[CompilerGenerated]
		get
		{
			return iequalityComparer_0;
		}
		[CompilerGenerated]
		private set
		{
			iequalityComparer_0 = value;
		}
	}

	public bool Boolean_0
	{
		get
		{
			return false;
		}
	}

	ICollection<T> IDictionary<T, U>.Keys
	{
		get
		{
			return Prop_0;
		}
	}

	ICollection<U> IDictionary<T, U>.Values
	{
		get
		{
			return Prop_1;
		}
	}

	U IDictionary<T, U>.this[T key]
	{
		get
		{
			return this[key];
		}
		set
		{
			this[key] = value;
		}
	}

	int ICollection<KeyValuePair<T, U>>.Count
	{
		get
		{
			return class41_0.Count;
		}
	}

	bool ICollection<KeyValuePair<T, U>>.IsReadOnly
	{
		get
		{
			return false;
		}
	}

	object IOrderedDictionary.this[int index]
	{
		get
		{
			return this[index];
		}
		set
		{
			this[index] = (U)value;
		}
	}

	bool IDictionary.IsFixedSize
	{
		get
		{
			return false;
		}
	}

	bool IDictionary.IsReadOnly
	{
		get
		{
			return false;
		}
	}

	ICollection IDictionary.Keys
	{
		get
		{
			return (ICollection)Prop_0;
		}
	}

	ICollection IDictionary.Values
	{
		get
		{
			return (ICollection)Prop_1;
		}
	}

	object IDictionary.this[object key]
	{
		get
		{
			return this[(T)key];
		}
		set
		{
			this[(T)key] = (U)value;
		}
	}

	int ICollection.Count
	{
		get
		{
			return GClass0<T, U>._________________________________________((ICollection)class41_0);
		}
	}

	bool ICollection.IsSynchronized
	{
		get
		{
			return GClass0<T, U>._________________________________________((ICollection)class41_0);
		}
	}

	object ICollection.SyncRoot
	{
		get
		{
			return GClass0<T, U>._________________________________________((ICollection)class41_0);
		}
	}

	public GClass0()
	{
		method_0();
	}

	public GClass0(IEqualityComparer<T> iequalityComparer_1)
	{
		method_0(iequalityComparer_1);
	}

	public GClass0(Interface1<T, U> interface1_0)
	{
		method_0();
		IEnumerator<KeyValuePair<T, U>> enumerator = interface1_0.imethod_8();
		try
		{
			while (GClass0<T, U>._________________________________________((IEnumerator)enumerator))
			{
				KeyValuePair<T, U> current = enumerator.Current;
				class41_0.Add(current);
			}
		}
		finally
		{
			if (enumerator != null)
			{
				GClass0<T, U>._________________________________________((IDisposable)enumerator);
			}
		}
	}

	public GClass0(Interface1<T, U> interface1_0, IEqualityComparer<T> iequalityComparer_1)
	{
		method_0(iequalityComparer_1);
		IEnumerator<KeyValuePair<T, U>> enumerator = interface1_0.imethod_8();
		try
		{
			while (GClass0<T, U>._________________________________________((IEnumerator)enumerator))
			{
				KeyValuePair<T, U> current = enumerator.Current;
				class41_0.Add(current);
			}
		}
		finally
		{
			if (enumerator != null)
			{
				GClass0<T, U>._________________________________________((IDisposable)enumerator);
			}
		}
	}

	private void method_0(IEqualityComparer<T> iequalityComparer_1 = null)
	{
		IEqualityComparer_0 = iequalityComparer_1;
		class41_0 = ((iequalityComparer_1 != null) ? new Class41<T, KeyValuePair<T, U>>((KeyValuePair<T, U> keyValuePair_0) => keyValuePair_0.Key, iequalityComparer_1) : new Class41<T, KeyValuePair<T, U>>((KeyValuePair<T, U> keyValuePair_0) => keyValuePair_0.Key));
	}

	public void imethod_0(T key, U value)
	{
		class41_0.Add(new KeyValuePair<T, U>(key, value));
	}

	public void imethod_1()
	{
		class41_0.Clear();
	}

	public void imethod_2(int int_0, T gparam_0, U gparam_1)
	{
		class41_0.Insert(int_0, new KeyValuePair<T, U>(gparam_0, gparam_1));
	}

	public int imethod_3(T gparam_0)
	{
		if (class41_0.Contains(gparam_0))
		{
			return class41_0.IndexOf(class41_0[gparam_0]);
		}
		return -1;
	}

	public bool imethod_4(U gparam_0)
	{
		return Prop_1.Contains(gparam_0);
	}

	public bool imethod_5(U gparam_0, IEqualityComparer<U> iequalityComparer_1)
	{
		return Prop_1.Contains(gparam_0, iequalityComparer_1);
	}

	public bool imethod_6(T key)
	{
		return class41_0.Contains(key);
	}

	public KeyValuePair<T, U> imethod_7(int int_0)
	{
		if (int_0 < 0 || int_0 >= class41_0.Count)
		{
			throw GClass0<T, U>._________________________________________(GClass0<T, U>._________________________________________(Class178.smethod_0(4321), (object)int_0));
		}
		return class41_0[int_0];
	}

	public IEnumerator<KeyValuePair<T, U>> imethod_8()
	{
		return class41_0.GetEnumerator();
	}

	public bool imethod_9(T key)
	{
		return class41_0.Remove(key);
	}

	public void imethod_10(int index)
	{
		if (index < 0 || index >= class41_0.Count)
		{
			throw GClass0<T, U>._________________________________________(GClass0<T, U>._________________________________________(Class178.smethod_0(4321), (object)index));
		}
		class41_0.RemoveAt(index);
	}

	public bool imethod_11(T key, out U value)
	{
		if (class41_0.Contains(key))
		{
			value = class41_0[key].Value;
			return true;
		}
		value = default(U);
		return false;
	}

	public void method_1()
	{
		class41_0.method_0();
	}

	public void method_2(IComparer<T> icomparer_0)
	{
		class41_0.method_1(icomparer_0);
	}

	public void method_3(Comparison<T> comparison_0)
	{
		class41_0.method_2(comparison_0);
	}

	public void method_4()
	{
		Comparer<U> @default = Comparer<U>.Default;
		method_5(@default);
	}

	public void method_5(IComparer<U> icomparer_0)
	{
		class41_0.method_4((KeyValuePair<T, U> keyValuePair_0, KeyValuePair<T, U> keyValuePair_1) => icomparer_0.Compare(keyValuePair_0.Value, keyValuePair_1.Value));
	}

	public void method_6(Comparison<U> comparison_0)
	{
		class41_0.method_4((KeyValuePair<T, U> keyValuePair_0, KeyValuePair<T, U> keyValuePair_1) => comparison_0(keyValuePair_0.Value, keyValuePair_1.Value));
	}

	void IDictionary<T, U>.Add(T key, U value)
	{
		imethod_0(key, value);
	}

	bool IDictionary<T, U>.ContainsKey(T key)
	{
		return imethod_6(key);
	}

	bool IDictionary<T, U>.Remove(T key)
	{
		return imethod_9(key);
	}

	bool IDictionary<T, U>.TryGetValue(T key, out U value)
	{
		return imethod_11(key, out value);
	}

	void ICollection<KeyValuePair<T, U>>.Add(KeyValuePair<T, U> item)
	{
		class41_0.Add(item);
	}

	void ICollection<KeyValuePair<T, U>>.Clear()
	{
		class41_0.Clear();
	}

	bool ICollection<KeyValuePair<T, U>>.Contains(KeyValuePair<T, U> item)
	{
		return class41_0.Contains(item);
	}

	void ICollection<KeyValuePair<T, U>>.CopyTo(KeyValuePair<T, U>[] array, int arrayIndex)
	{
		class41_0.CopyTo(array, arrayIndex);
	}

	bool ICollection<KeyValuePair<T, U>>.Remove(KeyValuePair<T, U> item)
	{
		return class41_0.Remove(item);
	}

	IEnumerator<KeyValuePair<T, U>> IEnumerable<KeyValuePair<T, U>>.GetEnumerator()
	{
		return imethod_8();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return imethod_8();
	}

	IDictionaryEnumerator IOrderedDictionary.GetEnumerator()
	{
		return new Class45<T, U>(this);
	}

	void IOrderedDictionary.Insert(int index, object key, object value)
	{
		imethod_2(index, (T)key, (U)value);
	}

	void IOrderedDictionary.RemoveAt(int index)
	{
		imethod_10(index);
	}

	void IDictionary.Add(object key, object value)
	{
		imethod_0((T)key, (U)value);
	}

	void IDictionary.Clear()
	{
		imethod_1();
	}

	bool IDictionary.Contains(object key)
	{
		return class41_0.Contains((T)key);
	}

	IDictionaryEnumerator IDictionary.GetEnumerator()
	{
		return new Class45<T, U>(this);
	}

	void IDictionary.Remove(object key)
	{
		imethod_9((T)key);
	}

	void ICollection.CopyTo(Array array, int index)
	{
		GClass0<T, U>._________________________________________((ICollection)class41_0, array, index);
	}
}
internal sealed class Class41<T, U> : KeyedCollection<T, U>
{
	[CompilerGenerated]
	private sealed class Class42
	{
		public IComparer<T> icomparer_0;

		public Class41<T, U> class41_0;

		internal int method_0(U gparam_0, U gparam_1)
		{
			return icomparer_0.Compare(class41_0.GetKeyForItem(gparam_0), class41_0.GetKeyForItem(gparam_1));
		}
	}

	[CompilerGenerated]
	private sealed class Class43
	{
		public Comparison<T> comparison_0;

		public Class41<T, U> class41_0;

		internal int method_0(U gparam_0, U gparam_1)
		{
			return comparison_0(class41_0.GetKeyForItem(gparam_0), class41_0.GetKeyForItem(gparam_1));
		}
	}

	private const string string_0 = "Delegate passed cannot be null";

	private readonly Func<U, T> func_0;

	public Class41(Func<U, T> func_1)
	{
		if (func_1 == null)
		{
			throw Class41<T, U>._________________________________________(Class178.smethod_0(4398));
		}
		func_0 = func_1;
	}

	public Class41(Func<U, T> func_1, IEqualityComparer<T> iequalityComparer_0)
		: base(iequalityComparer_0)
	{
		if (func_1 == null)
		{
			throw Class41<T, U>._________________________________________(Class178.smethod_0(4398));
		}
		func_0 = func_1;
	}

	T KeyedCollection<T, U>.GetKeyForItem(U item)
	{
		return func_0(item);
	}

	public void method_0()
	{
		Comparer<T> @default = Comparer<T>.Default;
		method_1(@default);
	}

	public void method_1(IComparer<T> icomparer_0)
	{
		Class44<U> icomparer_ = new Class44<U>((U gparam_0, U gparam_1) => icomparer_0.Compare(GetKeyForItem(gparam_0), GetKeyForItem(gparam_1)));
		method_5(icomparer_);
	}

	public void method_2(Comparison<T> comparison_0)
	{
		Class44<U> icomparer_ = new Class44<U>((U gparam_0, U gparam_1) => comparison_0(GetKeyForItem(gparam_0), GetKeyForItem(gparam_1)));
		method_5(icomparer_);
	}

	public void method_3()
	{
		Comparer<U> @default = Comparer<U>.Default;
		method_5(@default);
	}

	public void method_4(Comparison<U> comparison_0)
	{
		Class44<U> icomparer_ = new Class44<U>(comparison_0);
		method_5(icomparer_);
	}

	public void method_5(IComparer<U> icomparer_0)
	{
		if (base.Items is List<U> list)
		{
			list.Sort(icomparer_0);
		}
	}
}
internal sealed class Class44<T> : Comparer<T>
{
	private readonly Comparison<T> comparison_0;

	public Class44(Comparison<T> comparison_1)
	{
		if (comparison_1 == null)
		{
			throw Class44<T>._________________________________________(Class178.smethod_0(4439));
		}
		comparison_0 = comparison_1;
	}

	int Comparer<T>.Compare(T x, T y)
	{
		return comparison_0(x, y);
	}
}
internal sealed class Class45<T, U> : IDisposable, IEnumerator, IDictionaryEnumerator
{
	private readonly IEnumerator<KeyValuePair<T, U>> ienumerator_0;

	DictionaryEntry IDictionaryEnumerator.Entry
	{
		get
		{
			KeyValuePair<T, U> current = ienumerator_0.Current;
			return new DictionaryEntry(current.Key, current.Value);
		}
	}

	object IDictionaryEnumerator.Key
	{
		get
		{
			return ienumerator_0.Current.Key;
		}
	}

	object IDictionaryEnumerator.Value
	{
		get
		{
			return ienumerator_0.Current.Value;
		}
	}

	object IEnumerator.Current
	{
		get
		{
			return ((IDictionaryEnumerator)this).Entry;
		}
	}

	void Dispose()
	{
		Class45<T, U>._________________________________________((IDisposable)ienumerator_0);
	}

	public Class45(IEnumerable<KeyValuePair<T, U>> ienumerable_0)
	{
		ienumerator_0 = ienumerable_0.GetEnumerator();
	}

	void IEnumerator.Reset()
	{
		Class45<T, U>._________________________________________((IEnumerator)ienumerator_0);
	}

	bool IEnumerator.MoveNext()
	{
		return Class45<T, U>._________________________________________((IEnumerator)ienumerator_0);
	}
}
internal static class Class46
{
	private static readonly bool bool_0 = IntPtr.Size == 4;

	public static uint smethod_0(this Random random_0)
	{
		return (uint)smethod_12(random_0);
	}

	public static uint smethod_1(this Random random_0, uint uint_0, uint uint_1)
	{
		if ((int)uint_1 <= (int)uint_0)
		{
			return (uint)smethod_13(random_0, (int)uint_1, (int)uint_0);
		}
		return (uint)smethod_13(random_0, (int)uint_0, (int)uint_1);
	}

	public static ushort smethod_2(this Random random_0)
	{
		return (ushort)smethod_13(random_0, 0, 65536);
	}

	public static byte smethod_3(this Random random_0)
	{
		byte[] array = new byte[1];
		smethod_14(random_0, array);
		return array[0];
	}

	public static string smethod_4(this Stream stream_0)
	{
		if (stream_0 is FileStream fileStream_)
		{
			return smethod_16(smethod_15(fileStream_));
		}
		return string.Empty;
	}

	public static void smethod_5(this Stream stream_0, Stream stream_1, int int_0)
	{
		byte[] array = new byte[int_0];
		int num = 0;
		while (int_0 > 0)
		{
			int num2 = smethod_17(stream_0, array, num, int_0);
			if (num2 == 0)
			{
				break;
			}
			num += num2;
			int_0 -= num2;
		}
		smethod_18(stream_1, array, 0, array.Length);
	}

	public static void smethod_6(this Stream stream_0, Stream stream_1)
	{
		if (stream_1 == null)
		{
			throw smethod_19(Class178.smethod_0(4456));
		}
		if (!smethod_20(stream_0) && !smethod_21(stream_0))
		{
			throw smethod_22((string)null);
		}
		if (!smethod_20(stream_1) && !smethod_21(stream_1))
		{
			throw smethod_22(Class178.smethod_0(4456));
		}
		if (smethod_20(stream_0))
		{
			if (!smethod_21(stream_1))
			{
				throw smethod_23();
			}
			byte[] array = new byte[81920];
			int int_;
			while ((int_ = smethod_17(stream_0, array, 0, array.Length)) != 0)
			{
				smethod_18(stream_1, array, 0, int_);
			}
			return;
		}
		throw smethod_23();
	}

	public static int smethod_7(this Type type_0)
	{
		return Class171.smethod_227(type_0);
	}

	public unsafe static IntPtr smethod_8(this IntPtr intptr_0, int int_0)
	{
		return (IntPtr)((byte*)(void*)intptr_0 + int_0);
	}

	public unsafe static IntPtr smethod_9(this IntPtr intptr_0, long long_0)
	{
		return (IntPtr)((byte*)(void*)intptr_0 + long_0);
	}

	public static IntPtr smethod_10(this IntPtr intptr_0, IntPtr intptr_1)
	{
		if (bool_0)
		{
			return (IntPtr)(intptr_0.ToInt32() + intptr_1.ToInt32());
		}
		return (IntPtr)(intptr_0.ToInt64() + intptr_1.ToInt64());
	}

	public static IntPtr smethod_11(this IntPtr intptr_0, IntPtr intptr_1)
	{
		if (bool_0)
		{
			return (IntPtr)(intptr_0.ToInt32() - intptr_1.ToInt32());
		}
		return (IntPtr)(intptr_0.ToInt64() - intptr_1.ToInt64());
	}

	static int smethod_12(Random random_0)
	{
		return random_0.Next();
	}

	static int smethod_13(Random random_0, int int_0, int int_1)
	{
		return random_0.Next(int_0, int_1);
	}

	static void smethod_14(Random random_0, byte[] byte_0)
	{
		random_0.NextBytes(byte_0);
	}

	static string smethod_15(FileStream fileStream_0)
	{
		return fileStream_0.Name;
	}

	static string smethod_16(string string_0)
	{
		return Path.GetFullPath(string_0);
	}

	static int smethod_17(Stream stream_0, byte[] byte_0, int int_0, int int_1)
	{
		return stream_0.Read(byte_0, int_0, int_1);
	}

	static void smethod_18(Stream stream_0, byte[] byte_0, int int_0, int int_1)
	{
		stream_0.Write(byte_0, int_0, int_1);
	}

	static ArgumentNullException smethod_19(string string_0)
	{
		return new ArgumentNullException(string_0);
	}

	static bool smethod_20(Stream stream_0)
	{
		return stream_0.CanRead;
	}

	static bool smethod_21(Stream stream_0)
	{
		return stream_0.CanWrite;
	}

	static ObjectDisposedException smethod_22(string string_0)
	{
		return new ObjectDisposedException(string_0);
	}

	static NotSupportedException smethod_23()
	{
		return new NotSupportedException();
	}
}
internal sealed class Class47
{
	internal sealed class Class48
	{
		[CompilerGenerated]
		private Class58 class58_0;

		[SpecialName]
		[CompilerGenerated]
		public Class58 method_0()
		{
			return class58_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1(Class58 class58_1)
		{
			class58_0 = class58_1;
		}

		public Class48(Class58 class58_1)
		{
			method_1(class58_1);
		}
	}

	internal enum Enum6
	{
		const_0,
		const_1,
		const_2
	}

	internal Class53 class53_0;

	internal bool bool_0;

	internal bool bool_1;

	internal Class58 class58_0;

	internal Class58 class58_1;

	internal int int_0;

	[CompilerGenerated]
	private bool bool_2;

	[CompilerGenerated]
	private int int_1;

	[SpecialName]
	[CompilerGenerated]
	public bool method_0()
	{
		return bool_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_1(bool bool_3)
	{
		bool_2 = bool_3;
	}

	[SpecialName]
	[CompilerGenerated]
	public int method_2()
	{
		return int_1;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void method_3(int int_2)
	{
		int_1 = int_2;
	}

	public Class47(Class53 class53_1, GClass2 gclass2_0)
	{
		class53_0 = class53_1;
		bool_0 = Class171.smethod_419(gclass2_0);
		bool_1 = gclass2_0.bool_2;
	}

	public void method_4<T>()
	{
		class58_0 = Class171.smethod_48(class53_0);
		int_0 = Class127.smethod_1<T>();
		if ((object)smethod_0(typeof(T).TypeHandle) != smethod_0(typeof(IntPtr).TypeHandle) && (object)smethod_0(typeof(T).TypeHandle) != smethod_0(typeof(UIntPtr).TypeHandle))
		{
			if (int_0 != 4)
			{
				if (int_0 != 2)
				{
					if (int_0 != 1)
					{
						throw smethod_1(Class178.smethod_0(4473));
					}
					Class171.smethod_75(class53_0, Class171.smethod_285(class58_0, 0L, this), Class49.class63_37);
				}
				else
				{
					Class171.smethod_75(class53_0, Class171.smethod_115(class58_0, 0L, this), Class49.class63_21);
				}
			}
			else
			{
				Class171.smethod_75(class53_0, Class171.smethod_80(0L, this, class58_0), Class49.class63_37);
			}
		}
		else
		{
			Class171.smethod_75(class53_0, Class171.smethod_217(this, class58_0, 0L), bool_0 ? Class49.class63_37 : Class49.class63_53);
			int_0 = (bool_0 ? 4 : 8);
		}
	}

	static Type smethod_0(RuntimeTypeHandle runtimeTypeHandle_0)
	{
		return Type.GetTypeFromHandle(runtimeTypeHandle_0);
	}

	static InvalidOperationException smethod_1(string string_0)
	{
		return new InvalidOperationException(string_0);
	}
}
internal static class Class49
{
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	internal delegate void Delegate0(IntPtr intptr_0);

	internal static Class123 class123_0;

	public static readonly bool bool_0;

	internal static readonly Struct19 struct19_0;

	internal static readonly Struct20 struct20_0;

	internal static Delegate0 delegate0_0;

	public static readonly uint uint_0;

	public static Class63 class63_0;

	public static Class63 class63_1;

	public static Class63 class63_2;

	public static Class63 class63_3;

	public static Class63 class63_4;

	public static Class63 class63_5;

	public static Class63 class63_6;

	public static Class63 class63_7;

	public static Class63 class63_8;

	public static Class63 class63_9;

	public static Class63 class63_10;

	public static Class63 class63_11;

	public static Class63 class63_12;

	public static Class63 class63_13;

	public static Class63 class63_14;

	public static Class63 class63_15;

	public static Class63 class63_16;

	public static Class63 class63_17;

	public static Class63 class63_18;

	public static Class63 class63_19;

	public static Class63 class63_20;

	public static Class63 class63_21;

	public static Class63 class63_22;

	public static Class63 class63_23;

	public static Class63 class63_24;

	public static Class63 class63_25;

	public static Class63 class63_26;

	public static Class63 class63_27;

	public static Class63 class63_28;

	public static Class63 class63_29;

	public static Class63 class63_30;

	public static Class63 class63_31;

	public static Class63 class63_32;

	public static Class63 class63_33;

	public static Class63 class63_34;

	public static Class63 class63_35;

	public static Class63 class63_36;

	public static Class63 class63_37;

	public static Class63 class63_38;

	public static Class63 class63_39;

	public static Class63 class63_40;

	public static Class63 class63_41;

	public static Class63 class63_42;

	public static Class63 class63_43;

	public static Class63 class63_44;

	public static Class63 class63_45;

	public static Class63 class63_46;

	public static Class63 class63_47;

	public static Class63 class63_48;

	public static Class63 class63_49;

	public static Class63 class63_50;

	public static Class63 class63_51;

	public static Class63 class63_52;

	public static Class63 class63_53;

	public static Class63 class63_54;

	public static Class63 class63_55;

	public static Class63 class63_56;

	public static Class63 class63_57;

	public static Class63 class63_58;

	public static Class63 class63_59;

	public static Class63 class63_60;

	public static Class63 class63_61;

	public static Class63 class63_62;

	public static Class63 class63_63;

	public static Class63 class63_64;

	public static Class63 class63_65;

	public static Class63 class63_66;

	public static Class63 class63_67;

	public static Class63 class63_68;

	public static Class63 class63_69;

	public static Class63 class63_70;

	public static Class63 class63_71;

	public static Class63 class63_72;

	public static Class63 class63_73;

	public static Class63 class63_74;

	public static Class63 class63_75;

	public static Class63 class63_76;

	public static Class64 class64_0;

	public static Class64 class64_1;

	public static Class64 class64_2;

	public static Class64 class64_3;

	public static Class64 class64_4;

	public static Class64 class64_5;

	public static Class64 class64_6;

	public static Class64 class64_7;

	public static Class65 class65_0;

	public static Class65 class65_1;

	public static Class65 class65_2;

	public static Class65 class65_3;

	public static Class65 class65_4;

	public static Class65 class65_5;

	public static Class65 class65_6;

	public static Class65 class65_7;

	public static Class65 class65_8;

	public static Class65 class65_9;

	public static Class65 class65_10;

	public static Class65 class65_11;

	public static Class65 class65_12;

	public static Class65 class65_13;

	public static Class65 class65_14;

	public static Class65 class65_15;

	static Class49()
	{
		bool_0 = IntPtr.Size == 8;
		struct19_0 = default(Struct19);
		struct20_0 = default(Struct20);
		uint_0 = uint.MaxValue;
		class123_0 = new Class123(bool_0 ? Class171.smethod_304() : Class171.smethod_287());
		Class171.smethod_306();
	}
}
internal static class Class50
{
	public static Class57 smethod_0(this object object_0)
	{
		return (Class57)smethod_1((TypeConverter)new Class66(), object_0);
	}

	static object smethod_1(TypeConverter typeConverter_0, object object_0)
	{
		return typeConverter_0.ConvertFrom(object_0);
	}
}
internal static class Class51
{
	internal static T smethod_0<T>(string string_0) where T : class
	{
		IntPtr intPtr = Class49.class123_0.method_2(string_0);
		if (intPtr == IntPtr.Zero)
		{
			throw smethod_2(string_0);
		}
		return (T)(object)smethod_4(intPtr, smethod_3(typeof(T).TypeHandle));
	}

	internal static T smethod_1<T>(string string_0)
	{
		IntPtr intPtr = Class49.class123_0.method_2(string_0);
		if (intPtr == IntPtr.Zero)
		{
			throw smethod_2(string_0);
		}
		return (T)smethod_5(intPtr, smethod_3(typeof(T).TypeHandle));
	}

	static MissingMethodException smethod_2(string string_0)
	{
		return new MissingMethodException(string_0);
	}

	static Type smethod_3(RuntimeTypeHandle runtimeTypeHandle_0)
	{
		return Type.GetTypeFromHandle(runtimeTypeHandle_0);
	}

	static Delegate smethod_4(IntPtr intptr_0, Type type_0)
	{
		return Marshal.GetDelegateForFunctionPointer(intptr_0, type_0);
	}

	static object smethod_5(IntPtr intptr_0, Type type_0)
	{
		return Marshal.PtrToStructure(intptr_0, type_0);
	}
}
internal static class Class52
{
	[SuppressUnmanagedCodeSecurity]
	[UnmanagedFunctionPointer(CallingConvention.ThisCall)]
	internal delegate void Delegate1(ref Struct18 struct18_0, IntPtr intptr_0);

	[SuppressUnmanagedCodeSecurity]
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	internal delegate void Delegate2(ref Struct18 struct18_0, IntPtr intptr_0);

	[SuppressUnmanagedCodeSecurity]
	[UnmanagedFunctionPointer(CallingConvention.ThisCall)]
	internal delegate void Delegate3(ref Struct18 struct18_0, Enum7 enum7_0);

	[SuppressUnmanagedCodeSecurity]
	[UnmanagedFunctionPointer(CallingConvention.ThisCall)]
	internal delegate void Delegate4(ref Struct18 struct18_0, Enum7 enum7_0, [In] Class56 class56_0);

	[SuppressUnmanagedCodeSecurity]
	[UnmanagedFunctionPointer(CallingConvention.ThisCall)]
	internal delegate void Delegate5(ref Struct18 struct18_0, Enum7 enum7_0, [In] Class56 class56_0, [In] Class56 class56_1);

	[SuppressUnmanagedCodeSecurity]
	[UnmanagedFunctionPointer(CallingConvention.ThisCall)]
	internal delegate void Delegate6(ref Struct18 struct18_0, Enum7 enum7_0, [In] Class56 class56_0, [In] Class56 class56_1, [In] Class56 class56_2);

	[SuppressUnmanagedCodeSecurity]
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	internal delegate void Delegate7(ref Struct18 struct18_0, Enum7 enum7_0);

	[SuppressUnmanagedCodeSecurity]
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	internal delegate void Delegate8(ref Struct18 struct18_0, Enum7 enum7_0, [In] Class56 class56_0);

	[SuppressUnmanagedCodeSecurity]
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	internal delegate void Delegate9(ref Struct18 struct18_0, Enum7 enum7_0, [In] Class56 class56_0, [In] Class56 class56_1);

	[SuppressUnmanagedCodeSecurity]
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	internal delegate void Delegate10(ref Struct18 struct18_0, Enum7 enum7_0, [In] Class56 class56_0, [In] Class56 class56_1, [In] Class56 class56_2);

	[UnmanagedFunctionPointer(CallingConvention.ThisCall)]
	[SuppressUnmanagedCodeSecurity]
	internal delegate IntPtr Delegate11(ref Struct18 struct18_0);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	[SuppressUnmanagedCodeSecurity]
	internal delegate IntPtr Delegate12(ref Struct18 struct18_0);

	[SuppressUnmanagedCodeSecurity]
	[UnmanagedFunctionPointer(CallingConvention.ThisCall)]
	internal delegate IntPtr Delegate13(ref Struct18 struct18_0, IntPtr intptr_0);

	[SuppressUnmanagedCodeSecurity]
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	internal delegate IntPtr Delegate14(ref Struct18 struct18_0, IntPtr intptr_0);

	[SuppressUnmanagedCodeSecurity]
	[UnmanagedFunctionPointer(CallingConvention.ThisCall)]
	internal delegate IntPtr Delegate15(ref Struct18 struct18_0, IntPtr intptr_0, IntPtr intptr_1);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	[SuppressUnmanagedCodeSecurity]
	internal delegate IntPtr Delegate16(ref Struct18 struct18_0, IntPtr intptr_0, IntPtr intptr_1);

	[UnmanagedFunctionPointer(CallingConvention.ThisCall)]
	[SuppressUnmanagedCodeSecurity]
	internal delegate void Delegate17(ref Struct18 struct18_0, [In][MarshalAs(UnmanagedType.AsAny)] object object_0, IntPtr intptr_0);

	[SuppressUnmanagedCodeSecurity]
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	internal delegate void Delegate18(ref Struct18 struct18_0, [In][MarshalAs(UnmanagedType.AsAny)] object object_0, IntPtr intptr_0);

	[SuppressUnmanagedCodeSecurity]
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	internal delegate IntPtr Delegate19([In][Out] Class59 class59_0, Class60 class60_0, uint uint_0);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	[SuppressUnmanagedCodeSecurity]
	internal delegate IntPtr Delegate20([In][Out] Class59 class59_0, Class60 class60_0, uint uint_0, IntPtr intptr_0);

	[SuppressUnmanagedCodeSecurity]
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	internal delegate IntPtr Delegate21([In][Out] Class59 class59_0, Class60 class60_0, uint uint_0, Class61 class61_0, uint uint_1, IntPtr intptr_0);

	[UnmanagedFunctionPointer(CallingConvention.ThisCall)]
	[SuppressUnmanagedCodeSecurity]
	internal delegate void Delegate22(ref Struct18 struct18_0, Enum7 enum7_0, [In] Class58 class58_0, Enum12 enum12_0);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	[SuppressUnmanagedCodeSecurity]
	internal delegate void Delegate23(ref Struct18 struct18_0, Enum7 enum7_0, [In] Class58 class58_0, Enum12 enum12_0);

	[UnmanagedFunctionPointer(CallingConvention.ThisCall)]
	[SuppressUnmanagedCodeSecurity]
	internal delegate IntPtr Delegate24(ref Struct18 struct18_0, [In][Out] Class58 class58_0);

	[SuppressUnmanagedCodeSecurity]
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	internal delegate IntPtr Delegate25(ref Struct18 struct18_0, [In][Out] Class58 class58_0);

	[UnmanagedFunctionPointer(CallingConvention.ThisCall)]
	[SuppressUnmanagedCodeSecurity]
	internal delegate void Delegate26(ref Struct18 struct18_0, [In] Class58 class58_0);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	[SuppressUnmanagedCodeSecurity]
	internal delegate void Delegate27(ref Struct18 struct18_0, [In] Class58 class58_0);

	[SuppressUnmanagedCodeSecurity]
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	internal delegate IntPtr Delegate28([In][Out] Class59 class59_0, [In] Class58 class58_0, IntPtr intptr_0, uint uint_0);

	[SuppressUnmanagedCodeSecurity]
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	internal delegate IntPtr Delegate29([In][Out] Class59 class59_0, [In] Class58 class58_0, [In] Class63 class63_0, uint uint_0, IntPtr intptr_0, uint uint_1);

	[SuppressUnmanagedCodeSecurity]
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	internal delegate IntPtr Delegate30([In][Out] Class59 class59_0, [In] Class58 class58_0, [In] Class61 class61_0, uint uint_0, IntPtr intptr_0, uint uint_1);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	[SuppressUnmanagedCodeSecurity]
	internal delegate IntPtr Delegate31([In][Out] Class59 class59_0, [In] IntPtr intptr_0, IntPtr intptr_1, Enum10 enum10_0, uint uint_0);

	[SuppressUnmanagedCodeSecurity]
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	internal delegate IntPtr Delegate32([In][Out] Class59 class59_0, [In] IntPtr intptr_0, [In] Class63 class63_0, uint uint_0, IntPtr intptr_1, Enum10 enum10_0, uint uint_1);

	[SuppressUnmanagedCodeSecurity]
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	internal delegate IntPtr Delegate33([In][Out] Class59 class59_0, [In] IntPtr intptr_0, [In] Class61 class61_0, uint uint_0, IntPtr intptr_1, Enum10 enum10_0, uint uint_1);

	[SuppressUnmanagedCodeSecurity]
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	internal delegate IntPtr Delegate34([In][Out] Class59 class59_0, [In] Class63 class63_0, IntPtr intptr_0, uint uint_0);

	[SuppressUnmanagedCodeSecurity]
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	internal delegate IntPtr Delegate35([In][Out] Class59 class59_0, [In] Class61 class61_0, IntPtr intptr_0, uint uint_0);

	[SuppressUnmanagedCodeSecurity]
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	internal delegate IntPtr Delegate36([In][Out] Class59 class59_0, [In] Class63 class63_0, [In] Class63 class63_1, uint uint_0, IntPtr intptr_0, uint uint_1);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	[SuppressUnmanagedCodeSecurity]
	internal delegate IntPtr Delegate37([In][Out] Class59 class59_0, [In] Class61 class61_0, [In] Class61 class61_1, uint uint_0, IntPtr intptr_0, uint uint_1);

	[UnmanagedFunctionPointer(CallingConvention.ThisCall)]
	[SuppressUnmanagedCodeSecurity]
	internal delegate void Delegate38(ref Struct18 struct18_0, uint uint_0);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	[SuppressUnmanagedCodeSecurity]
	internal delegate void Delegate39(ref Struct18 struct18_0, uint uint_0);

	[SuppressUnmanagedCodeSecurity]
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	internal delegate IntPtr Delegate40();

	[CompilerGenerated]
	private static Delegate1 delegate1_0;

	[CompilerGenerated]
	private static Delegate2 delegate2_0;

	[CompilerGenerated]
	private static Delegate3 delegate3_0;

	[CompilerGenerated]
	private static Delegate4 delegate4_0;

	[CompilerGenerated]
	private static Delegate5 delegate5_0;

	[CompilerGenerated]
	private static Delegate6 delegate6_0;

	[CompilerGenerated]
	private static Delegate7 delegate7_0;

	[CompilerGenerated]
	private static Delegate8 delegate8_0;

	[CompilerGenerated]
	private static Delegate9 delegate9_0;

	[CompilerGenerated]
	private static Delegate10 delegate10_0;

	[CompilerGenerated]
	private static Delegate11 delegate11_0;

	[CompilerGenerated]
	private static Delegate12 delegate12_0;

	[CompilerGenerated]
	private static Delegate13 delegate13_0;

	[CompilerGenerated]
	private static Delegate14 delegate14_0;

	[CompilerGenerated]
	private static Delegate15 delegate15_0;

	[CompilerGenerated]
	private static Delegate16 delegate16_0;

	[CompilerGenerated]
	private static Delegate17 delegate17_0;

	[CompilerGenerated]
	private static Delegate18 delegate18_0;

	[CompilerGenerated]
	private static Delegate19 delegate19_0;

	[CompilerGenerated]
	private static Delegate20 delegate20_0;

	[CompilerGenerated]
	private static Delegate21 delegate21_0;

	[CompilerGenerated]
	private static Delegate22 delegate22_0;

	[CompilerGenerated]
	private static Delegate23 delegate23_0;

	[CompilerGenerated]
	private static Delegate22 delegate22_1;

	[CompilerGenerated]
	private static Delegate23 delegate23_1;

	[CompilerGenerated]
	private static Delegate24 delegate24_0;

	[CompilerGenerated]
	private static Delegate25 delegate25_0;

	[CompilerGenerated]
	private static Delegate26 delegate26_0;

	[CompilerGenerated]
	private static Delegate27 delegate27_0;

	[CompilerGenerated]
	private static Delegate28 delegate28_0;

	[CompilerGenerated]
	private static Delegate30 delegate30_0;

	[CompilerGenerated]
	private static Delegate29 delegate29_0;

	[CompilerGenerated]
	private static Delegate31 delegate31_0;

	[CompilerGenerated]
	private static Delegate33 delegate33_0;

	[CompilerGenerated]
	private static Delegate32 delegate32_0;

	[CompilerGenerated]
	private static Delegate35 delegate35_0;

	[CompilerGenerated]
	private static Delegate37 delegate37_0;

	[CompilerGenerated]
	private static Delegate34 delegate34_0;

	[CompilerGenerated]
	private static Delegate36 delegate36_0;

	[CompilerGenerated]
	private static Delegate38 delegate38_0;

	[CompilerGenerated]
	private static Delegate39 delegate39_0;

	[CompilerGenerated]
	private static Delegate40 delegate40_0;

	[SpecialName]
	[CompilerGenerated]
	internal static Delegate1 smethod_0()
	{
		return delegate1_0;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void smethod_1(Delegate1 delegate1_1)
	{
		delegate1_0 = delegate1_1;
	}

	[SpecialName]
	[CompilerGenerated]
	internal static Delegate2 smethod_2()
	{
		return delegate2_0;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void smethod_3(Delegate2 delegate2_1)
	{
		delegate2_0 = delegate2_1;
	}

	[SpecialName]
	[CompilerGenerated]
	internal static Delegate3 smethod_4()
	{
		return delegate3_0;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void smethod_5(Delegate3 delegate3_1)
	{
		delegate3_0 = delegate3_1;
	}

	[SpecialName]
	[CompilerGenerated]
	internal static Delegate4 smethod_6()
	{
		return delegate4_0;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void smethod_7(Delegate4 delegate4_1)
	{
		delegate4_0 = delegate4_1;
	}

	[SpecialName]
	[CompilerGenerated]
	internal static Delegate5 smethod_8()
	{
		return delegate5_0;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void smethod_9(Delegate5 delegate5_1)
	{
		delegate5_0 = delegate5_1;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void smethod_10(Delegate6 delegate6_1)
	{
		delegate6_0 = delegate6_1;
	}

	[SpecialName]
	[CompilerGenerated]
	internal static Delegate7 smethod_11()
	{
		return delegate7_0;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void smethod_12(Delegate7 delegate7_1)
	{
		delegate7_0 = delegate7_1;
	}

	[SpecialName]
	[CompilerGenerated]
	internal static Delegate8 smethod_13()
	{
		return delegate8_0;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void smethod_14(Delegate8 delegate8_1)
	{
		delegate8_0 = delegate8_1;
	}

	[SpecialName]
	[CompilerGenerated]
	internal static Delegate9 smethod_15()
	{
		return delegate9_0;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void smethod_16(Delegate9 delegate9_1)
	{
		delegate9_0 = delegate9_1;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void smethod_17(Delegate10 delegate10_1)
	{
		delegate10_0 = delegate10_1;
	}

	[SpecialName]
	[CompilerGenerated]
	internal static Delegate11 smethod_18()
	{
		return delegate11_0;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void smethod_19(Delegate11 delegate11_1)
	{
		delegate11_0 = delegate11_1;
	}

	[SpecialName]
	[CompilerGenerated]
	internal static Delegate12 smethod_20()
	{
		return delegate12_0;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void smethod_21(Delegate12 delegate12_1)
	{
		delegate12_0 = delegate12_1;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void smethod_22(Delegate13 delegate13_1)
	{
		delegate13_0 = delegate13_1;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void smethod_23(Delegate14 delegate14_1)
	{
		delegate14_0 = delegate14_1;
	}

	[SpecialName]
	[CompilerGenerated]
	internal static Delegate15 smethod_24()
	{
		return delegate15_0;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void smethod_25(Delegate15 delegate15_1)
	{
		delegate15_0 = delegate15_1;
	}

	[SpecialName]
	[CompilerGenerated]
	internal static Delegate16 smethod_26()
	{
		return delegate16_0;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void smethod_27(Delegate16 delegate16_1)
	{
		delegate16_0 = delegate16_1;
	}

	[SpecialName]
	[CompilerGenerated]
	internal static Delegate17 smethod_28()
	{
		return delegate17_0;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void smethod_29(Delegate17 delegate17_1)
	{
		delegate17_0 = delegate17_1;
	}

	[SpecialName]
	[CompilerGenerated]
	internal static Delegate18 smethod_30()
	{
		return delegate18_0;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void smethod_31(Delegate18 delegate18_1)
	{
		delegate18_0 = delegate18_1;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void smethod_32(Delegate19 delegate19_1)
	{
		delegate19_0 = delegate19_1;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void smethod_33(Delegate20 delegate20_1)
	{
		delegate20_0 = delegate20_1;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void smethod_34(Delegate21 delegate21_1)
	{
		delegate21_0 = delegate21_1;
	}

	[SpecialName]
	[CompilerGenerated]
	internal static Delegate22 smethod_35()
	{
		return delegate22_0;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void smethod_36(Delegate22 delegate22_2)
	{
		delegate22_0 = delegate22_2;
	}

	[SpecialName]
	[CompilerGenerated]
	internal static Delegate23 smethod_37()
	{
		return delegate23_0;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void smethod_38(Delegate23 delegate23_2)
	{
		delegate23_0 = delegate23_2;
	}

	[SpecialName]
	[CompilerGenerated]
	internal static Delegate22 smethod_39()
	{
		return delegate22_1;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void smethod_40(Delegate22 delegate22_2)
	{
		delegate22_1 = delegate22_2;
	}

	[SpecialName]
	[CompilerGenerated]
	internal static Delegate23 smethod_41()
	{
		return delegate23_1;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void smethod_42(Delegate23 delegate23_2)
	{
		delegate23_1 = delegate23_2;
	}

	[SpecialName]
	[CompilerGenerated]
	internal static Delegate24 smethod_43()
	{
		return delegate24_0;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void smethod_44(Delegate24 delegate24_1)
	{
		delegate24_0 = delegate24_1;
	}

	[SpecialName]
	[CompilerGenerated]
	internal static Delegate25 smethod_45()
	{
		return delegate25_0;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void smethod_46(Delegate25 delegate25_1)
	{
		delegate25_0 = delegate25_1;
	}

	[SpecialName]
	[CompilerGenerated]
	internal static Delegate26 smethod_47()
	{
		return delegate26_0;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void smethod_48(Delegate26 delegate26_1)
	{
		delegate26_0 = delegate26_1;
	}

	[SpecialName]
	[CompilerGenerated]
	internal static Delegate27 smethod_49()
	{
		return delegate27_0;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void smethod_50(Delegate27 delegate27_1)
	{
		delegate27_0 = delegate27_1;
	}

	[SpecialName]
	[CompilerGenerated]
	internal static Delegate28 smethod_51()
	{
		return delegate28_0;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void smethod_52(Delegate28 delegate28_1)
	{
		delegate28_0 = delegate28_1;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void smethod_53(Delegate30 delegate30_1)
	{
		delegate30_0 = delegate30_1;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void smethod_54(Delegate29 delegate29_1)
	{
		delegate29_0 = delegate29_1;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void smethod_55(Delegate31 delegate31_1)
	{
		delegate31_0 = delegate31_1;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void smethod_56(Delegate33 delegate33_1)
	{
		delegate33_0 = delegate33_1;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void smethod_57(Delegate32 delegate32_1)
	{
		delegate32_0 = delegate32_1;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void smethod_58(Delegate35 delegate35_1)
	{
		delegate35_0 = delegate35_1;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void smethod_59(Delegate37 delegate37_1)
	{
		delegate37_0 = delegate37_1;
	}

	[SpecialName]
	[CompilerGenerated]
	internal static Delegate34 smethod_60()
	{
		return delegate34_0;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void smethod_61(Delegate34 delegate34_1)
	{
		delegate34_0 = delegate34_1;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void smethod_62(Delegate36 delegate36_1)
	{
		delegate36_0 = delegate36_1;
	}

	[SpecialName]
	[CompilerGenerated]
	internal static Delegate38 smethod_63()
	{
		return delegate38_0;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void smethod_64(Delegate38 delegate38_1)
	{
		delegate38_0 = delegate38_1;
	}

	[SpecialName]
	[CompilerGenerated]
	internal static Delegate39 smethod_65()
	{
		return delegate39_0;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void smethod_66(Delegate39 delegate39_1)
	{
		delegate39_0 = delegate39_1;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void smethod_67(Delegate40 delegate40_1)
	{
		delegate40_0 = delegate40_1;
	}

	static Class52()
	{
		if (Class49.bool_0)
		{
			smethod_3(Class51.smethod_0<Delegate2>(Class178.smethod_0(4502)));
			smethod_12(Class51.smethod_0<Delegate7>(Class178.smethod_0(4567)));
			smethod_14(Class51.smethod_0<Delegate8>(Class178.smethod_0(4632)));
			smethod_16(Class51.smethod_0<Delegate9>(Class178.smethod_0(4717)));
			smethod_17(Class51.smethod_0<Delegate10>(Class178.smethod_0(4802)));
			smethod_21(Class51.smethod_0<Delegate12>(Class178.smethod_0(4891)));
			smethod_23(Class51.smethod_0<Delegate14>(Class178.smethod_0(4944)));
			smethod_27(Class51.smethod_0<Delegate16>(Class178.smethod_0(5005)));
			smethod_31(Class51.smethod_0<Delegate18>(Class178.smethod_0(5070)));
			smethod_32(Class51.smethod_0<Delegate19>(Class178.smethod_0(5127)));
			smethod_33(Class51.smethod_0<Delegate20>(Class178.smethod_0(5196)));
			smethod_34(Class51.smethod_0<Delegate21>(Class178.smethod_0(5265)));
			smethod_38(Class51.smethod_0<Delegate23>(Class178.smethod_0(5354)));
			smethod_42(Class51.smethod_0<Delegate23>(Class178.smethod_0(5427)));
			smethod_46(Class51.smethod_0<Delegate25>(Class178.smethod_0(5508)));
			smethod_50(Class51.smethod_0<Delegate27>(Class178.smethod_0(5577)));
			smethod_52(Class51.smethod_0<Delegate28>(Class178.smethod_0(5642)));
			smethod_53(Class51.smethod_0<Delegate30>(Class178.smethod_0(5711)));
			smethod_54(Class51.smethod_0<Delegate29>(Class178.smethod_0(5796)));
			smethod_55(Class51.smethod_0<Delegate31>(Class178.smethod_0(5881)));
			smethod_56(Class51.smethod_0<Delegate33>(Class178.smethod_0(5938)));
			smethod_57(Class51.smethod_0<Delegate32>(Class178.smethod_0(6011)));
			smethod_58(Class51.smethod_0<Delegate35>(Class178.smethod_0(6084)));
			smethod_59(Class51.smethod_0<Delegate37>(Class178.smethod_0(6153)));
			smethod_61(Class51.smethod_0<Delegate34>(Class178.smethod_0(6226)));
			smethod_62(Class51.smethod_0<Delegate36>(Class178.smethod_0(6295)));
			smethod_66(Class51.smethod_0<Delegate39>(Class178.smethod_0(6368)));
			smethod_67(Class51.smethod_0<Delegate40>(Class178.smethod_0(6421)));
		}
		else
		{
			smethod_1(Class51.smethod_0<Delegate1>(Class178.smethod_0(6474)));
			smethod_5(Class51.smethod_0<Delegate3>(Class178.smethod_0(6539)));
			smethod_7(Class51.smethod_0<Delegate4>(Class178.smethod_0(6604)));
			smethod_9(Class51.smethod_0<Delegate5>(Class178.smethod_0(6685)));
			smethod_10(Class51.smethod_0<Delegate6>(Class178.smethod_0(6770)));
			smethod_19(Class51.smethod_0<Delegate11>(Class178.smethod_0(6855)));
			smethod_22(Class51.smethod_0<Delegate13>(Class178.smethod_0(6904)));
			smethod_25(Class51.smethod_0<Delegate15>(Class178.smethod_0(6961)));
			smethod_29(Class51.smethod_0<Delegate17>(Class178.smethod_0(7022)));
			smethod_32(Class51.smethod_0<Delegate19>(Class178.smethod_0(7075)));
			smethod_33(Class51.smethod_0<Delegate20>(Class178.smethod_0(7140)));
			smethod_34(Class51.smethod_0<Delegate21>(Class178.smethod_0(7209)));
			smethod_36(Class51.smethod_0<Delegate22>(Class178.smethod_0(7294)));
			smethod_40(Class51.smethod_0<Delegate22>(Class178.smethod_0(7363)));
			smethod_44(Class51.smethod_0<Delegate24>(Class178.smethod_0(7440)));
			smethod_48(Class51.smethod_0<Delegate26>(Class178.smethod_0(7505)));
			smethod_52(Class51.smethod_0<Delegate28>(Class178.smethod_0(7566)));
			smethod_53(Class51.smethod_0<Delegate30>(Class178.smethod_0(7631)));
			smethod_54(Class51.smethod_0<Delegate29>(Class178.smethod_0(7712)));
			smethod_55(Class51.smethod_0<Delegate31>(Class178.smethod_0(7793)));
			smethod_56(Class51.smethod_0<Delegate33>(Class178.smethod_0(7846)));
			smethod_57(Class51.smethod_0<Delegate32>(Class178.smethod_0(7915)));
			smethod_58(Class51.smethod_0<Delegate35>(Class178.smethod_0(7984)));
			smethod_59(Class51.smethod_0<Delegate37>(Class178.smethod_0(8049)));
			smethod_61(Class51.smethod_0<Delegate34>(Class178.smethod_0(8118)));
			smethod_62(Class51.smethod_0<Delegate36>(Class178.smethod_0(8183)));
			smethod_64(Class51.smethod_0<Delegate38>(Class178.smethod_0(8252)));
			smethod_67(Class51.smethod_0<Delegate40>(Class178.smethod_0(8301)));
		}
	}
}
internal sealed class Class53 : IDisposable
{
	internal Struct18 struct18_0;

	[CompilerGenerated]
	private bool bool_0;

	[SpecialName]
	[CompilerGenerated]
	public bool method_0()
	{
		return bool_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_1(bool bool_1)
	{
		bool_0 = bool_1;
	}

	public Class53()
	{
		struct18_0 = default(Struct18);
		if (Class49.bool_0)
		{
			Class52.smethod_2()(ref struct18_0, IntPtr.Zero);
		}
		else
		{
			Class52.smethod_0()(ref struct18_0, IntPtr.Zero);
		}
	}

	~Class53()
	{
		try
		{
			((IDisposable)this).Dispose();
		}
		finally
		{
			base.Finalize();
		}
	}

	void Dispose()
	{
		Class171.smethod_114(this);
	}

	public void method_2<T>(T gparam_0) where T : struct
	{
		Class171.smethod_303((long)smethod_1(smethod_0(typeof(T).TypeHandle)), (object)gparam_0, this);
	}

	static Type smethod_0(RuntimeTypeHandle runtimeTypeHandle_0)
	{
		return Type.GetTypeFromHandle(runtimeTypeHandle_0);
	}

	static int smethod_1(Type type_0)
	{
		return Marshal.SizeOf(type_0);
	}
}
internal enum Enum7 : uint
{
	const_0 = 0u,
	const_1 = 1u,
	const_2 = 2u,
	const_3 = 3u,
	const_4 = 4u,
	const_5 = 5u,
	const_6 = 6u,
	const_7 = 7u,
	const_8 = 8u,
	const_9 = 9u,
	const_10 = 10u,
	const_11 = 11u,
	const_12 = 12u,
	const_13 = 13u,
	const_14 = 14u,
	const_15 = 15u,
	const_16 = 16u,
	const_17 = 17u,
	const_18 = 18u,
	const_19 = 19u,
	const_20 = 20u,
	const_21 = 21u,
	const_22 = 22u,
	const_23 = 23u,
	const_24 = 24u,
	const_25 = 25u,
	const_26 = 26u,
	const_27 = 27u,
	const_28 = 28u,
	const_29 = 29u,
	const_30 = 30u,
	const_31 = 31u,
	const_32 = 32u,
	const_33 = 33u,
	const_34 = 33u,
	const_35 = 34u,
	const_36 = 35u,
	const_37 = 36u,
	const_38 = 37u,
	const_39 = 38u,
	const_40 = 39u,
	const_41 = 40u,
	const_42 = 41u,
	const_43 = 42u,
	const_44 = 43u,
	const_45 = 44u,
	const_46 = 45u,
	const_47 = 46u,
	const_48 = 47u,
	const_49 = 48u,
	const_50 = 49u,
	const_51 = 50u,
	const_52 = 51u,
	const_53 = 52u,
	const_54 = 53u,
	const_55 = 54u,
	const_56 = 55u,
	const_57 = 56u,
	const_58 = 57u,
	const_59 = 58u,
	const_60 = 59u,
	const_61 = 60u,
	const_62 = 61u,
	const_63 = 62u,
	const_64 = 63u,
	const_65 = 64u,
	const_66 = 65u,
	const_67 = 66u,
	const_68 = 67u,
	const_69 = 68u,
	const_70 = 69u,
	const_71 = 70u,
	const_72 = 71u,
	const_73 = 72u,
	const_74 = 73u,
	const_75 = 74u,
	const_76 = 75u,
	const_77 = 76u,
	const_78 = 77u,
	const_79 = 78u,
	const_80 = 79u,
	const_81 = 80u,
	const_82 = 81u,
	const_83 = 82u,
	const_84 = 83u,
	const_85 = 84u,
	const_86 = 85u,
	const_87 = 86u,
	const_88 = 87u,
	const_89 = 88u,
	const_90 = 89u,
	const_91 = 90u,
	const_92 = 91u,
	const_93 = 92u,
	const_94 = 93u,
	const_95 = 94u,
	const_96 = 95u,
	const_97 = 96u,
	const_98 = 97u,
	const_99 = 98u,
	const_100 = 99u,
	const_101 = 100u,
	const_102 = 101u,
	const_103 = 102u,
	const_104 = 103u,
	const_105 = 104u,
	const_106 = 105u,
	const_107 = 106u,
	const_108 = 107u,
	const_109 = 108u,
	const_110 = 109u,
	const_111 = 110u,
	const_112 = 111u,
	const_113 = 112u,
	const_114 = 113u,
	const_115 = 114u,
	const_116 = 115u,
	const_117 = 116u,
	const_118 = 117u,
	const_119 = 118u,
	const_120 = 119u,
	const_121 = 120u,
	const_122 = 121u,
	const_123 = 122u,
	const_124 = 123u,
	const_125 = 124u,
	const_126 = 125u,
	const_127 = 126u,
	const_128 = 127u,
	const_129 = 128u,
	const_130 = 129u,
	const_131 = 130u,
	const_132 = 131u,
	const_133 = 132u,
	const_134 = 133u,
	const_135 = 134u,
	const_136 = 135u,
	const_137 = 136u,
	const_138 = 137u,
	const_139 = 138u,
	const_140 = 139u,
	const_141 = 140u,
	const_142 = 141u,
	const_143 = 142u,
	const_144 = 143u,
	const_145 = 144u,
	const_146 = 145u,
	const_147 = 146u,
	const_148 = 147u,
	const_149 = 148u,
	const_150 = 149u,
	const_151 = 150u,
	const_152 = 151u,
	const_153 = 152u,
	const_154 = 153u,
	const_155 = 154u,
	const_156 = 155u,
	const_157 = 156u,
	const_158 = 157u,
	const_159 = 158u,
	const_160 = 159u,
	const_161 = 160u,
	const_162 = 161u,
	const_163 = 162u,
	const_164 = 163u,
	const_165 = 164u,
	const_166 = 165u,
	const_167 = 166u,
	const_168 = 167u,
	const_169 = 168u,
	const_170 = 169u,
	const_171 = 170u,
	const_172 = 171u,
	const_173 = 172u,
	const_174 = 173u,
	const_175 = 174u,
	const_176 = 175u,
	const_177 = 176u,
	const_178 = 177u,
	const_179 = 178u,
	const_180 = 179u,
	const_181 = 180u,
	const_182 = 181u,
	const_183 = 182u,
	const_184 = 183u,
	const_185 = 184u,
	const_186 = 185u,
	const_187 = 186u,
	const_188 = 187u,
	const_189 = 188u,
	const_190 = 189u,
	const_191 = 190u,
	const_192 = 191u,
	const_193 = 192u,
	const_194 = 193u,
	const_195 = 194u,
	const_196 = 195u,
	const_197 = 196u,
	const_198 = 197u,
	const_199 = 198u,
	const_200 = 199u,
	const_201 = 200u,
	const_202 = 201u,
	const_203 = 202u,
	const_204 = 203u,
	const_205 = 204u,
	const_206 = 205u,
	const_207 = 206u,
	const_208 = 207u,
	const_209 = 208u,
	const_210 = 209u,
	const_211 = 210u,
	const_212 = 211u,
	const_213 = 212u,
	const_214 = 213u,
	const_215 = 214u,
	const_216 = 215u,
	const_217 = 215u,
	const_218 = 216u,
	const_219 = 217u,
	const_220 = 218u,
	const_221 = 219u,
	const_222 = 220u,
	const_223 = 221u,
	const_224 = 222u,
	const_225 = 223u,
	const_226 = 224u,
	const_227 = 225u,
	const_228 = 226u,
	const_229 = 227u,
	const_230 = 228u,
	const_231 = 229u,
	const_232 = 230u,
	const_233 = 231u,
	const_234 = 232u,
	const_235 = 233u,
	const_236 = 234u,
	const_237 = 235u,
	const_238 = 236u,
	const_239 = 237u,
	const_240 = 238u,
	const_241 = 239u,
	const_242 = 240u,
	const_243 = 241u,
	const_244 = 242u,
	const_245 = 243u,
	const_246 = 244u,
	const_247 = 245u,
	const_248 = 246u,
	const_249 = 247u,
	const_250 = 248u,
	const_251 = 249u,
	const_252 = 250u,
	const_253 = 251u,
	const_254 = 252u,
	const_255 = 253u,
	const_256 = 254u,
	const_257 = 255u,
	const_258 = 256u,
	const_259 = 257u,
	const_260 = 258u,
	const_261 = 259u,
	const_262 = 260u,
	const_263 = 261u,
	const_264 = 262u,
	const_265 = 263u,
	const_266 = 264u,
	const_267 = 265u,
	const_268 = 266u,
	const_269 = 267u,
	const_270 = 268u,
	const_271 = 269u,
	const_272 = 270u,
	const_273 = 271u,
	const_274 = 272u,
	const_275 = 273u,
	const_276 = 274u,
	const_277 = 275u,
	const_278 = 276u,
	const_279 = 277u,
	const_280 = 278u,
	const_281 = 279u,
	const_282 = 280u,
	const_283 = 281u,
	const_284 = 282u,
	const_285 = 283u,
	const_286 = 284u,
	const_287 = 285u,
	const_288 = 286u,
	const_289 = 287u,
	const_290 = 288u,
	const_291 = 289u,
	const_292 = 290u,
	const_293 = 291u,
	const_294 = 292u,
	const_295 = 293u,
	const_296 = 294u,
	const_297 = 295u,
	const_298 = 296u,
	const_299 = 297u,
	const_300 = 298u,
	const_301 = 299u,
	const_302 = 300u,
	const_303 = 301u,
	const_304 = 302u,
	const_305 = 303u,
	const_306 = 304u,
	const_307 = 305u,
	const_308 = 306u,
	const_309 = 307u,
	const_310 = 308u,
	const_311 = 309u,
	const_312 = 310u,
	const_313 = 311u,
	const_314 = 312u,
	const_315 = 313u,
	const_316 = 314u,
	const_317 = 315u,
	const_318 = 316u,
	const_319 = 317u,
	const_320 = 318u,
	const_321 = 319u,
	const_322 = 320u,
	const_323 = 321u,
	const_324 = 322u,
	const_325 = 323u,
	const_326 = 324u,
	const_327 = 325u,
	const_328 = 326u,
	const_329 = 327u,
	const_330 = 328u,
	const_331 = 329u,
	const_332 = 330u,
	const_333 = 331u,
	const_334 = 332u,
	const_335 = 333u,
	const_336 = 334u,
	const_337 = 335u,
	const_338 = 336u,
	const_339 = 337u,
	const_340 = 338u,
	const_341 = 339u,
	const_342 = 340u,
	const_343 = 341u,
	const_344 = 342u,
	const_345 = 343u,
	const_346 = 344u,
	const_347 = 345u,
	const_348 = 346u,
	const_349 = 347u,
	const_350 = 348u,
	const_351 = 349u,
	const_352 = 350u,
	const_353 = 351u,
	const_354 = 352u,
	const_355 = 353u,
	const_356 = 354u,
	const_357 = 355u,
	const_358 = 356u,
	const_359 = 357u,
	const_360 = 358u,
	const_361 = 359u,
	const_362 = 360u,
	const_363 = 361u,
	const_364 = 362u,
	const_365 = 363u,
	const_366 = 364u,
	const_367 = 365u,
	const_368 = 366u,
	const_369 = 367u,
	const_370 = 368u,
	const_371 = 369u,
	const_372 = 370u,
	const_373 = 371u,
	const_374 = 372u,
	const_375 = 373u,
	const_376 = 374u,
	const_377 = 375u,
	const_378 = 376u,
	const_379 = 377u,
	const_380 = 378u,
	const_381 = 379u,
	const_382 = 380u,
	const_383 = 381u,
	const_384 = 382u,
	const_385 = 383u,
	const_386 = 384u,
	const_387 = 385u,
	const_388 = 386u,
	const_389 = 387u,
	const_390 = 388u,
	const_391 = 389u,
	const_392 = 390u,
	const_393 = 391u,
	const_394 = 392u,
	const_395 = 393u,
	const_396 = 394u,
	const_397 = 395u,
	const_398 = 396u,
	const_399 = 397u,
	const_400 = 398u,
	const_401 = 399u,
	const_402 = 400u,
	const_403 = 401u,
	const_404 = 402u,
	const_405 = 403u,
	const_406 = 404u,
	const_407 = 405u,
	const_408 = 406u,
	const_409 = 407u,
	const_410 = 408u,
	const_411 = 409u,
	const_412 = 410u,
	const_413 = 411u,
	const_414 = 412u,
	const_415 = 413u,
	const_416 = 414u,
	const_417 = 415u,
	const_418 = 416u,
	const_419 = 417u,
	const_420 = 418u,
	const_421 = 419u,
	const_422 = 420u,
	const_423 = 421u,
	const_424 = 422u,
	const_425 = 423u,
	const_426 = 424u,
	const_427 = 425u,
	const_428 = 426u,
	const_429 = 427u,
	const_430 = 428u,
	const_431 = 429u,
	const_432 = 430u,
	const_433 = 431u,
	const_434 = 432u,
	const_435 = 433u,
	const_436 = 434u,
	const_437 = 435u,
	const_438 = 436u,
	const_439 = 437u,
	const_440 = 438u,
	const_441 = 439u,
	const_442 = 440u,
	const_443 = 441u,
	const_444 = 442u,
	const_445 = 443u,
	const_446 = 444u,
	const_447 = 445u,
	const_448 = 446u,
	const_449 = 447u,
	const_450 = 448u,
	const_451 = 449u,
	const_452 = 450u,
	const_453 = 451u,
	const_454 = 452u,
	const_455 = 453u,
	const_456 = 454u,
	const_457 = 455u,
	const_458 = 456u,
	const_459 = 457u,
	const_460 = 458u,
	const_461 = 459u,
	const_462 = 460u,
	const_463 = 461u,
	const_464 = 462u,
	const_465 = 463u,
	const_466 = 464u,
	const_467 = 465u,
	const_468 = 466u,
	const_469 = 467u,
	const_470 = 468u,
	const_471 = 469u,
	const_472 = 470u,
	const_473 = 471u,
	const_474 = 472u,
	const_475 = 473u,
	const_476 = 474u,
	const_477 = 475u,
	const_478 = 476u,
	const_479 = 477u,
	const_480 = 478u,
	const_481 = 479u,
	const_482 = 480u,
	const_483 = 481u,
	const_484 = 482u,
	const_485 = 483u,
	const_486 = 484u,
	const_487 = 485u,
	const_488 = 486u,
	const_489 = 487u,
	const_490 = 488u,
	const_491 = 489u,
	const_492 = 490u,
	const_493 = 491u,
	const_494 = 492u,
	const_495 = 493u,
	const_496 = 494u,
	const_497 = 495u,
	const_498 = 496u,
	const_499 = 497u,
	const_500 = 498u,
	const_501 = 499u,
	const_502 = 500u,
	const_503 = 501u,
	const_504 = 502u,
	const_505 = 503u,
	const_506 = 504u,
	const_507 = 505u,
	const_508 = 506u,
	const_509 = 507u,
	const_510 = 508u,
	const_511 = 509u,
	const_512 = 510u,
	const_513 = 511u,
	const_514 = 512u,
	const_515 = 513u,
	const_516 = 513u,
	const_517 = 514u,
	const_518 = 515u,
	const_519 = 516u,
	const_520 = 517u,
	const_521 = 518u,
	const_522 = 519u,
	const_523 = 520u,
	const_524 = 521u,
	const_525 = 522u,
	const_526 = 523u,
	const_527 = 524u,
	const_528 = 525u,
	const_529 = 526u,
	const_530 = 527u,
	const_531 = 528u,
	const_532 = 529u,
	const_533 = 530u,
	const_534 = 531u,
	const_535 = 532u,
	const_536 = 533u,
	const_537 = 534u,
	const_538 = 535u,
	const_539 = 536u,
	const_540 = 537u,
	const_541 = 538u,
	const_542 = 539u,
	const_543 = 540u,
	const_544 = 541u,
	const_545 = 542u,
	const_546 = 543u,
	const_547 = 544u,
	const_548 = 545u,
	const_549 = 546u,
	const_550 = 547u,
	const_551 = 548u,
	const_552 = 549u,
	const_553 = 550u,
	const_554 = 551u,
	const_555 = 552u,
	const_556 = 553u,
	const_557 = 554u,
	const_558 = 555u,
	const_559 = 556u,
	const_560 = 557u,
	const_561 = 558u,
	const_562 = 559u,
	const_563 = 560u,
	const_564 = 561u,
	const_565 = 562u,
	const_566 = 563u,
	const_567 = 564u,
	const_568 = 565u,
	const_569 = 566u,
	const_570 = 567u,
	const_571 = 568u,
	const_572 = 569u,
	const_573 = 570u,
	const_574 = 571u,
	const_575 = 572u,
	const_576 = 573u,
	const_577 = 574u,
	const_578 = 575u,
	const_579 = 215u,
	const_580 = 245u
}
[Flags]
internal enum Enum8 : byte
{
	flag_0 = 0,
	flag_1 = 1,
	flag_2 = 2,
	flag_3 = 4,
	flag_4 = 8,
	flag_5 = 0x10
}
internal enum Enum9 : byte
{
	const_0,
	const_1,
	const_2
}
internal enum Enum10
{
	const_0 = 0,
	const_1 = 1,
	const_2 = 2,
	const_3 = 3,
	const_4 = 4,
	const_5 = 5,
	const_6 = 15,
	const_7 = 6
}
internal enum Enum11 : uint
{
	const_0 = 0u,
	const_1 = 1u,
	const_2 = 2u,
	const_3 = 3u,
	const_4 = 4u,
	const_5 = 5u,
	const_6 = 6u,
	const_7 = 7u,
	const_8 = 8u,
	const_9 = 9u,
	const_10 = 10u,
	const_11 = 11u,
	const_12 = 0u,
	const_13 = 1u,
	const_14 = uint.MaxValue
}
internal enum Enum12 : uint
{
	const_0,
	const_1,
	const_2
}
internal abstract class Class54
{
	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	internal delegate IntPtr Delegate41();

	internal static Delegate41 delegate41_0;

	static Class54()
	{
		delegate41_0 = Class51.smethod_0<Delegate41>(Class49.bool_0 ? Class178.smethod_0(8415) : Class178.smethod_0(8354));
	}

	public abstract void vmethod_0(IntPtr intptr_0);
}
internal sealed class Class55 : Class54
{
	[UnmanagedFunctionPointer(CallingConvention.ThisCall)]
	private delegate void Delegate42(IntPtr intptr_0, IntPtr intptr_1);

	[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
	private delegate void Delegate43(IntPtr intptr_0, IntPtr intptr_1);

	internal IntPtr intptr_0;

	internal Class55(IntPtr intptr_1)
	{
		intptr_0 = intptr_1;
	}

	private T method_0<T>(int int_0)
	{
		return (T)(object)smethod_3(smethod_1(smethod_0(intptr_0), int_0 * IntPtr.Size), smethod_2(typeof(T).TypeHandle));
	}

	public override void vmethod_0(IntPtr intptr_1)
	{
		if (Class49.bool_0)
		{
			method_0<Delegate43>(2)(intptr_0, intptr_1);
		}
		else
		{
			method_0<Delegate42>(2)(intptr_0, intptr_1);
		}
	}

	static IntPtr smethod_0(IntPtr intptr_1)
	{
		return Marshal.ReadIntPtr(intptr_1);
	}

	static IntPtr smethod_1(IntPtr intptr_1, int int_0)
	{
		return Marshal.ReadIntPtr(intptr_1, int_0);
	}

	static Type smethod_2(RuntimeTypeHandle runtimeTypeHandle_0)
	{
		return Type.GetTypeFromHandle(runtimeTypeHandle_0);
	}

	static Delegate smethod_3(IntPtr intptr_1, Type type_0)
	{
		return Marshal.GetDelegateForFunctionPointer(intptr_1, type_0);
	}
}
[StructLayout(LayoutKind.Sequential)]
internal class Class56
{
	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	internal struct Struct6
	{
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)]
		public uint[] uint_0;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
		public IntPtr[] intptr_0;
	}

	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	internal struct Struct7
	{
		public Enum8 enum8_0;

		public byte byte_0;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
		public byte[] byte_1;

		public uint uint_0;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
		private uint[] uint_1;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
		private IntPtr[] intptr_0;
	}

	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	internal struct Struct8
	{
		public Enum8 enum8_0;

		public byte byte_0;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
		public byte[] byte_1;

		public uint uint_0;

		public uint uint_1;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
		private uint[] uint_2;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
		private IntPtr[] intptr_0;
	}

	internal struct Struct9
	{
		private byte byte_0;

		private static byte[] byte_1;

		public void method_0(int int_0, int int_1, byte byte_2)
		{
			byte b = byte_1[int_1];
			if (byte_2 > b)
			{
				throw smethod_0();
			}
			byte_0 = (byte)(byte_0 & ~(b << int_0));
			byte_0 = (byte)(byte_0 | (byte_2 << int_0));
		}

		static Struct9()
		{
			byte[] array_ = new byte[9];
			smethod_1((Array)array_, (RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/);
			byte_1 = array_;
		}

		static ArgumentOutOfRangeException smethod_0()
		{
			return new ArgumentOutOfRangeException();
		}

		static void smethod_1(Array array_0, RuntimeFieldHandle runtimeFieldHandle_0)
		{
			RuntimeHelpers.InitializeArray(array_0, runtimeFieldHandle_0);
		}
	}

	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	internal struct Struct10
	{
		public Enum8 enum8_0;

		public byte byte_0;

		public Enum9 enum9_0;

		private Struct9 struct9_0;

		public uint uint_0;

		public uint uint_1;

		public uint uint_2;

		public IntPtr intptr_0;

		public IntPtr intptr_1;

		[SpecialName]
		public void method_0(bool bool_0)
		{
			struct9_0.method_0(4, 1, (byte)(bool_0 ? 1 : 0));
		}

		[SpecialName]
		public void method_1(byte byte_1)
		{
			struct9_0.method_0(5, 3, byte_1);
		}
	}

	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	internal struct Struct11
	{
		public Enum8 enum8_0;

		public byte byte_0;

		[MarshalAs(UnmanagedType.U1)]
		public bool bool_0;

		public byte byte_1;

		public uint uint_0;

		public IntPtr intptr_0;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
		private uint[] uint_1;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1)]
		private IntPtr[] intptr_1;
	}

	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	internal struct Struct12
	{
		public Enum8 enum8_0;

		public byte byte_0;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
		public byte[] byte_1;

		public uint uint_0;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
		private uint[] uint_1;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
		private IntPtr[] intptr_0;
	}

	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	internal struct Struct13
	{
		public Enum8 enum8_0;

		public byte byte_0;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
		public byte[] byte_1;

		public uint uint_0;

		public uint uint_1;

		public Enum11 enum11_0;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
		private IntPtr[] intptr_0;
	}

	[CompilerGenerated]
	private Struct6 struct6_0;

	[SpecialName]
	[CompilerGenerated]
	internal Struct6 method_0()
	{
		return struct6_0;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void method_1(Struct6 struct6_1)
	{
		struct6_0 = struct6_1;
	}

	internal static U smethod_0<T, U>(T gparam_0) where T : struct where U : struct
	{
		IntPtr intptr_ = smethod_3(smethod_2(smethod_1(typeof(T).TypeHandle)));
		smethod_4((object)gparam_0, intptr_, bool_0: false);
		U result = (U)smethod_5(intptr_, smethod_1(typeof(U).TypeHandle));
		smethod_6(intptr_);
		return result;
	}

	public Class56()
	{
		method_1(new Struct6
		{
			uint_0 = new uint[4],
			intptr_0 = new IntPtr[2]
		});
		Struct7 struct7_ = Class171.smethod_214(this);
		struct7_.uint_0 = Class49.uint_0;
		Class171.smethod_274(this, struct7_);
	}

	internal Class56(Struct19 struct19_0)
	{
		method_1(new Struct6
		{
			uint_0 = new uint[4],
			intptr_0 = new IntPtr[2]
		});
	}

	bool Equals(object obj)
	{
		if (!(obj is Class56 class56_))
		{
			return false;
		}
		Struct7 @struct = Class171.smethod_214(this);
		if (Class171.smethod_214(class56_).enum8_0 != @struct.enum8_0)
		{
			return false;
		}
		if (Class171.smethod_214(class56_).byte_0 != @struct.byte_0)
		{
			return false;
		}
		return @struct.uint_0 == Class171.smethod_214(class56_).uint_0;
	}

	int GetHashCode()
	{
		Struct7 @struct = Class171.smethod_214(this);
		return (@struct.uint_0.GetHashCode() * 397 + @struct.enum8_0.GetHashCode()) * 397 + @struct.byte_0.GetHashCode();
	}

	static Type smethod_1(RuntimeTypeHandle runtimeTypeHandle_0)
	{
		return Type.GetTypeFromHandle(runtimeTypeHandle_0);
	}

	static int smethod_2(Type type_0)
	{
		return Marshal.SizeOf(type_0);
	}

	static IntPtr smethod_3(int int_0)
	{
		return Marshal.AllocHGlobal(int_0);
	}

	static void smethod_4(object object_0, IntPtr intptr_0, bool bool_0)
	{
		Marshal.StructureToPtr(object_0, intptr_0, bool_0);
	}

	static object smethod_5(IntPtr intptr_0, Type type_0)
	{
		return Marshal.PtrToStructure(intptr_0, type_0);
	}

	static void smethod_6(IntPtr intptr_0)
	{
		Marshal.FreeHGlobal(intptr_0);
	}
}
[StructLayout(LayoutKind.Sequential)]
internal sealed class Class57 : Class56
{
	public Class57()
		: base(Class49.struct19_0)
	{
		Struct11 struct11_ = Class171.smethod_215((Class56)this);
		struct11_.enum8_0 = Enum8.flag_3;
		struct11_.byte_0 = 0;
		struct11_.bool_0 = false;
		struct11_.byte_1 = 0;
		struct11_.uint_0 = Class49.uint_0;
		struct11_.intptr_0 = IntPtr.Zero;
		Class171.smethod_149((Class56)this, struct11_);
	}

	public Class57(IntPtr intptr_0)
		: base(Class49.struct19_0)
	{
		Struct11 struct11_ = Class171.smethod_215((Class56)this);
		struct11_.enum8_0 = Enum8.flag_3;
		struct11_.byte_0 = 0;
		struct11_.bool_0 = false;
		struct11_.byte_1 = 0;
		struct11_.uint_0 = Class49.uint_0;
		struct11_.intptr_0 = intptr_0;
		Class171.smethod_149((Class56)this, struct11_);
	}

	public Class57(IntPtr intptr_0, bool bool_0)
		: base(Class49.struct19_0)
	{
		Struct11 struct11_ = Class171.smethod_215((Class56)this);
		struct11_.enum8_0 = Enum8.flag_3;
		struct11_.byte_0 = 0;
		struct11_.bool_0 = bool_0;
		struct11_.byte_1 = 0;
		struct11_.uint_0 = Class49.uint_0;
		struct11_.intptr_0 = intptr_0;
		Class171.smethod_149((Class56)this, struct11_);
	}
}
internal sealed class Class66 : TypeConverter
{
	bool TypeConverter.CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
	{
		if (!new Type[14]
		{
			smethod_0(typeof(IntPtr).TypeHandle),
			smethod_0(typeof(UIntPtr).TypeHandle),
			smethod_0(typeof(int).TypeHandle),
			smethod_0(typeof(uint).TypeHandle),
			smethod_0(typeof(long).TypeHandle),
			smethod_0(typeof(ulong).TypeHandle),
			smethod_0(typeof(ushort).TypeHandle),
			smethod_0(typeof(short).TypeHandle),
			smethod_0(typeof(float).TypeHandle),
			smethod_0(typeof(double).TypeHandle),
			smethod_0(typeof(bool).TypeHandle),
			smethod_0(typeof(byte).TypeHandle),
			smethod_0(typeof(sbyte).TypeHandle),
			smethod_0(typeof(Class57).TypeHandle)
		}.Contains(sourceType))
		{
			return method_0(context, sourceType);
		}
		return true;
	}

	object TypeConverter.ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
	{
		if (value is Class57)
		{
			return value;
		}
		if (value is IntPtr)
		{
			return new Class57((IntPtr)value);
		}
		if (value is UIntPtr)
		{
			return Class171.smethod_296((UIntPtr)value);
		}
		if (value is sbyte)
		{
			return Class171.smethod_59((sbyte)value);
		}
		if (!(value is byte))
		{
			if (value is short)
			{
				return Class171.smethod_339((short)value);
			}
			if (!(value is ushort))
			{
				if (value is int)
				{
					return Class171.smethod_166((int)value);
				}
				if (value is uint)
				{
					return Class171.smethod_369((uint)value);
				}
				if (!(value is long))
				{
					if (value is ulong)
					{
						return Class171.smethod_124((ulong)value);
					}
					if (!(value is float))
					{
						if (value is double)
						{
							return Class171.smethod_438((double)value);
						}
						if (value is bool)
						{
							return new Class57((IntPtr)(((bool)value) ? 1 : 0));
						}
						return null;
					}
					return Class171.smethod_415((float)value);
				}
				return Class171.smethod_193((long)value);
			}
			return Class171.smethod_379((ushort)value);
		}
		return Class171.smethod_72((byte)value);
	}

	static Type smethod_0(RuntimeTypeHandle runtimeTypeHandle_0)
	{
		return Type.GetTypeFromHandle(runtimeTypeHandle_0);
	}

	bool method_0(ITypeDescriptorContext itypeDescriptorContext_0, Type type_0)
	{
		return base.CanConvertFrom(itypeDescriptorContext_0, type_0);
	}
}
[StructLayout(LayoutKind.Sequential)]
internal sealed class Class58 : Class56
{
	public Class58()
		: base(Class49.struct19_0)
	{
		Struct12 struct12_ = Class171.smethod_16((Class56)this);
		struct12_.enum8_0 = Enum8.flag_4;
		struct12_.byte_0 = 0;
		struct12_.uint_0 = Class49.uint_0;
		Class171.smethod_376(struct12_, (Class56)this);
	}
}
[StructLayout(LayoutKind.Sequential)]
internal sealed class Class59 : Class56
{
	public Class59()
		: base(Class49.struct19_0)
	{
		Struct10 struct10_ = Class171.smethod_381((Class56)this);
		struct10_.enum8_0 = Enum8.flag_2;
		struct10_.byte_0 = 0;
		struct10_.enum9_0 = Enum9.const_0;
		struct10_.method_0(bool_0: false);
		struct10_.method_1(0);
		struct10_.uint_0 = Class49.uint_0;
		struct10_.uint_1 = Class49.uint_0;
		struct10_.uint_2 = Class49.uint_0;
		struct10_.intptr_0 = IntPtr.Zero;
		struct10_.intptr_1 = IntPtr.Zero;
		Class171.smethod_424(struct10_, (Class56)this);
	}

	public override bool System.Object.Equals(object obj)
	{
		Class59 @class = obj as Class59;
		if (Class171.smethod_314(@class, (Class59)null))
		{
			return false;
		}
		Struct6 @struct = method_0();
		Struct6 struct2 = @class.method_0();
		if (@struct.uint_0[0] != struct2.uint_0[0] || @struct.uint_0[1] != struct2.uint_0[1] || @struct.uint_0[2] != struct2.uint_0[2] || @struct.uint_0[3] != struct2.uint_0[3] || !(@struct.intptr_0[0] == struct2.intptr_0[0]))
		{
			return false;
		}
		return @struct.intptr_0[1] == struct2.intptr_0[1];
	}

	public override int System.Object.GetHashCode()
	{
		Struct6 @struct = method_0();
		return ((int)((((@struct.uint_0[0] * 397 + @struct.uint_0[1]) * 397 + @struct.uint_0[2]) * 397 + @struct.uint_0[3]) * 397) + (int)@struct.intptr_0[0]) * 397 + (int)@struct.intptr_0[1];
	}
}
[StructLayout(LayoutKind.Sequential)]
internal class Class60 : Class56
{
	public Class60()
		: base(Class49.struct19_0)
	{
		Struct13 struct13_ = Class171.smethod_396((Class56)this);
		struct13_.enum8_0 = Enum8.flag_5;
		struct13_.byte_0 = 0;
		struct13_.uint_1 = Class49.uint_0;
		struct13_.enum11_0 = Enum11.const_14;
		struct13_.uint_0 = Class49.uint_0;
		Class171.smethod_57(struct13_, (Class56)this);
	}

	internal Class60(Struct19 struct19_0)
		: base(struct19_0)
	{
	}
}
[StructLayout(LayoutKind.Sequential)]
internal sealed class Class61 : Class60
{
	public Class61()
		: base(Class49.struct19_0)
	{
		Struct13 struct13_ = Class171.smethod_396((Class56)this);
		struct13_.enum8_0 = Enum8.flag_5;
		struct13_.byte_0 = 0;
		struct13_.uint_1 = Class49.uint_0;
		struct13_.enum11_0 = Enum11.const_14;
		struct13_.uint_0 = Class49.uint_0;
		Class171.smethod_57(struct13_, (Class56)this);
	}
}
[StructLayout(LayoutKind.Sequential)]
internal class Class62 : Class56
{
	public Class62(uint uint_0, uint uint_1)
		: base(Class49.struct19_0)
	{
		Struct8 struct8_ = Class171.smethod_187((Class56)this);
		struct8_.enum8_0 = Enum8.flag_1;
		struct8_.byte_0 = (byte)uint_1;
		struct8_.uint_0 = Class49.uint_0;
		struct8_.uint_1 = uint_0;
		Class171.smethod_275((Class56)this, struct8_);
	}

	public override bool System.Object.Equals(object obj)
	{
		Class62 @class = obj as Class62;
		if (Class171.smethod_133((Class62)null, @class))
		{
			return false;
		}
		return Class171.smethod_333(this) == Class171.smethod_333(@class);
	}

	public override int System.Object.GetHashCode()
	{
		return Class171.smethod_333(this).GetHashCode();
	}
}
[StructLayout(LayoutKind.Sequential)]
internal sealed class Class63 : Class62
{
	public Class63()
		: base(Class49.uint_0, 0u)
	{
	}
}
[StructLayout(LayoutKind.Sequential)]
internal sealed class Class64 : Class62
{
	public Class64()
		: base(Class49.uint_0, 8u)
	{
	}
}
[StructLayout(LayoutKind.Sequential)]
internal sealed class Class65 : Class62
{
	public Class65()
		: base(Class49.uint_0, 16u)
	{
	}
}
internal struct Struct14
{
	public IntPtr intptr_0;

	public IntPtr intptr_1;

	public IntPtr intptr_2;

	public void method_0()
	{
		IntPtr intPtr = intptr_0;
		intptr_0 = (intptr_1 = IntPtr.Zero);
		while (intPtr != IntPtr.Zero)
		{
			IntPtr intPtr2 = ((Struct15)smethod_1(intPtr, smethod_0(typeof(Struct15).TypeHandle))).intptr_0;
			Class171.smethod_188(intPtr);
			intPtr = intPtr2;
		}
	}

	static Type smethod_0(RuntimeTypeHandle runtimeTypeHandle_0)
	{
		return Type.GetTypeFromHandle(runtimeTypeHandle_0);
	}

	static object smethod_1(IntPtr intptr_3, Type type_0)
	{
		return Marshal.PtrToStructure(intptr_3, type_0);
	}
}
internal struct Struct15
{
	public IntPtr intptr_0;

	public IntPtr intptr_1;

	public IntPtr intptr_2;

	public IntPtr intptr_3;
}
internal struct Struct16
{
	public IntPtr intptr_0;

	public IntPtr intptr_1;

	public IntPtr intptr_2;

	public IntPtr intptr_3;

	public IntPtr intptr_4;

	public void method_0()
	{
		if (!(intptr_0 == IntPtr.Zero))
		{
			Class171.smethod_188(intptr_0);
			intptr_0 = (intptr_1 = (intptr_2 = (intptr_3 = IntPtr.Zero)));
		}
	}
}
internal struct Struct17
{
	public IntPtr intptr_0;

	public IntPtr intptr_1;

	public IntPtr intptr_2;

	public void method_0()
	{
		if (!(intptr_0 == IntPtr.Zero))
		{
			Class171.smethod_188(intptr_0);
			intptr_0 = (intptr_1 = (intptr_2 = IntPtr.Zero));
		}
	}
}
internal struct Struct18
{
	private IntPtr intptr_0;

	public Struct14 struct14_0;

	public IntPtr intptr_1;

	public IntPtr intptr_2;

	public uint uint_0;

	public uint uint_1;

	public uint uint_2;

	public Struct16 struct16_0;

	public IntPtr intptr_3;

	public IntPtr intptr_4;

	public Struct17 struct17_0;

	public Struct17 struct17_1;

	public IntPtr intptr_5;
}
internal struct Struct19
{
}
internal struct Struct20
{
}
internal static class Class67
{
	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	internal delegate int Delegate44(ref Struct30 struct30_0);

	internal static Delegate44 delegate44_0;

	static Class67()
	{
		delegate44_0 = (Delegate44)smethod_1(new Class123(Class127.bool_0 ? Class171.smethod_99() : Class171.smethod_179()).method_2(Class127.bool_0 ? Class178.smethod_0(8489) : Class178.smethod_0(8476)), smethod_0(typeof(Delegate44).TypeHandle));
	}

	static Type smethod_0(RuntimeTypeHandle runtimeTypeHandle_0)
	{
		return Type.GetTypeFromHandle(runtimeTypeHandle_0);
	}

	static Delegate smethod_1(IntPtr intptr_0, Type type_0)
	{
		return Marshal.GetDelegateForFunctionPointer(intptr_0, type_0);
	}
}
[StructLayout(LayoutKind.Sequential, Pack = 1)]
internal struct Struct21
{
	public byte byte_0;

	public byte byte_1;

	public byte byte_2;

	public byte byte_3;

	public byte byte_4;
}
[StructLayout(LayoutKind.Sequential, Pack = 1)]
internal struct Struct22
{
	[StructLayout(LayoutKind.Sequential, Size = 2)]
	[UnsafeValueType]
	[CompilerGenerated]
	public struct Struct23
	{
		public byte byte_0;
	}

	public int int_0;

	public int int_1;

	public byte byte_0;

	public byte byte_1;

	public byte byte_2;

	public byte byte_3;

	public byte byte_4;

	public byte byte_5;

	public byte byte_6;

	public byte byte_7;

	public byte byte_8;

	public byte byte_9;

	public byte byte_10;

	public byte byte_11;

	public byte byte_12;

	public Struct21 struct21_0;

	public Struct23 struct23_0;
}
[StructLayout(LayoutKind.Sequential, Pack = 1)]
internal struct Struct24
{
	public byte byte_0;

	public byte byte_1;

	public byte byte_2;

	public byte byte_3;

	public byte byte_4;

	public byte byte_5;

	public byte byte_6;

	public byte byte_7;

	public byte byte_8;

	public byte byte_9;

	public byte byte_10;

	public byte byte_11;
}
[StructLayout(LayoutKind.Sequential, Pack = 4)]
internal struct Struct25
{
	public int int_0;

	public int int_1;

	public int int_2;

	public long long_0;
}
[StructLayout(LayoutKind.Sequential, Pack = 1)]
internal struct Struct26
{
	[StructLayout(LayoutKind.Sequential, Size = 16)]
	[UnsafeValueType]
	[CompilerGenerated]
	public struct Struct27
	{
		public sbyte sbyte_0;
	}

	public int int_0;

	public int int_1;

	public Struct27 struct27_0;

	public int int_2;

	public Struct24 struct24_0;

	public ulong ulong_0;

	public long long_0;

	public uint uint_0;

	[SpecialName]
	public unsafe string method_0()
	{
		fixed (sbyte* pSbyte_ = &struct27_0.sbyte_0)
		{
			return smethod_0(pSbyte_);
		}
	}

	unsafe static string smethod_0(sbyte* pSbyte_0)
	{
		return new string(pSbyte_0);
	}
}
[StructLayout(LayoutKind.Sequential, Pack = 1)]
internal struct Struct28
{
	[StructLayout(LayoutKind.Sequential, Size = 64)]
	[CompilerGenerated]
	[UnsafeValueType]
	public struct Struct29
	{
		public sbyte sbyte_0;
	}

	public Struct29 struct29_0;

	public int int_0;

	public int int_1;

	public int int_2;

	public uint uint_0;

	public Struct25 struct25_0;

	public uint uint_1;
}
[StructLayout(LayoutKind.Sequential, Pack = 1)]
internal struct Struct30
{
	[StructLayout(LayoutKind.Sequential, Size = 64)]
	[UnsafeValueType]
	[CompilerGenerated]
	public struct Struct31
	{
		public sbyte sbyte_0;
	}

	[StructLayout(LayoutKind.Sequential, Size = 160)]
	[UnsafeValueType]
	[CompilerGenerated]
	public struct Struct32
	{
		public uint uint_0;
	}

	public unsafe byte* pByte_0;

	public ulong ulong_0;

	public uint uint_0;

	public Struct31 struct31_0;

	public uint uint_1;

	public ulong ulong_1;

	public Struct26 struct26_0;

	public Struct28 struct28_0;

	public Struct28 struct28_1;

	public Struct28 struct28_2;

	public Struct22 struct22_0;

	public Struct32 struct32_0;
}
[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
[CompilerGenerated]
internal sealed class Class68
{
	internal static ResourceManager resourceManager_0;

	internal static CultureInfo cultureInfo_0;

	internal Class68()
	{
	}
}
internal sealed class Class8 : Class6
{
	private Class8(Stream stream_0, bool bool_0, Enum39 enum39_0)
		: base(stream_0, bool_0, enum39_0)
	{
	}

	private Class8(Stream stream_0, string string_0, bool bool_0, Enum39 enum39_0)
		: base(stream_0, string_0, bool_0, enum39_0)
	{
	}

	void Class6.________________________________________()
	{
		class154_0.method_15(Class171.smethod_350(class154_0, (Class5)this));
	}
}
public sealed class GClass1
{
	[CompilerGenerated]
	private IntPtr intptr_0;

	[CompilerGenerated]
	private IntPtr intptr_1;

	[CompilerGenerated]
	private uint uint_0;

	[CompilerGenerated]
	private string string_0;

	[CompilerGenerated]
	private string string_1;

	[CompilerGenerated]
	private bool bool_0;

	[CompilerGenerated]
	private bool bool_1;

	internal List<Class152> list_0;

	internal GClass2 gclass2_0;

	private Class69 class69_0;

	[SpecialName]
	[CompilerGenerated]
	public IntPtr method_0()
	{
		return intptr_0;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void method_1(IntPtr intptr_2)
	{
		intptr_0 = intptr_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public IntPtr method_2()
	{
		return intptr_1;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void method_3(IntPtr intptr_2)
	{
		intptr_1 = intptr_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint method_4()
	{
		return uint_0;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void method_5(uint uint_1)
	{
		uint_0 = uint_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public string method_6()
	{
		return string_0;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void method_7(string string_2)
	{
		string_0 = string_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public string method_8()
	{
		return string_1;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void method_9(string string_2)
	{
		string_1 = string_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool method_10()
	{
		return bool_0;
	}

	[SpecialName]
	[CompilerGenerated]
	private void method_11(bool bool_2)
	{
		bool_0 = bool_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool method_12()
	{
		return bool_1;
	}

	[SpecialName]
	[CompilerGenerated]
	private void method_13(bool bool_2)
	{
		bool_1 = bool_2;
	}

	internal GClass1(GClass2 gclass2_1, Class69 class69_1, IntPtr intptr_2, bool bool_2)
		: this(gclass2_1, class69_1, intptr_2, bool_2, bool_3: false)
	{
	}

	internal GClass1(GClass2 gclass2_1, Class69 class69_1, IntPtr intptr_2, bool bool_2, bool bool_3)
	{
		method_1(intptr_2);
		method_11(bool_2);
		method_13(bool_3);
		gclass2_0 = gclass2_1;
		class69_0 = class69_1;
	}

	internal IntPtr method_14(object object_0, bool bool_2 = false)
	{
		bool flag;
		ushort num = (ushort)((flag = object_0 is ushort) ? ((ushort)object_0) : 0);
		string string_ = ((object_0 is string) ? ((string)object_0) : null);
		if (list_0 == null)
		{
			foreach (KeyValuePair<GClass1, List<Class152>> item in gclass2_0.dictionary_0)
			{
				if (!(item.Key.method_0() == method_0()) || item.Key.method_4() != method_4() || !smethod_0(item.Key.method_6(), method_6()) || !(item.Key.method_2() == method_2()))
				{
					continue;
				}
				list_0 = item.Value;
				break;
			}
		}
		if (list_0 == null && Class171.smethod_130(this).Count == 0)
		{
			return IntPtr.Zero;
		}
		if (list_0 != null)
		{
			foreach (Class152 item2 in list_0)
			{
				if ((flag && item2.method_2() != num) || (!flag && (!item2.method_0() || smethod_1(item2.method_4(), string_))))
				{
					continue;
				}
				if (Class171.smethod_85(item2))
				{
					Class69 @class = ((class69_0 == null || !bool_2) ? Class171.smethod_42(gclass2_0) : class69_0);
					GClass1 gClass = @class[item2.method_8().method_0()];
					if (gClass == null)
					{
						if (smethod_2(item2.method_8().method_0(), Class178.smethod_0(8498), StringComparison.OrdinalIgnoreCase) == -1)
						{
							gClass = Class171.smethod_226(this, item2.method_8().method_0());
							if (gClass == null)
							{
								return IntPtr.Zero;
							}
							return Class171.smethod_221(gClass, item2.method_8().method_6(), bool_0: false);
						}
						string string_2 = Class171.smethod_432(item2.method_8().method_0(), method_8(), (string)null, Enum43.flag_1, 0, IntPtr.Zero);
						if (!smethod_3(string_2))
						{
							gClass = @class[string_2];
						}
						if (gClass == null)
						{
							return IntPtr.Zero;
						}
					}
					return item2.method_8().method_2() ? Class171.smethod_221(gClass, item2.method_8().method_6(), bool_0: false) : Class171.smethod_243(gClass, item2.method_8().method_4(), bool_0: false);
				}
				return method_0().smethod_9(item2.method_6());
			}
		}
		return IntPtr.Zero;
	}

	static bool smethod_0(string string_2, string string_3)
	{
		return string_2 == string_3;
	}

	static bool smethod_1(string string_2, string string_3)
	{
		return string_2 != string_3;
	}

	static int smethod_2(string string_2, string string_3, StringComparison stringComparison_0)
	{
		return string_2.IndexOf(string_3, stringComparison_0);
	}

	static bool smethod_3(string string_2)
	{
		return string.IsNullOrEmpty(string_2);
	}
}
internal sealed class Class69 : List<GClass1>
{
	[CompilerGenerated]
	private sealed class Class70
	{
		public string string_0;

		internal bool method_0(GClass1 gclass1_0)
		{
			return smethod_0(gclass1_0.method_6(), string_0, StringComparison.OrdinalIgnoreCase);
		}

		internal bool method_1(GClass1 gclass1_0)
		{
			return smethod_0(gclass1_0.method_8(), string_0, StringComparison.OrdinalIgnoreCase);
		}

		static bool smethod_0(string string_1, string string_2, StringComparison stringComparison_0)
		{
			return string_1.Equals(string_2, stringComparison_0);
		}
	}

	[CompilerGenerated]
	internal sealed class Class71
	{
		public IntPtr intptr_0;

		internal bool method_0(GClass1 gclass1_0)
		{
			return gclass1_0.method_0() == intptr_0;
		}
	}

	[CompilerGenerated]
	private sealed class Class72
	{
		public string string_0;

		internal bool method_0(GClass1 gclass1_0)
		{
			return smethod_0(gclass1_0.method_8(), string_0, StringComparison.OrdinalIgnoreCase);
		}

		static bool smethod_0(string string_1, string string_2, StringComparison stringComparison_0)
		{
			return string_1.Equals(string_2, stringComparison_0);
		}
	}

	internal GClass2 gclass2_0;

	public GClass1 this[string string_0]
	{
		get
		{
			return Find((GClass1 gclass1_0) => Class72.smethod_0(gclass1_0.method_8(), string_0, StringComparison.OrdinalIgnoreCase));
		}
	}

	public Class69(GClass2 gclass2_1)
	{
		gclass2_0 = gclass2_1;
	}

	public IntPtr method_0(string string_0)
	{
		int num = (smethod_0(string_0) ? FindIndex((GClass1 gclass1_0) => Class70.smethod_0(gclass1_0.method_6(), string_0, StringComparison.OrdinalIgnoreCase)) : FindIndex((GClass1 gclass1_0) => Class70.smethod_0(gclass1_0.method_8(), string_0, StringComparison.OrdinalIgnoreCase)));
		if (num < 0)
		{
			return IntPtr.Zero;
		}
		return base[num].method_0();
	}

	static bool smethod_0(string string_0)
	{
		return Path.IsPathRooted(string_0);
	}
}
public sealed class GClass2
{
	private sealed class Class73 : WaitHandle
	{
		public Class73(IntPtr intptr_0)
		{
			smethod_1((WaitHandle)this, smethod_0(intptr_0, bool_0: true));
		}

		static SafeWaitHandle smethod_0(IntPtr intptr_0, bool bool_0)
		{
			return new SafeWaitHandle(intptr_0, bool_0);
		}

		static void smethod_1(WaitHandle waitHandle_0, SafeWaitHandle safeWaitHandle_0)
		{
			waitHandle_0.SafeWaitHandle = safeWaitHandle_0;
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class Class74
	{
		public static readonly Class74 CacheSlot__whole_module_9 = new Class74();

		public static Func<GClass1, bool> Delegate__whole_module_9_57_0;

		public static Func<GClass1, bool> Delegate__whole_module_9_57_1;

		internal bool method_0(GClass1 gclass1_0)
		{
			return gclass1_0.method_10();
		}

		internal bool method_1(GClass1 gclass1_0)
		{
			return Class171.smethod_109(gclass1_0);
		}
	}

	[CompilerGenerated]
	private int int_0;

	[CompilerGenerated]
	private string string_0;

	[CompilerGenerated]
	private string string_1;

	[CompilerGenerated]
	private bool bool_0;

	[CompilerGenerated]
	private bool bool_1;

	[CompilerGenerated]
	private IntPtr intptr_0;

	internal bool bool_2;

	internal bool bool_3 = true;

	internal bool bool_4;

	private List<Class82> list_0 = new List<Class82>();

	internal List<GClass1> list_1 = new List<GClass1>();

	internal Dictionary<GClass1, List<Class152>> dictionary_0 = new Dictionary<GClass1, List<Class152>>();

	internal GClass3 gclass3_0;

	internal static readonly bool bool_5 = Class171.GetProcAddress(Class171.GetModuleHandle(Class178.smethod_0(8503)), Class178.smethod_0(8520)) != IntPtr.Zero;

	[SpecialName]
	[CompilerGenerated]
	public int method_0()
	{
		return int_0;
	}

	[SpecialName]
	[CompilerGenerated]
	private void method_1(int int_1)
	{
		int_0 = int_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public string method_2()
	{
		return string_0;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void method_3(string string_2)
	{
		string_0 = string_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public string method_4()
	{
		return string_1;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void method_5(string string_2)
	{
		string_1 = string_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool method_6()
	{
		return bool_0;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void method_7(bool bool_6)
	{
		bool_0 = bool_6;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool method_8()
	{
		return bool_1;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void method_9(bool bool_6)
	{
		bool_1 = bool_6;
	}

	[SpecialName]
	[CompilerGenerated]
	public IntPtr method_10()
	{
		return intptr_0;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void method_11(IntPtr intptr_1)
	{
		intptr_0 = intptr_1;
	}

	internal T method_12<T>(T gparam_0) where T : Class82
	{
		if (gparam_0.method_0() == Class171.GetCurrentProcessId())
		{
			return gparam_0;
		}
		list_0.Add(gparam_0);
		if (!bool_4)
		{
			IntPtr intPtr = Class171.smethod_245(this, Class124.Enum32.flag_11, bool_0: false, method_0());
			if (intPtr != IntPtr.Zero)
			{
				smethod_0((WaitHandle)new Class73(intPtr), new WaitOrTimerCallback(method_13), (object)null, -1, bool_6: true);
				bool_4 = true;
			}
		}
		return gparam_0;
	}

	private void method_13(object object_0, bool bool_6)
	{
		foreach (Class82 item in list_0)
		{
			Class171.smethod_383(item);
		}
		if (method_10() != IntPtr.Zero)
		{
			Class171.CloseHandle(method_10());
		}
		method_11(IntPtr.Zero);
		list_0.Clear();
		bool_3 = false;
	}

	internal GClass2(uint uint_0)
	{
		method_1((int)uint_0);
	}

	static RegisteredWaitHandle smethod_0(WaitHandle waitHandle_0, WaitOrTimerCallback waitOrTimerCallback_0, object object_0, int int_1, bool bool_6)
	{
		return ThreadPool.RegisterWaitForSingleObject(waitHandle_0, waitOrTimerCallback_0, object_0, int_1, bool_6);
	}
}
internal sealed class Class75
{
	[CompilerGenerated]
	private int int_0;

	[CompilerGenerated]
	private IntPtr intptr_0;

	[CompilerGenerated]
	private int int_1;

	[CompilerGenerated]
	private int int_2;

	[CompilerGenerated]
	private IntPtr intptr_1;

	[CompilerGenerated]
	private ThreadPriorityLevel threadPriorityLevel_0;

	private GClass2 gclass2_0;

	[SpecialName]
	[CompilerGenerated]
	public int method_0()
	{
		return int_0;
	}

	[SpecialName]
	[CompilerGenerated]
	private void method_1(int int_3)
	{
		int_0 = int_3;
	}

	[SpecialName]
	[CompilerGenerated]
	public IntPtr method_2()
	{
		return intptr_0;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void method_3(IntPtr intptr_2)
	{
		intptr_0 = intptr_2;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void method_4(int int_3)
	{
		int_1 = int_3;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void method_5(int int_3)
	{
		int_2 = int_3;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void method_6(IntPtr intptr_2)
	{
		intptr_1 = intptr_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public ThreadPriorityLevel method_7()
	{
		return threadPriorityLevel_0;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void method_8(ThreadPriorityLevel threadPriorityLevel_1)
	{
		threadPriorityLevel_0 = threadPriorityLevel_1;
	}

	[SpecialName]
	public Class76 method_9()
	{
		foreach (Class79 item in Class171.smethod_21())
		{
			if (item.method_0().intptr_0.ToInt64() != gclass2_0.method_0())
			{
				continue;
			}
			foreach (Class124.Struct39 item2 in item.method_2())
			{
				if (item2.struct47_0.intptr_1.ToInt64() == method_0())
				{
					return new Class76(item2);
				}
			}
		}
		return null;
	}

	internal Class75(GClass2 gclass2_1, int int_3)
	{
		gclass2_0 = gclass2_1;
		method_1(int_3);
	}
}
internal enum Enum13
{
	const_0,
	const_1,
	const_2,
	const_3,
	const_4,
	const_5,
	const_6,
	const_7,
	const_8,
	const_9,
	const_10,
	const_11,
	const_12,
	const_13,
	const_14,
	const_15,
	const_16,
	const_17,
	const_18,
	const_19,
	const_20,
	const_21,
	const_22,
	const_23,
	const_24,
	const_25,
	const_26,
	const_27,
	const_28,
	const_29,
	const_30,
	const_31,
	const_32,
	const_33,
	const_34,
	const_35,
	const_36,
	const_37
}
internal enum Enum14
{
	const_0,
	const_1,
	const_2,
	const_3,
	const_4,
	const_5,
	const_6,
	const_7,
	const_8
}
internal sealed class Class76
{
	internal Class124.Struct39 struct39_0;

	internal Class76(Class124.Struct39 struct39_1)
	{
		struct39_0 = struct39_1;
	}
}
internal sealed class Class77
{
	[CompilerGenerated]
	internal sealed class Class78
	{
		public List<Class77> list_0;

		internal bool method_0(IntPtr intptr_0, IntPtr intptr_1)
		{
			Class77 @class = new Class77(intptr_0);
			if (Class171.smethod_150(@class))
			{
				list_0.Add(@class);
			}
			return true;
		}
	}

	[CompilerGenerated]
	private IntPtr intptr_0;

	[CompilerGenerated]
	private int int_0;

	[CompilerGenerated]
	private int int_1;

	[SpecialName]
	[CompilerGenerated]
	public IntPtr method_0()
	{
		return intptr_0;
	}

	[SpecialName]
	[CompilerGenerated]
	private void method_1(IntPtr intptr_1)
	{
		intptr_0 = intptr_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public int method_2()
	{
		return int_0;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void method_3(int int_2)
	{
		int_0 = int_2;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void method_4(int int_2)
	{
		int_1 = int_2;
	}

	private Class77(IntPtr intptr_1)
	{
		method_1(intptr_1);
	}
}
internal sealed class Class79
{
	[CompilerGenerated]
	private Class124.Struct38 struct38_0;

	[CompilerGenerated]
	private List<Class124.Struct39> list_0;

	[SpecialName]
	[CompilerGenerated]
	public Class124.Struct38 method_0()
	{
		return struct38_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_1(Class124.Struct38 struct38_1)
	{
		struct38_0 = struct38_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public List<Class124.Struct39> method_2()
	{
		return list_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_3(List<Class124.Struct39> list_1)
	{
		list_0 = list_1;
	}

	public Class79()
	{
		method_3(new List<Class124.Struct39>());
	}
}
internal sealed class Class80
{
}
public sealed class GClass3 : Class84
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class Class81
	{
		public static readonly Class81 CacheSlot__whole_module_9 = new Class81();

		public static Func<GClass5, bool> Delegate__whole_module_9_14_0;

		internal bool method_0(GClass5 gclass5_0)
		{
			return smethod_0(gclass5_0.method_0(), Class178.smethod_0(31201));
		}

		static bool smethod_0(string string_0, string string_1)
		{
			return string_0 == string_1;
		}
	}

	[CompilerGenerated]
	private IntPtr intptr_1;

	[CompilerGenerated]
	private IntPtr intptr_2;

	[CompilerGenerated]
	private IntPtr intptr_3;

	[SpecialName]
	[CompilerGenerated]
	public IntPtr method_24()
	{
		return intptr_1;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void method_25(IntPtr intptr_4)
	{
		intptr_1 = intptr_4;
	}

	[SpecialName]
	[CompilerGenerated]
	public IntPtr method_26()
	{
		return intptr_2;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void method_27(IntPtr intptr_4)
	{
		intptr_2 = intptr_4;
	}

	[SpecialName]
	[CompilerGenerated]
	public IntPtr method_28()
	{
		return intptr_3;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void method_29(IntPtr intptr_4)
	{
		intptr_3 = intptr_4;
	}

	internal GClass3(GClass2 gclass2_1)
		: base(gclass2_1)
	{
		method_8(gclass2_1.method_0());
		Class171.smethod_352(this);
	}

	void Class82.________________________________________()
	{
		if (method_2() == IntPtr.Zero && method_0() != -1)
		{
			method_3(Class171.OpenProcess(Class124.Enum32.flag_2 | Class124.Enum32.flag_3 | Class124.Enum32.flag_4 | Class124.Enum32.flag_5 | Class124.Enum32.flag_9, bool_0: false, method_0()));
		}
	}

	public bool method_30(IntPtr intptr_4, ulong ulong_0, out bool bool_2)
	{
		bool_2 = false;
		if (!(method_24() == IntPtr.Zero) && !(method_26() == IntPtr.Zero))
		{
			Class112 class112_ = new Class112(method_26(), method_2());
			int num = 0;
			while (true)
			{
				if (num < Class171.smethod_361(class112_))
				{
					if (Class171.smethod_318(Class171.smethod_164(class112_)[num]) == intptr_4)
					{
						break;
					}
					num++;
					continue;
				}
				Class53 @class = new Class53();
				Class47 class2 = new Class47(@class, method_19());
				class2.method_1(bool_3: true);
				Class47 class3 = class2;
				Class171.smethod_15(class3);
				if (!Class127.bool_6)
				{
					if (Class127.bool_5)
					{
						Class171.smethod_54(class3, new Class57(method_24()), CallingConvention.StdCall, new object[2]
						{
							intptr_4,
							(IntPtr)(long)ulong_0
						});
					}
					else
					{
						Class171.smethod_54(class3, new Class57(method_24()), CallingConvention.StdCall, new object[3]
						{
							method_26(),
							intptr_4,
							(IntPtr)(long)ulong_0
						});
					}
				}
				else
				{
					Class171.smethod_54(class3, new Class57(method_24()), CallingConvention.FastCall, new object[2]
					{
						intptr_4,
						(IntPtr)(long)ulong_0
					});
				}
				Class171.smethod_222(class3, -1);
				if (Class171.smethod_234(@class, (Class84)this))
				{
					for (int i = 0; i < Class171.smethod_361(class112_); i++)
					{
						Class113 class4 = Class171.smethod_164(class112_)[i];
						if (!(Class171.smethod_318(class4) != intptr_4))
						{
							if (Class171.smethod_417(class4) != 0)
							{
								bool_2 = true;
								return true;
							}
							IntPtr intPtr = Class171.smethod_174((Class82)this, 2048L, Class124.Enum34.flag_6);
							if (intPtr == IntPtr.Zero)
							{
								return false;
							}
							Class171.smethod_114(@class);
							Class171.smethod_15(class3);
							Class171.smethod_54(class3, new Class57(Class171.smethod_221(Class171.smethod_42(method_19())[Class178.smethod_0(8549)], Class178.smethod_0(8562), bool_0: false)), CallingConvention.StdCall, new object[1] { intPtr });
							class3.method_4<IntPtr>();
							Class171.smethod_222(class3, -1);
							IntPtr intPtr2 = method_21<IntPtr>(class3);
							vmethod_3(class4.method_17(), Class171.smethod_73(method_19()), Class124.Enum34.flag_2, out var enum34_);
							bool result = method_13(class4.method_17(), intPtr2.ToInt32());
							vmethod_3(class4.method_17(), Class171.smethod_73(method_19()), enum34_, out enum34_);
							return result;
						}
					}
					return false;
				}
				return false;
			}
			return true;
		}
		return false;
	}
}
internal abstract class Class84 : Class83
{
	protected Class84(GClass2 gclass2_1)
		: base(gclass2_1)
	{
	}

	protected internal T method_21<T>(Class47 class47_0)
	{
		return method_23<T>(class47_0.class53_0, IntPtr.Zero, class47_0.method_2());
	}

	protected internal T method_22<T>(Class47 class47_0, IntPtr intptr_1, bool bool_2 = true)
	{
		return method_23<T>(class47_0.class53_0, intptr_1, class47_0.method_2(), bool_2);
	}

	protected T method_23<T>(Class53 class53_0, IntPtr intptr_1, int int_1, bool bool_2 = true)
	{
		intptr_1 = Class171.smethod_435(intptr_1, class53_0, this);
		IntPtr intPtr = Class171.smethod_316((Class83)this, intptr_1, IntPtr.Zero);
		Class171.smethod_152((Class83)this, intPtr, -1);
		Class171.smethod_108((Class83)this, intPtr);
		T result = ((!Class171.smethod_419(method_19()) || (object)smethod_6(typeof(T).TypeHandle) != smethod_6(typeof(IntPtr).TypeHandle)) ? method_11<T>(intptr_1.smethod_8(int_1)) : ((T)(object)(IntPtr)method_11<int>(intptr_1.smethod_8(int_1))));
		if (bool_2)
		{
			vmethod_6(intptr_1);
		}
		return result;
	}

	static Type smethod_6(RuntimeTypeHandle runtimeTypeHandle_0)
	{
		return Type.GetTypeFromHandle(runtimeTypeHandle_0);
	}
}
internal abstract class Class83 : Class82, IDisposable
{
	[CompilerGenerated]
	private bool bool_1;

	[CompilerGenerated]
	private GClass2 gclass2_0;

	[SpecialName]
	[CompilerGenerated]
	public bool method_17()
	{
		return bool_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_18(bool bool_2)
	{
		bool_1 = bool_2;
	}

	[SpecialName]
	[CompilerGenerated]
	protected internal GClass2 method_19()
	{
		return gclass2_0;
	}

	[SpecialName]
	[CompilerGenerated]
	protected internal void method_20(GClass2 gclass2_1)
	{
		gclass2_0 = gclass2_1;
	}

	protected Class83(GClass2 gclass2_1)
	{
		method_20(gclass2_1);
		method_5(bool_1: false);
	}

	void Dispose()
	{
		Class171.smethod_383((Class82)this);
	}
}
internal abstract class Class82
{
	[CompilerGenerated]
	private int int_0;

	[CompilerGenerated]
	private IntPtr intptr_0;

	[CompilerGenerated]
	private bool bool_0;

	[CompilerGenerated]
	private Interface4 interface4_0;

	[SpecialName]
	[CompilerGenerated]
	public int method_0()
	{
		return int_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_1(int int_1)
	{
		int_0 = int_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public IntPtr method_2()
	{
		return intptr_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_3(IntPtr intptr_1)
	{
		intptr_0 = intptr_1;
	}

	[SpecialName]
	[CompilerGenerated]
	protected bool method_4()
	{
		return bool_0;
	}

	[SpecialName]
	[CompilerGenerated]
	protected void method_5(bool bool_1)
	{
		bool_0 = bool_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public Interface4 method_6()
	{
		return interface4_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_7(Interface4 interface4_1)
	{
		interface4_0 = interface4_1;
	}

	protected Class82()
	{
	}

	protected Class82(int int_1)
	{
		method_1(int_1);
	}

	protected Class82(IntPtr intptr_1)
	{
		method_1(-1);
		method_3(intptr_1);
	}

	protected internal bool method_8(int int_1)
	{
		if (method_0() != int_1 || method_2() == IntPtr.Zero)
		{
			method_1(int_1);
			if (method_2() != IntPtr.Zero)
			{
				Class171.smethod_383(this);
			}
			Class82.________________________________________();
		}
		return method_2() != IntPtr.Zero;
	}

	protected virtual void Class82.________________________________________()
	{
		if (method_6() != null)
		{
			method_3(method_6().imethod_0(method_2(), method_0()));
		}
		else if (method_2() == IntPtr.Zero && method_0() != -1)
		{
			method_3(Class171.OpenProcess(Class124.Enum32.flag_3 | Class124.Enum32.flag_4 | Class124.Enum32.flag_5 | Class124.Enum32.flag_9, bool_0: false, method_0()));
		}
	}

	protected virtual void vmethod_0(IntPtr intptr_1, IntPtr intptr_2, UIntPtr uintptr_0, out UIntPtr uintptr_1)
	{
		if (method_6() != null)
		{
			method_6().imethod_1(method_2(), intptr_1, intptr_2, uintptr_0, out uintptr_1);
			return;
		}
		if (Class171.ReadProcessMemory(method_2(), intptr_1, intptr_2, uintptr_0, out uintptr_1))
		{
			if (!(uintptr_0 != uintptr_1))
			{
				return;
			}
			throw smethod_0(Class178.smethod_0(10167));
		}
		throw smethod_0(Class178.smethod_0(10098));
	}

	protected void method_9(IntPtr intptr_1, IntPtr intptr_2, UIntPtr uintptr_0)
	{
		vmethod_0(intptr_1, intptr_2, uintptr_0, out var _);
	}

	protected internal unsafe T[] method_10<T>(IntPtr intptr_1, int int_1)
	{
		Class82.________________________________________();
		Type type = smethod_1(typeof(T).TypeHandle);
		if ((object)type != smethod_1(typeof(byte).TypeHandle))
		{
			int num = Class127.smethod_1<T>();
			int num2 = num * int_1;
			IntPtr intPtr = smethod_2(num2);
			method_9(intptr_1, intPtr, (UIntPtr)(ulong)num2);
			T[] array = new T[int_1];
			for (int i = 0; i < int_1; i++)
			{
				array[i] = (T)smethod_3(intPtr.smethod_8(i * num), type);
			}
			smethod_4(intPtr);
			return array;
		}
		byte[] array2 = new byte[int_1];
		fixed (byte* ptr = array2)
		{
			method_9(intptr_1, (IntPtr)ptr, (UIntPtr)(ulong)int_1);
		}
		return (T[])(object)array2;
	}

	protected internal T method_11<T>(IntPtr intptr_1)
	{
		return (T)method_12(smethod_1(typeof(T).TypeHandle), intptr_1);
	}

	protected object method_12(Type type_0, IntPtr intptr_1)
	{
		Class82.________________________________________();
		int num = Class171.smethod_227(type_0);
		IntPtr intPtr = smethod_2(num);
		method_9(intptr_1, intPtr, (UIntPtr)(ulong)num);
		object result = smethod_3(intPtr, type_0);
		smethod_4(intPtr);
		return result;
	}

	protected internal bool method_13<T>(IntPtr intptr_1, T gparam_0)
	{
		Class82.________________________________________();
		int num = Class127.smethod_1<T>();
		IntPtr intptr_2 = smethod_2(num);
		smethod_5((object)gparam_0, intptr_2, bool_1: false);
		bool result = vmethod_2(intptr_2, intptr_1, (UIntPtr)(ulong)num);
		smethod_4(intptr_2);
		return result;
	}

	protected virtual bool vmethod_1(IntPtr intptr_1, IntPtr intptr_2, UIntPtr uintptr_0)
	{
		if (method_6() != null)
		{
			return method_6().imethod_2(method_2(), intptr_1, intptr_2, uintptr_0);
		}
		UIntPtr uintptr_;
		return Class171.WriteProcessMemory(method_2(), intptr_2, intptr_1, uintptr_0, out uintptr_);
	}

	protected virtual bool vmethod_2(IntPtr intptr_1, IntPtr intptr_2, UIntPtr uintptr_0)
	{
		bool result;
		if (!(result = vmethod_1(intptr_1, intptr_2, uintptr_0)) && method_4())
		{
			if (!vmethod_3(intptr_2, (long)(ulong)uintptr_0, Class124.Enum34.flag_2, out var enum34_) || !vmethod_1(intptr_1, intptr_2, uintptr_0) || !method_14(intptr_2, (long)(ulong)uintptr_0, enum34_))
			{
				throw smethod_0(Class178.smethod_0(10244));
			}
			result = true;
		}
		return result;
	}

	protected virtual bool vmethod_3(IntPtr intptr_1, long long_0, Class124.Enum34 enum34_0, out Class124.Enum34 enum34_1)
	{
		if (method_6() != null)
		{
			return method_6().imethod_3(method_2(), intptr_1, long_0, enum34_0, out enum34_1);
		}
		return Class171.VirtualProtectEx(method_2(), intptr_1, (UIntPtr)(ulong)long_0, enum34_0, out enum34_1);
	}

	protected bool method_14(IntPtr intptr_1, long long_0, Class124.Enum34 enum34_0)
	{
		Class124.Enum34 enum34_;
		return vmethod_3(intptr_1, long_0, enum34_0, out enum34_);
	}

	protected virtual IntPtr vmethod_4(IntPtr intptr_1, long long_0, Class124.Enum34 enum34_0)
	{
		if (method_6() != null)
		{
			return method_6().imethod_4(method_2(), intptr_1, long_0, enum34_0);
		}
		return Class171.VirtualAllocEx(method_2(), intptr_1, (UIntPtr)(ulong)long_0, Class124.Enum33.flag_0 | Class124.Enum33.flag_1, enum34_0);
	}

	protected internal IntPtr method_15(IntPtr intptr_1, long long_0, Class124.Enum34 enum34_0)
	{
		IntPtr result;
		if ((result = vmethod_4(intptr_1, long_0, enum34_0)) == IntPtr.Zero && intptr_1 != IntPtr.Zero)
		{
			return method_15(IntPtr.Zero, long_0, enum34_0);
		}
		return result;
	}

	protected virtual bool vmethod_5(IntPtr intptr_1, long long_0, Class124.Enum28 enum28_0)
	{
		if (method_6() != null)
		{
			return method_6().imethod_5(method_2(), intptr_1, long_0, enum28_0);
		}
		return Class171.VirtualFreeEx(method_2(), intptr_1, (UIntPtr)(ulong)long_0, enum28_0);
	}

	protected virtual bool vmethod_6(IntPtr intptr_1)
	{
		return Class171.VirtualFreeEx(method_2(), intptr_1, UIntPtr.Zero, Class124.Enum28.const_1);
	}

	protected internal unsafe bool method_16<T>(IntPtr intptr_1, T[] gparam_0)
	{
		Class82.________________________________________();
		int num = gparam_0.Length;
		int num2 = Class127.smethod_1<T>();
		if ((object)smethod_1(typeof(T).TypeHandle) != smethod_1(typeof(byte).TypeHandle))
		{
			int num3 = num2 * num;
			IntPtr intptr_2 = smethod_2(num3);
			for (int i = 0; i < num; i++)
			{
				smethod_5((object)gparam_0[i], intptr_2.smethod_8(i * num2), bool_1: false);
			}
			bool result = vmethod_2(intptr_2, intptr_1, (UIntPtr)(ulong)num3);
			smethod_4(intptr_2);
			return result;
		}
		byte[] array = (byte[])(object)gparam_0;
		if (array.Length != 0)
		{
			fixed (byte* ptr = array)
			{
				return vmethod_2((IntPtr)ptr, intptr_1, (UIntPtr)(ulong)array.Length);
			}
		}
		return true;
	}

	static AccessViolationException smethod_0(string string_0)
	{
		return new AccessViolationException(string_0);
	}

	static Type smethod_1(RuntimeTypeHandle runtimeTypeHandle_0)
	{
		return Type.GetTypeFromHandle(runtimeTypeHandle_0);
	}

	static IntPtr smethod_2(int int_1)
	{
		return Marshal.AllocHGlobal(int_1);
	}

	static object smethod_3(IntPtr intptr_1, Type type_0)
	{
		return Marshal.PtrToStructure(intptr_1, type_0);
	}

	static void smethod_4(IntPtr intptr_1)
	{
		Marshal.FreeHGlobal(intptr_1);
	}

	static void smethod_5(object object_0, IntPtr intptr_1, bool bool_1)
	{
		Marshal.StructureToPtr(object_0, intptr_1, bool_1);
	}
}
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

	bool Stream.CanRead
	{
		get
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

	bool Stream.CanSeek
	{
		get
		{
			return bool_0;
		}
	}

	bool Stream.CanWrite
	{
		get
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

	long Stream.Length
	{
		get
		{
			Class171.smethod_155(this);
			return long_0;
		}
	}

	long Stream.Position
	{
		get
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

	public Stream0(GClass2 gclass2_0, IntPtr intptr_2, Enum15 enum15_1, long long_2 = -1L)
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
			throw smethod_0(Class178.smethod_0(8595), Class178.smethod_0(8692));
		}
		if (long_2 < -1L)
		{
			throw smethod_0(Class178.smethod_0(8705), Class178.smethod_0(8746));
		}
		enum15_0 = enum15_1;
		long_0 = ((long_2 == -1L) ? Class171.smethod_400(this, intptr_3) : long_2);
		intptr_0 = intptr_2;
		intptr_1 = intptr_3;
		bool_0 = true;
	}

	void Stream.Dispose(bool disposing)
	{
		if (intptr_0 != IntPtr.Zero && bool_1)
		{
			Class171.CloseHandle(intptr_0);
			intptr_0 = IntPtr.Zero;
		}
		bool_0 = false;
		base.Dispose(disposing);
	}

	void Stream.Flush()
	{
		Class171.smethod_155(this);
	}

	long Stream.Seek(long offset, SeekOrigin origin)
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
			throw smethod_1(Class178.smethod_0(8755));
		case SeekOrigin.Current:
			if (long_1 + offset >= 0L)
			{
				long_1 += offset;
				break;
			}
			throw smethod_1(Class178.smethod_0(8755));
		case SeekOrigin.End:
			if (long_0 + offset < 0L)
			{
				throw smethod_1(Class178.smethod_0(8755));
			}
			long_1 = long_0 + offset;
			break;
		}
		return long_1;
	}

	void Stream.SetLength(long value)
	{
		Class171.smethod_155(this);
		long_0 = value;
	}

	unsafe int Stream.Read(byte[] buffer, int offset, int count)
	{
		if (buffer == null)
		{
			throw smethod_2(Class178.smethod_0(8860));
		}
		if (offset < 0)
		{
			throw smethod_3(Class178.smethod_0(8869));
		}
		if (count < 0)
		{
			throw smethod_3(Class178.smethod_0(8878));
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
			throw smethod_6(Class178.smethod_0(8960));
		}
		throw smethod_4(Class178.smethod_0(8887));
	}

	unsafe void Stream.Write(byte[] buffer, int offset, int count)
	{
		if (buffer == null)
		{
			throw smethod_2(Class178.smethod_0(8860));
		}
		if (offset >= 0)
		{
			if (count < 0)
			{
				throw smethod_3(Class178.smethod_0(8878));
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
				throw smethod_6(Class178.smethod_0(9005));
			}
			throw smethod_4(Class178.smethod_0(8887));
		}
		throw smethod_3(Class178.smethod_0(8869));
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
internal enum Enum15
{
	const_0,
	const_1,
	const_2
}
internal sealed class Class93 : Class83
{
	[CompilerGenerated]
	internal sealed class Class120
	{
		public GClass1 gclass1_0;

		internal bool method_0(GClass1 gclass1_1)
		{
			if (smethod_0(gclass1_1.method_8(), Class178.smethod_0(8549), StringComparison.OrdinalIgnoreCase))
			{
				return gclass1_1.method_10() == gclass1_0.method_10();
			}
			return false;
		}

		internal bool method_1(GClass1 gclass1_1)
		{
			return gclass1_1.method_0() != gclass1_0.method_0();
		}

		static bool smethod_0(string string_0, string string_1, StringComparison stringComparison_0)
		{
			return string_0.Equals(string_1, stringComparison_0);
		}
	}

	public Class93(GClass2 gclass2_1)
		: base(gclass2_1)
	{
	}

	void Class82.________________________________________()
	{
		if (method_2() == IntPtr.Zero && method_0() != -1)
		{
			method_3(Class171.OpenProcess(Class124.Enum32.flag_2 | Class124.Enum32.flag_3 | Class124.Enum32.flag_4 | Class124.Enum32.flag_5 | Class124.Enum32.flag_9, bool_0: false, method_0()));
		}
	}
}
internal static class Class121
{
	internal struct Struct33
	{
		public uint uint_0;

		public Struct34 struct34_0;

		public uint uint_1;
	}

	internal struct Struct34
	{
		public uint uint_0;

		public int int_0;
	}

	internal enum Enum16
	{
		const_0 = 1,
		const_1,
		const_2,
		const_3,
		const_4,
		const_5,
		const_6,
		const_7,
		const_8,
		const_9,
		const_10,
		const_11,
		const_12,
		const_13,
		const_14,
		const_15,
		const_16,
		const_17,
		const_18,
		const_19,
		const_20,
		const_21,
		const_22,
		const_23,
		const_24,
		const_25,
		const_26,
		const_27,
		const_28
	}

	private enum Enum17
	{
		const_0 = 1,
		const_1,
		const_2
	}
}
internal enum Enum18
{
	const_0,
	const_1
}
internal static class Class122
{
	internal struct Struct35
	{
		public IntPtr intptr_0;

		public int int_0;

		public uint uint_0;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
		public string string_0;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 80)]
		public string string_1;
	}

	[Flags]
	internal enum Enum19 : uint
	{
		flag_0 = 0x100u,
		flag_1 = 0x200u,
		flag_2 = 0x400u,
		flag_3 = 0x800u,
		flag_4 = 0x1000u,
		flag_5 = 0x2000u,
		flag_6 = 0x4000u,
		flag_7 = 0x8000u,
		flag_8 = 0x10000u,
		flag_9 = 0x20000u,
		flag_10 = 0u,
		flag_11 = 1u,
		flag_12 = 2u,
		flag_13 = 4u,
		flag_14 = 8u,
		flag_15 = 0x10u,
		flag_16 = 0x20u,
		flag_17 = 0x40u
	}
}
internal sealed class Class123
{
	[UnmanagedFunctionPointer(CallingConvention.StdCall)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private delegate bool Delegate45(IntPtr intptr_0, uint uint_0, IntPtr intptr_1);

	private readonly Class154 class154_0;

	private byte[] byte_0;

	private Delegate45 delegate45_0;

	private readonly List<Delegate45> list_0 = new List<Delegate45>();

	private readonly List<IntPtr> list_1 = new List<IntPtr>();

	[CompilerGenerated]
	private IntPtr intptr_0;

	private static readonly Class124.Enum34[][][] enum34_0 = new Class124.Enum34[2][][]
	{
		new Class124.Enum34[2][]
		{
			new Class124.Enum34[2]
			{
				Class124.Enum34.flag_4,
				Class124.Enum34.flag_7
			},
			new Class124.Enum34[2]
			{
				Class124.Enum34.flag_5,
				Class124.Enum34.flag_6
			}
		},
		new Class124.Enum34[2][]
		{
			new Class124.Enum34[2]
			{
				Class124.Enum34.flag_0,
				Class124.Enum34.flag_3
			},
			new Class124.Enum34[2]
			{
				Class124.Enum34.flag_1,
				Class124.Enum34.flag_2
			}
		}
	};

	[SpecialName]
	[CompilerGenerated]
	public IntPtr method_0()
	{
		return intptr_0;
	}

	[SpecialName]
	[CompilerGenerated]
	private void method_1(IntPtr intptr_1)
	{
		intptr_0 = intptr_1;
	}

	public Class123(Class154 class154_1, bool bool_0 = true)
	{
		class154_0 = class154_1;
		if (class154_0 == null)
		{
			throw smethod_0(Class178.smethod_0(9050));
		}
		if ((Class171.smethod_19(class154_0) && IntPtr.Size != 4) || (!Class171.smethod_19(class154_0) && IntPtr.Size != 8))
		{
			throw smethod_0(Class178.smethod_0(9143));
		}
		method_3(bool_0);
	}

	public Class123(byte[] byte_1, bool bool_0 = true)
		: this(Class171.smethod_351(byte_1, Enum39.const_0), bool_0)
	{
		class154_0.System.IDisposable.Dispose();
	}

	public IntPtr method_2(string string_0)
	{
		if (class154_0.method_14() != null && !(method_0() == IntPtr.Zero))
		{
			foreach (Class152 item in class154_0.method_14().list_1)
			{
				if (item.method_0() && smethod_1(item.method_4(), string_0))
				{
					return method_0().smethod_9(item.method_6());
				}
			}
			return IntPtr.Zero;
		}
		return IntPtr.Zero;
	}

	private void method_3(bool bool_0)
	{
		method_1(Class171.VirtualAlloc((IntPtr)(long)class154_0.method_6().method_3().imethod_17(), (UIntPtr)class154_0.method_6().method_3().imethod_29(), Class124.Enum33.flag_0 | Class124.Enum33.flag_1, Class124.Enum34.flag_6));
		if (method_0() == IntPtr.Zero)
		{
			method_1(Class171.VirtualAlloc(IntPtr.Zero, (UIntPtr)class154_0.method_6().method_3().imethod_29(), Class124.Enum33.flag_0 | Class124.Enum33.flag_1, Class124.Enum34.flag_6));
		}
		if (bool_0)
		{
			int num = (int)(class154_0.method_4().method_0() + class154_0.method_6().method_3().imethod_31());
			Stream stream = Class171.smethod_259(class154_0, 0L, num);
			try
			{
				byte[] array = new byte[num];
				smethod_2(stream, array, 0, num);
				smethod_3(array, 0, method_0(), array.Length);
			}
			finally
			{
				if (stream != null)
				{
					smethod_4((IDisposable)stream);
				}
			}
		}
		method_8();
		if (class154_0.method_16() != null)
		{
			IntPtr intPtr = method_0().smethod_11((IntPtr)(long)class154_0.method_6().method_3().imethod_17());
			if (intPtr != IntPtr.Zero)
			{
				method_7(intPtr);
			}
		}
		method_5(class154_0.method_10());
		if (class154_0.method_12() != null)
		{
			method_5(class154_0.method_12());
		}
		method_4();
		if (class154_0.method_20() != null)
		{
			foreach (ulong item in class154_0.method_20().list_0)
			{
				long long_ = (long)(item - class154_0.method_6().method_3().imethod_17());
				IntPtr intptr_ = method_0().smethod_9(long_);
				Delegate45 @delegate = (Delegate45)smethod_6(intptr_, smethod_5(typeof(Delegate45).TypeHandle));
				if (@delegate(method_0(), 1u, IntPtr.Zero))
				{
					list_0.Add(@delegate);
					continue;
				}
				throw new Exception(Class178.smethod_0(9232) + intptr_.ToString(Class178.smethod_0(2077)) + Class178.smethod_0(9277));
			}
		}
		if (class154_0.method_6().method_3().imethod_11() != 0)
		{
			IntPtr ptr = method_0().smethod_9(class154_0.method_6().method_3().imethod_11());
			delegate45_0 = (Delegate45)Marshal.GetDelegateForFunctionPointer(ptr, typeof(Delegate45));
			if (!delegate45_0(method_0(), 1u, IntPtr.Zero))
			{
				throw new Exception(Class178.smethod_0(9302));
			}
		}
	}

	private void method_4()
	{
		foreach (GClass5 item in class154_0.method_8())
		{
			IntPtr intPtr = method_0().smethod_9(item.method_4());
			if ((item.method_18() & Enum41.flag_28) != Enum41.flag_28)
			{
				bool flag = ((uint)item.method_18() & 0x80000000u) == 2147483648u;
				bool flag2 = (item.method_18() & Enum41.flag_33) == Enum41.flag_33;
				bool flag3 = (item.method_18() & Enum41.flag_32) == Enum41.flag_32;
				Class124.Enum34 @enum = enum34_0[flag3 ? 1 : 0][flag2 ? 1 : 0][flag ? 1 : 0];
				if ((item.method_18() & Enum41.flag_29) == Enum41.flag_29)
				{
					@enum |= Class124.Enum34.flag_9;
				}
				if (!Class171.VirtualProtect(intPtr, (UIntPtr)item.method_2(), @enum, out Class124.Enum34 _))
				{
					throw smethod_8(smethod_7(Class178.smethod_0(9359), item.method_0(), Class178.smethod_0(9428)));
				}
			}
			else
			{
				Class171.VirtualFree(intPtr, (UIntPtr)item.method_2(), Class124.Enum28.const_0);
			}
		}
	}

	private void method_5(Class148 class148_0)
	{
		if (byte_0 == null)
		{
			byte_0 = method_6();
		}
		IntPtr intPtr = Class124.intptr_0;
		IntPtr intptr_ = IntPtr.Zero;
		if (byte_0 != null)
		{
			string string_ = smethod_9();
			smethod_10(string_, byte_0);
			Class124.Struct49 @struct = default(Class124.Struct49);
			@struct.int_0 = smethod_11(smethod_5(typeof(Class124.Struct49).TypeHandle));
			@struct.string_0 = string_;
			Class124.Struct49 struct49_ = @struct;
			intPtr = Class171.CreateActCtx(ref struct49_);
			Class171.ActivateActCtx(intPtr, out intptr_);
			smethod_12(string_);
		}
		int num = 0;
		while (true)
		{
			if (num < class148_0.list_0.Count)
			{
				Class160 @class = class148_0.list_0[num];
				IntPtr ptr = method_0().smethod_9(@class.method_6());
				string text = @class.method_12();
				IntPtr intPtr2 = Class171.LoadLibrary(text);
				if (!(intPtr2 == IntPtr.Zero))
				{
					list_1.Add(intPtr2);
					foreach (Class164 item in @class.method_8())
					{
						string text2 = (item.method_7() ? ((char)item.method_2()).ToString() : item.method_4());
						IntPtr procAddress = Class171.GetProcAddress(intPtr2, text2);
						if (!(procAddress == IntPtr.Zero) || item.method_7())
						{
							Marshal.WriteIntPtr(ptr, procAddress);
							ptr = ptr.smethod_8(IntPtr.Size);
							continue;
						}
						throw new MissingMethodException(Class178.smethod_0(9531) + text2 + Class178.smethod_0(9572) + text + Class178.smethod_0(9428));
					}
					num++;
					continue;
				}
				throw smethod_13(smethod_7(Class178.smethod_0(9433), text, Class178.smethod_0(9470)));
			}
			if (intPtr != Class124.intptr_0)
			{
				Class171.DeactivateActCtx(0, intptr_);
				Class171.ReleaseActCtx(intPtr);
			}
			break;
		}
	}

	private byte[] method_6()
	{
		if (class154_0.method_23() == null)
		{
			return null;
		}
		foreach (Class138 item in class154_0.method_23().method_0().method_6())
		{
			if (!Class171.smethod_89((Class137)item) || item.method_2() != 24 || item.method_6().Count != 1 || item.method_6()[0].method_4().Count != 1)
			{
				continue;
			}
			Class139 @class = item.method_6()[0].method_4()[0];
			long num = Class171.smethod_134(class154_0, @class.method_4());
			if (num == -1L)
			{
				continue;
			}
			byte[] array = new byte[@class.method_6()];
			Stream stream = Class171.smethod_259(class154_0, num, (int)@class.method_6());
			try
			{
				smethod_2(stream, array, 0, array.Length);
			}
			finally
			{
				if (stream != null)
				{
					smethod_4((IDisposable)stream);
				}
			}
			return array;
		}
		return null;
	}

	private void method_7(IntPtr intptr_1)
	{
		foreach (Class145 item in class154_0.method_16().list_0)
		{
			foreach (Class144 item2 in item.list_0)
			{
				if (item2.method_2() == GEnum0.Dir64 || item2.method_2() == GEnum0.HighLow)
				{
					IntPtr intptr_2 = method_0().smethod_9(item.method_0() + item2.method_0());
					IntPtr intPtr = smethod_14(intptr_2);
					smethod_15(intptr_2, intPtr.smethod_10(intptr_1));
				}
			}
		}
	}

	private void method_8()
	{
		foreach (GClass5 item in class154_0.method_8())
		{
			if (item.method_6() != 0)
			{
				IntPtr intptr_ = Class171.VirtualAlloc(method_0().smethod_9(item.method_4()), (UIntPtr)item.method_6(), Class124.Enum33.flag_0, Class124.Enum34.flag_6);
				Stream stream = Class171.smethod_259(class154_0, (long)item.method_8(), (int)item.method_6());
				try
				{
					byte[] array = new byte[item.method_6()];
					smethod_2(stream, array, 0, array.Length);
					smethod_3(array, 0, intptr_, array.Length);
				}
				finally
				{
					if (stream != null)
					{
						smethod_4((IDisposable)stream);
					}
				}
			}
			else
			{
				IntPtr intPtr = Class171.VirtualAlloc(method_0().smethod_9(item.method_4()), (UIntPtr)item.method_2(), Class124.Enum33.flag_0, Class124.Enum34.flag_6);
				long long_ = item.method_2();
				Class171.smethod_356(long_, intPtr, (byte)0);
			}
		}
	}

	static BadImageFormatException smethod_0(string string_0)
	{
		return new BadImageFormatException(string_0);
	}

	static bool smethod_1(string string_0, string string_1)
	{
		return string_0 == string_1;
	}

	static int smethod_2(Stream stream_0, byte[] byte_1, int int_0, int int_1)
	{
		return stream_0.Read(byte_1, int_0, int_1);
	}

	static void smethod_3(byte[] byte_1, int int_0, IntPtr intptr_1, int int_1)
	{
		Marshal.Copy(byte_1, int_0, intptr_1, int_1);
	}

	static void smethod_4(IDisposable idisposable_0)
	{
		idisposable_0.Dispose();
	}

	static Type smethod_5(RuntimeTypeHandle runtimeTypeHandle_0)
	{
		return Type.GetTypeFromHandle(runtimeTypeHandle_0);
	}

	static Delegate smethod_6(IntPtr intptr_1, Type type_0)
	{
		return Marshal.GetDelegateForFunctionPointer(intptr_1, type_0);
	}

	static string smethod_7(string string_0, string string_1, string string_2)
	{
		return string_0 + string_1 + string_2;
	}

	static AccessViolationException smethod_8(string string_0)
	{
		return new AccessViolationException(string_0);
	}

	static string smethod_9()
	{
		return Path.GetTempFileName();
	}

	static void smethod_10(string string_0, byte[] byte_1)
	{
		File.WriteAllBytes(string_0, byte_1);
	}

	static int smethod_11(Type type_0)
	{
		return Marshal.SizeOf(type_0);
	}

	static void smethod_12(string string_0)
	{
		File.Delete(string_0);
	}

	static DllNotFoundException smethod_13(string string_0)
	{
		return new DllNotFoundException(string_0);
	}

	static IntPtr smethod_14(IntPtr intptr_1)
	{
		return Marshal.ReadIntPtr(intptr_1);
	}

	static void smethod_15(IntPtr intptr_1, IntPtr intptr_2)
	{
		Marshal.WriteIntPtr(intptr_1, intptr_2);
	}
}
internal static class Class124
{
	[Flags]
	public enum Enum20 : uint
	{
		flag_0 = 0u,
		flag_1 = 1u,
		flag_2 = 2u,
		flag_3 = 8u
	}

	public delegate bool Delegate46(IntPtr intptr_0, IntPtr intptr_1);

	public struct Struct36
	{
		public int int_0;

		public int int_1;

		public int int_2;

		public int int_3;

		public Struct36(int int_4, int int_5, int int_6, int int_7)
		{
			int_0 = int_4;
			int_1 = int_5;
			int_2 = int_6;
			int_3 = int_7;
		}

		public Struct36(Rectangle rectangle_0)
			: this(rectangle_0.Left, rectangle_0.Top, rectangle_0.Right, rectangle_0.Bottom)
		{
		}

		[SpecialName]
		public int method_0()
		{
			return int_3 - int_1;
		}

		[SpecialName]
		public int method_1()
		{
			return int_2 - int_0;
		}

		[SpecialName]
		public static Rectangle smethod_0(Struct36 struct36_0)
		{
			return new Rectangle(struct36_0.int_0, struct36_0.int_1, struct36_0.method_1(), struct36_0.method_0());
		}

		public bool method_2(Struct36 struct36_0)
		{
			if (struct36_0.int_0 == int_0 && struct36_0.int_1 == int_1 && struct36_0.int_2 == int_2)
			{
				return struct36_0.int_3 == int_3;
			}
			return false;
		}

		bool ValueType.Equals(object obj)
		{
			if (obj is Struct36)
			{
				return method_2((Struct36)obj);
			}
			if (obj is Rectangle)
			{
				return method_2(new Struct36((Rectangle)obj));
			}
			return false;
		}

		int ValueType.GetHashCode()
		{
			return smethod_0(this).GetHashCode();
		}

		string ValueType.ToString()
		{
			return smethod_2((IFormatProvider)smethod_1(), Class178.smethod_0(31210), new object[4] { int_0, int_1, int_2, int_3 });
		}

		static CultureInfo smethod_1()
		{
			return CultureInfo.CurrentCulture;
		}

		static string smethod_2(IFormatProvider iformatProvider_0, string string_0, object[] object_0)
		{
			return string.Format(iformatProvider_0, string_0, object_0);
		}
	}

	public struct Struct37
	{
		public int int_0;

		public int int_1;

		public int int_2;

		public int int_3;

		public int int_4;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
		public string string_0;

		public ushort ushort_0;

		public ushort ushort_1;

		public ushort ushort_2;

		public byte byte_0;

		public byte byte_1;
	}

	public struct Struct38
	{
		public uint uint_0;

		public uint uint_1;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)]
		private long[] long_0;

		public long long_1;

		public long long_2;

		public long long_3;

		public Struct42 struct42_0;

		public uint uint_2;

		public IntPtr intptr_0;

		public IntPtr intptr_1;

		public uint uint_3;

		public uint uint_4;

		public IntPtr intptr_2;

		public Struct41 struct41_0;

		public IntPtr intptr_3;

		public Struct40 struct40_0;
	}

	public struct Struct39
	{
		public long long_0;

		public long long_1;

		public long long_2;

		public uint uint_0;

		public IntPtr intptr_0;

		public Struct47 struct47_0;

		public uint uint_1;

		public int int_0;

		public uint uint_2;

		public uint uint_3;

		public Enum23 enum23_0;
	}

	public struct Struct40
	{
		public ulong ulong_0;

		public ulong ulong_1;

		public ulong ulong_2;

		public ulong ulong_3;

		public ulong ulong_4;

		public ulong ulong_5;
	}

	public struct Struct41
	{
		public IntPtr intptr_0;

		public IntPtr intptr_1;

		public uint uint_0;

		public IntPtr intptr_2;

		public IntPtr intptr_3;

		public IntPtr intptr_4;

		public IntPtr intptr_5;

		public IntPtr intptr_6;

		public IntPtr intptr_7;

		public IntPtr intptr_8;

		public IntPtr intptr_9;
	}

	public struct Struct42
	{
		public ushort ushort_0;

		public ushort ushort_1;

		public IntPtr intptr_0;

		string ValueType.ToString()
		{
			return smethod_0(intptr_0, ushort_0 / 2);
		}

		static string smethod_0(IntPtr intptr_1, int int_0)
		{
			return Marshal.PtrToStringUni(intptr_1, int_0);
		}
	}

	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	public struct Struct43
	{
		public uint uint_0;

		public uint uint_1;

		public uint uint_2;

		public uint uint_3;

		public uint uint_4;

		public uint uint_5;

		public uint uint_6;
	}

	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	public struct Struct44
	{
		public IntPtr intptr_0;

		public IntPtr intptr_1;

		public IntPtr intptr_2;

		public IntPtr intptr_3;

		public UIntPtr uintptr_0;

		public IntPtr intptr_4;
	}

	public struct Struct45
	{
		public IntPtr intptr_0;

		public uint uint_0;

		public IntPtr intptr_1;
	}

	public struct Struct46
	{
		public IntPtr intptr_0;

		public IntPtr intptr_1;

		public Enum34 enum34_0;

		public IntPtr intptr_2;

		public Enum29 enum29_0;

		public Enum34 enum34_1;

		public Enum30 enum30_0;
	}

	public struct Struct47
	{
		public IntPtr intptr_0;

		public IntPtr intptr_1;
	}

	public struct Struct48
	{
		public uint uint_0;

		public IntPtr intptr_0;

		public Struct47 struct47_0;

		public IntPtr intptr_1;

		public uint uint_1;

		public uint uint_2;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 4)]
	public struct Struct49
	{
		public int int_0;

		public uint uint_0;

		public string string_0;

		public ushort ushort_0;

		public short short_0;

		public string string_1;

		public string string_2;

		public string string_3;

		public IntPtr intptr_0;
	}

	public struct Struct50
	{
		public int int_0;

		public uint uint_0;

		public uint uint_1;

		public ushort ushort_0;

		public short short_0;

		public uint uint_2;

		public uint uint_3;

		public uint uint_4;

		public uint uint_5;
	}

	public struct Struct51
	{
		public int int_0;

		public uint uint_0;

		public IntPtr intptr_0;

		public ushort ushort_0;

		public short short_0;

		public IntPtr intptr_1;

		public IntPtr intptr_2;

		public IntPtr intptr_3;

		public IntPtr intptr_4;
	}

	public struct Struct52
	{
		public uint uint_0;

		public uint uint_1;

		public uint uint_2;

		public uint uint_3;

		public uint uint_4;

		public uint uint_5;

		public uint uint_6;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 80)]
		public byte[] byte_0;

		public uint uint_7;
	}

	public struct Struct53
	{
		public Enum21 enum21_0;

		public uint uint_0;

		public uint uint_1;

		public uint uint_2;

		public uint uint_3;

		public uint uint_4;

		public uint uint_5;

		public Struct52 struct52_0;

		public uint uint_6;

		public uint uint_7;

		public uint uint_8;

		public uint uint_9;

		public uint uint_10;

		public uint uint_11;

		public uint uint_12;

		public uint uint_13;

		public uint uint_14;

		public uint uint_15;

		public uint uint_16;

		public uint uint_17;

		public uint uint_18;

		public uint uint_19;

		public uint uint_20;

		public uint uint_21;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 512)]
		public byte[] byte_0;
	}

	public struct Struct54
	{
		public ulong ulong_0;

		public ulong ulong_1;

		public ulong ulong_2;

		public ulong ulong_3;

		public ulong ulong_4;

		public ulong ulong_5;

		public Enum22 enum22_0;

		public uint uint_0;

		public ushort ushort_0;

		public ushort ushort_1;

		public ushort ushort_2;

		public ushort ushort_3;

		public ushort ushort_4;

		public ushort ushort_5;

		public uint uint_1;

		public ulong ulong_6;

		public ulong ulong_7;

		public ulong ulong_8;

		public ulong ulong_9;

		public ulong ulong_10;

		public ulong ulong_11;

		public ulong ulong_12;

		public ulong ulong_13;

		public ulong ulong_14;

		public ulong ulong_15;

		public ulong ulong_16;

		public ulong ulong_17;

		public ulong ulong_18;

		public ulong ulong_19;

		public ulong ulong_20;

		public ulong ulong_21;

		public ulong ulong_22;

		public ulong ulong_23;

		public ulong ulong_24;

		public ulong ulong_25;

		public ulong ulong_26;

		public ulong ulong_27;

		public ulong ulong_28;

		public Struct57 struct57_0;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 26)]
		public Struct55[] struct55_0;

		public ulong ulong_29;

		public ulong ulong_30;

		public ulong ulong_31;

		public ulong ulong_32;

		public ulong ulong_33;

		public ulong ulong_34;
	}

	public struct Struct55
	{
		public ulong ulong_0;

		public long long_0;
	}

	public struct Struct56
	{
		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 2)]
		public Struct55[] struct55_0;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)]
		public Struct55[] struct55_1;

		public Struct55 struct55_2;

		public Struct55 struct55_3;

		public Struct55 struct55_4;

		public Struct55 struct55_5;

		public Struct55 struct55_6;

		public Struct55 struct55_7;

		public Struct55 struct55_8;

		public Struct55 struct55_9;

		public Struct55 struct55_10;

		public Struct55 struct55_11;

		public Struct55 struct55_12;

		public Struct55 struct55_13;

		public Struct55 struct55_14;

		public Struct55 struct55_15;

		public Struct55 struct55_16;

		public Struct55 struct55_17;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 96)]
		private byte[] byte_0;
	}

	[StructLayout(LayoutKind.Explicit)]
	public struct Struct57
	{
		[FieldOffset(0)]
		public Struct56 struct56_0;
	}

	[Flags]
	public enum Enum21 : uint
	{
		flag_0 = 0x10000u,
		flag_1 = 0x10000u,
		flag_2 = 0x10001u,
		flag_3 = 0x10002u,
		flag_4 = 0x10004u,
		flag_5 = 0x10008u,
		flag_6 = 0x10010u,
		flag_7 = 0x10020u,
		flag_8 = 0x10007u,
		flag_9 = 0x1003Fu,
		flag_10 = 0x10040u
	}

	[Flags]
	public enum Enum22 : uint
	{
		flag_0 = 0x100000u,
		flag_1 = 0x100001u,
		flag_2 = 0x100002u,
		flag_3 = 0x100004u,
		flag_4 = 0x100008u,
		flag_5 = 0x100010u,
		flag_6 = 0x100007u,
		flag_7 = 0x10001Fu,
		flag_8 = 0x100020u
	}

	public enum Enum23 : uint
	{
		const_0,
		const_1,
		const_2,
		const_3,
		const_4,
		const_5,
		const_6,
		const_7,
		const_8,
		const_9,
		const_10,
		const_11,
		const_12,
		const_13,
		const_14,
		const_15,
		const_16,
		const_17,
		const_18,
		const_19,
		const_20,
		const_21,
		const_22,
		const_23,
		const_24,
		const_25,
		const_26,
		const_27,
		const_28,
		const_29,
		const_30,
		const_31,
		const_32,
		const_33,
		const_34,
		const_35,
		const_36,
		const_37
	}

	public enum Enum24
	{
		const_0,
		const_1,
		const_2,
		const_3,
		const_4,
		const_5,
		const_6,
		const_7,
		const_8,
		const_9,
		const_10,
		const_11,
		const_12,
		const_13,
		const_14,
		const_15,
		const_16,
		const_17,
		const_18,
		const_19,
		const_20,
		const_21,
		const_22,
		const_23,
		const_24,
		const_25,
		const_26,
		const_27,
		const_28,
		const_29,
		const_30,
		const_31,
		const_32,
		const_33,
		const_34,
		const_35,
		const_36,
		const_37,
		const_38,
		const_39,
		const_40,
		const_41,
		const_42,
		const_43,
		const_44,
		const_45,
		const_46,
		const_47,
		const_48,
		const_49,
		const_50,
		const_51,
		const_52,
		const_53,
		const_54,
		const_55,
		const_56,
		const_57,
		const_58,
		const_59,
		const_60,
		const_61,
		const_62,
		const_63,
		const_64,
		const_65,
		const_66,
		const_67,
		const_68,
		const_69,
		const_70,
		const_71,
		const_72,
		const_73,
		const_74,
		const_75,
		const_76,
		const_77,
		const_78,
		const_79,
		const_80,
		const_81,
		const_82
	}

	public enum Enum25
	{
		const_0,
		const_1,
		const_2,
		const_3,
		const_4,
		const_5,
		const_6,
		const_7,
		const_8,
		const_9,
		const_10,
		const_11,
		const_12,
		const_13,
		const_14,
		const_15,
		const_16,
		const_17
	}

	public enum Enum26
	{
		const_0 = 23,
		const_1 = 9,
		const_2 = 21,
		const_3 = 5,
		const_4 = 0,
		const_5 = 7,
		const_6 = 12,
		const_7 = 17,
		const_8 = 8,
		const_9 = 20,
		const_10 = 27,
		const_11 = 2,
		const_12 = 13,
		const_13 = 10,
		const_14 = 11,
		const_15 = 14,
		const_16 = 22,
		const_17 = 18,
		const_18 = 1,
		const_19 = 6,
		const_20 = 4,
		const_21 = 16,
		const_22 = 3,
		const_23 = 15,
		const_24 = 26,
		const_25 = 19
	}

	[Flags]
	public enum Enum27 : uint
	{
		flag_0 = 1u,
		flag_1 = 2u,
		flag_2 = 4u,
		flag_3 = 8u,
		flag_4 = 0x10u,
		flag_5 = 0xFu,
		flag_6 = 0x80000000u,
		flag_7 = 0x40000000u
	}

	public enum Enum28 : uint
	{
		const_0 = 0x4000u,
		const_1 = 0x8000u
	}

	public enum Enum29 : uint
	{
		const_0 = 4096u,
		const_1 = 65536u,
		const_2 = 8192u
	}

	public enum Enum30 : uint
	{
		const_0 = 16777216u,
		const_1 = 262144u,
		const_2 = 131072u
	}

	[Flags]
	public enum Enum31 : uint
	{
		flag_0 = 1u,
		flag_1 = 2u,
		flag_2 = 8u,
		flag_3 = 0x10u,
		flag_4 = 0x20u,
		flag_5 = 0x40u,
		flag_6 = 0x80u,
		flag_7 = 0x100u,
		flag_8 = 0x200u,
		flag_9 = 0x800u,
		flag_10 = 0x100000u
	}

	[Flags]
	public enum Enum32 : uint
	{
		flag_0 = 0x1F0FFFu,
		flag_1 = 1u,
		flag_2 = 2u,
		flag_3 = 8u,
		flag_4 = 0x10u,
		flag_5 = 0x20u,
		flag_6 = 0x40u,
		flag_7 = 0x100u,
		flag_8 = 0x200u,
		flag_9 = 0x400u,
		flag_10 = 0x1000u,
		flag_11 = 0x100000u
	}

	[Flags]
	public enum Enum33 : uint
	{
		flag_0 = 0x1000u,
		flag_1 = 0x2000u,
		flag_2 = 0x80000u,
		flag_3 = 0x20000000u,
		flag_4 = 0x400000u,
		flag_5 = 0x100000u,
		flag_6 = 0x200000u
	}

	[Flags]
	public enum Enum34 : uint
	{
		flag_0 = 0x10u,
		flag_1 = 0x20u,
		flag_2 = 0x40u,
		flag_3 = 0x80u,
		flag_4 = 1u,
		flag_5 = 2u,
		flag_6 = 4u,
		flag_7 = 8u,
		flag_8 = 0x100u,
		flag_9 = 0x200u,
		flag_10 = 0x400u
	}

	public static readonly IntPtr intptr_0 = (IntPtr)(-1);

	public static readonly int int_0 = smethod_1(smethod_0(typeof(Struct46).TypeHandle));

	[DllImport("kernel32.dll")]
	[SuppressUnmanagedCodeSecurity]
	public static extern int VirtualQueryEx(IntPtr intptr_1, IntPtr intptr_2, out Struct46 struct46_0, uint uint_0);

	static Type smethod_0(RuntimeTypeHandle runtimeTypeHandle_0)
	{
		return Type.GetTypeFromHandle(runtimeTypeHandle_0);
	}

	static int smethod_1(Type type_0)
	{
		return Marshal.SizeOf(type_0);
	}
}
internal static class Class125
{
}
internal sealed class Class126<T> : Random where T : RandomNumberGenerator, new()
{
	private RandomNumberGenerator randomNumberGenerator_0;

	public Class126()
	{
		randomNumberGenerator_0 = new T();
	}

	int Random.Next()
	{
		byte[] array = new byte[4];
		Class126<T>._________________________________________(randomNumberGenerator_0, array);
		return Class126<T>._________________________________________(array, 0) & 0x7FFFFFFF;
	}

	void Random.NextBytes(byte[] buffer)
	{
		Class126<T>._________________________________________(randomNumberGenerator_0, buffer);
	}

	int Random.Next(int minValue, int maxValue)
	{
		if (maxValue < minValue)
		{
			throw Class126<T>._________________________________________(Class178.smethod_0(9605));
		}
		return minValue + Class126<T>._________________________________________((Random)this, maxValue - minValue);
	}

	int Random.Next(int maxValue)
	{
		return Class126<T>._________________________________________((Random)this) % maxValue;
	}
}
internal static class Class127
{
	internal delegate void Delegate47(IntPtr intptr_0, IntPtr intptr_1, uint uint_0);

	private static class Class128<T>
	{
		public static readonly int int_0 = Class171.smethod_18(Class128<T>._________________________________________(typeof(T).TypeHandle));
	}

	public static readonly bool bool_0;

	internal static Dictionary<Type, int> dictionary_0;

	public static readonly Random random_0;

	public static readonly Random random_1;

	public static readonly bool bool_1;

	public static readonly bool bool_2;

	public static readonly bool bool_3;

	public static readonly bool bool_4;

	public static readonly bool bool_5;

	public static readonly bool bool_6;

	public static readonly bool bool_7;

	public static readonly bool bool_8;

	public static readonly bool bool_9;

	public static readonly bool bool_10;

	public static readonly bool bool_11;

	public static readonly string string_0;

	public static readonly string string_1;

	public static readonly string string_2;

	public static readonly string string_3;

	private static Delegate47 delegate47_0;

	private static Delegate47 delegate47_1;

	private static Delegate47 delegate47_2;

	private static Delegate47 delegate47_3;

	static Class127()
	{
		bool_0 = IntPtr.Size == 8;
		dictionary_0 = new Dictionary<Type, int>();
		random_0 = smethod_5();
		random_1 = new Class126<RNGCryptoServiceProvider>();
		bool_1 = Class171.smethod_290(0, (ushort)0, 6, -1);
		bool_2 = Class171.smethod_290(1, (ushort)0, 6, -1);
		bool_3 = Class171.smethod_290(1, (ushort)2, 5, -1);
		bool_4 = Class171.smethod_290(1, (ushort)3, 5, -1);
		bool_5 = Class171.smethod_290(2, (ushort)0, 6, -1);
		bool_6 = Class171.smethod_290(3, (ushort)0, 6, -1);
		bool_7 = Class171.smethod_290(0, (ushort)0, 10, -1);
		bool_8 = Class171.smethod_290(0, (ushort)0, 10, 14393);
		bool_9 = Class171.smethod_290(0, (ushort)0, 10, 15063);
		bool_10 = Class171.smethod_290(0, (ushort)0, 10, 16299);
		bool_11 = Class171.smethod_290(1, (ushort)0, 10, -1);
		string_0 = Class171.smethod_263();
		string_1 = smethod_6(string_0, Class178.smethod_0(9674));
		string_2 = smethod_6(string_0, Class178.smethod_0(9687));
		string_3 = smethod_6(string_0, Class178.smethod_0(9700));
		delegate47_0 = Class171.smethod_271(-1);
		delegate47_1 = Class171.smethod_271(1);
		delegate47_2 = Class171.smethod_271(2);
		delegate47_3 = Class171.smethod_271(4);
	}

	public static string smethod_0(string string_4)
	{
		StringBuilder stringBuilder = smethod_7(255);
		int num = 65;
		string text;
		while (true)
		{
			if (num <= 90)
			{
				if (Class171.QueryDosDevice((char)num + Class178.smethod_0(9709), stringBuilder, stringBuilder.Capacity) != 0)
				{
					text = stringBuilder.ToString();
					if (string_4.StartsWith(text, StringComparison.OrdinalIgnoreCase))
					{
						break;
					}
				}
				num++;
				continue;
			}
			return string.Empty;
		}
		return (char)num + Class178.smethod_0(9709) + string_4.Substring(text.Length, string_4.Length - text.Length);
	}

	public static int smethod_1<T>()
	{
		return Class128<T>.int_0;
	}

	public static T smethod_2<T>(this T[] gparam_0)
	{
		return gparam_0[smethod_8(random_0, gparam_0.Length)];
	}

	public static int smethod_3<T>(this T[] gparam_0)
	{
		return smethod_8(random_0, gparam_0.Length);
	}

	public static void smethod_4<T>(this IList<T> ilist_0)
	{
		int num = ilist_0.Count;
		while (num > 1)
		{
			num--;
			int index = smethod_8(random_0, num + 1);
			T value = ilist_0[index];
			ilist_0[index] = ilist_0[num];
			ilist_0[num] = value;
		}
	}

	static Random smethod_5()
	{
		return new Random();
	}

	static string smethod_6(string string_4, string string_5)
	{
		return Path.Combine(string_4, string_5);
	}

	static StringBuilder smethod_7(int int_0)
	{
		return new StringBuilder(int_0);
	}

	static int smethod_8(Random random_2, int int_0)
	{
		return random_2.Next(int_0);
	}
}
internal sealed class Class94 : Class82, IDisposable
{
	[CompilerGenerated]
	private GClass2 gclass2_0;

	[SpecialName]
	[CompilerGenerated]
	public GClass2 method_17()
	{
		return gclass2_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_18(GClass2 gclass2_1)
	{
		gclass2_0 = gclass2_1;
	}

	public Class94(GClass2 gclass2_1)
	{
		method_18(gclass2_1);
	}

	void Class82.________________________________________()
	{
		if (method_2() == IntPtr.Zero && method_0() != -1)
		{
			method_3(Class171.OpenProcess(Class124.Enum32.flag_3 | Class124.Enum32.flag_4 | Class124.Enum32.flag_5 | Class124.Enum32.flag_9, bool_0: false, method_0()));
		}
	}

	public void method_19(IntPtr intptr_1)
	{
		if (!method_8(method_17().method_0()))
		{
			throw smethod_6(Class178.smethod_0(9714));
		}
		if (Class124.VirtualQueryEx(method_2(), intptr_1, out var struct46_, (uint)Class124.int_0) == 0)
		{
			throw smethod_7(Class178.smethod_0(9791));
		}
		if (vmethod_3(intptr_1, struct46_.intptr_2.ToInt64(), Class124.Enum34.flag_6, out var enum34_))
		{
			byte[] array = new byte[struct46_.intptr_2.ToInt64()];
			Class127.random_0.NextBytes(array);
			if (method_16(intptr_1, array))
			{
				if (!method_14(intptr_1, struct46_.intptr_2.ToInt64(), enum34_))
				{
					throw new AccessViolationException(Class178.smethod_0(9998));
				}
				return;
			}
			throw new AccessViolationException(Class178.smethod_0(9949));
		}
		throw new AccessViolationException(Class178.smethod_0(9876));
	}

	void Dispose()
	{
		Class171.smethod_383((Class82)this);
	}

	static UnauthorizedAccessException smethod_6(string string_0)
	{
		return new UnauthorizedAccessException(string_0);
	}

	static AccessViolationException smethod_7(string string_0)
	{
		return new AccessViolationException(string_0);
	}
}
internal sealed class Class129
{
	[CompilerGenerated]
	internal sealed class Class130
	{
		public IntPtr intptr_0;

		internal bool method_0(GClass1 gclass1_0)
		{
			return gclass1_0.method_0() == intptr_0;
		}
	}

	[CompilerGenerated]
	private GClass2 gclass2_0;

	[SpecialName]
	[CompilerGenerated]
	public GClass2 method_0()
	{
		return gclass2_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_1(GClass2 gclass2_1)
	{
		gclass2_0 = gclass2_1;
	}

	public Class129(GClass2 gclass2_1)
	{
		method_1(gclass2_1);
	}
}
internal sealed class Class131
{
	[CompilerGenerated]
	private bool bool_0;

	[CompilerGenerated]
	private bool bool_1;

	[CompilerGenerated]
	private bool bool_2;

	[CompilerGenerated]
	private bool bool_3;

	[CompilerGenerated]
	private bool bool_4;

	[CompilerGenerated]
	private bool bool_5;

	[CompilerGenerated]
	private bool bool_6;

	[CompilerGenerated]
	private bool bool_7;

	[CompilerGenerated]
	private bool bool_8;

	[CompilerGenerated]
	private bool bool_9;

	[CompilerGenerated]
	private bool bool_10;

	[CompilerGenerated]
	private bool bool_11;

	[CompilerGenerated]
	private bool bool_12;

	[CompilerGenerated]
	private bool bool_13;

	[SpecialName]
	[CompilerGenerated]
	public bool method_0()
	{
		return bool_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_1(bool bool_14)
	{
		bool_0 = bool_14;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool method_2()
	{
		return bool_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_3(bool bool_14)
	{
		bool_1 = bool_14;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool method_4()
	{
		return bool_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_5(bool bool_14)
	{
		bool_2 = bool_14;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool method_6()
	{
		return bool_3;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_7(bool bool_14)
	{
		bool_3 = bool_14;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool method_8()
	{
		return bool_4;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_9(bool bool_14)
	{
		bool_4 = bool_14;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool method_10()
	{
		return bool_5;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_11(bool bool_14)
	{
		bool_5 = bool_14;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool method_12()
	{
		return bool_6;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_13(bool bool_14)
	{
		bool_6 = bool_14;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool method_14()
	{
		return bool_7;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_15(bool bool_14)
	{
		bool_7 = bool_14;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool method_16()
	{
		return bool_8;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_17(bool bool_14)
	{
		bool_8 = bool_14;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool method_18()
	{
		return bool_9;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_19(bool bool_14)
	{
		bool_9 = bool_14;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool method_20()
	{
		return bool_10;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_21(bool bool_14)
	{
		bool_10 = bool_14;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool method_22()
	{
		return bool_11;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool method_23()
	{
		return bool_12;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_24(bool bool_14)
	{
		bool_12 = bool_14;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool method_25()
	{
		return bool_13;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_26(bool bool_14)
	{
		bool_13 = bool_14;
	}
}
public sealed class GClass4 : IDisposable
{
	internal delegate T Delegate48<out T>();

	internal sealed class Class132
	{
		[CompilerGenerated]
		private uint uint_0;

		[CompilerGenerated]
		private uint uint_1;

		[CompilerGenerated]
		private GClass5 gclass5_0;

		[CompilerGenerated]
		private GClass5 gclass5_1;

		[SpecialName]
		[CompilerGenerated]
		public uint method_0()
		{
			return uint_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1(uint uint_2)
		{
			uint_0 = uint_2;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_2(uint uint_2)
		{
			uint_1 = uint_2;
		}

		[SpecialName]
		[CompilerGenerated]
		public GClass5 method_3()
		{
			return gclass5_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_4(GClass5 gclass5_2)
		{
			gclass5_0 = gclass5_2;
		}

		[SpecialName]
		[CompilerGenerated]
		public GClass5 method_5()
		{
			return gclass5_1;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_6(GClass5 gclass5_2)
		{
			gclass5_1 = gclass5_2;
		}

		public Class132(GClass5 gclass5_2, uint uint_2, uint uint_3)
		{
			method_6(gclass5_2);
			method_2(uint_2);
			method_1(uint_3);
			GClass5 gClass = new GClass5();
			gClass.method_19(gclass5_2.method_18());
			gClass.method_1(gclass5_2.method_0());
			gClass.method_17(gclass5_2.method_16());
			gClass.method_15(gclass5_2.method_14());
			gClass.method_13(gclass5_2.method_12());
			gClass.method_9(gclass5_2.method_8());
			gClass.method_11(gclass5_2.method_10());
			gClass.method_7(gclass5_2.method_6());
			gClass.method_5(gclass5_2.method_4() + uint_2);
			gClass.method_3(gclass5_2.method_2());
			method_4(gClass);
			if (method_3().method_2() != 0 && method_3().method_6() != 0)
			{
				GClass5 gClass2 = method_3();
				gClass2.method_3(gClass2.method_2() + uint_3);
			}
			if (method_3().method_6() != 0)
			{
				GClass5 gClass3 = method_3();
				gClass3.method_7(gClass3.method_6() + uint_3);
			}
		}
	}

	[CompilerGenerated]
	private sealed class Class133
	{
		public string string_0;

		internal bool method_0(GClass5 gclass5_0)
		{
			return smethod_0(gclass5_0.method_0(), string_0);
		}

		static bool smethod_0(string string_1, string string_2)
		{
			return string_1 == string_2;
		}
	}

	[CompilerGenerated]
	private sealed class Class134
	{
		public string string_0;

		internal bool method_0(GClass5 gclass5_0)
		{
			return smethod_0(gclass5_0.method_0(), string_0);
		}

		static bool smethod_0(string string_1, string string_2)
		{
			return string_1 == string_2;
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class Class135
	{
		public static readonly Class135 CacheSlot__whole_module_9 = new Class135();

		public static Converter<ulong, uint> Delegate__whole_module_9_36_0;

		public static Func<Class132, GClass5> Delegate__whole_module_9_53_0;

		internal uint method_0(ulong ulong_0)
		{
			return (uint)ulong_0;
		}

		internal GClass5 method_1(Class132 class132_0)
		{
			return class132_0.method_3();
		}
	}

	internal readonly Class154 class154_0;

	internal readonly Random random_0 = smethod_1();

	internal readonly BinaryWriter binaryWriter_0;

	internal readonly Class131 class131_0;

	public GClass4(Class154 class154_1, Class131 class131_1)
	{
		MemoryStream memoryStream = smethod_2();
		smethod_3(class154_1.method_28(), 0L);
		class154_1.method_28().smethod_6(memoryStream);
		smethod_3((Stream)memoryStream, 0L);
		class154_0 = Class6.smethod_4(memoryStream, bool_0: true);
		binaryWriter_0 = smethod_4(class154_0.method_28());
		class131_0 = class131_1;
	}

	internal void method_0()
	{
		foreach (GClass5 item in class154_0.method_8())
		{
			item.method_19(item.method_18() & ~(Enum41.flag_1 | Enum41.flag_2 | Enum41.flag_3));
		}
	}

	internal void method_1()
	{
		Class171.smethod_107(this);
		foreach (GClass5 item in class154_0.method_8())
		{
			string string_ = Class171.smethod_268(this);
			string string_0 = Class171.smethod_268(this);
			while (class154_0.method_8().FindIndex((GClass5 gclass5_0) => Class133.smethod_0(gclass5_0.method_0(), string_0)) != -1)
			{
				string_0 = Class171.smethod_268(this);
			}
			item.method_1(string_);
		}
	}

	internal void method_2()
	{
		uint num = 0u;
		foreach (GClass5 item in class154_0.method_8())
		{
			if (item.method_8() == 0)
			{
				continue;
			}
			if (num == 0)
			{
				Stream stream = Class171.smethod_259(class154_0, (long)item.method_8(), (int)(smethod_5(class154_0.method_28()) - item.method_8()));
				byte[] byte_;
				try
				{
					BinaryReader binaryReader = smethod_6(stream);
					try
					{
						byte_ = smethod_7(binaryReader, (int)smethod_5(stream));
					}
					finally
					{
						if (binaryReader != null)
						{
							smethod_8((IDisposable)binaryReader);
						}
					}
				}
				finally
				{
					if (stream != null)
					{
						smethod_8((IDisposable)stream);
					}
				}
				num = random_0.smethod_1(5u, 40u) * class154_0.method_6().method_3().imethod_19();
				Class171.smethod_429(this, (long)item.method_8(), (long)num);
				smethod_3(class154_0.method_28(), (long)(item.method_8() + num));
				smethod_9(binaryWriter_0, byte_);
			}
			item.method_9(item.method_8() + num);
		}
	}

	internal void method_3()
	{
		foreach (GClass5 item in class154_0.method_8())
		{
			if (item.method_8() == 0 || item.method_6() == 0 || item.method_2() == 0 || (item.method_18() & Enum41.flag_32) != Enum41.flag_32)
			{
				continue;
			}
			Stream stream = Class171.smethod_259(class154_0, (long)item.method_8(), (int)item.method_6());
			try
			{
				BinaryReader binaryReader = smethod_6(stream);
				try
				{
					smethod_3(class154_0.method_28(), (long)item.method_8());
					byte[] array = smethod_7(binaryReader, (int)item.method_6());
					int num = 0;
					Dictionary<long, int> dictionary = new Dictionary<long, int>();
					for (int i = 0; i < array.Length; i++)
					{
						if (i % 16 != 0)
						{
							int num2 = 0;
							while (i + num2 < array.Length && array[i + num2++] == 204)
							{
								num++;
							}
							if (num >= 6 && (i + num) % 16 == 0)
							{
								dictionary.Add(item.method_8() + i, num);
							}
							i += num;
							num = 0;
						}
					}
					foreach (KeyValuePair<long, int> item2 in dictionary)
					{
						Class171.smethod_429(this, item2.Key, (long)item2.Value);
					}
				}
				finally
				{
					if (binaryReader != null)
					{
						smethod_8((IDisposable)binaryReader);
					}
				}
			}
			finally
			{
				if (stream != null)
				{
					smethod_8((IDisposable)stream);
				}
			}
		}
	}

	void Dispose()
	{
		smethod_10(binaryWriter_0);
		class154_0.System.IDisposable.Dispose();
	}

	internal void method_4()
	{
		Class171.smethod_107(this);
		bool flag = class131_0.method_14() && class154_0.method_6().method_3().imethod_49()[5].method_0() != 0 && class154_0.method_6().method_3().imethod_49()[5].method_2() != 0;
		bool flag2 = class131_0.method_20() && Class171.smethod_19(class154_0) && class154_0.method_6().method_3().imethod_11() != 0;
		bool flag3 = Class171.smethod_19(class154_0) && class131_0.method_22();
		int num = 1;
		if (flag)
		{
			num++;
		}
		if (flag2)
		{
			num++;
		}
		if (flag3)
		{
			num++;
		}
		int num2 = smethod_11(random_0, num, 10);
		int num3 = num2 * 40;
		uint num4 = uint.MaxValue;
		foreach (GClass5 item in class154_0.method_8())
		{
			if (item.method_8() != 0 && item.method_8() < num4)
			{
				num4 = item.method_8();
			}
		}
		if (num4 == uint.MaxValue)
		{
			return;
		}
		uint num5 = (uint)(class154_0.method_4().method_0() + 24 + class154_0.method_6().method_1().method_10() + class154_0.method_8().Count * 40);
		uint num6 = num4;
		for (uint num7 = num4 - num5; num7 < num3; num7 += class154_0.method_6().method_3().imethod_18())
		{
			num6 += class154_0.method_6().method_3().imethod_18();
		}
		Stream stream = Class171.smethod_259(class154_0, (long)num4, (int)(smethod_5(class154_0.method_28()) - num4));
		byte[] byte_;
		try
		{
			BinaryReader binaryReader = smethod_6(stream);
			try
			{
				byte_ = smethod_7(binaryReader, (int)smethod_5(stream));
			}
			finally
			{
				if (binaryReader != null)
				{
					smethod_8((IDisposable)binaryReader);
				}
			}
		}
		finally
		{
			if (stream != null)
			{
				smethod_8((IDisposable)stream);
			}
		}
		Class171.smethod_372(this, (long)num5, (long)(num6 - num5));
		smethod_3(class154_0.method_28(), (long)num6);
		smethod_9(binaryWriter_0, byte_);
		uint num8 = 0u;
		uint uint_ = 0u;
		foreach (GClass5 item2 in class154_0.method_8())
		{
			if (item2.method_8() != 0)
			{
				item2.method_9(item2.method_8() + (num6 - num4));
			}
			if (item2.method_8() + item2.method_6() > num8)
			{
				num8 = item2.method_8() + item2.method_6();
				uint_ = item2.method_4() + item2.method_2();
			}
		}
		byte_ = new byte[0];
		if (num8 < smethod_5(class154_0.method_28()))
		{
			Stream stream2 = Class171.smethod_259(class154_0, (long)num8, (int)(smethod_5(class154_0.method_28()) - num8));
			try
			{
				BinaryReader binaryReader2 = smethod_6(stream2);
				try
				{
					byte_ = smethod_7(binaryReader2, (int)smethod_5(stream2));
				}
				finally
				{
					if (binaryReader2 != null)
					{
						smethod_8((IDisposable)binaryReader2);
					}
				}
			}
			finally
			{
				if (stream2 != null)
				{
					smethod_8((IDisposable)stream2);
				}
			}
		}
		uint uint_2 = class154_0.method_6().method_3().imethod_18();
		uint_ = Class171.smethod_199(uint_2, uint_);
		int num9 = smethod_12(random_0, num2);
		int num10 = -1;
		while (flag && (num10 == -1 || num10 == num9))
		{
			num10 = smethod_12(random_0, num2);
		}
		int num11 = -1;
		while (flag2 && (num11 == -1 || num11 == num10 || num11 == num9))
		{
			num11 = smethod_12(random_0, num2);
		}
		int num12 = -1;
		while (flag3 && (num12 == -1 || num12 == num10 || num12 == num9 || num12 == num11))
		{
			num12 = smethod_12(random_0, num2);
		}
		for (int i = 0; i < num2; i++)
		{
			string string_0 = Class171.smethod_268(this);
			while (class154_0.method_8().FindIndex((GClass5 gclass5_0) => Class134.smethod_0(gclass5_0.method_0(), string_0)) != -1)
			{
				string_0 = Class171.smethod_268(this);
			}
			GClass5 gClass = new GClass5();
			gClass.method_1(string_0);
			gClass.method_19(Enum41.flag_33);
			gClass.method_9(num8);
			gClass.method_3(random_0.smethod_1(10u, 100u) * 50);
			gClass.method_5(uint_);
			GClass5 gClass2 = gClass;
			uint uint_3 = class154_0.method_6().method_3().imethod_19();
			uint num13 = Class171.smethod_199(uint_2, gClass2.method_2());
			gClass2.method_7(Class171.smethod_199(uint_3, num13));
			Enum41[] array = new Enum41[4]
			{
				Enum41.flag_34,
				Enum41.flag_32,
				Enum41.flag_28,
				Enum41.flag_2
			};
			for (int j = 0; j < smethod_12(random_0, array.Length); j++)
			{
				Enum41 @enum = array[smethod_12(random_0, array.Length)];
				if ((gClass2.method_18() & @enum) == @enum)
				{
					j--;
				}
				else
				{
					gClass2.method_19(gClass2.method_18() | @enum);
				}
			}
			Class171.smethod_429(this, (long)gClass2.method_8(), (long)gClass2.method_6());
			if (class131_0.method_6() && num9 == i)
			{
				Class171.smethod_41(gClass2, this);
			}
			if (flag && num10 == i)
			{
				Class171.smethod_299(this, gClass2);
			}
			if (flag2 && num11 == i)
			{
				Class171.smethod_279(this, gClass2);
			}
			if (flag3 && num12 == i)
			{
				method_5(gClass2);
			}
			class154_0.method_8().Add(gClass2);
			num8 += gClass2.method_6();
			uint_ += num13;
		}
		GClass5 gClass3 = class154_0.method_8()[class154_0.method_8().Count - 1];
		class154_0.method_6().method_3().imethod_30(Class171.smethod_199(uint_2, gClass3.method_4() + gClass3.method_2()));
		class154_0.method_6().method_1().method_3((ushort)class154_0.method_8().Count);
		smethod_3(class154_0.method_28(), (long)num8);
		smethod_9(binaryWriter_0, byte_);
	}

	private void method_5(GClass5 gclass5_0)
	{
		gclass5_0.method_19(Enum41.flag_32 | Enum41.flag_33 | Enum41.flag_34);
		Class171.smethod_429(this, (long)gclass5_0.method_8(), (long)gclass5_0.method_6());
		Class157 @class = class154_0.method_6().method_3().imethod_49()[9];
		List<uint> list = new List<uint>();
		uint num = (uint)class154_0.method_6().method_3().imethod_17();
		uint num2 = num + gclass5_0.method_4();
		uint num3;
		uint num4;
		uint num5;
		uint num6;
		uint uint_;
		uint uint_2;
		if (class154_0.method_20() == null)
		{
			num3 = num + gclass5_0.method_4() + 24;
			num4 = num3 + random_0.smethod_1(1u, 5u) * 4;
			num5 = num4 + random_0.smethod_1(1u, 5u) * 4;
			num6 = num5 + random_0.smethod_1(1u, 5u) * 4;
			uint_ = 0u;
			uint_2 = 0u;
			num2 = num6 + random_0.smethod_1(2u, 5u) * 4;
		}
		else
		{
			num3 = (uint)class154_0.method_20().method_0();
			num4 = (uint)class154_0.method_20().method_2();
			num5 = (uint)class154_0.method_20().method_4();
			num6 = num + gclass5_0.method_4() + 24;
			uint_2 = class154_0.method_20().method_8();
			uint_ = class154_0.method_20().method_10();
			list.AddRange(Array.ConvertAll(class154_0.method_20().list_0.ToArray(), (ulong ulong_0) => (uint)ulong_0));
		}
		list.Add(num2);
		smethod_3(class154_0.method_28(), (long)(gclass5_0.method_8() + (num2 - num - gclass5_0.method_4())));
		BinaryWriter binaryWriter_ = binaryWriter_0;
		byte[] array = new byte[6];
		smethod_13((Array)array, (RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/);
		smethod_9(binaryWriter_, array);
		@class.method_1(gclass5_0.method_4());
		@class.method_3(24u);
		smethod_3(class154_0.method_28(), (long)gclass5_0.method_8());
		smethod_14(binaryWriter_0, num3);
		smethod_14(binaryWriter_0, num4);
		smethod_14(binaryWriter_0, num5);
		smethod_14(binaryWriter_0, num6);
		smethod_14(binaryWriter_0, uint_2);
		smethod_14(binaryWriter_0, uint_);
		smethod_3(class154_0.method_28(), (long)(gclass5_0.method_8() + (num6 - num - gclass5_0.method_4())));
		foreach (uint item in list)
		{
			smethod_14(binaryWriter_0, item);
		}
		smethod_15(binaryWriter_0, 0);
	}

	internal static T smethod_0<T>(T gparam_0, Delegate48<T> delegate48_0)
	{
		T result = delegate48_0();
		while (result.Equals(gparam_0))
		{
			result = delegate48_0();
		}
		return result;
	}

	internal List<Class132> method_6()
	{
		List<Class132> list = new List<Class132>();
		uint num = random_0.smethod_1(1u, 10u);
		uint num2 = num * class154_0.method_6().method_3().imethod_18();
		uint num3 = (Class171.smethod_19(class154_0) ? (random_0.smethod_1(1u, num + 1) * class154_0.method_6().method_3().imethod_19()) : 0u);
		uint num4 = 0u;
		uint num5 = class154_0.method_8()[0].method_4() + num2;
		foreach (GClass5 item in class154_0.method_8())
		{
			Class132 @class = new Class132(item, num2, num3);
			@class.method_3().method_5(num5);
			uint uint_ = num5 + @class.method_3().method_2();
			uint uint_2 = class154_0.method_6().method_3().imethod_18();
			num5 = Class171.smethod_199(uint_2, uint_);
			if (item.method_6() != 0)
			{
				GClass5 gClass = @class.method_3();
				gClass.method_9(gClass.method_8() + num4);
				num4 += num3;
			}
			list.Add(@class);
		}
		GClass5 gClass2 = new GClass5();
		gClass2.method_19(Enum41.flag_33);
		gClass2.method_5(class154_0.method_8()[0].method_4());
		gClass2.method_3(num2);
		gClass2.method_1(Class171.smethod_268(this));
		list.Insert(0, new Class132(gClass2, 0u, 0u));
		return list;
	}

	internal void method_7(List<Class132> list_0)
	{
		if (class154_0.method_10() == null)
		{
			return;
		}
		BinaryWriter binaryWriter_ = smethod_4(class154_0.method_28());
		smethod_3(class154_0.method_28(), Class171.smethod_134(class154_0, class154_0.method_6().method_3().imethod_49()[1].method_0()));
		foreach (Class160 item in class154_0.method_10().list_0)
		{
			smethod_14(binaryWriter_, Class171.smethod_33((IEnumerable<Class132>)list_0, item.method_0()));
			Stream stream_ = class154_0.method_28();
			smethod_3(stream_, smethod_16(stream_) + 8L);
			smethod_14(binaryWriter_, Class171.smethod_33((IEnumerable<Class132>)list_0, item.method_4()));
			smethod_14(binaryWriter_, Class171.smethod_33((IEnumerable<Class132>)list_0, item.method_6()));
			long long_ = smethod_16(class154_0.method_28());
			smethod_3(class154_0.method_28(), Class171.smethod_134(class154_0, item.method_0()));
			foreach (Class164 item2 in item.method_8())
			{
				if (!item2.method_7())
				{
					if (!Class171.smethod_19(class154_0))
					{
						ulong ulong_;
						item2.method_1(ulong_ = Class171.smethod_33((IEnumerable<Class132>)list_0, (uint)item2.method_0()));
						smethod_17(binaryWriter_, ulong_);
					}
					else
					{
						ulong ulong_;
						item2.method_1(ulong_ = Class171.smethod_33((IEnumerable<Class132>)list_0, (uint)item2.method_0()));
						smethod_14(binaryWriter_, (uint)ulong_);
					}
				}
				else
				{
					Stream stream_2 = class154_0.method_28();
					smethod_3(stream_2, smethod_16(stream_2) + (Class171.smethod_19(class154_0) ? 4 : 8));
				}
			}
			if (item.method_6() != item.method_0())
			{
				smethod_3(class154_0.method_28(), Class171.smethod_134(class154_0, item.method_6()));
				foreach (Class164 item3 in item.method_10())
				{
					if (!item3.method_7())
					{
						if (Class171.smethod_19(class154_0))
						{
							ulong ulong_;
							item3.method_1(ulong_ = Class171.smethod_33((IEnumerable<Class132>)list_0, (uint)item3.method_0()));
							smethod_14(binaryWriter_, (uint)ulong_);
						}
						else
						{
							ulong ulong_;
							item3.method_1(ulong_ = Class171.smethod_33((IEnumerable<Class132>)list_0, (uint)item3.method_0()));
							smethod_17(binaryWriter_, ulong_);
						}
					}
					else
					{
						Stream stream_3 = class154_0.method_28();
						smethod_3(stream_3, smethod_16(stream_3) + (Class171.smethod_19(class154_0) ? 4 : 8));
					}
				}
			}
			item.method_1(Class171.smethod_33((IEnumerable<Class132>)list_0, item.method_0()));
			item.method_5(Class171.smethod_33((IEnumerable<Class132>)list_0, item.method_4()));
			item.method_7(Class171.smethod_33((IEnumerable<Class132>)list_0, item.method_6()));
			smethod_3(class154_0.method_28(), long_);
		}
	}

	internal void method_8(List<Class132> list_0)
	{
		if (class154_0.method_25() == null)
		{
			return;
		}
		BinaryWriter binaryWriter_ = smethod_4(class154_0.method_28());
		smethod_3(class154_0.method_28(), Class171.smethod_134(class154_0, class154_0.method_6().method_3().imethod_49()[3].method_0()));
		foreach (Class140 item in class154_0.method_25().list_0)
		{
			uint uint_;
			item.method_1(uint_ = Class171.smethod_33((IEnumerable<Class132>)list_0, item.method_0()));
			smethod_14(binaryWriter_, uint_);
			item.method_3(uint_ = Class171.smethod_33((IEnumerable<Class132>)list_0, item.method_2()));
			smethod_14(binaryWriter_, uint_);
			item.method_5(uint_ = Class171.smethod_33((IEnumerable<Class132>)list_0, item.method_4()));
			smethod_14(binaryWriter_, uint_);
		}
	}

	internal void method_9(List<Class132> list_0)
	{
		if (class154_0.method_16() == null)
		{
			return;
		}
		BinaryReader binaryReader_ = smethod_6(class154_0.method_28());
		BinaryWriter binaryWriter_ = smethod_4(class154_0.method_28());
		long num = Class171.smethod_134(class154_0, class154_0.method_6().method_3().imethod_49()[5].method_0());
		ulong num2 = class154_0.method_6().method_3().imethod_17();
		foreach (Class145 item in class154_0.method_16().list_0)
		{
			smethod_3(class154_0.method_28(), num);
			smethod_14(binaryWriter_, Class171.smethod_33((IEnumerable<Class132>)list_0, item.method_0()));
			foreach (Class144 item2 in item.list_0)
			{
				smethod_3(class154_0.method_28(), Class171.smethod_134(class154_0, item.method_0() + item2.method_0()));
				if (item2.method_2() == GEnum0.HighLow)
				{
					uint num3 = smethod_18(binaryReader_);
					Stream stream_ = class154_0.method_28();
					smethod_3(stream_, smethod_16(stream_) - 4L);
					smethod_14(binaryWriter_, (uint)(int)num2 + Class171.smethod_33((IEnumerable<Class132>)list_0, num3 - (uint)(int)num2));
				}
				else if (item2.method_2() == GEnum0.Dir64)
				{
					ulong num4 = smethod_19(binaryReader_);
					Stream stream_2 = class154_0.method_28();
					smethod_3(stream_2, smethod_16(stream_2) - 8L);
					smethod_17(binaryWriter_, num2 + Class171.smethod_33((IEnumerable<Class132>)list_0, (uint)(num4 - num2)));
				}
			}
			item.method_1(Class171.smethod_33((IEnumerable<Class132>)list_0, item.method_0()));
			num += item.method_2();
		}
	}

	[CompilerGenerated]
	internal int method_10()
	{
		return smethod_12(random_0, 53);
	}

	[CompilerGenerated]
	internal uint method_11()
	{
		return random_0.smethod_0();
	}

	[CompilerGenerated]
	internal uint method_12()
	{
		return random_0.smethod_0();
	}

	[CompilerGenerated]
	internal uint method_13()
	{
		return random_0.smethod_0();
	}

	[CompilerGenerated]
	internal uint method_14()
	{
		return random_0.smethod_0();
	}

	[CompilerGenerated]
	internal uint method_15()
	{
		return random_0.smethod_0();
	}

	[CompilerGenerated]
	internal uint method_16()
	{
		return random_0.smethod_0();
	}

	[CompilerGenerated]
	internal uint method_17()
	{
		return random_0.smethod_0();
	}

	static Random smethod_1()
	{
		return new Random();
	}

	static MemoryStream smethod_2()
	{
		return new MemoryStream();
	}

	static void smethod_3(Stream stream_0, long long_0)
	{
		stream_0.Position = long_0;
	}

	static BinaryWriter smethod_4(Stream stream_0)
	{
		return new BinaryWriter(stream_0);
	}

	static long smethod_5(Stream stream_0)
	{
		return stream_0.Length;
	}

	static BinaryReader smethod_6(Stream stream_0)
	{
		return new BinaryReader(stream_0);
	}

	static byte[] smethod_7(BinaryReader binaryReader_0, int int_0)
	{
		return binaryReader_0.ReadBytes(int_0);
	}

	static void smethod_8(IDisposable idisposable_0)
	{
		idisposable_0.Dispose();
	}

	static void smethod_9(BinaryWriter binaryWriter_1, byte[] byte_0)
	{
		binaryWriter_1.Write(byte_0);
	}

	static void smethod_10(BinaryWriter binaryWriter_1)
	{
		binaryWriter_1.Close();
	}

	static int smethod_11(Random random_1, int int_0, int int_1)
	{
		return random_1.Next(int_0, int_1);
	}

	static int smethod_12(Random random_1, int int_0)
	{
		return random_1.Next(int_0);
	}

	static void smethod_13(Array array_0, RuntimeFieldHandle runtimeFieldHandle_0)
	{
		RuntimeHelpers.InitializeArray(array_0, runtimeFieldHandle_0);
	}

	static void smethod_14(BinaryWriter binaryWriter_1, uint uint_0)
	{
		binaryWriter_1.Write(uint_0);
	}

	static void smethod_15(BinaryWriter binaryWriter_1, int int_0)
	{
		binaryWriter_1.Write(int_0);
	}

	static long smethod_16(Stream stream_0)
	{
		return stream_0.Position;
	}

	static void smethod_17(BinaryWriter binaryWriter_1, ulong ulong_0)
	{
		binaryWriter_1.Write(ulong_0);
	}

	static uint smethod_18(BinaryReader binaryReader_0)
	{
		return binaryReader_0.ReadUInt32();
	}

	static ulong smethod_19(BinaryReader binaryReader_0)
	{
		return binaryReader_0.ReadUInt64();
	}
}
internal sealed class Class138 : Class137
{
	internal long long_0;

	internal Class166 class166_0;

	[CompilerGenerated]
	private List<Class139> list_0;

	[CompilerGenerated]
	private List<Class138> list_1;

	[CompilerGenerated]
	private uint uint_0;

	[CompilerGenerated]
	private uint uint_1;

	[CompilerGenerated]
	private ushort ushort_0;

	[CompilerGenerated]
	private ushort ushort_1;

	[SpecialName]
	[CompilerGenerated]
	public List<Class139> method_4()
	{
		return list_0;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void method_5(List<Class139> list_2)
	{
		list_0 = list_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public List<Class138> method_6()
	{
		return list_1;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void method_7(List<Class138> list_2)
	{
		list_1 = list_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_8(uint uint_2)
	{
		uint_0 = uint_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_9(uint uint_2)
	{
		uint_1 = uint_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_10(ushort ushort_2)
	{
		ushort_0 = ushort_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_11(ushort ushort_2)
	{
		ushort_1 = ushort_2;
	}

	public Class138(int int_1, Class166 class166_1, long long_1)
		: base(int_1)
	{
		Class171.smethod_101(long_1, class166_1, this);
	}

	public Class138(string string_1, Class166 class166_1, long long_1)
		: base(string_1)
	{
		Class171.smethod_101(long_1, class166_1, this);
	}
}
internal abstract class Class137
{
	[CompilerGenerated]
	private string string_0;

	[CompilerGenerated]
	private int int_0;

	[SpecialName]
	[CompilerGenerated]
	public string method_0()
	{
		return string_0;
	}

	[SpecialName]
	[CompilerGenerated]
	protected void method_1(string string_1)
	{
		string_0 = string_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public int method_2()
	{
		return int_0;
	}

	[SpecialName]
	[CompilerGenerated]
	protected void method_3(int int_1)
	{
		int_0 = int_1;
	}

	protected Class137(int int_1)
	{
		method_1(null);
		method_3(int_1);
	}

	protected Class137(string string_1)
	{
		method_1(string_1);
		method_3(-1);
	}
}
internal sealed class Class140
{
	[CompilerGenerated]
	private uint uint_0;

	[CompilerGenerated]
	private uint uint_1;

	[CompilerGenerated]
	private uint uint_2;

	[SpecialName]
	[CompilerGenerated]
	public uint method_0()
	{
		return uint_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_1(uint uint_3)
	{
		uint_0 = uint_3;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint method_2()
	{
		return uint_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_3(uint uint_3)
	{
		uint_1 = uint_3;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint method_4()
	{
		return uint_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_5(uint uint_3)
	{
		uint_2 = uint_3;
	}
}
internal sealed class Class141
{
	public List<Class140> list_0 = new List<Class140>();

	internal Class141(Class5 class5_0, Class157 class157_0)
	{
		for (int i = 0; i < class157_0.method_2() / 12; i++)
		{
			List<Class140> list = list_0;
			Class140 @class = new Class140();
			@class.method_1(smethod_0((BinaryReader)class5_0));
			@class.method_3(smethod_0((BinaryReader)class5_0));
			@class.method_5(smethod_0((BinaryReader)class5_0));
			list.Add(@class);
		}
	}

	static uint smethod_0(BinaryReader binaryReader_0)
	{
		return binaryReader_0.ReadUInt32();
	}
}
[Flags]
internal enum Enum35 : uint
{
	flag_0 = 1u,
	flag_1 = 2u,
	flag_2 = 4u,
	flag_3 = 8u,
	flag_4 = 0x10u,
	flag_5 = 0x10000u,
	flag_6 = 0x20000u
}
internal sealed class Class142
{
	[CompilerGenerated]
	private uint uint_0;

	[CompilerGenerated]
	private ushort ushort_0;

	[CompilerGenerated]
	private ushort ushort_1;

	[CompilerGenerated]
	private Class157 class157_0;

	[CompilerGenerated]
	private Enum35 enum35_0;

	[CompilerGenerated]
	private uint uint_1;

	[CompilerGenerated]
	private Class157 class157_1;

	[CompilerGenerated]
	private Class157 class157_2;

	[CompilerGenerated]
	private Class157 class157_3;

	[CompilerGenerated]
	private Class157 class157_4;

	[CompilerGenerated]
	private Class157 class157_5;

	[CompilerGenerated]
	private Class157 class157_6;

	[SpecialName]
	[CompilerGenerated]
	public uint method_0()
	{
		return uint_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_1(uint uint_2)
	{
		uint_0 = uint_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_2(ushort ushort_2)
	{
		ushort_0 = ushort_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_3(ushort ushort_2)
	{
		ushort_1 = ushort_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_4(Class157 class157_7)
	{
		class157_0 = class157_7;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_5(Enum35 enum35_1)
	{
		enum35_0 = enum35_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_6(uint uint_2)
	{
		uint_1 = uint_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_7(Class157 class157_7)
	{
		class157_1 = class157_7;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_8(Class157 class157_7)
	{
		class157_2 = class157_7;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_9(Class157 class157_7)
	{
		class157_3 = class157_7;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_10(Class157 class157_7)
	{
		class157_4 = class157_7;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_11(Class157 class157_7)
	{
		class157_5 = class157_7;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_12(Class157 class157_7)
	{
		class157_6 = class157_7;
	}

	public Class142()
	{
	}

	internal Class142(Class5 class5_0)
	{
		method_1(smethod_0((BinaryReader)class5_0));
		method_2(smethod_1((BinaryReader)class5_0));
		method_3(smethod_1((BinaryReader)class5_0));
		method_4(new Class157(class5_0));
		method_5((Enum35)smethod_0((BinaryReader)class5_0));
		method_6(smethod_0((BinaryReader)class5_0));
		method_7(new Class157(class5_0));
		method_8(new Class157(class5_0));
		method_9(new Class157(class5_0));
		method_10(new Class157(class5_0));
		method_11(new Class157(class5_0));
		method_12(new Class157(class5_0));
	}

	static uint smethod_0(BinaryReader binaryReader_0)
	{
		return binaryReader_0.ReadUInt32();
	}

	static ushort smethod_1(BinaryReader binaryReader_0)
	{
		return binaryReader_0.ReadUInt16();
	}
}
internal sealed class Class143
{
	[CompilerGenerated]
	private uint uint_0;

	[CompilerGenerated]
	private uint uint_1;

	[CompilerGenerated]
	private ushort ushort_0;

	[CompilerGenerated]
	private ushort ushort_1;

	[CompilerGenerated]
	private uint uint_2;

	[CompilerGenerated]
	private uint uint_3;

	[CompilerGenerated]
	private uint uint_4;

	[CompilerGenerated]
	private ulong ulong_0;

	[CompilerGenerated]
	private ulong ulong_1;

	[CompilerGenerated]
	private ulong ulong_2;

	[CompilerGenerated]
	private ulong ulong_3;

	[CompilerGenerated]
	private ulong ulong_4;

	[CompilerGenerated]
	private ulong ulong_5;

	[CompilerGenerated]
	private uint uint_5;

	[CompilerGenerated]
	private ushort ushort_2;

	[CompilerGenerated]
	private ushort ushort_3;

	[CompilerGenerated]
	private ulong ulong_6;

	[CompilerGenerated]
	private ulong ulong_7;

	[CompilerGenerated]
	private ulong ulong_8;

	[CompilerGenerated]
	private ulong ulong_9;

	[SpecialName]
	[CompilerGenerated]
	public void method_0(uint uint_6)
	{
		uint_0 = uint_6;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_1(uint uint_6)
	{
		uint_1 = uint_6;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_2(ushort ushort_4)
	{
		ushort_0 = ushort_4;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_3(ushort ushort_4)
	{
		ushort_1 = ushort_4;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_4(uint uint_6)
	{
		uint_2 = uint_6;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_5(uint uint_6)
	{
		uint_3 = uint_6;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_6(uint uint_6)
	{
		uint_4 = uint_6;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_7(ulong ulong_10)
	{
		ulong_0 = ulong_10;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_8(ulong ulong_10)
	{
		ulong_1 = ulong_10;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_9(ulong ulong_10)
	{
		ulong_2 = ulong_10;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_10(ulong ulong_10)
	{
		ulong_3 = ulong_10;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_11(ulong ulong_10)
	{
		ulong_4 = ulong_10;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_12(ulong ulong_10)
	{
		ulong_5 = ulong_10;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_13(uint uint_6)
	{
		uint_5 = uint_6;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_14(ushort ushort_4)
	{
		ushort_2 = ushort_4;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_15(ushort ushort_4)
	{
		ushort_3 = ushort_4;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_16(ulong ulong_10)
	{
		ulong_6 = ulong_10;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_17(ulong ulong_10)
	{
		ulong_7 = ulong_10;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_18(ulong ulong_10)
	{
		ulong_8 = ulong_10;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_19(ulong ulong_10)
	{
		ulong_9 = ulong_10;
	}

	internal Class143(Class5 class5_0, Class154 class154_0)
	{
		method_0(smethod_0((BinaryReader)class5_0));
		method_1(smethod_0((BinaryReader)class5_0));
		method_2(smethod_1((BinaryReader)class5_0));
		method_3(smethod_1((BinaryReader)class5_0));
		method_4(smethod_0((BinaryReader)class5_0));
		method_5(smethod_0((BinaryReader)class5_0));
		method_6(smethod_0((BinaryReader)class5_0));
		if (Class171.smethod_19(class154_0))
		{
			method_7(smethod_0((BinaryReader)class5_0));
			method_8(smethod_0((BinaryReader)class5_0));
			method_9(smethod_0((BinaryReader)class5_0));
			method_10(smethod_0((BinaryReader)class5_0));
			method_11(smethod_0((BinaryReader)class5_0));
			method_13(smethod_0((BinaryReader)class5_0));
			method_12(smethod_0((BinaryReader)class5_0));
		}
		else
		{
			method_7(smethod_2((BinaryReader)class5_0));
			method_8(smethod_2((BinaryReader)class5_0));
			method_9(smethod_2((BinaryReader)class5_0));
			method_10(smethod_2((BinaryReader)class5_0));
			method_11(smethod_2((BinaryReader)class5_0));
			method_12(smethod_2((BinaryReader)class5_0));
			method_13(smethod_0((BinaryReader)class5_0));
		}
		method_14(smethod_1((BinaryReader)class5_0));
		method_15(smethod_1((BinaryReader)class5_0));
		if (Class171.smethod_19(class154_0))
		{
			method_16(smethod_0((BinaryReader)class5_0));
			method_17(smethod_0((BinaryReader)class5_0));
			method_18(smethod_0((BinaryReader)class5_0));
			method_19(smethod_0((BinaryReader)class5_0));
		}
		else
		{
			method_16(smethod_2((BinaryReader)class5_0));
			method_17(smethod_2((BinaryReader)class5_0));
			method_18(smethod_2((BinaryReader)class5_0));
			method_19(smethod_2((BinaryReader)class5_0));
		}
	}

	static uint smethod_0(BinaryReader binaryReader_0)
	{
		return binaryReader_0.ReadUInt32();
	}

	static ushort smethod_1(BinaryReader binaryReader_0)
	{
		return binaryReader_0.ReadUInt16();
	}

	static ulong smethod_2(BinaryReader binaryReader_0)
	{
		return binaryReader_0.ReadUInt64();
	}
}
internal sealed class Class144
{
	[CompilerGenerated]
	private uint uint_0;

	[CompilerGenerated]
	private GEnum0 genum0_0;

	[SpecialName]
	[CompilerGenerated]
	public uint method_0()
	{
		return uint_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_1(uint uint_1)
	{
		uint_0 = uint_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public GEnum0 method_2()
	{
		return genum0_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_3(GEnum0 genum0_1)
	{
		genum0_0 = genum0_1;
	}
}
internal sealed class Class145
{
	[CompilerGenerated]
	private uint uint_0;

	[CompilerGenerated]
	private uint uint_1;

	public List<Class144> list_0 = new List<Class144>();

	[SpecialName]
	[CompilerGenerated]
	public uint method_0()
	{
		return uint_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_1(uint uint_2)
	{
		uint_0 = uint_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint method_2()
	{
		return uint_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_3(uint uint_2)
	{
		uint_1 = uint_2;
	}
}
internal sealed class Class146
{
	public List<Class145> list_0 = new List<Class145>();

	public Class146()
	{
		list_0 = new List<Class145>();
	}

	public Class146(Class5 class5_0, Class154 class154_0)
	{
		uint num = 0u;
		Class145 class2;
		for (uint num2 = class154_0.method_6().method_3().imethod_49()[5].method_2(); num < num2; num += class2.method_2())
		{
			Class145 @class = new Class145();
			@class.method_1(smethod_0((BinaryReader)class5_0));
			@class.method_3(smethod_0((BinaryReader)class5_0));
			class2 = @class;
			if (class2.method_2() != 0)
			{
				uint num3 = (class2.method_2() - 8) / 2;
				if (smethod_2(smethod_1((BinaryReader)class5_0)) + num3 * 2 < smethod_3(smethod_1((BinaryReader)class5_0)))
				{
					for (int i = 0; i < num3; i++)
					{
						ushort num4 = smethod_4((BinaryReader)class5_0);
						List<Class144> list = class2.list_0;
						Class144 class3 = new Class144();
						class3.method_1(num4 & 0xFFFu);
						class3.method_3((GEnum0)(num4 >> 12));
						list.Add(class3);
					}
					list_0.Add(class2);
					continue;
				}
				break;
			}
			break;
		}
	}

	static uint smethod_0(BinaryReader binaryReader_0)
	{
		return binaryReader_0.ReadUInt32();
	}

	static Stream smethod_1(BinaryReader binaryReader_0)
	{
		return binaryReader_0.BaseStream;
	}

	static long smethod_2(Stream stream_0)
	{
		return stream_0.Position;
	}

	static long smethod_3(Stream stream_0)
	{
		return stream_0.Length;
	}

	static ushort smethod_4(BinaryReader binaryReader_0)
	{
		return binaryReader_0.ReadUInt16();
	}
}
public enum GEnum0
{
	Absolute = 0,
	High = 1,
	Low = 2,
	HighLow = 3,
	HighAdj = 4,
	MipsJmpAddr = 5,
	MipsJmpAddr16 = 9,
	IA64Imm64 = 9,
	Dir64 = 10
}
[Flags]
internal enum Enum36 : ushort
{
	flag_0 = 1,
	flag_1 = 2,
	flag_2 = 4,
	flag_3 = 8,
	flag_4 = 0x10,
	flag_5 = 0x20,
	flag_6 = 0x80,
	flag_7 = 0x100,
	flag_8 = 0x200,
	flag_9 = 0x400,
	flag_10 = 0x800,
	flag_11 = 0x1000,
	flag_12 = 0x2000,
	flag_13 = 0x4000,
	flag_14 = 0x8000
}
internal sealed class Class147
{
	[CompilerGenerated]
	private uint uint_0;

	[CompilerGenerated]
	private uint uint_1;

	[CompilerGenerated]
	private ushort ushort_0;

	[CompilerGenerated]
	private ushort ushort_1;

	[CompilerGenerated]
	private Enum37 enum37_0;

	[CompilerGenerated]
	private uint uint_2;

	[CompilerGenerated]
	private uint uint_3;

	[CompilerGenerated]
	private uint uint_4;

	[SpecialName]
	[CompilerGenerated]
	public void method_0(uint uint_5)
	{
		uint_0 = uint_5;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_1(uint uint_5)
	{
		uint_1 = uint_5;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_2(ushort ushort_2)
	{
		ushort_0 = ushort_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_3(ushort ushort_2)
	{
		ushort_1 = ushort_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_4(Enum37 enum37_1)
	{
		enum37_0 = enum37_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint method_5()
	{
		return uint_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_6(uint uint_5)
	{
		uint_2 = uint_5;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint method_7()
	{
		return uint_3;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_8(uint uint_5)
	{
		uint_3 = uint_5;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint method_9()
	{
		return uint_4;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_10(uint uint_5)
	{
		uint_4 = uint_5;
	}

	protected Class147()
	{
	}

	internal Class147(Class5 class5_0)
	{
		method_0(smethod_0((BinaryReader)class5_0));
		method_1(smethod_0((BinaryReader)class5_0));
		method_2(smethod_1((BinaryReader)class5_0));
		method_3(smethod_1((BinaryReader)class5_0));
		method_4((Enum37)smethod_0((BinaryReader)class5_0));
		method_6(smethod_0((BinaryReader)class5_0));
		method_8(smethod_0((BinaryReader)class5_0));
		method_10(smethod_0((BinaryReader)class5_0));
	}

	static uint smethod_0(BinaryReader binaryReader_0)
	{
		return binaryReader_0.ReadUInt32();
	}

	static ushort smethod_1(BinaryReader binaryReader_0)
	{
		return binaryReader_0.ReadUInt16();
	}
}
internal enum Enum37 : uint
{
	const_0 = 0u,
	const_1 = 1u,
	const_2 = 2u,
	const_3 = 3u,
	const_4 = 4u,
	const_5 = 5u,
	const_6 = 6u,
	const_7 = 9u
}
internal sealed class Class149 : Class148
{
	internal Class149(Class5 class5_0, Class154 class154_0)
	{
		while (true)
		{
			uint num = smethod_4((BinaryReader)class5_0);
			uint uint_ = smethod_4((BinaryReader)class5_0);
			Class171.smethod_213(class5_0, 8);
			uint num2 = smethod_4((BinaryReader)class5_0);
			num2 = (uint)((num != 0) ? num2 : (num2 - class154_0.method_6().method_3().imethod_17()));
			if (num2 != 0)
			{
				long num3 = Class171.smethod_134(class154_0, num2);
				long num4 = Class171.smethod_134(class154_0, uint_);
				Class171.smethod_213(class5_0, 12);
				long long_ = smethod_6(smethod_5((BinaryReader)class5_0));
				if (num3 != -1L && num4 != -1L && class5_0.imethod_0(num3) && class5_0.imethod_0(num4))
				{
					Class171.smethod_156(class5_0, num4);
					string text = Class171.smethod_397(class5_0);
					Class171.smethod_156(class5_0, num3);
					List<Class164> ienumerable_ = Class171.smethod_161(class5_0, (Class148)this, class154_0);
					if (gclass0_0.imethod_6(text))
					{
						gclass0_0[text].AddRange(Class171.smethod_405(text, (IEnumerable<Class164>)ienumerable_, (Class148)this));
					}
					else
					{
						gclass0_0.imethod_0(text, new List<string>(Class171.smethod_405(text, (IEnumerable<Class164>)ienumerable_, (Class148)this)));
					}
					Class171.smethod_156(class5_0, long_);
					continue;
				}
				break;
			}
			break;
		}
	}

	static uint smethod_4(BinaryReader binaryReader_0)
	{
		return binaryReader_0.ReadUInt32();
	}

	static Stream smethod_5(BinaryReader binaryReader_0)
	{
		return binaryReader_0.BaseStream;
	}

	static long smethod_6(Stream stream_0)
	{
		return stream_0.Position;
	}
}
internal class Class148
{
	public GClass0<string, List<string>> gclass0_0 = new GClass0<string, List<string>>(smethod_0());

	public List<Class160> list_0 = new List<Class160>();

	protected List<string> this[string string_0]
	{
		get
		{
			return gclass0_0[string_0];
		}
	}

	public Class148()
	{
	}

	internal Class148(Class5 class5_0, Class154 class154_0)
	{
		while (true)
		{
			Class160 @class = new Class160();
			@class.method_1(smethod_1((BinaryReader)class5_0));
			@class.method_2(smethod_1((BinaryReader)class5_0));
			@class.method_3(smethod_1((BinaryReader)class5_0));
			@class.method_5(smethod_1((BinaryReader)class5_0));
			@class.method_7(smethod_1((BinaryReader)class5_0));
			if (@class.method_0() == 0)
			{
				@class.method_1(@class.method_6());
			}
			if (@class.method_0() == 0)
			{
				break;
			}
			long num = Class171.smethod_134(class154_0, @class.method_0());
			long num2 = Class171.smethod_134(class154_0, @class.method_4());
			long long_ = smethod_3(smethod_2((BinaryReader)class5_0));
			if (num == -1L || num2 == -1L || !class5_0.imethod_0(num) || !class5_0.imethod_0(num2))
			{
				break;
			}
			Class171.smethod_156(class5_0, num2);
			string text = Class171.smethod_397(class5_0);
			@class.method_13(text);
			Class171.smethod_156(class5_0, num);
			List<Class164> collection = Class171.smethod_161(class5_0, this, class154_0);
			@class.method_8().AddRange(collection);
			if (@class.method_0() == @class.method_6())
			{
				@class.method_10().AddRange(collection);
			}
			else
			{
				num = Class171.smethod_134(class154_0, @class.method_6());
				Class171.smethod_156(class5_0, num);
				if (num != -1L)
				{
					@class.method_10().AddRange(Class171.smethod_161(class5_0, this, class154_0));
				}
			}
			if (!gclass0_0.imethod_6(text))
			{
				gclass0_0.imethod_0(text, new List<string>(Class171.smethod_405(text, (IEnumerable<Class164>)@class.method_8(), this)));
			}
			else
			{
				gclass0_0[text].AddRange(Class171.smethod_405(text, (IEnumerable<Class164>)@class.method_8(), this));
			}
			list_0.Add(@class);
			Class171.smethod_156(class5_0, long_);
		}
	}

	static StringComparer smethod_0()
	{
		return StringComparer.OrdinalIgnoreCase;
	}

	static uint smethod_1(BinaryReader binaryReader_0)
	{
		return binaryReader_0.ReadUInt32();
	}

	static Stream smethod_2(BinaryReader binaryReader_0)
	{
		return binaryReader_0.BaseStream;
	}

	static long smethod_3(Stream stream_0)
	{
		return stream_0.Position;
	}
}
[Flags]
internal enum Enum38
{
	flag_0 = 0x20,
	flag_1 = 0x40,
	flag_2 = 0x80,
	flag_3 = 0x100,
	flag_4 = 0x200,
	flag_5 = 0x400,
	flag_6 = 0x800,
	flag_7 = 0x1000,
	flag_8 = 0x2000,
	flag_9 = 0x8000
}
internal sealed class Class151
{
	public List<string> list_0 = new List<string>();

	public List<Class152> list_1 = new List<Class152>();

	[CompilerGenerated]
	private uint uint_0;

	[CompilerGenerated]
	private uint uint_1;

	[CompilerGenerated]
	private ushort ushort_0;

	[CompilerGenerated]
	private ushort ushort_1;

	[CompilerGenerated]
	private uint uint_2;

	[CompilerGenerated]
	private uint uint_3;

	[CompilerGenerated]
	private uint uint_4;

	[CompilerGenerated]
	private uint uint_5;

	[CompilerGenerated]
	private uint uint_6;

	[CompilerGenerated]
	private uint uint_7;

	[CompilerGenerated]
	private uint uint_8;

	[SpecialName]
	[CompilerGenerated]
	public void method_0(uint uint_9)
	{
		uint_0 = uint_9;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_1(uint uint_9)
	{
		uint_1 = uint_9;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_2(ushort ushort_2)
	{
		ushort_0 = ushort_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_3(ushort ushort_2)
	{
		ushort_1 = ushort_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_4(uint uint_9)
	{
		uint_2 = uint_9;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint method_5()
	{
		return uint_3;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_6(uint uint_9)
	{
		uint_3 = uint_9;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint method_7()
	{
		return uint_4;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_8(uint uint_9)
	{
		uint_4 = uint_9;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint method_9()
	{
		return uint_5;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_10(uint uint_9)
	{
		uint_5 = uint_9;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint method_11()
	{
		return uint_6;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_12(uint uint_9)
	{
		uint_6 = uint_9;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint method_13()
	{
		return uint_7;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_14(uint uint_9)
	{
		uint_7 = uint_9;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint method_15()
	{
		return uint_8;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_16(uint uint_9)
	{
		uint_8 = uint_9;
	}

	internal Class151(Class5 class5_0, Class154 class154_0, Class157 class157_0)
	{
		method_0(smethod_0((BinaryReader)class5_0));
		method_1(smethod_0((BinaryReader)class5_0));
		method_2(smethod_1((BinaryReader)class5_0));
		method_3(smethod_1((BinaryReader)class5_0));
		method_4(smethod_0((BinaryReader)class5_0));
		method_6(smethod_0((BinaryReader)class5_0));
		method_8(smethod_0((BinaryReader)class5_0));
		method_10(smethod_0((BinaryReader)class5_0));
		method_12(smethod_0((BinaryReader)class5_0));
		method_14(smethod_0((BinaryReader)class5_0));
		method_16(smethod_0((BinaryReader)class5_0));
		long num = Class171.smethod_134(class154_0, method_13());
		long num2 = Class171.smethod_134(class154_0, method_15());
		long num3 = Class171.smethod_134(class154_0, method_11());
		if (num == -1L || num2 == -1L || num3 == -1L || !class5_0.imethod_0(num) || !class5_0.imethod_0(num2) || !class5_0.imethod_0(num3))
		{
			return;
		}
		Class171.smethod_156(class5_0, num);
		bool[] array = new bool[method_7()];
		for (uint num4 = 0u; num4 < method_9(); num4++)
		{
			Class171.smethod_156(class5_0, num + num4 * 4);
			long num5 = Class171.smethod_134(class154_0, smethod_0((BinaryReader)class5_0));
			if (num5 == -1L || !class5_0.imethod_0(num5))
			{
				continue;
			}
			Class171.smethod_156(class5_0, num5);
			string text = Class171.smethod_397(class5_0);
			list_0.Add(text);
			Class171.smethod_156(class5_0, num2 + num4 * 2);
			ushort num6 = smethod_1((BinaryReader)class5_0);
			Class171.smethod_156(class5_0, num3 + num6 * 4);
			uint num7 = smethod_0((BinaryReader)class5_0);
			Class153 @class = null;
			long num8 = -1L;
			if (num7 >= class157_0.method_0() && num7 < class157_0.method_0() + class157_0.method_2())
			{
				num8 = smethod_3(smethod_2((BinaryReader)class5_0));
				long long_ = Class171.smethod_134(class154_0, num7);
				Class171.smethod_156(class5_0, long_);
				@class = new Class153();
				string string_ = Class171.smethod_397(class5_0);
				@class.method_1(smethod_6(smethod_5(string_, 0, smethod_4(string_, '.')), Class178.smethod_0(10075)));
				int num9 = smethod_4(string_, '.') + 1;
				string text2 = smethod_5(string_, num9, smethod_7(string_) - num9);
				if (smethod_8(string_, Class178.smethod_0(10084)))
				{
					@class.method_5(ushort.Parse(smethod_9(text2, 1)));
				}
				else
				{
					@class.method_7(text2);
					@class.method_3(bool_1: true);
				}
			}
			if (num8 != -1L)
			{
				Class171.smethod_156(class5_0, num8);
			}
			array[num6] = true;
			Class152 class2 = new Class152();
			class2.method_1(bool_1: true);
			class2.method_5(text);
			class2.method_3((ushort)(num6 + method_5()));
			class2.method_7(num7);
			class2.method_9(@class);
			Class152 item = class2;
			list_1.Add(item);
		}
		for (uint num10 = 0u; num10 < method_7(); num10++)
		{
			if (!array[num10])
			{
				Class171.smethod_156(class5_0, num3 + num10 * 4);
				uint num11 = smethod_0((BinaryReader)class5_0);
				Class152 class3 = new Class152();
				class3.method_3((ushort)(num10 + method_5()));
				class3.method_7(num11);
				Class152 item2 = class3;
				list_1.Add(item2);
			}
		}
	}

	static uint smethod_0(BinaryReader binaryReader_0)
	{
		return binaryReader_0.ReadUInt32();
	}

	static ushort smethod_1(BinaryReader binaryReader_0)
	{
		return binaryReader_0.ReadUInt16();
	}

	static Stream smethod_2(BinaryReader binaryReader_0)
	{
		return binaryReader_0.BaseStream;
	}

	static long smethod_3(Stream stream_0)
	{
		return stream_0.Position;
	}

	static int smethod_4(string string_0, char char_0)
	{
		return string_0.LastIndexOf(char_0);
	}

	static string smethod_5(string string_0, int int_0, int int_1)
	{
		return string_0.Substring(int_0, int_1);
	}

	static string smethod_6(string string_0, string string_1)
	{
		return string_0 + string_1;
	}

	static int smethod_7(string string_0)
	{
		return string_0.Length;
	}

	static bool smethod_8(string string_0, string string_1)
	{
		return string_0.Contains(string_1);
	}

	static string smethod_9(string string_0, int int_0)
	{
		return string_0.Substring(int_0);
	}
}
internal sealed class Class152
{
	[CompilerGenerated]
	private bool bool_0;

	[CompilerGenerated]
	private ushort ushort_0;

	[CompilerGenerated]
	private string string_0;

	[CompilerGenerated]
	private uint uint_0;

	[CompilerGenerated]
	private Class153 class153_0;

	[SpecialName]
	[CompilerGenerated]
	public bool method_0()
	{
		return bool_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_1(bool bool_1)
	{
		bool_0 = bool_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public ushort method_2()
	{
		return ushort_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_3(ushort ushort_1)
	{
		ushort_0 = ushort_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public string method_4()
	{
		return string_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_5(string string_1)
	{
		string_0 = string_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint method_6()
	{
		return uint_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_7(uint uint_1)
	{
		uint_0 = uint_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public Class153 method_8()
	{
		return class153_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_9(Class153 class153_1)
	{
		class153_0 = class153_1;
	}
}
internal sealed class Class153
{
	[CompilerGenerated]
	private string string_0;

	[CompilerGenerated]
	private bool bool_0;

	[CompilerGenerated]
	private ushort ushort_0;

	[CompilerGenerated]
	private string string_1;

	[SpecialName]
	[CompilerGenerated]
	public string method_0()
	{
		return string_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_1(string string_2)
	{
		string_0 = string_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool method_2()
	{
		return bool_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_3(bool bool_1)
	{
		bool_0 = bool_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public ushort method_4()
	{
		return ushort_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_5(ushort ushort_1)
	{
		ushort_0 = ushort_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public string method_6()
	{
		return string_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_7(string string_2)
	{
		string_1 = string_2;
	}
}
internal interface Interface2
{
	[SpecialName]
	ushort imethod_0();

	[SpecialName]
	byte imethod_1();

	[SpecialName]
	void imethod_2(byte byte_0);

	[SpecialName]
	byte imethod_3();

	[SpecialName]
	void imethod_4(byte byte_0);

	[SpecialName]
	uint imethod_5();

	[SpecialName]
	void imethod_6(uint uint_0);

	[SpecialName]
	uint imethod_7();

	[SpecialName]
	void imethod_8(uint uint_0);

	[SpecialName]
	uint imethod_9();

	[SpecialName]
	void imethod_10(uint uint_0);

	[SpecialName]
	uint imethod_11();

	[SpecialName]
	void imethod_12(uint uint_0);

	[SpecialName]
	uint imethod_13();

	[SpecialName]
	void imethod_14(uint uint_0);

	[SpecialName]
	uint imethod_15();

	[SpecialName]
	void imethod_16(uint uint_0);

	[SpecialName]
	ulong imethod_17();

	[SpecialName]
	uint imethod_18();

	[SpecialName]
	uint imethod_19();

	[SpecialName]
	ushort imethod_20();

	[SpecialName]
	ushort imethod_21();

	[SpecialName]
	ushort imethod_22();

	[SpecialName]
	void imethod_23(ushort ushort_0);

	[SpecialName]
	ushort imethod_24();

	[SpecialName]
	void imethod_25(ushort ushort_0);

	[SpecialName]
	ushort imethod_26();

	[SpecialName]
	ushort imethod_27();

	[SpecialName]
	uint imethod_28();

	[SpecialName]
	uint imethod_29();

	[SpecialName]
	void imethod_30(uint uint_0);

	[SpecialName]
	uint imethod_31();

	[SpecialName]
	uint imethod_32();

	[SpecialName]
	void imethod_33(uint uint_0);

	[SpecialName]
	Enum42 imethod_34();

	[SpecialName]
	Enum38 imethod_35();

	[SpecialName]
	void imethod_36(Enum38 enum38_0);

	[SpecialName]
	ulong imethod_37();

	[SpecialName]
	void imethod_38(ulong ulong_0);

	[SpecialName]
	ulong imethod_39();

	[SpecialName]
	void imethod_40(ulong ulong_0);

	[SpecialName]
	ulong imethod_41();

	[SpecialName]
	void imethod_42(ulong ulong_0);

	[SpecialName]
	ulong imethod_43();

	[SpecialName]
	void imethod_44(ulong ulong_0);

	[SpecialName]
	uint imethod_45();

	[SpecialName]
	void imethod_46(uint uint_0);

	[SpecialName]
	uint imethod_47();

	[SpecialName]
	void imethod_48(uint uint_0);

	[SpecialName]
	Class157[] imethod_49();
}
internal enum Enum39
{
	const_0,
	const_1
}
internal sealed class Class154 : IDisposable
{
	internal interface Interface3
	{
		long imethod_0(Class154 class154_0, uint uint_0);
	}

	private sealed class Class155 : Interface3
	{
		public long imethod_0(Class154 class154_0, uint uint_0)
		{
			foreach (GClass5 item in class154_0.method_8())
			{
				if (uint_0 >= item.method_4() && uint_0 < item.method_4() + item.method_6())
				{
					return uint_0 - item.method_4() + item.method_8();
				}
			}
			return -1L;
		}
	}

	private sealed class Class156 : Interface3
	{
		public long imethod_0(Class154 class154_0, uint uint_0)
		{
			return uint_0;
		}
	}

	[CompilerGenerated]
	private string string_0;

	[CompilerGenerated]
	private string string_1;

	[CompilerGenerated]
	private Class158 class158_0;

	[CompilerGenerated]
	private Class161 class161_0;

	[CompilerGenerated]
	private List<GClass5> list_0;

	[CompilerGenerated]
	private Class148 class148_0;

	[CompilerGenerated]
	private Class149 class149_0;

	[CompilerGenerated]
	private Class151 class151_0;

	[CompilerGenerated]
	private Class146 class146_0;

	[CompilerGenerated]
	private Class147 class147_0;

	[CompilerGenerated]
	private Class167 class167_0;

	[CompilerGenerated]
	private Class143 class143_0;

	[CompilerGenerated]
	private Class166 class166_0;

	[CompilerGenerated]
	private Class141 class141_0;

	[CompilerGenerated]
	private Class142 class142_0;

	[CompilerGenerated]
	private Stream stream_0;

	[CompilerGenerated]
	private Enum39 enum39_0;

	private readonly bool bool_0;

	internal readonly Interface3 interface3_0;

	[SpecialName]
	[CompilerGenerated]
	public string method_0()
	{
		return string_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_1(string string_2)
	{
		string_0 = string_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public string method_2()
	{
		return string_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_3(string string_2)
	{
		string_1 = string_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public Class158 method_4()
	{
		return class158_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_5(Class158 class158_1)
	{
		class158_0 = class158_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public Class161 method_6()
	{
		return class161_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_7(Class161 class161_1)
	{
		class161_0 = class161_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public List<GClass5> method_8()
	{
		return list_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_9(List<GClass5> list_1)
	{
		list_0 = list_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public Class148 method_10()
	{
		return class148_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_11(Class148 class148_1)
	{
		class148_0 = class148_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public Class149 method_12()
	{
		return class149_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_13(Class149 class149_1)
	{
		class149_0 = class149_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public Class151 method_14()
	{
		return class151_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_15(Class151 class151_1)
	{
		class151_0 = class151_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public Class146 method_16()
	{
		return class146_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_17(Class146 class146_1)
	{
		class146_0 = class146_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public Class147 method_18()
	{
		return class147_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_19(Class147 class147_1)
	{
		class147_0 = class147_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public Class167 method_20()
	{
		return class167_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_21(Class167 class167_1)
	{
		class167_0 = class167_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_22(Class143 class143_1)
	{
		class143_0 = class143_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public Class166 method_23()
	{
		return class166_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_24(Class166 class166_1)
	{
		class166_0 = class166_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public Class141 method_25()
	{
		return class141_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_26(Class141 class141_1)
	{
		class141_0 = class141_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_27(Class142 class142_1)
	{
		class142_0 = class142_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public Stream method_28()
	{
		return stream_0;
	}

	[SpecialName]
	[CompilerGenerated]
	private void method_29(Stream stream_1)
	{
		stream_0 = stream_1;
	}

	[SpecialName]
	[CompilerGenerated]
	private void method_30(Enum39 enum39_1)
	{
		enum39_0 = enum39_1;
	}

	public Class154(Stream stream_1, Enum39 enum39_1)
	{
		method_30(enum39_1);
		method_29(stream_1);
		if (enum39_1 != 0)
		{
			interface3_0 = new Class156();
		}
		else
		{
			interface3_0 = new Class155();
		}
	}

	public Class154(Stream stream_1, bool bool_1, Enum39 enum39_1)
		: this(stream_1, enum39_1)
	{
		bool_0 = bool_1;
	}

	~Class156()
	{
		try
		{
			if (bool_0)
			{
				((IDisposable)this).Dispose();
			}
		}
		finally
		{
			base.Finalize();
		}
	}

	void Dispose()
	{
		if (bool_0 && method_28() != null)
		{
			smethod_0(method_28());
			method_29(null);
		}
	}

	static void smethod_0(Stream stream_1)
	{
		stream_1.Dispose();
	}
}
internal sealed class Class157
{
	[CompilerGenerated]
	private uint uint_0;

	[CompilerGenerated]
	private uint uint_1;

	[SpecialName]
	[CompilerGenerated]
	public uint method_0()
	{
		return uint_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_1(uint uint_2)
	{
		uint_0 = uint_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint method_2()
	{
		return uint_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_3(uint uint_2)
	{
		uint_1 = uint_2;
	}

	public Class157()
	{
	}

	public Class157(BinaryReader binaryReader_0)
	{
		method_1(smethod_0(binaryReader_0));
		method_3(smethod_0(binaryReader_0));
	}

	static uint smethod_0(BinaryReader binaryReader_0)
	{
		return binaryReader_0.ReadUInt32();
	}
}
internal sealed class Class158
{
	[CompilerGenerated]
	private uint uint_0;

	[SpecialName]
	[CompilerGenerated]
	public uint method_0()
	{
		return uint_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_1(uint uint_1)
	{
		uint_0 = uint_1;
	}
}
internal sealed class Class159
{
	[CompilerGenerated]
	private Enum40 enum40_0;

	[CompilerGenerated]
	private ushort ushort_0;

	[CompilerGenerated]
	private uint uint_0;

	[CompilerGenerated]
	private uint uint_1;

	[CompilerGenerated]
	private uint uint_2;

	[CompilerGenerated]
	private ushort ushort_1;

	[CompilerGenerated]
	private Enum36 enum36_0;

	[SpecialName]
	[CompilerGenerated]
	public Enum40 method_0()
	{
		return enum40_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_1(Enum40 enum40_1)
	{
		enum40_0 = enum40_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public ushort method_2()
	{
		return ushort_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_3(ushort ushort_2)
	{
		ushort_0 = ushort_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint method_4()
	{
		return uint_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_5(uint uint_3)
	{
		uint_0 = uint_3;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint method_6()
	{
		return uint_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_7(uint uint_3)
	{
		uint_1 = uint_3;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint method_8()
	{
		return uint_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_9(uint uint_3)
	{
		uint_2 = uint_3;
	}

	[SpecialName]
	[CompilerGenerated]
	public ushort method_10()
	{
		return ushort_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_11(ushort ushort_2)
	{
		ushort_1 = ushort_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public Enum36 method_12()
	{
		return enum36_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_13(Enum36 enum36_1)
	{
		enum36_0 = enum36_1;
	}

	public Class159()
	{
	}

	public Class159(BinaryReader binaryReader_0)
	{
		method_1((Enum40)smethod_0(binaryReader_0));
		method_3(smethod_0(binaryReader_0));
		method_5(smethod_1(binaryReader_0));
		method_7(smethod_1(binaryReader_0));
		method_9(smethod_1(binaryReader_0));
		method_11(smethod_0(binaryReader_0));
		method_13((Enum36)smethod_0(binaryReader_0));
	}

	static ushort smethod_0(BinaryReader binaryReader_0)
	{
		return binaryReader_0.ReadUInt16();
	}

	static uint smethod_1(BinaryReader binaryReader_0)
	{
		return binaryReader_0.ReadUInt32();
	}
}
internal sealed class Class160
{
	[CompilerGenerated]
	private uint uint_0;

	[CompilerGenerated]
	private uint uint_1;

	[CompilerGenerated]
	private uint uint_2;

	[CompilerGenerated]
	private uint uint_3;

	[CompilerGenerated]
	private uint uint_4;

	[CompilerGenerated]
	private List<Class164> list_0;

	[CompilerGenerated]
	private List<Class164> list_1;

	[CompilerGenerated]
	private string string_0;

	[SpecialName]
	[CompilerGenerated]
	public uint method_0()
	{
		return uint_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_1(uint uint_5)
	{
		uint_0 = uint_5;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_2(uint uint_5)
	{
		uint_1 = uint_5;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_3(uint uint_5)
	{
		uint_2 = uint_5;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint method_4()
	{
		return uint_3;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_5(uint uint_5)
	{
		uint_3 = uint_5;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint method_6()
	{
		return uint_4;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_7(uint uint_5)
	{
		uint_4 = uint_5;
	}

	[SpecialName]
	[CompilerGenerated]
	public List<Class164> method_8()
	{
		return list_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_9(List<Class164> list_2)
	{
		list_0 = list_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public List<Class164> method_10()
	{
		return list_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_11(List<Class164> list_2)
	{
		list_1 = list_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public string method_12()
	{
		return string_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_13(string string_1)
	{
		string_0 = string_1;
	}

	public Class160()
	{
		method_9(new List<Class164>());
		method_11(new List<Class164>());
	}
}
internal sealed class Class161
{
	[CompilerGenerated]
	private uint uint_0;

	[CompilerGenerated]
	private Class159 class159_0;

	[CompilerGenerated]
	private Interface2 interface2_0;

	[SpecialName]
	[CompilerGenerated]
	public void method_0(uint uint_1)
	{
		uint_0 = uint_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public Class159 method_1()
	{
		return class159_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_2(Class159 class159_1)
	{
		class159_0 = class159_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public Interface2 method_3()
	{
		return interface2_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_4(Interface2 interface2_1)
	{
		interface2_0 = interface2_1;
	}
}
internal sealed class Class162 : Interface2
{
	[CompilerGenerated]
	private ushort ushort_0;

	[CompilerGenerated]
	private byte byte_0;

	[CompilerGenerated]
	private byte byte_1;

	[CompilerGenerated]
	private uint uint_0;

	[CompilerGenerated]
	private uint uint_1;

	[CompilerGenerated]
	private uint uint_2;

	[CompilerGenerated]
	private uint uint_3;

	[CompilerGenerated]
	private uint uint_4;

	[CompilerGenerated]
	private uint uint_5;

	[CompilerGenerated]
	private ulong ulong_0;

	[CompilerGenerated]
	private uint uint_6;

	[CompilerGenerated]
	private uint uint_7;

	[CompilerGenerated]
	private ushort ushort_1;

	[CompilerGenerated]
	private ushort ushort_2;

	[CompilerGenerated]
	private ushort ushort_3;

	[CompilerGenerated]
	private ushort ushort_4;

	[CompilerGenerated]
	private ushort ushort_5;

	[CompilerGenerated]
	private ushort ushort_6;

	[CompilerGenerated]
	private uint uint_8;

	[CompilerGenerated]
	private uint uint_9;

	[CompilerGenerated]
	private uint uint_10;

	[CompilerGenerated]
	private uint uint_11;

	[CompilerGenerated]
	private Enum42 enum42_0;

	[CompilerGenerated]
	private Enum38 enum38_0;

	[CompilerGenerated]
	private ulong ulong_1;

	[CompilerGenerated]
	private ulong ulong_2;

	[CompilerGenerated]
	private ulong ulong_3;

	[CompilerGenerated]
	private ulong ulong_4;

	[CompilerGenerated]
	private uint uint_12;

	[CompilerGenerated]
	private uint uint_13;

	[CompilerGenerated]
	private Class157[] class157_0;

	[SpecialName]
	[CompilerGenerated]
	public ushort imethod_0()
	{
		return ushort_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void vmethod_0(ushort ushort_7)
	{
		ushort_0 = ushort_7;
	}

	[SpecialName]
	[CompilerGenerated]
	public byte imethod_1()
	{
		return byte_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_2(byte byte_2)
	{
		byte_0 = byte_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public byte imethod_3()
	{
		return byte_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_4(byte byte_2)
	{
		byte_1 = byte_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint imethod_5()
	{
		return uint_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_6(uint uint_14)
	{
		uint_0 = uint_14;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint imethod_7()
	{
		return uint_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_8(uint uint_14)
	{
		uint_1 = uint_14;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint imethod_9()
	{
		return uint_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_10(uint uint_14)
	{
		uint_2 = uint_14;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint imethod_11()
	{
		return uint_3;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_12(uint uint_14)
	{
		uint_3 = uint_14;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint imethod_13()
	{
		return uint_4;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_14(uint uint_14)
	{
		uint_4 = uint_14;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint imethod_15()
	{
		return uint_5;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_16(uint uint_14)
	{
		uint_5 = uint_14;
	}

	[SpecialName]
	[CompilerGenerated]
	public ulong imethod_17()
	{
		return ulong_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void vmethod_1(ulong ulong_5)
	{
		ulong_0 = ulong_5;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint imethod_18()
	{
		return uint_6;
	}

	[SpecialName]
	[CompilerGenerated]
	public void vmethod_2(uint uint_14)
	{
		uint_6 = uint_14;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint imethod_19()
	{
		return uint_7;
	}

	[SpecialName]
	[CompilerGenerated]
	public void vmethod_3(uint uint_14)
	{
		uint_7 = uint_14;
	}

	[SpecialName]
	[CompilerGenerated]
	public ushort imethod_20()
	{
		return ushort_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public void vmethod_4(ushort ushort_7)
	{
		ushort_1 = ushort_7;
	}

	[SpecialName]
	[CompilerGenerated]
	public ushort imethod_21()
	{
		return ushort_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public void vmethod_5(ushort ushort_7)
	{
		ushort_2 = ushort_7;
	}

	[SpecialName]
	[CompilerGenerated]
	public ushort imethod_22()
	{
		return ushort_3;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_23(ushort ushort_7)
	{
		ushort_3 = ushort_7;
	}

	[SpecialName]
	[CompilerGenerated]
	public ushort imethod_24()
	{
		return ushort_4;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_25(ushort ushort_7)
	{
		ushort_4 = ushort_7;
	}

	[SpecialName]
	[CompilerGenerated]
	public ushort imethod_26()
	{
		return ushort_5;
	}

	[SpecialName]
	[CompilerGenerated]
	public void vmethod_6(ushort ushort_7)
	{
		ushort_5 = ushort_7;
	}

	[SpecialName]
	[CompilerGenerated]
	public ushort imethod_27()
	{
		return ushort_6;
	}

	[SpecialName]
	[CompilerGenerated]
	public void vmethod_7(ushort ushort_7)
	{
		ushort_6 = ushort_7;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint imethod_28()
	{
		return uint_8;
	}

	[SpecialName]
	[CompilerGenerated]
	public void vmethod_8(uint uint_14)
	{
		uint_8 = uint_14;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint imethod_29()
	{
		return uint_9;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_30(uint uint_14)
	{
		uint_9 = uint_14;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint imethod_31()
	{
		return uint_10;
	}

	[SpecialName]
	[CompilerGenerated]
	public void vmethod_9(uint uint_14)
	{
		uint_10 = uint_14;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint imethod_32()
	{
		return uint_11;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_33(uint uint_14)
	{
		uint_11 = uint_14;
	}

	[SpecialName]
	[CompilerGenerated]
	public Enum42 imethod_34()
	{
		return enum42_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void vmethod_10(Enum42 enum42_1)
	{
		enum42_0 = enum42_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public Enum38 imethod_35()
	{
		return enum38_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_36(Enum38 enum38_1)
	{
		enum38_0 = enum38_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public ulong imethod_37()
	{
		return ulong_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_38(ulong ulong_5)
	{
		ulong_1 = ulong_5;
	}

	[SpecialName]
	[CompilerGenerated]
	public ulong imethod_39()
	{
		return ulong_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_40(ulong ulong_5)
	{
		ulong_2 = ulong_5;
	}

	[SpecialName]
	[CompilerGenerated]
	public ulong imethod_41()
	{
		return ulong_3;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_42(ulong ulong_5)
	{
		ulong_3 = ulong_5;
	}

	[SpecialName]
	[CompilerGenerated]
	public ulong imethod_43()
	{
		return ulong_4;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_44(ulong ulong_5)
	{
		ulong_4 = ulong_5;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint imethod_45()
	{
		return uint_12;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_46(uint uint_14)
	{
		uint_12 = uint_14;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint imethod_47()
	{
		return uint_13;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_48(uint uint_14)
	{
		uint_13 = uint_14;
	}

	[SpecialName]
	[CompilerGenerated]
	public Class157[] imethod_49()
	{
		return class157_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void vmethod_11(Class157[] class157_1)
	{
		class157_0 = class157_1;
	}

	public Class162()
	{
		vmethod_11(new Class157[16]);
	}
}
internal sealed class Class163 : Interface2
{
	[CompilerGenerated]
	private ushort ushort_0;

	[CompilerGenerated]
	private byte byte_0;

	[CompilerGenerated]
	private byte byte_1;

	[CompilerGenerated]
	private uint uint_0;

	[CompilerGenerated]
	private uint uint_1;

	[CompilerGenerated]
	private uint uint_2;

	[CompilerGenerated]
	private uint uint_3;

	[CompilerGenerated]
	private uint uint_4;

	[CompilerGenerated]
	private uint uint_5;

	[CompilerGenerated]
	private ulong ulong_0;

	[CompilerGenerated]
	private uint uint_6;

	[CompilerGenerated]
	private uint uint_7;

	[CompilerGenerated]
	private ushort ushort_1;

	[CompilerGenerated]
	private ushort ushort_2;

	[CompilerGenerated]
	private ushort ushort_3;

	[CompilerGenerated]
	private ushort ushort_4;

	[CompilerGenerated]
	private ushort ushort_5;

	[CompilerGenerated]
	private ushort ushort_6;

	[CompilerGenerated]
	private uint uint_8;

	[CompilerGenerated]
	private uint uint_9;

	[CompilerGenerated]
	private uint uint_10;

	[CompilerGenerated]
	private uint uint_11;

	[CompilerGenerated]
	private Enum42 enum42_0;

	[CompilerGenerated]
	private Enum38 enum38_0;

	[CompilerGenerated]
	private ulong ulong_1;

	[CompilerGenerated]
	private ulong ulong_2;

	[CompilerGenerated]
	private ulong ulong_3;

	[CompilerGenerated]
	private ulong ulong_4;

	[CompilerGenerated]
	private uint uint_12;

	[CompilerGenerated]
	private uint uint_13;

	[CompilerGenerated]
	private Class157[] class157_0;

	[SpecialName]
	[CompilerGenerated]
	public ushort imethod_0()
	{
		return ushort_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void vmethod_0(ushort ushort_7)
	{
		ushort_0 = ushort_7;
	}

	[SpecialName]
	[CompilerGenerated]
	public byte imethod_1()
	{
		return byte_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_2(byte byte_2)
	{
		byte_0 = byte_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public byte imethod_3()
	{
		return byte_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_4(byte byte_2)
	{
		byte_1 = byte_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint imethod_5()
	{
		return uint_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_6(uint uint_14)
	{
		uint_0 = uint_14;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint imethod_7()
	{
		return uint_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_8(uint uint_14)
	{
		uint_1 = uint_14;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint imethod_9()
	{
		return uint_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_10(uint uint_14)
	{
		uint_2 = uint_14;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint imethod_11()
	{
		return uint_3;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_12(uint uint_14)
	{
		uint_3 = uint_14;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint imethod_13()
	{
		return uint_4;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_14(uint uint_14)
	{
		uint_4 = uint_14;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint imethod_15()
	{
		return uint_5;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_16(uint uint_14)
	{
		uint_5 = uint_14;
	}

	[SpecialName]
	[CompilerGenerated]
	public ulong imethod_17()
	{
		return ulong_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void vmethod_1(ulong ulong_5)
	{
		ulong_0 = ulong_5;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint imethod_18()
	{
		return uint_6;
	}

	[SpecialName]
	[CompilerGenerated]
	public void vmethod_2(uint uint_14)
	{
		uint_6 = uint_14;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint imethod_19()
	{
		return uint_7;
	}

	[SpecialName]
	[CompilerGenerated]
	public void vmethod_3(uint uint_14)
	{
		uint_7 = uint_14;
	}

	[SpecialName]
	[CompilerGenerated]
	public ushort imethod_20()
	{
		return ushort_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public void vmethod_4(ushort ushort_7)
	{
		ushort_1 = ushort_7;
	}

	[SpecialName]
	[CompilerGenerated]
	public ushort imethod_21()
	{
		return ushort_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public void vmethod_5(ushort ushort_7)
	{
		ushort_2 = ushort_7;
	}

	[SpecialName]
	[CompilerGenerated]
	public ushort imethod_22()
	{
		return ushort_3;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_23(ushort ushort_7)
	{
		ushort_3 = ushort_7;
	}

	[SpecialName]
	[CompilerGenerated]
	public ushort imethod_24()
	{
		return ushort_4;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_25(ushort ushort_7)
	{
		ushort_4 = ushort_7;
	}

	[SpecialName]
	[CompilerGenerated]
	public ushort imethod_26()
	{
		return ushort_5;
	}

	[SpecialName]
	[CompilerGenerated]
	public void vmethod_6(ushort ushort_7)
	{
		ushort_5 = ushort_7;
	}

	[SpecialName]
	[CompilerGenerated]
	public ushort imethod_27()
	{
		return ushort_6;
	}

	[SpecialName]
	[CompilerGenerated]
	public void vmethod_7(ushort ushort_7)
	{
		ushort_6 = ushort_7;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint imethod_28()
	{
		return uint_8;
	}

	[SpecialName]
	[CompilerGenerated]
	public void vmethod_8(uint uint_14)
	{
		uint_8 = uint_14;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint imethod_29()
	{
		return uint_9;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_30(uint uint_14)
	{
		uint_9 = uint_14;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint imethod_31()
	{
		return uint_10;
	}

	[SpecialName]
	[CompilerGenerated]
	public void vmethod_9(uint uint_14)
	{
		uint_10 = uint_14;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint imethod_32()
	{
		return uint_11;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_33(uint uint_14)
	{
		uint_11 = uint_14;
	}

	[SpecialName]
	[CompilerGenerated]
	public Enum42 imethod_34()
	{
		return enum42_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void vmethod_10(Enum42 enum42_1)
	{
		enum42_0 = enum42_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public Enum38 imethod_35()
	{
		return enum38_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_36(Enum38 enum38_1)
	{
		enum38_0 = enum38_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public ulong imethod_37()
	{
		return ulong_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_38(ulong ulong_5)
	{
		ulong_1 = ulong_5;
	}

	[SpecialName]
	[CompilerGenerated]
	public ulong imethod_39()
	{
		return ulong_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_40(ulong ulong_5)
	{
		ulong_2 = ulong_5;
	}

	[SpecialName]
	[CompilerGenerated]
	public ulong imethod_41()
	{
		return ulong_3;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_42(ulong ulong_5)
	{
		ulong_3 = ulong_5;
	}

	[SpecialName]
	[CompilerGenerated]
	public ulong imethod_43()
	{
		return ulong_4;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_44(ulong ulong_5)
	{
		ulong_4 = ulong_5;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint imethod_45()
	{
		return uint_12;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_46(uint uint_14)
	{
		uint_12 = uint_14;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint imethod_47()
	{
		return uint_13;
	}

	[SpecialName]
	[CompilerGenerated]
	public void imethod_48(uint uint_14)
	{
		uint_13 = uint_14;
	}

	[SpecialName]
	[CompilerGenerated]
	public Class157[] imethod_49()
	{
		return class157_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void vmethod_11(Class157[] class157_1)
	{
		class157_0 = class157_1;
	}

	public Class163()
	{
		vmethod_11(new Class157[16]);
	}
}
public sealed class GClass5
{
	[CompilerGenerated]
	private string string_0;

	[CompilerGenerated]
	private uint uint_0;

	[CompilerGenerated]
	private uint uint_1;

	[CompilerGenerated]
	private uint uint_2;

	[CompilerGenerated]
	private uint uint_3;

	[CompilerGenerated]
	private uint uint_4;

	[CompilerGenerated]
	private uint uint_5;

	[CompilerGenerated]
	private ushort ushort_0;

	[CompilerGenerated]
	private ushort ushort_1;

	[CompilerGenerated]
	private Enum41 enum41_0;

	[SpecialName]
	[CompilerGenerated]
	public string method_0()
	{
		return string_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_1(string string_1)
	{
		string_0 = string_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint method_2()
	{
		return uint_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_3(uint uint_6)
	{
		uint_0 = uint_6;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint method_4()
	{
		return uint_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_5(uint uint_6)
	{
		uint_1 = uint_6;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint method_6()
	{
		return uint_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_7(uint uint_6)
	{
		uint_2 = uint_6;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint method_8()
	{
		return uint_3;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_9(uint uint_6)
	{
		uint_3 = uint_6;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint method_10()
	{
		return uint_4;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_11(uint uint_6)
	{
		uint_4 = uint_6;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint method_12()
	{
		return uint_5;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_13(uint uint_6)
	{
		uint_5 = uint_6;
	}

	[SpecialName]
	[CompilerGenerated]
	public ushort method_14()
	{
		return ushort_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_15(ushort ushort_2)
	{
		ushort_0 = ushort_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public ushort method_16()
	{
		return ushort_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_17(ushort ushort_2)
	{
		ushort_1 = ushort_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public Enum41 method_18()
	{
		return enum41_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_19(Enum41 enum41_1)
	{
		enum41_0 = enum41_1;
	}

	public GClass5()
	{
	}

	public GClass5(BinaryReader binaryReader_0)
	{
		byte[] ienumerable_ = smethod_0(binaryReader_0, 8);
		method_1(Class171.smethod_185((IEnumerable<byte>)ienumerable_));
		method_3(smethod_1(binaryReader_0));
		method_5(smethod_1(binaryReader_0));
		method_7(smethod_1(binaryReader_0));
		method_9(smethod_1(binaryReader_0));
		method_11(smethod_1(binaryReader_0));
		method_13(smethod_1(binaryReader_0));
		method_15(smethod_2(binaryReader_0));
		method_17(smethod_2(binaryReader_0));
		method_19((Enum41)smethod_1(binaryReader_0));
	}

	static byte[] smethod_0(BinaryReader binaryReader_0, int int_0)
	{
		return binaryReader_0.ReadBytes(int_0);
	}

	static uint smethod_1(BinaryReader binaryReader_0)
	{
		return binaryReader_0.ReadUInt32();
	}

	static ushort smethod_2(BinaryReader binaryReader_0)
	{
		return binaryReader_0.ReadUInt16();
	}
}
internal sealed class Class164
{
	[CompilerGenerated]
	private ulong ulong_0;

	[CompilerGenerated]
	private ushort ushort_0;

	[CompilerGenerated]
	private string string_0;

	[CompilerGenerated]
	private ushort ushort_1;

	[CompilerGenerated]
	private bool bool_0;

	[SpecialName]
	[CompilerGenerated]
	public ulong method_0()
	{
		return ulong_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_1(ulong ulong_1)
	{
		ulong_0 = ulong_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public ushort method_2()
	{
		return ushort_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_3(ushort ushort_2)
	{
		ushort_0 = ushort_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public string method_4()
	{
		return string_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_5(string string_1)
	{
		string_0 = string_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_6(ushort ushort_2)
	{
		ushort_1 = ushort_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool method_7()
	{
		return bool_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_8(bool bool_1)
	{
		bool_0 = bool_1;
	}
}
internal sealed class Class165
{
	internal Class154 class154_0;

	internal BinaryWriter binaryWriter_0;

	internal Stream stream_0;

	public Class165(Class154 class154_1)
	{
		class154_0 = class154_1;
	}

	internal void method_0()
	{
		foreach (GClass5 item in class154_0.method_8())
		{
			smethod_3(binaryWriter_0, smethod_2(smethod_0(), smethod_1(item.method_0(), 8, '\0')));
			smethod_4(binaryWriter_0, item.method_2());
			smethod_4(binaryWriter_0, item.method_4());
			smethod_4(binaryWriter_0, item.method_6());
			smethod_4(binaryWriter_0, item.method_8());
			smethod_4(binaryWriter_0, item.method_10());
			smethod_4(binaryWriter_0, item.method_12());
			smethod_5(binaryWriter_0, item.method_14());
			smethod_5(binaryWriter_0, item.method_16());
			smethod_4(binaryWriter_0, (uint)item.method_18());
		}
	}

	static Encoding smethod_0()
	{
		return Encoding.ASCII;
	}

	static string smethod_1(string string_0, int int_0, char char_0)
	{
		return string_0.PadRight(int_0, char_0);
	}

	static byte[] smethod_2(Encoding encoding_0, string string_0)
	{
		return encoding_0.GetBytes(string_0);
	}

	static void smethod_3(BinaryWriter binaryWriter_1, byte[] byte_0)
	{
		binaryWriter_1.Write(byte_0);
	}

	static void smethod_4(BinaryWriter binaryWriter_1, uint uint_0)
	{
		binaryWriter_1.Write(uint_0);
	}

	static void smethod_5(BinaryWriter binaryWriter_1, ushort ushort_0)
	{
		binaryWriter_1.Write(ushort_0);
	}
}
internal enum Enum40 : ushort
{
	const_0 = 0,
	const_1 = 332,
	const_2 = 354,
	const_3 = 358,
	const_4 = 360,
	const_5 = 361,
	const_6 = 388,
	const_7 = 418,
	const_8 = 419,
	const_9 = 420,
	const_10 = 422,
	const_11 = 424,
	const_12 = 448,
	const_13 = 450,
	const_14 = 452,
	const_15 = 467,
	const_16 = 496,
	const_17 = 497,
	const_18 = 512,
	const_19 = 614,
	const_20 = 644,
	const_21 = 870,
	const_22 = 1126,
	const_23 = 1312,
	const_24 = 3311,
	const_25 = 3772,
	const_26 = 34404,
	const_27 = 36929,
	const_28 = 49390
}
internal sealed class Class139 : Class137
{
	[CompilerGenerated]
	private uint uint_0;

	[CompilerGenerated]
	private uint uint_1;

	[SpecialName]
	[CompilerGenerated]
	public uint method_4()
	{
		return uint_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_5(uint uint_2)
	{
		uint_0 = uint_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint method_6()
	{
		return uint_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_7(uint uint_2)
	{
		uint_1 = uint_2;
	}

	public Class139(int int_1, uint uint_2, uint uint_3)
		: base(int_1)
	{
		method_5(uint_2);
		method_7(uint_3);
	}

	public Class139(string string_1, uint uint_2, uint uint_3)
		: base(string_1)
	{
		method_5(uint_2);
		method_7(uint_3);
	}
}
internal sealed class Class166
{
	internal long long_0;

	internal uint uint_0;

	internal Class5 class5_0;

	[CompilerGenerated]
	private Class138 class138_0;

	[SpecialName]
	[CompilerGenerated]
	public Class138 method_0()
	{
		return class138_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_1(Class138 class138_1)
	{
		class138_0 = class138_1;
	}

	internal Class166(Class5 class5_1, long long_1, uint uint_1)
	{
		class5_0 = class5_1;
		long_0 = long_1;
		uint_0 = uint_1;
		method_1(new Class138(Class178.smethod_0(10089), this, (long_0 <= 0L) ? (-1) : 0));
	}
}
[Flags]
internal enum Enum41 : uint
{
	flag_0 = 8u,
	flag_1 = 0x20u,
	flag_2 = 0x40u,
	flag_3 = 0x80u,
	flag_4 = 0x100u,
	flag_5 = 0x200u,
	flag_6 = 0x800u,
	flag_7 = 0x1000u,
	flag_8 = 0x4000u,
	flag_9 = 0x8000u,
	flag_10 = 0x20000u,
	flag_11 = 0x40000u,
	flag_12 = 0x80000u,
	flag_13 = 0x100000u,
	flag_14 = 0x200000u,
	flag_15 = 0x300000u,
	flag_16 = 0x400000u,
	flag_17 = 0x500000u,
	flag_18 = 0x600000u,
	flag_19 = 0x700000u,
	flag_20 = 0x800000u,
	flag_21 = 0x900000u,
	flag_22 = 0xA00000u,
	flag_23 = 0xB00000u,
	flag_24 = 0xC00000u,
	flag_25 = 0xD00000u,
	flag_26 = 0xE00000u,
	flag_27 = 0x1000000u,
	flag_28 = 0x2000000u,
	flag_29 = 0x4000000u,
	flag_30 = 0x8000000u,
	flag_31 = 0x10000000u,
	flag_32 = 0x20000000u,
	flag_33 = 0x40000000u,
	flag_34 = 0x80000000u
}
internal enum Enum42 : ushort
{
	const_0 = 0,
	const_1 = 1,
	const_2 = 2,
	const_3 = 3,
	const_4 = 5,
	const_5 = 7,
	const_6 = 8,
	const_7 = 9,
	const_8 = 10,
	const_9 = 11,
	const_10 = 12,
	const_11 = 13,
	const_12 = 14,
	const_13 = 16
}
internal sealed class Class167
{
	[CompilerGenerated]
	private ulong ulong_0;

	[CompilerGenerated]
	private ulong ulong_1;

	[CompilerGenerated]
	private ulong ulong_2;

	[CompilerGenerated]
	private ulong ulong_3;

	[CompilerGenerated]
	private uint uint_0;

	[CompilerGenerated]
	private uint uint_1;

	public List<ulong> list_0 = new List<ulong>();

	[SpecialName]
	[CompilerGenerated]
	public ulong method_0()
	{
		return ulong_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_1(ulong ulong_4)
	{
		ulong_0 = ulong_4;
	}

	[SpecialName]
	[CompilerGenerated]
	public ulong method_2()
	{
		return ulong_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_3(ulong ulong_4)
	{
		ulong_1 = ulong_4;
	}

	[SpecialName]
	[CompilerGenerated]
	public ulong method_4()
	{
		return ulong_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_5(ulong ulong_4)
	{
		ulong_2 = ulong_4;
	}

	[SpecialName]
	[CompilerGenerated]
	public ulong method_6()
	{
		return ulong_3;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_7(ulong ulong_4)
	{
		ulong_3 = ulong_4;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint method_8()
	{
		return uint_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_9(uint uint_2)
	{
		uint_0 = uint_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint method_10()
	{
		return uint_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_11(uint uint_2)
	{
		uint_1 = uint_2;
	}

	internal Class167(Class5 class5_0, Class154 class154_0)
	{
		method_1(Class171.smethod_19(class154_0) ? smethod_1((BinaryReader)class5_0) : smethod_0((BinaryReader)class5_0));
		method_3(Class171.smethod_19(class154_0) ? smethod_1((BinaryReader)class5_0) : smethod_0((BinaryReader)class5_0));
		method_5(Class171.smethod_19(class154_0) ? smethod_1((BinaryReader)class5_0) : smethod_0((BinaryReader)class5_0));
		method_7(Class171.smethod_19(class154_0) ? smethod_1((BinaryReader)class5_0) : smethod_0((BinaryReader)class5_0));
		method_9(smethod_1((BinaryReader)class5_0));
		method_11(smethod_1((BinaryReader)class5_0));
		long num = Class171.smethod_64(class154_0, method_6());
		if (num != -1L)
		{
			Class171.smethod_156(class5_0, num);
			ulong item;
			while ((item = ((!Class171.smethod_19(class154_0)) ? smethod_0((BinaryReader)class5_0) : smethod_1((BinaryReader)class5_0))) != 0L)
			{
				list_0.Add(item);
			}
		}
	}

	static ulong smethod_0(BinaryReader binaryReader_0)
	{
		return binaryReader_0.ReadUInt64();
	}

	static uint smethod_1(BinaryReader binaryReader_0)
	{
		return binaryReader_0.ReadUInt32();
	}
}
internal abstract class Class97 : Class96
{
	protected Class97(IntPtr intptr_2, IntPtr intptr_3, bool bool_2)
		: base(intptr_3, bool_2)
	{
		method_18(intptr_2);
	}

	[SpecialName]
	public virtual uint vmethod_7()
	{
		return method_21<uint>(2);
	}
}
internal abstract class Class96 : Class95
{
	protected internal sealed class Class168
	{
		public int int_0;

		public bool bool_0;

		internal Class168()
		{
		}
	}

	internal static Dictionary<Type, int[]> dictionary_0 = new Dictionary<Type, int[]>();

	internal static Dictionary<Type, int[]> dictionary_1 = new Dictionary<Type, int[]>();

	internal int[] int_1;

	private bool bool_1;

	protected Class96(int int_2, bool bool_2)
		: base(int_2)
	{
		bool_1 = bool_2;
		int_1 = (bool_2 ? dictionary_0[smethod_9((object)this)] : dictionary_1[smethod_9((object)this)]);
	}

	protected Class96(IntPtr intptr_2, bool bool_2)
		: base(intptr_2)
	{
		bool_1 = bool_2;
		int_1 = (bool_2 ? dictionary_0[smethod_9((object)this)] : dictionary_1[smethod_9((object)this)]);
	}

	protected static void smethod_6<T>(Class168[] class168_0)
	{
		smethod_8<T>(bool_2: true, class168_0);
	}

	protected static void smethod_7<T>(Class168[] class168_0)
	{
		smethod_8<T>(bool_2: false, class168_0);
	}

	private static void smethod_8<T>(bool bool_2, IList<Class168> ilist_0)
	{
		int[] array = new int[ilist_0.Count + 1];
		int num = 0;
		for (int i = 0; i < ilist_0.Count + 1; i++)
		{
			if (i < ilist_0.Count && !ilist_0[i].bool_0)
			{
				int num2 = ilist_0[i].int_0;
				int num3 = (bool_2 ? 4 : 8);
				if (num2 > num3)
				{
					num2 = num3;
				}
				int num4 = -num & (num2 - 1);
				if (num4 > 0)
				{
					num += num4;
				}
			}
			array[i] = num;
			if (i < ilist_0.Count)
			{
				num += ilist_0[i].int_0;
			}
		}
		Dictionary<Type, int[]> dictionary = (bool_2 ? dictionary_0 : dictionary_1);
		if (!dictionary.ContainsKey(smethod_10(typeof(T).TypeHandle)))
		{
			dictionary.Add(smethod_10(typeof(T).TypeHandle), array);
		}
		else
		{
			dictionary[smethod_10(typeof(T).TypeHandle)] = array;
		}
	}

	protected internal T method_21<T>(int int_2)
	{
		int num = int_1[int_2];
		if (bool_1 && (object)smethod_10(typeof(T).TypeHandle) == smethod_10(typeof(IntPtr).TypeHandle))
		{
			return (T)(object)(IntPtr)method_19<int>(num);
		}
		return method_19<T>(num);
	}

	protected void method_22<T>(int int_2, T gparam_0)
	{
		int num = int_1[int_2];
		if (bool_1 && (object)smethod_10(typeof(T).TypeHandle) == smethod_10(typeof(IntPtr).TypeHandle))
		{
			method_20((int)(IntPtr)(object)gparam_0, num);
		}
		else
		{
			method_20(gparam_0, num);
		}
	}

	static Type smethod_9(object object_0)
	{
		return object_0.GetType();
	}

	static Type smethod_10(RuntimeTypeHandle runtimeTypeHandle_0)
	{
		return Type.GetTypeFromHandle(runtimeTypeHandle_0);
	}
}
internal abstract class Class95 : Class82
{
	[CompilerGenerated]
	private IntPtr intptr_1;

	[SpecialName]
	[CompilerGenerated]
	public IntPtr method_17()
	{
		return intptr_1;
	}

	[SpecialName]
	[CompilerGenerated]
	protected internal void method_18(IntPtr intptr_2)
	{
		intptr_1 = intptr_2;
	}

	protected Class95(int int_1)
		: base(int_1)
	{
	}

	protected Class95(IntPtr intptr_2)
		: base(intptr_2)
	{
	}

	protected T method_19<T>(int int_1 = 0)
	{
		return method_11<T>(method_17().smethod_8(int_1));
	}

	protected void method_20<T>(T gparam_0, int int_1 = 0)
	{
		method_13(method_17().smethod_8(int_1), gparam_0);
	}
}
internal sealed class Class98 : Class97
{
	static Class98()
	{
		Class96.smethod_6<Class98>(new Class168[5]
		{
			Class171.smethod_311(smethod_11(typeof(Class104).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle))
		});
	}

	public Class98(IntPtr intptr_2, IntPtr intptr_3)
		: base(intptr_2, intptr_3, bool_2: true)
	{
	}

	static Type smethod_11(RuntimeTypeHandle runtimeTypeHandle_0)
	{
		return Type.GetTypeFromHandle(runtimeTypeHandle_0);
	}
}
internal sealed class Class99 : Class97
{
	static Class99()
	{
		Class96.smethod_7<Class99>(new Class168[5]
		{
			Class171.smethod_311(smethod_11(typeof(Class105).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(IntPtr).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle))
		});
	}

	public Class99(IntPtr intptr_2, IntPtr intptr_3)
		: base(intptr_2, intptr_3, bool_2: false)
	{
	}

	static Type smethod_11(RuntimeTypeHandle runtimeTypeHandle_0)
	{
		return Type.GetTypeFromHandle(runtimeTypeHandle_0);
	}
}
internal abstract class Class100 : Class96
{
	[SpecialName]
	public virtual IntPtr vmethod_7()
	{
		return method_21<IntPtr>(0);
	}

	[SpecialName]
	public virtual void vmethod_8(IntPtr intptr_2)
	{
		method_22(0, intptr_2);
	}

	[SpecialName]
	public virtual IntPtr vmethod_9()
	{
		return method_21<IntPtr>(1);
	}

	[SpecialName]
	public virtual void vmethod_10(IntPtr intptr_2)
	{
		method_22(1, intptr_2);
	}

	public abstract Class100 vmethod_11();

	public abstract Class100 vmethod_12();

	protected Class100(IntPtr intptr_2, IntPtr intptr_3, bool bool_2)
		: base(intptr_3, bool_2)
	{
		method_18(intptr_2);
	}
}
internal sealed class Class101 : Class100
{
	static Class101()
	{
		Class96.smethod_6<Class101>(new Class168[2]
		{
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle))
		});
	}

	internal Class101(IntPtr intptr_2, IntPtr intptr_3)
		: base(intptr_2, intptr_3, bool_2: true)
	{
	}

	public override Class100 vmethod_11()
	{
		if (!(vmethod_7() != IntPtr.Zero))
		{
			return null;
		}
		return new Class101(vmethod_7(), method_2());
	}

	public override Class100 vmethod_12()
	{
		if (!(vmethod_9() != IntPtr.Zero))
		{
			return null;
		}
		return new Class101(vmethod_9(), method_2());
	}

	static Type smethod_11(RuntimeTypeHandle runtimeTypeHandle_0)
	{
		return Type.GetTypeFromHandle(runtimeTypeHandle_0);
	}
}
internal sealed class Class102 : Class100
{
	static Class102()
	{
		Class96.smethod_7<Class102>(new Class168[2]
		{
			Class171.smethod_311(smethod_11(typeof(IntPtr).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(IntPtr).TypeHandle))
		});
	}

	internal Class102(IntPtr intptr_2, IntPtr intptr_3)
		: base(intptr_2, intptr_3, bool_2: false)
	{
	}

	public override Class100 vmethod_11()
	{
		if (!(vmethod_7() != IntPtr.Zero))
		{
			return null;
		}
		return new Class102(vmethod_7(), method_2());
	}

	public override Class100 vmethod_12()
	{
		if (!(vmethod_9() != IntPtr.Zero))
		{
			return null;
		}
		return new Class102(vmethod_9(), method_2());
	}

	static Type smethod_11(RuntimeTypeHandle runtimeTypeHandle_0)
	{
		return Type.GetTypeFromHandle(runtimeTypeHandle_0);
	}
}
internal abstract class Class103 : Class100
{
	public abstract Class106 vmethod_13();

	protected Class103(IntPtr intptr_2, IntPtr intptr_3, bool bool_2)
		: base(intptr_2, intptr_3, bool_2)
	{
	}
}
internal sealed class Class104 : Class103
{
	static Class104()
	{
		Class96.smethod_6<Class104>(new Class168[2]
		{
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle))
		});
	}

	internal Class104(IntPtr intptr_2, IntPtr intptr_3)
		: base(intptr_2, intptr_3, bool_2: true)
	{
	}

	public override Class106 vmethod_13()
	{
		if (!(vmethod_7() != IntPtr.Zero))
		{
			return null;
		}
		Class107 @class = new Class107(vmethod_7(), method_2());
		@class.method_7(method_6());
		return @class;
	}

	public override Class100 vmethod_11()
	{
		if (!(vmethod_7() != IntPtr.Zero))
		{
			return null;
		}
		Class101 @class = new Class101(vmethod_7(), method_2());
		@class.method_7(method_6());
		return @class;
	}

	public override Class100 vmethod_12()
	{
		if (!(vmethod_9() != IntPtr.Zero))
		{
			return null;
		}
		Class101 @class = new Class101(vmethod_9(), method_2());
		@class.method_7(method_6());
		return @class;
	}

	static Type smethod_11(RuntimeTypeHandle runtimeTypeHandle_0)
	{
		return Type.GetTypeFromHandle(runtimeTypeHandle_0);
	}
}
internal sealed class Class105 : Class103
{
	static Class105()
	{
		Class96.smethod_7<Class105>(new Class168[2]
		{
			Class171.smethod_311(smethod_11(typeof(IntPtr).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(IntPtr).TypeHandle))
		});
	}

	internal Class105(IntPtr intptr_2, IntPtr intptr_3)
		: base(intptr_2, intptr_3, bool_2: false)
	{
	}

	public override Class106 vmethod_13()
	{
		if (!(vmethod_7() != IntPtr.Zero))
		{
			return null;
		}
		Class108 @class = new Class108(vmethod_7(), method_2());
		@class.method_7(method_6());
		return @class;
	}

	public override Class100 vmethod_11()
	{
		if (!(vmethod_7() != IntPtr.Zero))
		{
			return null;
		}
		Class102 @class = new Class102(vmethod_7(), method_2());
		@class.method_7(method_6());
		return @class;
	}

	public override Class100 vmethod_12()
	{
		if (!(vmethod_9() != IntPtr.Zero))
		{
			return null;
		}
		Class102 @class = new Class102(vmethod_9(), method_2());
		@class.method_7(method_6());
		return @class;
	}

	static Type smethod_11(RuntimeTypeHandle runtimeTypeHandle_0)
	{
		return Type.GetTypeFromHandle(runtimeTypeHandle_0);
	}
}
internal abstract class Class106 : Class96
{
	protected Class106(IntPtr intptr_2, IntPtr intptr_3, bool bool_2)
		: base(intptr_3, bool_2)
	{
		method_18(intptr_2);
	}

	[SpecialName]
	public abstract Class103 vmethod_7();

	[SpecialName]
	public abstract Class103 vmethod_8();

	[SpecialName]
	public abstract Class103 vmethod_9();

	[SpecialName]
	public abstract IntPtr vmethod_10();

	[SpecialName]
	public abstract short vmethod_11();

	[SpecialName]
	public abstract Class100 vmethod_12();

	[SpecialName]
	public abstract IntPtr vmethod_13();

	public abstract Class97 vmethod_14();
}
internal sealed class Class107 : Class106
{
	static Class107()
	{
		Class96.smethod_6<Class107>(new Class168[16]
		{
			Class171.smethod_311(smethod_11(typeof(Class104).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(Class104).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(Class104).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(Class115).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(Class115).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(short).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(short).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(Class101).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(Class98).TypeHandle))
		});
	}

	internal Class107(IntPtr intptr_2, IntPtr intptr_3)
		: base(intptr_2, intptr_3, bool_2: true)
	{
	}

	[SpecialName]
	public override Class103 vmethod_7()
	{
		Class104 @class = new Class104(Class171.smethod_219((Class96)this, 0), method_2());
		@class.method_7(method_6());
		return @class;
	}

	[SpecialName]
	public override Class103 vmethod_8()
	{
		Class104 @class = new Class104(Class171.smethod_219((Class96)this, 1), method_2());
		@class.method_7(method_6());
		return @class;
	}

	[SpecialName]
	public override Class103 vmethod_9()
	{
		Class104 @class = new Class104(Class171.smethod_219((Class96)this, 2), method_2());
		@class.method_7(method_6());
		return @class;
	}

	[SpecialName]
	public override IntPtr vmethod_10()
	{
		return (IntPtr)method_21<uint>(3);
	}

	[SpecialName]
	public override short vmethod_11()
	{
		return method_21<short>(9);
	}

	[SpecialName]
	public override Class100 vmethod_12()
	{
		Class101 @class = new Class101(Class171.smethod_219((Class96)this, 11), method_2());
		@class.method_7(method_6());
		return @class;
	}

	[SpecialName]
	public override IntPtr vmethod_13()
	{
		return (IntPtr)method_21<uint>(15);
	}

	public override Class97 vmethod_14()
	{
		Class98 @class = new Class98(vmethod_13(), method_2());
		@class.method_7(method_6());
		return @class;
	}

	static Type smethod_11(RuntimeTypeHandle runtimeTypeHandle_0)
	{
		return Type.GetTypeFromHandle(runtimeTypeHandle_0);
	}
}
internal sealed class Class108 : Class106
{
	static Class108()
	{
		Class96.smethod_7<Class108>(new Class168[16]
		{
			Class171.smethod_311(smethod_11(typeof(Class105).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(Class105).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(Class105).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(IntPtr).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(IntPtr).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(Class116).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(Class116).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(short).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(short).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(Class102).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(IntPtr).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(IntPtr).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(Class99).TypeHandle))
		});
	}

	internal Class108(IntPtr intptr_2, IntPtr intptr_3)
		: base(intptr_2, intptr_3, bool_2: false)
	{
	}

	[SpecialName]
	public override Class103 vmethod_7()
	{
		Class105 @class = new Class105(Class171.smethod_219((Class96)this, 0), method_2());
		@class.method_7(method_6());
		return @class;
	}

	[SpecialName]
	public override Class103 vmethod_8()
	{
		Class105 @class = new Class105(Class171.smethod_219((Class96)this, 1), method_2());
		@class.method_7(method_6());
		return @class;
	}

	[SpecialName]
	public override Class103 vmethod_9()
	{
		Class105 @class = new Class105(Class171.smethod_219((Class96)this, 2), method_2());
		@class.method_7(method_6());
		return @class;
	}

	[SpecialName]
	public override IntPtr vmethod_10()
	{
		return method_21<IntPtr>(3);
	}

	[SpecialName]
	public override short vmethod_11()
	{
		return method_21<short>(9);
	}

	[SpecialName]
	public override Class100 vmethod_12()
	{
		Class102 @class = new Class102(Class171.smethod_219((Class96)this, 11), method_2());
		@class.method_7(method_6());
		return @class;
	}

	[SpecialName]
	public override IntPtr vmethod_13()
	{
		return method_21<IntPtr>(15);
	}

	public override Class97 vmethod_14()
	{
		Class99 @class = new Class99(vmethod_13(), method_2());
		@class.method_7(method_6());
		return @class;
	}

	static Type smethod_11(RuntimeTypeHandle runtimeTypeHandle_0)
	{
		return Type.GetTypeFromHandle(runtimeTypeHandle_0);
	}
}
internal abstract class Class109 : Class96
{
	protected Class109(IntPtr intptr_2, bool bool_2)
		: base(intptr_2, bool_2)
	{
	}

	[SpecialName]
	public abstract Class103 vmethod_7();
}
internal sealed class Class110 : Class109
{
	static Class110()
	{
		Class96.smethod_6<Class110>(new Class168[7]
		{
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(Class104).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(Class104).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(Class104).TypeHandle))
		});
	}

	internal Class110(IntPtr intptr_2, IntPtr intptr_3)
		: base(intptr_3, bool_2: true)
	{
		Class171.smethod_393(intptr_2, (Class109)this);
	}

	[SpecialName]
	public override Class103 vmethod_7()
	{
		Class104 @class = new Class104(Class171.smethod_219((Class96)this, 3), method_2());
		@class.method_7(method_6());
		return @class;
	}

	static Type smethod_11(RuntimeTypeHandle runtimeTypeHandle_0)
	{
		return Type.GetTypeFromHandle(runtimeTypeHandle_0);
	}
}
internal sealed class Class111 : Class109
{
	static Class111()
	{
		Class96.smethod_7<Class111>(new Class168[7]
		{
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(IntPtr).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(IntPtr).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(Class105).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(Class105).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(Class105).TypeHandle))
		});
	}

	internal Class111(IntPtr intptr_2, IntPtr intptr_3)
		: base(intptr_3, bool_2: false)
	{
		Class171.smethod_393(intptr_2, (Class109)this);
	}

	[SpecialName]
	public override Class103 vmethod_7()
	{
		Class105 @class = new Class105(Class171.smethod_219((Class96)this, 3), method_2());
		@class.method_7(method_6());
		return @class;
	}

	static Type smethod_11(RuntimeTypeHandle runtimeTypeHandle_0)
	{
		return Type.GetTypeFromHandle(runtimeTypeHandle_0);
	}
}
internal sealed class Class112 : Class96
{
	private static int int_2;

	static Class112()
	{
		int_2 = ((!Class127.bool_5) ? 1 : 2);
		Class96.smethod_6<Class112>(new Class168[3]
		{
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_192(smethod_11(typeof(uint).TypeHandle), int_2)
		});
	}

	public Class112(IntPtr intptr_2, IntPtr intptr_3)
		: base(intptr_3, bool_2: true)
	{
		method_18(intptr_2);
	}

	static Type smethod_11(RuntimeTypeHandle runtimeTypeHandle_0)
	{
		return Type.GetTypeFromHandle(runtimeTypeHandle_0);
	}
}
internal sealed class Class113 : Class96
{
	static Class113()
	{
		Class96.smethod_6<Class113>(new Class168[4]
		{
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle))
		});
	}

	public Class113(IntPtr intptr_2, IntPtr intptr_3)
		: base(intptr_3, bool_2: true)
	{
		method_18(intptr_2);
	}

	static Type smethod_11(RuntimeTypeHandle runtimeTypeHandle_0)
	{
		return Type.GetTypeFromHandle(runtimeTypeHandle_0);
	}
}
internal abstract class Class114 : Class96
{
}
internal sealed class Class115 : Class114
{
	static Class115()
	{
		Class96.smethod_6<Class115>(new Class168[3]
		{
			Class171.smethod_311(smethod_11(typeof(ushort).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(ushort).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle))
		});
	}

	static Type smethod_11(RuntimeTypeHandle runtimeTypeHandle_0)
	{
		return Type.GetTypeFromHandle(runtimeTypeHandle_0);
	}
}
internal sealed class Class116 : Class114
{
	static Class116()
	{
		Class96.smethod_7<Class116>(new Class168[3]
		{
			Class171.smethod_311(smethod_11(typeof(ushort).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(ushort).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(IntPtr).TypeHandle))
		});
	}

	static Type smethod_11(RuntimeTypeHandle runtimeTypeHandle_0)
	{
		return Type.GetTypeFromHandle(runtimeTypeHandle_0);
	}
}
internal abstract class Class117 : Class96
{
	protected internal GClass2 gclass2_0;

	internal Class117(GClass2 gclass2_1, bool bool_2)
		: base(gclass2_1.method_0(), bool_2)
	{
		gclass2_0 = gclass2_1;
	}

	[SpecialName]
	public abstract IntPtr vmethod_7();

	[SpecialName]
	public abstract IntPtr vmethod_8();

	public abstract Class109 vmethod_9();
}
internal sealed class Class118 : Class117
{
	static Class118()
	{
		Class96.smethod_7<Class118>(new Class168[65]
		{
			Class171.smethod_311(smethod_11(typeof(byte).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(byte).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(byte).TypeHandle)),
			Class171.smethod_186(smethod_11(typeof(byte).TypeHandle), 4),
			Class171.smethod_311(smethod_11(typeof(IntPtr).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(IntPtr).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(IntPtr).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(IntPtr).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(IntPtr).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(IntPtr).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(IntPtr).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(IntPtr).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(IntPtr).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(IntPtr).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(IntPtr).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(IntPtr).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(IntPtr).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(IntPtr).TypeHandle)),
			Class171.smethod_192(smethod_11(typeof(uint).TypeHandle), 2),
			Class171.smethod_311(smethod_11(typeof(IntPtr).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(IntPtr).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(IntPtr).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(IntPtr).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(IntPtr).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(IntPtr).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(long).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(IntPtr).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(IntPtr).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(IntPtr).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(IntPtr).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(IntPtr).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(IntPtr).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(IntPtr).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(IntPtr).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(IntPtr).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(ushort).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(ushort).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(IntPtr).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(IntPtr).TypeHandle)),
			Class171.smethod_192(smethod_11(typeof(IntPtr).TypeHandle), 30),
			Class171.smethod_311(smethod_11(typeof(IntPtr).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(IntPtr).TypeHandle)),
			Class171.smethod_192(smethod_11(typeof(uint).TypeHandle), 32),
			Class171.smethod_311(smethod_11(typeof(IntPtr).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(ulong).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(ulong).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(IntPtr).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(IntPtr).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(Class116).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(IntPtr).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(IntPtr).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(IntPtr).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(IntPtr).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(IntPtr).TypeHandle))
		});
	}

	public Class118(GClass2 gclass2_1)
		: base(gclass2_1, bool_2: false)
	{
		Class82.________________________________________();
	}

	public Class118(GClass2 gclass2_1, IntPtr intptr_2)
		: base(gclass2_1, bool_2: false)
	{
		method_3(intptr_2);
	}

	[SpecialName]
	public override IntPtr vmethod_7()
	{
		return method_21<IntPtr>(6);
	}

	[SpecialName]
	public override IntPtr vmethod_8()
	{
		return method_21<IntPtr>(17);
	}

	public override Class109 vmethod_9()
	{
		if (!(vmethod_7() != IntPtr.Zero))
		{
			return null;
		}
		Class111 @class = new Class111(vmethod_7(), method_2());
		@class.method_7(method_6());
		return @class;
	}

	static Type smethod_11(RuntimeTypeHandle runtimeTypeHandle_0)
	{
		return Type.GetTypeFromHandle(runtimeTypeHandle_0);
	}
}
internal sealed class Class119 : Class117
{
	static Class119()
	{
		Class96.smethod_6<Class119>(new Class168[65]
		{
			Class171.smethod_311(smethod_11(typeof(byte).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(byte).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(byte).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(byte).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_192(smethod_11(typeof(uint).TypeHandle), 2),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(ulong).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(long).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(ushort).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(ushort).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_192(smethod_11(typeof(uint).TypeHandle), 34),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_192(smethod_11(typeof(uint).TypeHandle), 32),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(ulong).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(ulong).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(Class115).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle)),
			Class171.smethod_311(smethod_11(typeof(uint).TypeHandle))
		});
	}

	public Class119(GClass2 gclass2_1)
		: base(gclass2_1, bool_2: true)
	{
		Class82.________________________________________();
	}

	public Class119(GClass2 gclass2_1, IntPtr intptr_2)
		: base(gclass2_1, bool_2: true)
	{
		method_3(intptr_2);
	}

	[SpecialName]
	public override IntPtr vmethod_7()
	{
		return (IntPtr)method_21<uint>(6);
	}

	[SpecialName]
	public override IntPtr vmethod_8()
	{
		return (IntPtr)method_21<uint>(17);
	}

	public override Class109 vmethod_9()
	{
		if (!(vmethod_7() != IntPtr.Zero))
		{
			return null;
		}
		Class110 @class = new Class110(vmethod_7(), method_2());
		@class.method_7(method_6());
		return @class;
	}

	static Type smethod_11(RuntimeTypeHandle runtimeTypeHandle_0)
	{
		return Type.GetTypeFromHandle(runtimeTypeHandle_0);
	}
}
internal interface Interface4
{
	IntPtr imethod_0(IntPtr intptr_0, int int_0);

	void imethod_1(IntPtr intptr_0, IntPtr intptr_1, IntPtr intptr_2, UIntPtr uintptr_0, out UIntPtr uintptr_1);

	bool imethod_2(IntPtr intptr_0, IntPtr intptr_1, IntPtr intptr_2, UIntPtr uintptr_0);

	bool imethod_3(IntPtr intptr_0, IntPtr intptr_1, long long_0, Class124.Enum34 enum34_0, out Class124.Enum34 enum34_1);

	IntPtr imethod_4(IntPtr intptr_0, IntPtr intptr_1, long long_0, Class124.Enum34 enum34_0);

	bool imethod_5(IntPtr intptr_0, IntPtr intptr_1, long long_0, Class124.Enum28 enum28_0);

	void imethod_6(IntPtr intptr_0);
}
[Flags]
internal enum Enum43
{
	flag_0 = 0,
	flag_1 = 1,
	flag_2 = 2,
	flag_3 = 4,
	flag_4 = 8
}
internal static class Class169
{
	internal struct Struct58
	{
		public uint uint_0;

		public uint uint_1;

		private uint uint_2;

		public uint uint_3;

		public uint uint_4;

		public uint uint_5;
	}

	internal struct Struct59
	{
		public uint uint_0;

		public uint uint_1;
	}

	internal struct Struct60
	{
		public uint uint_0;

		public uint uint_1;

		public uint uint_2;

		public uint uint_3;

		public uint uint_4;

		public uint uint_5;

		private uint uint_6;

		private uint uint_7;
	}

	internal struct Struct61
	{
		public uint uint_0;

		public uint uint_1;

		public uint uint_2;

		public uint uint_3;

		public uint uint_4;
	}

	internal struct Struct62
	{
		public uint uint_0;

		public uint uint_1;
	}

	internal struct Struct63
	{
		public uint uint_0;

		public uint uint_1;

		public uint uint_2;

		public uint uint_3;

		public uint uint_4;

		public uint uint_5;
	}

	internal struct Struct64
	{
		public uint uint_0;

		public uint uint_1;

		public uint uint_2;

		public uint uint_3;
	}

	internal struct Struct65
	{
		public uint uint_0;

		public uint uint_1;

		public uint uint_2;

		public uint uint_3;
	}

	internal struct Struct66
	{
		public uint uint_0;
	}

	internal struct Struct67
	{
		public uint uint_0;

		public uint uint_1;

		public uint uint_2;
	}

	internal struct Struct68
	{
		public uint uint_0;

		public uint uint_1;
	}

	[CompilerGenerated]
	internal sealed class Class170
	{
		public string string_0;

		internal bool method_0(KeyValuePair<string, List<string>> keyValuePair_0)
		{
			return smethod_0(string_0, keyValuePair_0.Key) != -1;
		}

		static int smethod_0(string string_1, string string_2)
		{
			return string_1.IndexOf(string_2);
		}
	}

	internal static Dictionary<string, List<string>> dictionary_0;

	static Class169()
	{
		dictionary_0 = new Dictionary<string, List<string>>();
		try
		{
			if (!Class127.bool_2)
			{
				return;
			}
			GClass2 gclass2_ = Class171.smethod_207();
			IntPtr intPtr = (Class171.smethod_419(gclass2_) ? ((Class117)Class171.smethod_250(gclass2_)) : ((Class117)Class171.smethod_364(gclass2_))).vmethod_8();
			if (intPtr == IntPtr.Zero || !Class171.smethod_183(intPtr))
			{
				return;
			}
			if (Class127.bool_7)
			{
				Class171.smethod_236(intPtr);
			}
			else if (!Class127.bool_6)
			{
				if (Class127.bool_2)
				{
					Class171.smethod_119(intPtr);
				}
			}
			else
			{
				Class171.smethod_341(intPtr);
			}
		}
		catch
		{
		}
	}

	internal static U[] smethod_0<T, U>(IntPtr intptr_0) where T : struct where U : struct
	{
		int num = smethod_1(typeof(T).TypeHandle).smethod_7();
		IntPtr intptr_ = intptr_0.smethod_8(num - 4);
		if (Class171.smethod_183(intptr_))
		{
			int num2 = smethod_2(intptr_);
			intptr_0 = intptr_0.smethod_8(num);
			int num3 = smethod_1(typeof(U).TypeHandle).smethod_7();
			U[] array = new U[num2];
			for (int i = 0; i < num2; i++)
			{
				IntPtr intptr_2 = intptr_0.smethod_8(num3 * i);
				if (Class171.smethod_183(intptr_2))
				{
					array[i] = (U)smethod_3(intptr_2, smethod_1(typeof(U).TypeHandle));
					continue;
				}
				return new U[0];
			}
			return array;
		}
		return new U[0];
	}

	static Type smethod_1(RuntimeTypeHandle runtimeTypeHandle_0)
	{
		return Type.GetTypeFromHandle(runtimeTypeHandle_0);
	}

	static int smethod_2(IntPtr intptr_0)
	{
		return Marshal.ReadInt32(intptr_0);
	}

	static object smethod_3(IntPtr intptr_0, Type type_0)
	{
		return Marshal.PtrToStructure(intptr_0, type_0);
	}
}
internal sealed class Class171
{
	static void smethod_0(GClass4 gclass4_0)
	{
		Class157 @class = gclass4_0.class154_0.method_6().method_3().imethod_49()[1];
		long num = smethod_134(gclass4_0.class154_0, @class.method_0());
		if (num == -1L)
		{
			return;
		}
		Stream stream = smethod_173(gclass4_0.class154_0);
		try
		{
			BinaryReader binaryReader = smethod_439(stream);
			try
			{
				smethod_440(stream, num);
				while (true)
				{
					uint num2 = smethod_441(binaryReader);
					smethod_440(stream, smethod_442(stream) + 8L);
					uint uint_ = smethod_441(binaryReader);
					uint num3 = smethod_441(binaryReader);
					if (num2 == 0 && num3 == 0)
					{
						break;
					}
					long num4 = smethod_134(gclass4_0.class154_0, uint_);
					if (num4 != -1L)
					{
						long long_ = smethod_442(stream);
						smethod_440(stream, num4);
						smethod_440(gclass4_0.class154_0.method_28(), num4);
						byte c;
						while ((c = smethod_445(binaryReader)) != 0)
						{
							smethod_444(gclass4_0.binaryWriter_0, (smethod_443(gclass4_0.random_0, 2) == 1) ? ((byte)char.ToUpper((char)c)) : ((byte)char.ToLower((char)c)));
						}
						smethod_440(stream, long_);
					}
				}
			}
			finally
			{
				if (binaryReader != null)
				{
					smethod_446((IDisposable)binaryReader);
				}
			}
		}
		finally
		{
			if (stream != null)
			{
				smethod_446((IDisposable)stream);
			}
		}
	}

	static long smethod_1(GClass4 gclass4_0, byte[] byte_0 = 0L, long long_0)
	{
		smethod_440(gclass4_0.class154_0.method_28(), long_0);
		long num = smethod_447(gclass4_0.class154_0.method_28()) - byte_0.Length;
		int num2 = 1048576;
		BinaryReader binaryReader_ = smethod_439(gclass4_0.class154_0.method_28());
		int num3;
		while (true)
		{
			if (smethod_442(gclass4_0.class154_0.method_28()) < num)
			{
				if (smethod_442(gclass4_0.class154_0.method_28()) + num2 >= smethod_447(gclass4_0.class154_0.method_28()))
				{
					num2 = (int)(smethod_447(gclass4_0.class154_0.method_28()) - smethod_442(gclass4_0.class154_0.method_28()));
				}
				num3 = smethod_122(smethod_448(binaryReader_, num2), byte_0, 0);
				if (num3 != -1)
				{
					break;
				}
				Stream stream_ = gclass4_0.class154_0.method_28();
				smethod_440(stream_, smethod_442(stream_) - (byte_0.Length - 1));
				continue;
			}
			return -1L;
		}
		return smethod_442(gclass4_0.class154_0.method_28()) - num2 + num3;
	}

	static bool smethod_2(GClass2 gclass2_0)
	{
		if (Class127.bool_0 && Class127.bool_3)
		{
			IntPtr intPtr = smethod_245(gclass2_0, Class127.bool_1 ? Class124.Enum32.flag_10 : Class124.Enum32.flag_9, bool_0: false, gclass2_0.method_0());
			if (!(intPtr == IntPtr.Zero))
			{
				if (!IsWow64Process(intPtr, out bool bool_))
				{
					smethod_27(gclass2_0, intPtr);
					return false;
				}
				gclass2_0.method_7(!bool_);
				smethod_27(gclass2_0, intPtr);
				return true;
			}
			return false;
		}
		return true;
	}

	static Class147 smethod_3(Class154 class154_0, Class5 class5_0)
	{
		Class157 @class = class154_0.method_6().method_3().imethod_49()[6];
		if (@class.method_0() != 0 && @class.method_2() != 0)
		{
			long num = smethod_134(class154_0, @class.method_0());
			if (num == -1L || !class5_0.imethod_0(num))
			{
				return null;
			}
			if (class5_0.imethod_0(num + @class.method_2()))
			{
				smethod_156(class5_0, num);
				return new Class147(class5_0);
			}
			return null;
		}
		return null;
	}

	static void smethod_4(Class10 class10_0, IntPtr intptr_0)
	{
		if (Class127.bool_2)
		{
			Class10.Struct5 @struct = default(Class10.Struct5);
			@struct.uint_0 = (uint)smethod_450(smethod_449(typeof(Class10.Struct5).TypeHandle));
			Class10.Struct5 struct5_ = @struct;
			ChangeWindowMessageFilterEx(intptr_0, 563u, Class10.Enum1.const_1, ref struct5_);
			ChangeWindowMessageFilterEx(intptr_0, 74u, Class10.Enum1.const_1, ref struct5_);
			ChangeWindowMessageFilterEx(intptr_0, 73u, Class10.Enum1.const_1, ref struct5_);
		}
		else if (Class127.bool_1)
		{
			ChangeWindowMessageFilter(563u, Class10.Enum2.const_0);
			ChangeWindowMessageFilter(74u, Class10.Enum2.const_0);
			ChangeWindowMessageFilter(73u, Class10.Enum2.const_0);
		}
		DragAcceptFiles(intptr_0, bool_0: true);
	}

	static TypeBuilder smethod_5(ModuleBuilder moduleBuilder_0)
	{
		TypeBuilder typeBuilder = smethod_452(moduleBuilder_0, smethod_451(smethod_418(), Class178.smethod_0(952), smethod_418()), TypeAttributes.NotPublic);
		int num = smethod_453(Class9.random_0, 2, 20);
		for (int i = 0; i < num; i++)
		{
			Type type_ = Class9.type_0[smethod_443(Class9.random_0, Class9.type_0.Length)];
			ILGenerator ilgenerator_ = smethod_455(smethod_454(typeBuilder, smethod_418(), MethodAttributes.Assembly | MethodAttributes.Static, type_, new Type[0]));
			if (smethod_456(type_, smethod_449(typeof(void).TypeHandle)))
			{
				LocalBuilder localBuilder_ = smethod_457(ilgenerator_, type_);
				smethod_458(ilgenerator_, OpCodes.Ldloca_S, localBuilder_);
				smethod_459(ilgenerator_, OpCodes.Initobj, type_);
				smethod_460(ilgenerator_, OpCodes.Ldloc_0);
			}
			int num2 = smethod_443(Class9.random_0, 5);
			for (int j = 0; j < num2; j++)
			{
				smethod_460(ilgenerator_, OpCodes.Nop);
			}
			smethod_460(ilgenerator_, OpCodes.Ret);
		}
		num = smethod_453(Class9.random_0, 2, 20);
		for (int k = 0; k < num; k++)
		{
			Type type_2 = Class9.type_0[smethod_443(Class9.random_0, Class9.type_0.Length)];
			if (!smethod_461(type_2, smethod_449(typeof(void).TypeHandle)))
			{
				smethod_462(typeBuilder, smethod_418(), type_2, FieldAttributes.Assembly | FieldAttributes.Static);
			}
			else
			{
				k--;
			}
		}
		return typeBuilder;
	}

	static void smethod_6(GForm0.Class21 class21_0)
	{
		smethod_171(class21_0.method_0());
		Class12.smethod_1();
	}

	static bool smethod_7(Class5 class5_0, uint uint_0, out Class162 class162_0)
	{
		class162_0 = null;
		if (uint_0 < 96)
		{
			return false;
		}
		long num = smethod_442(smethod_463((BinaryReader)class5_0));
		Class162 @class = new Class162();
		@class.vmethod_0(smethod_464((BinaryReader)class5_0));
		@class.imethod_2(smethod_445((BinaryReader)class5_0));
		@class.imethod_4(smethod_445((BinaryReader)class5_0));
		@class.imethod_6(smethod_441((BinaryReader)class5_0));
		@class.imethod_8(smethod_441((BinaryReader)class5_0));
		@class.imethod_10(smethod_441((BinaryReader)class5_0));
		@class.imethod_12(smethod_441((BinaryReader)class5_0));
		@class.imethod_14(smethod_441((BinaryReader)class5_0));
		@class.imethod_16(smethod_441((BinaryReader)class5_0));
		@class.vmethod_1(smethod_441((BinaryReader)class5_0));
		@class.vmethod_2(smethod_441((BinaryReader)class5_0));
		@class.vmethod_3(smethod_441((BinaryReader)class5_0));
		@class.vmethod_4(smethod_464((BinaryReader)class5_0));
		@class.vmethod_5(smethod_464((BinaryReader)class5_0));
		@class.imethod_23(smethod_464((BinaryReader)class5_0));
		@class.imethod_25(smethod_464((BinaryReader)class5_0));
		@class.vmethod_6(smethod_464((BinaryReader)class5_0));
		@class.vmethod_7(smethod_464((BinaryReader)class5_0));
		@class.vmethod_8(smethod_441((BinaryReader)class5_0));
		@class.imethod_30(smethod_441((BinaryReader)class5_0));
		@class.vmethod_9(smethod_441((BinaryReader)class5_0));
		@class.imethod_33(smethod_441((BinaryReader)class5_0));
		@class.vmethod_10((Enum42)smethod_464((BinaryReader)class5_0));
		@class.imethod_36((Enum38)smethod_464((BinaryReader)class5_0));
		@class.imethod_38(smethod_441((BinaryReader)class5_0));
		@class.imethod_40(smethod_441((BinaryReader)class5_0));
		@class.imethod_42(smethod_441((BinaryReader)class5_0));
		@class.imethod_44(smethod_441((BinaryReader)class5_0));
		@class.imethod_46(smethod_441((BinaryReader)class5_0));
		@class.imethod_48(smethod_441((BinaryReader)class5_0));
		class162_0 = @class;
		for (int i = 0; i < class162_0.imethod_49().Length; i++)
		{
			if ((uint)((int)(smethod_442(smethod_463((BinaryReader)class5_0)) - num) + 8) <= uint_0)
			{
				class162_0.imethod_49()[i] = new Class157(class5_0);
			}
			else
			{
				class162_0.imethod_49()[i] = new Class157();
			}
		}
		smethod_440(smethod_463((BinaryReader)class5_0), num + uint_0);
		return true;
	}

	static byte[] smethod_8(long long_0, Class154 class154_0 = -1L, long long_1)
	{
		long long_2 = smethod_442(class154_0.method_28());
		smethod_440(class154_0.method_28(), long_1);
		MemoryStream memoryStream = smethod_465();
		try
		{
			class154_0.method_28().smethod_5(memoryStream, (int)((long_0 == -1L) ? (smethod_447(class154_0.method_28()) - long_1) : long_0));
			smethod_440(class154_0.method_28(), long_2);
			return smethod_466(memoryStream);
		}
		finally
		{
			if (memoryStream != null)
			{
				smethod_446((IDisposable)memoryStream);
			}
		}
	}

	static IEnumerable<Class138> smethod_9(Class138 class138_0)
	{
		return new GClass4.Class136(-2)
		{
			class138_2 = class138_0
		};
	}

	static void smethod_10(GForm0 gform0_0)
	{
		GForm0.Class24 closure8_0 = new GForm0.Class24();
		closure8_0.gform0_0 = gform0_0;
		closure8_0.class21_0 = smethod_153(gform0_0);
		if (closure8_0.class21_0.Length == 0)
		{
			return;
		}
		smethod_467(gform0_0.timer_0);
		smethod_468((Control)gform0_0.button_5, bool_0: false);
		smethod_468((Control)gform0_0.button_7, bool_0: false);
		Class15 class15_ = Class12.class12_0.class15_0;
		if (Class127.bool_11)
		{
			Enum4 enum4_ = Class12.class12_0.class14_0.Enum4_0;
			if (enum4_ == Enum4.const_3 && !class15_.bool_0)
			{
				smethod_469((IWin32Window)gform0_0, Class178.smethod_0(10309), Class178.smethod_0(599), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				class15_.bool_0 = true;
			}
			else if (enum4_ == Enum4.const_4 && !class15_.bool_1)
			{
				smethod_469((IWin32Window)gform0_0, Class178.smethod_0(10647), Class178.smethod_0(599), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				class15_.bool_1 = true;
			}
		}
		closure8_0.enum3_0 = Class12.class12_0.class14_0.injectorScrambleOptions_0.Detect();
		if (closure8_0.enum3_0 != 0 && !class15_.bool_2)
		{
			smethod_469((IWin32Window)gform0_0, Class178.smethod_0(11141), Class178.smethod_0(599), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			class15_.bool_2 = true;
		}
		smethod_470((WaitCallback)delegate
		{
			GForm0.Class26 closure8_1 = new GForm0.Class26
			{
				class24_0 = closure8_0
			};
			smethod_208(closure8_0.gform0_0, Class12.class12_0.class14_0.int_1, Class178.smethod_0(3411));
			closure8_1.bool_0 = false;
			GForm0.Class21[] class21_ = closure8_0.class21_0;
			IntPtr intptr_ = default(IntPtr);
			foreach (GForm0.Class21 @class in class21_)
			{
				GForm0.Class25 closure8_2 = new GForm0.Class25
				{
					class26_0 = closure8_1
				};
				if (GForm0.Class24.smethod_0(smethod_238(@class)))
				{
					closure8_2.string_0 = GForm0.Class24.smethod_1(smethod_238(@class));
					GForm0.Class24.smethod_2((Control)closure8_0.gform0_0, (Delegate)(Action)delegate
					{
						GForm0.Class25.smethod_1((Control)closure8_2.class26_0.class24_0.gform0_0.label_1, GForm0.Class25.smethod_0(Class178.smethod_0(3602), closure8_2.string_0, Class178.smethod_0(1864)));
					});
					GForm0 gform0_ = closure8_0.gform0_0;
					string string_ = smethod_238(@class);
					Enum3 enum3_ = closure8_0.enum3_0;
					if (smethod_212(ref intptr_, gform0_, enum3_, string_))
					{
						closure8_2.class26_0.bool_0 = true;
					}
					if (closure8_2.class26_0.bool_0 && !GForm0.Class24.smethod_3(@class.method_0().string_1))
					{
						GForm0.Class24.smethod_2((Control)closure8_0.gform0_0, (Delegate)(Action)delegate
						{
							GForm0.Class25.smethod_1((Control)closure8_2.class26_0.class24_0.gform0_0.label_1, GForm0.Class25.smethod_0(Class178.smethod_0(3619), closure8_2.string_0, Class178.smethod_0(3656)));
						});
						try
						{
							closure8_2.class26_0.bool_0 = smethod_37(@class, intptr_, closure8_0.gform0_0);
						}
						catch (Exception exception_)
						{
							smethod_157(closure8_0.gform0_0, Class178.smethod_0(3464), exception_);
							closure8_2.class26_0.bool_0 = false;
						}
					}
					smethod_208(closure8_0.gform0_0, Class12.class12_0.class14_0.int_2, Class178.smethod_0(3533));
				}
			}
			GForm0.Class24.smethod_2((Control)closure8_0.gform0_0, (Delegate)(Action)delegate
			{
				GForm0 gform0_2 = closure8_1.class24_0.gform0_0;
				smethod_345(closure8_1.bool_0, gform0_2);
			});
		});
	}

	static Icon smethod_11(string string_0, Enum18 enum18_0)
	{
		Class122.Struct35 struct35_ = default(Class122.Struct35);
		Class122.Enum19 enum19_ = (Class122.Enum19)(0x110u | ((enum18_0 == Enum18.const_0) ? 1u : 0u));
		SHGetFileInfo(string_0, 128u, ref struct35_, (uint)smethod_471((object)struct35_), enum19_);
		try
		{
			Icon icon = smethod_472(struct35_.intptr_0);
			try
			{
				return (Icon)smethod_473(icon);
			}
			finally
			{
				if (icon != null)
				{
					smethod_446((IDisposable)icon);
				}
			}
		}
		catch (Exception)
		{
			return null;
		}
	}

	unsafe static int smethod_12(byte[] byte_0, byte[] byte_1, int int_0 = 0)
	{
		fixed (byte* ptr = byte_0)
		{
			int num = byte_1.Length;
			byte* ptr2 = ptr + int_0;
			fixed (byte* ptr4 = byte_1)
			{
				byte* ptr3 = ptr + byte_0.Length;
				byte[] array = new byte[65536];
				for (int num2 = num - 2; num2 >= 0; num2--)
				{
					ushort num3 = *(ushort*)(ptr4 + num2);
					while (array[num3] != 0)
					{
						num3++;
					}
					array[num3] = (byte)(num2 + 1);
				}
				byte* ptr5 = ptr2 + num - 2;
				int num4;
				for (num4 = num - 2 + 1; ptr5 <= ptr3 - num; ptr5 += num4)
				{
					ushort num5 = *(ushort*)ptr5;
					while (array[num5] != 0)
					{
						byte* ptr6 = ptr5 - (array[num5] - 1);
						int num6 = 0;
						while (true)
						{
							if (num6 < num)
							{
								if (ptr6[num6] != ptr4[num6])
								{
									break;
								}
								num6++;
								continue;
							}
							return (int)(ptr6 - ptr2 + int_0);
						}
						num5++;
					}
				}
				return smethod_151(byte_0, byte_1, int_0 + (int)(ptr5 - num4 + 1 - ptr2));
			}
		}
	}

	static IntPtr smethod_13(ref Class124.Struct54 struct54_0)
	{
		IntPtr intptr_ = smethod_474(smethod_449(typeof(Class124.Struct54).TypeHandle).smethod_7() + 16);
		intptr_ = intptr_.smethod_9(-intptr_.ToInt64() & 0xFL);
		Marshal.StructureToPtr((object)struct54_0, intptr_, fDeleteOld: false);
		return intptr_;
	}

	static int smethod_14(Class179.Class182 class182_0)
	{
		return 32768 - class182_0.int_1;
	}

	static void smethod_15(Class47 class47_0)
	{
		if (class47_0.bool_0)
		{
			smethod_82(class47_0.class53_0, Class49.class63_42);
			smethod_313(class47_0.class53_0, Class49.class63_42, Class49.class63_41);
			return;
		}
		if (class47_0.bool_1)
		{
			class47_0.class58_1 = smethod_48(class47_0.class53_0);
			class47_0.class53_0.struct18_0.uint_2 |= 8u;
			smethod_75(class47_0.class53_0, smethod_125(class47_0.class58_1, 0L), Class49.class63_41);
			Class53 class53_ = class47_0.class53_0;
			Class63 class63_ = Class49.class63_41;
			Class57 class57_ = smethod_369(4294967280u);
			smethod_23(class63_, class57_, class53_);
			smethod_411((byte)106, class47_0.class53_0);
			smethod_411((byte)51, class47_0.class53_0);
			smethod_411((byte)232, class47_0.class53_0);
			smethod_431(class47_0.class53_0, 0u);
			smethod_411((byte)131, class47_0.class53_0);
			smethod_411((byte)4, class47_0.class53_0);
			smethod_411((byte)36, class47_0.class53_0);
			smethod_411((byte)5, class47_0.class53_0);
			smethod_411((byte)203, class47_0.class53_0);
		}
		smethod_75(class47_0.class53_0, smethod_233(Class49.class63_57, 8L), Class49.class63_54);
		smethod_75(class47_0.class53_0, smethod_233(Class49.class63_57, 16L), Class49.class63_55);
		smethod_75(class47_0.class53_0, smethod_233(Class49.class63_57, 24L), Class49.class63_61);
		smethod_75(class47_0.class53_0, smethod_233(Class49.class63_57, 32L), Class49.class63_62);
	}

	static Class56.Struct12 smethod_16(Class56 class56_0)
	{
		return Class56.smethod_0<Class56.Struct6, Class56.Struct12>(class56_0.method_0());
	}

	unsafe static int smethod_17(int int_0, string string_0, string string_1, byte[] byte_0 = 0)
	{
		fixed (byte* ptr3 = byte_0)
		{
			fixed (string text = string_0)
			{
				char* ptr = (char*)(IntPtr)text;
				if (ptr != null)
				{
					ptr = (char*)((byte*)ptr + smethod_475());
				}
				fixed (string text2 = string_1)
				{
					char* ptr2 = (char*)(IntPtr)text2;
					if (ptr2 != null)
					{
						ptr2 = (char*)((byte*)ptr2 + smethod_475());
					}
					byte b = (byte)(*ptr);
					byte* ptr4 = ptr3 + int_0;
					byte* ptr5 = ptr3 + byte_0.Length - smethod_476(string_0);
					if (Class127.bool_0 && smethod_476(string_0) >= 8)
					{
						for (byte* ptr6 = ptr4; ptr6 < ptr5; ptr6 += 8)
						{
							ulong num = *(ulong*)ptr6;
							if ((num & 0xFFL) != b || !smethod_370(ptr2, ptr6, ptr))
							{
								if ((num & 0xFF00L) >> 8 != b || !smethod_370(ptr2, ptr6 + 1, ptr))
								{
									if ((num & 0xFF0000L) >> 16 != b || !smethod_370(ptr2, ptr6 + 2, ptr))
									{
										if ((num & 0xFF000000L) >> 24 != b || !smethod_370(ptr2, ptr6 + 3, ptr))
										{
											if ((num & 0xFF00000000L) >> 32 != b || !smethod_370(ptr2, ptr6 + 4, ptr))
											{
												if ((num & 0xFF0000000000L) >> 40 != b || !smethod_370(ptr2, ptr6 + 5, ptr))
												{
													if ((num & 0xFF000000000000L) >> 48 != b || !smethod_370(ptr2, ptr6 + 6, ptr))
													{
														if ((num & 0xFF00000000000000uL) >> 56 == b && smethod_370(ptr2, ptr6 + 7, ptr))
														{
															return (int)(ptr6 + 7 - ptr3);
														}
														continue;
													}
													return (int)(ptr6 + 6 - ptr3);
												}
												return (int)(ptr6 + 5 - ptr3);
											}
											return (int)(ptr6 + 4 - ptr3);
										}
										return (int)(ptr6 + 3 - ptr3);
									}
									return (int)(ptr6 + 2 - ptr3);
								}
								return (int)(ptr6 + 1 - ptr3);
							}
							return (int)(ptr6 - ptr3);
						}
					}
					else
					{
						for (byte* ptr7 = ptr4; ptr7 < ptr5; ptr7 += 4)
						{
							int num2 = *(int*)ptr7;
							if ((num2 & 0xFF) != b || !smethod_370(ptr2, ptr7, ptr))
							{
								if ((num2 & 0xFF00) >> 8 != b || !smethod_370(ptr2, ptr7 + 1, ptr))
								{
									if ((num2 & 0xFF0000) >> 16 != b || !smethod_370(ptr2, ptr7 + 2, ptr))
									{
										if ((num2 & 0xFF000000L) >> 24 == b && smethod_370(ptr2, ptr7 + 3, ptr))
										{
											return (int)(ptr7 + 3 - ptr3);
										}
										continue;
									}
									return (int)(ptr7 + 2 - ptr3);
								}
								return (int)(ptr7 + 1 - ptr3);
							}
							return (int)(ptr7 - ptr3);
						}
					}
				}
				text2 = null;
			}
		}
		return -1;
	}

	static int smethod_18(Type type_0)
	{
		if ((object)type_0 == smethod_449(typeof(char).TypeHandle))
		{
			return 2;
		}
		if (smethod_477(smethod_449(typeof(Enum).TypeHandle), type_0))
		{
			return smethod_450(smethod_478(type_0));
		}
		return smethod_450(type_0);
	}

	[DllImport("ntdll.dll")]
	static extern uint RtlDosApplyFileIsolationRedirection_Ustr(uint uint_0, ref Class124.Struct42 struct42_0, ref Class124.Struct42 struct42_1, ref Class124.Struct42 struct42_2, ref Class124.Struct42 struct42_3, ref IntPtr intptr_0, IntPtr intptr_1, UIntPtr uintptr_0, UIntPtr uintptr_1);

	static bool smethod_19(Class154 class154_0)
	{
		return class154_0.method_6().method_3().imethod_0() == 267;
	}

	static void smethod_20(Class53 class53_0)
	{
		if (!class53_0.method_0() && !Class49.bool_0)
		{
			throw smethod_479(Class178.smethod_0(11455));
		}
		smethod_31(class53_0, Enum7.const_466);
	}

	static List<Class79> smethod_21()
	{
		List<Class79> list = new List<Class79>();
		int num = 65536;
		IntPtr intPtr = smethod_474(65536);
		uint num2;
		int int_;
		while ((num2 = NtQuerySystemInformation(Class124.Enum24.const_5, intPtr, num, out int_)) == 3221225476u)
		{
			smethod_480(intPtr);
			num += 65536;
			intPtr = smethod_474(num);
		}
		if (num2 != 0)
		{
			return list;
		}
		IntPtr intptr_ = intPtr;
		while (true)
		{
			Class79 @class = new Class79();
			Class124.Struct38 struct38_ = (Class124.Struct38)smethod_481(intptr_, smethod_449(typeof(Class124.Struct38).TypeHandle));
			IntPtr intptr_2 = intptr_.smethod_8(smethod_449(typeof(Class124.Struct38).TypeHandle).smethod_7());
			for (int i = 0; i < struct38_.uint_1; i++)
			{
				Class124.Struct39 item = (Class124.Struct39)smethod_481(intptr_2, smethod_449(typeof(Class124.Struct39).TypeHandle));
				@class.method_2().Add(item);
				intptr_2 = intptr_2.smethod_8(smethod_449(typeof(Class124.Struct39).TypeHandle).smethod_7());
			}
			@class.method_1(struct38_);
			list.Add(@class);
			if (struct38_.uint_0 == 0)
			{
				break;
			}
			intptr_ = intptr_.smethod_9(struct38_.uint_0);
		}
		smethod_480(intPtr);
		return list;
	}

	static void smethod_22(Form0 form0_0)
	{
		form0_0.groupBox_0 = smethod_482();
		form0_0.button_0 = smethod_483();
		form0_0.textBox_0 = smethod_484();
		form0_0.comboBox_2 = smethod_485();
		form0_0.dataGridView_0 = smethod_486();
		form0_0.dataGridViewTextBoxColumn_0 = smethod_487();
		form0_0.dataGridViewTextBoxColumn_1 = smethod_487();
		form0_0.dataGridViewTextBoxColumn_2 = smethod_487();
		form0_0.label_2 = smethod_488();
		form0_0.comboBox_1 = smethod_485();
		form0_0.label_1 = smethod_488();
		form0_0.comboBox_0 = smethod_485();
		form0_0.label_0 = smethod_488();
		smethod_489((Control)form0_0.groupBox_0);
		smethod_490((ISupportInitialize)form0_0.dataGridView_0);
		smethod_491((Control)form0_0);
		smethod_493(smethod_492((Control)form0_0.groupBox_0), (Control)form0_0.button_0);
		smethod_493(smethod_492((Control)form0_0.groupBox_0), (Control)form0_0.textBox_0);
		smethod_493(smethod_492((Control)form0_0.groupBox_0), (Control)form0_0.comboBox_2);
		smethod_493(smethod_492((Control)form0_0.groupBox_0), (Control)form0_0.dataGridView_0);
		smethod_493(smethod_492((Control)form0_0.groupBox_0), (Control)form0_0.label_2);
		smethod_493(smethod_492((Control)form0_0.groupBox_0), (Control)form0_0.comboBox_1);
		smethod_493(smethod_492((Control)form0_0.groupBox_0), (Control)form0_0.label_1);
		smethod_493(smethod_492((Control)form0_0.groupBox_0), (Control)form0_0.comboBox_0);
		smethod_493(smethod_492((Control)form0_0.groupBox_0), (Control)form0_0.label_0);
		form0_0.groupBox_0.Location = new Point(12, 12);
		form0_0.groupBox_0.Name = Class178.smethod_0(11520);
		form0_0.groupBox_0.Size = new Size(246, 256);
		form0_0.groupBox_0.TabIndex = 0;
		form0_0.groupBox_0.TabStop = false;
		form0_0.groupBox_0.Text = Class178.smethod_0(11541);
		form0_0.button_0.Location = new Point(188, 227);
		form0_0.button_0.Name = Class178.smethod_0(11562);
		form0_0.button_0.Size = new Size(51, 23);
		form0_0.button_0.TabIndex = 8;
		form0_0.button_0.Text = Class178.smethod_0(11575);
		form0_0.button_0.UseVisualStyleBackColor = true;
		form0_0.button_0.Click += new EventHandler(form0_0.method_7);
		form0_0.textBox_0.Location = new Point(92, 228);
		form0_0.textBox_0.Name = Class178.smethod_0(11580);
		form0_0.textBox_0.Size = new Size(90, 22);
		form0_0.textBox_0.TabIndex = 7;
		form0_0.comboBox_2.DropDownStyle = ComboBoxStyle.DropDownList;
		form0_0.comboBox_2.FormattingEnabled = true;
		form0_0.comboBox_2.Location = new Point(10, 229);
		form0_0.comboBox_2.Name = Class178.smethod_0(11601);
		form0_0.comboBox_2.Size = new Size(76, 21);
		form0_0.comboBox_2.TabIndex = 6;
		form0_0.dataGridView_0.AllowUserToAddRows = false;
		form0_0.dataGridView_0.AllowUserToResizeColumns = false;
		form0_0.dataGridView_0.AllowUserToResizeRows = false;
		form0_0.dataGridView_0.BackgroundColor = Color.White;
		form0_0.dataGridView_0.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		form0_0.dataGridView_0.Columns.AddRange(form0_0.dataGridViewTextBoxColumn_0, form0_0.dataGridViewTextBoxColumn_1, form0_0.dataGridViewTextBoxColumn_2);
		form0_0.dataGridView_0.Location = new Point(10, 124);
		form0_0.dataGridView_0.MultiSelect = false;
		form0_0.dataGridView_0.Name = Class178.smethod_0(11626);
		form0_0.dataGridView_0.ReadOnly = true;
		form0_0.dataGridView_0.RowHeadersVisible = false;
		form0_0.dataGridView_0.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
		form0_0.dataGridView_0.Size = new Size(229, 99);
		form0_0.dataGridView_0.TabIndex = 5;
		form0_0.dataGridView_0.RowsAdded += new DataGridViewRowsAddedEventHandler(form0_0.method_8);
		form0_0.dataGridView_0.RowsRemoved += new DataGridViewRowsRemovedEventHandler(form0_0.method_9);
		form0_0.dataGridViewTextBoxColumn_0.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
		form0_0.dataGridViewTextBoxColumn_0.HeaderText = Class178.smethod_0(394);
		form0_0.dataGridViewTextBoxColumn_0.Name = Class178.smethod_0(11651);
		form0_0.dataGridViewTextBoxColumn_0.ReadOnly = true;
		form0_0.dataGridViewTextBoxColumn_0.Width = 19;
		form0_0.dataGridViewTextBoxColumn_1.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
		form0_0.dataGridViewTextBoxColumn_1.HeaderText = Class178.smethod_0(11668);
		form0_0.dataGridViewTextBoxColumn_1.Name = Class178.smethod_0(11677);
		form0_0.dataGridViewTextBoxColumn_1.ReadOnly = true;
		form0_0.dataGridViewTextBoxColumn_1.Width = 55;
		form0_0.dataGridViewTextBoxColumn_2.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
		form0_0.dataGridViewTextBoxColumn_2.HeaderText = Class178.smethod_0(11694);
		form0_0.dataGridViewTextBoxColumn_2.Name = Class178.smethod_0(11703);
		form0_0.dataGridViewTextBoxColumn_2.ReadOnly = true;
		form0_0.label_2.AutoSize = true;
		form0_0.label_2.Location = new Point(7, 108);
		form0_0.label_2.Name = Class178.smethod_0(11720);
		form0_0.label_2.Size = new Size(126, 13);
		form0_0.label_2.TabIndex = 4;
		form0_0.label_2.Text = Class178.smethod_0(11741);
		form0_0.comboBox_1.DropDownStyle = ComboBoxStyle.DropDownList;
		form0_0.comboBox_1.FormattingEnabled = true;
		form0_0.comboBox_1.Location = new Point(10, 80);
		form0_0.comboBox_1.Name = Class178.smethod_0(11770);
		form0_0.comboBox_1.Size = new Size(229, 21);
		form0_0.comboBox_1.TabIndex = 3;
		form0_0.comboBox_1.SelectedIndexChanged += new EventHandler(form0_0.method_6);
		form0_0.label_1.AutoSize = true;
		form0_0.label_1.Location = new Point(7, 64);
		form0_0.label_1.Name = Class178.smethod_0(11799);
		form0_0.label_1.Size = new Size(109, 13);
		form0_0.label_1.TabIndex = 2;
		form0_0.label_1.Text = Class178.smethod_0(11832);
		form0_0.comboBox_0.DropDownStyle = ComboBoxStyle.DropDownList;
		form0_0.comboBox_0.FormattingEnabled = true;
		form0_0.comboBox_0.Location = new Point(10, 37);
		form0_0.comboBox_0.Name = Class178.smethod_0(11861);
		form0_0.comboBox_0.Size = new Size(229, 21);
		form0_0.comboBox_0.TabIndex = 1;
		form0_0.comboBox_0.SelectedIndexChanged += new EventHandler(form0_0.method_5);
		form0_0.label_0.AutoSize = true;
		form0_0.label_0.Location = new Point(7, 21);
		form0_0.label_0.Name = Class178.smethod_0(11894);
		form0_0.label_0.Size = new Size(137, 13);
		form0_0.label_0.TabIndex = 0;
		form0_0.label_0.Text = Class178.smethod_0(11923);
		form0_0.AutoScaleDimensions = new SizeF(6f, 13f);
		form0_0.AutoScaleMode = AutoScaleMode.Font;
		form0_0.ClientSize = new Size(270, 280);
		form0_0.Controls.Add(form0_0.groupBox_0);
		form0_0.Font = new Font(Class178.smethod_0(11956), 8.25f);
		form0_0.FormBorderStyle = FormBorderStyle.FixedToolWindow;
		form0_0.MaximizeBox = false;
		form0_0.MinimizeBox = false;
		form0_0.Name = Class178.smethod_0(11969);
		form0_0.StartPosition = FormStartPosition.CenterParent;
		form0_0.Text = Class178.smethod_0(12006);
		form0_0.Load += new EventHandler(form0_0.method_4);
		form0_0.groupBox_0.ResumeLayout(performLayout: false);
		form0_0.groupBox_0.PerformLayout();
		((ISupportInitialize)form0_0.dataGridView_0).EndInit();
		form0_0.ResumeLayout(performLayout: false);
	}

	static void smethod_23(Class63 class63_0, Class57 class57_0, Class53 class53_0)
	{
		smethod_136(class53_0, Enum7.const_10, (Class56)class63_0, (Class56)class57_0);
	}

	static Class148 smethod_24(Class154 class154_0, Class5 class5_0)
	{
		Class157 @class = class154_0.method_6().method_3().imethod_49()[1];
		if (@class.method_0() != 0 && @class.method_2() != 0)
		{
			long num = smethod_134(class154_0, @class.method_0());
			if (num != -1L && class5_0.imethod_0(num))
			{
				if (class5_0.imethod_0(num + @class.method_2()))
				{
					smethod_156(class5_0, num);
					return new Class148(class5_0, class154_0);
				}
				return null;
			}
			return null;
		}
		return null;
	}

	static void smethod_25(Form5 form5_0)
	{
		smethod_495(smethod_494(form5_0.dataGridView_0));
		GClass2[] array = smethod_154();
		foreach (GClass2 gClass in array)
		{
			Icon icon = smethod_11(gClass.method_4(), Enum18.const_1);
			Bitmap bitmap = ((icon == null) ? smethod_496(22, 22) : smethod_100(icon));
			int int_ = smethod_498(smethod_494(form5_0.dataGridView_0), new object[2]
			{
				bitmap,
				smethod_497(Class178.smethod_0(12039), (object)gClass.method_0(), (object)gClass.method_2())
			});
			smethod_500((DataGridViewBand)smethod_499(smethod_494(form5_0.dataGridView_0), int_), (object)gClass);
		}
		bool bool_ = smethod_501(smethod_494(form5_0.dataGridView_0)) > 0;
		smethod_468((Control)form5_0.button_2, bool_);
		smethod_502((DataGridViewBand)smethod_499(smethod_494(form5_0.dataGridView_0), 0), bool_);
	}

	static bool smethod_26(Class89 class89_0, Class89.Class172 class172_0)
	{
		byte[] array = Class89.smethod_7(class172_0.method_0());
		if (array == null)
		{
			return true;
		}
		GClass1 gClass = smethod_42(class89_0.method_19())[Class178.smethod_0(8503)];
		if (gClass == null)
		{
			return true;
		}
		IntPtr intPtr = smethod_221(gClass, Class178.smethod_0(12056), bool_0: false);
		if (!(intPtr == IntPtr.Zero))
		{
			string string_ = smethod_504();
			smethod_505(string_, array);
			IntPtr intPtr2 = smethod_174((Class82)class89_0, 4096L, Class124.Enum34.flag_2);
			if (intPtr2 == IntPtr.Zero)
			{
				smethod_506(string_);
				return smethod_127(class89_0, (Exception)smethod_507(Class178.smethod_0(12146)));
			}
			Class53 @class = new Class53();
			Class47 class2 = new Class47(@class, class89_0.method_19());
			Class58 class58_ = smethod_48(@class);
			smethod_15(class2);
			smethod_54(class2, new Class57(intPtr), CallingConvention.StdCall, new object[1] { smethod_84(class2, class58_) });
			class2.method_4<IntPtr>();
			smethod_222(class2, -1);
			smethod_223(class2);
			if (!smethod_419(class89_0.method_19()))
			{
				Class124.Struct51 gparam_ = default(Class124.Struct51);
				gparam_.int_0 = smethod_449(typeof(Class124.Struct51).TypeHandle).smethod_7();
				gparam_.intptr_0 = intPtr2.smethod_8(smethod_247(@class));
				smethod_315(@class, smethod_510(smethod_508(), smethod_509(string_, Class178.smethod_0(12219))));
				smethod_223(class2);
				smethod_36(@class, class58_);
				@class.method_2(gparam_);
			}
			else
			{
				Class124.Struct50 gparam_2 = default(Class124.Struct50);
				gparam_2.int_0 = smethod_449(typeof(Class124.Struct50).TypeHandle).smethod_7();
				gparam_2.uint_1 = (uint)((int)intPtr2 + smethod_247(@class));
				smethod_315(@class, smethod_510(smethod_508(), smethod_509(string_, Class178.smethod_0(12219))));
				smethod_223(class2);
				smethod_36(@class, class58_);
				@class.method_2(gparam_2);
			}
			class172_0.method_13(class89_0.method_22<IntPtr>(class2, intPtr2));
			return true;
		}
		return smethod_127(class89_0, (Exception)smethod_503(Class178.smethod_0(12077)));
	}

	static bool smethod_27(GClass2 gclass2_0, IntPtr intptr_0)
	{
		if (gclass2_0.method_10() != intptr_0)
		{
			return CloseHandle(intptr_0);
		}
		return true;
	}

	static void smethod_28()
	{
		try
		{
			smethod_321();
		}
		catch (Exception)
		{
		}
	}

	static void smethod_29(Form3 form3_0, string string_0, string string_1, string string_2)
	{
		form3_0.string_0 = string_0;
		form3_0.string_1 = string_1;
		form3_0.string_2 = string_2;
		form3_0.bool_0 = true;
	}

	static IntPtr[] smethod_30(GClass2 gclass2_0 = false, bool bool_0)
	{
		if (bool_0 && (!Class127.bool_0 || (Class127.bool_0 && !Class127.bool_1)))
		{
			return new IntPtr[0];
		}
		IntPtr intPtr = smethod_245(gclass2_0, Class124.Enum32.flag_4 | Class124.Enum32.flag_9, bool_0: false, gclass2_0.method_0());
		if (!(intPtr == IntPtr.Zero))
		{
			IntPtr[] array = new IntPtr[0];
			uint uint_;
			if (!Class127.bool_1)
			{
				if (!EnumProcessModules(intPtr, array, 0u, out uint_))
				{
					return array;
				}
				array = new IntPtr[(int)(uint_ / IntPtr.Size)];
				EnumProcessModules(intPtr, array, uint_, out uint_);
			}
			else
			{
				if (!EnumProcessModulesEx(intPtr, array, 0u, out uint_, (!bool_0) ? 1u : 2u))
				{
					return array;
				}
				array = new IntPtr[(int)(uint_ / IntPtr.Size)];
				EnumProcessModulesEx(intPtr, array, uint_, out uint_, (!bool_0) ? 1u : 2u);
			}
			smethod_27(gclass2_0, intPtr);
			return array;
		}
		return new IntPtr[0];
	}

	static void smethod_31(Class53 class53_0, Enum7 enum7_0)
	{
		if (Class49.bool_0)
		{
			Class52.smethod_11()(ref class53_0.struct18_0, enum7_0);
		}
		else
		{
			Class52.smethod_4()(ref class53_0.struct18_0, enum7_0);
		}
	}

	static void smethod_32(Enum12 enum12_0, Class58 class58_0 = 0u, Class53 class53_0)
	{
		smethod_251(class58_0, enum12_0, class53_0, Enum7.const_225);
	}

	static uint smethod_33(IEnumerable<GClass4.Class132> ienumerable_0, uint uint_0)
	{
		IEnumerator<GClass4.Class132> enumerator = ienumerable_0.Skip(1).GetEnumerator();
		try
		{
			while (smethod_511((IEnumerator)enumerator))
			{
				GClass4.Class132 current = enumerator.Current;
				if (uint_0 >= current.method_5().method_4() && uint_0 < current.method_5().method_4() + current.method_5().method_2())
				{
					uint num = uint_0 - current.method_5().method_4();
					return current.method_3().method_4() + num + current.method_0();
				}
			}
			return uint_0;
		}
		finally
		{
			if (enumerator != null)
			{
				smethod_446((IDisposable)enumerator);
			}
		}
	}

	static bool smethod_34(string string_0)
	{
		if (!OpenProcessToken(GetCurrentProcess_1(), 40u, out IntPtr intptr_))
		{
			return false;
		}
		if (LookupPrivilegeValue((string)null, string_0, out Class121.Struct34 struct34_))
		{
			Class121.Struct33 @struct = default(Class121.Struct33);
			@struct.uint_0 = 1u;
			@struct.struct34_0 = struct34_;
			@struct.uint_1 = 2u;
			Class121.Struct33 struct33_ = @struct;
			bool result = AdjustTokenPrivileges(intptr_, bool_0: false, ref struct33_, 0u, IntPtr.Zero, IntPtr.Zero);
			CloseHandle(intptr_);
			return result;
		}
		CloseHandle(intptr_);
		return false;
	}

	unsafe static int smethod_35(byte[] byte_0, string string_0, string string_1, int int_0 = 0)
	{
		if (int_0 < byte_0.Length && smethod_476(string_0) == smethod_476(string_1) && int_0 + smethod_476(string_0) <= byte_0.Length)
		{
			fixed (byte* ptr3 = byte_0)
			{
				fixed (string text = string_0)
				{
					char* ptr = (char*)(IntPtr)text;
					if (ptr != null)
					{
						ptr = (char*)((byte*)ptr + smethod_475());
					}
					fixed (string text2 = string_1)
					{
						char* ptr2 = (char*)(IntPtr)text2;
						if (ptr2 != null)
						{
							ptr2 = (char*)((byte*)ptr2 + smethod_475());
						}
						byte* ptr4 = ptr3 + int_0;
						byte* ptr5 = ptr3 + byte_0.Length;
						byte* ptr6 = (byte*)ptr;
						byte* ptr7 = (byte*)(ptr + smethod_476(string_0));
						byte* ptr8 = (byte*)ptr2;
						for (; ptr4 != ptr5; ptr4++)
						{
							byte* ptr9 = ptr4;
							byte* ptr10 = ptr6;
							byte* ptr11 = ptr8;
							while (*ptr9 == *ptr10 || *ptr11 == 63)
							{
								ptr9++;
								ptr10 += 2;
								ptr11 += 2;
								if (ptr10 != ptr7)
								{
									if (ptr9 == ptr5)
									{
										return -1;
									}
									continue;
								}
								return (int)(ptr4 - ptr3);
							}
						}
					}
				}
			}
			return -1;
		}
		return -1;
	}

	static void smethod_36(Class53 class53_0, Class58 class58_0)
	{
		if (Class49.bool_0)
		{
			Class52.smethod_49()(ref class53_0.struct18_0, class58_0);
		}
		else
		{
			Class52.smethod_47()(ref class53_0.struct18_0, class58_0);
		}
	}

	static bool smethod_37(GForm0.Class21 class21_0, IntPtr intptr_0, GForm0 gform0_0)
	{
		GForm0.Class22 closure8_0 = new GForm0.Class22();
		closure8_0.class21_0 = class21_0;
		if (smethod_297(gform0_0.gclass2_0))
		{
			throw smethod_479(Class178.smethod_0(12224));
		}
		FileStream fileStream = smethod_512(smethod_238(closure8_0.class21_0), FileMode.Open, FileAccess.Read, FileShare.Read);
		Class152 class2;
		try
		{
			Class154 @class = Class6.smethod_3<Class8>(fileStream, smethod_238(closure8_0.class21_0));
			try
			{
				if (@class.method_14() == null)
				{
					throw smethod_513(Class178.smethod_0(12277));
				}
				class2 = @class.method_14().list_1.FirstOrDefault((Class152 class152_0) => GForm0.Class22.smethod_0(class152_0.method_4(), closure8_0.class21_0.method_0().string_1));
				if (class2 == null)
				{
					throw smethod_503(smethod_451(Class178.smethod_0(12358), closure8_0.class21_0.method_0().string_1, Class178.smethod_0(9428)));
				}
			}
			finally
			{
				if (@class != null)
				{
					smethod_446((IDisposable)@class);
				}
			}
		}
		finally
		{
			if (fileStream != null)
			{
				smethod_446((IDisposable)fileStream);
			}
		}
		IntPtr intptr_ = intptr_0.smethod_9(class2.method_6());
		if (closure8_0.class21_0.method_0().list_0 == null)
		{
			closure8_0.class21_0.method_0().list_0 = new List<Class17>();
		}
		object[] array = closure8_0.class21_0.method_0().list_0.Select(new Func<Class17, object>(Class171.smethod_137)).ToArray();
		Class53 class3 = new Class53();
		Class47 class47_ = new Class47(class3, gform0_0.gclass2_0);
		List<Class58> list = new List<Class58>();
		List<object> list2 = new List<object>();
		for (int i = 0; i < array.Length; i++)
		{
			if (!(array[i] is string))
			{
				if (smethod_419(gform0_0.gclass2_0) && closure8_0.class21_0.method_0().list_0[i].enum5_0 == Enum5.QWORD)
				{
					long num = (long)array[i];
					list2.Add(((ulong)num & 0xFFFFFFFFuL).smethod_0());
					list2.Add(((ulong)(num & -4294967296L) >> 32).smethod_0());
				}
				else
				{
					list2.Add(array[i].smethod_0());
				}
			}
			else
			{
				Class58 class4 = smethod_48(class3);
				list.Add(class4);
				list2.Add(smethod_84(class47_, class4));
			}
		}
		smethod_15(class47_);
		smethod_54(class47_, new Class57(intptr_), closure8_0.class21_0.method_0().callingConvention_0, list2.ToArray());
		smethod_222(class47_, -1);
		int num2 = 0;
		for (int j = 0; j < array.Length; j++)
		{
			if (array[j] is string string_)
			{
				smethod_223(class47_);
				smethod_36(class3, list[num2++]);
				if (closure8_0.class21_0.method_0().list_0[j].enum5_0 == Enum5.LPCSTR)
				{
					smethod_315(class3, smethod_510(smethod_514(), string_));
					smethod_411((byte)0, class3);
				}
				else
				{
					smethod_315(class3, smethod_510(smethod_508(), string_));
					smethod_105((ushort)0, class3);
				}
			}
		}
		Class91 class5 = new Class91(gform0_0.gclass2_0);
		try
		{
			return smethod_139(class5, class3);
		}
		finally
		{
			if (class5 != null)
			{
				smethod_446((IDisposable)class5);
			}
		}
	}

	static void smethod_38(List<GClass4.Class132> list_0, GClass4 gclass4_0)
	{
		if (gclass4_0.class154_0.method_14() != null)
		{
			smethod_440(gclass4_0.class154_0.method_28(), smethod_134(gclass4_0.class154_0, gclass4_0.class154_0.method_14().method_11()));
			BinaryReader binaryReader_ = smethod_439(gclass4_0.class154_0.method_28());
			BinaryWriter binaryWriter_ = smethod_515(gclass4_0.class154_0.method_28());
			for (int i = 0; i < gclass4_0.class154_0.method_14().method_7(); i++)
			{
				uint uint_ = smethod_441(binaryReader_);
				Stream stream_ = gclass4_0.class154_0.method_28();
				smethod_440(stream_, smethod_442(stream_) - 4L);
				smethod_516(binaryWriter_, smethod_33((IEnumerable<GClass4.Class132>)list_0, uint_));
			}
			smethod_440(gclass4_0.class154_0.method_28(), smethod_134(gclass4_0.class154_0, gclass4_0.class154_0.method_14().method_13()));
			for (int j = 0; j < gclass4_0.class154_0.method_14().method_9(); j++)
			{
				uint uint_2 = smethod_441(binaryReader_);
				Stream stream_2 = gclass4_0.class154_0.method_28();
				smethod_440(stream_2, smethod_442(stream_2) - 4L);
				smethod_516(binaryWriter_, smethod_33((IEnumerable<GClass4.Class132>)list_0, uint_2));
			}
			smethod_440(gclass4_0.class154_0.method_28(), smethod_134(gclass4_0.class154_0, gclass4_0.class154_0.method_6().method_3().imethod_49()[0].method_0()) + 28L);
			smethod_516(binaryWriter_, smethod_33((IEnumerable<GClass4.Class132>)list_0, gclass4_0.class154_0.method_14().method_11()));
			smethod_516(binaryWriter_, smethod_33((IEnumerable<GClass4.Class132>)list_0, gclass4_0.class154_0.method_14().method_13()));
			smethod_516(binaryWriter_, smethod_33((IEnumerable<GClass4.Class132>)list_0, gclass4_0.class154_0.method_14().method_15()));
		}
	}

	static void smethod_39(Class63 class63_0, Class47 class47_0, Class47.Enum6 enum6_0)
	{
		Class63[] array = new Class63[2]
		{
			Class49.class63_38,
			Class49.class63_39
		};
		if (enum6_0 < Class47.Enum6.const_2)
		{
			smethod_313(class47_0.class53_0, array[(int)enum6_0], class63_0);
		}
		else
		{
			smethod_82(class47_0.class53_0, class63_0);
		}
	}

	static bool smethod_40(int int_0, string string_0, byte[] byte_0, string string_1 = 0)
	{
		if (int_0 + smethod_476(string_0) > byte_0.Length)
		{
			return false;
		}
		int num = 0;
		while (true)
		{
			if (num < smethod_476(string_0))
			{
				if (byte_0[int_0 + num] != smethod_517(string_0, num) && smethod_517(string_1, num) != '?')
				{
					break;
				}
				num++;
				continue;
			}
			return true;
		}
		return false;
	}

	static void smethod_41(GClass5 gclass5_0, GClass4 gclass4_0)
	{
		MemoryStream memoryStream = smethod_465();
		byte[] array;
		try
		{
			BinaryWriter binaryWriter = smethod_515((Stream)memoryStream);
			try
			{
				smethod_518(binaryWriter, 1396986706);
				smethod_518(binaryWriter, smethod_519(gclass4_0.random_0));
				smethod_518(binaryWriter, smethod_519(gclass4_0.random_0));
				smethod_518(binaryWriter, smethod_519(gclass4_0.random_0));
				smethod_518(binaryWriter, smethod_519(gclass4_0.random_0));
				smethod_518(binaryWriter, smethod_519(gclass4_0.random_0));
				smethod_520(binaryWriter, smethod_510(smethod_514(), smethod_509(smethod_420(gclass4_0), Class178.smethod_0(12219))));
				array = smethod_466(memoryStream);
			}
			finally
			{
				if (binaryWriter != null)
				{
					smethod_446((IDisposable)binaryWriter);
				}
			}
		}
		finally
		{
			if (memoryStream != null)
			{
				smethod_446((IDisposable)memoryStream);
			}
		}
		smethod_440(gclass4_0.class154_0.method_28(), (long)gclass5_0.method_8());
		smethod_518(gclass4_0.binaryWriter_0, 0);
		smethod_516(gclass4_0.binaryWriter_0, gclass4_0.random_0.smethod_0());
		smethod_518(gclass4_0.binaryWriter_0, 0);
		smethod_518(gclass4_0.binaryWriter_0, 2);
		smethod_518(gclass4_0.binaryWriter_0, array.Length);
		smethod_516(gclass4_0.binaryWriter_0, gclass5_0.method_4() + 32);
		smethod_516(gclass4_0.binaryWriter_0, gclass5_0.method_8() + 32);
		smethod_518(gclass4_0.binaryWriter_0, 0);
		smethod_520(gclass4_0.binaryWriter_0, array);
		gclass4_0.class154_0.method_6().method_3().imethod_49()[6].method_1(gclass5_0.method_4());
		gclass4_0.class154_0.method_6().method_3().imethod_49()[6].method_3(28u);
		gclass5_0.method_19(gclass5_0.method_18() & ~Enum41.flag_28);
	}

	static Class69 smethod_42(GClass2 gclass2_0)
	{
		Class69 @class = new Class69(gclass2_0);
		IntPtr[] array;
		if (!gclass2_0.bool_2)
		{
			array = smethod_30(gclass2_0, bool_0: false);
			foreach (IntPtr intptr_ in array)
			{
				GClass1 gClass = new GClass1(gclass2_0, @class, intptr_, bool_2: true);
				if (smethod_241(gClass))
				{
					@class.Add(gClass);
				}
			}
			@class.AddRange(gclass2_0.list_1.Where((GClass1 gclass1_0) => gclass1_0.method_10()));
		}
		array = smethod_30(gclass2_0, bool_0: true);
		foreach (IntPtr intptr_2 in array)
		{
			GClass1 gClass2 = new GClass1(gclass2_0, @class, intptr_2, bool_2: false);
			if (smethod_241(gClass2))
			{
				@class.Add(gClass2);
			}
		}
		@class.AddRange(gclass2_0.list_1.Where((GClass1 gclass1_0) => smethod_109(gclass1_0)));
		return @class;
	}

	static void smethod_43(Class148.Class150 class150_0)
	{
		class150_0.int_0 = -1;
		if (class150_0.ienumerator_0 != null)
		{
			smethod_446((IDisposable)class150_0.ienumerator_0);
		}
	}

	[DllImport("psapi.dll")]
	static extern uint GetModuleBaseName(IntPtr intptr_0, IntPtr intptr_1, StringBuilder stringBuilder_0, int int_0);

	[DllImport("ntdll.dll", SetLastError = true)]
	static extern uint NtQueryInformationProcess(IntPtr intptr_0, Class124.Enum26 enum26_0, out Class124.Struct44 struct44_0, int int_0, out int int_1);

	static int smethod_44(Class179.Stream1 stream1_0)
	{
		return smethod_430(stream1_0) | (smethod_430(stream1_0) << 16);
	}

	[DllImport("kernel32.dll", SetLastError = true)]
	static extern bool WriteProcessMemory(IntPtr intptr_0, IntPtr intptr_1, IntPtr intptr_2, UIntPtr uintptr_0, out UIntPtr uintptr_1);

	static GClass2 smethod_45()
	{
		Form5 form = new Form5();
		if (smethod_521((Form)form) == DialogResult.OK)
		{
			return form.method_0();
		}
		return null;
	}

	static void smethod_46(GClass4 gclass4_0)
	{
		if (gclass4_0.class154_0.method_4().method_0() == 64)
		{
			return;
		}
		int num = 24 + gclass4_0.class154_0.method_6().method_1().method_10() + gclass4_0.class154_0.method_8().Count * 40;
		Stream stream = smethod_259(gclass4_0.class154_0, (long)gclass4_0.class154_0.method_4().method_0(), num);
		byte[] byte_;
		try
		{
			BinaryReader binaryReader = smethod_439(stream);
			try
			{
				byte_ = smethod_448(binaryReader, num);
			}
			finally
			{
				if (binaryReader != null)
				{
					smethod_446((IDisposable)binaryReader);
				}
			}
		}
		finally
		{
			if (stream != null)
			{
				smethod_446((IDisposable)stream);
			}
		}
		smethod_372(gclass4_0, 64L, gclass4_0.class154_0.method_4().method_0() - 64 + num);
		smethod_440(gclass4_0.class154_0.method_28(), 64L);
		smethod_520(gclass4_0.binaryWriter_0, byte_);
		gclass4_0.class154_0.method_4().method_1(64u);
	}

	static GClass2 smethod_47(int int_0)
	{
		GClass2 gClass = new GClass2((uint)int_0);
		if (smethod_102(gClass))
		{
			return gClass;
		}
		return null;
	}

	[DllImport("kernel32.dll")]
	static extern IntPtr GetCurrentProcess();

	static Class58 smethod_48(Class53 class53_0)
	{
		Class58 @class = new Class58();
		if (Class49.bool_0)
		{
			Class52.smethod_45()(ref class53_0.struct18_0, @class);
		}
		else
		{
			Class52.smethod_43()(ref class53_0.struct18_0, @class);
		}
		return @class;
	}

	static bool smethod_49(Class56 class56_0, Class56 class56_1)
	{
		return !smethod_323(class56_0, class56_1);
	}

	static void smethod_50(Form3 form3_0, string string_0, string string_1)
	{
		form3_0.string_0 = string_0;
		form3_0.string_1 = string_1;
		form3_0.bool_0 = false;
	}

	[DllImport("kernel32.dll", SetLastError = true)]
	static extern bool ReadProcessMemory(IntPtr intptr_0, IntPtr intptr_1, IntPtr intptr_2, UIntPtr uintptr_0, out UIntPtr uintptr_1);

	static Class54 smethod_51()
	{
		return new Class55(Class54.delegate41_0());
	}

	static void smethod_52(Class53 class53_0, ushort ushort_0)
	{
		smethod_303(2L, (object)ushort_0, class53_0);
	}

	static void smethod_53(Class53 class53_0)
	{
		if (!class53_0.method_0() && Class49.bool_0)
		{
			throw smethod_479(Class178.smethod_0(12411));
		}
		smethod_31(class53_0, Enum7.const_422);
	}

	static void smethod_54(Class47 class47_0, Class57 class57_0, CallingConvention callingConvention_0, object[] object_0)
	{
		smethod_83(object_0, callingConvention_0, (Class56)class57_0, class47_0);
	}

	static void smethod_55(Class53 class53_0)
	{
		if (!class53_0.method_0() && Class49.bool_0)
		{
			throw smethod_479(Class178.smethod_0(12411));
		}
		smethod_31(class53_0, Enum7.const_420);
	}

	static void smethod_56(List<GClass4.Class132> list_0, GClass4 gclass4_0)
	{
		if (gclass4_0.class154_0.method_23() == null)
		{
			return;
		}
		BinaryWriter binaryWriter_ = smethod_515(gclass4_0.class154_0.method_28());
		BinaryReader binaryReader_ = smethod_439(gclass4_0.class154_0.method_28());
		long num = smethod_134(gclass4_0.class154_0, gclass4_0.class154_0.method_6().method_3().imethod_49()[2].method_0());
		IEnumerator<Class138> enumerator = smethod_9(gclass4_0.class154_0.method_23().method_0()).GetEnumerator();
		try
		{
			while (smethod_511((IEnumerator)enumerator))
			{
				Class138 current = enumerator.Current;
				smethod_440(gclass4_0.class154_0.method_28(), num + current.long_0);
				Stream stream_ = gclass4_0.class154_0.method_28();
				smethod_440(stream_, smethod_442(stream_) + 12L);
				ushort num2 = smethod_464(binaryReader_);
				ushort num3 = smethod_464(binaryReader_);
				long num4 = smethod_442(gclass4_0.class154_0.method_28());
				for (int i = 0; i < num2 + num3; i++)
				{
					smethod_440(gclass4_0.class154_0.method_28(), num4 + i * 8);
					Stream stream_2 = gclass4_0.class154_0.method_28();
					smethod_440(stream_2, smethod_442(stream_2) + 4L);
					uint num5 = smethod_441(binaryReader_);
					if ((num5 & 0x80000000u) == 0)
					{
						smethod_440(gclass4_0.class154_0.method_28(), num + num5);
						uint uint_ = smethod_441(binaryReader_);
						Stream stream_3 = gclass4_0.class154_0.method_28();
						smethod_440(stream_3, smethod_442(stream_3) - 4L);
						uint uint_2;
						current.method_4()[i].method_5(uint_2 = smethod_33((IEnumerable<GClass4.Class132>)list_0, uint_));
						smethod_516(binaryWriter_, uint_2);
					}
				}
			}
		}
		finally
		{
			if (enumerator != null)
			{
				smethod_446((IDisposable)enumerator);
			}
		}
	}

	static void smethod_57(Class56.Struct13 struct13_0, Class56 class56_0)
	{
		class56_0.method_1(Class56.smethod_0<Class56.Struct13, Class56.Struct6>(struct13_0));
	}

	static void smethod_58(GClass4 gclass4_0, Stream stream_0)
	{
		smethod_310(stream_0, gclass4_0.class154_0);
	}

	static Class57 smethod_59(sbyte sbyte_0)
	{
		return new Class57((IntPtr)sbyte_0);
	}

	[DllImport("advapi32.dll", SetLastError = true)]
	static extern bool OpenProcessToken(IntPtr intptr_0, uint uint_0, out IntPtr intptr_1);

	static int smethod_60(Class179.Class181 class181_0, int int_0)
	{
		if (class181_0.int_2 < int_0)
		{
			if (class181_0.int_0 == class181_0.int_1)
			{
				return -1;
			}
			class181_0.uint_0 |= (uint)(((class181_0.byte_0[class181_0.int_0++] & 0xFF) | ((class181_0.byte_0[class181_0.int_0++] & 0xFF) << 8)) << class181_0.int_2);
			class181_0.int_2 += 16;
		}
		return (int)(class181_0.uint_0 & ((1 << int_0) - 1));
	}

	[DllImport("psapi.dll")]
	static extern uint GetModuleFileNameEx(IntPtr intptr_0, IntPtr intptr_1, StringBuilder stringBuilder_0, int int_0);

	static IntPtr smethod_61(Class53 class53_0, Class84 class84_0)
	{
		return smethod_435(IntPtr.Zero, class53_0, class84_0);
	}

	static Class179.Class183 smethod_62(Class179.Class184 class184_0)
	{
		byte[] array = new byte[class184_0.int_4];
		smethod_522((Array)class184_0.byte_1, class184_0.int_3, (Array)array, 0, class184_0.int_4);
		return new Class179.Class183(array);
	}

	static Class179.Class183 smethod_63(Class179.Class184 class184_0)
	{
		byte[] array = new byte[class184_0.int_3];
		smethod_522((Array)class184_0.byte_1, 0, (Array)array, 0, class184_0.int_3);
		return new Class179.Class183(array);
	}

	static long smethod_64(Class154 class154_0, ulong ulong_0)
	{
		if (ulong_0 < class154_0.method_6().method_3().imethod_17())
		{
			return -1L;
		}
		return smethod_134(class154_0, (uint)(ulong_0 - class154_0.method_6().method_3().imethod_17()));
	}

	static int smethod_65(Class179.Class181 class181_0, byte[] byte_0, int int_0, int int_1)
	{
		int num = 0;
		while (class181_0.int_2 > 0 && int_1 > 0)
		{
			byte_0[int_0++] = (byte)class181_0.uint_0;
			class181_0.uint_0 >>= 8;
			class181_0.int_2 -= 8;
			int_1--;
			num++;
		}
		if (int_1 != 0)
		{
			int num2 = class181_0.int_1 - class181_0.int_0;
			if (int_1 > num2)
			{
				int_1 = num2;
			}
			smethod_522((Array)class181_0.byte_0, class181_0.int_0, (Array)byte_0, int_0, int_1);
			class181_0.int_0 += int_1;
			if (((uint)(class181_0.int_0 - class181_0.int_1) & (true ? 1u : 0u)) != 0)
			{
				class181_0.uint_0 = class181_0.byte_0[class181_0.int_0++] & 0xFFu;
				class181_0.int_2 = 8;
			}
			return num + int_1;
		}
		return num;
	}

	static IEnumerable<int> smethod_66(GClass2 gclass2_0)
	{
		IntPtr intPtr = CreateToolhelp32Snapshot(Class124.Enum27.flag_2, gclass2_0.method_0());
		if (intPtr == IntPtr.Zero)
		{
			return new int[0];
		}
		Class124.Struct43 @struct = default(Class124.Struct43);
		@struct.uint_0 = (uint)smethod_449(typeof(Class124.Struct43).TypeHandle).smethod_7();
		Class124.Struct43 struct43_ = @struct;
		if (Thread32First(intPtr, ref struct43_))
		{
			List<int> list = new List<int>();
			do
			{
				if (struct43_.uint_3 == (uint)gclass2_0.method_0())
				{
					list.Add((int)struct43_.uint_2);
				}
			}
			while (Thread32Next(intPtr, ref struct43_));
			smethod_27(gclass2_0, intPtr);
			return list.ToArray();
		}
		smethod_27(gclass2_0, intPtr);
		return new int[0];
	}

	[DllImport("user32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	static extern bool IsWindowVisible(IntPtr intptr_0);

	static IntPtr smethod_67(Class89.Class172 class172_0, Class89 class89_0, string string_0)
	{
		Class89.Enum44 enum44_ = Class89.Enum44.flag_5 | Class89.Enum44.flag_6 | Class89.Enum44.flag_7;
		IntPtr intPtr = smethod_42(class89_0.method_19()).method_0(string_0);
		if (intPtr != IntPtr.Zero)
		{
			return intPtr;
		}
		Enum43 @enum = Enum43.flag_2;
		if (smethod_374(class89_0.method_19()))
		{
			@enum |= Enum43.flag_4;
		}
		string text = smethod_432(string_0, class172_0.method_4(), smethod_523(class172_0.method_4()), @enum, class89_0.method_0(), class172_0.method_10());
		if (text == null)
		{
			class89_0.method_35(smethod_524(smethod_509(Class178.smethod_0(12476), string_0)));
			return IntPtr.Zero;
		}
		if ((class172_0.method_8() & Class89.Enum44.flag_4) == 0)
		{
			try
			{
				return new Class87(class89_0.method_19()).vmethod_7(text);
			}
			catch (Exception exception_)
			{
				class89_0.method_35(smethod_525(smethod_509(Class178.smethod_0(12529), text), exception_));
				return IntPtr.Zero;
			}
		}
		Class89 @class = new Class89(class89_0.method_19());
		@class.method_20(class89_0.method_19());
		Class89 class2 = @class;
		IntPtr intPtr2 = class2.method_36(text, enum44_);
		if (intPtr2 == IntPtr.Zero)
		{
			class89_0.method_35(smethod_525(smethod_509(Class178.smethod_0(12529), text), class2.method_34()));
		}
		return intPtr2;
	}

	static void smethod_68(Class53 class53_0, Class65 class65_0, Class63 class63_0)
	{
		if (!class53_0.method_0() && !Class49.bool_0)
		{
			throw smethod_479(Class178.smethod_0(11455));
		}
		smethod_136(class53_0, Enum7.const_289, (Class56)class65_0, (Class56)class63_0);
	}

	[DllImport("advapi32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	static extern bool LookupPrivilegeValue(string string_0, string string_1, out Class121.Struct34 struct34_0);

	[DllImport("kernel32.dll", SetLastError = true)]
	static extern bool VirtualFree(IntPtr intptr_0, UIntPtr uintptr_0, Class124.Enum28 enum28_0);

	static bool smethod_69()
	{
		if (!Class127.bool_1)
		{
			return false;
		}
		if (OpenProcessToken(GetCurrentProcess_1(), 8u, out IntPtr intptr_))
		{
			if (GetTokenInformation(intptr_, Class121.Enum16.const_17, out uint uint_, 4u, out uint _))
			{
				CloseHandle(intptr_);
				Class121.Enum17 @enum = (Class121.Enum17)uint_;
				if (@enum != Class121.Enum17.const_1)
				{
					return @enum == Class121.Enum17.const_2;
				}
				return true;
			}
			CloseHandle(intptr_);
			return false;
		}
		return false;
	}

	static bool smethod_70(Class75 class75_0)
	{
		IntPtr intPtr = OpenThread(Class124.Enum31.flag_5, bool_0: false, class75_0.method_0());
		if (intPtr == IntPtr.Zero)
		{
			return false;
		}
		if (NtQueryInformationThread(intPtr, Class124.Enum25.const_0, out Class124.Struct48 struct48_, smethod_449(typeof(Class124.Struct48).TypeHandle).smethod_7(), out int int_) != 0)
		{
			CloseHandle(intPtr);
			return false;
		}
		class75_0.method_4((int)struct48_.uint_2);
		class75_0.method_5((int)struct48_.uint_1);
		class75_0.method_6(struct48_.intptr_0);
		if (NtQueryInformationThread_1(intPtr, Class124.Enum25.const_9, out IntPtr intptr_, IntPtr.Size, out int_) == 0)
		{
			class75_0.method_3(intptr_);
			class75_0.method_8((ThreadPriorityLevel)GetThreadPriority(intPtr));
			CloseHandle(intPtr);
			return true;
		}
		CloseHandle(intPtr);
		return false;
	}

	static void smethod_71(Class165 class165_0)
	{
		smethod_440(class165_0.stream_0, (long)class165_0.class154_0.method_4().method_0());
		Stream stream_ = class165_0.stream_0;
		smethod_440(stream_, smethod_442(stream_) + 4L);
		smethod_158(class165_0);
		smethod_162(class165_0);
	}

	static Class57 smethod_72(byte byte_0)
	{
		return new Class57((IntPtr)byte_0, bool_0: true);
	}

	static int smethod_73(GClass2 gclass2_0)
	{
		if (!smethod_419(gclass2_0))
		{
			return 8;
		}
		return 4;
	}

	static bool smethod_74(Class75 class75_0)
	{
		IntPtr intPtr = OpenThread(Class124.Enum31.flag_0, bool_0: false, class75_0.method_0());
		if (!(intPtr == IntPtr.Zero))
		{
			bool result = TerminateThread(intPtr, 0);
			CloseHandle(intPtr);
			return result;
		}
		return false;
	}

	static void smethod_75(Class53 class53_0, Class59 class59_0, Class63 class63_0)
	{
		smethod_136(class53_0, Enum7.const_266, (Class56)class59_0, (Class56)class63_0);
	}

	static void smethod_76(Stream stream_0, Class165 class165_0)
	{
		smethod_526(stream_0, 0L);
		class165_0.stream_0 = stream_0;
		class165_0.binaryWriter_0 = smethod_515(stream_0);
		smethod_440(class165_0.class154_0.method_28(), 0L);
		class165_0.class154_0.method_28().smethod_6(stream_0);
		smethod_440(class165_0.class154_0.method_28(), 0L);
		smethod_328(class165_0);
		smethod_71(class165_0);
		class165_0.method_0();
	}

	static void smethod_77(Class179.Class182 class182_0, int int_0)
	{
		if (class182_0.int_1++ == 32768)
		{
			throw smethod_527();
		}
		class182_0.byte_0[class182_0.int_0++] = (byte)int_0;
		class182_0.int_0 &= 32767;
	}

	static void smethod_78(byte[] byte_0, GClass4 gclass4_0)
	{
		BinaryWriter binaryWriter_ = smethod_515(gclass4_0.class154_0.method_28());
		long long_ = 0L;
		while ((long_ = smethod_1(gclass4_0, byte_0, long_)) != -1L)
		{
			smethod_440(gclass4_0.class154_0.method_28(), long_);
			for (int i = 0; i < byte_0.Length; i++)
			{
				smethod_444(binaryWriter_, (byte)0);
			}
			long_++;
		}
	}

	static void smethod_79(GForm0 gform0_0)
	{
		StringBuilder stringBuilder = smethod_528(Class178.smethod_0(12586));
		Version version_ = smethod_531(smethod_530(smethod_529(smethod_449(typeof(GForm0).TypeHandle))));
		smethod_533(smethod_534(smethod_533(stringBuilder, smethod_532(version_)), '.'), smethod_535(version_));
		if (smethod_536(version_) != 0)
		{
			smethod_533(smethod_534(stringBuilder, '.'), smethod_536(version_));
		}
		smethod_537(stringBuilder, Class178.smethod_0(12611));
		smethod_539((Control)gform0_0, smethod_538((object)stringBuilder));
	}

	static Class59 smethod_80(long long_0, Class47 class47_0 = 0L, Class58 class58_0)
	{
		if (class47_0.bool_0)
		{
			class47_0.class53_0.struct18_0.uint_2 |= 8u;
		}
		return smethod_125(class58_0, long_0);
	}

	static Class154 smethod_81(Enum39 enum39_0, string string_0 = 0)
	{
		return Class6.smethod_5(smethod_512(string_0, FileMode.Open, FileAccess.Read, FileShare.ReadWrite), string_0, bool_0: true, enum39_0);
	}

	static void smethod_82(Class53 class53_0, Class63 class63_0)
	{
		smethod_347((Class56)class63_0, Enum7.const_463, class53_0);
	}

	[DllImport("kernel32.dll")]
	static extern IntPtr CreateRemoteThread(IntPtr intptr_0, IntPtr intptr_1, UIntPtr uintptr_0, IntPtr intptr_2, IntPtr intptr_3, uint uint_0, IntPtr intptr_4);

	static void smethod_83(object[] object_0, CallingConvention callingConvention_0, Class56 class56_0, Class47 class47_0)
	{
		if (class47_0.bool_0)
		{
			smethod_353(class56_0, object_0, callingConvention_0, class47_0);
		}
		else
		{
			smethod_360(class47_0, class56_0, object_0);
		}
	}

	[DllImport("user32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	static extern bool EnumWindows(Class124.Delegate46 delegate46_0, IntPtr intptr_0);

	static object smethod_84(Class47 class47_0, Class58 class58_0)
	{
		return new Class47.Class48(class58_0);
	}

	static bool smethod_85(Class152 class152_0)
	{
		return class152_0.method_8() != null;
	}

	static void smethod_86(Class117 class117_0, IntPtr intptr_0)
	{
		class117_0.method_18(intptr_0);
	}

	static bool smethod_87(GClass2 gclass2_0)
	{
		if (Class127.bool_1)
		{
			IntPtr intPtr = smethod_245(gclass2_0, Class124.Enum32.flag_10, bool_0: false, gclass2_0.method_0());
			if (!(intPtr == IntPtr.Zero))
			{
				StringBuilder stringBuilder = smethod_540(255);
				int int_ = smethod_541(stringBuilder);
				if (!QueryFullProcessImageName(intPtr, 0, stringBuilder, ref int_))
				{
					smethod_27(gclass2_0, intPtr);
					return false;
				}
				gclass2_0.method_5(smethod_538((object)stringBuilder));
				gclass2_0.method_3(smethod_542(gclass2_0.method_4()));
				smethod_27(gclass2_0, intPtr);
				return true;
			}
			return false;
		}
		IntPtr intPtr2 = smethod_245(gclass2_0, Class124.Enum32.flag_9, bool_0: false, gclass2_0.method_0());
		if (intPtr2 == IntPtr.Zero)
		{
			return false;
		}
		StringBuilder stringBuilder2 = smethod_540(255);
		if (GetProcessImageFileName(intPtr2, stringBuilder2, (uint)smethod_541(stringBuilder2)) == 0)
		{
			smethod_27(gclass2_0, intPtr2);
			return false;
		}
		string text = Class127.smethod_0(smethod_538((object)stringBuilder2));
		if (!smethod_543(text))
		{
			gclass2_0.method_5(text);
			gclass2_0.method_3(smethod_542(gclass2_0.method_4()));
			smethod_27(gclass2_0, intPtr2);
			return true;
		}
		smethod_27(gclass2_0, intPtr2);
		return false;
	}

	[DllImport("kernel32.dll")]
	static extern uint QueryDosDevice(string string_0, [Out] StringBuilder stringBuilder_0, int int_0);

	[DllImport("kernel32.dll", CharSet = CharSet.Auto)]
	static extern IntPtr GetModuleHandle(string string_0);

	static void smethod_88(Form4 form4_0)
	{
		Class76 @class = ((Class75)smethod_546((DataGridViewBand)smethod_545(smethod_544(form4_0.dataGridView_1), 0))).method_9();
		if (@class.struct39_0.uint_3 == 5 && @class.struct39_0.enum23_0 == Class124.Enum23.const_5)
		{
			smethod_539((Control)form4_0.button_3, Class178.smethod_0(2546));
		}
		else
		{
			smethod_539((Control)form4_0.button_3, Class178.smethod_0(12632));
		}
	}

	static bool smethod_89(Class137 class137_0)
	{
		return !smethod_382(class137_0);
	}

	[DllImport("advapi32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	static extern bool AdjustTokenPrivileges(IntPtr intptr_0, [MarshalAs(UnmanagedType.Bool)] bool bool_0, ref Class121.Struct33 struct33_0, uint uint_0, IntPtr intptr_1, IntPtr intptr_2);

	static string smethod_90(int int_0, Class166 class166_0)
	{
		if (!smethod_257(class166_0, (long)int_0))
		{
			return null;
		}
		if (!smethod_175(class166_0, 2))
		{
			return null;
		}
		int int_ = smethod_365(class166_0) * 2;
		if (smethod_175(class166_0, int_))
		{
			byte[] byte_ = smethod_143(class166_0, int_);
			try
			{
				return smethod_547(smethod_508(), byte_);
			}
			catch
			{
				return null;
			}
		}
		return null;
	}

	static void smethod_91(Class58 class58_0, Enum12 enum12_0 = Enum12.const_0, Class53 class53_0)
	{
		smethod_148(Enum7.const_240, class58_0, class53_0, enum12_0);
	}

	static Class143 smethod_92(Class5 class5_0, Class154 class154_0)
	{
		Class157 @class = class154_0.method_6().method_3().imethod_49()[10];
		if (@class.method_0() != 0 && @class.method_2() != 0)
		{
			long num = smethod_134(class154_0, @class.method_0());
			if (num != -1L && class5_0.imethod_0(num))
			{
				if (class5_0.imethod_0(num + @class.method_2()))
				{
					smethod_156(class5_0, num);
					return new Class143(class5_0, class154_0);
				}
				return null;
			}
			return null;
		}
		return null;
	}

	static void smethod_93(IEnumerable<GClass4.Class132> ienumerable_0, GClass4 gclass4_0)
	{
		if (gclass4_0.class154_0.method_18() != null)
		{
			BinaryWriter binaryWriter_ = smethod_515(gclass4_0.class154_0.method_28());
			smethod_440(gclass4_0.class154_0.method_28(), smethod_134(gclass4_0.class154_0, gclass4_0.class154_0.method_6().method_3().imethod_49()[6].method_0()) + 20L);
			uint uint_;
			gclass4_0.class154_0.method_18().method_8(uint_ = smethod_33(ienumerable_0, gclass4_0.class154_0.method_18().method_7()));
			smethod_516(binaryWriter_, uint_);
			gclass4_0.class154_0.method_18().method_10(uint_ = (uint)smethod_134(gclass4_0.class154_0, gclass4_0.class154_0.method_18().method_9()));
			smethod_516(binaryWriter_, uint_);
		}
	}

	static void smethod_94(Class53 class53_0)
	{
		if (!class53_0.method_0() && Class49.bool_0)
		{
			throw smethod_479(Class178.smethod_0(12411));
		}
		smethod_31(class53_0, Enum7.const_465);
	}

	static void smethod_95(GClass4 gclass4_0)
	{
		gclass4_0.class154_0.method_6().method_3().imethod_33(0u);
		if (gclass4_0.class131_0.method_12())
		{
			smethod_46(gclass4_0);
		}
		if (gclass4_0.class131_0.method_0())
		{
			smethod_377(gclass4_0);
		}
		if (gclass4_0.class131_0.method_10())
		{
			gclass4_0.method_3();
		}
		if (gclass4_0.class131_0.method_4() || (gclass4_0.class131_0.method_2() && gclass4_0.class131_0.method_6()))
		{
			smethod_408(gclass4_0);
		}
		if (gclass4_0.class131_0.method_16())
		{
			gclass4_0.method_1();
		}
		if (gclass4_0.class131_0.method_23())
		{
			smethod_205(gclass4_0);
		}
		if (gclass4_0.class131_0.method_2())
		{
			gclass4_0.method_4();
		}
		if (gclass4_0.class131_0.method_8())
		{
			gclass4_0.method_2();
		}
		if (gclass4_0.class131_0.method_18())
		{
			smethod_0(gclass4_0);
		}
		if (gclass4_0.class131_0.method_23())
		{
			smethod_371(gclass4_0);
		}
		if (gclass4_0.class131_0.method_25())
		{
			gclass4_0.method_0();
		}
	}

	static int smethod_96(Class179.Class183 class183_0, Class179.Class181 class181_0)
	{
		int num;
		int num2;
		if ((num = smethod_60(class181_0, 9)) >= 0)
		{
			if ((num2 = class183_0.short_0[num]) >= 0)
			{
				smethod_390(class181_0, num2 & 0xF);
				return num2 >> 4;
			}
			int num3 = -(num2 >> 4);
			int int_ = num2 & 0xF;
			if ((num = smethod_60(class181_0, int_)) < 0)
			{
				int int_2 = class181_0.int_2;
				num = smethod_60(class181_0, int_2);
				num2 = class183_0.short_0[num3 | (num >> 9)];
				if ((num2 & 0xF) <= int_2)
				{
					smethod_390(class181_0, num2 & 0xF);
					return num2 >> 4;
				}
				return -1;
			}
			num2 = class183_0.short_0[num3 | (num >> 9)];
			smethod_390(class181_0, num2 & 0xF);
			return num2 >> 4;
		}
		int int_3 = class181_0.int_2;
		num = smethod_60(class181_0, int_3);
		num2 = class183_0.short_0[num];
		if (num2 >= 0 && (num2 & 0xF) <= int_3)
		{
			smethod_390(class181_0, num2 & 0xF);
			return num2 >> 4;
		}
		return -1;
	}

	static bool smethod_97(Class75 class75_0)
	{
		IntPtr intPtr = OpenThread(Class124.Enum31.flag_1, bool_0: false, class75_0.method_0());
		if (intPtr == IntPtr.Zero)
		{
			return false;
		}
		int num = ResumeThread(intPtr);
		CloseHandle(intPtr);
		return num != -1;
	}

	static void smethod_98(Class53 class53_0, ulong ulong_0)
	{
		smethod_303(8L, (object)ulong_0, class53_0);
	}

	static byte[] smethod_99()
	{
		return (byte[])smethod_548(smethod_123(), Class178.smethod_0(12645), Class68.cultureInfo_0);
	}

	static Bitmap smethod_100(Icon icon_0)
	{
		Bitmap bitmap = smethod_549(icon_0);
		try
		{
			Bitmap bitmap2 = smethod_496(22, 22);
			Graphics graphics = smethod_550((Image)bitmap2);
			try
			{
				smethod_551(graphics, InterpolationMode.High);
				smethod_554(graphics, (Image)bitmap, 0, 0, smethod_552((Image)bitmap2), smethod_553((Image)bitmap2));
			}
			finally
			{
				if (graphics != null)
				{
					smethod_446((IDisposable)graphics);
				}
			}
			return bitmap2;
		}
		finally
		{
			if (bitmap != null)
			{
				smethod_446((IDisposable)bitmap);
			}
		}
	}

	static void smethod_101(long long_0, Class166 class166_0, Class138 class138_0)
	{
		class138_0.method_5(new List<Class139>());
		class138_0.method_7(new List<Class138>());
		class138_0.class166_0 = class166_0;
		class138_0.long_0 = long_0;
		smethod_407(class138_0);
	}

	static bool smethod_102(GClass2 gclass2_0)
	{
		if (!smethod_87(gclass2_0))
		{
			return false;
		}
		if (!smethod_2(gclass2_0))
		{
			return false;
		}
		if (!smethod_255(gclass2_0))
		{
			return false;
		}
		return true;
	}

	static bool smethod_103(GClass1 gclass1_0, Class93 class93_0)
	{
		Class93.Class120 closure8_0 = new Class93.Class120();
		closure8_0.gclass1_0 = gclass1_0;
		if (smethod_380(class93_0, closure8_0.gclass1_0) > 0)
		{
			if (class93_0.method_8(class93_0.method_19().method_0()))
			{
				IntPtr intPtr = smethod_221(smethod_42(class93_0.method_19()).FirstOrDefault((GClass1 gclass1_1) => Class93.Class120.smethod_0(gclass1_1.method_8(), Class178.smethod_0(8549), StringComparison.OrdinalIgnoreCase) && gclass1_1.method_10() == closure8_0.gclass1_0.method_10()) ?? throw smethod_524(Class178.smethod_0(12731)), Class178.smethod_0(12800), bool_0: false);
				if (intPtr == IntPtr.Zero)
				{
					throw smethod_503(Class178.smethod_0(12817));
				}
				IntPtr intPtr2 = smethod_316((Class83)class93_0, intPtr, closure8_0.gclass1_0.method_0());
				if (!(intPtr2 == IntPtr.Zero))
				{
					smethod_152((Class83)class93_0, intPtr2, -1);
					GetExitCodeThread(intPtr2, out uint uint_);
					smethod_108((Class83)class93_0, intPtr2);
					if (uint_ == 0)
					{
						return smethod_42(class93_0.method_19()).All((GClass1 gclass1_1) => gclass1_1.method_0() != closure8_0.gclass1_0.method_0());
					}
					return false;
				}
				throw smethod_507(Class178.smethod_0(12914));
			}
			throw smethod_555(Class178.smethod_0(12662));
		}
		return false;
	}

	static void smethod_104(GForm1 gform1_0, IEnumerable<GForm1.Class32> ienumerable_0)
	{
		IEnumerator<GForm1.Class32> enumerator = ienumerable_0.GetEnumerator();
		try
		{
			while (smethod_511((IEnumerator)enumerator))
			{
				GForm1.Class32 current = enumerator.Current;
				smethod_556((Control)current.method_0(), (object)current.method_2());
				smethod_557(current.method_0(), (EventHandler)delegate(object sender, EventArgs e)
				{
					if (sender is CheckBox checkBox)
					{
						FieldInfo fieldInfo_ = GForm1.Class34.smethod_0((Control)checkBox) as FieldInfo;
						if (!GForm1.Class34.smethod_1(fieldInfo_, (FieldInfo)null))
						{
							GForm1.Class34.smethod_3(fieldInfo_, (object)Class12.class12_0.class14_0.injectorScrambleOptions_0, (object)GForm1.Class34.smethod_2(checkBox));
						}
					}
				});
				smethod_559(current.method_0(), (bool)smethod_558(current.method_2(), (object)Class12.class12_0.class14_0.injectorScrambleOptions_0));
			}
		}
		finally
		{
			if (enumerator != null)
			{
				smethod_446((IDisposable)enumerator);
			}
		}
	}

	static void smethod_105(ushort ushort_0, Class53 class53_0)
	{
		smethod_303(2L, (object)ushort_0, class53_0);
	}

	[DllImport("kernel32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	static extern bool TerminateProcess(IntPtr intptr_0, int int_0);

	[DllImport("user32.dll")]
	static extern uint GetClassLong(IntPtr intptr_0, int int_0);

	static bool smethod_106(Class179.Class181 class181_0)
	{
		return class181_0.int_0 == class181_0.int_1;
	}

	static void smethod_107(GClass4 gclass4_0)
	{
		if (gclass4_0.class154_0.method_6().method_3().imethod_49()[14].method_0() == 0 || gclass4_0.class154_0.method_6().method_3().imethod_49()[14].method_2() == 0)
		{
			return;
		}
		long num = smethod_134(gclass4_0.class154_0, gclass4_0.class154_0.method_6().method_3().imethod_49()[14].method_0());
		if (num != -1L)
		{
			BinaryReader binaryReader_ = smethod_439(gclass4_0.class154_0.method_28());
			smethod_440(gclass4_0.class154_0.method_28(), num);
			if (smethod_441(binaryReader_) == 72)
			{
				Stream stream_ = gclass4_0.class154_0.method_28();
				smethod_440(stream_, smethod_442(stream_) + 12L);
				uint num2 = smethod_441(binaryReader_);
				num2 &= 0xFFFFFFFEu;
				Stream stream_2 = gclass4_0.class154_0.method_28();
				smethod_440(stream_2, smethod_442(stream_2) - 4L);
				smethod_516(smethod_515(gclass4_0.class154_0.method_28()), num2);
			}
		}
	}

	[DllImport("ntdll.dll", EntryPoint = "NtQueryInformationProcess", SetLastError = true)]
	static extern uint NtQueryInformationProcess_1(IntPtr intptr_0, Class124.Enum26 enum26_0, out IntPtr intptr_1, int int_0, out int int_1);

	[DllImport("kernel32")]
	static extern bool MoveFileEx(string string_0, string string_1, int int_0);

	[DllImport("kernel32.dll")]
	static extern bool GetThreadContext(IntPtr intptr_0, ref Class124.Struct53 struct53_0);

	[DllImport("shell32.dll")]
	static extern void DragFinish(IntPtr intptr_0);

	static void smethod_108(Class83 class83_0, IntPtr intptr_0)
	{
		CloseHandle(intptr_0);
	}

	static bool smethod_109(GClass1 gclass1_0)
	{
		return !gclass1_0.method_10();
	}

	static void smethod_110(Class57 class57_0, Class59 class59_0, Class53 class53_0)
	{
		smethod_136(class53_0, Enum7.const_64, (Class56)class59_0, (Class56)class57_0);
	}

	[DllImport("kernel32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	static extern bool GetExitCodeProcess(IntPtr intptr_0, out uint uint_0);

	static void smethod_111(GForm0 gform0_0, int int_0)
	{
		if (int_0 != -1)
		{
			DataGridViewRow dataGridViewRow = smethod_499(smethod_494(gform0_0.dataGridView_0), int_0);
			bool flag = !(bool)smethod_562(smethod_561(smethod_560(dataGridViewRow), 0));
			smethod_563(smethod_561(smethod_560(dataGridViewRow), 0), (object)flag);
			((GForm0.Class21)smethod_546((DataGridViewBand)dataGridViewRow)).method_0().bool_0 = flag;
			Class12.smethod_1();
		}
	}

	static void smethod_112(Class47.Enum6 enum6_0, Class57 class57_0, Class47 class47_0)
	{
		Class63[] array = new Class63[2]
		{
			Class49.class63_38,
			Class49.class63_39
		};
		if (enum6_0 < Class47.Enum6.const_2)
		{
			if (!(smethod_215((Class56)class57_0).intptr_0 == IntPtr.Zero))
			{
				smethod_301(class47_0.class53_0, array[(int)enum6_0], class57_0);
			}
			else
			{
				smethod_163(class47_0.class53_0, array[(int)enum6_0], array[(int)enum6_0]);
			}
		}
		else
		{
			smethod_293(class47_0.class53_0, class57_0);
		}
	}

	static void smethod_113(Form3 form3_0)
	{
		ComponentResourceManager componentResourceManager = smethod_564(smethod_449(typeof(Form3).TypeHandle));
		form3_0.label_0 = smethod_488();
		form3_0.progressBar_0 = smethod_565();
		smethod_491((Control)form3_0);
		smethod_566((Control)form3_0.label_0, bool_0: true);
		smethod_568((Control)form3_0.label_0, smethod_567(Class178.smethod_0(11956), 8.75f));
		form3_0.label_0.Location = new Point(9, 9);
		form3_0.label_0.Name = Class178.smethod_0(12983);
		form3_0.label_0.Size = new Size(170, 15);
		form3_0.label_0.TabIndex = 0;
		form3_0.label_0.Text = Class178.smethod_0(13000);
		form3_0.progressBar_0.Location = new Point(12, 29);
		form3_0.progressBar_0.Name = Class178.smethod_0(13041);
		form3_0.progressBar_0.Size = new Size(448, 23);
		form3_0.progressBar_0.TabIndex = 1;
		form3_0.AutoScaleDimensions = new SizeF(96f, 96f);
		form3_0.AutoScaleMode = AutoScaleMode.Dpi;
		form3_0.ClientSize = new Size(472, 64);
		form3_0.Controls.Add(form3_0.progressBar_0);
		form3_0.Controls.Add(form3_0.label_0);
		form3_0.Font = new Font(Class178.smethod_0(11956), 8.25f);
		form3_0.FormBorderStyle = FormBorderStyle.FixedSingle;
		form3_0.Icon = (Icon)componentResourceManager.GetObject(Class178.smethod_0(13062));
		form3_0.MaximizeBox = false;
		form3_0.MinimizeBox = false;
		form3_0.Name = Class178.smethod_0(13079);
		form3_0.Text = Class178.smethod_0(13108);
		form3_0.FormClosing += new FormClosingEventHandler(form3_0.method_3);
		form3_0.Load += new EventHandler(form3_0.method_2);
		form3_0.ResumeLayout(performLayout: false);
		form3_0.PerformLayout();
	}

	static void smethod_114(Class53 class53_0)
	{
		class53_0.struct18_0.struct14_0.method_0();
		class53_0.struct18_0.struct16_0.method_0();
		class53_0.struct18_0.struct17_1.method_0();
		class53_0.struct18_0.struct17_0.method_0();
		class53_0.struct18_0.uint_0 = 0u;
	}

	[DllImport("user32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	static extern bool IsWindow(IntPtr intptr_0);

	[DllImport("kernel32.dll", SetLastError = true)]
	static extern int SuspendThread(IntPtr intptr_0);

	static Class59 smethod_115(Class58 class58_0, long long_0 = 0L, Class47 class47_0)
	{
		if (class47_0.bool_0)
		{
			class47_0.class53_0.struct18_0.uint_2 |= 8u;
		}
		return smethod_359(class58_0, long_0);
	}

	static int smethod_116(Type type_0)
	{
		if (!Class96.dictionary_0.TryGetValue(type_0, out var value) && !Class96.dictionary_1.TryGetValue(type_0, out value))
		{
			int count = Class96.dictionary_0.Count;
			int count2 = Class96.dictionary_1.Count;
			smethod_570(smethod_569(type_0));
			if (Class96.dictionary_0.Count != count || Class96.dictionary_1.Count != count2)
			{
				return smethod_116(type_0);
			}
			throw smethod_479(smethod_571((object)Class178.smethod_0(13137), (object)type_0, (object)Class178.smethod_0(3656)));
		}
		return value[value.Length - 1];
	}

	static void smethod_117(Class53 class53_0, IntPtr intptr_0)
	{
		smethod_303((long)IntPtr.Size, (object)(long)intptr_0, class53_0);
	}

	static void smethod_118(Class100 class100_0)
	{
		Class100 @class = class100_0.vmethod_12();
		Class100 class2 = class100_0.vmethod_11();
		@class.vmethod_8(class100_0.vmethod_7());
		class2.vmethod_10(class100_0.vmethod_9());
	}

	[DllImport("kernel32.dll", ExactSpelling = true, SetLastError = true)]
	static extern bool VirtualFreeEx(IntPtr intptr_0, IntPtr intptr_1, UIntPtr uintptr_0, Class124.Enum28 enum28_0);

	static void smethod_119(IntPtr intptr_0)
	{
		Class169.Struct67[] array = Class169.smethod_0<Class169.Struct68, Class169.Struct67>(intptr_0);
		for (int i = 0; i < array.Length; i++)
		{
			Class169.Struct67 @struct = array[i];
			List<string> list = new List<string>();
			string key = smethod_573(smethod_572(intptr_0.smethod_9(@struct.uint_0), (int)(@struct.uint_1 / 2)));
			Class169.Struct65[] array2 = Class169.smethod_0<Class169.Struct66, Class169.Struct65>(intptr_0.smethod_9(@struct.uint_2));
			for (int j = 0; j < array2.Length; j++)
			{
				Class169.Struct65 struct2 = array2[j];
				string text = smethod_572(intptr_0.smethod_9(struct2.uint_2), (int)(struct2.uint_3 / 2));
				if (!smethod_543(text))
				{
					list.Add(text);
				}
			}
			Class169.dictionary_0.Add(key, list);
		}
	}

	static void smethod_120(Class47 class47_0, Class57 class57_0, int int_0, bool bool_0)
	{
		Class63[] array = new Class63[4]
		{
			Class49.class63_54,
			Class49.class63_55,
			Class49.class63_61,
			Class49.class63_62
		};
		Class65[] array2 = new Class65[4]
		{
			Class49.class65_0,
			Class49.class65_1,
			Class49.class65_2,
			Class49.class65_3
		};
		bool flag = smethod_215((Class56)class57_0).intptr_0 == IntPtr.Zero;
		if (int_0 < 4)
		{
			if (!bool_0)
			{
				if (flag)
				{
					smethod_163(class47_0.class53_0, array[int_0], array[int_0]);
				}
				else
				{
					smethod_301(class47_0.class53_0, array[int_0], class57_0);
				}
				return;
			}
			if (flag)
			{
				smethod_301(class47_0.class53_0, Class49.class63_53, class57_0);
			}
			else
			{
				smethod_163(class47_0.class53_0, Class49.class63_53, Class49.class63_53);
			}
			smethod_68(class47_0.class53_0, array2[int_0], Class49.class63_53);
		}
		else
		{
			if (!flag)
			{
				smethod_301(class47_0.class53_0, Class49.class63_53, class57_0);
			}
			else
			{
				smethod_163(class47_0.class53_0, Class49.class63_53, Class49.class63_53);
			}
			smethod_75(class47_0.class53_0, smethod_233(Class49.class63_57, (long)(int_0 * 8)), Class49.class63_53);
		}
	}

	static Enum13 smethod_121(Class76 class76_0)
	{
		return (Enum13)class76_0.struct39_0.enum23_0;
	}

	static int smethod_122(byte[] byte_0, byte[] byte_1, int int_0 = 0)
	{
		if (int_0 + byte_1.Length > byte_0.Length)
		{
			return -1;
		}
		if (byte_0.Length - int_0 >= 20000 && byte_1.Length >= 5)
		{
			return smethod_12(byte_0, byte_1, int_0);
		}
		return smethod_151(byte_0, byte_1, int_0);
	}

	[DllImport("psapi.dll", SetLastError = true)]
	static extern bool EnumProcessModulesEx(IntPtr intptr_0, IntPtr[] intptr_1, uint uint_0, out uint uint_1, uint uint_2);

	static ResourceManager smethod_123()
	{
		if (Class68.resourceManager_0 == null)
		{
			Class68.resourceManager_0 = smethod_574(Class178.smethod_0(13190), smethod_529(smethod_449(typeof(Class68).TypeHandle)));
		}
		return Class68.resourceManager_0;
	}

	static Class57 smethod_124(ulong ulong_0)
	{
		if (!Class127.bool_0)
		{
			return new Class57((IntPtr)(int)ulong_0);
		}
		return new Class57((IntPtr)(long)ulong_0);
	}

	static Class59 smethod_125(Class58 class58_0, long long_0 = 0L)
	{
		return smethod_160(4u, (IntPtr)long_0, class58_0);
	}

	static void smethod_126(Class57 class57_0, Class59 class59_0, Class53 class53_0)
	{
		smethod_136(class53_0, Enum7.const_266, (Class56)class59_0, (Class56)class57_0);
	}

	static bool smethod_127(Class89 class89_0, Exception exception_0)
	{
		class89_0.method_35(exception_0);
		return false;
	}

	static int smethod_128(Class93 class93_0, Class117 class117_0, IntPtr intptr_0)
	{
		Class106 @class = class117_0.vmethod_9().vmethod_7().vmethod_13();
		while (@class != null && @class.vmethod_10() != IntPtr.Zero)
		{
			if (!(@class.vmethod_10() == intptr_0))
			{
				@class = @class.vmethod_7().vmethod_13();
				continue;
			}
			if (Class127.bool_5)
			{
				return (int)@class.vmethod_14().vmethod_7();
			}
			return @class.vmethod_11();
		}
		return -1;
	}

	static int smethod_129(byte[] byte_0, int int_0, int int_1, Class179.Class180 class180_0)
	{
		int num = 0;
		do
		{
			if (class180_0.int_4 != 11)
			{
				int num2 = smethod_260(int_0, class180_0.class182_0, int_1, byte_0);
				int_0 += num2;
				num += num2;
				int_1 -= num2;
				if (int_1 == 0)
				{
					return num;
				}
			}
		}
		while (smethod_428(class180_0) || (class180_0.class182_0.int_1 > 0 && class180_0.int_4 != 11));
		return num;
	}

	static List<Class152> smethod_130(GClass1 gclass1_0)
	{
		if (gclass1_0.list_0 == null)
		{
			Stream0 stream = new Stream0(gclass1_0.gclass2_0, gclass1_0.method_0(), Enum15.const_0, gclass1_0.method_4());
			try
			{
				Class154 @class = Class6.smethod_2<Class8>(stream, bool_0: false, Enum39.const_1);
				try
				{
					if (@class.method_14() == null)
					{
						return new List<Class152>();
					}
					gclass1_0.list_0 = new List<Class152>(@class.method_14().list_1);
				}
				finally
				{
					if (@class != null)
					{
						smethod_446((IDisposable)@class);
					}
				}
			}
			finally
			{
				if (stream != null)
				{
					smethod_446((IDisposable)stream);
				}
			}
			if (!gclass1_0.gclass2_0.dictionary_0.ContainsKey(gclass1_0))
			{
				gclass1_0.gclass2_0.dictionary_0.Add(gclass1_0, gclass1_0.list_0);
			}
		}
		return gclass1_0.list_0;
	}

	static void smethod_131(Class179.Class182 class182_0, int int_0, int int_1)
	{
		if ((class182_0.int_1 += int_0) > 32768)
		{
			throw smethod_527();
		}
		int num = (class182_0.int_0 - int_1) & 0x7FFF;
		int num2 = 32768 - int_0;
		if (num <= num2 && class182_0.int_0 < num2)
		{
			if (int_0 <= int_1)
			{
				smethod_522((Array)class182_0.byte_0, num, (Array)class182_0.byte_0, class182_0.int_0, int_0);
				class182_0.int_0 += int_0;
			}
			else
			{
				while (int_0-- > 0)
				{
					class182_0.byte_0[class182_0.int_0++] = class182_0.byte_0[num++];
				}
			}
		}
		else
		{
			smethod_167(class182_0, num, int_0, int_1);
		}
	}

	static bool smethod_132(Class129 class129_0, Class117 class117_0, IntPtr intptr_0)
	{
		Class106 @class = class117_0.vmethod_9().vmethod_7().vmethod_13();
		while (@class != null && @class.vmethod_10() != IntPtr.Zero)
		{
			if (!(@class.vmethod_10() == intptr_0))
			{
				@class = @class.vmethod_7().vmethod_13();
				continue;
			}
			smethod_118((Class100)@class.vmethod_9());
			smethod_118((Class100)@class.vmethod_7());
			smethod_118((Class100)@class.vmethod_8());
			smethod_118(@class.vmethod_12());
			return true;
		}
		return false;
	}

	static bool smethod_133(Class62 class62_0, Class62 class62_1)
	{
		if (class62_1 == null && class62_0 == null)
		{
			return true;
		}
		if (class62_1 == null)
		{
			return false;
		}
		return smethod_575((object)class62_1, (object)class62_0);
	}

	static long smethod_134(Class154 class154_0, uint uint_0)
	{
		return class154_0.interface3_0.imethod_0(class154_0, uint_0);
	}

	static bool smethod_135(ref string string_0, IntPtr intptr_0)
	{
		if (smethod_576(string_0, Class178.smethod_0(10075)))
		{
			string_0 = smethod_577(string_0, 0, smethod_476(string_0) - 4);
		}
		RtlInitUnicodeString(out Class124.Struct42 struct42_, Class178.smethod_0(10075));
		RtlInitUnicodeString(out Class124.Struct42 struct42_2, string_0);
		RtlInitUnicodeString(out Class124.Struct42 struct42_3, Class178.smethod_0(394));
		IntPtr intptr_ = smethod_474(255);
		Class124.Struct42 @struct = default(Class124.Struct42);
		@struct.intptr_0 = intptr_;
		@struct.ushort_1 = 255;
		Class124.Struct42 struct42_4 = @struct;
		IntPtr intptr_2 = IntPtr.Zero;
		if (intptr_0 != Class124.intptr_0)
		{
			ActivateActCtx(intptr_0, out intptr_2);
		}
		IntPtr intptr_3 = IntPtr.Zero;
		uint num = RtlDosApplyFileIsolationRedirection_Ustr(1u, ref struct42_2, ref struct42_, ref struct42_4, ref struct42_3, ref intptr_3, IntPtr.Zero, UIntPtr.Zero, UIntPtr.Zero);
		if (intptr_2 != IntPtr.Zero && intptr_0 != Class124.intptr_0)
		{
			DeactivateActCtx(0, intptr_2);
		}
		if (num == 0)
		{
			string_0 = ((Class124.Struct42)smethod_481(intptr_3, smethod_449(typeof(Class124.Struct42).TypeHandle))).ToString();
		}
		else
		{
			RtlFreeUnicodeString(ref struct42_3);
			string_0 = smethod_509(string_0, Class178.smethod_0(10075));
		}
		smethod_480(intptr_);
		return false;
	}

	static void smethod_136(Class53 class53_0, Enum7 enum7_0, Class56 class56_0, Class56 class56_1)
	{
		if (Class49.bool_0)
		{
			Class52.smethod_15()(ref class53_0.struct18_0, enum7_0, class56_0, class56_1);
		}
		else
		{
			Class52.smethod_8()(ref class53_0.struct18_0, enum7_0, class56_0, class56_1);
		}
	}

	[DllImport("kernel32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	static extern bool TerminateThread(IntPtr intptr_0, int int_0);

	static object smethod_137(Class17 class17_0)
	{
		if (class17_0.enum5_0 != 0 && class17_0.enum5_0 != Enum5.LPCWSTR)
		{
			if (class17_0.enum5_0 == Enum5.FLOAT)
			{
				return float.Parse(class17_0.string_0);
			}
			if (class17_0.enum5_0 != Enum5.BYTE || !char.TryParse(class17_0.string_0, out var result))
			{
				try
				{
					object obj = smethod_579((TypeConverter)smethod_578(), class17_0.string_0);
					if (obj != null)
					{
						return (long)obj;
					}
				}
				catch
				{
				}
				return null;
			}
			return (long)result;
		}
		return class17_0.string_0;
	}

	[DllImport("kernel32", CharSet = CharSet.Unicode, SetLastError = true)]
	static extern IntPtr LoadLibrary(string string_0);

	static bool smethod_138(ref string string_0, [Out] Form0 form0_0, string string_1)
	{
		if (!smethod_580(string_1, Class178.smethod_0(2072)) && !smethod_580(string_1, Class178.smethod_0(13195)))
		{
			string_0 = string_1;
			return false;
		}
		string_0 = smethod_581(string_1, 2);
		return true;
	}

	static bool smethod_139(Class91 class91_0, Class53 class53_0)
	{
		return smethod_234(class53_0, (Class84)class91_0);
	}

	static void smethod_140(Class179.Class181 class181_0)
	{
		class181_0.uint_0 >>= class181_0.int_2 & 7;
		class181_0.int_2 &= -8;
	}

	[DllImport("ntdll.dll")]
	static extern void RtlFreeUnicodeString(ref Class124.Struct42 struct42_0);

	static IntPtr smethod_141(Class90 class90_0, IntPtr intptr_0, IntPtr intptr_1, byte[] byte_0, out Class124.Struct53 struct53_0, out int int_0, out int int_1, ref int int_2)
	{
		Class53 @class = new Class53();
		@class.method_1(bool_1: true);
		Class53 class2 = @class;
		Class58 class58_ = smethod_48(class2);
		Class58 class58_2 = smethod_48(class2);
		Class58 class58_3 = smethod_48(class2);
		Class58 class58_4 = smethod_48(class2);
		Class58 class58_5 = smethod_48(class2);
		smethod_293(class2, smethod_369(struct53_0.uint_17));
		smethod_94(class2);
		smethod_172(class2);
		Class63[] array = new Class63[7]
		{
			Class49.class63_37,
			Class49.class63_40,
			Class49.class63_39,
			Class49.class63_38,
			Class49.class63_44,
			Class49.class63_42,
			Class49.class63_59
		};
		Class63[] array2 = new Class63[7]
		{
			Class49.class63_69,
			Class49.class63_72,
			Class49.class63_71,
			Class49.class63_70,
			Class49.class63_76,
			Class49.class63_74,
			Class49.class63_60
		};
		Class63 class63_ = array.smethod_2();
		class2.struct18_0.uint_2 |= 8u;
		smethod_258(class2, class63_, smethod_125(class58_, 0L));
		smethod_82(class2, class63_);
		int num = array.smethod_3();
		smethod_301(class2, array[num], new Class57(intptr_0));
		smethod_367(array2[num], class2);
		class2.struct18_0.uint_2 |= 8u;
		smethod_75(class2, smethod_125(class58_3, 0L), Class49.class63_37);
		Class63 class63_2 = Class49.class63_37;
		Class63 class63_3 = Class49.class63_37;
		smethod_305(class63_2, class63_3, class2);
		smethod_91(class58_5, Enum12.const_0, class2);
		smethod_301(class2, array[num], new Class57(intptr_1));
		smethod_367(array2[num], class2);
		class2.struct18_0.uint_2 |= 8u;
		smethod_75(class2, smethod_125(class58_4, 0L), Class49.class63_37);
		smethod_36(class2, class58_5);
		class2.struct18_0.uint_2 |= 8u;
		Class59 class59_ = smethod_125(class58_2, 0L);
		Class57 class57_ = smethod_166(1);
		smethod_126(class57_, class59_, class2);
		smethod_55(class2);
		smethod_53(class2);
		smethod_342(class2);
		smethod_198(class2, 4u);
		smethod_36(class2, class58_);
		smethod_315(class2, byte_0);
		smethod_198(class2, 4u);
		smethod_36(class2, class58_4);
		int_2 = smethod_247(class2);
		smethod_431(class2, 0u);
		smethod_198(class2, 4u);
		smethod_36(class2, class58_3);
		int_1 = smethod_247(class2);
		smethod_431(class2, 0u);
		smethod_36(class2, class58_2);
		int_0 = smethod_247(class2);
		smethod_431(class2, 0u);
		return smethod_61(class2, (Class84)class90_0);
	}

	static void smethod_142(byte[] byte_0, byte[] byte_1, GClass4 gclass4_0)
	{
		BinaryWriter binaryWriter_ = smethod_515(gclass4_0.class154_0.method_28());
		long long_ = 0L;
		while ((long_ = smethod_1(gclass4_0, byte_1, long_)) != -1L)
		{
			smethod_440(gclass4_0.class154_0.method_28(), long_);
			smethod_520(binaryWriter_, byte_0);
			long_++;
		}
	}

	static byte[] smethod_143(Class166 class166_0, int int_0)
	{
		return smethod_448((BinaryReader)class166_0.class5_0, int_0);
	}

	static void smethod_144(Form5 form5_0)
	{
		smethod_495(smethod_494(form5_0.dataGridView_0));
		Class77[] array = smethod_406();
		foreach (Class77 @class in array)
		{
			string text = smethod_326(@class);
			if (smethod_282(@class) && smethod_476(text) != 0)
			{
				GClass2 gClass = smethod_47(@class.method_2());
				if (gClass != null)
				{
					Icon icon = smethod_269(@class);
					Bitmap bitmap = ((icon == null) ? smethod_496(22, 22) : smethod_100(icon));
					int int_ = smethod_498(smethod_494(form5_0.dataGridView_0), new object[2]
					{
						bitmap,
						smethod_497(Class178.smethod_0(12039), (object)@class.method_2(), (object)text)
					});
					smethod_500((DataGridViewBand)smethod_499(smethod_494(form5_0.dataGridView_0), int_), (object)gClass);
				}
			}
		}
	}

	static IntPtr smethod_145(IntPtr intptr_0, IntPtr intptr_1, bool bool_0, Class83 class83_0)
	{
		if (Class127.bool_1 && NtCreateThreadEx(out IntPtr intptr_2, 2097151u, IntPtr.Zero, class83_0.method_2(), intptr_1, intptr_0, bool_0 ? 4u : 0u, 0u, 0u, 0u, IntPtr.Zero) == 0)
		{
			return intptr_2;
		}
		if (bool_0 && Class127.bool_3)
		{
			intptr_2 = CreateRemoteThread(class83_0.method_2(), IntPtr.Zero, UIntPtr.Zero, intptr_1, intptr_0, 4u, IntPtr.Zero);
			if (intptr_2 != IntPtr.Zero)
			{
				NtSetInformationThread(intptr_2, Class124.Enum25.const_17, IntPtr.Zero, 0);
				ResumeThread(intptr_2);
			}
		}
		else
		{
			intptr_2 = CreateRemoteThread(class83_0.method_2(), IntPtr.Zero, UIntPtr.Zero, intptr_1, intptr_0, 0u, IntPtr.Zero);
		}
		return intptr_2;
	}

	[DllImport("user32.dll", SetLastError = true)]
	static extern int GetWindowThreadProcessId(IntPtr intptr_0, out int int_0);

	static string smethod_146(string string_0)
	{
		string string_2;
		string string_;
		do
		{
			string_ = smethod_582();
			string_2 = smethod_509(smethod_577(smethod_583(Guid.NewGuid().ToString(), Class178.smethod_0(13200), Class178.smethod_0(394)), 0, smethod_453(Class127.random_0, 5, 10)), string_0);
		}
		while (smethod_585(string_ = smethod_584(string_, string_2)));
		return string_;
	}

	static GClass2[] smethod_147(string string_0, bool bool_0 = true)
	{
		List<GClass2> list = new List<GClass2>();
		GClass2[] array = smethod_154();
		foreach (GClass2 gClass in array)
		{
			string string_ = gClass.method_2();
			if (!bool_0 && smethod_586(string_, Class178.smethod_0(93), StringComparison.OrdinalIgnoreCase))
			{
				string_ = smethod_577(string_, 0, smethod_476(string_) - 4);
			}
			if (smethod_587(string_, string_0, StringComparison.OrdinalIgnoreCase))
			{
				list.Add(gClass);
			}
		}
		return list.ToArray();
	}

	static void smethod_148(Enum7 enum7_0, Class58 class58_0, Class53 class53_0, Enum12 enum12_0)
	{
		if (Class49.bool_0)
		{
			Class52.smethod_41()(ref class53_0.struct18_0, enum7_0, class58_0, enum12_0);
		}
		else
		{
			Class52.smethod_39()(ref class53_0.struct18_0, enum7_0, class58_0, enum12_0);
		}
	}

	[DllImport("kernel32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	static extern bool IsWow64Process(IntPtr intptr_0, out bool bool_0);

	[DllImport("psapi.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	static extern bool EnumProcessModules(IntPtr intptr_0, [Out][MarshalAs(UnmanagedType.LPArray)] IntPtr[] intptr_1, uint uint_0, out uint uint_1);

	static void smethod_149(Class56 class56_0, Class56.Struct11 struct11_0)
	{
		class56_0.method_1(Class56.smethod_0<Class56.Struct11, Class56.Struct6>(struct11_0));
	}

	static bool smethod_150(Class77 class77_0)
	{
		if (!(class77_0.method_0() == IntPtr.Zero) && IsWindow(class77_0.method_0()))
		{
			class77_0.method_4(GetWindowThreadProcessId(class77_0.method_0(), out int int_));
			class77_0.method_3(int_);
			return true;
		}
		return false;
	}

	unsafe static int smethod_151(byte[] byte_0, byte[] byte_1, int int_0 = 0)
	{
		if (int_0 + byte_1.Length > byte_0.Length)
		{
			return -1;
		}
		fixed (byte* ptr = byte_0)
		{
			fixed (byte* ptr4 = byte_1)
			{
				byte* ptr2 = ptr + int_0;
				byte* ptr3 = ptr + byte_0.Length;
				byte* ptr5 = ptr4;
				byte* ptr6 = ptr4 + byte_1.Length;
				for (; ptr2 != ptr3; ptr2++)
				{
					byte* ptr7 = ptr2;
					byte* ptr8 = ptr5;
					while (*ptr7 == *ptr8)
					{
						ptr7++;
						ptr8++;
						if (ptr8 != ptr6)
						{
							if (ptr7 == ptr3)
							{
								return -1;
							}
							continue;
						}
						return (int)(ptr2 - ptr);
					}
				}
			}
		}
		return -1;
	}

	static bool smethod_152(Class83 class83_0, IntPtr intptr_0 = -1, int int_0)
	{
		return WaitForSingleObject(intptr_0, (int_0 == -1) ? uint.MaxValue : ((uint)int_0)) == 0;
	}

	[DllImport("shell32.dll")]
	static extern uint DragQueryFile(IntPtr intptr_0, uint uint_0, [Out] StringBuilder stringBuilder_0, uint uint_1);

	static GForm0.Class21[] smethod_153(GForm0 gform0_0)
	{
		return (from DataGridViewRow dataGridViewRow_0 in smethod_494(gform0_0.dataGridView_0)
			select (GForm0.Class21)GForm0.Class23.smethod_0((DataGridViewBand)dataGridViewRow_0) into class21_0
			where class21_0.method_0().bool_0
			select class21_0).ToArray();
	}

	static GClass2[] smethod_154()
	{
		uint num = 0u;
		List<GClass2> list = new List<GClass2>
		{
			Capacity = 0
		};
		uint num2;
		uint uint_;
		do
		{
			num += 1024;
			uint[] array = new uint[num];
			num2 = (uint)(array.Length * 4);
			EnumProcesses(array, num2, out uint_);
			uint num3 = uint_ / 4;
			list.Capacity += (int)num3;
			for (uint num4 = num - 1024; num4 < num3; num4++)
			{
				GClass2 gClass = new GClass2(array[num4]);
				if (smethod_102(gClass))
				{
					list.Add(gClass);
				}
			}
		}
		while (num2 == uint_);
		return list.ToArray();
	}

	[DllImport("kernel32.dll")]
	static extern bool Thread32First(IntPtr intptr_0, ref Class124.Struct43 struct43_0);

	static void smethod_155(Stream0 stream0_0)
	{
		if (!stream0_0.bool_0)
		{
			throw smethod_588((string)null, Class178.smethod_0(13205));
		}
	}

	static void smethod_156(Class5 class5_0, long long_0)
	{
		smethod_440(smethod_463((BinaryReader)class5_0), long_0);
	}

	static void smethod_157(GForm0 gform0_0, string string_0, Exception exception_0)
	{
		GForm0.Class31 closure8_0 = new GForm0.Class31();
		closure8_0.gform0_0 = gform0_0;
		closure8_0.string_0 = string_0;
		closure8_0.exception_0 = exception_0;
		smethod_589((Control)gform0_0, (Delegate)(MethodInvoker)delegate
		{
			GForm0.Class31.smethod_0((IWin32Window)closure8_0.gform0_0, smethod_340(closure8_0.string_0, closure8_0.exception_0, bool_0: true), Class178.smethod_0(599), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		});
	}

	[DllImport("kernel32.dll", SetLastError = true)]
	static extern uint WaitForSingleObject(IntPtr intptr_0, uint uint_0);

	static void smethod_158(Class165 class165_0)
	{
		Class159 @class = class165_0.class154_0.method_6().method_1();
		smethod_590(class165_0.binaryWriter_0, (ushort)@class.method_0());
		@class.method_3((ushort)class165_0.class154_0.method_8().Count);
		smethod_590(class165_0.binaryWriter_0, @class.method_2());
		smethod_516(class165_0.binaryWriter_0, @class.method_4());
		smethod_516(class165_0.binaryWriter_0, @class.method_6());
		smethod_516(class165_0.binaryWriter_0, @class.method_8());
		smethod_590(class165_0.binaryWriter_0, @class.method_10());
		smethod_590(class165_0.binaryWriter_0, (ushort)@class.method_12());
	}

	static Class167 smethod_159(Class154 class154_0, Class5 class5_0)
	{
		Class157 @class = class154_0.method_6().method_3().imethod_49()[9];
		if (@class.method_0() != 0 && @class.method_2() != 0)
		{
			long num = smethod_134(class154_0, @class.method_0());
			if (num == -1L || !class5_0.imethod_0(num))
			{
				return null;
			}
			if (!class5_0.imethod_0(num + @class.method_2()))
			{
				return null;
			}
			smethod_156(class5_0, num);
			return new Class167(class5_0, class154_0);
		}
		return null;
	}

	static Class59 smethod_160(uint uint_0, IntPtr intptr_0, Class58 class58_0)
	{
		Class59 @class = new Class59();
		Class52.smethod_51()(@class, class58_0, intptr_0, uint_0);
		return @class;
	}

	[DllImport("kernel32.dll")]
	static extern bool SetThreadContext(IntPtr intptr_0, IntPtr intptr_1);

	static List<Class164> smethod_161(Class5 class5_0, Class148 class148_0, Class154 class154_0)
	{
		List<Class164> list = new List<Class164>();
		ulong ulong_;
		while ((ulong_ = ((!smethod_19(class154_0)) ? smethod_591((BinaryReader)class5_0) : smethod_441((BinaryReader)class5_0))) != 0L)
		{
			Class164 @class = new Class164();
			@class.method_1(ulong_);
			Class164 class2 = @class;
			class2.method_8((class2.method_0() & (ulong)(smethod_19(class154_0) ? 2147483648L : long.MinValue)) > 0L);
			if (!class2.method_7())
			{
				long num = smethod_134(class154_0, (uint)class2.method_0());
				long long_ = smethod_442(smethod_463((BinaryReader)class5_0));
				if (num != -1L && class5_0.imethod_0(num))
				{
					smethod_156(class5_0, num);
					class2.method_6(smethod_464((BinaryReader)class5_0));
					class2.method_5(smethod_397(class5_0));
				}
				smethod_156(class5_0, long_);
			}
			else
			{
				class2.method_3((ushort)(class2.method_0() & 0xFFFFuL));
			}
			list.Add(class2);
		}
		return list;
	}

	static void smethod_162(Class165 class165_0)
	{
		Interface2 @interface = class165_0.class154_0.method_6().method_3();
		smethod_590(class165_0.binaryWriter_0, @interface.imethod_0());
		if (smethod_19(class165_0.class154_0))
		{
			smethod_444(class165_0.binaryWriter_0, @interface.imethod_1());
			smethod_444(class165_0.binaryWriter_0, @interface.imethod_3());
			smethod_516(class165_0.binaryWriter_0, @interface.imethod_5());
			smethod_516(class165_0.binaryWriter_0, @interface.imethod_7());
			smethod_516(class165_0.binaryWriter_0, @interface.imethod_9());
			smethod_516(class165_0.binaryWriter_0, @interface.imethod_11());
			smethod_516(class165_0.binaryWriter_0, @interface.imethod_13());
			smethod_516(class165_0.binaryWriter_0, @interface.imethod_15());
			smethod_516(class165_0.binaryWriter_0, (uint)@interface.imethod_17());
			smethod_516(class165_0.binaryWriter_0, @interface.imethod_18());
			smethod_516(class165_0.binaryWriter_0, @interface.imethod_19());
			smethod_590(class165_0.binaryWriter_0, @interface.imethod_20());
			smethod_590(class165_0.binaryWriter_0, @interface.imethod_21());
			smethod_590(class165_0.binaryWriter_0, @interface.imethod_22());
			smethod_590(class165_0.binaryWriter_0, @interface.imethod_24());
			smethod_590(class165_0.binaryWriter_0, @interface.imethod_26());
			smethod_590(class165_0.binaryWriter_0, @interface.imethod_27());
			smethod_516(class165_0.binaryWriter_0, @interface.imethod_28());
			smethod_516(class165_0.binaryWriter_0, @interface.imethod_29());
			smethod_516(class165_0.binaryWriter_0, @interface.imethod_31());
			smethod_516(class165_0.binaryWriter_0, @interface.imethod_32());
			smethod_590(class165_0.binaryWriter_0, (ushort)@interface.imethod_34());
			smethod_590(class165_0.binaryWriter_0, (ushort)@interface.imethod_35());
			smethod_516(class165_0.binaryWriter_0, (uint)@interface.imethod_37());
			smethod_516(class165_0.binaryWriter_0, (uint)@interface.imethod_39());
			smethod_516(class165_0.binaryWriter_0, (uint)@interface.imethod_41());
			smethod_516(class165_0.binaryWriter_0, (uint)@interface.imethod_43());
			smethod_516(class165_0.binaryWriter_0, @interface.imethod_45());
			smethod_516(class165_0.binaryWriter_0, @interface.imethod_47());
		}
		else
		{
			smethod_444(class165_0.binaryWriter_0, @interface.imethod_1());
			smethod_444(class165_0.binaryWriter_0, @interface.imethod_3());
			smethod_516(class165_0.binaryWriter_0, @interface.imethod_5());
			smethod_516(class165_0.binaryWriter_0, @interface.imethod_7());
			smethod_516(class165_0.binaryWriter_0, @interface.imethod_9());
			smethod_516(class165_0.binaryWriter_0, @interface.imethod_11());
			smethod_516(class165_0.binaryWriter_0, @interface.imethod_13());
			smethod_592(class165_0.binaryWriter_0, @interface.imethod_17());
			smethod_516(class165_0.binaryWriter_0, @interface.imethod_18());
			smethod_516(class165_0.binaryWriter_0, @interface.imethod_19());
			smethod_590(class165_0.binaryWriter_0, @interface.imethod_20());
			smethod_590(class165_0.binaryWriter_0, @interface.imethod_21());
			smethod_590(class165_0.binaryWriter_0, @interface.imethod_22());
			smethod_590(class165_0.binaryWriter_0, @interface.imethod_24());
			smethod_590(class165_0.binaryWriter_0, @interface.imethod_26());
			smethod_590(class165_0.binaryWriter_0, @interface.imethod_27());
			smethod_516(class165_0.binaryWriter_0, @interface.imethod_28());
			smethod_516(class165_0.binaryWriter_0, @interface.imethod_29());
			smethod_516(class165_0.binaryWriter_0, @interface.imethod_31());
			smethod_516(class165_0.binaryWriter_0, @interface.imethod_32());
			smethod_590(class165_0.binaryWriter_0, (ushort)@interface.imethod_34());
			smethod_590(class165_0.binaryWriter_0, (ushort)@interface.imethod_35());
			smethod_592(class165_0.binaryWriter_0, @interface.imethod_37());
			smethod_592(class165_0.binaryWriter_0, @interface.imethod_39());
			smethod_592(class165_0.binaryWriter_0, @interface.imethod_41());
			smethod_592(class165_0.binaryWriter_0, @interface.imethod_43());
			smethod_516(class165_0.binaryWriter_0, @interface.imethod_45());
			smethod_516(class165_0.binaryWriter_0, @interface.imethod_47());
		}
		Class157[] array = @interface.imethod_49();
		foreach (Class157 @class in array)
		{
			smethod_516(class165_0.binaryWriter_0, @class.method_0());
			smethod_516(class165_0.binaryWriter_0, @class.method_2());
		}
	}

	static void smethod_163(Class53 class53_0, Class63 class63_0, Class63 class63_1)
	{
		smethod_136(class53_0, Enum7.const_575, (Class56)class63_0, (Class56)class63_1);
	}

	static Class113[] smethod_164(Class112 class112_0)
	{
		Class113[] array = new Class113[smethod_272(class112_0)];
		IntPtr intptr_ = smethod_219((Class96)class112_0, 3);
		int num = smethod_357(smethod_449(typeof(Class113).TypeHandle));
		for (int i = 0; i < smethod_361(class112_0); i++)
		{
			int num2 = i;
			Class113 @class = new Class113(intptr_.smethod_8(i * num), class112_0.method_2());
			@class.method_7(class112_0.method_6());
			array[num2] = @class;
		}
		return array;
	}

	static byte smethod_165()
	{
		while (true)
		{
			byte b = Class127.random_0.smethod_3();
			if ((b >= 64 && b <= 97) || (b > 144 && b < 152))
			{
				continue;
			}
			switch (b)
			{
			case 38:
			case 39:
			case 46:
			case 47:
			case 54:
			case 55:
			case 62:
			case 63:
			case 100:
			case 101:
			case 102:
			case 103:
				continue;
			}
			switch (b)
			{
			case 195:
			case 201:
			case 202:
			case 203:
			case 204:
				continue;
			}
			switch (b)
			{
			case 206:
			case 207:
			case 214:
			case 215:
			case 240:
			case 241:
			case 242:
			case 243:
			case 244:
			case 245:
				continue;
			}
			if (b < 248 || b > 253)
			{
				return b;
			}
		}
	}

	static Class57 smethod_166(int int_0)
	{
		return new Class57((IntPtr)int_0);
	}

	static void smethod_167(Class179.Class182 class182_0, int int_0, int int_1, int int_2)
	{
		while (int_1-- > 0)
		{
			class182_0.byte_0[class182_0.int_0++] = class182_0.byte_0[int_0++];
			class182_0.int_0 &= 32767;
			int_0 &= 0x7FFF;
		}
	}

	static void smethod_168(Class59 class59_0, Class63 class63_0, Class53 class53_0)
	{
		smethod_136(class53_0, Enum7.const_1, (Class56)class63_0, (Class56)class59_0);
	}

	static int smethod_169(Class179.Class182 class182_0, Class179.Class181 class181_0, int int_0)
	{
		int_0 = smethod_593(smethod_593(int_0, 32768 - class182_0.int_1), smethod_394(class181_0));
		int num = 32768 - class182_0.int_0;
		int num2;
		if (int_0 > num)
		{
			num2 = smethod_65(class181_0, class182_0.byte_0, class182_0.int_0, num);
			if (num2 == num)
			{
				num2 += smethod_65(class181_0, class182_0.byte_0, 0, int_0 - num);
			}
		}
		else
		{
			num2 = smethod_65(class181_0, class182_0.byte_0, class182_0.int_0, int_0);
		}
		class182_0.int_0 = (class182_0.int_0 + num2) & 0x7FFF;
		class182_0.int_1 += num2;
		return num2;
	}

	static void smethod_170(Class53 class53_0, Class63 class63_0)
	{
		smethod_347((Class56)class63_0, Enum7.const_419, class53_0);
	}

	static void smethod_171(Class16 class16_0)
	{
		if (!smethod_585(class16_0.string_0))
		{
			return;
		}
		Class154 @class = null;
		try
		{
			FileStream fileStream = smethod_512(class16_0.string_0, FileMode.Open, FileAccess.Read, FileShare.Read);
			try
			{
				@class = Class6.smethod_3<Class8>(fileStream, class16_0.string_0);
				if (@class == null)
				{
					return;
				}
			}
			finally
			{
				if (fileStream != null)
				{
					smethod_446((IDisposable)fileStream);
				}
			}
		}
		catch
		{
			return;
		}
		finally
		{
			@class?.System.IDisposable.Dispose();
		}
		Form0 form = new Form0();
		form.method_1(class16_0);
		form.method_3(@class);
		smethod_521((Form)form);
	}

	static void smethod_172(Class53 class53_0)
	{
		if (!class53_0.method_0() && Class49.bool_0)
		{
			throw smethod_479(Class178.smethod_0(12411));
		}
		smethod_31(class53_0, Enum7.const_464);
	}

	static Stream smethod_173(Class154 class154_0)
	{
		Stream object_ = class154_0.method_28();
		smethod_594((object)object_);
		try
		{
			if (class154_0.method_28() is FileStream)
			{
				return smethod_512(class154_0.method_28().smethod_4(), FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
			}
			smethod_440(class154_0.method_28(), 0L);
			MemoryStream memoryStream = smethod_465();
			class154_0.method_28().smethod_6(memoryStream);
			smethod_440((Stream)memoryStream, 0L);
			return memoryStream;
		}
		finally
		{
			smethod_595((object)object_);
		}
	}

	[DllImport("kernel32.dll", SetLastError = true)]
	static extern IntPtr VirtualAlloc(IntPtr intptr_0, UIntPtr uintptr_0, Class124.Enum33 enum33_0, Class124.Enum34 enum34_0);

	static IntPtr smethod_174(Class82 class82_0, long long_0, Class124.Enum34 enum34_0)
	{
		return class82_0.method_15(IntPtr.Zero, long_0, enum34_0);
	}

	static bool smethod_175(Class166 class166_0, int int_0)
	{
		return smethod_277(class166_0, (long)(int)(smethod_442(smethod_463((BinaryReader)class166_0.class5_0)) - class166_0.long_0), int_0);
	}

	static void smethod_176(string string_0, GForm0 gform0_0, string string_1)
	{
		smethod_469((IWin32Window)gform0_0, smethod_596(new string[5]
		{
			Class178.smethod_0(13250),
			string_1,
			Class178.smethod_0(13291),
			string_0,
			Class178.smethod_0(13308)
		}), Class178.smethod_0(599), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
	}

	static IntPtr smethod_177(Class90 class90_0, IntPtr intptr_0, IntPtr intptr_1, byte[] byte_0, out Class124.Struct54 struct54_0, out int int_0, out int int_1, ref int int_2)
	{
		Class53 class53_ = new Class53();
		Class58 class58_ = smethod_48(class53_);
		Class58 class58_2 = smethod_48(class53_);
		Class58 class58_3 = smethod_48(class53_);
		Class58 class58_4 = smethod_48(class53_);
		Class58 class58_5 = smethod_48(class53_);
		Class58 class58_6 = smethod_48(class53_);
		smethod_366(class53_, smethod_324(class58_4, 0L));
		Class63[] array = new Class63[15]
		{
			Class49.class63_53,
			Class49.class63_54,
			Class49.class63_55,
			Class49.class63_56,
			Class49.class63_58,
			Class49.class63_59,
			Class49.class63_60,
			Class49.class63_61,
			Class49.class63_62,
			Class49.class63_63,
			Class49.class63_64,
			Class49.class63_65,
			Class49.class63_66,
			Class49.class63_67,
			Class49.class63_68
		};
		array.smethod_4();
		smethod_20(class53_);
		Class63[] array2 = array;
		foreach (Class63 class63_ in array2)
		{
			smethod_82(class53_, class63_);
		}
		ulong num = (ulong)((long)struct54_0.ulong_16 - (long)(IntPtr.Size * (2 + array.Length))) % 16uL;
		if (num != 0L)
		{
			Class63 class63_2 = Class49.class63_57;
			Class57 class57_ = smethod_124(num);
			smethod_189(class63_2, class57_, class53_);
		}
		smethod_258(class53_, Class49.class63_54, smethod_324(class58_, 0L));
		Class63 class63_3 = new Class63[6]
		{
			Class49.class63_53,
			Class49.class63_55,
			Class49.class63_56,
			Class49.class63_58,
			Class49.class63_59,
			Class49.class63_60
		}.smethod_2();
		smethod_301(class53_, class63_3, new Class57(intptr_0));
		smethod_367(class63_3, class53_);
		smethod_75(class53_, smethod_324(class58_3, 0L), Class49.class63_53);
		Class63 class63_4 = Class49.class63_53;
		Class63 class63_5 = Class49.class63_53;
		smethod_305(class63_4, class63_5, class53_);
		smethod_91(class58_5, Enum12.const_0, class53_);
		smethod_301(class53_, class63_3, new Class57(intptr_1));
		smethod_367(class63_3, class53_);
		smethod_75(class53_, smethod_125(class58_6, 0L), Class49.class63_37);
		smethod_36(class53_, class58_5);
		Class59 class59_ = smethod_125(class58_2, 0L);
		Class57 class57_2 = smethod_166(1);
		smethod_126(class57_2, class59_, class53_);
		if (num != 0L)
		{
			smethod_358(class53_, Class49.class63_57, smethod_124(num));
		}
		smethod_597((Array)array);
		array2 = array;
		foreach (Class63 class63_6 in array2)
		{
			smethod_170(class53_, class63_6);
		}
		smethod_292(class53_);
		smethod_342(class53_);
		smethod_198(class53_, 8u);
		smethod_36(class53_, class58_);
		smethod_315(class53_, byte_0);
		smethod_198(class53_, 8u);
		smethod_36(class53_, class58_4);
		smethod_98(class53_, struct54_0.ulong_28);
		smethod_36(class53_, class58_3);
		int_1 = smethod_247(class53_);
		smethod_117(class53_, IntPtr.Zero);
		smethod_198(class53_, 8u);
		int_2 = smethod_247(class53_);
		smethod_36(class53_, class58_6);
		smethod_431(class53_, 0u);
		smethod_198(class53_, 8u);
		smethod_36(class53_, class58_2);
		int_0 = smethod_247(class53_);
		smethod_431(class53_, 0u);
		return smethod_61(class53_, (Class84)class90_0);
	}

	[DllImport("kernel32.dll")]
	static extern int VirtualQuery(IntPtr intptr_0, out Class124.Struct46 struct46_0, uint uint_0);

	static List<Class75> smethod_178(GClass2 gclass2_0)
	{
		List<Class75> list = new List<Class75>();
		IEnumerator<int> enumerator = smethod_66(gclass2_0).GetEnumerator();
		try
		{
			while (smethod_511((IEnumerator)enumerator))
			{
				int current = enumerator.Current;
				Class75 @class = new Class75(gclass2_0, current);
				if (smethod_70(@class))
				{
					list.Add(@class);
				}
			}
			return list;
		}
		finally
		{
			if (enumerator != null)
			{
				smethod_446((IDisposable)enumerator);
			}
		}
	}

	[DllImport("kernel32", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
	static extern IntPtr GetProcAddress(IntPtr intptr_0, string string_0);

	[DllImport("kernel32.dll", SetLastError = true)]
	static extern bool VirtualProtect(IntPtr intptr_0, UIntPtr uintptr_0, Class124.Enum34 enum34_0, out Class124.Enum34 enum34_1);

	static byte[] smethod_179()
	{
		return (byte[])smethod_548(smethod_123(), Class178.smethod_0(13538), Class68.cultureInfo_0);
	}

	static void smethod_180(object object_0, Class47 class47_0 = 2, Class47.Enum6 enum6_0)
	{
		if (object_0 is Class47.Class48 @class)
		{
			smethod_258(class47_0.class53_0, Class49.class63_37, smethod_217(class47_0, @class.method_0(), 0L));
			smethod_39(Class49.class63_37, class47_0, enum6_0);
			return;
		}
		Class57 class2 = object_0.smethod_0();
		if (!smethod_49((Class56)class2, (Class56)null))
		{
			Class63 class3 = object_0 as Class63;
			if (smethod_386((Class62)null, (Class62)class3))
			{
				smethod_39(class3, class47_0, enum6_0);
				return;
			}
			Class59 class59_ = object_0 as Class59;
			if (!smethod_273(class59_, (Class59)null))
			{
				throw smethod_479(Class178.smethod_0(13555));
			}
			smethod_423(enum6_0, class47_0, class59_);
		}
		else
		{
			smethod_112(enum6_0, class2, class47_0);
		}
	}

	static string smethod_181(ThreadPriorityLevel threadPriorityLevel_0)
	{
		string text = threadPriorityLevel_0.ToString();
		int num = smethod_476(text);
		for (int i = 1; i < num; i++)
		{
			if (char.IsUpper(smethod_517(text, i)))
			{
				text = smethod_598(text, i, Class178.smethod_0(13584));
				break;
			}
		}
		return text;
	}

	static GClass2 smethod_182(IntPtr intptr_0, int int_0)
	{
		GClass2 gClass = new GClass2((uint)int_0);
		gClass.method_11(intptr_0);
		GClass2 gClass2 = gClass;
		if (smethod_102(gClass2))
		{
			return gClass2;
		}
		return null;
	}

	static bool smethod_183(IntPtr intptr_0)
	{
		if (VirtualQuery(intptr_0, out Class124.Struct46 struct46_, (uint)smethod_449(typeof(Class124.Struct46).TypeHandle).smethod_7()) == 0)
		{
			return false;
		}
		if ((struct46_.enum34_1 & Class124.Enum34.flag_5) == 0 && (struct46_.enum34_1 & Class124.Enum34.flag_1) == 0)
		{
			return (struct46_.enum34_1 & Class124.Enum34.flag_2) != 0;
		}
		return true;
	}

	static void smethod_184(Encoding encoding_0, GClass4 gclass4_0, string string_0)
	{
		smethod_78(smethod_510(encoding_0, string_0), gclass4_0);
	}

	static string smethod_185(IEnumerable<byte> ienumerable_0)
	{
		StringBuilder stringBuilder = smethod_599();
		IEnumerator<byte> enumerator = ienumerable_0.GetEnumerator();
		try
		{
			while (smethod_511((IEnumerator)enumerator))
			{
				byte current = enumerator.Current;
				if (current != 0)
				{
					smethod_534(stringBuilder, (char)current);
					continue;
				}
				break;
			}
		}
		finally
		{
			if (enumerator != null)
			{
				smethod_446((IDisposable)enumerator);
			}
		}
		return smethod_538((object)stringBuilder);
	}

	static Class96.Class168 smethod_186(Type type_0, int int_0)
	{
		return new Class96.Class168
		{
			int_0 = smethod_240(type_0) + int_0,
			bool_0 = true
		};
	}

	static Class56.Struct8 smethod_187(Class56 class56_0)
	{
		return Class56.smethod_0<Class56.Struct6, Class56.Struct8>(class56_0.method_0());
	}

	static void smethod_188(IntPtr intptr_0)
	{
		if (Class49.delegate0_0 == null)
		{
			Class49.delegate0_0 = smethod_204();
		}
		Class49.delegate0_0(intptr_0);
	}

	static void smethod_189(Class63 class63_0, Class57 class57_0, Class53 class53_0)
	{
		smethod_136(class53_0, Enum7.const_560, (Class56)class63_0, (Class56)class57_0);
	}

	static void smethod_190()
	{
		try
		{
			Class177.smethod_0();
		}
		catch (Exception)
		{
		}
	}

	static bool smethod_191(out string string_0)
	{
		string_0 = null;
		try
		{
			if (smethod_600())
			{
				Class20 @class = new Class20();
				try
				{
					string_0 = smethod_601((WebClient)@class, Class178.smethod_0(13589));
					Version version_ = smethod_531(smethod_530(smethod_602()));
					string text = smethod_497(Class178.smethod_0(13690), (object)smethod_532(version_), (object)smethod_535(version_));
					if (smethod_536(version_) != 0)
					{
						text = smethod_571((object)text, (object)Class178.smethod_0(952), (object)smethod_536(version_));
					}
					return smethod_603(string_0, text);
				}
				finally
				{
					if (@class != null)
					{
						smethod_446((IDisposable)@class);
					}
				}
			}
			return false;
		}
		catch
		{
			return false;
		}
	}

	static Class96.Class168 smethod_192(Type type_0, int int_0)
	{
		return new Class96.Class168
		{
			int_0 = smethod_240(type_0) * int_0
		};
	}

	static Class57 smethod_193(long long_0)
	{
		if (!Class127.bool_0)
		{
			return new Class57((IntPtr)(int)long_0);
		}
		return new Class57((IntPtr)long_0);
	}

	static GClass1 smethod_194(Class69 class69_0, IntPtr intptr_0)
	{
		Class69.Class71 closure8_0 = new Class69.Class71();
		closure8_0.intptr_0 = intptr_0;
		return class69_0.Find((GClass1 gclass1_0) => gclass1_0.method_0() == closure8_0.intptr_0);
	}

	unsafe static IntPtr smethod_195(Class86 class86_0, IntPtr intptr_0, GClass1 gclass1_0)
	{
		byte[] array = class86_0.method_10<byte>(intptr_0, 512);
		int num = smethod_373(array, Class178.smethod_0(13703), 0);
		if (num == -1)
		{
			throw smethod_479(Class178.smethod_0(13712));
		}
		Array.Resize(ref array, num);
		num = smethod_373(array, Class178.smethod_0(13769), 0);
		if (num == -1)
		{
			throw smethod_479(Class178.smethod_0(13774));
		}
		fixed (byte* ptr = array)
		{
			Struct30 @struct = default(Struct30);
			@struct.uint_1 = 0u;
			@struct.pByte_0 = ptr + num;
			Struct30 struct30_ = @struct;
			byte* ptr2 = ptr + array.Length;
			int num2;
			while (struct30_.pByte_0 < ptr2 && (num2 = smethod_220(ref struct30_)) > 0)
			{
				if (!smethod_604(struct30_.struct26_0.method_0(), Class178.smethod_0(13835)))
				{
					struct30_.pByte_0 += num2;
					continue;
				}
				num = (int)(struct30_.pByte_0 - ptr);
				break;
			}
		}
		if (num != -1)
		{
			int num3 = smethod_605(array, num + 1);
			IntPtr intPtr = intptr_0.smethod_8(num + 5 + num3);
			if ((ulong)(long)intPtr >= (ulong)(long)gclass1_0.method_0() && (ulong)(long)intPtr < (ulong)((long)intPtr + gclass1_0.method_4()))
			{
				array = class86_0.method_10<byte>(intPtr, 15);
				if (!Class127.bool_7)
				{
					string string_ = Class178.smethod_0(14010);
					string string_2 = Class178.smethod_0(14027);
					if (!smethod_40(0, string_, array, string_2))
					{
						throw smethod_503(Class178.smethod_0(14044));
					}
				}
				return intPtr;
			}
			throw smethod_503(Class178.smethod_0(13929));
		}
		throw smethod_503(Class178.smethod_0(13844));
	}

	static ICryptoTransform smethod_196(bool bool_0, byte[] byte_0, byte[] byte_1)
	{
		DESCryptoServiceProvider dESCryptoServiceProvider = smethod_606();
		try
		{
			return bool_0 ? smethod_608((SymmetricAlgorithm)dESCryptoServiceProvider, byte_1, byte_0) : smethod_607((SymmetricAlgorithm)dESCryptoServiceProvider, byte_1, byte_0);
		}
		finally
		{
			if (dESCryptoServiceProvider != null)
			{
				smethod_446((IDisposable)dESCryptoServiceProvider);
			}
		}
	}

	static void smethod_197(int int_0, Class47 class47_0, Class63 class63_0)
	{
		Class63[] array = new Class63[4]
		{
			Class49.class63_54,
			Class49.class63_55,
			Class49.class63_61,
			Class49.class63_62
		};
		if (int_0 < 4)
		{
			smethod_313(class47_0.class53_0, array[int_0], class63_0);
			return;
		}
		smethod_313(class47_0.class53_0, Class49.class63_53, class63_0);
		smethod_75(class47_0.class53_0, smethod_233(Class49.class63_57, (long)(int_0 * 8)), Class49.class63_53);
	}

	static void smethod_198(Class53 class53_0, uint uint_0)
	{
		if (Class49.bool_0)
		{
			Class52.smethod_65()(ref class53_0.struct18_0, uint_0);
		}
		else
		{
			Class52.smethod_63()(ref class53_0.struct18_0, uint_0);
		}
	}

	static uint smethod_199(uint uint_0, uint uint_1)
	{
		if (uint_1 % uint_0 != 0)
		{
			return uint_1 + uint_0 - uint_1 % uint_0;
		}
		return uint_1;
	}

	[DllImport("kernel32.dll", EntryPoint = "SetThreadContext")]
	static extern bool SetThreadContext_1(IntPtr intptr_0, ref Class124.Struct53 struct53_0);

	static void smethod_200(Class5 class5_0, uint uint_0)
	{
		smethod_440(smethod_463((BinaryReader)class5_0), (long)uint_0);
	}

	static void smethod_201(string string_0, string string_1, string string_2, Class154 class154_0, string string_3, GForm0 gform0_0, string string_4, bool bool_0, string string_5, bool bool_1, string string_6)
	{
		if (bool_0)
		{
			if (Class127.bool_1)
			{
				if (Class127.bool_1)
				{
					string string_7 = (smethod_19(class154_0) ? string_4 : string_5);
					smethod_398(class154_0.method_2(), gform0_0, string_1, string_7, string_2);
				}
			}
			else
			{
				smethod_176(string_2, gform0_0, class154_0.method_2());
			}
		}
		else if (smethod_332(gform0_0, class154_0.method_2(), string_2, string_3, bool_1, smethod_609(Class178.smethod_0(14117), (object)string_6)))
		{
			Form3 form = new Form3();
			smethod_29(form, string_0, string_1, smethod_451(Class178.smethod_0(14162), smethod_19(class154_0) ? Class178.smethod_0(14180) : Class178.smethod_0(14175), Class178.smethod_0(93)));
			smethod_521((Form)form);
		}
	}

	static void smethod_202(Class63 class63_0, Class53 class53_0, Class63 class63_1)
	{
		smethod_136(class53_0, Enum7.const_64, (Class56)class63_0, (Class56)class63_1);
	}

	static Class89.Enum44 smethod_203(Class89 class89_0)
	{
		Class89.Enum44 @enum = (Class89.Enum44)0;
		if (class89_0.method_24())
		{
			@enum |= Class89.Enum44.flag_1;
		}
		if (class89_0.method_26())
		{
			@enum |= Class89.Enum44.flag_2;
		}
		if (class89_0.method_28())
		{
			@enum |= Class89.Enum44.flag_3;
		}
		if (class89_0.method_30())
		{
			@enum |= Class89.Enum44.flag_4;
		}
		if (class89_0.method_32())
		{
			@enum |= Class89.Enum44.flag_0;
		}
		return @enum;
	}

	[DllImport("psapi.dll", SetLastError = true)]
	static extern bool EnumProcesses(uint[] uint_0, uint uint_1, out uint uint_2);

	[DllImport("shell32.dll")]
	static extern void DragAcceptFiles(IntPtr intptr_0, bool bool_0);

	static Class49.Delegate0 smethod_204()
	{
		IntPtr intptr_ = smethod_611(smethod_610(((Class55)smethod_51()).intptr_0), 4 * IntPtr.Size);
		if (Class49.bool_0)
		{
			byte[] array = new byte[100];
			smethod_612(intptr_, array, 0, array.Length);
			int num = smethod_412(array, Class178.smethod_0(14185), Class178.smethod_0(14206), 0);
			if (num == -1)
			{
				return null;
			}
			int num2 = smethod_605(array, num + 1);
			return (Class49.Delegate0)smethod_613(intptr_.smethod_8(num + num2 + 5), smethod_449(typeof(Class49.Delegate0).TypeHandle));
		}
		byte[] array2 = new byte[20];
		smethod_612(intptr_, array2, 0, array2.Length);
		int num3 = smethod_412(array2, Class178.smethod_0(14219), Class178.smethod_0(14228), 0);
		if (num3 == -1)
		{
			return null;
		}
		int num4 = smethod_605(array2, num3 + 3);
		IntPtr intptr_2 = intptr_.smethod_8(num3 + 2 + num4 + 5);
		array2 = new byte[100];
		smethod_612(intptr_2, array2, 0, array2.Length);
		num3 = smethod_412(array2, Class178.smethod_0(14233), Class178.smethod_0(14258), 0);
		if (num3 == -1)
		{
			return null;
		}
		num4 = smethod_605(array2, num3 + 1);
		return (Class49.Delegate0)smethod_613(intptr_2.smethod_8(num3 + num4 + 5), smethod_449(typeof(Class49.Delegate0).TypeHandle));
	}

	static void smethod_205(GClass4 gclass4_0)
	{
		if (gclass4_0.class154_0.method_16() == null)
		{
			return;
		}
		int[] array = new int[9];
		smethod_614((Array)array, (RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/);
		int[] source = array;
		int num = 0;
		while (true)
		{
			if (num < gclass4_0.class154_0.method_6().method_3().imethod_47())
			{
				if (gclass4_0.class154_0.method_6().method_3().imethod_49()[num].method_0() == 0 || source.Contains(num))
				{
					num++;
					continue;
				}
				break;
			}
			List<GClass4.Class132> list = gclass4_0.method_6();
			smethod_38(list, gclass4_0);
			gclass4_0.method_7(list);
			smethod_56(list, gclass4_0);
			gclass4_0.method_8(list);
			gclass4_0.method_9(list);
			smethod_93((IEnumerable<GClass4.Class132>)list, gclass4_0);
			smethod_413(list, gclass4_0);
			break;
		}
	}

	static bool smethod_206(Assembly assembly_0, Assembly assembly_1)
	{
		return true;
	}

	static GClass2 smethod_207()
	{
		return smethod_182(GetCurrentProcess(), (int)GetCurrentProcessId());
	}

	static void smethod_208(GForm0 gform0_0, int int_0, string string_0)
	{
		GForm0.Class27 @class = new GForm0.Class27();
		@class.gform0_0 = gform0_0;
		@class.string_0 = string_0;
		@class.int_0 = int_0;
		for (int i = 0; i < @class.int_0; i += 100)
		{
			GForm0.Class28 closure8_0 = new GForm0.Class28();
			closure8_0.class27_0 = @class;
			closure8_0.int_0 = i;
			smethod_615((Control)gform0_0, (Delegate)(Action)delegate
			{
				GForm0.Class28.smethod_1((Control)closure8_0.class27_0.gform0_0.label_1, GForm0.Class28.smethod_0(closure8_0.class27_0.string_0, (object)((float)(closure8_0.class27_0.int_0 - closure8_0.int_0) / 1000f)));
			});
			smethod_616(100);
		}
	}

	static Win32Exception smethod_209(uint uint_0, Class84 class84_0)
	{
		int num = RtlNtStatusToDosError(uint_0);
		if (num == 317L)
		{
			return null;
		}
		Win32Exception ex = smethod_617(num);
		if (!smethod_580(smethod_618((Exception)ex), Class178.smethod_0(14279)))
		{
			return ex;
		}
		return null;
	}

	static void smethod_210(GClass2 gclass2_0)
	{
		Form4 form = new Form4();
		form.method_1(gclass2_0);
		smethod_521((Form)form);
	}

	static Class154 smethod_211(GClass1 gclass1_0)
	{
		Stream0 stream = new Stream0(gclass1_0.gclass2_0, gclass1_0.method_0(), Enum15.const_0, gclass1_0.method_4());
		try
		{
			return Class6.smethod_4(stream, bool_0: false, Enum39.const_1);
		}
		finally
		{
			if (stream != null)
			{
				smethod_446((IDisposable)stream);
			}
		}
	}

	static bool smethod_212(ref IntPtr intptr_0, GForm0 gform0_0, [Out] Enum3 enum3_0, string string_0)
	{
		GForm0.Class30 @class = new GForm0.Class30();
		@class.gform0_0 = gform0_0;
		@class.string_0 = string_0;
		intptr_0 = IntPtr.Zero;
		FileStream fileStream = smethod_512(@class.string_0, FileMode.Open, FileAccess.Read, FileShare.Read);
		try
		{
			Class154 class154_ = Class7.smethod_13(fileStream, @class.string_0);
			if (smethod_19(class154_) != smethod_419(gform0_0.gclass2_0))
			{
				GForm0.Class29 closure8_0 = new GForm0.Class29();
				closure8_0.class30_0 = @class;
				closure8_0.string_0 = (smethod_19(class154_) ? Class178.smethod_0(14313) : Class178.smethod_0(14304));
				closure8_0.string_1 = (smethod_419(gform0_0.gclass2_0) ? Class178.smethod_0(14313) : Class178.smethod_0(14304));
				smethod_589((Control)gform0_0, (Delegate)(MethodInvoker)delegate
				{
					GForm0.Class29.smethod_2((IWin32Window)closure8_0.class30_0.gform0_0, GForm0.Class29.smethod_1(new string[9]
					{
						Class178.smethod_0(3661),
						closure8_0.string_0,
						Class178.smethod_0(3738),
						GForm0.Class29.smethod_0(closure8_0.class30_0.string_0),
						Class178.smethod_0(3747),
						closure8_0.string_1,
						Class178.smethod_0(3760),
						closure8_0.class30_0.gform0_0.gclass2_0.method_2(),
						Class178.smethod_0(3777)
					}), Class178.smethod_0(599), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				});
				return false;
			}
		}
		finally
		{
			if (fileStream != null)
			{
				smethod_446((IDisposable)fileStream);
			}
		}
		Class14 class14_ = Class12.class12_0.class14_0;
		string string_ = @class.string_0;
		if (class14_.bool_2)
		{
			@class.string_0 = smethod_146(Class178.smethod_0(10075));
		}
		if (enum3_0 != 0)
		{
			if (smethod_604(string_, @class.string_0))
			{
				string text = smethod_584(smethod_523(@class.string_0), smethod_509(smethod_619(@class.string_0), Class178.smethod_0(14322)));
				string text2 = smethod_620(@class.string_0);
				@class.string_0 = smethod_509(text, text2);
				try
				{
					if (smethod_585(@class.string_0))
					{
						smethod_506(@class.string_0);
					}
				}
				catch
				{
					int num = 1;
					while (smethod_585(@class.string_0 = smethod_621(new object[4]
					{
						text,
						Class178.smethod_0(14339),
						num,
						text2
					})))
					{
						num++;
					}
				}
			}
			smethod_320(gform0_0, string_, @class.string_0);
		}
		else if (smethod_603(string_, @class.string_0))
		{
			smethod_622(string_, @class.string_0);
		}
		Enum4 enum4_ = class14_.Enum4_0;
		try
		{
			if (enum4_ == Enum4.const_4)
			{
				Class13 class13_ = class14_.class13_0;
				Class89 class2 = new Class89(gform0_0.gclass2_0);
				try
				{
					class2.method_18(class13_.bool_0);
					class2.method_25(class13_.bool_2);
					class2.method_31(class13_.bool_1);
					class2.method_27(class14_.bool_3);
					class2.method_33(class13_.bool_3);
					intptr_0 = class2.vmethod_7(@class.string_0);
					if (class2.method_34() != null)
					{
						throw class2.method_34();
					}
				}
				finally
				{
					if (class2 != null)
					{
						smethod_446((IDisposable)class2);
					}
				}
			}
			else
			{
				Class85 class3 = (Class85)smethod_623(GForm0.dictionary_0[enum4_], new object[1] { gform0_0.gclass2_0 });
				class3.method_18(class14_.class13_0.bool_0);
				intptr_0 = class3.vmethod_7(@class.string_0);
				if (class14_.bool_3)
				{
					try
					{
						Class94 class4 = new Class94(gform0_0.gclass2_0);
						try
						{
							class4.method_19(intptr_0);
						}
						finally
						{
							if (class4 != null)
							{
								smethod_446((IDisposable)class4);
							}
						}
					}
					catch (Exception exception_)
					{
						smethod_157(gform0_0, smethod_451(Class178.smethod_0(14344), smethod_542(string_), Class178.smethod_0(14405)), exception_);
					}
				}
				if (class14_.bool_4)
				{
					try
					{
						smethod_322(new Class129(gform0_0.gclass2_0), intptr_0);
					}
					catch (Exception exception_2)
					{
						smethod_157(gform0_0, smethod_451(Class178.smethod_0(14410), smethod_542(string_), Class178.smethod_0(14471)), exception_2);
					}
				}
			}
			if (intptr_0 == IntPtr.Zero)
			{
				throw smethod_624(Class178.smethod_0(14476));
			}
			return true;
		}
		catch (Exception exception_3)
		{
			smethod_157(gform0_0, smethod_596(new string[5]
			{
				Class178.smethod_0(14557),
				smethod_542(string_),
				Class178.smethod_0(14606),
				gform0_0.gclass2_0.method_2(),
				Class178.smethod_0(14619)
			}), exception_3);
			return false;
		}
	}

	static void smethod_213(Class5 class5_0, int int_0)
	{
		Stream stream_ = smethod_463((BinaryReader)class5_0);
		smethod_440(stream_, smethod_442(stream_) + int_0);
	}

	static Class56.Struct7 smethod_214(Class56 class56_0)
	{
		return Class56.smethod_0<Class56.Struct6, Class56.Struct7>(class56_0.method_0());
	}

	static Class56.Struct11 smethod_215(Class56 class56_0)
	{
		return Class56.smethod_0<Class56.Struct6, Class56.Struct11>(class56_0.method_0());
	}

	static void smethod_216(Enum12 enum12_0, Class58 class58_0 = 0u, Class53 class53_0)
	{
		smethod_251(class58_0, enum12_0, class53_0, Enum7.const_223);
	}

	static Class59 smethod_217(Class47 class47_0, Class58 class58_0 = 0L, long long_0)
	{
		if (class47_0.bool_0)
		{
			class47_0.class53_0.struct18_0.uint_2 |= 8u;
			return smethod_125(class58_0, long_0);
		}
		return smethod_324(class58_0, long_0);
	}

	[DllImport("psapi.dll")]
	static extern uint GetProcessImageFileName(IntPtr intptr_0, [Out] StringBuilder stringBuilder_0, uint uint_0);

	static void smethod_218(Class53 class53_0, int int_0)
	{
		smethod_303(4L, (object)int_0, class53_0);
	}

	static IntPtr smethod_219(Class96 class96_0, int int_0)
	{
		return class96_0.method_17().smethod_8(class96_0.int_1[int_0]);
	}

	static int smethod_220(ref Struct30 struct30_0)
	{
		return Class67.delegate44_0(ref struct30_0);
	}

	static IntPtr smethod_221(GClass1 gclass1_0, string string_0 = false, bool bool_0)
	{
		return gclass1_0.method_14(string_0, bool_0);
	}

	static void smethod_222(Class47 class47_0 = -1, int int_0)
	{
		if (class47_0.bool_0)
		{
			smethod_313(class47_0.class53_0, Class49.class63_41, Class49.class63_42);
			smethod_170(class47_0.class53_0, Class49.class63_42);
			smethod_355(class47_0.class53_0, smethod_166((int_0 == -1) ? 4 : int_0));
		}
		else
		{
			smethod_421(class47_0.class53_0, Class49.class63_54, smethod_233(Class49.class63_57, 8L));
			smethod_421(class47_0.class53_0, Class49.class63_55, smethod_233(Class49.class63_57, 16L));
			smethod_421(class47_0.class53_0, Class49.class63_61, smethod_233(Class49.class63_57, 24L));
			smethod_421(class47_0.class53_0, Class49.class63_62, smethod_233(Class49.class63_57, 32L));
			if (class47_0.bool_1)
			{
				smethod_411((byte)232, class47_0.class53_0);
				smethod_431(class47_0.class53_0, 0u);
				smethod_411((byte)199, class47_0.class53_0);
				smethod_411((byte)68, class47_0.class53_0);
				smethod_411((byte)36, class47_0.class53_0);
				smethod_411((byte)4, class47_0.class53_0);
				smethod_411((byte)35, class47_0.class53_0);
				smethod_411((byte)0, class47_0.class53_0);
				smethod_411((byte)0, class47_0.class53_0);
				smethod_411((byte)0, class47_0.class53_0);
				smethod_411((byte)131, class47_0.class53_0);
				smethod_411((byte)4, class47_0.class53_0);
				smethod_411((byte)36, class47_0.class53_0);
				smethod_411((byte)13, class47_0.class53_0);
				smethod_411((byte)203, class47_0.class53_0);
				class47_0.class53_0.struct18_0.uint_2 |= 8u;
				smethod_421(class47_0.class53_0, Class49.class63_41, smethod_125(class47_0.class58_1, 0L));
				smethod_355(class47_0.class53_0, smethod_166((int_0 == -1) ? 4 : int_0));
				smethod_223(class47_0);
				smethod_36(class47_0.class53_0, class47_0.class58_1);
				smethod_431(class47_0.class53_0, 0u);
			}
			else
			{
				smethod_342(class47_0.class53_0);
			}
		}
		if (smethod_49((Class56)class47_0.class58_0, (Class56)null))
		{
			smethod_223(class47_0);
			smethod_36(class47_0.class53_0, class47_0.class58_0);
			class47_0.method_3(smethod_247(class47_0.class53_0));
			smethod_315(class47_0.class53_0, new byte[class47_0.int_0]);
		}
	}

	static void smethod_223(Class47 class47_0)
	{
		smethod_198(class47_0.class53_0, class47_0.bool_0 ? 4u : 8u);
	}

	static bool smethod_224(Class129 class129_0, GClass1 gclass1_0)
	{
		return smethod_132(class129_0, gclass1_0.method_10() ? ((Class117)smethod_250(class129_0.method_0())) : ((Class117)smethod_364(class129_0.method_0())), gclass1_0.method_0());
	}

	static Class146 smethod_225(Class154 class154_0, Class5 class5_0)
	{
		Class157 @class = class154_0.method_6().method_3().imethod_49()[5];
		if (@class.method_0() != 0 && @class.method_2() != 0)
		{
			long num = smethod_134(class154_0, @class.method_0());
			if (num != -1L && class5_0.imethod_0(num))
			{
				if (num + @class.method_2() > smethod_447(smethod_463((BinaryReader)class5_0)))
				{
					return null;
				}
				smethod_156(class5_0, num);
				return new Class146(class5_0, class154_0);
			}
			return null;
		}
		return null;
	}

	static GClass1 smethod_226(GClass1 gclass1_0, string string_0)
	{
		string string_ = smethod_432(string_0, (string)null, (string)null, Enum43.flag_2 | (smethod_374(gclass1_0.gclass2_0) ? Enum43.flag_4 : Enum43.flag_0), 0, IntPtr.Zero);
		if (smethod_543(string_))
		{
			return null;
		}
		try
		{
			if (!smethod_603(smethod_626(smethod_625(string_)), Class178.smethod_0(14624)))
			{
				Class87 @class = new Class87(gclass1_0.gclass2_0);
				try
				{
					IntPtr intPtr = @class.vmethod_7(string_);
					return (intPtr == IntPtr.Zero) ? null : smethod_194(smethod_42(gclass1_0.gclass2_0), intPtr);
				}
				finally
				{
					if (@class != null)
					{
						smethod_446((IDisposable)@class);
					}
				}
			}
			return null;
		}
		catch
		{
			return null;
		}
	}

	static int smethod_227(Type type_0)
	{
		if (!Class127.dictionary_0.TryGetValue(type_0, out var value))
		{
			Class127.dictionary_0.Add(type_0, value = smethod_18(type_0));
		}
		return value;
	}

	static void smethod_228(Form2 form2_0)
	{
		ComponentResourceManager componentResourceManager = smethod_564(smethod_449(typeof(Form2).TypeHandle));
		form2_0.groupBox_0 = smethod_482();
		form2_0.checkBox_3 = smethod_627();
		form2_0.checkBox_0 = smethod_627();
		form2_0.checkBox_1 = smethod_627();
		form2_0.groupBox_1 = smethod_482();
		form2_0.checkBox_2 = smethod_627();
		smethod_489((Control)form2_0.groupBox_0);
		smethod_489((Control)form2_0.groupBox_1);
		smethod_491((Control)form2_0);
		smethod_493(smethod_492((Control)form2_0.groupBox_0), (Control)form2_0.checkBox_3);
		smethod_493(smethod_492((Control)form2_0.groupBox_0), (Control)form2_0.checkBox_0);
		smethod_493(smethod_492((Control)form2_0.groupBox_0), (Control)form2_0.checkBox_1);
		form2_0.groupBox_0.Location = new Point(12, 65);
		form2_0.groupBox_0.Name = Class178.smethod_0(14653);
		form2_0.groupBox_0.Size = new Size(199, 93);
		form2_0.groupBox_0.TabIndex = 1;
		form2_0.groupBox_0.TabStop = false;
		form2_0.groupBox_0.Text = Class178.smethod_0(14678);
		form2_0.checkBox_3.AutoSize = true;
		form2_0.checkBox_3.Location = new Point(10, 67);
		form2_0.checkBox_3.Name = Class178.smethod_0(14703);
		form2_0.checkBox_3.Size = new Size(184, 17);
		form2_0.checkBox_3.TabIndex = 2;
		form2_0.checkBox_3.Text = Class178.smethod_0(14748);
		form2_0.checkBox_3.UseVisualStyleBackColor = true;
		form2_0.checkBox_3.CheckedChanged += new EventHandler(form2_0.method_3);
		form2_0.checkBox_0.AutoSize = true;
		form2_0.checkBox_0.Location = new Point(10, 44);
		form2_0.checkBox_0.Name = Class178.smethod_0(14789);
		form2_0.checkBox_0.Size = new Size(161, 17);
		form2_0.checkBox_0.TabIndex = 1;
		form2_0.checkBox_0.Text = Class178.smethod_0(14826);
		form2_0.checkBox_0.UseVisualStyleBackColor = true;
		form2_0.checkBox_0.CheckedChanged += new EventHandler(form2_0.method_2);
		form2_0.checkBox_1.AutoSize = true;
		form2_0.checkBox_1.Location = new Point(10, 21);
		form2_0.checkBox_1.Name = Class178.smethod_0(14863);
		form2_0.checkBox_1.Size = new Size(140, 17);
		form2_0.checkBox_1.TabIndex = 0;
		form2_0.checkBox_1.Text = Class178.smethod_0(14896);
		form2_0.checkBox_1.UseVisualStyleBackColor = true;
		form2_0.checkBox_1.CheckedChanged += new EventHandler(form2_0.method_1);
		form2_0.groupBox_1.Controls.Add(form2_0.checkBox_2);
		form2_0.groupBox_1.Location = new Point(12, 12);
		form2_0.groupBox_1.Name = Class178.smethod_0(14925);
		form2_0.groupBox_1.Size = new Size(199, 47);
		form2_0.groupBox_1.TabIndex = 2;
		form2_0.groupBox_1.TabStop = false;
		form2_0.groupBox_1.Text = Class178.smethod_0(14946);
		form2_0.checkBox_2.AutoSize = true;
		form2_0.checkBox_2.Location = new Point(10, 21);
		form2_0.checkBox_2.Name = Class178.smethod_0(14959);
		form2_0.checkBox_2.Size = new Size(173, 17);
		form2_0.checkBox_2.TabIndex = 1;
		form2_0.checkBox_2.Text = Class178.smethod_0(14992);
		form2_0.checkBox_2.UseVisualStyleBackColor = true;
		form2_0.checkBox_2.CheckedChanged += new EventHandler(form2_0.method_0);
		form2_0.AutoScaleDimensions = new SizeF(96f, 96f);
		form2_0.AutoScaleMode = AutoScaleMode.Dpi;
		form2_0.ClientSize = new Size(223, 170);
		form2_0.Controls.Add(form2_0.groupBox_1);
		form2_0.Controls.Add(form2_0.groupBox_0);
		form2_0.Font = new Font(Class178.smethod_0(11956), 8.25f);
		form2_0.FormBorderStyle = FormBorderStyle.FixedToolWindow;
		form2_0.Icon = (Icon)componentResourceManager.GetObject(Class178.smethod_0(13062));
		form2_0.Name = Class178.smethod_0(15029);
		form2_0.StartPosition = FormStartPosition.CenterParent;
		form2_0.Text = Class178.smethod_0(15058);
		form2_0.groupBox_0.ResumeLayout(performLayout: false);
		form2_0.groupBox_0.PerformLayout();
		form2_0.groupBox_1.ResumeLayout(performLayout: false);
		form2_0.groupBox_1.PerformLayout();
		form2_0.ResumeLayout(performLayout: false);
	}

	static void smethod_229(GForm1 gform1_0)
	{
		ComponentResourceManager componentResourceManager = smethod_564(smethod_449(typeof(GForm1).TypeHandle));
		gform1_0.groupBox_0 = smethod_482();
		gform1_0.checkBox_1 = smethod_627();
		gform1_0.checkBox_0 = smethod_627();
		gform1_0.groupBox_1 = smethod_482();
		gform1_0.checkBox_6 = smethod_627();
		gform1_0.checkBox_5 = smethod_627();
		gform1_0.checkBox_4 = smethod_627();
		gform1_0.checkBox_2 = smethod_627();
		gform1_0.checkBox_3 = smethod_627();
		gform1_0.groupBox_2 = smethod_482();
		gform1_0.checkBox_10 = smethod_627();
		gform1_0.checkBox_9 = smethod_627();
		gform1_0.checkBox_7 = smethod_627();
		gform1_0.checkBox_8 = smethod_627();
		gform1_0.checkBox_12 = smethod_627();
		gform1_0.checkBox_11 = smethod_627();
		smethod_489((Control)gform1_0.groupBox_0);
		smethod_489((Control)gform1_0.groupBox_1);
		smethod_489((Control)gform1_0.groupBox_2);
		smethod_491((Control)gform1_0);
		smethod_493(smethod_492((Control)gform1_0.groupBox_0), (Control)gform1_0.checkBox_1);
		smethod_493(smethod_492((Control)gform1_0.groupBox_0), (Control)gform1_0.checkBox_0);
		gform1_0.groupBox_0.Location = new Point(12, 12);
		gform1_0.groupBox_0.Name = Class178.smethod_0(15083);
		gform1_0.groupBox_0.Size = new Size(187, 68);
		gform1_0.groupBox_0.TabIndex = 0;
		gform1_0.groupBox_0.TabStop = false;
		gform1_0.groupBox_0.Text = Class178.smethod_0(15104);
		gform1_0.checkBox_1.AutoSize = true;
		gform1_0.checkBox_1.Location = new Point(9, 44);
		gform1_0.checkBox_1.Name = Class178.smethod_0(15125);
		gform1_0.checkBox_1.Size = new Size(132, 17);
		gform1_0.checkBox_1.TabIndex = 1;
		gform1_0.checkBox_1.Text = Class178.smethod_0(15162);
		gform1_0.checkBox_1.UseVisualStyleBackColor = true;
		gform1_0.checkBox_0.AutoSize = true;
		gform1_0.checkBox_0.Location = new Point(9, 21);
		gform1_0.checkBox_0.Name = Class178.smethod_0(15191);
		gform1_0.checkBox_0.Size = new Size(142, 17);
		gform1_0.checkBox_0.TabIndex = 0;
		gform1_0.checkBox_0.Text = Class178.smethod_0(15224);
		gform1_0.checkBox_0.UseVisualStyleBackColor = true;
		gform1_0.groupBox_1.Controls.Add(gform1_0.checkBox_11);
		gform1_0.groupBox_1.Controls.Add(gform1_0.checkBox_12);
		gform1_0.groupBox_1.Controls.Add(gform1_0.checkBox_6);
		gform1_0.groupBox_1.Controls.Add(gform1_0.checkBox_5);
		gform1_0.groupBox_1.Controls.Add(gform1_0.checkBox_4);
		gform1_0.groupBox_1.Controls.Add(gform1_0.checkBox_2);
		gform1_0.groupBox_1.Controls.Add(gform1_0.checkBox_3);
		gform1_0.groupBox_1.Location = new Point(12, 86);
		gform1_0.groupBox_1.Name = Class178.smethod_0(15257);
		gform1_0.groupBox_1.Size = new Size(187, 186);
		gform1_0.groupBox_1.TabIndex = 1;
		gform1_0.groupBox_1.TabStop = false;
		gform1_0.groupBox_1.Text = Class178.smethod_0(15282);
		gform1_0.checkBox_6.AutoSize = true;
		gform1_0.checkBox_6.Location = new Point(9, 159);
		gform1_0.checkBox_6.Name = Class178.smethod_0(15303);
		gform1_0.checkBox_6.Size = new Size(141, 17);
		gform1_0.checkBox_6.TabIndex = 4;
		gform1_0.checkBox_6.Text = Class178.smethod_0(15336);
		gform1_0.checkBox_6.UseVisualStyleBackColor = true;
		gform1_0.checkBox_5.AutoSize = true;
		gform1_0.checkBox_5.Location = new Point(9, 90);
		gform1_0.checkBox_5.Name = Class178.smethod_0(15365);
		gform1_0.checkBox_5.Size = new Size(112, 17);
		gform1_0.checkBox_5.TabIndex = 3;
		gform1_0.checkBox_5.Text = Class178.smethod_0(15398);
		gform1_0.checkBox_5.UseVisualStyleBackColor = true;
		gform1_0.checkBox_4.AutoSize = true;
		gform1_0.checkBox_4.Location = new Point(9, 67);
		gform1_0.checkBox_4.Name = Class178.smethod_0(15419);
		gform1_0.checkBox_4.Size = new Size(139, 17);
		gform1_0.checkBox_4.TabIndex = 2;
		gform1_0.checkBox_4.Text = Class178.smethod_0(15444);
		gform1_0.checkBox_4.UseVisualStyleBackColor = true;
		gform1_0.checkBox_2.AutoSize = true;
		gform1_0.checkBox_2.Location = new Point(9, 44);
		gform1_0.checkBox_2.Name = Class178.smethod_0(15473);
		gform1_0.checkBox_2.Size = new Size(116, 17);
		gform1_0.checkBox_2.TabIndex = 1;
		gform1_0.checkBox_2.Text = Class178.smethod_0(15506);
		gform1_0.checkBox_2.UseVisualStyleBackColor = true;
		gform1_0.checkBox_3.AutoSize = true;
		gform1_0.checkBox_3.Location = new Point(9, 21);
		gform1_0.checkBox_3.Name = Class178.smethod_0(15531);
		gform1_0.checkBox_3.Size = new Size(128, 17);
		gform1_0.checkBox_3.TabIndex = 0;
		gform1_0.checkBox_3.Text = Class178.smethod_0(15564);
		gform1_0.checkBox_3.UseVisualStyleBackColor = true;
		gform1_0.groupBox_2.Controls.Add(gform1_0.checkBox_10);
		gform1_0.groupBox_2.Controls.Add(gform1_0.checkBox_9);
		gform1_0.groupBox_2.Controls.Add(gform1_0.checkBox_7);
		gform1_0.groupBox_2.Controls.Add(gform1_0.checkBox_8);
		gform1_0.groupBox_2.Location = new Point(12, 278);
		gform1_0.groupBox_2.Name = Class178.smethod_0(15593);
		gform1_0.groupBox_2.Size = new Size(187, 120);
		gform1_0.groupBox_2.TabIndex = 2;
		gform1_0.groupBox_2.TabStop = false;
		gform1_0.groupBox_2.Text = Class178.smethod_0(15626);
		gform1_0.checkBox_10.AutoSize = true;
		gform1_0.checkBox_10.Location = new Point(9, 44);
		gform1_0.checkBox_10.Name = Class178.smethod_0(15651);
		gform1_0.checkBox_10.Size = new Size(129, 17);
		gform1_0.checkBox_10.TabIndex = 6;
		gform1_0.checkBox_10.Text = Class178.smethod_0(15684);
		gform1_0.checkBox_10.UseVisualStyleBackColor = true;
		gform1_0.checkBox_9.AutoSize = true;
		gform1_0.checkBox_9.Location = new Point(9, 90);
		gform1_0.checkBox_9.Name = Class178.smethod_0(15709);
		gform1_0.checkBox_9.Size = new Size(169, 17);
		gform1_0.checkBox_9.TabIndex = 5;
		gform1_0.checkBox_9.Text = Class178.smethod_0(15754);
		gform1_0.checkBox_9.UseVisualStyleBackColor = true;
		gform1_0.checkBox_7.AutoSize = true;
		gform1_0.checkBox_7.Location = new Point(9, 67);
		gform1_0.checkBox_7.Name = Class178.smethod_0(15791);
		gform1_0.checkBox_7.Size = new Size(138, 17);
		gform1_0.checkBox_7.TabIndex = 4;
		gform1_0.checkBox_7.Text = Class178.smethod_0(15828);
		gform1_0.checkBox_7.UseVisualStyleBackColor = true;
		gform1_0.checkBox_8.AutoSize = true;
		gform1_0.checkBox_8.Location = new Point(9, 21);
		gform1_0.checkBox_8.Name = Class178.smethod_0(15857);
		gform1_0.checkBox_8.Size = new Size(128, 17);
		gform1_0.checkBox_8.TabIndex = 3;
		gform1_0.checkBox_8.Text = Class178.smethod_0(15894);
		gform1_0.checkBox_8.UseVisualStyleBackColor = true;
		gform1_0.checkBox_12.AutoSize = true;
		gform1_0.checkBox_12.Location = new Point(9, 113);
		gform1_0.checkBox_12.Name = Class178.smethod_0(15923);
		gform1_0.checkBox_12.Size = new Size(133, 17);
		gform1_0.checkBox_12.TabIndex = 5;
		gform1_0.checkBox_12.Text = Class178.smethod_0(15960);
		gform1_0.checkBox_12.UseVisualStyleBackColor = true;
		gform1_0.checkBox_11.AutoSize = true;
		gform1_0.checkBox_11.Location = new Point(9, 136);
		gform1_0.checkBox_11.Name = Class178.smethod_0(15989);
		gform1_0.checkBox_11.Size = new Size(165, 17);
		gform1_0.checkBox_11.TabIndex = 6;
		gform1_0.checkBox_11.Text = Class178.smethod_0(16030);
		gform1_0.checkBox_11.UseVisualStyleBackColor = true;
		gform1_0.AutoScaleDimensions = new SizeF(96f, 96f);
		gform1_0.AutoScaleMode = AutoScaleMode.Dpi;
		gform1_0.ClientSize = new Size(213, 411);
		gform1_0.Controls.Add(gform1_0.groupBox_2);
		gform1_0.Controls.Add(gform1_0.groupBox_1);
		gform1_0.Controls.Add(gform1_0.groupBox_0);
		gform1_0.Font = new Font(Class178.smethod_0(11956), 8.25f);
		gform1_0.FormBorderStyle = FormBorderStyle.FixedToolWindow;
		gform1_0.Icon = (Icon)componentResourceManager.GetObject(Class178.smethod_0(13062));
		gform1_0.Name = Class178.smethod_0(16071);
		gform1_0.StartPosition = FormStartPosition.CenterParent;
		gform1_0.Text = Class178.smethod_0(16100);
		gform1_0.groupBox_0.ResumeLayout(performLayout: false);
		gform1_0.groupBox_0.PerformLayout();
		gform1_0.groupBox_1.ResumeLayout(performLayout: false);
		gform1_0.groupBox_1.PerformLayout();
		gform1_0.groupBox_2.ResumeLayout(performLayout: false);
		gform1_0.groupBox_2.PerformLayout();
		gform1_0.ResumeLayout(performLayout: false);
	}

	static bool smethod_230(GClass4 gclass4_0)
	{
		if (gclass4_0.class154_0.method_6().method_3().imethod_49()[14].method_0() == 0 || gclass4_0.class154_0.method_6().method_3().imethod_49()[14].method_2() == 0)
		{
			return true;
		}
		long num = smethod_134(gclass4_0.class154_0, gclass4_0.class154_0.method_6().method_3().imethod_49()[14].method_0());
		if (num == -1L)
		{
			return true;
		}
		BinaryReader binaryReader_ = smethod_439(gclass4_0.class154_0.method_28());
		smethod_440(gclass4_0.class154_0.method_28(), num);
		if (smethod_441(binaryReader_) != 72)
		{
			return true;
		}
		Stream stream_ = gclass4_0.class154_0.method_28();
		smethod_440(stream_, smethod_442(stream_) + 12L);
		return (smethod_441(binaryReader_) & 2) == 2;
	}

	static void smethod_231(int int_0, Class58 class58_0, Class47 class47_0)
	{
		Class63[] array = new Class63[4]
		{
			Class49.class63_54,
			Class49.class63_55,
			Class49.class63_61,
			Class49.class63_62
		};
		if (int_0 < 4)
		{
			smethod_258(class47_0.class53_0, array[int_0], smethod_217(class47_0, class58_0, 0L));
			return;
		}
		smethod_258(class47_0.class53_0, Class49.class63_53, smethod_217(class47_0, class58_0, 0L));
		smethod_75(class47_0.class53_0, smethod_233(Class49.class63_57, (long)(int_0 * 8)), Class49.class63_53);
	}

	[DllImport("kernel32.dll", SetLastError = true)]
	static extern bool QueryFullProcessImageName([In] IntPtr intptr_0, [In] int int_0, [Out] StringBuilder stringBuilder_0, ref int int_1);

	static void smethod_232(GForm1 gform1_0)
	{
		bool bool_ = smethod_628(gform1_0.checkBox_3);
		smethod_468((Control)gform1_0.checkBox_9, bool_);
		smethod_468((Control)gform1_0.checkBox_7, bool_);
		smethod_468((Control)gform1_0.checkBox_6, bool_);
	}

	static Class59 smethod_233(Class63 class63_0, long long_0 = 0L)
	{
		return smethod_425((IntPtr)long_0, 8u, class63_0);
	}

	static bool smethod_234(Class53 class53_0, Class84 class84_0)
	{
		IntPtr intPtr = smethod_61(class53_0, class84_0);
		if (!(intPtr == IntPtr.Zero))
		{
			IntPtr intPtr2 = smethod_316((Class83)class84_0, intPtr, IntPtr.Zero);
			if (!(intPtr2 == IntPtr.Zero))
			{
				smethod_152((Class83)class84_0, intPtr2, -1);
				smethod_108((Class83)class84_0, intPtr2);
				return true;
			}
			return false;
		}
		return false;
	}

	[DllImport("user32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	static extern bool ChangeWindowMessageFilter(uint uint_0, Class10.Enum2 enum2_0);

	static void smethod_235(Class154 class154_0, string string_0, GForm0 gform0_0)
	{
		if (!smethod_629(string_0, Class178.smethod_0(16137), StringComparison.OrdinalIgnoreCase))
		{
			return;
		}
		string text = smethod_348(class154_0, string_0);
		bool flag = false;
		if (!smethod_543(text))
		{
			FileStream fileStream = smethod_512(text, FileMode.Open, FileAccess.Read, FileShare.Read);
			try
			{
				Class154 @class = Class7.smethod_13(fileStream, text);
				if (@class != null && smethod_19(@class) != smethod_19(class154_0))
				{
					flag = true;
				}
			}
			catch
			{
			}
			finally
			{
				if (fileStream != null)
				{
					smethod_446((IDisposable)fileStream);
				}
			}
			if (!flag)
			{
				return;
			}
		}
		bool flag2 = smethod_586(string_0, Class178.smethod_0(16146), StringComparison.OrdinalIgnoreCase);
		string string_ = ((!Class127.bool_0 || !smethod_19(class154_0)) ? Class127.string_1 : Class127.string_2);
		if (!smethod_426(string_0, Class178.smethod_0(16155)))
		{
			if (smethod_426(string_0, Class178.smethod_0(16671)))
			{
				string string_2 = Class178.smethod_0(16676);
				string string_3 = Class178.smethod_0(16685);
				string string_4 = Class178.smethod_0(16843);
				string string_5 = Class178.smethod_0(17001);
				smethod_201(string_5, string_, string_0, class154_0, text, gform0_0, string_3, flag2, string_4, flag, string_2);
			}
			else if (smethod_426(string_0, Class178.smethod_0(17078)))
			{
				string string_2 = Class178.smethod_0(17083);
				string string_3 = Class178.smethod_0(17092);
				string string_4 = Class178.smethod_0(17250);
				string string_5 = Class178.smethod_0(17408);
				smethod_201(string_5, string_, string_0, class154_0, text, gform0_0, string_3, flag2, string_4, flag, string_2);
			}
			else if (smethod_426(string_0, Class178.smethod_0(17485)))
			{
				string string_2 = Class178.smethod_0(17490);
				string string_3 = Class178.smethod_0(17499);
				string string_4 = Class178.smethod_0(17657);
				string string_5 = Class178.smethod_0(17815);
				smethod_201(string_5, string_, string_0, class154_0, text, gform0_0, string_3, flag2, string_4, flag2, string_2);
			}
		}
		else if (!flag2)
		{
			if (smethod_332(gform0_0, class154_0.method_2(), string_0, text, flag, Class178.smethod_0(16476)))
			{
				if (!smethod_19(class154_0))
				{
					smethod_630(Class178.smethod_0(16594));
				}
				else
				{
					smethod_630(Class178.smethod_0(16521));
				}
			}
		}
		else
		{
			string string_6 = (smethod_19(class154_0) ? Class178.smethod_0(16318) : Class178.smethod_0(16160));
			smethod_398(class154_0.method_2(), gform0_0, string_, string_6, string_0);
		}
	}

	static void smethod_236(IntPtr intptr_0)
	{
		Class169.Struct60 @struct = (Class169.Struct60)smethod_481(intptr_0, smethod_449(typeof(Class169.Struct60).TypeHandle));
		for (int i = 0; i < @struct.uint_3; i++)
		{
			IntPtr intptr_ = intptr_0.smethod_9(@struct.uint_5 + i * smethod_449(typeof(Class169.Struct59).TypeHandle).smethod_7());
			if (!smethod_183(intptr_))
			{
				break;
			}
			Class169.Struct59 struct2 = (Class169.Struct59)smethod_481(intptr_, smethod_449(typeof(Class169.Struct59).TypeHandle));
			IntPtr intptr_2 = intptr_0.smethod_9(@struct.uint_4 + smethod_449(typeof(Class169.Struct58).TypeHandle).smethod_7() * struct2.uint_1);
			if (!smethod_183(intptr_))
			{
				break;
			}
			Class169.Struct58 struct3 = (Class169.Struct58)smethod_481(intptr_2, smethod_449(typeof(Class169.Struct58).TypeHandle));
			IntPtr intptr_3 = intptr_0.smethod_9(struct3.uint_1);
			if (!smethod_183(intptr_3))
			{
				break;
			}
			string key = smethod_573(smethod_572(intptr_3, (int)(struct3.uint_3 / 2)));
			List<string> list = new List<string>();
			for (int j = 0; j < struct3.uint_5; j++)
			{
				IntPtr intptr_4 = intptr_0.smethod_9(struct3.uint_4 + j * smethod_449(typeof(Class169.Struct61).TypeHandle).smethod_7());
				if (smethod_183(intptr_4))
				{
					Class169.Struct61 struct4 = (Class169.Struct61)smethod_481(intptr_4, smethod_449(typeof(Class169.Struct61).TypeHandle));
					IntPtr intptr_5 = intptr_0.smethod_9(struct4.uint_3);
					if (smethod_183(intptr_5))
					{
						string text = smethod_572(intptr_5, (int)(struct4.uint_4 / 2));
						if (!smethod_543(text))
						{
							list.Add(text);
						}
						continue;
					}
					return;
				}
				return;
			}
			Class169.dictionary_0.Add(key, list);
		}
	}

	static void smethod_237(Class89 class89_0, Class89.Class172 class172_0)
	{
		byte[] array = Class89.smethod_7(class172_0.method_0());
		if (array != null)
		{
			string string_ = smethod_504();
			smethod_505(string_, array);
			Class124.Struct49 @struct = default(Class124.Struct49);
			@struct.int_0 = smethod_449(typeof(Class124.Struct49).TypeHandle).smethod_7();
			@struct.string_0 = string_;
			Class124.Struct49 struct49_ = @struct;
			class172_0.method_11(CreateActCtx(ref struct49_));
			smethod_506(string_);
		}
	}

	[DllImport("shell32.dll")]
	static extern bool DragQueryPoint(IntPtr intptr_0, out Class10.Struct4 struct4_0);

	[DllImport("kernel32.dll")]
	static extern ulong VerSetConditionMask(ulong ulong_0, uint uint_0, byte byte_0);

	static string smethod_238(GForm0.Class21 class21_0)
	{
		return class21_0.method_0().string_0;
	}

	static void smethod_239(GClass2 gclass2_0)
	{
		GForm2 gForm = new GForm2();
		gForm.method_1(gclass2_0);
		smethod_468((Control)gForm.button_6, gclass2_0 != null);
		smethod_521((Form)gForm);
	}

	static int smethod_240(Type type_0)
	{
		if (!smethod_631(type_0, smethod_449(typeof(Class96).TypeHandle)))
		{
			return smethod_227(type_0);
		}
		return smethod_116(type_0);
	}

	static bool smethod_241(GClass1 gclass1_0)
	{
		IntPtr intPtr = smethod_245(gclass1_0.gclass2_0, Class124.Enum32.flag_4 | Class124.Enum32.flag_9, bool_0: false, gclass1_0.gclass2_0.method_0());
		if (!(intPtr == IntPtr.Zero))
		{
			if (!GetModuleInformation(intPtr, gclass1_0.method_0(), out Class124.Struct45 struct45_, smethod_449(typeof(Class124.Struct45).TypeHandle).smethod_7()))
			{
				smethod_27(gclass1_0.gclass2_0, intPtr);
				return false;
			}
			gclass1_0.method_3(struct45_.intptr_1);
			gclass1_0.method_5(struct45_.uint_0);
			gclass1_0.method_1(struct45_.intptr_0);
			StringBuilder stringBuilder = smethod_540(255);
			if (GetModuleFileNameEx(intPtr, gclass1_0.method_0(), stringBuilder, smethod_541(stringBuilder)) != 0)
			{
				gclass1_0.method_7(smethod_538((object)stringBuilder));
				if (GetModuleBaseName(intPtr, gclass1_0.method_0(), stringBuilder, smethod_541(stringBuilder)) != 0)
				{
					gclass1_0.method_9(smethod_538((object)stringBuilder));
					smethod_27(gclass1_0.gclass2_0, intPtr);
					return true;
				}
				smethod_27(gclass1_0.gclass2_0, intPtr);
				return false;
			}
			smethod_27(gclass1_0.gclass2_0, intPtr);
			return false;
		}
		return false;
	}

	static void smethod_242(Class53 class53_0, Class58 class58_0)
	{
		smethod_347((Class56)class58_0, Enum7.const_247, class53_0);
	}

	static IntPtr smethod_243(GClass1 gclass1_0, ushort ushort_0 = 0, bool bool_0)
	{
		return gclass1_0.method_14(ushort_0, bool_0);
	}

	static void smethod_244(byte[] byte_0, Class179.Class183 class183_0)
	{
		int[] array = new int[16];
		int[] array2 = new int[16];
		foreach (int num in byte_0)
		{
			if (num > 0)
			{
				array[num]++;
			}
		}
		int num2 = 0;
		int num3 = 512;
		for (int j = 1; j <= 15; j++)
		{
			array2[j] = num2;
			num2 += array[j] << 16 - j;
			if (j >= 10)
			{
				int num4 = array2[j] & 0x1FF80;
				int num5 = num2 & 0x1FF80;
				num3 += num5 - num4 >> 16 - j;
			}
		}
		class183_0.short_0 = new short[num3];
		int num6 = 512;
		for (int num7 = 15; num7 >= 10; num7--)
		{
			int num8 = num2 & 0x1FF80;
			num2 -= array[num7] << 16 - num7;
			int num9 = num2 & 0x1FF80;
			for (int k = num9; k < num8; k += 128)
			{
				class183_0.short_0[smethod_317(k)] = (short)((-num6 << 4) | num7);
				num6 += 1 << num7 - 9;
			}
		}
		for (int l = 0; l < byte_0.Length; l++)
		{
			int num10 = byte_0[l];
			if (num10 == 0)
			{
				continue;
			}
			num2 = array2[num10];
			int num11 = smethod_317(num2);
			if (num10 > 9)
			{
				int num12 = class183_0.short_0[num11 & 0x1FF];
				int num13 = 1 << (num12 & 0xF);
				num12 = -(num12 >> 4);
				do
				{
					class183_0.short_0[num12 | (num11 >> 9)] = (short)((l << 4) | num10);
					num11 += 1 << num10;
				}
				while (num11 < num13);
			}
			else
			{
				do
				{
					class183_0.short_0[num11] = (short)((l << 4) | num10);
					num11 += 1 << num10;
				}
				while (num11 < 512);
			}
			array2[num10] = num2 + (1 << 16 - num10);
		}
	}

	static IntPtr smethod_245(GClass2 gclass2_0, Class124.Enum32 enum32_0, bool bool_0, int int_0)
	{
		if (gclass2_0.method_10() != IntPtr.Zero)
		{
			return gclass2_0.method_10();
		}
		return OpenProcess(enum32_0, bool_0, int_0);
	}

	static void smethod_246(int int_0, byte[] byte_0, int int_1, Class179.Class181 class181_0)
	{
		if (class181_0.int_0 < class181_0.int_1)
		{
			throw smethod_527();
		}
		int num = int_1 + int_0;
		if (0 <= int_1 && int_1 <= num && num <= byte_0.Length)
		{
			if (((uint)int_0 & (true ? 1u : 0u)) != 0)
			{
				class181_0.uint_0 |= (uint)((byte_0[int_1++] & 0xFF) << class181_0.int_2);
				class181_0.int_2 += 8;
			}
			class181_0.byte_0 = byte_0;
			class181_0.int_0 = int_1;
			class181_0.int_1 = num;
			return;
		}
		throw smethod_632();
	}

	static int smethod_247(Class53 class53_0)
	{
		return (int)(class53_0.struct18_0.struct16_0.intptr_1.ToInt64() - class53_0.struct18_0.struct16_0.intptr_0.ToInt64() + class53_0.struct18_0.intptr_3.ToInt64());
	}

	static IntPtr smethod_248(int int_0, Enum15 enum15_0)
	{
		Class124.Enum32 @enum;
		switch (enum15_0)
		{
		case Enum15.const_0:
			@enum = Class124.Enum32.flag_4;
			break;
		default:
			@enum = Class124.Enum32.flag_3 | Class124.Enum32.flag_5;
			break;
		case Enum15.const_2:
			@enum = Class124.Enum32.flag_3 | Class124.Enum32.flag_4 | Class124.Enum32.flag_5;
			break;
		}
		@enum |= Class124.Enum32.flag_9;
		return OpenProcess(@enum, bool_0: false, int_0);
	}

	static void smethod_249(Class10 class10_0, Message message_0)
	{
		StringBuilder stringBuilder = smethod_540(260);
		uint num = DragQueryFile(message_0.WParam, uint.MaxValue, stringBuilder, 0u);
		List<string> list = new List<string>();
		for (uint num2 = 0u; num2 <= num - 1; num2++)
		{
			if (DragQueryFile(message_0.WParam, num2, stringBuilder, Convert.ToUInt32(stringBuilder.Capacity) * 2) != 0)
			{
				list.Add(stringBuilder.ToString());
			}
		}
		DragQueryPoint(message_0.WParam, out Class10.Struct4 struct4_);
		DragFinish(message_0.WParam);
		EventArgs0 eventArgs = new EventArgs0();
		eventArgs.method_0(message_0.HWnd);
		eventArgs.method_2(list);
		eventArgs.method_3(struct4_.int_0);
		eventArgs.method_4(struct4_.int_1);
		EventArgs0 e = eventArgs;
		if (class10_0.eventHandler_0 != null)
		{
			class10_0.eventHandler_0(class10_0, e);
		}
	}

	static Class119 smethod_250(GClass2 gclass2_0)
	{
		if (Class127.bool_0 && gclass2_0.method_6())
		{
			return null;
		}
		Class119 @class = ((gclass2_0.method_10() != IntPtr.Zero) ? new Class119(gclass2_0, gclass2_0.method_10()) : new Class119(gclass2_0));
		if (smethod_402(@class) && smethod_265((Class117)@class) != IntPtr.Zero)
		{
			return gclass2_0.method_12(@class);
		}
		return null;
	}

	static void smethod_251(Class58 class58_0, Enum12 enum12_0, Class53 class53_0, Enum7 enum7_0)
	{
		if (Class49.bool_0)
		{
			Class52.smethod_37()(ref class53_0.struct18_0, enum7_0, class58_0, enum12_0);
		}
		else
		{
			Class52.smethod_35()(ref class53_0.struct18_0, enum7_0, class58_0, enum12_0);
		}
	}

	static Class59 smethod_252(Class58 class58_0, long long_0 = 0L)
	{
		return smethod_160(1u, (IntPtr)long_0, class58_0);
	}

	static void smethod_253(GForm2 gform2_0)
	{
		Class14 class14_ = Class12.class12_0.class14_0;
		smethod_633((ListControl)gform2_0.comboBox_0, (int)class14_.Enum4_0);
		smethod_634((Control)gform2_0.panel_2, class14_.Color_2);
		smethod_634((Control)gform2_0.panel_1, class14_.Color_0);
		smethod_634((Control)gform2_0.panel_0, class14_.Color_1);
		smethod_559(gform2_0.checkBox_2, class14_.bool_0);
		smethod_559(gform2_0.checkBox_0, class14_.bool_2);
		smethod_559(gform2_0.checkBox_1, class14_.bool_1);
		smethod_635(gform2_0.numericUpDown_0, (decimal)class14_.int_2);
		smethod_635(gform2_0.numericUpDown_1, (decimal)class14_.int_1);
		smethod_559(gform2_0.checkBox_4, class14_.bool_3);
		smethod_559(gform2_0.checkBox_3, class14_.bool_4);
		smethod_414(gform2_0);
	}

	static void smethod_254(Class89 class89_0)
	{
		class89_0.method_31(bool_7: false);
		class89_0.method_29(bool_7: false);
		class89_0.method_27(bool_7: false);
		class89_0.method_25(bool_7: false);
		class89_0.method_18(bool_2: false);
	}

	[DllImport("kernel32.dll")]
	static extern IntPtr OpenProcess(Class124.Enum32 enum32_0, [MarshalAs(UnmanagedType.Bool)] bool bool_0, int int_0);

	static bool smethod_255(GClass2 gclass2_0)
	{
		if (Class127.bool_0 && gclass2_0.method_6())
		{
			gclass2_0.method_9(bool_6: true);
			return true;
		}
		if (!GClass2.bool_5)
		{
			gclass2_0.method_9(bool_6: false);
			return true;
		}
		IntPtr intPtr = smethod_245(gclass2_0, Class124.Enum32.flag_9, bool_0: false, gclass2_0.method_0());
		if (intPtr == IntPtr.Zero)
		{
			return false;
		}
		if (!GetProcessDEPPolicy(intPtr, out uint uint_, out bool _))
		{
			smethod_27(gclass2_0, intPtr);
			return false;
		}
		gclass2_0.method_9((uint_ & 1) != 0);
		smethod_27(gclass2_0, intPtr);
		return true;
	}

	static void smethod_256(Class154 class154_0, GForm0 gform0_0)
	{
		if (class154_0.method_10() == null)
		{
			return;
		}
		IEnumerator<KeyValuePair<string, List<string>>> enumerator = class154_0.method_10().gclass0_0.imethod_8();
		try
		{
			while (smethod_511((IEnumerator)enumerator))
			{
				string key = enumerator.Current.Key;
				if (!smethod_543(key))
				{
					smethod_235(class154_0, key, gform0_0);
					smethod_346(class154_0, key, gform0_0);
				}
			}
		}
		finally
		{
			if (enumerator != null)
			{
				smethod_446((IDisposable)enumerator);
			}
		}
	}

	static bool smethod_257(Class166 class166_0, long long_0)
	{
		if (!smethod_277(class166_0, long_0, 0))
		{
			return false;
		}
		smethod_440(smethod_463((BinaryReader)class166_0.class5_0), class166_0.long_0 + long_0);
		return true;
	}

	static void smethod_258(Class53 class53_0, Class63 class63_0, Class59 class59_0)
	{
		smethod_136(class53_0, Enum7.const_251, (Class56)class63_0, (Class56)class59_0);
	}

	static Stream smethod_259(Class154 class154_0, long long_0, int int_0)
	{
		Stream object_ = class154_0.method_28();
		smethod_594((object)object_);
		try
		{
			long long_ = smethod_442(class154_0.method_28());
			smethod_440(class154_0.method_28(), long_0);
			MemoryStream memoryStream = smethod_465();
			class154_0.method_28().smethod_5(memoryStream, int_0);
			smethod_440(class154_0.method_28(), long_);
			smethod_440((Stream)memoryStream, 0L);
			return memoryStream;
		}
		finally
		{
			smethod_595((object)object_);
		}
	}

	static int smethod_260(int int_0, Class179.Class182 class182_0, int int_1, byte[] byte_0)
	{
		int num = class182_0.int_0;
		if (int_1 <= class182_0.int_1)
		{
			num = (class182_0.int_0 - class182_0.int_1 + int_1) & 0x7FFF;
		}
		else
		{
			int_1 = class182_0.int_1;
		}
		int num2 = int_1;
		int num3 = int_1 - num;
		if (num3 > 0)
		{
			smethod_522((Array)class182_0.byte_0, 32768 - num3, (Array)byte_0, int_0, num3);
			int_0 += num3;
			int_1 = num;
		}
		smethod_522((Array)class182_0.byte_0, num - int_1, (Array)byte_0, int_0, int_1);
		class182_0.int_1 -= num2;
		if (class182_0.int_1 < 0)
		{
			throw smethod_527();
		}
		return num2;
	}

	static void smethod_261(Class69 class69_0, Class154 class154_0, IntPtr intptr_0, bool bool_0)
	{
		GClass1 gClass = new GClass1(class69_0.gclass2_0, null, intptr_0, bool_0, bool_3: true);
		string string_ = class154_0.method_0();
		string string_2 = smethod_542(class154_0.method_0());
		IntPtr intptr_ = intptr_0.smethod_9(class154_0.method_6().method_3().imethod_11());
		uint uint_ = class154_0.method_6().method_3().imethod_29();
		smethod_308(string_, string_2, intptr_, gClass, uint_);
		class69_0.gclass2_0.list_1.Add(gClass);
	}

	static void smethod_262(Encoding encoding_0, GClass4 gclass4_0, string string_0)
	{
		byte[] byte_ = smethod_510(encoding_0, string_0);
		byte[] byte_2 = smethod_510(encoding_0, smethod_270(smethod_476(string_0)));
		smethod_142(byte_2, byte_, gclass4_0);
	}

	static string smethod_263()
	{
		StringBuilder stringBuilder = smethod_540(255);
		if (GetWindowsDirectory(stringBuilder, smethod_541(stringBuilder)) != 0)
		{
			return smethod_538((object)stringBuilder);
		}
		return smethod_636(Class178.smethod_0(17892));
	}

	static void smethod_264(Class53 class53_0, long long_0)
	{
		smethod_303(8L, (object)long_0, class53_0);
	}

	static IntPtr smethod_265(Class117 class117_0)
	{
		return class117_0.method_17();
	}

	static bool smethod_266(ref Class161 class161_0, [Out] Class5 class5_0)
	{
		class161_0 = null;
		uint uint_;
		if ((uint_ = smethod_441((BinaryReader)class5_0)) != 17744)
		{
			return false;
		}
		Class161 @class = new Class161();
		@class.method_0(uint_);
		@class.method_2(new Class159(class5_0));
		class161_0 = @class;
		ushort num = smethod_464((BinaryReader)class5_0);
		Stream stream_ = smethod_463((BinaryReader)class5_0);
		smethod_440(stream_, smethod_442(stream_) - 2L);
		switch (num)
		{
		default:
			return false;
		case 523:
		{
			if (smethod_392(class5_0, (uint)class161_0.method_1().method_10(), out Class163 class163_))
			{
				class161_0.method_4(class163_);
				break;
			}
			return false;
		}
		case 267:
		{
			if (!smethod_7(class5_0, (uint)class161_0.method_1().method_10(), out Class162 class162_))
			{
				return false;
			}
			class161_0.method_4(class162_);
			break;
		}
		}
		return true;
	}

	static bool smethod_267()
	{
		return smethod_639(smethod_638(smethod_637()), WindowsBuiltInRole.Administrator);
	}

	static string smethod_268(GClass4 gclass4_0)
	{
		StringBuilder stringBuilder = smethod_528(Class178.smethod_0(952));
		for (int i = 0; i < smethod_453(gclass4_0.random_0, 4, 8); i++)
		{
			smethod_534(stringBuilder, smethod_641(Class178.smethod_0(17901), smethod_443(gclass4_0.random_0, smethod_640(Class178.smethod_0(17901)))));
		}
		return smethod_538((object)stringBuilder);
	}

	static Icon smethod_269(Class77 class77_0)
	{
		SendMessageTimeout(class77_0.method_0(), 127u, (UIntPtr)1uL, IntPtr.Zero, Class124.Enum20.flag_2, 250u, out IntPtr intptr_);
		if (intptr_ != IntPtr.Zero)
		{
			return smethod_472(intptr_);
		}
		intptr_ = smethod_437(class77_0.method_0(), -14);
		if (!(intptr_ != IntPtr.Zero))
		{
			return null;
		}
		return smethod_472(intptr_);
	}

	static string smethod_270(int int_0)
	{
		StringBuilder stringBuilder = smethod_599();
		for (int i = 0; i < int_0; i++)
		{
			char c = smethod_641(Class178.smethod_0(17901), smethod_443(Class127.random_0, smethod_640(Class178.smethod_0(17901))));
			smethod_534(stringBuilder, (smethod_443(Class127.random_0, 2) == 1) ? c : char.ToUpper(c));
		}
		return smethod_538((object)stringBuilder);
	}

	static Class127.Delegate47 smethod_271(int int_0 = -1)
	{
		DynamicMethod dynamicMethod_ = smethod_642(Class178.smethod_0(17950), smethod_449(typeof(void).TypeHandle), new Type[3]
		{
			smethod_449(typeof(IntPtr).TypeHandle),
			smethod_449(typeof(IntPtr).TypeHandle),
			smethod_449(typeof(uint).TypeHandle)
		}, smethod_449(typeof(Class127).TypeHandle));
		ILGenerator ilgenerator_ = smethod_643(dynamicMethod_);
		smethod_460(ilgenerator_, OpCodes.Ldarg_0);
		smethod_460(ilgenerator_, OpCodes.Ldarg_1);
		smethod_460(ilgenerator_, OpCodes.Ldarg_2);
		if (int_0 != -1)
		{
			smethod_644(ilgenerator_, OpCodes.Unaligned, (byte)int_0);
		}
		smethod_460(ilgenerator_, OpCodes.Cpblk);
		smethod_460(ilgenerator_, OpCodes.Ret);
		return (Class127.Delegate47)smethod_645(dynamicMethod_, smethod_449(typeof(Class127.Delegate47).TypeHandle));
	}

	static uint smethod_272(Class112 class112_0)
	{
		return class112_0.method_21<uint>(1);
	}

	static bool smethod_273(Class59 class59_0, Class59 class59_1)
	{
		return !smethod_314(class59_0, class59_1);
	}

	static void smethod_274(Class56 class56_0, Class56.Struct7 struct7_0)
	{
		class56_0.method_1(Class56.smethod_0<Class56.Struct7, Class56.Struct6>(struct7_0));
	}

	[DllImport("kernel32.dll", SetLastError = true)]
	static extern IntPtr CreateToolhelp32Snapshot(Class124.Enum27 enum27_0, int int_0);

	static void smethod_275(Class56 class56_0, Class56.Struct8 struct8_0)
	{
		class56_0.method_1(Class56.smethod_0<Class56.Struct8, Class56.Struct6>(struct8_0));
	}

	static bool smethod_276(Class118 class118_0)
	{
		if (Class127.bool_0)
		{
			IntPtr intPtr = OpenProcess(Class124.Enum32.flag_4 | Class124.Enum32.flag_9, bool_0: false, class118_0.gclass2_0.method_0());
			if (!(intPtr == IntPtr.Zero))
			{
				if (NtQueryInformationProcess(intPtr, Class124.Enum26.const_4, out Class124.Struct44 struct44_, smethod_449(typeof(Class124.Struct44).TypeHandle).smethod_7(), out int _) != 0)
				{
					CloseHandle(intPtr);
					return false;
				}
				smethod_86((Class117)class118_0, struct44_.intptr_1);
				CloseHandle(intPtr);
				return true;
			}
			return false;
		}
		return false;
	}

	static bool smethod_277(Class166 class166_0, long long_0, int int_0)
	{
		if (long_0 >= 0L && long_0 + int_0 >= long_0)
		{
			return (uint)(long_0 + int_0) <= class166_0.uint_0;
		}
		return false;
	}

	static void smethod_278(IntPtr intptr_0, Class69 class69_0)
	{
		int num = class69_0.gclass2_0.list_1.Count - 1;
		while (num >= 0)
		{
			if (!(class69_0.gclass2_0.list_1[num].method_0() == intptr_0))
			{
				num--;
				continue;
			}
			class69_0.gclass2_0.list_1.RemoveAt(num);
			break;
		}
	}

	static void smethod_279(GClass4 gclass4_0, GClass5 gclass5_0)
	{
		gclass5_0.method_19(Enum41.flag_32 | Enum41.flag_33 | Enum41.flag_34);
		smethod_440(gclass4_0.class154_0.method_28(), (long)gclass5_0.method_8());
		long num = smethod_442(gclass4_0.class154_0.method_28());
		smethod_444(gclass4_0.binaryWriter_0, (byte)233);
		smethod_518(gclass4_0.binaryWriter_0, 0);
		int num2 = smethod_453(gclass4_0.random_0, (int)gclass5_0.method_2() / 50, (int)gclass5_0.method_2() / 25);
		byte[] byte_ = new byte[num2];
		smethod_646(gclass4_0.random_0, byte_);
		smethod_520(gclass4_0.binaryWriter_0, byte_);
		int num3 = -1;
		for (int i = 0; i < smethod_453(gclass4_0.random_0, (int)(gclass5_0.method_2() / 10), (int)(gclass5_0.method_2() / 8)); i++)
		{
			int num4 = GClass4.smethod_0(num3, () => GClass4.smethod_12(gclass4_0.random_0, 53));
			while (num3 != -1 && ((num4 >= 15 && num4 <= 30) || (num4 >= 39 && num4 <= 45)) && num3 >= 15 && num3 <= 30)
			{
				num4 = smethod_443(gclass4_0.random_0, 53);
			}
			if (num3 >= 39 && num3 <= 45)
			{
				num4 = smethod_453(gclass4_0.random_0, 15, 31);
			}
			long num5 = smethod_442(gclass4_0.class154_0.method_28());
			switch (num4)
			{
			case 0:
				smethod_444(gclass4_0.binaryWriter_0, (byte)144);
				break;
			case 1:
				smethod_444(gclass4_0.binaryWriter_0, (byte)184);
				smethod_516(gclass4_0.binaryWriter_0, gclass4_0.random_0.smethod_0());
				break;
			case 2:
				smethod_444(gclass4_0.binaryWriter_0, (byte)185);
				smethod_516(gclass4_0.binaryWriter_0, gclass4_0.random_0.smethod_0());
				break;
			case 3:
				smethod_444(gclass4_0.binaryWriter_0, (byte)186);
				smethod_516(gclass4_0.binaryWriter_0, gclass4_0.random_0.smethod_0());
				break;
			case 4:
				smethod_444(gclass4_0.binaryWriter_0, (byte)187);
				smethod_516(gclass4_0.binaryWriter_0, gclass4_0.random_0.smethod_0());
				break;
			case 5:
				smethod_444(gclass4_0.binaryWriter_0, (byte)189);
				smethod_516(gclass4_0.binaryWriter_0, gclass4_0.random_0.smethod_0());
				break;
			case 6:
				smethod_444(gclass4_0.binaryWriter_0, (byte)190);
				smethod_516(gclass4_0.binaryWriter_0, gclass4_0.random_0.smethod_0());
				break;
			case 7:
				smethod_444(gclass4_0.binaryWriter_0, (byte)191);
				smethod_516(gclass4_0.binaryWriter_0, gclass4_0.random_0.smethod_0());
				break;
			case 8:
				smethod_520(gclass4_0.binaryWriter_0, new byte[2] { 51, 192 });
				break;
			case 9:
				smethod_520(gclass4_0.binaryWriter_0, new byte[2] { 51, 201 });
				break;
			case 10:
				smethod_520(gclass4_0.binaryWriter_0, new byte[2] { 51, 210 });
				break;
			case 11:
				smethod_520(gclass4_0.binaryWriter_0, new byte[2] { 51, 219 });
				break;
			case 12:
				smethod_520(gclass4_0.binaryWriter_0, new byte[2] { 51, 237 });
				break;
			case 13:
				smethod_520(gclass4_0.binaryWriter_0, new byte[2] { 51, 246 });
				break;
			case 14:
				smethod_520(gclass4_0.binaryWriter_0, new byte[2] { 51, 255 });
				break;
			case 15:
				smethod_520(gclass4_0.binaryWriter_0, new byte[2] { 112, 0 });
				break;
			case 16:
				smethod_520(gclass4_0.binaryWriter_0, new byte[2] { 113, 0 });
				break;
			case 17:
				smethod_520(gclass4_0.binaryWriter_0, new byte[2] { 114, 0 });
				break;
			case 18:
				smethod_520(gclass4_0.binaryWriter_0, new byte[2] { 115, 0 });
				break;
			case 19:
				smethod_520(gclass4_0.binaryWriter_0, new byte[2] { 116, 0 });
				break;
			case 20:
				smethod_520(gclass4_0.binaryWriter_0, new byte[2] { 117, 0 });
				break;
			case 21:
				smethod_520(gclass4_0.binaryWriter_0, new byte[2] { 118, 0 });
				break;
			case 22:
				smethod_520(gclass4_0.binaryWriter_0, new byte[2] { 119, 0 });
				break;
			case 23:
				smethod_520(gclass4_0.binaryWriter_0, new byte[2] { 120, 0 });
				break;
			case 24:
				smethod_520(gclass4_0.binaryWriter_0, new byte[2] { 121, 0 });
				break;
			case 25:
				smethod_520(gclass4_0.binaryWriter_0, new byte[2] { 122, 0 });
				break;
			case 26:
				smethod_520(gclass4_0.binaryWriter_0, new byte[2] { 123, 0 });
				break;
			case 27:
				smethod_520(gclass4_0.binaryWriter_0, new byte[2] { 124, 0 });
				break;
			case 28:
				smethod_520(gclass4_0.binaryWriter_0, new byte[2] { 125, 0 });
				break;
			case 29:
				smethod_520(gclass4_0.binaryWriter_0, new byte[2] { 126, 0 });
				break;
			case 30:
				smethod_520(gclass4_0.binaryWriter_0, new byte[2] { 127, 0 });
				break;
			case 31:
				smethod_444(gclass4_0.binaryWriter_0, (byte)80);
				smethod_444(gclass4_0.binaryWriter_0, (byte)88);
				break;
			case 32:
				smethod_444(gclass4_0.binaryWriter_0, (byte)81);
				smethod_444(gclass4_0.binaryWriter_0, (byte)89);
				break;
			case 33:
				smethod_444(gclass4_0.binaryWriter_0, (byte)82);
				smethod_444(gclass4_0.binaryWriter_0, (byte)90);
				break;
			case 34:
				smethod_444(gclass4_0.binaryWriter_0, (byte)83);
				smethod_444(gclass4_0.binaryWriter_0, (byte)91);
				break;
			case 35:
				smethod_444(gclass4_0.binaryWriter_0, (byte)84);
				smethod_444(gclass4_0.binaryWriter_0, (byte)92);
				break;
			case 36:
				smethod_444(gclass4_0.binaryWriter_0, (byte)85);
				smethod_444(gclass4_0.binaryWriter_0, (byte)93);
				break;
			case 37:
				smethod_444(gclass4_0.binaryWriter_0, (byte)86);
				smethod_444(gclass4_0.binaryWriter_0, (byte)94);
				break;
			case 38:
				smethod_444(gclass4_0.binaryWriter_0, (byte)87);
				smethod_444(gclass4_0.binaryWriter_0, (byte)95);
				break;
			case 39:
				smethod_520(gclass4_0.binaryWriter_0, new byte[2] { 133, 192 });
				break;
			case 40:
				smethod_520(gclass4_0.binaryWriter_0, new byte[2] { 133, 201 });
				break;
			case 41:
				smethod_520(gclass4_0.binaryWriter_0, new byte[2] { 133, 210 });
				break;
			case 42:
				smethod_520(gclass4_0.binaryWriter_0, new byte[2] { 133, 219 });
				break;
			case 43:
				smethod_520(gclass4_0.binaryWriter_0, new byte[2] { 133, 237 });
				break;
			case 44:
				smethod_520(gclass4_0.binaryWriter_0, new byte[2] { 133, 246 });
				break;
			case 45:
				smethod_520(gclass4_0.binaryWriter_0, new byte[2] { 133, 255 });
				break;
			case 46:
				smethod_444(gclass4_0.binaryWriter_0, (byte)5);
				smethod_516(gclass4_0.binaryWriter_0, gclass4_0.random_0.smethod_0());
				break;
			case 47:
				smethod_520(gclass4_0.binaryWriter_0, new byte[2] { 129, 193 });
				smethod_516(gclass4_0.binaryWriter_0, gclass4_0.random_0.smethod_0());
				break;
			case 48:
				smethod_520(gclass4_0.binaryWriter_0, new byte[2] { 129, 194 });
				smethod_516(gclass4_0.binaryWriter_0, gclass4_0.random_0.smethod_0());
				break;
			case 49:
				smethod_520(gclass4_0.binaryWriter_0, new byte[2] { 129, 195 });
				smethod_516(gclass4_0.binaryWriter_0, gclass4_0.random_0.smethod_0());
				break;
			case 50:
				smethod_520(gclass4_0.binaryWriter_0, new byte[2] { 129, 197 });
				smethod_516(gclass4_0.binaryWriter_0, gclass4_0.random_0.smethod_0());
				break;
			case 51:
				smethod_520(gclass4_0.binaryWriter_0, new byte[2] { 129, 198 });
				smethod_516(gclass4_0.binaryWriter_0, gclass4_0.random_0.smethod_0());
				break;
			case 52:
				smethod_520(gclass4_0.binaryWriter_0, new byte[2] { 129, 199 });
				smethod_516(gclass4_0.binaryWriter_0, gclass4_0.random_0.smethod_0());
				break;
			}
			long num6 = smethod_442(gclass4_0.class154_0.method_28()) - num5;
			if (num3 >= 15 && num3 <= 30)
			{
				Stream stream_ = gclass4_0.class154_0.method_28();
				smethod_440(stream_, smethod_442(stream_) - (num6 + 1L));
				smethod_444(gclass4_0.binaryWriter_0, (byte)num6);
				Stream stream_2 = gclass4_0.class154_0.method_28();
				smethod_440(stream_2, smethod_442(stream_2) + num6);
			}
			num3 = num4;
		}
		smethod_444(gclass4_0.binaryWriter_0, (byte)233);
		int num7 = (int)(smethod_442(gclass4_0.class154_0.method_28()) - num - 30L);
		if (num7 < 0)
		{
			num7 = 2;
		}
		int num8 = smethod_453(gclass4_0.random_0, 1, num7);
		smethod_518(gclass4_0.binaryWriter_0, num8);
		byte_ = new byte[num8];
		smethod_646(gclass4_0.random_0, byte_);
		smethod_520(gclass4_0.binaryWriter_0, byte_);
		bool flag = smethod_443(gclass4_0.random_0, 2) == 1;
		switch (smethod_443(gclass4_0.random_0, 7))
		{
		case 0:
		{
			uint num9 = gclass4_0.random_0.smethod_0();
			smethod_444(gclass4_0.binaryWriter_0, (byte)184);
			smethod_516(gclass4_0.binaryWriter_0, num9);
			smethod_444(gclass4_0.binaryWriter_0, (byte)61);
			smethod_516(gclass4_0.binaryWriter_0, flag ? GClass4.smethod_0(num9, () => gclass4_0.random_0.smethod_0()) : num9);
			break;
		}
		case 1:
		{
			uint num9 = gclass4_0.random_0.smethod_0();
			smethod_444(gclass4_0.binaryWriter_0, (byte)185);
			smethod_516(gclass4_0.binaryWriter_0, num9);
			smethod_520(gclass4_0.binaryWriter_0, new byte[2] { 129, 249 });
			smethod_516(gclass4_0.binaryWriter_0, flag ? GClass4.smethod_0(num9, () => gclass4_0.random_0.smethod_0()) : num9);
			break;
		}
		case 2:
		{
			uint num9 = gclass4_0.random_0.smethod_0();
			smethod_444(gclass4_0.binaryWriter_0, (byte)186);
			smethod_516(gclass4_0.binaryWriter_0, num9);
			smethod_520(gclass4_0.binaryWriter_0, new byte[2] { 129, 250 });
			smethod_516(gclass4_0.binaryWriter_0, flag ? GClass4.smethod_0(num9, () => gclass4_0.random_0.smethod_0()) : num9);
			break;
		}
		case 3:
		{
			uint num9 = gclass4_0.random_0.smethod_0();
			smethod_444(gclass4_0.binaryWriter_0, (byte)187);
			smethod_516(gclass4_0.binaryWriter_0, num9);
			smethod_520(gclass4_0.binaryWriter_0, new byte[2] { 129, 251 });
			smethod_516(gclass4_0.binaryWriter_0, flag ? GClass4.smethod_0(num9, () => gclass4_0.random_0.smethod_0()) : num9);
			break;
		}
		case 4:
		{
			uint num9 = gclass4_0.random_0.smethod_0();
			smethod_444(gclass4_0.binaryWriter_0, (byte)189);
			smethod_516(gclass4_0.binaryWriter_0, num9);
			smethod_520(gclass4_0.binaryWriter_0, new byte[2] { 129, 253 });
			smethod_516(gclass4_0.binaryWriter_0, flag ? GClass4.smethod_0(num9, () => gclass4_0.random_0.smethod_0()) : num9);
			break;
		}
		case 5:
		{
			uint num9 = gclass4_0.random_0.smethod_0();
			smethod_444(gclass4_0.binaryWriter_0, (byte)190);
			smethod_516(gclass4_0.binaryWriter_0, num9);
			smethod_520(gclass4_0.binaryWriter_0, new byte[2] { 129, 254 });
			smethod_516(gclass4_0.binaryWriter_0, flag ? GClass4.smethod_0(num9, () => gclass4_0.random_0.smethod_0()) : num9);
			break;
		}
		case 6:
		{
			uint num9 = gclass4_0.random_0.smethod_0();
			smethod_444(gclass4_0.binaryWriter_0, (byte)191);
			smethod_516(gclass4_0.binaryWriter_0, num9);
			smethod_520(gclass4_0.binaryWriter_0, new byte[2] { 129, 255 });
			smethod_516(gclass4_0.binaryWriter_0, flag ? GClass4.smethod_0(num9, () => gclass4_0.random_0.smethod_0()) : num9);
			break;
		}
		}
		if (!flag)
		{
			smethod_444(gclass4_0.binaryWriter_0, (byte)117);
		}
		else
		{
			smethod_444(gclass4_0.binaryWriter_0, (byte)116);
		}
		smethod_444(gclass4_0.binaryWriter_0, (byte)smethod_453(gclass4_0.random_0, 2, 128));
		smethod_444(gclass4_0.binaryWriter_0, (byte)97);
		int num10 = (int)(smethod_442(gclass4_0.class154_0.method_28()) - num);
		smethod_444(gclass4_0.binaryWriter_0, (byte)233);
		smethod_518(gclass4_0.binaryWriter_0, (int)(gclass4_0.class154_0.method_6().method_3().imethod_11() - gclass5_0.method_4() - 5 - num10));
		num7 = (int)(gclass5_0.method_2() - (smethod_442(gclass4_0.class154_0.method_28()) - num) - 30L);
		num8 = ((num7 >= 0) ? smethod_453(gclass4_0.random_0, 1, num7) : 0);
		byte_ = new byte[num8];
		smethod_646(gclass4_0.random_0, byte_);
		smethod_520(gclass4_0.binaryWriter_0, byte_);
		long num11 = smethod_442(gclass4_0.class154_0.method_28()) - gclass5_0.method_8();
		int num12 = smethod_453(gclass4_0.random_0, 18, (int)(gclass5_0.method_2() - num11 + 18L));
		smethod_444(gclass4_0.binaryWriter_0, (byte)232);
		smethod_518(gclass4_0.binaryWriter_0, num12);
		int num13 = smethod_443(gclass4_0.random_0, 5);
		switch (num13)
		{
		case 0:
		{
			BinaryWriter binaryWriter_17 = gclass4_0.binaryWriter_0;
			byte[] array17 = new byte[3];
			smethod_614((Array)array17, (RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/);
			smethod_520(binaryWriter_17, array17);
			smethod_520(gclass4_0.binaryWriter_0, new byte[3] { 198, 0, 96 });
			smethod_444(gclass4_0.binaryWriter_0, GClass4.smethod_0<byte>(96, new GClass4.Delegate48<byte>(Class171.smethod_165)));
			BinaryWriter binaryWriter_18 = gclass4_0.binaryWriter_0;
			byte[] array18 = new byte[3];
			smethod_614((Array)array18, (RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/);
			smethod_520(binaryWriter_18, array18);
			smethod_520(gclass4_0.binaryWriter_0, new byte[3] { 198, 0, 233 });
			break;
		}
		case 1:
		{
			BinaryWriter binaryWriter_13 = gclass4_0.binaryWriter_0;
			byte[] array13 = new byte[3];
			smethod_614((Array)array13, (RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/);
			smethod_520(binaryWriter_13, array13);
			BinaryWriter binaryWriter_14 = gclass4_0.binaryWriter_0;
			byte[] array14 = new byte[3];
			smethod_614((Array)array14, (RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/);
			smethod_520(binaryWriter_14, array14);
			smethod_444(gclass4_0.binaryWriter_0, GClass4.smethod_0<byte>(96, new GClass4.Delegate48<byte>(Class171.smethod_165)));
			BinaryWriter binaryWriter_15 = gclass4_0.binaryWriter_0;
			byte[] array15 = new byte[3];
			smethod_614((Array)array15, (RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/);
			smethod_520(binaryWriter_15, array15);
			BinaryWriter binaryWriter_16 = gclass4_0.binaryWriter_0;
			byte[] array16 = new byte[3];
			smethod_614((Array)array16, (RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/);
			smethod_520(binaryWriter_16, array16);
			break;
		}
		case 2:
		{
			BinaryWriter binaryWriter_9 = gclass4_0.binaryWriter_0;
			byte[] array9 = new byte[3];
			smethod_614((Array)array9, (RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/);
			smethod_520(binaryWriter_9, array9);
			BinaryWriter binaryWriter_10 = gclass4_0.binaryWriter_0;
			byte[] array10 = new byte[3];
			smethod_614((Array)array10, (RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/);
			smethod_520(binaryWriter_10, array10);
			smethod_444(gclass4_0.binaryWriter_0, GClass4.smethod_0<byte>(96, new GClass4.Delegate48<byte>(Class171.smethod_165)));
			BinaryWriter binaryWriter_11 = gclass4_0.binaryWriter_0;
			byte[] array11 = new byte[3];
			smethod_614((Array)array11, (RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/);
			smethod_520(binaryWriter_11, array11);
			BinaryWriter binaryWriter_12 = gclass4_0.binaryWriter_0;
			byte[] array12 = new byte[3];
			smethod_614((Array)array12, (RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/);
			smethod_520(binaryWriter_12, array12);
			break;
		}
		case 3:
		{
			BinaryWriter binaryWriter_5 = gclass4_0.binaryWriter_0;
			byte[] array5 = new byte[3];
			smethod_614((Array)array5, (RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/);
			smethod_520(binaryWriter_5, array5);
			BinaryWriter binaryWriter_6 = gclass4_0.binaryWriter_0;
			byte[] array6 = new byte[3];
			smethod_614((Array)array6, (RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/);
			smethod_520(binaryWriter_6, array6);
			smethod_444(gclass4_0.binaryWriter_0, GClass4.smethod_0<byte>(96, new GClass4.Delegate48<byte>(Class171.smethod_165)));
			BinaryWriter binaryWriter_7 = gclass4_0.binaryWriter_0;
			byte[] array7 = new byte[3];
			smethod_614((Array)array7, (RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/);
			smethod_520(binaryWriter_7, array7);
			BinaryWriter binaryWriter_8 = gclass4_0.binaryWriter_0;
			byte[] array8 = new byte[3];
			smethod_614((Array)array8, (RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/);
			smethod_520(binaryWriter_8, array8);
			break;
		}
		case 4:
		{
			BinaryWriter binaryWriter_ = gclass4_0.binaryWriter_0;
			byte[] array = new byte[3];
			smethod_614((Array)array, (RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/);
			smethod_520(binaryWriter_, array);
			BinaryWriter binaryWriter_2 = gclass4_0.binaryWriter_0;
			byte[] array2 = new byte[3];
			smethod_614((Array)array2, (RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/);
			smethod_520(binaryWriter_2, array2);
			smethod_444(gclass4_0.binaryWriter_0, GClass4.smethod_0<byte>(96, new GClass4.Delegate48<byte>(Class171.smethod_165)));
			BinaryWriter binaryWriter_3 = gclass4_0.binaryWriter_0;
			byte[] array3 = new byte[3];
			smethod_614((Array)array3, (RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/);
			smethod_520(binaryWriter_3, array3);
			BinaryWriter binaryWriter_4 = gclass4_0.binaryWriter_0;
			byte[] array4 = new byte[3];
			smethod_614((Array)array4, (RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/);
			smethod_520(binaryWriter_4, array4);
			break;
		}
		}
		num10 = (int)(smethod_442(gclass4_0.class154_0.method_28()) - num);
		smethod_444(gclass4_0.binaryWriter_0, GClass4.smethod_0<byte>(233, new GClass4.Delegate48<byte>(Class171.smethod_165)));
		smethod_518(gclass4_0.binaryWriter_0, (int)(gclass5_0.method_4() + 5 + num2 - (gclass5_0.method_4() + num10 + 5L)));
		Stream stream_3 = gclass4_0.class154_0.method_28();
		smethod_440(stream_3, smethod_442(stream_3) + (num12 - 18));
		switch (num13)
		{
		case 0:
		{
			BinaryWriter binaryWriter_23 = gclass4_0.binaryWriter_0;
			byte[] array23 = new byte[3];
			smethod_614((Array)array23, (RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/);
			smethod_520(binaryWriter_23, array23);
			smethod_444(gclass4_0.binaryWriter_0, (byte)195);
			break;
		}
		case 1:
		{
			BinaryWriter binaryWriter_22 = gclass4_0.binaryWriter_0;
			byte[] array22 = new byte[3];
			smethod_614((Array)array22, (RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/);
			smethod_520(binaryWriter_22, array22);
			smethod_444(gclass4_0.binaryWriter_0, (byte)195);
			break;
		}
		case 2:
		{
			BinaryWriter binaryWriter_21 = gclass4_0.binaryWriter_0;
			byte[] array21 = new byte[3];
			smethod_614((Array)array21, (RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/);
			smethod_520(binaryWriter_21, array21);
			smethod_444(gclass4_0.binaryWriter_0, (byte)195);
			break;
		}
		case 3:
		{
			BinaryWriter binaryWriter_20 = gclass4_0.binaryWriter_0;
			byte[] array20 = new byte[3];
			smethod_614((Array)array20, (RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/);
			smethod_520(binaryWriter_20, array20);
			smethod_444(gclass4_0.binaryWriter_0, (byte)195);
			break;
		}
		case 4:
		{
			BinaryWriter binaryWriter_19 = gclass4_0.binaryWriter_0;
			byte[] array19 = new byte[3];
			smethod_614((Array)array19, (RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/);
			smethod_520(binaryWriter_19, array19);
			smethod_444(gclass4_0.binaryWriter_0, (byte)195);
			break;
		}
		}
		smethod_440(gclass4_0.class154_0.method_28(), num + 1L);
		smethod_518(gclass4_0.binaryWriter_0, num10 - 23);
		gclass4_0.class154_0.method_6().method_3().imethod_12(gclass5_0.method_4());
	}

	static GClass3 smethod_280(GClass2 gclass2_0)
	{
		return gclass2_0.gclass3_0 ?? (gclass2_0.gclass3_0 = new GClass3(gclass2_0));
	}

	[DllImport("user32.dll")]
	static extern IntPtr GetClassLongPtr(IntPtr intptr_0, int int_0);

	static void smethod_281(Class47 class47_0, IntPtr intptr_0)
	{
		if (class47_0.bool_0)
		{
			smethod_218(class47_0.class53_0, intptr_0.ToInt32());
		}
		else
		{
			smethod_117(class47_0.class53_0, intptr_0);
		}
	}

	static bool smethod_282(Class77 class77_0)
	{
		return IsWindowVisible(class77_0.method_0());
	}

	static void smethod_283(Class53 class53_0)
	{
		class53_0.struct18_0.uint_2 |= 8u;
	}

	static void smethod_284(GForm0 gform0_0)
	{
		Color color_ = Class12.class12_0.class14_0.Color_2;
		smethod_647((Control)gform0_0.label_0, color_);
		smethod_647((Control)gform0_0.label_1, color_);
		smethod_647((Control)gform0_0.label_2, color_);
	}

	static Class59 smethod_285(Class58 class58_0, long long_0 = 0L, Class47 class47_0)
	{
		if (class47_0.bool_0)
		{
			class47_0.class53_0.struct18_0.uint_2 |= 8u;
		}
		return smethod_252(class58_0, long_0);
	}

	static void smethod_286(string string_0)
	{
		FileStream fileStream = smethod_512(string_0, FileMode.Open, FileAccess.ReadWrite, FileShare.Read);
		try
		{
			BinaryReader binaryReader = smethod_439((Stream)fileStream);
			try
			{
				BinaryWriter binaryWriter = smethod_515((Stream)fileStream);
				try
				{
					smethod_440((Stream)fileStream, 0L);
					if (smethod_648(binaryReader) != 23117)
					{
						return;
					}
					smethod_440((Stream)fileStream, 60L);
					smethod_440((Stream)fileStream, (long)smethod_649(binaryReader));
					if (smethod_649(binaryReader) == 17744)
					{
						smethod_440((Stream)fileStream, smethod_442((Stream)fileStream) + 20L);
						short num = smethod_648(binaryReader);
						smethod_440((Stream)fileStream, smethod_442((Stream)fileStream) + ((num == 267) ? 86 : 102));
						long num2 = smethod_442((Stream)fileStream);
						smethod_440((Stream)fileStream, 0L);
						SHA512 hashAlgorithm_ = smethod_650();
						byte[] array = smethod_448(binaryReader, (int)num2);
						smethod_651((HashAlgorithm)hashAlgorithm_, array, 0, array.Length, array, 0);
						smethod_440((Stream)fileStream, smethod_442((Stream)fileStream) + 4L);
						while (smethod_447((Stream)fileStream) - smethod_442((Stream)fileStream) >= 1024L)
						{
							array = smethod_448(binaryReader, 1024);
							smethod_651((HashAlgorithm)hashAlgorithm_, array, 0, 1024, array, 0);
						}
						byte[] array2 = smethod_448(binaryReader, (int)(smethod_447((Stream)fileStream) - smethod_442((Stream)fileStream)));
						smethod_652((HashAlgorithm)hashAlgorithm_, array2, 0, array2.Length);
						int num3 = 0;
						for (int i = 0; i < smethod_653((HashAlgorithm)hashAlgorithm_).Length; i += 4)
						{
							num3 += smethod_605(smethod_653((HashAlgorithm)hashAlgorithm_), i);
						}
						smethod_440((Stream)fileStream, num2);
						smethod_518(binaryWriter, num3);
					}
				}
				finally
				{
					if (binaryWriter != null)
					{
						smethod_446((IDisposable)binaryWriter);
					}
				}
			}
			finally
			{
				if (binaryReader != null)
				{
					smethod_446((IDisposable)binaryReader);
				}
			}
		}
		finally
		{
			if (fileStream != null)
			{
				smethod_446((IDisposable)fileStream);
			}
		}
	}

	static byte[] smethod_287()
	{
		return (byte[])smethod_548(smethod_123(), Class178.smethod_0(17959), Class68.cultureInfo_0);
	}

	[DllImport("shell32.dll")]
	static extern IntPtr SHGetFileInfo(string string_0, uint uint_0, ref Class122.Struct35 struct35_0, uint uint_1, Class122.Enum19 enum19_0);

	static Class149 smethod_288(Class5 class5_0, Class154 class154_0)
	{
		Class157 @class = class154_0.method_6().method_3().imethod_49()[13];
		if (@class.method_0() != 0 && @class.method_2() != 0)
		{
			long num = smethod_134(class154_0, @class.method_0());
			if (num == -1L || !class5_0.imethod_0(num))
			{
				return null;
			}
			if (class5_0.imethod_0(num + @class.method_2()))
			{
				smethod_156(class5_0, num);
				return new Class149(class5_0, class154_0);
			}
			return null;
		}
		return null;
	}

	[DllImport("kernel32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	static extern bool GetExitCodeThread(IntPtr intptr_0, out uint uint_0);

	[DllImport("kernel32.dll")]
	static extern IntPtr OpenThread(Class124.Enum31 enum31_0, bool bool_0, int int_0);

	[DllImport("ntdll.dll", SetLastError = true)]
	static extern uint NtQueryInformationThread(IntPtr intptr_0, Class124.Enum25 enum25_0, out Class124.Struct48 struct48_0, int int_0, out int int_1);

	static void smethod_289(GForm2 gform2_0)
	{
		ComponentResourceManager componentResourceManager = smethod_564(smethod_449(typeof(GForm2).TypeHandle));
		gform2_0.groupBox_0 = smethod_482();
		gform2_0.button_0 = smethod_483();
		gform2_0.comboBox_0 = smethod_485();
		gform2_0.groupBox_1 = smethod_482();
		gform2_0.numericUpDown_0 = smethod_654();
		gform2_0.label_0 = smethod_488();
		gform2_0.numericUpDown_1 = smethod_654();
		gform2_0.label_1 = smethod_488();
		gform2_0.checkBox_0 = smethod_627();
		gform2_0.checkBox_1 = smethod_627();
		gform2_0.checkBox_2 = smethod_627();
		gform2_0.groupBox_2 = smethod_482();
		gform2_0.button_1 = smethod_483();
		gform2_0.comboBox_1 = smethod_485();
		gform2_0.groupBox_3 = smethod_482();
		gform2_0.checkBox_3 = smethod_627();
		gform2_0.checkBox_4 = smethod_627();
		gform2_0.groupBox_4 = smethod_482();
		gform2_0.label_2 = smethod_488();
		gform2_0.panel_0 = smethod_655();
		gform2_0.panel_1 = smethod_655();
		gform2_0.label_3 = smethod_488();
		gform2_0.label_4 = smethod_488();
		gform2_0.panel_2 = smethod_655();
		gform2_0.button_2 = smethod_483();
		gform2_0.button_3 = smethod_483();
		gform2_0.groupBox_5 = smethod_482();
		gform2_0.button_4 = smethod_483();
		gform2_0.button_5 = smethod_483();
		gform2_0.button_6 = smethod_483();
		gform2_0.colorDialog_0 = smethod_656();
		smethod_489((Control)gform2_0.groupBox_0);
		smethod_489((Control)gform2_0.groupBox_1);
		smethod_490((ISupportInitialize)gform2_0.numericUpDown_0);
		smethod_490((ISupportInitialize)gform2_0.numericUpDown_1);
		smethod_489((Control)gform2_0.groupBox_2);
		smethod_489((Control)gform2_0.groupBox_3);
		smethod_489((Control)gform2_0.groupBox_4);
		smethod_489((Control)gform2_0.groupBox_5);
		smethod_491((Control)gform2_0);
		smethod_493(smethod_492((Control)gform2_0.groupBox_0), (Control)gform2_0.button_0);
		smethod_493(smethod_492((Control)gform2_0.groupBox_0), (Control)gform2_0.comboBox_0);
		gform2_0.groupBox_0.Location = new Point(12, 12);
		gform2_0.groupBox_0.Name = Class178.smethod_0(17972);
		gform2_0.groupBox_0.Size = new Size(180, 84);
		gform2_0.groupBox_0.TabIndex = 0;
		gform2_0.groupBox_0.TabStop = false;
		gform2_0.groupBox_0.Text = Class178.smethod_0(18005);
		gform2_0.button_0.Location = new Point(9, 48);
		gform2_0.button_0.Name = Class178.smethod_0(18030);
		gform2_0.button_0.Size = new Size(162, 23);
		gform2_0.button_0.TabIndex = 1;
		gform2_0.button_0.Text = Class178.smethod_0(18059);
		gform2_0.button_0.UseVisualStyleBackColor = true;
		gform2_0.button_0.Click += new EventHandler(gform2_0.method_4);
		gform2_0.comboBox_0.DropDownStyle = ComboBoxStyle.DropDownList;
		gform2_0.comboBox_0.FormattingEnabled = true;
		gform2_0.comboBox_0.Items.AddRange(new object[5]
		{
			Class178.smethod_0(18072),
			Class178.smethod_0(18097),
			Class178.smethod_0(18122),
			Class178.smethod_0(18143),
			Class178.smethod_0(18168)
		});
		gform2_0.comboBox_0.Location = new Point(9, 21);
		gform2_0.comboBox_0.Name = Class178.smethod_0(18185);
		gform2_0.comboBox_0.Size = new Size(162, 21);
		gform2_0.comboBox_0.TabIndex = 0;
		gform2_0.groupBox_1.Controls.Add(gform2_0.numericUpDown_0);
		gform2_0.groupBox_1.Controls.Add(gform2_0.label_0);
		gform2_0.groupBox_1.Controls.Add(gform2_0.numericUpDown_1);
		gform2_0.groupBox_1.Controls.Add(gform2_0.label_1);
		gform2_0.groupBox_1.Controls.Add(gform2_0.checkBox_0);
		gform2_0.groupBox_1.Controls.Add(gform2_0.checkBox_1);
		gform2_0.groupBox_1.Controls.Add(gform2_0.checkBox_2);
		gform2_0.groupBox_1.Location = new Point(12, 102);
		gform2_0.groupBox_1.Name = Class178.smethod_0(18218);
		gform2_0.groupBox_1.Size = new Size(180, 149);
		gform2_0.groupBox_1.TabIndex = 1;
		gform2_0.groupBox_1.TabStop = false;
		gform2_0.groupBox_1.Text = Class178.smethod_0(18251);
		gform2_0.numericUpDown_0.Increment = new decimal(new int[4] { 100, 0, 0, 0 });
		gform2_0.numericUpDown_0.Location = new Point(98, 115);
		gform2_0.numericUpDown_0.Maximum = new decimal(new int[4] { 30000, 0, 0, 0 });
		gform2_0.numericUpDown_0.Name = Class178.smethod_0(18276);
		gform2_0.numericUpDown_0.Size = new Size(73, 22);
		gform2_0.numericUpDown_0.TabIndex = 6;
		gform2_0.label_0.AutoSize = true;
		gform2_0.label_0.Location = new Point(6, 117);
		gform2_0.label_0.Name = Class178.smethod_0(18313);
		gform2_0.label_0.Size = new Size(86, 13);
		gform2_0.label_0.TabIndex = 5;
		gform2_0.label_0.Text = Class178.smethod_0(18338);
		gform2_0.numericUpDown_1.Increment = new decimal(new int[4] { 100, 0, 0, 0 });
		gform2_0.numericUpDown_1.Location = new Point(98, 90);
		gform2_0.numericUpDown_1.Maximum = new decimal(new int[4] { 30000, 0, 0, 0 });
		gform2_0.numericUpDown_1.Name = Class178.smethod_0(18359);
		gform2_0.numericUpDown_1.Size = new Size(73, 22);
		gform2_0.numericUpDown_1.TabIndex = 4;
		gform2_0.label_1.AutoSize = true;
		gform2_0.label_1.Location = new Point(6, 92);
		gform2_0.label_1.Name = Class178.smethod_0(18392);
		gform2_0.label_1.Size = new Size(68, 13);
		gform2_0.label_1.TabIndex = 3;
		gform2_0.label_1.Text = Class178.smethod_0(18417);
		gform2_0.checkBox_0.AutoSize = true;
		gform2_0.checkBox_0.Location = new Point(9, 67);
		gform2_0.checkBox_0.Name = Class178.smethod_0(18438);
		gform2_0.checkBox_0.Size = new Size(93, 17);
		gform2_0.checkBox_0.TabIndex = 2;
		gform2_0.checkBox_0.Text = Class178.smethod_0(18467);
		gform2_0.checkBox_0.UseVisualStyleBackColor = true;
		gform2_0.checkBox_1.AutoSize = true;
		gform2_0.checkBox_1.Location = new Point(9, 44);
		gform2_0.checkBox_1.Name = Class178.smethod_0(18488);
		gform2_0.checkBox_1.Size = new Size(102, 17);
		gform2_0.checkBox_1.TabIndex = 1;
		gform2_0.checkBox_1.Text = Class178.smethod_0(18517);
		gform2_0.checkBox_1.UseVisualStyleBackColor = true;
		gform2_0.checkBox_2.AutoSize = true;
		gform2_0.checkBox_2.Location = new Point(9, 21);
		gform2_0.checkBox_2.Name = Class178.smethod_0(18538);
		gform2_0.checkBox_2.Size = new Size(82, 17);
		gform2_0.checkBox_2.TabIndex = 0;
		gform2_0.checkBox_2.Text = Class178.smethod_0(18563);
		gform2_0.checkBox_2.UseVisualStyleBackColor = true;
		gform2_0.checkBox_2.CheckedChanged += new EventHandler(gform2_0.method_2);
		gform2_0.groupBox_2.Controls.Add(gform2_0.button_1);
		gform2_0.groupBox_2.Controls.Add(gform2_0.comboBox_1);
		gform2_0.groupBox_2.Location = new Point(203, 12);
		gform2_0.groupBox_2.Name = Class178.smethod_0(18580);
		gform2_0.groupBox_2.Size = new Size(180, 84);
		gform2_0.groupBox_2.TabIndex = 2;
		gform2_0.groupBox_2.TabStop = false;
		gform2_0.groupBox_2.Text = Class178.smethod_0(18605);
		gform2_0.button_1.Location = new Point(9, 48);
		gform2_0.button_1.Name = Class178.smethod_0(18634);
		gform2_0.button_1.Size = new Size(162, 23);
		gform2_0.button_1.TabIndex = 3;
		gform2_0.button_1.Text = Class178.smethod_0(18059);
		gform2_0.button_1.UseVisualStyleBackColor = true;
		gform2_0.button_1.Click += new EventHandler(gform2_0.method_3);
		gform2_0.comboBox_1.DropDownStyle = ComboBoxStyle.DropDownList;
		gform2_0.comboBox_1.FormattingEnabled = true;
		gform2_0.comboBox_1.Items.AddRange(new object[5]
		{
			Class178.smethod_0(18671),
			Class178.smethod_0(18680),
			Class178.smethod_0(18689),
			Class178.smethod_0(18702),
			Class178.smethod_0(18715)
		});
		gform2_0.comboBox_1.Location = new Point(9, 21);
		gform2_0.comboBox_1.Name = Class178.smethod_0(18724);
		gform2_0.comboBox_1.Size = new Size(162, 21);
		gform2_0.comboBox_1.TabIndex = 3;
		gform2_0.comboBox_1.SelectedIndexChanged += new EventHandler(gform2_0.method_6);
		gform2_0.groupBox_3.Controls.Add(gform2_0.checkBox_3);
		gform2_0.groupBox_3.Controls.Add(gform2_0.checkBox_4);
		gform2_0.groupBox_3.Location = new Point(12, 257);
		gform2_0.groupBox_3.Name = Class178.smethod_0(18757);
		gform2_0.groupBox_3.Size = new Size(180, 48);
		gform2_0.groupBox_3.TabIndex = 3;
		gform2_0.groupBox_3.TabStop = false;
		gform2_0.groupBox_3.Text = Class178.smethod_0(18782);
		gform2_0.checkBox_3.AutoSize = true;
		gform2_0.checkBox_3.Location = new Point(83, 21);
		gform2_0.checkBox_3.Name = Class178.smethod_0(18811);
		gform2_0.checkBox_3.Size = new Size(93, 17);
		gform2_0.checkBox_3.TabIndex = 1;
		gform2_0.checkBox_3.Text = Class178.smethod_0(18836);
		gform2_0.checkBox_3.UseVisualStyleBackColor = true;
		gform2_0.checkBox_4.AutoSize = true;
		gform2_0.checkBox_4.Location = new Point(9, 21);
		gform2_0.checkBox_4.Name = Class178.smethod_0(18853);
		gform2_0.checkBox_4.Size = new Size(68, 17);
		gform2_0.checkBox_4.TabIndex = 0;
		gform2_0.checkBox_4.Text = Class178.smethod_0(18874);
		gform2_0.checkBox_4.UseVisualStyleBackColor = true;
		gform2_0.groupBox_4.Controls.Add(gform2_0.label_2);
		gform2_0.groupBox_4.Controls.Add(gform2_0.panel_0);
		gform2_0.groupBox_4.Controls.Add(gform2_0.panel_1);
		gform2_0.groupBox_4.Controls.Add(gform2_0.label_3);
		gform2_0.groupBox_4.Controls.Add(gform2_0.label_4);
		gform2_0.groupBox_4.Controls.Add(gform2_0.panel_2);
		gform2_0.groupBox_4.Location = new Point(202, 102);
		gform2_0.groupBox_4.Name = Class178.smethod_0(18887);
		gform2_0.groupBox_4.Size = new Size(181, 102);
		gform2_0.groupBox_4.TabIndex = 4;
		gform2_0.groupBox_4.TabStop = false;
		gform2_0.groupBox_4.Text = Class178.smethod_0(18916);
		gform2_0.label_2.AutoSize = true;
		gform2_0.label_2.Location = new Point(7, 71);
		gform2_0.label_2.Name = Class178.smethod_0(18937);
		gform2_0.label_2.Size = new Size(120, 13);
		gform2_0.label_2.TabIndex = 5;
		gform2_0.label_2.Text = Class178.smethod_0(18966);
		gform2_0.panel_0.BorderStyle = BorderStyle.FixedSingle;
		gform2_0.panel_0.Cursor = Cursors.Hand;
		gform2_0.panel_0.Location = new Point(152, 67);
		gform2_0.panel_0.Name = Class178.smethod_0(18995);
		gform2_0.panel_0.Size = new Size(20, 20);
		gform2_0.panel_0.TabIndex = 4;
		gform2_0.panel_0.Click += new EventHandler(gform2_0.method_15);
		gform2_0.panel_1.BorderStyle = BorderStyle.FixedSingle;
		gform2_0.panel_1.Cursor = Cursors.Hand;
		gform2_0.panel_1.Location = new Point(152, 44);
		gform2_0.panel_1.Name = Class178.smethod_0(19024);
		gform2_0.panel_1.Size = new Size(20, 20);
		gform2_0.panel_1.TabIndex = 3;
		gform2_0.panel_1.Click += new EventHandler(gform2_0.method_14);
		gform2_0.label_3.AutoSize = true;
		gform2_0.label_3.Location = new Point(7, 48);
		gform2_0.label_3.Name = Class178.smethod_0(19053);
		gform2_0.label_3.Size = new Size(120, 13);
		gform2_0.label_3.TabIndex = 2;
		gform2_0.label_3.Text = Class178.smethod_0(19082);
		gform2_0.label_4.AutoSize = true;
		gform2_0.label_4.Location = new Point(7, 25);
		gform2_0.label_4.Name = Class178.smethod_0(19111);
		gform2_0.label_4.Size = new Size(61, 13);
		gform2_0.label_4.TabIndex = 1;
		gform2_0.label_4.Text = Class178.smethod_0(19132);
		gform2_0.panel_2.BorderStyle = BorderStyle.FixedSingle;
		gform2_0.panel_2.Cursor = Cursors.Hand;
		gform2_0.panel_2.Location = new Point(152, 21);
		gform2_0.panel_2.Name = Class178.smethod_0(19149);
		gform2_0.panel_2.Size = new Size(20, 20);
		gform2_0.panel_2.TabIndex = 0;
		gform2_0.panel_2.Click += new EventHandler(gform2_0.method_13);
		gform2_0.button_2.Location = new Point(12, 315);
		gform2_0.button_2.Name = Class178.smethod_0(19166);
		gform2_0.button_2.Size = new Size(110, 23);
		gform2_0.button_2.TabIndex = 5;
		gform2_0.button_2.Text = Class178.smethod_0(19183);
		gform2_0.button_2.UseVisualStyleBackColor = true;
		gform2_0.button_2.Click += new EventHandler(gform2_0.method_7);
		gform2_0.button_3.Location = new Point(273, 315);
		gform2_0.button_3.Name = Class178.smethod_0(19192);
		gform2_0.button_3.Size = new Size(110, 23);
		gform2_0.button_3.TabIndex = 7;
		gform2_0.button_3.Text = Class178.smethod_0(19205);
		gform2_0.button_3.UseVisualStyleBackColor = true;
		gform2_0.button_3.Click += new EventHandler(gform2_0.method_8);
		gform2_0.groupBox_5.Controls.Add(gform2_0.button_4);
		gform2_0.groupBox_5.Controls.Add(gform2_0.button_5);
		gform2_0.groupBox_5.Controls.Add(gform2_0.button_6);
		gform2_0.groupBox_5.Location = new Point(203, 210);
		gform2_0.groupBox_5.Name = Class178.smethod_0(19210);
		gform2_0.groupBox_5.Size = new Size(180, 95);
		gform2_0.groupBox_5.TabIndex = 8;
		gform2_0.groupBox_5.TabStop = false;
		gform2_0.groupBox_5.Text = Class178.smethod_0(19231);
		gform2_0.button_4.Location = new Point(9, 65);
		gform2_0.button_4.Name = Class178.smethod_0(19240);
		gform2_0.button_4.Size = new Size(162, 23);
		gform2_0.button_4.TabIndex = 2;
		gform2_0.button_4.Text = Class178.smethod_0(19273);
		gform2_0.button_4.UseVisualStyleBackColor = true;
		gform2_0.button_4.Click += new EventHandler(gform2_0.method_12);
		gform2_0.button_5.Location = new Point(9, 41);
		gform2_0.button_5.Name = Class178.smethod_0(19302);
		gform2_0.button_5.Size = new Size(162, 23);
		gform2_0.button_5.TabIndex = 1;
		gform2_0.button_5.Text = Class178.smethod_0(19327);
		gform2_0.button_5.UseVisualStyleBackColor = true;
		gform2_0.button_5.Click += new EventHandler(gform2_0.method_11);
		gform2_0.button_6.Location = new Point(9, 17);
		gform2_0.button_6.Name = Class178.smethod_0(19344);
		gform2_0.button_6.Size = new Size(162, 23);
		gform2_0.button_6.TabIndex = 0;
		gform2_0.button_6.Text = Class178.smethod_0(19385);
		gform2_0.button_6.UseVisualStyleBackColor = true;
		gform2_0.button_6.Click += new EventHandler(gform2_0.method_10);
		gform2_0.AutoScaleDimensions = new SizeF(96f, 96f);
		gform2_0.AutoScaleMode = AutoScaleMode.Dpi;
		gform2_0.ClientSize = new Size(396, 347);
		gform2_0.Controls.Add(gform2_0.groupBox_5);
		gform2_0.Controls.Add(gform2_0.button_3);
		gform2_0.Controls.Add(gform2_0.button_2);
		gform2_0.Controls.Add(gform2_0.groupBox_4);
		gform2_0.Controls.Add(gform2_0.groupBox_3);
		gform2_0.Controls.Add(gform2_0.groupBox_2);
		gform2_0.Controls.Add(gform2_0.groupBox_1);
		gform2_0.Controls.Add(gform2_0.groupBox_0);
		gform2_0.Font = new Font(Class178.smethod_0(11956), 8.25f);
		gform2_0.FormBorderStyle = FormBorderStyle.FixedToolWindow;
		gform2_0.Icon = (Icon)componentResourceManager.GetObject(Class178.smethod_0(13062));
		gform2_0.MaximizeBox = false;
		gform2_0.MinimizeBox = false;
		gform2_0.Name = Class178.smethod_0(19418);
		gform2_0.Text = Class178.smethod_0(19435);
		gform2_0.FormClosing += new FormClosingEventHandler(gform2_0.method_9);
		gform2_0.groupBox_0.ResumeLayout(performLayout: false);
		gform2_0.groupBox_1.ResumeLayout(performLayout: false);
		gform2_0.groupBox_1.PerformLayout();
		((ISupportInitialize)gform2_0.numericUpDown_0).EndInit();
		((ISupportInitialize)gform2_0.numericUpDown_1).EndInit();
		gform2_0.groupBox_2.ResumeLayout(performLayout: false);
		gform2_0.groupBox_3.ResumeLayout(performLayout: false);
		gform2_0.groupBox_3.PerformLayout();
		gform2_0.groupBox_4.ResumeLayout(performLayout: false);
		gform2_0.groupBox_4.PerformLayout();
		gform2_0.groupBox_5.ResumeLayout(performLayout: false);
		gform2_0.ResumeLayout(performLayout: false);
	}

	static bool smethod_290(int int_0, ushort ushort_0, int int_1, int int_2 = -1)
	{
		Class124.Struct37 @struct;
		if (GetProcAddress(GetModuleHandle(Class178.smethod_0(8549)), Class178.smethod_0(19448)) != IntPtr.Zero)
		{
			@struct = default(Class124.Struct37);
			@struct.int_0 = smethod_449(typeof(Class124.Struct37).TypeHandle).smethod_7();
			Class124.Struct37 struct37_ = @struct;
			if (RtlGetVersion(ref struct37_) == 0)
			{
				if (struct37_.int_1 <= int_1)
				{
					if (struct37_.int_1 >= int_1)
					{
						if (struct37_.int_2 <= int_0)
						{
							if (struct37_.int_2 >= int_0)
							{
								if (int_2 != -1)
								{
									if (struct37_.int_3 > int_2)
									{
										return true;
									}
									if (struct37_.int_3 < int_2)
									{
										return false;
									}
								}
								return struct37_.ushort_0 >= ushort_0;
							}
							return false;
						}
						return true;
					}
					return false;
				}
				return true;
			}
		}
		@struct = default(Class124.Struct37);
		@struct.int_0 = smethod_449(typeof(Class124.Struct37).TypeHandle).smethod_7();
		Class124.Struct37 struct37_2 = @struct;
		ulong ulong_ = VerSetConditionMask(VerSetConditionMask(VerSetConditionMask(0uL, 2u, (byte)3), 1u, (byte)3), 32u, (byte)3);
		struct37_2.int_1 = int_1;
		struct37_2.int_2 = int_0;
		struct37_2.ushort_0 = ushort_0;
		if (int_2 != -1)
		{
			struct37_2.int_3 = int_2;
		}
		return VerifyVersionInfo(ref struct37_2, 35u, ulong_);
	}

	static void smethod_291(GForm0.Class21 class21_0, string string_0)
	{
		class21_0.method_0().string_0 = string_0;
	}

	static void smethod_292(Class53 class53_0)
	{
		if (!class53_0.method_0() && !Class49.bool_0)
		{
			throw smethod_479(Class178.smethod_0(11455));
		}
		smethod_31(class53_0, Enum7.const_423);
	}

	static void smethod_293(Class53 class53_0, Class57 class57_0)
	{
		smethod_347((Class56)class57_0, Enum7.const_463, class53_0);
	}

	static void smethod_294(string string_0, Class154 class154_0)
	{
		FileStream fileStream = smethod_657(string_0);
		try
		{
			smethod_526((Stream)fileStream, 0L);
			smethod_310((Stream)fileStream, class154_0);
		}
		finally
		{
			if (fileStream != null)
			{
				smethod_446((IDisposable)fileStream);
			}
		}
	}

	static bool smethod_295(Class75 class75_0)
	{
		IntPtr intPtr = OpenThread(Class124.Enum31.flag_1, bool_0: false, class75_0.method_0());
		if (intPtr == IntPtr.Zero)
		{
			return false;
		}
		int num = SuspendThread(intPtr);
		CloseHandle(intPtr);
		return num != -1;
	}

	static Class57 smethod_296(UIntPtr uintptr_0)
	{
		return new Class57((IntPtr)(long)(ulong)uintptr_0, bool_0: true);
	}

	static bool smethod_297(GClass2 gclass2_0)
	{
		if (gclass2_0.bool_4 && !gclass2_0.bool_3)
		{
			return true;
		}
		IntPtr intPtr = smethod_245(gclass2_0, Class124.Enum32.flag_11, bool_0: false, gclass2_0.method_0());
		if (intPtr == IntPtr.Zero)
		{
			intPtr = smethod_245(gclass2_0, Class127.bool_1 ? Class124.Enum32.flag_10 : Class124.Enum32.flag_9, bool_0: false, gclass2_0.method_0());
			if (intPtr == IntPtr.Zero)
			{
				return true;
			}
			GetExitCodeProcess(intPtr, out uint uint_);
			smethod_27(gclass2_0, intPtr);
			return uint_ != 259;
		}
		uint num = WaitForSingleObject(intPtr, 0u);
		smethod_27(gclass2_0, intPtr);
		return num != 258;
	}

	[DllImport("user32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	static extern bool ChangeWindowMessageFilterEx(IntPtr intptr_0, uint uint_0, Class10.Enum1 enum1_0, ref Class10.Struct5 struct5_0);

	static Class141 smethod_298(Class154 class154_0, Class5 class5_0)
	{
		Class157 @class = class154_0.method_6().method_3().imethod_49()[3];
		if (@class.method_0() != 0 && @class.method_2() != 0)
		{
			long num = smethod_134(class154_0, @class.method_0());
			if (num != -1L && class5_0.imethod_0(num))
			{
				if (class5_0.imethod_0(num + @class.method_2()))
				{
					smethod_156(class5_0, num);
					return new Class141(class5_0, @class);
				}
				return null;
			}
			return null;
		}
		return null;
	}

	static void smethod_299(GClass4 gclass4_0, GClass5 gclass5_0)
	{
		Class157 @class = gclass4_0.class154_0.method_6().method_3().imethod_49()[5];
		long num = smethod_134(gclass4_0.class154_0, @class.method_0());
		if (num == -1L)
		{
			return;
		}
		if (gclass5_0.method_2() < @class.method_2())
		{
			gclass5_0.method_3(@class.method_2());
		}
		if (gclass5_0.method_6() < @class.method_2())
		{
			return;
		}
		Stream stream = smethod_259(gclass4_0.class154_0, num, (int)@class.method_2());
		byte[] byte_;
		try
		{
			BinaryReader binaryReader = smethod_439(stream);
			try
			{
				byte_ = smethod_448(binaryReader, (int)@class.method_2());
			}
			finally
			{
				if (binaryReader != null)
				{
					smethod_446((IDisposable)binaryReader);
				}
			}
		}
		finally
		{
			if (stream != null)
			{
				smethod_446((IDisposable)stream);
			}
		}
		smethod_429(gclass4_0, num, (long)@class.method_2());
		smethod_440(gclass4_0.class154_0.method_28(), (long)gclass5_0.method_8());
		smethod_520(gclass4_0.binaryWriter_0, byte_);
		@class.method_1(gclass5_0.method_4());
	}

	static bool smethod_300(Class179.Class184 class184_0, Class179.Class181 class181_0)
	{
		while (true)
		{
			switch (class184_0.int_2)
			{
			case 5:
			{
				int int_ = Class179.Class184.int_1[class184_0.int_7];
				int num = smethod_60(class181_0, int_);
				if (num >= 0)
				{
					smethod_390(class181_0, int_);
					num += Class179.Class184.int_0[class184_0.int_7];
					while (num-- > 0)
					{
						class184_0.byte_1[class184_0.int_8++] = class184_0.byte_2;
					}
					if (class184_0.int_8 == class184_0.int_6)
					{
						return true;
					}
					goto IL_0074;
				}
				return false;
			}
			case 4:
			{
				int num2;
				while (((num2 = smethod_96(class184_0.class183_0, class181_0)) & -16) == 0)
				{
					class184_0.byte_1[class184_0.int_8++] = (class184_0.byte_2 = (byte)num2);
					if (class184_0.int_8 == class184_0.int_6)
					{
						return true;
					}
				}
				if (num2 >= 0)
				{
					if (num2 >= 17)
					{
						class184_0.byte_2 = 0;
					}
					class184_0.int_7 = num2 - 16;
					class184_0.int_2 = 5;
					goto case 5;
				}
				return false;
			}
			case 3:
				while (class184_0.int_8 < class184_0.int_5)
				{
					int num3 = smethod_60(class181_0, 3);
					if (num3 >= 0)
					{
						smethod_390(class181_0, 3);
						class184_0.byte_0[Class179.Class184.int_9[class184_0.int_8]] = (byte)num3;
						class184_0.int_8++;
						continue;
					}
					return false;
				}
				class184_0.class183_0 = new Class179.Class183(class184_0.byte_0);
				class184_0.byte_0 = null;
				class184_0.int_8 = 0;
				class184_0.int_2 = 4;
				goto case 4;
			case 2:
				class184_0.int_5 = smethod_60(class181_0, 4);
				if (class184_0.int_5 >= 0)
				{
					class184_0.int_5 += 4;
					smethod_390(class181_0, 4);
					class184_0.byte_0 = new byte[19];
					class184_0.int_8 = 0;
					class184_0.int_2 = 3;
					goto case 3;
				}
				return false;
			case 1:
				class184_0.int_4 = smethod_60(class181_0, 5);
				if (class184_0.int_4 >= 0)
				{
					class184_0.int_4++;
					smethod_390(class181_0, 5);
					class184_0.int_6 = class184_0.int_3 + class184_0.int_4;
					class184_0.byte_1 = new byte[class184_0.int_6];
					class184_0.int_2 = 2;
					goto case 2;
				}
				return false;
			case 0:
				class184_0.int_3 = smethod_60(class181_0, 5);
				if (class184_0.int_3 >= 0)
				{
					class184_0.int_3 += 257;
					smethod_390(class181_0, 5);
					class184_0.int_2 = 1;
					goto case 1;
				}
				return false;
			}
			continue;
			IL_0074:
			class184_0.int_2 = 4;
		}
	}

	static void smethod_301(Class53 class53_0, Class63 class63_0, Class57 class57_0)
	{
		smethod_136(class53_0, Enum7.const_266, (Class56)class63_0, (Class56)class57_0);
	}

	static void smethod_302(Form1 form1_0)
	{
		ComponentResourceManager componentResourceManager = smethod_564(smethod_449(typeof(Form1).TypeHandle));
		form1_0.panel_0 = smethod_655();
		form1_0.pictureBox_0 = smethod_658();
		form1_0.label_0 = smethod_488();
		form1_0.label_1 = smethod_488();
		form1_0.label_2 = smethod_488();
		form1_0.label_3 = smethod_488();
		form1_0.linkLabel_0 = smethod_659();
		form1_0.label_4 = smethod_488();
		smethod_489((Control)form1_0.panel_0);
		smethod_490((ISupportInitialize)form1_0.pictureBox_0);
		smethod_491((Control)form1_0);
		smethod_634((Control)form1_0.panel_0, Color.White);
		smethod_660(form1_0.panel_0, BorderStyle.FixedSingle);
		smethod_493(smethod_492((Control)form1_0.panel_0), (Control)form1_0.pictureBox_0);
		smethod_493(smethod_492((Control)form1_0.panel_0), (Control)form1_0.label_0);
		smethod_493(smethod_492((Control)form1_0.panel_0), (Control)form1_0.label_1);
		form1_0.panel_0.Location = new Point(-3, -1);
		form1_0.panel_0.Name = Class178.smethod_0(19469);
		form1_0.panel_0.Size = new Size(346, 89);
		form1_0.panel_0.TabIndex = 0;
		form1_0.pictureBox_0.BackgroundImage = (Image)componentResourceManager.GetObject(Class178.smethod_0(19490));
		form1_0.pictureBox_0.Location = new Point(15, 16);
		form1_0.pictureBox_0.Name = Class178.smethod_0(19531);
		form1_0.pictureBox_0.Size = new Size(48, 48);
		form1_0.pictureBox_0.TabIndex = 2;
		form1_0.pictureBox_0.TabStop = false;
		form1_0.label_0.AutoSize = true;
		form1_0.label_0.Font = new Font(Class178.smethod_0(11956), 11.25f);
		form1_0.label_0.Location = new Point(80, 45);
		form1_0.label_0.Name = Class178.smethod_0(19552);
		form1_0.label_0.Size = new Size(0, 20);
		form1_0.label_0.TabIndex = 1;
		form1_0.label_1.AutoSize = true;
		form1_0.label_1.Font = new Font(Class178.smethod_0(19569), 15.75f, FontStyle.Bold);
		form1_0.label_1.Location = new Point(79, 12);
		form1_0.label_1.Name = Class178.smethod_0(19594);
		form1_0.label_1.Size = new Size(171, 30);
		form1_0.label_1.TabIndex = 0;
		form1_0.label_1.Text = Class178.smethod_0(3275);
		form1_0.label_2.Font = new Font(Class178.smethod_0(11956), 9f, FontStyle.Italic, GraphicsUnit.Point, 0);
		form1_0.label_2.Location = new Point(24, 96);
		form1_0.label_2.Name = Class178.smethod_0(19623);
		form1_0.label_2.Size = new Size(294, 24);
		form1_0.label_2.TabIndex = 1;
		form1_0.label_2.Text = Class178.smethod_0(19648);
		form1_0.label_2.TextAlign = ContentAlignment.TopCenter;
		form1_0.label_3.Font = new Font(Class178.smethod_0(11956), 8.75f);
		form1_0.label_3.Location = new Point(44, 120);
		form1_0.label_3.Name = Class178.smethod_0(19717);
		form1_0.label_3.Size = new Size(254, 18);
		form1_0.label_3.TabIndex = 2;
		form1_0.label_3.Text = Class178.smethod_0(19734);
		form1_0.label_3.TextAlign = ContentAlignment.TopCenter;
		form1_0.linkLabel_0.Location = new Point(19, 140);
		form1_0.linkLabel_0.Name = Class178.smethod_0(19787);
		form1_0.linkLabel_0.Size = new Size(305, 21);
		form1_0.linkLabel_0.TabIndex = 4;
		form1_0.linkLabel_0.TabStop = true;
		form1_0.linkLabel_0.Text = Class178.smethod_0(19804);
		form1_0.linkLabel_0.TextAlign = ContentAlignment.MiddleCenter;
		form1_0.linkLabel_0.LinkClicked += new LinkLabelLinkClickedEventHandler(form1_0.method_0);
		form1_0.label_4.Font = new Font(Class178.smethod_0(11956), 8.75f);
		form1_0.label_4.Location = new Point(44, 167);
		form1_0.label_4.Name = Class178.smethod_0(19837);
		form1_0.label_4.Size = new Size(254, 18);
		form1_0.label_4.TabIndex = 5;
		form1_0.label_4.Text = Class178.smethod_0(19858);
		form1_0.label_4.TextAlign = ContentAlignment.TopCenter;
		form1_0.AutoScaleDimensions = new SizeF(96f, 96f);
		form1_0.AutoScaleMode = AutoScaleMode.Dpi;
		form1_0.ClientSize = new Size(342, 192);
		form1_0.Controls.Add(form1_0.label_4);
		form1_0.Controls.Add(form1_0.linkLabel_0);
		form1_0.Controls.Add(form1_0.label_3);
		form1_0.Controls.Add(form1_0.label_2);
		form1_0.Controls.Add(form1_0.panel_0);
		form1_0.Font = new Font(Class178.smethod_0(11956), 8.25f);
		form1_0.FormBorderStyle = FormBorderStyle.FixedDialog;
		form1_0.MaximizeBox = false;
		form1_0.MinimizeBox = false;
		form1_0.Name = Class178.smethod_0(19903);
		form1_0.StartPosition = FormStartPosition.CenterParent;
		form1_0.Text = Class178.smethod_0(19916);
		form1_0.panel_0.ResumeLayout(performLayout: false);
		form1_0.panel_0.PerformLayout();
		((ISupportInitialize)form1_0.pictureBox_0).EndInit();
		form1_0.ResumeLayout(performLayout: false);
	}

	static void smethod_303(long long_0, object object_0, Class53 class53_0)
	{
		if (Class49.bool_0)
		{
			Class52.smethod_30()(ref class53_0.struct18_0, object_0, (IntPtr)long_0);
		}
		else
		{
			Class52.smethod_28()(ref class53_0.struct18_0, object_0, (IntPtr)long_0);
		}
	}

	[DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	static extern uint GetWindowsDirectory(StringBuilder stringBuilder_0, int int_0);

	static byte[] smethod_304()
	{
		return (byte[])smethod_548(smethod_123(), Class178.smethod_0(19949), Class68.cultureInfo_0);
	}

	static void smethod_305(Class63 class63_0, Class63 class63_1, Class53 class53_0)
	{
		smethod_136(class53_0, Enum7.const_565, (Class56)class63_0, (Class56)class63_1);
	}

	[DllImport("kernel32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	static extern bool GetProcessDEPPolicy(IntPtr intptr_0, out uint uint_0, out bool bool_0);

	static void smethod_306()
	{
		Class49.class63_0 = Class51.smethod_1<Class63>(Class178.smethod_0(19962));
		Class49.class63_1 = Class51.smethod_1<Class63>(Class178.smethod_0(19999));
		Class49.class63_2 = Class51.smethod_1<Class63>(Class178.smethod_0(20032));
		Class49.class63_3 = Class51.smethod_1<Class63>(Class178.smethod_0(20065));
		Class49.class63_4 = Class51.smethod_1<Class63>(Class178.smethod_0(20098));
		if (Class49.bool_0)
		{
			Class49.class63_5 = Class51.smethod_1<Class63>(Class178.smethod_0(20131));
			Class49.class63_6 = Class51.smethod_1<Class63>(Class178.smethod_0(20164));
			Class49.class63_7 = Class51.smethod_1<Class63>(Class178.smethod_0(20197));
			Class49.class63_8 = Class51.smethod_1<Class63>(Class178.smethod_0(20230));
			Class49.class63_9 = Class51.smethod_1<Class63>(Class178.smethod_0(20263));
			Class49.class63_10 = Class51.smethod_1<Class63>(Class178.smethod_0(20296));
			Class49.class63_11 = Class51.smethod_1<Class63>(Class178.smethod_0(20329));
			Class49.class63_12 = Class51.smethod_1<Class63>(Class178.smethod_0(20366));
			Class49.class63_13 = Class51.smethod_1<Class63>(Class178.smethod_0(20403));
			Class49.class63_14 = Class51.smethod_1<Class63>(Class178.smethod_0(20440));
			Class49.class63_15 = Class51.smethod_1<Class63>(Class178.smethod_0(20477));
			Class49.class63_16 = Class51.smethod_1<Class63>(Class178.smethod_0(20514));
		}
		Class49.class63_17 = Class51.smethod_1<Class63>(Class178.smethod_0(20551));
		Class49.class63_18 = Class51.smethod_1<Class63>(Class178.smethod_0(20584));
		Class49.class63_19 = Class51.smethod_1<Class63>(Class178.smethod_0(20617));
		Class49.class63_20 = Class51.smethod_1<Class63>(Class178.smethod_0(20650));
		Class49.class63_21 = Class51.smethod_1<Class63>(Class178.smethod_0(20683));
		Class49.class63_22 = Class51.smethod_1<Class63>(Class178.smethod_0(20716));
		Class49.class63_23 = Class51.smethod_1<Class63>(Class178.smethod_0(20749));
		Class49.class63_24 = Class51.smethod_1<Class63>(Class178.smethod_0(20782));
		Class49.class63_25 = Class51.smethod_1<Class63>(Class178.smethod_0(20815));
		Class49.class63_26 = Class51.smethod_1<Class63>(Class178.smethod_0(20848));
		Class49.class63_27 = Class51.smethod_1<Class63>(Class178.smethod_0(20881));
		Class49.class63_28 = Class51.smethod_1<Class63>(Class178.smethod_0(20914));
		if (Class49.bool_0)
		{
			Class49.class63_29 = Class51.smethod_1<Class63>(Class178.smethod_0(20947));
			Class49.class63_30 = Class51.smethod_1<Class63>(Class178.smethod_0(20980));
			Class49.class63_31 = Class51.smethod_1<Class63>(Class178.smethod_0(21013));
			Class49.class63_32 = Class51.smethod_1<Class63>(Class178.smethod_0(21050));
			Class49.class63_33 = Class51.smethod_1<Class63>(Class178.smethod_0(21087));
			Class49.class63_34 = Class51.smethod_1<Class63>(Class178.smethod_0(21124));
			Class49.class63_35 = Class51.smethod_1<Class63>(Class178.smethod_0(21161));
			Class49.class63_36 = Class51.smethod_1<Class63>(Class178.smethod_0(21198));
		}
		Class49.class63_37 = Class51.smethod_1<Class63>(Class178.smethod_0(21235));
		Class49.class63_38 = Class51.smethod_1<Class63>(Class178.smethod_0(21268));
		Class49.class63_39 = Class51.smethod_1<Class63>(Class178.smethod_0(21301));
		Class49.class63_40 = Class51.smethod_1<Class63>(Class178.smethod_0(21334));
		Class49.class63_41 = Class51.smethod_1<Class63>(Class178.smethod_0(21367));
		Class49.class63_42 = Class51.smethod_1<Class63>(Class178.smethod_0(21400));
		Class49.class63_43 = Class51.smethod_1<Class63>(Class178.smethod_0(21433));
		Class49.class63_44 = Class51.smethod_1<Class63>(Class178.smethod_0(21466));
		if (Class49.bool_0)
		{
			Class49.class63_45 = Class51.smethod_1<Class63>(Class178.smethod_0(21499));
			Class49.class63_46 = Class51.smethod_1<Class63>(Class178.smethod_0(21532));
			Class49.class63_47 = Class51.smethod_1<Class63>(Class178.smethod_0(21565));
			Class49.class63_48 = Class51.smethod_1<Class63>(Class178.smethod_0(21602));
			Class49.class63_49 = Class51.smethod_1<Class63>(Class178.smethod_0(21639));
			Class49.class63_50 = Class51.smethod_1<Class63>(Class178.smethod_0(21676));
			Class49.class63_51 = Class51.smethod_1<Class63>(Class178.smethod_0(21713));
			Class49.class63_52 = Class51.smethod_1<Class63>(Class178.smethod_0(21750));
		}
		if (Class49.bool_0)
		{
			Class49.class63_53 = Class51.smethod_1<Class63>(Class178.smethod_0(21787));
			Class49.class63_54 = Class51.smethod_1<Class63>(Class178.smethod_0(21820));
			Class49.class63_55 = Class51.smethod_1<Class63>(Class178.smethod_0(21853));
			Class49.class63_56 = Class51.smethod_1<Class63>(Class178.smethod_0(21886));
			Class49.class63_57 = Class51.smethod_1<Class63>(Class178.smethod_0(21919));
			Class49.class63_58 = Class51.smethod_1<Class63>(Class178.smethod_0(21952));
			Class49.class63_59 = Class51.smethod_1<Class63>(Class178.smethod_0(21985));
			Class49.class63_60 = Class51.smethod_1<Class63>(Class178.smethod_0(22018));
			Class49.class63_61 = Class51.smethod_1<Class63>(Class178.smethod_0(22051));
			Class49.class63_62 = Class51.smethod_1<Class63>(Class178.smethod_0(22084));
			Class49.class63_63 = Class51.smethod_1<Class63>(Class178.smethod_0(22117));
			Class49.class63_64 = Class51.smethod_1<Class63>(Class178.smethod_0(22150));
			Class49.class63_65 = Class51.smethod_1<Class63>(Class178.smethod_0(22183));
			Class49.class63_66 = Class51.smethod_1<Class63>(Class178.smethod_0(22216));
			Class49.class63_67 = Class51.smethod_1<Class63>(Class178.smethod_0(22249));
			Class49.class63_68 = Class51.smethod_1<Class63>(Class178.smethod_0(22282));
		}
		Class49.class63_69 = Class51.smethod_1<Class63>(Class178.smethod_0(22315));
		Class49.class63_70 = Class51.smethod_1<Class63>(Class178.smethod_0(22348));
		Class49.class63_71 = Class51.smethod_1<Class63>(Class178.smethod_0(22381));
		Class49.class63_72 = Class51.smethod_1<Class63>(Class178.smethod_0(22414));
		Class49.class63_73 = Class51.smethod_1<Class63>(Class178.smethod_0(22447));
		Class49.class63_74 = Class51.smethod_1<Class63>(Class178.smethod_0(22480));
		Class49.class63_75 = Class51.smethod_1<Class63>(Class178.smethod_0(22513));
		Class49.class63_76 = Class51.smethod_1<Class63>(Class178.smethod_0(22546));
		Class49.class64_0 = Class51.smethod_1<Class64>(Class178.smethod_0(22579));
		Class49.class64_1 = Class51.smethod_1<Class64>(Class178.smethod_0(22612));
		Class49.class64_2 = Class51.smethod_1<Class64>(Class178.smethod_0(22645));
		Class49.class64_3 = Class51.smethod_1<Class64>(Class178.smethod_0(22678));
		Class49.class64_4 = Class51.smethod_1<Class64>(Class178.smethod_0(22711));
		Class49.class64_5 = Class51.smethod_1<Class64>(Class178.smethod_0(22744));
		Class49.class64_6 = Class51.smethod_1<Class64>(Class178.smethod_0(22777));
		Class49.class64_7 = Class51.smethod_1<Class64>(Class178.smethod_0(22810));
		Class49.class65_0 = Class51.smethod_1<Class65>(Class178.smethod_0(22843));
		Class49.class65_1 = Class51.smethod_1<Class65>(Class178.smethod_0(22880));
		Class49.class65_2 = Class51.smethod_1<Class65>(Class178.smethod_0(22917));
		Class49.class65_3 = Class51.smethod_1<Class65>(Class178.smethod_0(22954));
		Class49.class65_4 = Class51.smethod_1<Class65>(Class178.smethod_0(22991));
		Class49.class65_5 = Class51.smethod_1<Class65>(Class178.smethod_0(23028));
		Class49.class65_6 = Class51.smethod_1<Class65>(Class178.smethod_0(23065));
		Class49.class65_7 = Class51.smethod_1<Class65>(Class178.smethod_0(23102));
		if (Class49.bool_0)
		{
			Class49.class65_8 = Class51.smethod_1<Class65>(Class178.smethod_0(23139));
			Class49.class65_9 = Class51.smethod_1<Class65>(Class178.smethod_0(23176));
			Class49.class65_10 = Class51.smethod_1<Class65>(Class178.smethod_0(23213));
			Class49.class65_11 = Class51.smethod_1<Class65>(Class178.smethod_0(23250));
			Class49.class65_12 = Class51.smethod_1<Class65>(Class178.smethod_0(23287));
			Class49.class65_13 = Class51.smethod_1<Class65>(Class178.smethod_0(23324));
			Class49.class65_14 = Class51.smethod_1<Class65>(Class178.smethod_0(23361));
			Class49.class65_15 = Class51.smethod_1<Class65>(Class178.smethod_0(23398));
		}
	}

	[DllImport("kernel32.dll")]
	static extern bool Wow64SetThreadContext(IntPtr intptr_0, ref Class124.Struct53 struct53_0);

	static Class142 smethod_307(Class154 class154_0, Class5 class5_0)
	{
		Class157 @class = class154_0.method_6().method_3().imethod_49()[14];
		if (@class.method_0() != 0 && @class.method_2() != 0)
		{
			long num = smethod_134(class154_0, @class.method_0());
			if (num == -1L || !class5_0.imethod_0(num))
			{
				return null;
			}
			if (!class5_0.imethod_0(num + @class.method_2()))
			{
				return null;
			}
			smethod_156(class5_0, num);
			Class142 class2 = new Class142(class5_0);
			if (class2.method_0() < 72)
			{
				return null;
			}
			return class2;
		}
		return null;
	}

	static void smethod_308(string string_0, string string_1, IntPtr intptr_0, GClass1 gclass1_0, uint uint_0)
	{
		gclass1_0.method_7(string_0);
		gclass1_0.method_9(string_1);
		gclass1_0.method_3(intptr_0);
		gclass1_0.method_5(uint_0);
	}

	[DllImport("kernel32.dll", SetLastError = true)]
	static extern bool VirtualProtectEx(IntPtr intptr_0, IntPtr intptr_1, UIntPtr uintptr_0, Class124.Enum34 enum34_0, out Class124.Enum34 enum34_1);

	static uint smethod_309(Class166 class166_0)
	{
		return smethod_441((BinaryReader)class166_0.class5_0);
	}

	static void smethod_310(Stream stream_0, Class154 class154_0)
	{
		smethod_76(stream_0, new Class165(class154_0));
	}

	static Class96.Class168 smethod_311(Type type_0)
	{
		int int_ = smethod_240(type_0);
		return new Class96.Class168
		{
			int_0 = int_
		};
	}

	static string smethod_312()
	{
		string string_ = smethod_584(smethod_661(smethod_602()), Class178.smethod_0(102));
		char[] array = smethod_664(smethod_663(smethod_510(smethod_662(), string_)));
		smethod_597((Array)array);
		return smethod_665(array);
	}

	static void smethod_313(Class53 class53_0, Class63 class63_0, Class63 class63_1)
	{
		smethod_136(class53_0, Enum7.const_266, (Class56)class63_0, (Class56)class63_1);
	}

	static bool smethod_314(Class59 class59_0, Class59 class59_1)
	{
		if (class59_0 == null && class59_1 == null)
		{
			return true;
		}
		if (class59_0 == null)
		{
			return false;
		}
		return smethod_575((object)class59_0, (object)class59_1);
	}

	[DllImport("kernel32.dll")]
	static extern uint GetCurrentProcessId();

	static void smethod_315(Class53 class53_0, byte[] byte_0)
	{
		smethod_303((long)byte_0.Length, (object)byte_0, class53_0);
	}

	[DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	static extern int GetWindowText(IntPtr intptr_0, StringBuilder stringBuilder_0, int int_0);

	static IntPtr smethod_316(Class83 class83_0, IntPtr intptr_0, IntPtr intptr_1)
	{
		return smethod_145(intptr_1, intptr_0, class83_0.method_17(), class83_0);
	}

	static short smethod_317(int int_0)
	{
		return (short)((Class179.Class185.byte_0[int_0 & 0xF] << 12) | (Class179.Class185.byte_0[(int_0 >> 4) & 0xF] << 8) | (Class179.Class185.byte_0[(int_0 >> 8) & 0xF] << 4) | Class179.Class185.byte_0[int_0 >> 12]);
	}

	[DllImport("kernel32.dll", SetLastError = true)]
	static extern int ResumeThread(IntPtr intptr_0);

	static IntPtr smethod_318(Class113 class113_0)
	{
		return (IntPtr)class113_0.method_21<uint>(1);
	}

	static void smethod_319(Class59 class59_0, Class47 class47_0, int int_0)
	{
		Class63[] array = new Class63[4]
		{
			Class49.class63_54,
			Class49.class63_55,
			Class49.class63_61,
			Class49.class63_62
		};
		if (int_0 < 4)
		{
			smethod_421(class47_0.class53_0, array[int_0], class59_0);
			return;
		}
		smethod_421(class47_0.class53_0, Class49.class63_53, class59_0);
		smethod_75(class47_0.class53_0, smethod_233(Class49.class63_57, (long)(int_0 * 8)), Class49.class63_53);
	}

	static void smethod_320(GForm0 gform0_0, string string_0, string string_1)
	{
		InjectorScrambleOptions injectorScrambleOptions_ = Class12.class12_0.class14_0.injectorScrambleOptions_0;
		Class131 @class = new Class131();
		@class.method_21(injectorScrambleOptions_.CreateNewEntryPoint);
		@class.method_3(injectorScrambleOptions_.InsertExtraSections);
		@class.method_11(injectorScrambleOptions_.ModifyAssemblyCode);
		@class.method_1(injectorScrambleOptions_.ScrambleHeaderFields);
		@class.method_19(injectorScrambleOptions_.ModifyImportTable);
		@class.method_17(injectorScrambleOptions_.RenameSections);
		@class.method_15(injectorScrambleOptions_.MoveRelocationTable);
		@class.method_5(injectorScrambleOptions_.RemoveDebugData);
		@class.method_9(injectorScrambleOptions_.ShiftSectionData);
		@class.method_13(injectorScrambleOptions_.RemoveUselessData);
		@class.method_7(injectorScrambleOptions_.CreateFakeDebugDirectory);
		@class.method_24(injectorScrambleOptions_.ShiftSectionMemory);
		@class.method_26(injectorScrambleOptions_.StripSectionCharacteristics);
		Class131 class131_ = @class;
		try
		{
			Class154 class2 = smethod_81(Enum39.const_0, string_0);
			try
			{
				GClass4 gClass = new GClass4(class2, class131_);
				try
				{
					smethod_95(gClass);
					smethod_362(string_1, gClass);
				}
				finally
				{
					if (gClass != null)
					{
						smethod_446((IDisposable)gClass);
					}
				}
			}
			finally
			{
				if (class2 != null)
				{
					smethod_446((IDisposable)class2);
				}
			}
		}
		catch (Exception)
		{
			smethod_666(string_0, string_1, bool_0: true);
		}
	}

	static void smethod_321()
	{
		try
		{
			smethod_668(smethod_667(), new ResolveEventHandler(Class171.smethod_409));
		}
		catch
		{
		}
	}

	static bool smethod_322(Class129 class129_0, IntPtr intptr_0)
	{
		Class129.Class130 closure8_0 = new Class129.Class130();
		closure8_0.intptr_0 = intptr_0;
		GClass1 gClass = smethod_42(class129_0.method_0()).FirstOrDefault((GClass1 gclass1_0) => gclass1_0.method_0() == closure8_0.intptr_0);
		if (gClass == null)
		{
			throw smethod_479(Class178.smethod_0(23435));
		}
		return smethod_224(class129_0, gClass);
	}

	static bool smethod_323(Class56 class56_0, Class56 class56_1)
	{
		if (class56_0 == null && class56_1 == null)
		{
			return true;
		}
		if (class56_0 == null)
		{
			return false;
		}
		return smethod_575((object)class56_0, (object)class56_1);
	}

	[DllImport("kernel32.dll")]
	static extern bool Thread32Next(IntPtr intptr_0, ref Class124.Struct43 struct43_0);

	static Class59 smethod_324(Class58 class58_0, long long_0 = 0L)
	{
		return smethod_160(8u, (IntPtr)long_0, class58_0);
	}

	static void smethod_325(GForm2 gform2_0)
	{
		Class14 class14_ = Class12.class12_0.class14_0;
		class14_.Enum4_0 = (Enum4)smethod_669((ListControl)gform2_0.comboBox_0);
		class14_.Color_2 = smethod_670((Control)gform2_0.panel_2);
		class14_.Color_0 = smethod_670((Control)gform2_0.panel_1);
		class14_.Color_1 = smethod_670((Control)gform2_0.panel_0);
		class14_.bool_0 = smethod_628(gform2_0.checkBox_2);
		class14_.bool_2 = smethod_628(gform2_0.checkBox_0);
		class14_.bool_1 = smethod_628(gform2_0.checkBox_1);
		class14_.int_2 = (int)smethod_671(gform2_0.numericUpDown_0);
		class14_.int_1 = (int)smethod_671(gform2_0.numericUpDown_1);
		class14_.bool_3 = smethod_628(gform2_0.checkBox_4);
		class14_.bool_4 = smethod_628(gform2_0.checkBox_3);
		Class12.smethod_1();
	}

	static string smethod_326(Class77 class77_0)
	{
		int windowTextLength = GetWindowTextLength(class77_0.method_0());
		if (windowTextLength == 0)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = smethod_540(windowTextLength + 1);
		if (GetWindowText(class77_0.method_0(), stringBuilder, smethod_541(stringBuilder)) == 0)
		{
			return string.Empty;
		}
		return smethod_538((object)stringBuilder);
	}

	static void smethod_327(Enum12 enum12_0, Class53 class53_0 = 0u, Class58 class58_0)
	{
		smethod_251(class58_0, enum12_0, class53_0, Enum7.const_232);
	}

	[DllImport("Kernel32.dll", SetLastError = true)]
	static extern void ReleaseActCtx(IntPtr intptr_0);

	static void smethod_328(Class165 class165_0)
	{
		smethod_440(class165_0.stream_0, 60L);
		smethod_516(class165_0.binaryWriter_0, class165_0.class154_0.method_4().method_0());
	}

	static void smethod_329(Form5 form5_0)
	{
		ComponentResourceManager componentResourceManager = smethod_564(smethod_449(typeof(Form5).TypeHandle));
		form5_0.dataGridView_0 = smethod_486();
		form5_0.dataGridViewImageColumn_0 = smethod_672();
		form5_0.dataGridViewTextBoxColumn_0 = smethod_487();
		form5_0.button_0 = smethod_483();
		form5_0.button_1 = smethod_483();
		form5_0.button_2 = smethod_483();
		form5_0.button_3 = smethod_483();
		smethod_490((ISupportInitialize)form5_0.dataGridView_0);
		smethod_491((Control)form5_0);
		smethod_673(form5_0.dataGridView_0, bool_0: false);
		smethod_674(form5_0.dataGridView_0, bool_0: false);
		smethod_675(form5_0.dataGridView_0, bool_0: false);
		smethod_676(form5_0.dataGridView_0, bool_0: false);
		smethod_677(form5_0.dataGridView_0, Color.White);
		smethod_678(form5_0.dataGridView_0, DataGridViewCellBorderStyle.None);
		smethod_679(form5_0.dataGridView_0, DataGridViewColumnHeadersHeightSizeMode.AutoSize);
		smethod_680(form5_0.dataGridView_0, bool_0: false);
		smethod_682(smethod_681(form5_0.dataGridView_0), new DataGridViewColumn[2] { form5_0.dataGridViewImageColumn_0, form5_0.dataGridViewTextBoxColumn_0 });
		smethod_683(form5_0.dataGridView_0, DataGridViewEditMode.EditProgrammatically);
		form5_0.dataGridView_0.Location = new Point(11, 13);
		form5_0.dataGridView_0.MultiSelect = false;
		form5_0.dataGridView_0.Name = Class178.smethod_0(23504);
		form5_0.dataGridView_0.ReadOnly = true;
		form5_0.dataGridView_0.RowHeadersVisible = false;
		form5_0.dataGridView_0.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
		form5_0.dataGridView_0.RowTemplate.Resizable = DataGridViewTriState.False;
		form5_0.dataGridView_0.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
		form5_0.dataGridView_0.Size = new Size(248, 204);
		form5_0.dataGridView_0.TabIndex = 0;
		form5_0.dataGridView_0.CellContentDoubleClick += new DataGridViewCellEventHandler(form5_0.method_5);
		form5_0.dataGridViewImageColumn_0.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
		form5_0.dataGridViewImageColumn_0.HeaderText = Class178.smethod_0(394);
		form5_0.dataGridViewImageColumn_0.Name = Class178.smethod_0(23541);
		form5_0.dataGridViewImageColumn_0.ReadOnly = true;
		form5_0.dataGridViewImageColumn_0.Width = 32;
		form5_0.dataGridViewTextBoxColumn_0.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
		form5_0.dataGridViewTextBoxColumn_0.HeaderText = Class178.smethod_0(394);
		form5_0.dataGridViewTextBoxColumn_0.Name = Class178.smethod_0(23566);
		form5_0.dataGridViewTextBoxColumn_0.ReadOnly = true;
		form5_0.button_0.Location = new Point(10, 223);
		form5_0.button_0.Name = Class178.smethod_0(23591);
		form5_0.button_0.Size = new Size(122, 23);
		form5_0.button_0.TabIndex = 1;
		form5_0.button_0.Text = Class178.smethod_0(23616);
		form5_0.button_0.UseVisualStyleBackColor = true;
		form5_0.button_0.Click += new EventHandler(form5_0.method_4);
		form5_0.button_1.Location = new Point(138, 223);
		form5_0.button_1.Name = Class178.smethod_0(23633);
		form5_0.button_1.Size = new Size(122, 23);
		form5_0.button_1.TabIndex = 2;
		form5_0.button_1.Text = Class178.smethod_0(23658);
		form5_0.button_1.UseVisualStyleBackColor = true;
		form5_0.button_1.Click += new EventHandler(form5_0.method_6);
		form5_0.button_2.Location = new Point(10, 252);
		form5_0.button_2.Name = Class178.smethod_0(23675);
		form5_0.button_2.Size = new Size(122, 23);
		form5_0.button_2.TabIndex = 3;
		form5_0.button_2.Text = Class178.smethod_0(23692);
		form5_0.button_2.UseVisualStyleBackColor = true;
		form5_0.button_2.Click += new EventHandler(form5_0.method_3);
		form5_0.button_3.Location = new Point(138, 252);
		form5_0.button_3.Name = Class178.smethod_0(23701);
		form5_0.button_3.Size = new Size(122, 23);
		form5_0.button_3.TabIndex = 4;
		form5_0.button_3.Text = Class178.smethod_0(23718);
		form5_0.button_3.UseVisualStyleBackColor = true;
		form5_0.button_3.Click += new EventHandler(form5_0.method_2);
		form5_0.AutoScaleDimensions = new SizeF(96f, 96f);
		form5_0.AutoScaleMode = AutoScaleMode.Dpi;
		form5_0.ClientSize = new Size(270, 283);
		form5_0.Controls.Add(form5_0.button_3);
		form5_0.Controls.Add(form5_0.button_2);
		form5_0.Controls.Add(form5_0.button_1);
		form5_0.Controls.Add(form5_0.button_0);
		form5_0.Controls.Add(form5_0.dataGridView_0);
		form5_0.Font = new Font(Class178.smethod_0(11956), 8.25f);
		form5_0.FormBorderStyle = FormBorderStyle.FixedToolWindow;
		form5_0.Icon = (Icon)componentResourceManager.GetObject(Class178.smethod_0(13062));
		form5_0.MaximizeBox = false;
		form5_0.MinimizeBox = false;
		form5_0.Name = Class178.smethod_0(23727);
		form5_0.Text = Class178.smethod_0(23616);
		((ISupportInitialize)form5_0.dataGridView_0).EndInit();
		form5_0.ResumeLayout(performLayout: false);
	}

	unsafe static IntPtr smethod_330(IntPtr intptr_0, Class86 class86_0, GClass1 gclass1_0)
	{
		byte[] array = class86_0.method_10<byte>(intptr_0, 512);
		int num = smethod_373(array, Class178.smethod_0(23752), 0);
		if (num == -1)
		{
			num = smethod_412(array, Class178.smethod_0(23761), Class178.smethod_0(23770), 0);
		}
		if (num != -1)
		{
			fixed (byte* ptr = array)
			{
				Struct30 @struct = default(Struct30);
				@struct.uint_1 = 64u;
				@struct.pByte_0 = ptr + num;
				Struct30 struct30_ = @struct;
				byte* ptr2 = ptr + array.Length;
				int num2;
				while (struct30_.pByte_0 < ptr2 && (num2 = smethod_220(ref struct30_)) > 0)
				{
					if (!smethod_604(struct30_.struct26_0.method_0(), Class178.smethod_0(13835)))
					{
						struct30_.pByte_0 += num2;
						continue;
					}
					num = (int)(struct30_.pByte_0 - ptr);
					break;
				}
			}
			if (num != -1)
			{
				int num3 = smethod_605(array, num + 1);
				IntPtr intPtr = intptr_0.smethod_8(num + 5 + num3);
				if ((ulong)(long)intPtr >= (ulong)(long)gclass1_0.method_0() && (ulong)(long)intPtr < (ulong)((long)intPtr + gclass1_0.method_4()))
				{
					array = class86_0.method_10<byte>(intPtr, 48);
					num = smethod_412(array, Class178.smethod_0(23836), Class178.smethod_0(23869), 0);
					if (!Class127.bool_7 && num == -1)
					{
						throw smethod_503(Class178.smethod_0(14044));
					}
					return intPtr;
				}
				throw smethod_503(Class178.smethod_0(13929));
			}
			throw smethod_503(Class178.smethod_0(13844));
		}
		throw smethod_479(Class178.smethod_0(23779));
	}

	[DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	static extern int GetWindowTextLength(IntPtr intptr_0);

	static void smethod_331(Class47 class47_0)
	{
		if (class47_0.bool_0)
		{
			smethod_431(class47_0.class53_0, 0u);
		}
		else
		{
			smethod_264(class47_0.class53_0, 0L);
		}
	}

	[DllImport("ntdll.dll", SetLastError = true)]
	static extern uint NtQuerySystemInformation(Class124.Enum24 enum24_0, IntPtr intptr_0, int int_0, out int int_1);

	static bool smethod_332(GForm0 gform0_0, string string_0, string string_1, string string_2, bool bool_0, string string_3)
	{
		if (bool_0)
		{
			if (smethod_469((IWin32Window)gform0_0, smethod_596(new string[11]
			{
				Class178.smethod_0(13250),
				string_0,
				Class178.smethod_0(13291),
				string_1,
				Class178.smethod_0(23898),
				string_2,
				Class178.smethod_0(24068),
				string_3,
				Class178.smethod_0(24129),
				string_3,
				Class178.smethod_0(24174)
			}), Class178.smethod_0(599), MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) != DialogResult.Yes)
			{
				return false;
			}
		}
		else if (smethod_469((IWin32Window)gform0_0, smethod_596(new string[7]
		{
			Class178.smethod_0(13250),
			string_0,
			Class178.smethod_0(13291),
			string_1,
			Class178.smethod_0(24183),
			string_3,
			Class178.smethod_0(24341)
		}), Class178.smethod_0(599), MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) != DialogResult.Yes)
		{
			return false;
		}
		return true;
	}

	static uint smethod_333(Class62 class62_0)
	{
		return smethod_187((Class56)class62_0).uint_1;
	}

	static void smethod_334(Class20 class20_0, WebResponse webResponse_0)
	{
		if (webResponse_0 is HttpWebResponse httpWebResponse_)
		{
			CookieCollection cookieCollection_ = smethod_684(httpWebResponse_);
			smethod_685(class20_0.method_0(), cookieCollection_);
		}
	}

	static bool smethod_335(string string_0, int int_0, byte[] byte_0 = 0)
	{
		if (int_0 + smethod_476(string_0) > byte_0.Length)
		{
			return false;
		}
		for (int i = 0; i < smethod_476(string_0); i++)
		{
			if (byte_0[int_0 + i] != smethod_517(string_0, i))
			{
				return false;
			}
		}
		return true;
	}

	static void smethod_336()
	{
		smethod_34(Class178.smethod_0(24346));
	}

	static bool smethod_337(Form0 form0_0, string string_0, Enum5 enum5_0, bool bool_0)
	{
		switch (enum5_0)
		{
		default:
		{
			if (!float.TryParse(string_0, out var _))
			{
				return false;
			}
			break;
		}
		case Enum5.BYTE:
		{
			string string_3 = string_0;
			bool flag3 = smethod_138(ref string_3, form0_0, string_3);
			if (!char.TryParse(string_0, out var _) && !byte.TryParse(string_3, flag3 ? NumberStyles.HexNumber : NumberStyles.None, null, out var _) && !sbyte.TryParse(string_3, out var _))
			{
				return false;
			}
			break;
		}
		case Enum5.WORD:
		{
			string string_4 = string_0;
			bool flag4 = smethod_138(ref string_4, form0_0, string_4);
			if (!ushort.TryParse(string_4, flag4 ? NumberStyles.HexNumber : NumberStyles.None, null, out var _) && !short.TryParse(string_4, out var _))
			{
				return false;
			}
			break;
		}
		case Enum5.DWORD:
		{
			string string_2 = string_0;
			bool flag2 = smethod_138(ref string_2, form0_0, string_2);
			if (!uint.TryParse(string_2, flag2 ? NumberStyles.HexNumber : NumberStyles.None, null, out var _) && !int.TryParse(string_2, out var _))
			{
				return false;
			}
			break;
		}
		case Enum5.QWORD:
		{
			string string_ = string_0;
			bool flag = smethod_138(ref string_, form0_0, string_);
			if (!ulong.TryParse(string_, flag ? NumberStyles.HexNumber : NumberStyles.None, null, out var _) && !long.TryParse(string_, out var _))
			{
				return false;
			}
			break;
		}
		case Enum5.LPCSTR:
		case Enum5.LPCWSTR:
			break;
		}
		smethod_498(smethod_494(form0_0.dataGridView_0), new object[3]
		{
			null,
			smethod_538(smethod_687(smethod_686(form0_0.comboBox_2), (int)enum5_0)),
			string_0
		});
		if (bool_0)
		{
			if (form0_0.method_0().list_0 == null)
			{
				form0_0.method_0().list_0 = new List<Class17>();
			}
			form0_0.method_0().list_0.Add(new Class17
			{
				enum5_0 = (Enum5)smethod_669((ListControl)form0_0.comboBox_2),
				string_0 = string_0
			});
		}
		return true;
	}

	unsafe static int smethod_338(byte[] byte_0, string string_0, int int_0 = 0)
	{
		if (int_0 + smethod_476(string_0) > byte_0.Length)
		{
			return -1;
		}
		fixed (byte* ptr2 = byte_0)
		{
			fixed (string text = string_0)
			{
				char* ptr = (char*)(IntPtr)text;
				if (ptr != null)
				{
					ptr = (char*)((byte*)ptr + smethod_475());
				}
				byte* ptr3 = ptr2 + int_0;
				byte* ptr4 = ptr2 + byte_0.Length;
				byte* ptr5 = (byte*)ptr;
				byte* ptr6 = (byte*)(ptr + smethod_476(string_0));
				for (; ptr3 != ptr4; ptr3++)
				{
					byte* ptr7 = ptr3;
					byte* ptr8 = ptr5;
					while (*ptr7 == *ptr8)
					{
						ptr7++;
						ptr8 += 2;
						if (ptr8 != ptr6)
						{
							if (ptr7 == ptr4)
							{
								return -1;
							}
							continue;
						}
						return (int)(ptr3 - ptr2);
					}
				}
			}
			text = null;
		}
		return -1;
	}

	static Class57 smethod_339(short short_0)
	{
		return new Class57((IntPtr)short_0);
	}

	static string smethod_340(string string_0, Exception exception_0, bool bool_0 = true)
	{
		Type type_ = smethod_688(exception_0);
		string string_ = string_0;
		if (bool_0)
		{
			string_ = smethod_509(string_, Class178.smethod_0(24371));
		}
		string_ = smethod_690(string_, smethod_689(type_), Class178.smethod_0(24376), smethod_618(exception_0));
		if (!smethod_576(string_, Class178.smethod_0(952)))
		{
			string_ = smethod_509(string_, Class178.smethod_0(952));
		}
		if (smethod_691(exception_0) != null)
		{
			return smethod_340(smethod_509(string_, Class178.smethod_0(24371)), smethod_691(exception_0), bool_0: false);
		}
		return string_;
	}

	static void smethod_341(IntPtr intptr_0)
	{
		Class169.Struct63[] array = Class169.smethod_0<Class169.Struct64, Class169.Struct63>(intptr_0);
		for (int i = 0; i < array.Length; i++)
		{
			Class169.Struct63 @struct = array[i];
			List<string> list = new List<string>();
			string key = smethod_573(smethod_572(intptr_0.smethod_9(@struct.uint_1), (int)(@struct.uint_2 / 2)));
			Class169.Struct61[] array2 = Class169.smethod_0<Class169.Struct62, Class169.Struct61>(intptr_0.smethod_9(@struct.uint_5));
			for (int j = 0; j < array2.Length; j++)
			{
				Class169.Struct61 struct2 = array2[j];
				string text = smethod_572(intptr_0.smethod_9(struct2.uint_3), (int)(struct2.uint_4 / 2));
				if (!smethod_543(text))
				{
					list.Add(text);
				}
			}
			Class169.dictionary_0.Add(key, list);
		}
	}

	static void smethod_342(Class53 class53_0)
	{
		smethod_31(class53_0, Enum7.const_502);
	}

	[DllImport("ntdll.dll")]
	static extern uint RtlGetVersion(ref Class124.Struct37 struct37_0);

	static bool smethod_343(Class179.Class180 class180_0)
	{
		int num = smethod_14(class180_0.class182_0);
		while (num >= 258)
		{
			switch (class180_0.int_4)
			{
			case 7:
			{
				int num2;
				while (((num2 = smethod_96(class180_0.class183_0, class180_0.class181_0)) & -256) == 0)
				{
					smethod_77(class180_0.class182_0, num2);
					if (--num < 258)
					{
						return true;
					}
				}
				if (num2 >= 257)
				{
					class180_0.int_6 = Class179.Class180.int_0[num2 - 257];
					class180_0.int_5 = Class179.Class180.int_1[num2 - 257];
					goto case 8;
				}
				if (num2 < 0)
				{
					return false;
				}
				class180_0.class183_1 = null;
				class180_0.class183_0 = null;
				class180_0.int_4 = 2;
				return true;
			}
			case 8:
				if (class180_0.int_5 > 0)
				{
					class180_0.int_4 = 8;
					int num4 = smethod_60(class180_0.class181_0, class180_0.int_5);
					if (num4 < 0)
					{
						return false;
					}
					smethod_390(class180_0.class181_0, class180_0.int_5);
					class180_0.int_6 += num4;
				}
				class180_0.int_4 = 9;
				goto case 9;
			case 9:
			{
				int num2 = smethod_96(class180_0.class183_1, class180_0.class181_0);
				if (num2 >= 0)
				{
					class180_0.int_7 = Class179.Class180.int_2[num2];
					class180_0.int_5 = Class179.Class180.int_3[num2];
					goto case 10;
				}
				return false;
			}
			case 10:
				if (class180_0.int_5 > 0)
				{
					class180_0.int_4 = 10;
					int num3 = smethod_60(class180_0.class181_0, class180_0.int_5);
					if (num3 < 0)
					{
						return false;
					}
					smethod_390(class180_0.class181_0, class180_0.int_5);
					class180_0.int_7 += num3;
				}
				smethod_131(class180_0.class182_0, class180_0.int_6, class180_0.int_7);
				num -= class180_0.int_6;
				class180_0.int_4 = 7;
				break;
			}
		}
		return true;
	}

	[DllImport("ntdll.dll")]
	static extern uint NtCreateThreadEx(out IntPtr intptr_0, uint uint_0, IntPtr intptr_1, IntPtr intptr_2, IntPtr intptr_3, IntPtr intptr_4, uint uint_1, uint uint_2, uint uint_3, uint uint_4, IntPtr intptr_5);

	[DllImport("shlwapi.dll", CharSet = CharSet.Unicode)]
	static extern long StrFormatByteSize(long long_0, StringBuilder stringBuilder_0, int int_0);

	static void smethod_344(bool bool_0, Class16 class16_0, bool bool_1 = true, GForm0 gform0_0 = null, string string_0)
	{
		if (!smethod_585(string_0))
		{
			return;
		}
		try
		{
			string_0 = smethod_692(string_0);
			IEnumerator enumerator = smethod_693((IEnumerable)smethod_494(gform0_0.dataGridView_0));
			try
			{
				while (smethod_511(enumerator))
				{
					if (smethod_587(smethod_238((GForm0.Class21)smethod_546((DataGridViewBand)(DataGridViewRow)smethod_694(enumerator))), string_0, StringComparison.OrdinalIgnoreCase))
					{
						return;
					}
				}
			}
			finally
			{
				if (enumerator is IDisposable idisposable_)
				{
					smethod_446(idisposable_);
				}
			}
			FileStream fileStream = smethod_512(string_0, FileMode.Open, FileAccess.Read, FileShare.Read);
			try
			{
				Class154 @class = Class7.smethod_13(fileStream, string_0);
				if (@class != null && (@class.method_6().method_1().method_12() & Enum36.flag_12) != 0)
				{
					try
					{
						smethod_256(@class, gform0_0);
					}
					catch
					{
					}
					int int_ = smethod_498(smethod_494(gform0_0.dataGridView_0), new object[2]
					{
						bool_0,
						smethod_542(string_0)
					});
					GForm0.Class21 class2 = new GForm0.Class21(class16_0);
					smethod_291(class2, string_0);
					GForm0.Class21 class3 = class2;
					smethod_500((DataGridViewBand)smethod_499(smethod_494(gform0_0.dataGridView_0), int_), (object)class3);
					smethod_696(smethod_561(smethod_560(smethod_499(smethod_494(gform0_0.dataGridView_0), int_)), 1), string_0);
					smethod_696(smethod_561(smethod_560(smethod_499(smethod_494(gform0_0.dataGridView_0), int_)), 2), Class178.smethod_0(24381));
					if (class16_0 == null)
					{
						Class12.class12_0.list_0.Add(class3.method_0());
					}
					return;
				}
				throw smethod_695();
			}
			finally
			{
				if (fileStream != null)
				{
					smethod_446((IDisposable)fileStream);
				}
			}
		}
		catch (Exception)
		{
			if (bool_1)
			{
				smethod_469((IWin32Window)gform0_0, smethod_451(Class178.smethod_0(24406), smethod_542(string_0), Class178.smethod_0(24435)), Class178.smethod_0(599), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			}
		}
	}

	static void smethod_345(bool bool_0, GForm0 gform0_0)
	{
		if (!Class12.class12_0.class14_0.bool_1 && !Class12.class12_0.class14_0.bool_0)
		{
			if (bool_0)
			{
				smethod_698(Class178.smethod_0(24464), Class178.smethod_0(599), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
			GClass2 gclass2_ = gform0_0.gclass2_0;
			smethod_375(gform0_0, (GClass2)null);
			smethod_375(gform0_0, gclass2_);
			smethod_699(gform0_0.timer_0);
			smethod_468((Control)gform0_0.button_7, bool_0: true);
			smethod_468((Control)gform0_0.button_5, bool_0: true);
		}
		else
		{
			smethod_697((Form)gform0_0);
		}
	}

	static void smethod_346(Class154 class154_0, string string_0, GForm0 gform0_0)
	{
		if (!smethod_629(string_0, Class178.smethod_0(24517), StringComparison.OrdinalIgnoreCase))
		{
			return;
		}
		string text = smethod_348(class154_0, string_0);
		bool flag = false;
		if (!smethod_543(text))
		{
			FileStream fileStream = smethod_512(text, FileMode.Open, FileAccess.Read, FileShare.Read);
			try
			{
				Class154 @class = Class7.smethod_13(fileStream, text);
				if (@class != null && smethod_19(@class) != smethod_19(class154_0))
				{
					flag = true;
				}
			}
			catch
			{
			}
			finally
			{
				if (fileStream != null)
				{
					smethod_446((IDisposable)fileStream);
				}
			}
			if (!flag)
			{
				return;
			}
		}
		if (smethod_332(gform0_0, class154_0.method_2(), string_0, text, bool_0: false, Class178.smethod_0(24526)))
		{
			Form3 form = new Form3();
			smethod_29(form, Class178.smethod_0(24551), (string)null, Class178.smethod_0(24624));
			smethod_521((Form)form);
		}
	}

	static void smethod_347(Class56 class56_0, Enum7 enum7_0, Class53 class53_0)
	{
		if (Class49.bool_0)
		{
			Class52.smethod_13()(ref class53_0.struct18_0, enum7_0, class56_0);
		}
		else
		{
			Class52.smethod_6()(ref class53_0.struct18_0, enum7_0, class56_0);
		}
	}

	static string smethod_348(Class154 class154_0, string string_0)
	{
		Enum43 @enum = Enum43.flag_2;
		if (Class127.bool_0 && smethod_19(class154_0))
		{
			@enum |= Enum43.flag_4;
		}
		return smethod_432(string_0, class154_0.method_0(), smethod_523(class154_0.method_0()), @enum, 0, Class124.intptr_0);
	}

	static void smethod_349(string[] string_0)
	{
		Class18.bool_0 = true;
		char[] array = smethod_664(string_0[0]);
		smethod_597((Array)array);
		try
		{
			string text = smethod_547(smethod_662(), smethod_700(smethod_665(array)));
			if (smethod_585(text))
			{
				Class12.class12_0 = Class12.smethod_0(text);
			}
		}
		catch
		{
		}
	}

	static Class151 smethod_350(Class154 class154_0, Class5 class5_0)
	{
		Class157 @class = class154_0.method_6().method_3().imethod_49()[0];
		if (@class.method_0() != 0 && @class.method_2() != 0)
		{
			long num = smethod_134(class154_0, @class.method_0());
			if (num != -1L && class5_0.imethod_0(num))
			{
				if (!class5_0.imethod_0(num + @class.method_2()))
				{
					return null;
				}
				smethod_156(class5_0, num);
				return new Class151(class5_0, class154_0, @class);
			}
			return null;
		}
		return null;
	}

	static Class154 smethod_351(byte[] byte_0, Enum39 enum39_0 = Enum39.const_0)
	{
		MemoryStream stream_ = smethod_465();
		smethod_701((Stream)stream_, byte_0, 0, byte_0.Length);
		smethod_440((Stream)stream_, 0L);
		return Class6.smethod_4(stream_, bool_0: true, enum39_0);
	}

	static void smethod_352(GClass3 gclass3_0)
	{
		GClass1 obj = smethod_42(gclass3_0.method_19())[Class178.smethod_0(8549)] ?? throw smethod_524(Class178.smethod_0(12731));
		GClass5 gClass = smethod_211(obj).method_8().FirstOrDefault((GClass5 gclass5_0) => GClass3.Class81.smethod_0(gclass5_0.method_0(), Class178.smethod_0(31201)));
		if (gClass == null)
		{
			throw smethod_479(Class178.smethod_0(24645));
		}
		IntPtr intPtr = obj.method_0().smethod_9(gClass.method_4());
		byte[] byte_ = gclass3_0.method_10<byte>(intPtr, (int)gClass.method_2());
		if (!smethod_419(gclass3_0.method_19()))
		{
			return;
		}
		if (!Class127.bool_10)
		{
			if (!Class127.bool_9)
			{
				if (Class127.bool_6)
				{
					int num = smethod_373(byte_, Class178.smethod_0(24804), 0);
					if (num == -1)
					{
						num = smethod_373(byte_, Class178.smethod_0(24821), 0);
						if (num != -1)
						{
							gclass3_0.method_25(intPtr.smethod_8(num - 11));
							gclass3_0.method_27((IntPtr)smethod_605(byte_, num + 29));
						}
					}
					else
					{
						gclass3_0.method_25(intPtr.smethod_8(num - 11));
						if (!Class127.bool_7)
						{
							gclass3_0.method_27((IntPtr)smethod_605(byte_, num + 35));
						}
						else
						{
							gclass3_0.method_27((IntPtr)smethod_605(byte_, num + 34));
						}
					}
					num = smethod_373(byte_, Class178.smethod_0(24846), 0);
					if (num != -1)
					{
						gclass3_0.method_29(intPtr.smethod_8(num - 18));
					}
				}
				else if (Class127.bool_5)
				{
					int num2 = smethod_373(byte_, Class178.smethod_0(24859), 0);
					if (num2 != -1)
					{
						gclass3_0.method_25(intPtr.smethod_8(num2));
						gclass3_0.method_27((IntPtr)smethod_605(byte_, num2 + 38));
					}
				}
				else if (!Class127.bool_1)
				{
					if (Class127.bool_3 && Class127.bool_0)
					{
						int num3 = smethod_373(byte_, Class178.smethod_0(24947), 0);
						if (num3 != -1)
						{
							gclass3_0.method_25(intPtr.smethod_8(num3));
						}
						num3 = smethod_412(byte_, Class178.smethod_0(24909), Class178.smethod_0(24930), 0);
						if (num3 != -1)
						{
							gclass3_0.method_27((IntPtr)smethod_605(byte_, num3 + 7));
						}
					}
				}
				else
				{
					int num4 = smethod_373(byte_, Class178.smethod_0(24892), 0);
					if (num4 != -1)
					{
						gclass3_0.method_25(intPtr.smethod_8(num4));
					}
					num4 = smethod_412(byte_, Class178.smethod_0(24909), Class178.smethod_0(24930), 0);
					if (num4 != -1)
					{
						gclass3_0.method_27((IntPtr)smethod_605(byte_, num4 + 7));
					}
				}
				return;
			}
			int num5 = smethod_373(byte_, Class178.smethod_0(24745), 0);
			if (num5 != -1)
			{
				gclass3_0.method_25(intPtr.smethod_8(num5 - 11));
				gclass3_0.method_27((IntPtr)smethod_605(byte_, num5 + 76));
			}
			else if ((num5 = smethod_373(byte_, Class178.smethod_0(24770), 0)) != -1)
			{
				int num6 = smethod_373(byte_, Class178.smethod_0(24783), 0);
				if (num6 != -1)
				{
					gclass3_0.method_25(intPtr.smethod_8(num6 - 33));
					gclass3_0.method_27((IntPtr)smethod_605(byte_, num5 - 27));
				}
			}
			num5 = smethod_373(byte_, Class178.smethod_0(24732), 0);
			if (num5 != -1)
			{
				gclass3_0.method_29(intPtr.smethod_8(num5 - 28));
			}
		}
		else
		{
			int num7 = smethod_373(byte_, Class178.smethod_0(24702), 0);
			if (num7 != -1)
			{
				gclass3_0.method_25(intPtr.smethod_8(num7 - 8));
			}
			num7 = smethod_373(byte_, Class178.smethod_0(24719), 0);
			if (num7 != -1)
			{
				gclass3_0.method_27((IntPtr)smethod_605(byte_, num7 - 27));
			}
			num7 = smethod_373(byte_, Class178.smethod_0(24732), 0);
			if (num7 != -1)
			{
				gclass3_0.method_29(intPtr.smethod_8(num7 - 28));
			}
		}
	}

	[DllImport("psapi.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	static extern bool GetModuleInformation(IntPtr intptr_0, IntPtr intptr_1, out Class124.Struct45 struct45_0, int int_0);

	static void smethod_353(Class56 class56_0, object[] object_0, CallingConvention callingConvention_0, Class47 class47_0)
	{
		bool[] array = new bool[object_0.Length];
		if (callingConvention_0 == CallingConvention.ThisCall || callingConvention_0 == CallingConvention.FastCall)
		{
			int num = ((callingConvention_0 != CallingConvention.FastCall) ? 1 : 2);
			int i = 0;
			int num2 = 0;
			for (; i < object_0.Length; i++)
			{
				if (num2 >= num)
				{
					break;
				}
				array[i] = true;
				smethod_180(object_0[i], class47_0, (Class47.Enum6)num2);
				num2++;
			}
		}
		for (int num3 = object_0.Length - 1; num3 >= 0; num3--)
		{
			if (!array[num3])
			{
				smethod_180(object_0[num3], class47_0, Class47.Enum6.const_2);
			}
		}
		Class57 @class = class56_0 as Class57;
		if (smethod_49((Class56)@class, (Class56)null))
		{
			smethod_301(class47_0.class53_0, Class49.class63_37, @class);
			Class53 class53_ = class47_0.class53_0;
			Class63 class63_ = Class49.class63_69;
			smethod_367(class63_, class53_);
		}
		Class63 class2 = class56_0 as Class63;
		if (smethod_386((Class62)null, (Class62)class2))
		{
			smethod_367(class2, class47_0.class53_0);
		}
		if (smethod_323((Class56)@class, (Class56)null) && smethod_133((Class62)null, (Class62)class2))
		{
			throw smethod_479(Class178.smethod_0(24964));
		}
		if (callingConvention_0 == CallingConvention.Cdecl)
		{
			int num4 = 0;
			foreach (object obj in object_0)
			{
				num4 = ((obj is IntPtr || obj is UIntPtr || obj is Class47.Class48) ? (num4 + 4) : (num4 + smethod_702(obj).smethod_7()));
			}
			smethod_358(class47_0.class53_0, Class49.class63_41, smethod_166(num4));
		}
	}

	static void smethod_354()
	{
		try
		{
			if (smethod_704(smethod_703()) == PlatformID.Win32NT)
			{
				GClass6.gclass6_0 = new GClass6();
			}
		}
		catch
		{
		}
	}

	static void smethod_355(Class53 class53_0, Class57 class57_0)
	{
		smethod_347((Class56)class57_0, Enum7.const_502, class53_0);
	}

	unsafe static void smethod_356(long long_0, IntPtr intptr_0, byte byte_0)
	{
		byte* ptr = (byte*)(void*)intptr_0;
		byte* ptr2 = ptr + long_0;
		while (true)
		{
			long num = ptr2 - ptr;
			if (num >= 8L)
			{
				*(long*)ptr = byte_0;
				ptr += 8;
			}
			else if (num < 4L)
			{
				if (num < 2L)
				{
					break;
				}
				*(short*)ptr = byte_0;
				ptr += 2;
			}
			else
			{
				*(int*)ptr = byte_0;
				ptr += 4;
			}
		}
		*ptr = byte_0;
	}

	static int smethod_357(Type type_0)
	{
		if (smethod_631(type_0, smethod_449(typeof(Class96).TypeHandle)))
		{
			if (!Class96.dictionary_0.ContainsKey(type_0))
			{
				if (Class96.dictionary_1.ContainsKey(type_0))
				{
					return Class96.dictionary_1[type_0].Last();
				}
				int count = Class96.dictionary_0.Count;
				int count2 = Class96.dictionary_1.Count;
				smethod_570(smethod_569(type_0));
				if (Class96.dictionary_0.Count == count && Class96.dictionary_1.Count == count2)
				{
					throw smethod_479(smethod_571((object)Class178.smethod_0(13137), (object)type_0, (object)Class178.smethod_0(3656)));
				}
				return smethod_357(type_0);
			}
			return Class96.dictionary_0[type_0].Last();
		}
		throw smethod_479(Class178.smethod_0(25005));
	}

	static void smethod_358(Class53 class53_0, Class63 class63_0, Class57 class57_0)
	{
		smethod_136(class53_0, Enum7.const_1, (Class56)class63_0, (Class56)class57_0);
	}

	static Class59 smethod_359(Class58 class58_0, long long_0 = 0L)
	{
		return smethod_160(2u, (IntPtr)long_0, class58_0);
	}

	static void smethod_360(Class47 class47_0, Class56 class56_0, object[] object_0)
	{
		int num = ((object_0.Length > 4) ? (object_0.Length * 8) : 40);
		Class57 @class = class56_0 as Class57;
		num -= num % 16;
		Class53 class53_ = class47_0.class53_0;
		Class63 class63_ = Class49.class63_57;
		Class57 class57_ = smethod_166(num + 8);
		smethod_189(class63_, class57_, class53_);
		if (!class47_0.method_0())
		{
			for (int i = 0; i < object_0.Length; i++)
			{
				smethod_385(class47_0, object_0[i], i);
			}
		}
		else
		{
			int[] array = smethod_705(0, object_0.Length).ToArray();
			array.smethod_4();
			int[] array2 = array;
			foreach (int num2 in array2)
			{
				smethod_385(class47_0, object_0[num2], num2);
			}
		}
		if (smethod_49((Class56)@class, (Class56)null))
		{
			smethod_301(class47_0.class53_0, Class49.class63_53, @class);
			Class53 class53_2 = class47_0.class53_0;
			Class63 class63_2 = Class49.class63_53;
			smethod_367(class63_2, class53_2);
		}
		Class63 class2 = class56_0 as Class63;
		if (smethod_386((Class62)null, (Class62)class2))
		{
			smethod_367(class2, class47_0.class53_0);
		}
		if (smethod_323((Class56)@class, (Class56)null) && smethod_133((Class62)null, (Class62)class2))
		{
			throw smethod_479(Class178.smethod_0(24964));
		}
		smethod_358(class47_0.class53_0, Class49.class63_57, smethod_166(num + 8));
	}

	static uint smethod_361(Class112 class112_0)
	{
		return class112_0.method_21<uint>(0);
	}

	[DllImport("kernel32.dll", ExactSpelling = true, SetLastError = true)]
	static extern IntPtr VirtualAllocEx(IntPtr intptr_0, IntPtr intptr_1, UIntPtr uintptr_0, Class124.Enum33 enum33_0, Class124.Enum34 enum34_0);

	static void smethod_362(string string_0, GClass4 gclass4_0)
	{
		smethod_294(string_0, gclass4_0.class154_0);
	}

	static void smethod_363(Class89.Class172 class172_0)
	{
		if (class172_0.method_0() != null)
		{
			class172_0.method_0().System.IDisposable.Dispose();
			class172_0.method_1(null);
		}
		if (class172_0.method_10() != Class124.intptr_0)
		{
			ReleaseActCtx(class172_0.method_10());
			class172_0.method_11(Class124.intptr_0);
		}
	}

	static Class118 smethod_364(GClass2 gclass2_0)
	{
		if (!Class127.bool_0 && smethod_419(gclass2_0))
		{
			return null;
		}
		Class118 @class = ((gclass2_0.method_10() != IntPtr.Zero) ? new Class118(gclass2_0, gclass2_0.method_10()) : new Class118(gclass2_0));
		if (smethod_276(@class) && smethod_265((Class117)@class) != IntPtr.Zero)
		{
			return gclass2_0.method_12(@class);
		}
		return null;
	}

	static ushort smethod_365(Class166 class166_0)
	{
		return smethod_464((BinaryReader)class166_0.class5_0);
	}

	static void smethod_366(Class53 class53_0, Class59 class59_0)
	{
		smethod_347((Class56)class59_0, Enum7.const_463, class53_0);
	}

	static void smethod_367(Class63 class63_0, Class53 class53_0)
	{
		smethod_347((Class56)class63_0, Enum7.const_26, class53_0);
	}

	static bool smethod_368(ref Class124.Struct54 struct54_0, IntPtr intptr_0)
	{
		IntPtr intPtr = smethod_13(ref struct54_0);
		bool result = SetThreadContext(intptr_0, intPtr);
		struct54_0 = (Class124.Struct54)smethod_481(intPtr, smethod_449(typeof(Class124.Struct54).TypeHandle));
		smethod_480(intPtr);
		return result;
	}

	static Class57 smethod_369(uint uint_0)
	{
		return new Class57((IntPtr)(int)uint_0, bool_0: true);
	}

	unsafe static bool smethod_370(char* pChar_0, byte* pByte_0, char* pChar_1)
	{
		byte* ptr = (byte*)pChar_1;
		byte* ptr2 = (byte*)pChar_0;
		while (true)
		{
			if (*ptr2 != 0)
			{
				if (*ptr2 == 120 && *pByte_0 != *ptr)
				{
					break;
				}
				ptr2 += 2;
				pByte_0++;
				ptr += 2;
				continue;
			}
			return *ptr2 == 0;
		}
		return false;
	}

	static void smethod_371(GClass4 gclass4_0)
	{
		List<GClass5> list = gclass4_0.class154_0.method_8();
		for (int i = 0; i < list.Count; i++)
		{
			GClass5 gClass = list[i];
			uint uint_ = gClass.method_2();
			uint uint_2 = gclass4_0.class154_0.method_6().method_3().imethod_18();
			gClass.method_3(smethod_199(uint_2, uint_));
			if (i < list.Count - 1 && gClass.method_4() + gClass.method_2() > list[i + 1].method_4())
			{
				gClass.method_3(list[i + 1].method_4() - gClass.method_4());
			}
		}
	}

	static void smethod_372(GClass4 gclass4_0, long long_0, long long_1)
	{
		byte[] byte_ = new byte[long_1];
		smethod_440(gclass4_0.class154_0.method_28(), long_0);
		smethod_520(gclass4_0.binaryWriter_0, byte_);
	}

	static int smethod_373(byte[] byte_0, string string_0, int int_0 = 0)
	{
		if (int_0 + smethod_476(string_0) > byte_0.Length)
		{
			return -1;
		}
		if (byte_0.Length - int_0 >= 20000 && smethod_476(string_0) >= 5)
		{
			int num = smethod_476(string_0);
			byte[] array = new byte[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = (byte)smethod_517(string_0, i);
			}
			return smethod_12(byte_0, array, int_0);
		}
		return smethod_338(byte_0, string_0, int_0);
	}

	static bool smethod_374(GClass2 gclass2_0)
	{
		if (smethod_419(gclass2_0))
		{
			return Class127.bool_0;
		}
		return false;
	}

	static void smethod_375(GForm0 gform0_0, GClass2 gclass2_0)
	{
		if (smethod_706((Control)gform0_0.pictureBox_0) != null)
		{
			Image image_ = smethod_706((Control)gform0_0.pictureBox_0);
			smethod_707((Control)gform0_0.pictureBox_0, (Image)null);
			smethod_708(image_);
		}
		smethod_709((Control)gform0_0.label_1);
		gform0_0.gclass2_0 = gclass2_0;
		if (gclass2_0 != null)
		{
			smethod_711((Control)gform0_0.pictureBox_0, smethod_712());
			Icon icon = smethod_11(gclass2_0.method_4(), Enum18.const_1);
			try
			{
				smethod_707((Control)gform0_0.pictureBox_0, (Image)((icon == null) ? null : smethod_549(icon)));
			}
			finally
			{
				if (icon != null)
				{
					smethod_446((IDisposable)icon);
				}
			}
			string text = Class178.smethod_0(25054);
			try
			{
				FileVersionInfo fileVersionInfo_ = smethod_625(gclass2_0.method_4());
				if (!smethod_543(smethod_713(fileVersionInfo_)))
				{
					text = smethod_713(fileVersionInfo_);
				}
				if (smethod_476(text) > 50)
				{
					text = smethod_509(smethod_577(text, 0, 50), Class178.smethod_0(1864));
				}
			}
			catch
			{
			}
			smethod_539((Control)gform0_0.label_1, smethod_497(Class178.smethod_0(25075), (object)text, (object)gclass2_0.method_0()));
			Class12.class12_0.string_0 = smethod_714((Control)gform0_0.textBox_0);
			Class12.smethod_1();
			if (!Class12.class12_0.class14_0.bool_0)
			{
				smethod_468((Control)gform0_0.button_5, bool_0: true);
			}
		}
		else
		{
			smethod_711((Control)gform0_0.pictureBox_0, smethod_710());
			smethod_468((Control)gform0_0.button_5, bool_0: false);
		}
	}

	static void smethod_376(Class56.Struct12 struct12_0, Class56 class56_0)
	{
		class56_0.method_1(Class56.smethod_0<Class56.Struct12, Class56.Struct6>(struct12_0));
	}

	[DllImport("Kernel32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	static extern bool ActivateActCtx(IntPtr intptr_0, out IntPtr intptr_1);

	static void smethod_377(GClass4 gclass4_0)
	{
		smethod_429(gclass4_0, 2L, 58L);
		gclass4_0.class154_0.method_6().method_1().method_7(gclass4_0.random_0.smethod_0());
		gclass4_0.class154_0.method_6().method_1().method_9(gclass4_0.random_0.smethod_0());
		Class159 @class = gclass4_0.class154_0.method_6().method_1();
		@class.method_13(@class.method_12() | (Enum36.flag_4 | Enum36.flag_6 | Enum36.flag_14));
		gclass4_0.class154_0.method_6().method_3().imethod_2(0);
		gclass4_0.class154_0.method_6().method_3().imethod_4(0);
		gclass4_0.class154_0.method_6().method_3().imethod_23(gclass4_0.random_0.smethod_2());
		gclass4_0.class154_0.method_6().method_3().imethod_25(gclass4_0.random_0.smethod_2());
		gclass4_0.class154_0.method_6().method_3().imethod_6(gclass4_0.random_0.smethod_0());
		gclass4_0.class154_0.method_6().method_3().imethod_8(gclass4_0.random_0.smethod_0());
		gclass4_0.class154_0.method_6().method_3().imethod_10(gclass4_0.random_0.smethod_0());
		gclass4_0.class154_0.method_6().method_3().imethod_14(gclass4_0.random_0.smethod_0());
		gclass4_0.class154_0.method_6().method_3().imethod_16(gclass4_0.random_0.smethod_0());
		gclass4_0.class154_0.method_6().method_3().imethod_46(gclass4_0.random_0.smethod_0());
		gclass4_0.class154_0.method_6().method_1().method_5(gclass4_0.random_0.smethod_0());
		if ((gclass4_0.class154_0.method_6().method_1().method_12() & Enum36.flag_12) == Enum36.flag_12)
		{
			gclass4_0.class154_0.method_6().method_3().imethod_40(gclass4_0.random_0.smethod_0());
			gclass4_0.class154_0.method_6().method_3().imethod_38(gclass4_0.random_0.smethod_0());
			gclass4_0.class154_0.method_6().method_3().imethod_44(gclass4_0.random_0.smethod_0());
			gclass4_0.class154_0.method_6().method_3().imethod_42(gclass4_0.random_0.smethod_0());
		}
		if (smethod_230(gclass4_0))
		{
			if (smethod_19(gclass4_0.class154_0) && gclass4_0.class154_0.method_6().method_1().method_10() == 224)
			{
				gclass4_0.class154_0.method_6().method_3().imethod_48(gclass4_0.random_0.smethod_1(10u, 17u));
			}
			else if (!smethod_19(gclass4_0.class154_0) && gclass4_0.class154_0.method_6().method_1().method_10() == 240)
			{
				gclass4_0.class154_0.method_6().method_3().imethod_48(15u);
			}
		}
		uint[] array = new uint[5];
		smethod_614((Array)array, (RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/);
		uint[] array2 = array;
		for (int i = 0; i < smethod_453(gclass4_0.random_0, 1, array2.Length); i++)
		{
			uint num = array2[smethod_443(gclass4_0.random_0, array2.Length)];
			if (((uint)gclass4_0.class154_0.method_6().method_3().imethod_35() & num) != num)
			{
				Interface2 @interface = gclass4_0.class154_0.method_6().method_3();
				@interface.imethod_36((Enum38)((int)@interface.imethod_35() | (int)num));
			}
			else
			{
				i--;
			}
		}
	}

	static void smethod_378(GForm0 gform0_0)
	{
		gform0_0.icontainer_0 = smethod_715();
		DataGridViewCellStyle dataGridViewCellStyle = smethod_716();
		ComponentResourceManager componentResourceManager = smethod_564(smethod_449(typeof(GForm0).TypeHandle));
		gform0_0.label_0 = smethod_488();
		gform0_0.textBox_0 = smethod_484();
		gform0_0.button_0 = smethod_483();
		gform0_0.pictureBox_0 = smethod_658();
		gform0_0.label_1 = smethod_488();
		gform0_0.timer_0 = smethod_717(gform0_0.icontainer_0);
		gform0_0.panel_0 = smethod_655();
		gform0_0.dataGridView_0 = smethod_486();
		gform0_0.dataGridViewCheckBoxColumn_0 = smethod_718();
		gform0_0.dataGridViewTextBoxColumn_0 = smethod_487();
		gform0_0.dataGridViewButtonColumn_0 = smethod_719();
		gform0_0.button_1 = smethod_483();
		gform0_0.button_2 = smethod_483();
		gform0_0.button_3 = smethod_483();
		gform0_0.button_4 = smethod_483();
		gform0_0.label_2 = smethod_488();
		gform0_0.button_5 = smethod_483();
		gform0_0.button_6 = smethod_483();
		gform0_0.button_7 = smethod_483();
		smethod_490((ISupportInitialize)gform0_0.pictureBox_0);
		smethod_489((Control)gform0_0.panel_0);
		smethod_490((ISupportInitialize)gform0_0.dataGridView_0);
		smethod_491((Control)gform0_0);
		smethod_566((Control)gform0_0.label_0, bool_0: true);
		smethod_634((Control)gform0_0.label_0, Color.Transparent);
		gform0_0.label_0.Location = new Point(50, 10);
		gform0_0.label_0.Name = Class178.smethod_0(25116);
		gform0_0.label_0.Size = new Size(80, 13);
		gform0_0.label_0.TabIndex = 0;
		gform0_0.label_0.Text = Class178.smethod_0(25141);
		gform0_0.textBox_0.Location = new Point(53, 26);
		gform0_0.textBox_0.Name = Class178.smethod_0(25162);
		gform0_0.textBox_0.Size = new Size(223, 22);
		gform0_0.textBox_0.TabIndex = 1;
		gform0_0.textBox_0.TextChanged += new EventHandler(gform0_0.method_1);
		gform0_0.button_0.BackColor = Color.Transparent;
		gform0_0.button_0.Location = new Point(281, 25);
		gform0_0.button_0.Name = Class178.smethod_0(25187);
		gform0_0.button_0.Size = new Size(71, 24);
		gform0_0.button_0.TabIndex = 2;
		gform0_0.button_0.Text = Class178.smethod_0(23692);
		gform0_0.button_0.UseVisualStyleBackColor = false;
		gform0_0.button_0.Click += new EventHandler(gform0_0.method_0);
		gform0_0.pictureBox_0.BackColor = Color.Transparent;
		gform0_0.pictureBox_0.BackgroundImageLayout = ImageLayout.Zoom;
		gform0_0.pictureBox_0.Location = new Point(11, 16);
		gform0_0.pictureBox_0.Name = Class178.smethod_0(25216);
		gform0_0.pictureBox_0.Size = new Size(32, 32);
		gform0_0.pictureBox_0.TabIndex = 3;
		gform0_0.pictureBox_0.TabStop = false;
		gform0_0.pictureBox_0.Click += new EventHandler(gform0_0.method_9);
		gform0_0.label_1.BackColor = Color.Transparent;
		gform0_0.label_1.Font = new Font(Class178.smethod_0(11956), 8.25f, FontStyle.Italic, GraphicsUnit.Point, 0);
		gform0_0.label_1.Location = new Point(50, 51);
		gform0_0.label_1.Name = Class178.smethod_0(25245);
		gform0_0.label_1.Size = new Size(300, 30);
		gform0_0.label_1.TabIndex = 4;
		gform0_0.timer_0.Interval = 250;
		gform0_0.timer_0.Tick += new EventHandler(gform0_0.method_2);
		gform0_0.panel_0.BackColor = Color.Transparent;
		gform0_0.panel_0.BorderStyle = BorderStyle.FixedSingle;
		gform0_0.panel_0.Controls.Add(gform0_0.dataGridView_0);
		gform0_0.panel_0.Controls.Add(gform0_0.button_1);
		gform0_0.panel_0.Controls.Add(gform0_0.button_2);
		gform0_0.panel_0.Controls.Add(gform0_0.button_3);
		gform0_0.panel_0.Controls.Add(gform0_0.button_4);
		gform0_0.panel_0.Location = new Point(11, 90);
		gform0_0.panel_0.Name = Class178.smethod_0(25278);
		gform0_0.panel_0.Size = new Size(340, 125);
		gform0_0.panel_0.TabIndex = 5;
		gform0_0.dataGridView_0.AllowUserToAddRows = false;
		gform0_0.dataGridView_0.AllowUserToResizeColumns = false;
		gform0_0.dataGridView_0.AllowUserToResizeRows = false;
		gform0_0.dataGridView_0.BackgroundColor = Color.White;
		gform0_0.dataGridView_0.CellBorderStyle = DataGridViewCellBorderStyle.None;
		gform0_0.dataGridView_0.ColumnHeadersHeight = 22;
		gform0_0.dataGridView_0.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
		gform0_0.dataGridView_0.Columns.AddRange(gform0_0.dataGridViewCheckBoxColumn_0, gform0_0.dataGridViewTextBoxColumn_0, gform0_0.dataGridViewButtonColumn_0);
		gform0_0.dataGridView_0.EditMode = DataGridViewEditMode.EditProgrammatically;
		gform0_0.dataGridView_0.Location = new Point(119, 9);
		gform0_0.dataGridView_0.MultiSelect = false;
		gform0_0.dataGridView_0.Name = Class178.smethod_0(25291);
		gform0_0.dataGridView_0.RowHeadersVisible = false;
		gform0_0.dataGridView_0.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
		gform0_0.dataGridView_0.Size = new Size(211, 106);
		gform0_0.dataGridView_0.TabIndex = 4;
		gform0_0.dataGridView_0.CellMouseUp += new DataGridViewCellMouseEventHandler(gform0_0.method_8);
		gform0_0.dataGridViewCheckBoxColumn_0.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
		gform0_0.dataGridViewCheckBoxColumn_0.HeaderText = Class178.smethod_0(394);
		gform0_0.dataGridViewCheckBoxColumn_0.Name = Class178.smethod_0(25316);
		gform0_0.dataGridViewCheckBoxColumn_0.Resizable = DataGridViewTriState.False;
		gform0_0.dataGridViewCheckBoxColumn_0.Width = 25;
		gform0_0.dataGridViewTextBoxColumn_0.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
		gform0_0.dataGridViewTextBoxColumn_0.HeaderText = Class178.smethod_0(25333);
		gform0_0.dataGridViewTextBoxColumn_0.Name = Class178.smethod_0(25346);
		gform0_0.dataGridViewTextBoxColumn_0.ReadOnly = true;
		gform0_0.dataGridViewTextBoxColumn_0.Resizable = DataGridViewTriState.True;
		dataGridViewCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle.NullValue = Class178.smethod_0(1864);
		gform0_0.dataGridViewButtonColumn_0.DefaultCellStyle = dataGridViewCellStyle;
		gform0_0.dataGridViewButtonColumn_0.HeaderText = Class178.smethod_0(394);
		gform0_0.dataGridViewButtonColumn_0.Name = Class178.smethod_0(25367);
		gform0_0.dataGridViewButtonColumn_0.Text = Class178.smethod_0(394);
		gform0_0.dataGridViewButtonColumn_0.Width = 20;
		gform0_0.button_1.Location = new Point(11, 93);
		gform0_0.button_1.Name = Class178.smethod_0(25388);
		gform0_0.button_1.Size = new Size(98, 22);
		gform0_0.button_1.TabIndex = 3;
		gform0_0.button_1.Text = Class178.smethod_0(25405);
		gform0_0.button_1.UseVisualStyleBackColor = true;
		gform0_0.button_1.Click += new EventHandler(gform0_0.method_4);
		gform0_0.button_2.Location = new Point(11, 65);
		gform0_0.button_2.Name = Class178.smethod_0(25414);
		gform0_0.button_2.Size = new Size(98, 22);
		gform0_0.button_2.TabIndex = 2;
		gform0_0.button_2.Text = Class178.smethod_0(25431);
		gform0_0.button_2.UseVisualStyleBackColor = true;
		gform0_0.button_2.Click += new EventHandler(gform0_0.method_5);
		gform0_0.button_3.Location = new Point(11, 37);
		gform0_0.button_3.Name = Class178.smethod_0(25440);
		gform0_0.button_3.Size = new Size(98, 22);
		gform0_0.button_3.TabIndex = 1;
		gform0_0.button_3.Text = Class178.smethod_0(25457);
		gform0_0.button_3.UseVisualStyleBackColor = true;
		gform0_0.button_3.Click += new EventHandler(gform0_0.method_6);
		gform0_0.button_4.Location = new Point(11, 9);
		gform0_0.button_4.Name = Class178.smethod_0(25478);
		gform0_0.button_4.Size = new Size(98, 22);
		gform0_0.button_4.TabIndex = 0;
		gform0_0.button_4.Text = Class178.smethod_0(25495);
		gform0_0.button_4.UseVisualStyleBackColor = true;
		gform0_0.button_4.Click += new EventHandler(gform0_0.method_7);
		gform0_0.label_2.AutoSize = true;
		gform0_0.label_2.BackColor = Color.Transparent;
		gform0_0.label_2.Location = new Point(20, 82);
		gform0_0.label_2.Name = Class178.smethod_0(25508);
		gform0_0.label_2.Size = new Size(55, 13);
		gform0_0.label_2.TabIndex = 6;
		gform0_0.label_2.Text = Class178.smethod_0(25529);
		gform0_0.button_5.Enabled = false;
		gform0_0.button_5.Location = new Point(252, 221);
		gform0_0.button_5.Name = Class178.smethod_0(25546);
		gform0_0.button_5.Size = new Size(98, 22);
		gform0_0.button_5.TabIndex = 7;
		gform0_0.button_5.Text = Class178.smethod_0(25563);
		gform0_0.button_5.UseVisualStyleBackColor = true;
		gform0_0.button_5.Click += new EventHandler(gform0_0.method_13);
		gform0_0.button_6.Location = new Point(11, 221);
		gform0_0.button_6.Name = Class178.smethod_0(25572);
		gform0_0.button_6.Size = new Size(98, 22);
		gform0_0.button_6.TabIndex = 8;
		gform0_0.button_6.Text = Class178.smethod_0(25589);
		gform0_0.button_6.UseVisualStyleBackColor = true;
		gform0_0.button_6.Click += new EventHandler(gform0_0.method_11);
		gform0_0.button_7.Location = new Point(131, 221);
		gform0_0.button_7.Name = Class178.smethod_0(25598);
		gform0_0.button_7.Size = new Size(98, 22);
		gform0_0.button_7.TabIndex = 9;
		gform0_0.button_7.Text = Class178.smethod_0(19435);
		gform0_0.button_7.UseVisualStyleBackColor = true;
		gform0_0.button_7.Click += new EventHandler(gform0_0.method_12);
		gform0_0.AutoScaleDimensions = new SizeF(96f, 96f);
		gform0_0.AutoScaleMode = AutoScaleMode.Dpi;
		gform0_0.ClientSize = new Size(364, 252);
		gform0_0.Controls.Add(gform0_0.button_7);
		gform0_0.Controls.Add(gform0_0.button_6);
		gform0_0.Controls.Add(gform0_0.button_5);
		gform0_0.Controls.Add(gform0_0.label_2);
		gform0_0.Controls.Add(gform0_0.panel_0);
		gform0_0.Controls.Add(gform0_0.label_1);
		gform0_0.Controls.Add(gform0_0.pictureBox_0);
		gform0_0.Controls.Add(gform0_0.button_0);
		gform0_0.Controls.Add(gform0_0.textBox_0);
		gform0_0.Controls.Add(gform0_0.label_0);
		gform0_0.Font = new Font(Class178.smethod_0(11956), 8.25f);
		gform0_0.FormBorderStyle = FormBorderStyle.FixedSingle;
		gform0_0.Icon = (Icon)componentResourceManager.GetObject(Class178.smethod_0(13062));
		gform0_0.MaximizeBox = false;
		gform0_0.Name = Class178.smethod_0(25619);
		gform0_0.Text = Class178.smethod_0(25632);
		gform0_0.Load += new EventHandler(gform0_0.method_14);
		gform0_0.Paint += new PaintEventHandler(gform0_0.method_3);
		gform0_0.MouseUp += new MouseEventHandler(gform0_0.method_15);
		gform0_0.Resize += new EventHandler(gform0_0.method_10);
		((ISupportInitialize)gform0_0.pictureBox_0).EndInit();
		gform0_0.panel_0.ResumeLayout(performLayout: false);
		((ISupportInitialize)gform0_0.dataGridView_0).EndInit();
		gform0_0.ResumeLayout(performLayout: false);
		gform0_0.PerformLayout();
	}

	static Class57 smethod_379(ushort ushort_0)
	{
		return new Class57((IntPtr)ushort_0);
	}

	static int smethod_380(Class93 class93_0, GClass1 gclass1_0)
	{
		if (gclass1_0.method_10())
		{
			return smethod_128(class93_0, (Class117)smethod_250(class93_0.method_19()), gclass1_0.method_0());
		}
		return smethod_128(class93_0, (Class117)smethod_364(class93_0.method_19()), gclass1_0.method_0());
	}

	[DllImport("kernel32.dll")]
	static extern int GetThreadPriority(IntPtr intptr_0);

	static Class56.Struct10 smethod_381(Class56 class56_0)
	{
		return Class56.smethod_0<Class56.Struct6, Class56.Struct10>(class56_0.method_0());
	}

	static bool smethod_382(Class137 class137_0)
	{
		return class137_0.method_0() != null;
	}

	static void smethod_383(Class82 class82_0)
	{
		if (class82_0.method_6() != null)
		{
			class82_0.method_6().imethod_6(class82_0.method_2());
		}
		else if (class82_0.method_2() != IntPtr.Zero)
		{
			CloseHandle(class82_0.method_2());
			class82_0.method_3(IntPtr.Zero);
		}
	}

	static Class166 smethod_384(Class154 class154_0, Class5 class5_0)
	{
		Class157 @class = class154_0.method_6().method_3().imethod_49()[2];
		if (@class.method_0() != 0 && @class.method_2() != 0)
		{
			long num = smethod_134(class154_0, @class.method_0());
			if (num != -1L && class5_0.imethod_0(num))
			{
				if (!class5_0.imethod_0(num))
				{
					return null;
				}
				return new Class166(class5_0, num, @class.method_2());
			}
			return null;
		}
		return null;
	}

	static void smethod_385(Class47 class47_0, object object_0, int int_0)
	{
		if (object_0 is Class47.Class48 @class)
		{
			smethod_231(int_0, @class.method_0(), class47_0);
			return;
		}
		Class57 class2 = object_0.smethod_0();
		if (smethod_49((Class56)class2, (Class56)null))
		{
			smethod_120(class47_0, class2, int_0, object_0 is float || object_0 is double);
			return;
		}
		Class63 class3 = object_0 as Class63;
		if (smethod_386((Class62)null, (Class62)class3))
		{
			smethod_197(int_0, class47_0, class3);
			return;
		}
		Class59 class59_ = object_0 as Class59;
		if (!smethod_273(class59_, (Class59)null))
		{
			throw smethod_479(Class178.smethod_0(13555));
		}
		smethod_319(class59_, class47_0, int_0);
	}

	static bool smethod_386(Class62 class62_0, Class62 class62_1)
	{
		return !smethod_133(class62_0, class62_1);
	}

	static bool smethod_387(ref Class124.Struct54 struct54_0, IntPtr intptr_0)
	{
		IntPtr intPtr = smethod_13(ref struct54_0);
		bool threadContext_ = GetThreadContext_1(intptr_0, intPtr);
		struct54_0 = (Class124.Struct54)smethod_481(intPtr, smethod_449(typeof(Class124.Struct54).TypeHandle));
		smethod_480(intPtr);
		return threadContext_;
	}

	static byte[] smethod_388(byte[] byte_0)
	{
		Assembly assembly = smethod_720();
		Assembly assembly2 = smethod_602();
		if ((object)assembly != assembly2 && !smethod_206(assembly, assembly2))
		{
			return null;
		}
		Class179.Stream1 stream = new Class179.Stream1(byte_0);
		byte[] array = new byte[0];
		int num = smethod_44(stream);
		if (num == 67324752)
		{
			short num2 = (short)smethod_430(stream);
			int num3 = smethod_430(stream);
			int num4 = smethod_430(stream);
			if (num != 67324752 || num2 != 20 || num3 != 0 || num4 != 8)
			{
				throw smethod_721("Wrong Header Signature");
			}
			smethod_44(stream);
			smethod_44(stream);
			smethod_44(stream);
			int num5 = smethod_44(stream);
			int num6 = smethod_430(stream);
			int num7 = smethod_430(stream);
			if (num6 > 0)
			{
				byte[] byte_ = new byte[num6];
				smethod_722((Stream)stream, byte_, 0, num6);
			}
			if (num7 > 0)
			{
				byte[] byte_2 = new byte[num7];
				smethod_722((Stream)stream, byte_2, 0, num7);
			}
			byte[] array2 = new byte[smethod_447((Stream)stream) - smethod_442((Stream)stream)];
			smethod_722((Stream)stream, array2, 0, array2.Length);
			Class179.Class180 class180_ = new Class179.Class180(array2);
			array = new byte[num5];
			smethod_129(array, 0, array.Length, class180_);
		}
		else
		{
			int num8 = num >> 24;
			num -= num8 << 24;
			if (num != 8223355)
			{
				throw smethod_721("Unknown Header");
			}
			if (num8 == 1)
			{
				int num9 = smethod_44(stream);
				array = new byte[num9];
				int num11;
				for (int i = 0; i < num9; i += num11)
				{
					int num10 = smethod_44(stream);
					num11 = smethod_44(stream);
					byte[] array3 = new byte[num10];
					smethod_722((Stream)stream, array3, 0, array3.Length);
					Class179.Class180 class180_2 = new Class179.Class180(array3);
					smethod_129(array, i, num11, class180_2);
				}
			}
			if (num8 == 2)
			{
				byte[] array4 = new byte[8];
				smethod_614((Array)array4, (RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/);
				byte[] byte_3 = array4;
				byte[] array5 = new byte[8];
				smethod_614((Array)array5, (RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/);
				byte[] byte_4 = array5;
				ICryptoTransform cryptoTransform = smethod_196(bool_0: true, byte_4, byte_3);
				try
				{
					byte[] byte_5 = smethod_723(cryptoTransform, byte_0, 4, byte_0.Length - 4);
					array = smethod_388(byte_5);
				}
				finally
				{
					if (cryptoTransform != null)
					{
						smethod_446((IDisposable)cryptoTransform);
					}
				}
			}
			if (num8 == 3)
			{
				byte[] array6 = new byte[16];
				smethod_614((Array)array6, (RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/);
				byte[] byte_6 = array6;
				byte[] array7 = new byte[16];
				smethod_614((Array)array7, (RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/);
				byte[] byte_7 = array7;
				ICryptoTransform cryptoTransform2 = smethod_427(bool_0: true, byte_6, byte_7);
				try
				{
					byte[] byte_8 = smethod_723(cryptoTransform2, byte_0, 4, byte_0.Length - 4);
					array = smethod_388(byte_8);
				}
				finally
				{
					if (cryptoTransform2 != null)
					{
						smethod_446((IDisposable)cryptoTransform2);
					}
				}
			}
		}
		smethod_724((Stream)stream);
		return array;
	}

	static Class59 smethod_389(long long_0, Class63 class63_0 = 0L)
	{
		return smethod_425((IntPtr)long_0, 4u, class63_0);
	}

	[DllImport("ntdll.dll")]
	static extern int RtlNtStatusToDosError(uint uint_0);

	static void smethod_390(Class179.Class181 class181_0, int int_0)
	{
		class181_0.uint_0 >>= int_0;
		class181_0.int_2 -= int_0;
	}

	static IntPtr smethod_391(Class53 class53_0)
	{
		if (!Class49.bool_0)
		{
			return Class52.smethod_18()(ref class53_0.struct18_0);
		}
		return Class52.smethod_20()(ref class53_0.struct18_0);
	}

	static bool smethod_392(Class5 class5_0, uint uint_0, out Class163 class163_0)
	{
		class163_0 = null;
		if (uint_0 >= 112)
		{
			long num = smethod_442(smethod_463((BinaryReader)class5_0));
			Class163 @class = new Class163();
			@class.vmethod_0(smethod_464((BinaryReader)class5_0));
			@class.imethod_2(smethod_445((BinaryReader)class5_0));
			@class.imethod_4(smethod_445((BinaryReader)class5_0));
			@class.imethod_6(smethod_441((BinaryReader)class5_0));
			@class.imethod_8(smethod_441((BinaryReader)class5_0));
			@class.imethod_10(smethod_441((BinaryReader)class5_0));
			@class.imethod_12(smethod_441((BinaryReader)class5_0));
			@class.imethod_14(smethod_441((BinaryReader)class5_0));
			@class.vmethod_1(smethod_591((BinaryReader)class5_0));
			@class.vmethod_2(smethod_441((BinaryReader)class5_0));
			@class.vmethod_3(smethod_441((BinaryReader)class5_0));
			@class.vmethod_4(smethod_464((BinaryReader)class5_0));
			@class.vmethod_5(smethod_464((BinaryReader)class5_0));
			@class.imethod_23(smethod_464((BinaryReader)class5_0));
			@class.imethod_25(smethod_464((BinaryReader)class5_0));
			@class.vmethod_6(smethod_464((BinaryReader)class5_0));
			@class.vmethod_7(smethod_464((BinaryReader)class5_0));
			@class.vmethod_8(smethod_441((BinaryReader)class5_0));
			@class.imethod_30(smethod_441((BinaryReader)class5_0));
			@class.vmethod_9(smethod_441((BinaryReader)class5_0));
			@class.imethod_33(smethod_441((BinaryReader)class5_0));
			@class.vmethod_10((Enum42)smethod_464((BinaryReader)class5_0));
			@class.imethod_36((Enum38)smethod_464((BinaryReader)class5_0));
			@class.imethod_38(smethod_591((BinaryReader)class5_0));
			@class.imethod_40(smethod_591((BinaryReader)class5_0));
			@class.imethod_42(smethod_591((BinaryReader)class5_0));
			@class.imethod_44(smethod_591((BinaryReader)class5_0));
			@class.imethod_46(smethod_441((BinaryReader)class5_0));
			@class.imethod_48(smethod_441((BinaryReader)class5_0));
			class163_0 = @class;
			for (int i = 0; i < class163_0.imethod_49().Length; i++)
			{
				if ((uint)((int)(smethod_442(smethod_463((BinaryReader)class5_0)) - num) + 8) <= uint_0)
				{
					class163_0.imethod_49()[i] = new Class157(class5_0);
				}
				else
				{
					class163_0.imethod_49()[i] = new Class157();
				}
			}
			smethod_440(smethod_463((BinaryReader)class5_0), num + uint_0);
			return true;
		}
		return false;
	}

	[DllImport("kernel32.dll", EntryPoint = "GetThreadContext")]
	static extern bool GetThreadContext_1(IntPtr intptr_0, IntPtr intptr_1);

	static void smethod_393(IntPtr intptr_0, Class109 class109_0)
	{
		class109_0.method_18(intptr_0);
	}

	static int smethod_394(Class179.Class181 class181_0)
	{
		return class181_0.int_1 - class181_0.int_0 + (class181_0.int_2 >> 3);
	}

	static Enum14 smethod_395(Class76 class76_0)
	{
		return (Enum14)class76_0.struct39_0.uint_3;
	}

	[DllImport("kernel32.dll", EntryPoint = "WriteProcessMemory", SetLastError = true)]
	static extern unsafe bool WriteProcessMemory_1(IntPtr intptr_0, IntPtr intptr_1, byte* pByte_0, UIntPtr uintptr_0, UIntPtr* pUintPtr_0);

	[DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	static extern IntPtr SendMessageTimeout(IntPtr intptr_0, uint uint_0, UIntPtr uintptr_0, IntPtr intptr_1, Class124.Enum20 enum20_0, uint uint_1, out IntPtr intptr_2);

	static Class56.Struct13 smethod_396(Class56 class56_0)
	{
		return Class56.smethod_0<Class56.Struct6, Class56.Struct13>(class56_0.method_0());
	}

	static string smethod_397(Class5 class5_0)
	{
		StringBuilder stringBuilder = smethod_599();
		try
		{
			bool flag = true;
			while (flag)
			{
				byte[] array = smethod_448((BinaryReader)class5_0, 16);
				for (int i = 0; i < 16; i++)
				{
					byte b = array[i];
					if (b != 0)
					{
						smethod_534(stringBuilder, (char)b);
						continue;
					}
					Stream stream_ = smethod_463((BinaryReader)class5_0);
					smethod_440(stream_, smethod_442(stream_) - (15 - i));
					flag = false;
					break;
				}
			}
			return smethod_538((object)stringBuilder);
		}
		catch
		{
			return smethod_538((object)stringBuilder);
		}
	}

	static void smethod_398(string string_0, GForm0 gform0_0, string string_1, string string_2, string string_3)
	{
		switch (smethod_469((IWin32Window)gform0_0, smethod_596(new string[5]
		{
			Class178.smethod_0(13250),
			string_0,
			Class178.smethod_0(13291),
			string_3,
			Class178.smethod_0(25673)
		}), Class178.smethod_0(599), MessageBoxButtons.YesNoCancel, MessageBoxIcon.Exclamation))
		{
		case DialogResult.Yes:
			if (smethod_267())
			{
				Form3 form = new Form3();
				smethod_50(form, string_2, string_1);
				smethod_521((Form)form);
			}
			else
			{
				smethod_469((IWin32Window)gform0_0, Class178.smethod_0(26027), Class178.smethod_0(599), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			}
			break;
		case DialogResult.No:
			smethod_469((IWin32Window)gform0_0, smethod_451(Class178.smethod_0(26205), string_1, Class178.smethod_0(26318)), Class178.smethod_0(599), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			smethod_630(string_2);
			break;
		}
	}

	static void smethod_399(Form4 form4_0)
	{
		form4_0.icontainer_0 = smethod_715();
		ComponentResourceManager componentResourceManager = smethod_564(smethod_449(typeof(Form4).TypeHandle));
		form4_0.button_1 = smethod_483();
		form4_0.button_0 = smethod_483();
		form4_0.dataGridView_0 = smethod_486();
		form4_0.dataGridViewTextBoxColumn_0 = smethod_487();
		form4_0.dataGridViewTextBoxColumn_1 = smethod_487();
		form4_0.dataGridViewTextBoxColumn_2 = smethod_487();
		form4_0.groupBox_0 = smethod_482();
		form4_0.label_0 = smethod_488();
		form4_0.pictureBox_0 = smethod_658();
		form4_0.timer_0 = smethod_717(form4_0.icontainer_0);
		form4_0.button_2 = smethod_483();
		form4_0.tabControl_0 = smethod_725();
		form4_0.tabPage_0 = smethod_726();
		form4_0.tabPage_1 = smethod_726();
		form4_0.dataGridView_1 = smethod_486();
		form4_0.dataGridViewTextBoxColumn_3 = smethod_487();
		form4_0.dataGridViewTextBoxColumn_4 = smethod_487();
		form4_0.dataGridViewTextBoxColumn_5 = smethod_487();
		form4_0.button_3 = smethod_483();
		form4_0.button_4 = smethod_483();
		smethod_490((ISupportInitialize)form4_0.dataGridView_0);
		smethod_489((Control)form4_0.groupBox_0);
		smethod_490((ISupportInitialize)form4_0.pictureBox_0);
		smethod_489((Control)form4_0.tabControl_0);
		smethod_489((Control)form4_0.tabPage_0);
		smethod_489((Control)form4_0.tabPage_1);
		smethod_490((ISupportInitialize)form4_0.dataGridView_1);
		smethod_491((Control)form4_0);
		smethod_727((Control)form4_0.button_1, AnchorStyles.Bottom | AnchorStyles.Right);
		smethod_468((Control)form4_0.button_1, bool_0: false);
		form4_0.button_1.Location = new Point(279, 215);
		form4_0.button_1.Name = Class178.smethod_0(26363);
		form4_0.button_1.Size = new Size(97, 22);
		form4_0.button_1.TabIndex = 14;
		form4_0.button_1.Text = Class178.smethod_0(26380);
		form4_0.button_1.UseVisualStyleBackColor = true;
		form4_0.button_1.Click += new EventHandler(form4_0.method_9);
		form4_0.button_0.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
		form4_0.button_0.Location = new Point(199, 442);
		form4_0.button_0.Name = Class178.smethod_0(26401);
		form4_0.button_0.Size = new Size(97, 22);
		form4_0.button_0.TabIndex = 13;
		form4_0.button_0.Text = Class178.smethod_0(26418);
		form4_0.button_0.UseVisualStyleBackColor = true;
		form4_0.button_0.Click += new EventHandler(form4_0.method_4);
		form4_0.dataGridView_0.AllowUserToAddRows = false;
		form4_0.dataGridView_0.AllowUserToDeleteRows = false;
		form4_0.dataGridView_0.AllowUserToResizeRows = false;
		form4_0.dataGridView_0.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
		form4_0.dataGridView_0.BackgroundColor = Color.White;
		form4_0.dataGridView_0.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		form4_0.dataGridView_0.Columns.AddRange(form4_0.dataGridViewTextBoxColumn_0, form4_0.dataGridViewTextBoxColumn_1, form4_0.dataGridViewTextBoxColumn_2);
		form4_0.dataGridView_0.Location = new Point(0, 0);
		form4_0.dataGridView_0.MultiSelect = false;
		form4_0.dataGridView_0.Name = Class178.smethod_0(26435);
		form4_0.dataGridView_0.ReadOnly = true;
		form4_0.dataGridView_0.RowHeadersVisible = false;
		form4_0.dataGridView_0.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
		form4_0.dataGridView_0.Size = new Size(379, 209);
		form4_0.dataGridView_0.TabIndex = 11;
		form4_0.dataGridView_0.SelectionChanged += new EventHandler(form4_0.method_6);
		form4_0.dataGridView_0.SortCompare += new DataGridViewSortCompareEventHandler(form4_0.method_7);
		form4_0.dataGridViewTextBoxColumn_0.HeaderText = Class178.smethod_0(26464);
		form4_0.dataGridViewTextBoxColumn_0.Name = Class178.smethod_0(26481);
		form4_0.dataGridViewTextBoxColumn_0.ReadOnly = true;
		form4_0.dataGridViewTextBoxColumn_0.Width = 150;
		form4_0.dataGridViewTextBoxColumn_1.HeaderText = Class178.smethod_0(26506);
		form4_0.dataGridViewTextBoxColumn_1.Name = Class178.smethod_0(26523);
		form4_0.dataGridViewTextBoxColumn_1.ReadOnly = true;
		form4_0.dataGridViewTextBoxColumn_1.Width = 120;
		form4_0.dataGridViewTextBoxColumn_2.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
		form4_0.dataGridViewTextBoxColumn_2.HeaderText = Class178.smethod_0(26548);
		form4_0.dataGridViewTextBoxColumn_2.Name = Class178.smethod_0(26565);
		form4_0.dataGridViewTextBoxColumn_2.ReadOnly = true;
		form4_0.groupBox_0.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
		form4_0.groupBox_0.Controls.Add(form4_0.label_0);
		form4_0.groupBox_0.Controls.Add(form4_0.pictureBox_0);
		form4_0.groupBox_0.Location = new Point(12, 12);
		form4_0.groupBox_0.Name = Class178.smethod_0(26590);
		form4_0.groupBox_0.Size = new Size(387, 154);
		form4_0.groupBox_0.TabIndex = 10;
		form4_0.groupBox_0.TabStop = false;
		form4_0.groupBox_0.Text = Class178.smethod_0(26611);
		form4_0.label_0.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
		form4_0.label_0.Location = new Point(47, 21);
		form4_0.label_0.Name = Class178.smethod_0(26624);
		form4_0.label_0.Size = new Size(334, 123);
		form4_0.label_0.TabIndex = 5;
		form4_0.label_0.Text = Class178.smethod_0(26653);
		form4_0.pictureBox_0.BackColor = Color.Transparent;
		form4_0.pictureBox_0.Location = new Point(9, 21);
		form4_0.pictureBox_0.Name = Class178.smethod_0(26670);
		form4_0.pictureBox_0.Size = new Size(32, 32);
		form4_0.pictureBox_0.TabIndex = 4;
		form4_0.pictureBox_0.TabStop = false;
		form4_0.timer_0.Interval = 250;
		form4_0.timer_0.Tick += new EventHandler(form4_0.method_5);
		form4_0.button_2.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
		form4_0.button_2.Location = new Point(302, 442);
		form4_0.button_2.Name = Class178.smethod_0(23701);
		form4_0.button_2.Size = new Size(97, 22);
		form4_0.button_2.TabIndex = 12;
		form4_0.button_2.Text = Class178.smethod_0(23718);
		form4_0.button_2.UseVisualStyleBackColor = true;
		form4_0.button_2.Click += new EventHandler(form4_0.method_3);
		form4_0.tabControl_0.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
		form4_0.tabControl_0.Controls.Add(form4_0.tabPage_0);
		form4_0.tabControl_0.Controls.Add(form4_0.tabPage_1);
		form4_0.tabControl_0.Location = new Point(12, 172);
		form4_0.tabControl_0.Name = Class178.smethod_0(26695);
		form4_0.tabControl_0.SelectedIndex = 0;
		form4_0.tabControl_0.Size = new Size(387, 266);
		form4_0.tabControl_0.TabIndex = 15;
		form4_0.tabPage_0.Controls.Add(form4_0.dataGridView_0);
		form4_0.tabPage_0.Controls.Add(form4_0.button_1);
		form4_0.tabPage_0.Location = new Point(4, 22);
		form4_0.tabPage_0.Name = Class178.smethod_0(26716);
		form4_0.tabPage_0.Size = new Size(379, 240);
		form4_0.tabPage_0.TabIndex = 0;
		form4_0.tabPage_0.Text = Class178.smethod_0(26737);
		form4_0.tabPage_0.UseVisualStyleBackColor = true;
		form4_0.tabPage_1.Controls.Add(form4_0.button_4);
		form4_0.tabPage_1.Controls.Add(form4_0.button_3);
		form4_0.tabPage_1.Controls.Add(form4_0.dataGridView_1);
		form4_0.tabPage_1.Location = new Point(4, 22);
		form4_0.tabPage_1.Name = Class178.smethod_0(26750);
		form4_0.tabPage_1.Size = new Size(379, 240);
		form4_0.tabPage_1.TabIndex = 1;
		form4_0.tabPage_1.Text = Class178.smethod_0(26771);
		form4_0.tabPage_1.UseVisualStyleBackColor = true;
		form4_0.dataGridView_1.AllowUserToAddRows = false;
		form4_0.dataGridView_1.AllowUserToDeleteRows = false;
		form4_0.dataGridView_1.AllowUserToResizeRows = false;
		form4_0.dataGridView_1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
		form4_0.dataGridView_1.BackgroundColor = Color.White;
		form4_0.dataGridView_1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		form4_0.dataGridView_1.Columns.AddRange(form4_0.dataGridViewTextBoxColumn_3, form4_0.dataGridViewTextBoxColumn_4, form4_0.dataGridViewTextBoxColumn_5);
		form4_0.dataGridView_1.Location = new Point(0, 0);
		form4_0.dataGridView_1.MultiSelect = false;
		form4_0.dataGridView_1.Name = Class178.smethod_0(26784);
		form4_0.dataGridView_1.ReadOnly = true;
		form4_0.dataGridView_1.RowHeadersVisible = false;
		form4_0.dataGridView_1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
		form4_0.dataGridView_1.Size = new Size(379, 209);
		form4_0.dataGridView_1.TabIndex = 12;
		form4_0.dataGridView_1.SelectionChanged += new EventHandler(form4_0.method_10);
		form4_0.dataGridView_1.SortCompare += new DataGridViewSortCompareEventHandler(form4_0.method_7);
		form4_0.dataGridViewTextBoxColumn_3.HeaderText = Class178.smethod_0(26813);
		form4_0.dataGridViewTextBoxColumn_3.Name = Class178.smethod_0(26826);
		form4_0.dataGridViewTextBoxColumn_3.ReadOnly = true;
		form4_0.dataGridViewTextBoxColumn_4.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
		form4_0.dataGridViewTextBoxColumn_4.HeaderText = Class178.smethod_0(26847);
		form4_0.dataGridViewTextBoxColumn_4.Name = Class178.smethod_0(26868);
		form4_0.dataGridViewTextBoxColumn_4.ReadOnly = true;
		form4_0.dataGridViewTextBoxColumn_5.HeaderText = Class178.smethod_0(26901);
		form4_0.dataGridViewTextBoxColumn_5.Name = Class178.smethod_0(26914);
		form4_0.dataGridViewTextBoxColumn_5.ReadOnly = true;
		form4_0.button_3.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
		form4_0.button_3.Enabled = false;
		form4_0.button_3.Location = new Point(279, 215);
		form4_0.button_3.Name = Class178.smethod_0(26939);
		form4_0.button_3.Size = new Size(97, 22);
		form4_0.button_3.TabIndex = 15;
		form4_0.button_3.Text = Class178.smethod_0(12632);
		form4_0.button_3.UseVisualStyleBackColor = true;
		form4_0.button_3.Click += new EventHandler(form4_0.method_11);
		form4_0.button_4.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
		form4_0.button_4.Enabled = false;
		form4_0.button_4.Location = new Point(176, 215);
		form4_0.button_4.Name = Class178.smethod_0(26968);
		form4_0.button_4.Size = new Size(97, 22);
		form4_0.button_4.TabIndex = 16;
		form4_0.button_4.Text = Class178.smethod_0(26993);
		form4_0.button_4.UseVisualStyleBackColor = true;
		form4_0.button_4.Click += new EventHandler(form4_0.method_12);
		form4_0.AutoScaleDimensions = new SizeF(96f, 96f);
		form4_0.AutoScaleMode = AutoScaleMode.Dpi;
		form4_0.ClientSize = new Size(410, 469);
		form4_0.Controls.Add(form4_0.tabControl_0);
		form4_0.Controls.Add(form4_0.button_0);
		form4_0.Controls.Add(form4_0.button_2);
		form4_0.Controls.Add(form4_0.groupBox_0);
		form4_0.Font = new Font(Class178.smethod_0(11956), 8.25f);
		form4_0.FormBorderStyle = FormBorderStyle.SizableToolWindow;
		form4_0.Icon = (Icon)componentResourceManager.GetObject(Class178.smethod_0(13062));
		form4_0.MaximizeBox = false;
		form4_0.MinimizeBox = false;
		form4_0.Name = Class178.smethod_0(27002);
		form4_0.Text = Class178.smethod_0(27023);
		form4_0.Load += new EventHandler(form4_0.method_8);
		((ISupportInitialize)form4_0.dataGridView_0).EndInit();
		form4_0.groupBox_0.ResumeLayout(performLayout: false);
		((ISupportInitialize)form4_0.pictureBox_0).EndInit();
		form4_0.tabControl_0.ResumeLayout(performLayout: false);
		form4_0.tabPage_0.ResumeLayout(performLayout: false);
		form4_0.tabPage_1.ResumeLayout(performLayout: false);
		((ISupportInitialize)form4_0.dataGridView_1).EndInit();
		form4_0.ResumeLayout(performLayout: false);
	}

	static long smethod_400(Stream0 stream0_0, IntPtr intptr_0)
	{
		long num = 0L;
		IntPtr intptr_ = intptr_0;
		Class124.Struct46 struct46_;
		while (Class124.VirtualQueryEx(stream0_0.intptr_0, intptr_, out struct46_, (uint)Class124.int_0) == 0 && ((struct46_.enum34_1 & Class124.Enum34.flag_5) != 0 || (struct46_.enum34_1 & Class124.Enum34.flag_6) != 0 || (struct46_.enum34_1 & Class124.Enum34.flag_2) != 0 || (struct46_.enum34_1 & Class124.Enum34.flag_1) != 0))
		{
			num += struct46_.intptr_2.ToInt64();
			intptr_ = struct46_.intptr_0.smethod_10(struct46_.intptr_2);
		}
		return num;
	}

	[DllImport("kernel32.dll", EntryPoint = "GetCurrentProcess")]
	static extern IntPtr GetCurrentProcess_1();

	static void smethod_401()
	{
		if (smethod_191(out string string_))
		{
			smethod_698(smethod_451(Class178.smethod_0(27052), string_, Class178.smethod_0(27125)), Class178.smethod_0(599), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
	}

	static bool smethod_402(Class119 class119_0)
	{
		if (smethod_374(class119_0.gclass2_0))
		{
			IntPtr intPtr = OpenProcess(Class124.Enum32.flag_4 | Class124.Enum32.flag_9, bool_0: false, class119_0.gclass2_0.method_0());
			if (intPtr == IntPtr.Zero)
			{
				return false;
			}
			if (NtQueryInformationProcess_1(intPtr, Class124.Enum26.const_24, out IntPtr intptr_, IntPtr.Size, out int _) == 0)
			{
				smethod_86((Class117)class119_0, intptr_);
				CloseHandle(intPtr);
				return true;
			}
			CloseHandle(intPtr);
			return false;
		}
		if (!smethod_419(class119_0.gclass2_0))
		{
			return false;
		}
		IntPtr intPtr2 = OpenProcess(Class124.Enum32.flag_4 | Class124.Enum32.flag_9, bool_0: false, class119_0.gclass2_0.method_0());
		if (!(intPtr2 == IntPtr.Zero))
		{
			if (NtQueryInformationProcess(intPtr2, Class124.Enum26.const_4, out Class124.Struct44 struct44_, smethod_449(typeof(Class124.Struct44).TypeHandle).smethod_7(), out int _) != 0)
			{
				CloseHandle(intPtr2);
				return false;
			}
			smethod_86((Class117)class119_0, struct44_.intptr_1);
			CloseHandle(intPtr2);
			return true;
		}
		return false;
	}

	static bool smethod_403(bool bool_0, ulong ulong_0, Class92 class92_0, IntPtr intptr_0)
	{
		GClass1 gClass = smethod_42(class92_0.method_19())[Class178.smethod_0(8549)];
		if (gClass == null)
		{
			throw smethod_524(Class178.smethod_0(12731));
		}
		Class53 @class = new Class53();
		if (!class92_0.method_19().method_6())
		{
			IntPtr intPtr = smethod_221(gClass, Class178.smethod_0(27396), bool_0: false);
			for (int i = 0; i < class92_0.byte_0.Length - 4; i++)
			{
				switch (BitConverter.ToUInt32(class92_0.byte_0, i))
				{
				case 3735929042u:
					BitConverter.GetBytes(smethod_280(class92_0.method_19()).method_28().ToInt32()).CopyTo(class92_0.byte_0, i);
					continue;
				case 3735935610u:
					BitConverter.GetBytes(smethod_280(class92_0.method_19()).method_26().ToInt32()).CopyTo(class92_0.byte_0, i);
					continue;
				default:
					continue;
				case 3735929054u:
					break;
				}
				BitConverter.GetBytes(intPtr.ToInt32()).CopyTo(class92_0.byte_0, i);
				break;
			}
			class92_0.intptr_2 = smethod_174((Class82)class92_0, (long)class92_0.byte_0.Length, Class124.Enum34.flag_2);
			if (class92_0.intptr_2 == IntPtr.Zero)
			{
				throw new AccessViolationException(Class178.smethod_0(27429));
			}
			if (!class92_0.method_16(class92_0.intptr_2, class92_0.byte_0))
			{
				throw new AccessViolationException(Class178.smethod_0(27482));
			}
		}
		else
		{
			if (class92_0.intptr_1 == IntPtr.Zero)
			{
				class92_0.intptr_1 = smethod_174((Class82)class92_0, 4096L, Class124.Enum34.flag_6);
				if (class92_0.intptr_1 == IntPtr.Zero)
				{
					throw smethod_507(Class178.smethod_0(27339));
				}
			}
			Class92.Struct70 gparam_ = class92_0.method_11<Class92.Struct70>(class92_0.intptr_1);
			long num = gparam_.intptr_0.ToInt64();
			gparam_.struct69_0[num].intptr_0 = intptr_0;
			gparam_.struct69_0[num].intptr_1 = (IntPtr)(long)ulong_0;
			gparam_.intptr_0 = gparam_.intptr_0.smethod_8(1);
			class92_0.method_13(class92_0.intptr_1, gparam_);
			Class58 class58_ = smethod_48(@class);
			Class58 class58_2 = smethod_48(@class);
			Class58 class58_3 = smethod_48(@class);
			Class58 class58_4 = smethod_48(@class);
			smethod_421(@class, Class49.class63_53, smethod_233(Class49.class63_54, 0L));
			Class59 class59_ = smethod_389(0L, Class49.class63_53);
			Class57 class57_ = smethod_369(3765269347u);
			smethod_110(class57_, class59_, @class);
			smethod_327(Enum12.const_0, @class, class58_);
			class59_ = smethod_233(Class49.class63_53, 32L);
			class57_ = smethod_369(26820608u);
			smethod_110(class57_, class59_, @class);
			smethod_327(Enum12.const_0, @class, class58_);
			class59_ = smethod_233(Class49.class63_53, 56L);
			class57_ = smethod_166(0);
			smethod_110(class57_, class59_, @class);
			smethod_327(Enum12.const_0, @class, class58_);
			smethod_301(@class, Class49.class63_62, new Class57(class92_0.intptr_1));
			smethod_421(@class, Class49.class63_55, smethod_233(Class49.class63_62, 0L));
			smethod_358(@class, Class49.class63_62, smethod_166(IntPtr.Size));
			smethod_163(@class, Class49.class63_63, Class49.class63_63);
			smethod_36(@class, class58_2);
			smethod_421(@class, Class49.class63_61, smethod_233(Class49.class63_53, 48L));
			smethod_421(@class, Class49.class63_64, smethod_233(Class49.class63_62, 0L));
			Class63 class63_ = Class49.class63_61;
			Class63 class63_2 = Class49.class63_64;
			smethod_202(class63_, @class, class63_2);
			smethod_32(Enum12.const_0, class58_3, @class);
			Class63 class63_3 = Class49.class63_64;
			Class59 class59_2 = smethod_233(Class49.class63_62, (long)IntPtr.Size);
			smethod_168(class59_2, class63_3, @class);
			class63_ = Class49.class63_61;
			class63_2 = Class49.class63_64;
			smethod_202(class63_, @class, class63_2);
			smethod_216(Enum12.const_0, class58_3, @class);
			smethod_242(@class, class58_4);
			smethod_36(@class, class58_3);
			smethod_358(@class, Class49.class63_62, smethod_166(typeof(Class92.Struct69).smethod_7()));
			smethod_358(@class, Class49.class63_63, smethod_166(1));
			class63_ = Class49.class63_63;
			class63_2 = Class49.class63_55;
			smethod_202(class63_, @class, class63_2);
			smethod_327(Enum12.const_0, @class, class58_2);
			smethod_242(@class, class58_);
			smethod_36(@class, class58_4);
			Class59 class59_3 = smethod_233(Class49.class63_53, 32L);
			Class57 class57_2 = smethod_369(429065504u);
			smethod_126(class57_2, class59_3, @class);
			smethod_421(@class, Class49.class63_54, smethod_233(Class49.class63_54, 0L));
			smethod_421(@class, Class49.class63_55, smethod_233(Class49.class63_62, 0L));
			smethod_75(@class, smethod_233(Class49.class63_53, 56L), Class49.class63_55);
			smethod_36(@class, class58_);
			smethod_163(@class, Class49.class63_53, Class49.class63_53);
			smethod_342(@class);
			smethod_411((byte)204, @class);
			smethod_411((byte)204, @class);
			smethod_411((byte)204, @class);
			class92_0.intptr_2 = smethod_61(@class, (Class84)class92_0);
			smethod_114(@class);
		}
		Class47 class2 = new Class47(@class, class92_0.method_19());
		smethod_15(class2);
		smethod_54(class2, new Class57(smethod_221(gClass, Class178.smethod_0(27531), bool_0: false)), CallingConvention.StdCall, new object[2] { 0, class92_0.intptr_2 });
		class2.method_4<IntPtr>();
		smethod_222(class2, -1);
		return (class92_0.intptr_3 = class92_0.method_21<IntPtr>(class2)) != IntPtr.Zero;
	}

	static void smethod_404(GClass2 gclass2_0)
	{
		IntPtr intPtr = smethod_245(gclass2_0, Class124.Enum32.flag_1, bool_0: false, gclass2_0.method_0());
		if (!(intPtr == IntPtr.Zero))
		{
			bool num = TerminateProcess(intPtr, -1);
			smethod_27(gclass2_0, intPtr);
			if (!num)
			{
				throw smethod_728(Class178.smethod_0(27609));
			}
			return;
		}
		throw smethod_479(Class178.smethod_0(27572));
	}

	static IEnumerable<string> smethod_405(string string_0, IEnumerable<Class164> ienumerable_0, Class148 class148_0)
	{
		return new Class148.Class150(-2)
		{
			string_2 = string_0,
			ienumerable_1 = ienumerable_0
		};
	}

	static Class77[] smethod_406()
	{
		Class77.Class78 obj = new Class77.Class78
		{
			list_0 = new List<Class77>()
		};
		EnumWindows((Class124.Delegate46)delegate(IntPtr intptr_0, IntPtr intptr_1)
		{
			Class77 @class = new Class77(intptr_0);
			if (smethod_150(@class))
			{
				obj.list_0.Add(@class);
			}
			return true;
		}, IntPtr.Zero);
		return obj.list_0.ToArray();
	}

	static void smethod_407(Class138 class138_0)
	{
		if (class138_0.long_0 < 0L || !smethod_277(class138_0.class166_0, class138_0.long_0, 16) || !smethod_257(class138_0.class166_0, class138_0.long_0))
		{
			return;
		}
		class138_0.method_8(smethod_309(class138_0.class166_0));
		class138_0.method_9(smethod_309(class138_0.class166_0));
		class138_0.method_10(smethod_365(class138_0.class166_0));
		class138_0.method_11(smethod_365(class138_0.class166_0));
		ushort num = smethod_365(class138_0.class166_0);
		int num2 = smethod_365(class138_0.class166_0);
		int num3 = num + num2;
		if (!smethod_175(class138_0.class166_0, num3 * 8))
		{
			return;
		}
		long num4 = 0L;
		long num5 = class138_0.long_0 + 16L;
		while (num4 < num3)
		{
			smethod_257(class138_0.class166_0, num5);
			uint num6 = smethod_309(class138_0.class166_0);
			uint num7 = smethod_309(class138_0.class166_0);
			string text = null;
			int int_ = -1;
			if ((num6 & 0x80000000u) == 0)
			{
				int_ = (int)num6;
			}
			else
			{
				text = smethod_90((int)(num6 & 0x7FFFFFFF), class138_0.class166_0);
				if (text == null)
				{
					break;
				}
			}
			if ((num7 & 0x80000000u) == 0)
			{
				if (!smethod_257(class138_0.class166_0, (long)(int)num7) || !smethod_175(class138_0.class166_0, 16))
				{
					break;
				}
				uint num8 = smethod_309(class138_0.class166_0);
				uint uint_ = smethod_309(class138_0.class166_0);
				if (num8 != 0)
				{
					if (text == null)
					{
						class138_0.method_4().Add(new Class139(int_, num8, uint_));
					}
					else
					{
						class138_0.method_4().Add(new Class139(text, num8, uint_));
					}
				}
			}
			else
			{
				int num9 = (int)(num7 & 0x7FFFFFFF);
				if (num9 != 0 && num9 != class138_0.long_0)
				{
					if (text == null)
					{
						class138_0.method_6().Add(new Class138(int_, class138_0.class166_0, num9));
					}
					else
					{
						class138_0.method_6().Add(new Class138(text, class138_0.class166_0, num9));
					}
				}
			}
			num4++;
			num5 += 8L;
		}
	}

	static void smethod_408(GClass4 gclass4_0)
	{
		if (gclass4_0.class154_0.method_18() != null)
		{
			long num = smethod_134(gclass4_0.class154_0, gclass4_0.class154_0.method_18().method_7());
			if (num != -1L)
			{
				smethod_429(gclass4_0, num, (long)gclass4_0.class154_0.method_18().method_5());
				Class157 @class = gclass4_0.class154_0.method_6().method_3().imethod_49()[6];
				long long_ = smethod_134(gclass4_0.class154_0, @class.method_0());
				smethod_429(gclass4_0, long_, 28L);
				@class.method_1(0u);
				@class.method_3(0u);
			}
		}
	}

	static Assembly smethod_409(object object_0, ResolveEventArgs resolveEventArgs_0)
	{
		Class175.Struct78 @struct = new Class175.Struct78(smethod_729(resolveEventArgs_0));
		string string_ = @struct.method_0(bool_0: false);
		string string_2 = smethod_663(smethod_510(smethod_662(), string_));
		string[] array = smethod_730("ezllM2NiZTA4LTE3MDItNGY5Yi1iMmJkLWIzZTdhMTg5OGFhOH0sIEN1bHR1cmU9bmV1dHJhbCwgUHVibGljS2V5VG9rZW49M2U1NjM1MDY5M2Y3MzU1ZQ==,[z]{c61cd46d-9d75-437f-8270-5249854f931f},ezllM2NiZTA4LTE3MDItNGY5Yi1iMmJkLWIzZTdhMTg5OGFhOH0=,[z]{c61cd46d-9d75-437f-8270-5249854f931f},SW9uaWMuWmlwLlJlZHVjZWQsIEN1bHR1cmU9bmV1dHJhbCwgUHVibGljS2V5VG9rZW49ZWRiZTUxYWQ5NDJhM2Y1Yw==,[z]{5a3e54c3-0556-4780-bd19-e692c4c55323},SW9uaWMuWmlwLlJlZHVjZWQ=,[z]{5a3e54c3-0556-4780-bd19-e692c4c55323}", new char[1] { ',' });
		string text = string.Empty;
		bool flag = false;
		bool flag2 = false;
		for (int i = 0; i < array.Length - 1; i += 2)
		{
			if (smethod_604(array[i], string_2))
			{
				text = array[i + 1];
				break;
			}
		}
		if (smethod_476(text) == 0 && smethod_476(@struct.string_2) == 0)
		{
			string_2 = smethod_663(smethod_510(smethod_662(), @struct.string_0));
			for (int j = 0; j < array.Length - 1; j += 2)
			{
				if (smethod_604(array[j], string_2))
				{
					text = array[j + 1];
					break;
				}
			}
		}
		if (smethod_476(text) > 0)
		{
			if (smethod_517(text, 0) == '[')
			{
				int num = smethod_731(text, ']');
				string string_3 = smethod_577(text, 1, num - 1);
				flag = smethod_731(string_3, 'z') >= 0;
				flag2 = smethod_731(string_3, 't') >= 0;
				text = smethod_581(text, num + 1);
			}
			Dictionary<string, Assembly> dictionary_;
			smethod_594((object)(dictionary_ = Class175.dictionary_0));
			try
			{
				if (Class175.dictionary_0.ContainsKey(text))
				{
					return Class175.dictionary_0[text];
				}
				Stream stream = smethod_732(smethod_602(), text);
				if (stream != null)
				{
					int num2 = (int)smethod_447(stream);
					byte[] array2 = new byte[num2];
					smethod_722(stream, array2, 0, num2);
					if (flag)
					{
						array2 = smethod_388(array2);
					}
					Assembly assembly = null;
					if (!flag2)
					{
						try
						{
							assembly = smethod_733(array2);
						}
						catch (FileLoadException)
						{
							flag2 = true;
						}
						catch (BadImageFormatException)
						{
							flag2 = true;
						}
					}
					if (flag2)
					{
						try
						{
							string string_4 = smethod_497("{0}{1}\\", (object)smethod_582(), (object)text);
							smethod_734(string_4);
							string string_5 = smethod_451(string_4, @struct.string_0, ".dll");
							if (!smethod_585(string_5))
							{
								FileStream stream_ = smethod_657(string_5);
								smethod_701((Stream)stream_, array2, 0, array2.Length);
								smethod_724((Stream)stream_);
								MoveFileEx(string_5, (string)null, 4);
								MoveFileEx(string_4, (string)null, 4);
							}
							assembly = smethod_735(string_5);
						}
						catch
						{
						}
					}
					Class175.dictionary_0[text] = assembly;
					return assembly;
				}
			}
			finally
			{
				smethod_595((object)dictionary_);
			}
		}
		return null;
	}

	static Class59 smethod_410(Class63 class63_0, long long_0 = 0L, Class47 class47_0)
	{
		if (class47_0.bool_0)
		{
			class47_0.class53_0.struct18_0.uint_2 |= 8u;
			return smethod_389(long_0, class63_0);
		}
		return smethod_233(class63_0, long_0);
	}

	static void smethod_411(byte byte_0, Class53 class53_0)
	{
		smethod_303(1L, (object)byte_0, class53_0);
	}

	static int smethod_412(byte[] byte_0, string string_0, string string_1, int int_0 = 0)
	{
		if (int_0 < byte_0.Length && smethod_476(string_0) == smethod_476(string_1) && int_0 + smethod_476(string_0) <= byte_0.Length)
		{
			if (byte_0.Length - int_0 >= 4 && smethod_476(string_0) >= 4)
			{
				return smethod_17(int_0, string_0, string_1, byte_0);
			}
			return smethod_35(byte_0, string_0, string_1, int_0);
		}
		return -1;
	}

	static void smethod_413(List<GClass4.Class132> list_0, GClass4 gclass4_0)
	{
		Interface2 @interface = gclass4_0.class154_0.method_6().method_3();
		if (@interface.imethod_13() != 0)
		{
			@interface.imethod_14(smethod_33((IEnumerable<GClass4.Class132>)list_0, @interface.imethod_13()));
		}
		if (@interface.imethod_15() != 0)
		{
			@interface.imethod_16(smethod_33((IEnumerable<GClass4.Class132>)list_0, @interface.imethod_15()));
		}
		if (@interface.imethod_11() != 0)
		{
			@interface.imethod_12(smethod_33((IEnumerable<GClass4.Class132>)list_0, @interface.imethod_11()));
		}
		GClass4.Class132 @class = list_0.Last();
		uint uint_ = @class.method_3().method_4() + @class.method_3().method_2();
		uint uint_2 = @interface.imethod_18();
		@interface.imethod_30(smethod_199(uint_2, uint_));
		Class157[] array = @interface.imethod_49();
		foreach (Class157 class2 in array)
		{
			if (class2.method_0() != 0)
			{
				class2.method_1(smethod_33((IEnumerable<GClass4.Class132>)list_0, class2.method_0()));
			}
		}
		smethod_526(gclass4_0.class154_0.method_28(), (long)(@class.method_3().method_8() + @class.method_3().method_6()));
		BinaryWriter binaryWriter_ = smethod_515(gclass4_0.class154_0.method_28());
		for (int num = list_0.Count - 1; num >= 0; num--)
		{
			GClass4.Class132 class3 = list_0[num];
			if (class3.method_5().method_6() != 0)
			{
				Class154 class154_ = gclass4_0.class154_0;
				long long_ = class3.method_5().method_8();
				long long_2 = class3.method_5().method_6();
				byte[] byte_ = smethod_8(long_2, class154_, long_);
				smethod_440(gclass4_0.class154_0.method_28(), (long)class3.method_5().method_8());
				byte[] byte_2 = new byte[class3.method_5().method_6()];
				smethod_646(gclass4_0.random_0, byte_2);
				smethod_520(binaryWriter_, byte_2);
				smethod_440(gclass4_0.class154_0.method_28(), (long)(class3.method_3().method_8() + class3.method_0()));
				smethod_520(binaryWriter_, byte_);
			}
		}
		gclass4_0.class154_0.method_9(list_0.Select((GClass4.Class132 class132_0) => class132_0.method_3()).ToList());
	}

	[DllImport("kernel32.dll", EntryPoint = "ReadProcessMemory", SetLastError = true)]
	static extern unsafe bool ReadProcessMemory_1(IntPtr intptr_0, IntPtr intptr_1, byte* pByte_0, UIntPtr uintptr_0, UIntPtr* pUintPtr_0);

	static void smethod_414(GForm2 gform2_0)
	{
		Enum3 @enum = Class12.class12_0.class14_0.injectorScrambleOptions_0.Detect();
		switch (@enum)
		{
		default:
			smethod_633((ListControl)gform2_0.comboBox_1, (int)(@enum - 1));
			break;
		case Enum3.const_1:
			smethod_633((ListControl)gform2_0.comboBox_1, smethod_736(smethod_686(gform2_0.comboBox_1)) - 1);
			break;
		case Enum3.const_0:
			smethod_633((ListControl)gform2_0.comboBox_1, 0);
			break;
		}
	}

	static Class57 smethod_415(float float_0)
	{
		return new Class57((IntPtr)smethod_605(smethod_737(float_0), 0));
	}

	static bool smethod_416(Class89 class89_0, Class89.Class172 class172_0)
	{
		bool bool_ = (class172_0.method_8() & Class89.Enum44.flag_5) != 0;
		if (class89_0.method_19().method_6())
		{
			Class157 @class = class172_0.method_0().method_6().method_3()
				.imethod_49()[3];
			if (@class.method_0() != 0 && @class.method_2() != 0)
			{
				GClass1 gClass = smethod_42(class89_0.method_19())[Class178.smethod_0(8549)];
				if (gClass == null)
				{
					return smethod_127(class89_0, (Exception)smethod_524(Class178.smethod_0(12731)));
				}
				IntPtr intptr_ = smethod_221(gClass, Class178.smethod_0(27654), bool_0: false);
				Class47 class2 = new Class47(new Class53(), class89_0.method_19());
				smethod_15(class2);
				smethod_54(class2, new Class57(intptr_), CallingConvention.StdCall, new object[3]
				{
					class172_0.method_2().smethod_9(@class.method_0()),
					@class.method_2() / 12,
					class172_0.method_2()
				});
				class2.method_4<uint>();
				smethod_222(class2, -1);
				try
				{
					if (!class89_0.method_21<bool>(class2))
					{
						return smethod_127(class89_0, smethod_624(Class178.smethod_0(27683)));
					}
				}
				catch (Exception exception_)
				{
					return smethod_127(class89_0, (Exception)smethod_738(Class178.smethod_0(27732), exception_));
				}
				try
				{
					Class92 class92_ = new Class92(class89_0.method_19());
					IntPtr intptr_2 = class172_0.method_2();
					ulong ulong_ = class172_0.method_0().method_6().method_3()
						.imethod_29();
					if (!smethod_403(bool_, ulong_, class92_, intptr_2))
					{
						return smethod_127(class89_0, smethod_624(Class178.smethod_0(27773)));
					}
					return true;
				}
				catch (Exception exception_2)
				{
					return smethod_127(class89_0, smethod_525(Class178.smethod_0(27830), exception_2));
				}
			}
			return true;
		}
		if ((class172_0.method_8() & Class89.Enum44.flag_0) == 0 && smethod_280(class89_0.method_19()).method_24() != IntPtr.Zero)
		{
			uint num = class172_0.method_0().method_6().method_3()
				.imethod_29();
			smethod_280(class89_0.method_19()).method_30(class172_0.method_2(), num, out var bool_2);
			if (!bool_2)
			{
				try
				{
					Class92 class92_ = new Class92(class89_0.method_19());
					IntPtr intptr_2 = class172_0.method_2();
					return smethod_403(bool_, (ulong)num, class92_, intptr_2);
				}
				catch (Exception exception_3)
				{
					return smethod_127(class89_0, smethod_525(Class178.smethod_0(27830), exception_3));
				}
			}
			return true;
		}
		return class89_0.method_40();
	}

	static uint smethod_417(Class113 class113_0)
	{
		return class113_0.method_21<uint>(3);
	}

	static string smethod_418()
	{
		StringBuilder stringBuilder = smethod_599();
		int num = smethod_453(Class9.random_0, 5, 30);
		for (int i = 0; i < num; i++)
		{
			smethod_534(stringBuilder, (smethod_443(Class9.random_0, 2) == 1) ? char.ToUpper(smethod_641(Class178.smethod_0(17901), smethod_443(Class9.random_0, smethod_640(Class178.smethod_0(17901))))) : smethod_641(Class178.smethod_0(17901), smethod_443(Class9.random_0, smethod_640(Class178.smethod_0(17901)))));
		}
		return smethod_538((object)stringBuilder);
	}

	[DllImport("ntdll.dll", EntryPoint = "NtQueryInformationThread", SetLastError = true)]
	static extern uint NtQueryInformationThread_1(IntPtr intptr_0, Class124.Enum25 enum25_0, out IntPtr intptr_1, int int_0, out int int_1);

	static bool smethod_419(GClass2 gclass2_0)
	{
		return !gclass2_0.method_6();
	}

	[DllImport("Kernel32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	static extern bool DeactivateActCtx(int int_0, IntPtr intptr_0);

	static string smethod_420(GClass4 gclass4_0)
	{
		StringBuilder stringBuilder_ = smethod_599();
		smethod_534(smethod_534(stringBuilder_, smethod_641(Class178.smethod_0(27891), smethod_443(gclass4_0.random_0, smethod_640(Class178.smethod_0(27891))))), ':');
		for (int i = 0; i < smethod_453(gclass4_0.random_0, 4, 8); i++)
		{
			smethod_537(stringBuilder_, Class178.smethod_0(27928));
			for (int j = 0; j < smethod_453(gclass4_0.random_0, 4, 20); j++)
			{
				smethod_534(stringBuilder_, smethod_641(Class178.smethod_0(17901), smethod_443(gclass4_0.random_0, smethod_640(Class178.smethod_0(17901)))));
			}
		}
		return smethod_538((object)smethod_537(stringBuilder_, Class178.smethod_0(27933)));
	}

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	static extern IntPtr CreateActCtx(ref Class124.Struct49 struct49_0);

	static void smethod_421(Class53 class53_0, Class63 class63_0, Class59 class59_0)
	{
		smethod_136(class53_0, Enum7.const_266, (Class56)class63_0, (Class56)class59_0);
	}

	static void smethod_422(GForm0 gform0_0)
	{
		GClass2[] array;
		if (smethod_739(smethod_714((Control)gform0_0.textBox_0), Class178.smethod_0(952)) && (array = smethod_147(smethod_714((Control)gform0_0.textBox_0), bool_0: true)).Length != 0)
		{
			smethod_375(gform0_0, array[0]);
		}
		else
		{
			smethod_375(gform0_0, (GClass2)null);
		}
	}

	[DllImport("ntdll.dll")]
	static extern void RtlInitUnicodeString(out Class124.Struct42 struct42_0, [MarshalAs(UnmanagedType.LPWStr)] string string_0);

	static void smethod_423(Class47.Enum6 enum6_0, Class47 class47_0, Class59 class59_0)
	{
		Class63[] array = new Class63[2]
		{
			Class49.class63_38,
			Class49.class63_39
		};
		if (enum6_0 < Class47.Enum6.const_2)
		{
			smethod_421(class47_0.class53_0, array[(int)enum6_0], class59_0);
		}
		else
		{
			smethod_366(class47_0.class53_0, class59_0);
		}
	}

	static void smethod_424(Class56.Struct10 struct10_0, Class56 class56_0)
	{
		class56_0.method_1(Class56.smethod_0<Class56.Struct10, Class56.Struct6>(struct10_0));
	}

	[DllImport("kernel32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	static extern bool CloseHandle(IntPtr intptr_0);

	static Class59 smethod_425(IntPtr intptr_0, uint uint_0, Class63 class63_0)
	{
		Class59 @class = new Class59();
		Class52.smethod_60()(@class, class63_0, intptr_0, uint_0);
		return @class;
	}

	static bool smethod_426(string string_0, string string_1)
	{
		if (!smethod_629(string_0, smethod_509(Class178.smethod_0(27942), string_1), StringComparison.OrdinalIgnoreCase) && !smethod_629(string_0, smethod_509(Class178.smethod_0(27951), string_1), StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		if (smethod_586(string_0, Class178.smethod_0(16146), StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		return smethod_586(string_0, Class178.smethod_0(10075), StringComparison.OrdinalIgnoreCase);
	}

	static ICryptoTransform smethod_427(bool bool_0, byte[] byte_0, byte[] byte_1)
	{
		SymmetricAlgorithm symmetricAlgorithm = smethod_740();
		try
		{
			return bool_0 ? smethod_608(symmetricAlgorithm, byte_0, byte_1) : smethod_607(symmetricAlgorithm, byte_0, byte_1);
		}
		finally
		{
			if (symmetricAlgorithm != null)
			{
				smethod_446((IDisposable)symmetricAlgorithm);
			}
		}
	}

	static bool smethod_428(Class179.Class180 class180_0)
	{
		switch (class180_0.int_4)
		{
		case 2:
			if (!class180_0.bool_0)
			{
				int num = smethod_60(class180_0.class181_0, 3);
				if (num >= 0)
				{
					smethod_390(class180_0.class181_0, 3);
					if (((uint)num & (true ? 1u : 0u)) != 0)
					{
						class180_0.bool_0 = true;
					}
					switch (num >> 1)
					{
					case 0:
						smethod_140(class180_0.class181_0);
						class180_0.int_4 = 3;
						break;
					case 1:
						class180_0.class183_0 = Class179.Class183.class183_0;
						class180_0.class183_1 = Class179.Class183.class183_1;
						class180_0.int_4 = 7;
						break;
					case 2:
						class180_0.class184_0 = new Class179.Class184();
						class180_0.int_4 = 6;
						break;
					}
					return true;
				}
				return false;
			}
			class180_0.int_4 = 12;
			return false;
		case 3:
			if ((class180_0.int_8 = smethod_60(class180_0.class181_0, 16)) < 0)
			{
				return false;
			}
			smethod_390(class180_0.class181_0, 16);
			class180_0.int_4 = 4;
			goto case 4;
		case 4:
		{
			int num2 = smethod_60(class180_0.class181_0, 16);
			if (num2 < 0)
			{
				return false;
			}
			smethod_390(class180_0.class181_0, 16);
			class180_0.int_4 = 5;
			goto case 5;
		}
		case 5:
		{
			int num3 = smethod_169(class180_0.class182_0, class180_0.class181_0, class180_0.int_8);
			class180_0.int_8 -= num3;
			if (class180_0.int_8 != 0)
			{
				return !smethod_106(class180_0.class181_0);
			}
			class180_0.int_4 = 2;
			return true;
		}
		case 6:
			if (smethod_300(class180_0.class184_0, class180_0.class181_0))
			{
				class180_0.class183_0 = smethod_63(class180_0.class184_0);
				class180_0.class183_1 = smethod_62(class180_0.class184_0);
				class180_0.int_4 = 7;
				goto case 7;
			}
			return false;
		case 7:
		case 8:
		case 9:
		case 10:
			return smethod_343(class180_0);
		default:
			return false;
		case 12:
			return false;
		}
	}

	[DllImport("kernel32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	static extern bool VerifyVersionInfo([In] ref Class124.Struct37 struct37_0, uint uint_0, ulong ulong_0);

	static void smethod_429(GClass4 gclass4_0, long long_0, long long_1)
	{
		byte[] byte_ = new byte[long_1];
		smethod_646(gclass4_0.random_0, byte_);
		smethod_440(gclass4_0.class154_0.method_28(), long_0);
		smethod_520(gclass4_0.binaryWriter_0, byte_);
	}

	[DllImport("kernel32.dll")]
	static extern bool Wow64GetThreadContext(IntPtr intptr_0, ref Class124.Struct53 struct53_0);

	static int smethod_430(Class179.Stream1 stream1_0)
	{
		return smethod_741((Stream)stream1_0) | (smethod_741((Stream)stream1_0) << 8);
	}

	[DllImport("ntdll.dll")]
	static extern uint NtSetInformationThread(IntPtr intptr_0, Class124.Enum25 enum25_0, IntPtr intptr_1, int int_0);

	static void smethod_431(Class53 class53_0, uint uint_0)
	{
		smethod_303(4L, (object)uint_0, class53_0);
	}

	[DllImport("advapi32.dll", SetLastError = true)]
	static extern bool GetTokenInformation(IntPtr intptr_0, Class121.Enum16 enum16_0, out uint uint_0, uint uint_1, out uint uint_2);

	static string smethod_432(string string_0, string string_1, string string_2, Enum43 enum43_0, int int_0, IntPtr intptr_0)
	{
		Class169.Class170 closure8_0 = new Class169.Class170();
		string_0 = smethod_573(string_0);
		string_1 = (smethod_543(string_1) ? string.Empty : smethod_573(string_1));
		closure8_0.string_0 = smethod_542(string_0);
		if (!Class127.bool_7 && smethod_580(closure8_0.string_0, Class178.smethod_0(27960)))
		{
			closure8_0.string_0 = smethod_581(closure8_0.string_0, 4);
		}
		KeyValuePair<string, List<string>> keyValuePair = Class169.dictionary_0.FirstOrDefault((KeyValuePair<string, List<string>> keyValuePair_0) => Class169.Class170.smethod_0(closure8_0.string_0, keyValuePair_0.Key) != -1);
		if (smethod_476(string_1) > 0 && keyValuePair.Key != null && keyValuePair.Value != null && keyValuePair.Value.Count >= 1)
		{
			List<string> value = keyValuePair.Value;
			string_0 = (smethod_603(value.First(), string_1) ? value.First() : value.Last());
			if (!smethod_135(ref string_0, intptr_0))
			{
				if ((enum43_0 & Enum43.flag_2) != 0)
				{
					if ((enum43_0 & Enum43.flag_4) != 0)
					{
						return smethod_584(Class127.string_2, string_0);
					}
					return smethod_584(Class127.string_1, string_0);
				}
				return string_0;
			}
			return string_0;
		}
		if ((enum43_0 & Enum43.flag_1) != 0)
		{
			return null;
		}
		if (smethod_135(ref string_0, intptr_0))
		{
			return string_0;
		}
		if ((enum43_0 & Enum43.flag_3) != 0)
		{
			return null;
		}
		if (smethod_742(string_0) && smethod_585(string_0))
		{
			return string_0;
		}
		RegistryKey registryKey = null;
		try
		{
			registryKey = smethod_743(Registry.LocalMachine, Class178.smethod_0(27973));
			if (registryKey != null)
			{
				string[] array = smethod_744(registryKey);
				foreach (string string_3 in array)
				{
					if (smethod_745(registryKey, string_3) is string text && smethod_587(text, closure8_0.string_0, StringComparison.OrdinalIgnoreCase) && smethod_745(registryKey, ((enum43_0 & Enum43.flag_4) != 0) ? Class178.smethod_0(28071) : Class178.smethod_0(28054)) is string string_4)
					{
						smethod_746(registryKey);
						return smethod_584(string_4, text);
					}
				}
				smethod_746(registryKey);
			}
		}
		catch
		{
		}
		finally
		{
			if (registryKey != null)
			{
				smethod_746(registryKey);
			}
		}
		string text2;
		if (!smethod_543(string_2))
		{
			text2 = smethod_584(string_2, closure8_0.string_0);
			if (smethod_585(text2))
			{
				return text2;
			}
		}
		if (int_0 != 0)
		{
			text2 = smethod_584(smethod_523(smethod_47(int_0).method_4()), closure8_0.string_0);
			if (smethod_585(text2))
			{
				return text2;
			}
		}
		text2 = smethod_584(((enum43_0 & Enum43.flag_4) != 0) ? Class127.string_2 : Class127.string_1, closure8_0.string_0);
		if (smethod_585(text2))
		{
			return text2;
		}
		text2 = smethod_584(Class127.string_0, closure8_0.string_0);
		if (smethod_585(text2))
		{
			return text2;
		}
		text2 = smethod_584(smethod_747(), closure8_0.string_0);
		if (smethod_585(text2))
		{
			return text2;
		}
		string text3 = smethod_636(Class178.smethod_0(28092));
		if (text3 != null)
		{
			string[] array = smethod_730(text3, new char[1] { ';' });
			foreach (string string_5 in array)
			{
				if ((enum43_0 & Enum43.flag_4) == 0 || !smethod_587(string_5, Class127.string_1, StringComparison.OrdinalIgnoreCase))
				{
					text2 = smethod_584(string_5, closure8_0.string_0);
					if (smethod_585(text2))
					{
						return text2;
					}
				}
			}
		}
		return null;
	}

	static int smethod_433(Class53 class53_0, IntPtr intptr_0, IntPtr intptr_1)
	{
		if (intptr_0 == IntPtr.Zero)
		{
			throw smethod_748(Class178.smethod_0(28101), Class178.smethod_0(28146));
		}
		return (Class49.bool_0 ? Class52.smethod_26()(ref class53_0.struct18_0, intptr_0, intptr_1) : Class52.smethod_24()(ref class53_0.struct18_0, intptr_0, intptr_1)).ToInt32();
	}

	static string smethod_434(long long_0)
	{
		StringBuilder stringBuilder = smethod_540(255);
		StrFormatByteSize(long_0, stringBuilder, smethod_541(stringBuilder));
		return smethod_538((object)stringBuilder);
	}

	static IntPtr smethod_435(IntPtr intptr_0, Class53 class53_0, Class84 class84_0)
	{
		IntPtr intPtr = smethod_391(class53_0);
		if (intPtr == IntPtr.Zero)
		{
			return IntPtr.Zero;
		}
		if (intptr_0 == IntPtr.Zero)
		{
			intptr_0 = smethod_174((Class82)class84_0, (long)smethod_247(class53_0), Class124.Enum34.flag_2);
			if (intptr_0 == IntPtr.Zero)
			{
				return IntPtr.Zero;
			}
		}
		int num = smethod_433(class53_0, intPtr, intptr_0);
		byte[] array = new byte[num];
		smethod_612(intPtr, array, 0, num);
		smethod_51().vmethod_0(intPtr);
		smethod_114(class53_0);
		class84_0.method_16(intptr_0, array);
		return intptr_0;
	}

	static bool smethod_436(ref Class158 class158_0, [Out] Class5 class5_0)
	{
		class158_0 = null;
		if (smethod_447(smethod_463((BinaryReader)class5_0)) < 128L)
		{
			return false;
		}
		class158_0 = new Class158();
		if (smethod_464((BinaryReader)class5_0) == 23117)
		{
			smethod_213(class5_0, 58);
			class158_0.method_1(smethod_441((BinaryReader)class5_0));
			return true;
		}
		return false;
	}

	static IntPtr smethod_437(IntPtr intptr_0, int int_0)
	{
		if (Class127.bool_0)
		{
			return GetClassLongPtr(intptr_0, int_0);
		}
		return (IntPtr)GetClassLong(intptr_0, int_0);
	}

	static Class57 smethod_438(double double_0)
	{
		return new Class57((IntPtr)smethod_750(smethod_749(double_0), 0));
	}

	static BinaryReader smethod_439(Stream stream_0)
	{
		return new BinaryReader(stream_0);
	}

	static void smethod_440(Stream stream_0, long long_0)
	{
		stream_0.Position = long_0;
	}

	static uint smethod_441(BinaryReader binaryReader_0)
	{
		return binaryReader_0.ReadUInt32();
	}

	static long smethod_442(Stream stream_0)
	{
		return stream_0.Position;
	}

	static int smethod_443(Random random_0, int int_0)
	{
		return random_0.Next(int_0);
	}

	static void smethod_444(BinaryWriter binaryWriter_0, byte byte_0)
	{
		binaryWriter_0.Write(byte_0);
	}

	static byte smethod_445(BinaryReader binaryReader_0)
	{
		return binaryReader_0.ReadByte();
	}

	static void smethod_446(IDisposable idisposable_0)
	{
		idisposable_0.Dispose();
	}

	static long smethod_447(Stream stream_0)
	{
		return stream_0.Length;
	}

	static byte[] smethod_448(BinaryReader binaryReader_0, int int_0)
	{
		return binaryReader_0.ReadBytes(int_0);
	}

	static Type smethod_449(RuntimeTypeHandle runtimeTypeHandle_0)
	{
		return Type.GetTypeFromHandle(runtimeTypeHandle_0);
	}

	static int smethod_450(Type type_0)
	{
		return Marshal.SizeOf(type_0);
	}

	static string smethod_451(string string_0, string string_1, string string_2)
	{
		return string_0 + string_1 + string_2;
	}

	static TypeBuilder smethod_452(ModuleBuilder moduleBuilder_0, string string_0, TypeAttributes typeAttributes_0)
	{
		return moduleBuilder_0.DefineType(string_0, typeAttributes_0);
	}

	static int smethod_453(Random random_0, int int_0, int int_1)
	{
		return random_0.Next(int_0, int_1);
	}

	static MethodBuilder smethod_454(TypeBuilder typeBuilder_0, string string_0, MethodAttributes methodAttributes_0, Type type_0, Type[] type_1)
	{
		return typeBuilder_0.DefineMethod(string_0, methodAttributes_0, type_0, type_1);
	}

	static ILGenerator smethod_455(MethodBuilder methodBuilder_0)
	{
		return methodBuilder_0.GetILGenerator();
	}

	static bool smethod_456(Type type_0, Type type_1)
	{
		return type_0 != type_1;
	}

	static LocalBuilder smethod_457(ILGenerator ilgenerator_0, Type type_0)
	{
		return ilgenerator_0.DeclareLocal(type_0);
	}

	static void smethod_458(ILGenerator ilgenerator_0, OpCode opCode_0, LocalBuilder localBuilder_0)
	{
		ilgenerator_0.Emit(opCode_0, localBuilder_0);
	}

	static void smethod_459(ILGenerator ilgenerator_0, OpCode opCode_0, Type type_0)
	{
		ilgenerator_0.Emit(opCode_0, type_0);
	}

	static void smethod_460(ILGenerator ilgenerator_0, OpCode opCode_0)
	{
		ilgenerator_0.Emit(opCode_0);
	}

	static bool smethod_461(Type type_0, Type type_1)
	{
		return type_0 == type_1;
	}

	static FieldBuilder smethod_462(TypeBuilder typeBuilder_0, string string_0, Type type_0, FieldAttributes fieldAttributes_0)
	{
		return typeBuilder_0.DefineField(string_0, type_0, fieldAttributes_0);
	}

	static Stream smethod_463(BinaryReader binaryReader_0)
	{
		return binaryReader_0.BaseStream;
	}

	static ushort smethod_464(BinaryReader binaryReader_0)
	{
		return binaryReader_0.ReadUInt16();
	}

	static MemoryStream smethod_465()
	{
		return new MemoryStream();
	}

	static byte[] smethod_466(MemoryStream memoryStream_0)
	{
		return memoryStream_0.ToArray();
	}

	static void smethod_467(System.Windows.Forms.Timer timer_0)
	{
		timer_0.Stop();
	}

	static void smethod_468(Control control_0, bool bool_0)
	{
		control_0.Enabled = bool_0;
	}

	static DialogResult smethod_469(IWin32Window iwin32Window_0, string string_0, string string_1, MessageBoxButtons messageBoxButtons_0, MessageBoxIcon messageBoxIcon_0)
	{
		return MessageBox.Show(iwin32Window_0, string_0, string_1, messageBoxButtons_0, messageBoxIcon_0);
	}

	static bool smethod_470(WaitCallback waitCallback_0)
	{
		return ThreadPool.QueueUserWorkItem(waitCallback_0);
	}

	static int smethod_471(object object_0)
	{
		return Marshal.SizeOf(object_0);
	}

	static Icon smethod_472(IntPtr intptr_0)
	{
		return Icon.FromHandle(intptr_0);
	}

	static object smethod_473(Icon icon_0)
	{
		return icon_0.Clone();
	}

	static IntPtr smethod_474(int int_0)
	{
		return Marshal.AllocHGlobal(int_0);
	}

	static int smethod_475()
	{
		return RuntimeHelpers.OffsetToStringData;
	}

	static int smethod_476(string string_0)
	{
		return string_0.Length;
	}

	static bool smethod_477(Type type_0, Type type_1)
	{
		return type_0.IsAssignableFrom(type_1);
	}

	static Type smethod_478(Type type_0)
	{
		return Enum.GetUnderlyingType(type_0);
	}

	static InvalidOperationException smethod_479(string string_0)
	{
		return new InvalidOperationException(string_0);
	}

	static void smethod_480(IntPtr intptr_0)
	{
		Marshal.FreeHGlobal(intptr_0);
	}

	static object smethod_481(IntPtr intptr_0, Type type_0)
	{
		return Marshal.PtrToStructure(intptr_0, type_0);
	}

	static GroupBox smethod_482()
	{
		return new GroupBox();
	}

	static Button smethod_483()
	{
		return new Button();
	}

	static TextBox smethod_484()
	{
		return new TextBox();
	}

	static ComboBox smethod_485()
	{
		return new ComboBox();
	}

	static DataGridView smethod_486()
	{
		return new DataGridView();
	}

	static DataGridViewTextBoxColumn smethod_487()
	{
		return new DataGridViewTextBoxColumn();
	}

	static System.Windows.Forms.Label smethod_488()
	{
		return new System.Windows.Forms.Label();
	}

	static void smethod_489(Control control_0)
	{
		control_0.SuspendLayout();
	}

	static void smethod_490(ISupportInitialize isupportInitialize_0)
	{
		isupportInitialize_0.BeginInit();
	}

	static void smethod_491(Control control_0)
	{
		control_0.SuspendLayout();
	}

	static Control.ControlCollection smethod_492(Control control_0)
	{
		return control_0.Controls;
	}

	static void smethod_493(Control.ControlCollection controlCollection_0, Control control_0)
	{
		controlCollection_0.Add(control_0);
	}

	static DataGridViewRowCollection smethod_494(DataGridView dataGridView_0)
	{
		return dataGridView_0.Rows;
	}

	static void smethod_495(DataGridViewRowCollection dataGridViewRowCollection_0)
	{
		dataGridViewRowCollection_0.Clear();
	}

	static Bitmap smethod_496(int int_0, int int_1)
	{
		return new Bitmap(int_0, int_1);
	}

	static string smethod_497(string string_0, object object_0, object object_1)
	{
		return string.Format(string_0, object_0, object_1);
	}

	static int smethod_498(DataGridViewRowCollection dataGridViewRowCollection_0, object[] object_0)
	{
		return dataGridViewRowCollection_0.Add(object_0);
	}

	static DataGridViewRow smethod_499(DataGridViewRowCollection dataGridViewRowCollection_0, int int_0)
	{
		return dataGridViewRowCollection_0[int_0];
	}

	static void smethod_500(DataGridViewBand dataGridViewBand_0, object object_0)
	{
		dataGridViewBand_0.Tag = object_0;
	}

	static int smethod_501(DataGridViewRowCollection dataGridViewRowCollection_0)
	{
		return dataGridViewRowCollection_0.Count;
	}

	static void smethod_502(DataGridViewBand dataGridViewBand_0, bool bool_0)
	{
		dataGridViewBand_0.Selected = bool_0;
	}

	static MissingMethodException smethod_503(string string_0)
	{
		return new MissingMethodException(string_0);
	}

	static string smethod_504()
	{
		return Path.GetTempFileName();
	}

	static void smethod_505(string string_0, byte[] byte_0)
	{
		File.WriteAllBytes(string_0, byte_0);
	}

	static void smethod_506(string string_0)
	{
		File.Delete(string_0);
	}

	static AccessViolationException smethod_507(string string_0)
	{
		return new AccessViolationException(string_0);
	}

	static Encoding smethod_508()
	{
		return Encoding.Unicode;
	}

	static string smethod_509(string string_0, string string_1)
	{
		return string_0 + string_1;
	}

	static byte[] smethod_510(Encoding encoding_0, string string_0)
	{
		return encoding_0.GetBytes(string_0);
	}

	static bool smethod_511(IEnumerator ienumerator_0)
	{
		return ienumerator_0.MoveNext();
	}

	static FileStream smethod_512(string string_0, FileMode fileMode_0, FileAccess fileAccess_0, FileShare fileShare_0)
	{
		return new FileStream(string_0, fileMode_0, fileAccess_0, fileShare_0);
	}

	static MissingFieldException smethod_513(string string_0)
	{
		return new MissingFieldException(string_0);
	}

	static Encoding smethod_514()
	{
		return Encoding.ASCII;
	}

	static BinaryWriter smethod_515(Stream stream_0)
	{
		return new BinaryWriter(stream_0);
	}

	static void smethod_516(BinaryWriter binaryWriter_0, uint uint_0)
	{
		binaryWriter_0.Write(uint_0);
	}

	static char smethod_517(string string_0, int int_0)
	{
		return string_0[int_0];
	}

	static void smethod_518(BinaryWriter binaryWriter_0, int int_0)
	{
		binaryWriter_0.Write(int_0);
	}

	static int smethod_519(Random random_0)
	{
		return random_0.Next();
	}

	static void smethod_520(BinaryWriter binaryWriter_0, byte[] byte_0)
	{
		binaryWriter_0.Write(byte_0);
	}

	static DialogResult smethod_521(Form form_0)
	{
		return form_0.ShowDialog();
	}

	static void smethod_522(Array array_0, int int_0, Array array_1, int int_1, int int_2)
	{
		Array.Copy(array_0, int_0, array_1, int_1, int_2);
	}

	static string smethod_523(string string_0)
	{
		return Path.GetDirectoryName(string_0);
	}

	static FileNotFoundException smethod_524(string string_0)
	{
		return new FileNotFoundException(string_0);
	}

	static Exception smethod_525(string string_0, Exception exception_0)
	{
		return new Exception(string_0, exception_0);
	}

	static void smethod_526(Stream stream_0, long long_0)
	{
		stream_0.SetLength(long_0);
	}

	static InvalidOperationException smethod_527()
	{
		return new InvalidOperationException();
	}

	static StringBuilder smethod_528(string string_0)
	{
		return new StringBuilder(string_0);
	}

	static Assembly smethod_529(Type type_0)
	{
		return type_0.Assembly;
	}

	static AssemblyName smethod_530(Assembly assembly_0)
	{
		return assembly_0.GetName();
	}

	static Version smethod_531(AssemblyName assemblyName_0)
	{
		return assemblyName_0.Version;
	}

	static int smethod_532(Version version_0)
	{
		return version_0.Major;
	}

	static StringBuilder smethod_533(StringBuilder stringBuilder_0, int int_0)
	{
		return stringBuilder_0.Append(int_0);
	}

	static StringBuilder smethod_534(StringBuilder stringBuilder_0, char char_0)
	{
		return stringBuilder_0.Append(char_0);
	}

	static int smethod_535(Version version_0)
	{
		return version_0.Minor;
	}

	static int smethod_536(Version version_0)
	{
		return version_0.Build;
	}

	static StringBuilder smethod_537(StringBuilder stringBuilder_0, string string_0)
	{
		return stringBuilder_0.Append(string_0);
	}

	static string smethod_538(object object_0)
	{
		return object_0.ToString();
	}

	static void smethod_539(Control control_0, string string_0)
	{
		control_0.Text = string_0;
	}

	static StringBuilder smethod_540(int int_0)
	{
		return new StringBuilder(int_0);
	}

	static int smethod_541(StringBuilder stringBuilder_0)
	{
		return stringBuilder_0.Capacity;
	}

	static string smethod_542(string string_0)
	{
		return Path.GetFileName(string_0);
	}

	static bool smethod_543(string string_0)
	{
		return string.IsNullOrEmpty(string_0);
	}

	static DataGridViewSelectedRowCollection smethod_544(DataGridView dataGridView_0)
	{
		return dataGridView_0.SelectedRows;
	}

	static DataGridViewRow smethod_545(DataGridViewSelectedRowCollection dataGridViewSelectedRowCollection_0, int int_0)
	{
		return dataGridViewSelectedRowCollection_0[int_0];
	}

	static object smethod_546(DataGridViewBand dataGridViewBand_0)
	{
		return dataGridViewBand_0.Tag;
	}

	static string smethod_547(Encoding encoding_0, byte[] byte_0)
	{
		return encoding_0.GetString(byte_0);
	}

	static object smethod_548(ResourceManager resourceManager_0, string string_0, CultureInfo cultureInfo_0)
	{
		return resourceManager_0.GetObject(string_0, cultureInfo_0);
	}

	static Bitmap smethod_549(Icon icon_0)
	{
		return icon_0.ToBitmap();
	}

	static Graphics smethod_550(Image image_0)
	{
		return Graphics.FromImage(image_0);
	}

	static void smethod_551(Graphics graphics_0, InterpolationMode interpolationMode_0)
	{
		graphics_0.InterpolationMode = interpolationMode_0;
	}

	static int smethod_552(Image image_0)
	{
		return image_0.Width;
	}

	static int smethod_553(Image image_0)
	{
		return image_0.Height;
	}

	static void smethod_554(Graphics graphics_0, Image image_0, int int_0, int int_1, int int_2, int int_3)
	{
		graphics_0.DrawImage(image_0, int_0, int_1, int_2, int_3);
	}

	static UnauthorizedAccessException smethod_555(string string_0)
	{
		return new UnauthorizedAccessException(string_0);
	}

	static void smethod_556(Control control_0, object object_0)
	{
		control_0.Tag = object_0;
	}

	static void smethod_557(CheckBox checkBox_0, EventHandler eventHandler_0)
	{
		checkBox_0.CheckedChanged += eventHandler_0;
	}

	static object smethod_558(FieldInfo fieldInfo_0, object object_0)
	{
		return fieldInfo_0.GetValue(object_0);
	}

	static void smethod_559(CheckBox checkBox_0, bool bool_0)
	{
		checkBox_0.Checked = bool_0;
	}

	static DataGridViewCellCollection smethod_560(DataGridViewRow dataGridViewRow_0)
	{
		return dataGridViewRow_0.Cells;
	}

	static DataGridViewCell smethod_561(DataGridViewCellCollection dataGridViewCellCollection_0, int int_0)
	{
		return dataGridViewCellCollection_0[int_0];
	}

	static object smethod_562(DataGridViewCell dataGridViewCell_0)
	{
		return dataGridViewCell_0.Value;
	}

	static void smethod_563(DataGridViewCell dataGridViewCell_0, object object_0)
	{
		dataGridViewCell_0.Value = object_0;
	}

	static ComponentResourceManager smethod_564(Type type_0)
	{
		return new ComponentResourceManager(type_0);
	}

	static ProgressBar smethod_565()
	{
		return new ProgressBar();
	}

	static void smethod_566(Control control_0, bool bool_0)
	{
		control_0.AutoSize = bool_0;
	}

	static Font smethod_567(string string_0, float float_0)
	{
		return new Font(string_0, float_0);
	}

	static void smethod_568(Control control_0, Font font_0)
	{
		control_0.Font = font_0;
	}

	static RuntimeTypeHandle smethod_569(Type type_0)
	{
		return type_0.TypeHandle;
	}

	static void smethod_570(RuntimeTypeHandle runtimeTypeHandle_0)
	{
		RuntimeHelpers.RunClassConstructor(runtimeTypeHandle_0);
	}

	static string smethod_571(object object_0, object object_1, object object_2)
	{
		return string.Concat(object_0, object_1, object_2);
	}

	static string smethod_572(IntPtr intptr_0, int int_0)
	{
		return Marshal.PtrToStringUni(intptr_0, int_0);
	}

	static string smethod_573(string string_0)
	{
		return string_0.ToLowerInvariant();
	}

	static ResourceManager smethod_574(string string_0, Assembly assembly_0)
	{
		return new ResourceManager(string_0, assembly_0);
	}

	static bool smethod_575(object object_0, object object_1)
	{
		return object_0.Equals(object_1);
	}

	static bool smethod_576(string string_0, string string_1)
	{
		return string_0.EndsWith(string_1);
	}

	static string smethod_577(string string_0, int int_0, int int_1)
	{
		return string_0.Substring(int_0, int_1);
	}

	static Int64Converter smethod_578()
	{
		return new Int64Converter();
	}

	static object smethod_579(TypeConverter typeConverter_0, string string_0)
	{
		return typeConverter_0.ConvertFromString(string_0);
	}

	static bool smethod_580(string string_0, string string_1)
	{
		return string_0.StartsWith(string_1);
	}

	static string smethod_581(string string_0, int int_0)
	{
		return string_0.Substring(int_0);
	}

	static string smethod_582()
	{
		return Path.GetTempPath();
	}

	static string smethod_583(string string_0, string string_1, string string_2)
	{
		return string_0.Replace(string_1, string_2);
	}

	static string smethod_584(string string_0, string string_1)
	{
		return Path.Combine(string_0, string_1);
	}

	static bool smethod_585(string string_0)
	{
		return File.Exists(string_0);
	}

	static bool smethod_586(string string_0, string string_1, StringComparison stringComparison_0)
	{
		return string_0.EndsWith(string_1, stringComparison_0);
	}

	static bool smethod_587(string string_0, string string_1, StringComparison stringComparison_0)
	{
		return string_0.Equals(string_1, stringComparison_0);
	}

	static ObjectDisposedException smethod_588(string string_0, string string_1)
	{
		return new ObjectDisposedException(string_0, string_1);
	}

	static object smethod_589(Control control_0, Delegate delegate_0)
	{
		return control_0.Invoke(delegate_0);
	}

	static void smethod_590(BinaryWriter binaryWriter_0, ushort ushort_0)
	{
		binaryWriter_0.Write(ushort_0);
	}

	static ulong smethod_591(BinaryReader binaryReader_0)
	{
		return binaryReader_0.ReadUInt64();
	}

	static void smethod_592(BinaryWriter binaryWriter_0, ulong ulong_0)
	{
		binaryWriter_0.Write(ulong_0);
	}

	static int smethod_593(int int_0, int int_1)
	{
		return Math.Min(int_0, int_1);
	}

	static void smethod_594(object object_0)
	{
		Monitor.Enter(object_0);
	}

	static void smethod_595(object object_0)
	{
		Monitor.Exit(object_0);
	}

	static string smethod_596(string[] string_0)
	{
		return string.Concat(string_0);
	}

	static void smethod_597(Array array_0)
	{
		Array.Reverse(array_0);
	}

	static string smethod_598(string string_0, int int_0, string string_1)
	{
		return string_0.Insert(int_0, string_1);
	}

	static StringBuilder smethod_599()
	{
		return new StringBuilder();
	}

	static bool smethod_600()
	{
		return NetworkInterface.GetIsNetworkAvailable();
	}

	static string smethod_601(WebClient webClient_0, string string_0)
	{
		return webClient_0.DownloadString(string_0);
	}

	static Assembly smethod_602()
	{
		return Assembly.GetExecutingAssembly();
	}

	static bool smethod_603(string string_0, string string_1)
	{
		return string_0 != string_1;
	}

	static bool smethod_604(string string_0, string string_1)
	{
		return string_0 == string_1;
	}

	static int smethod_605(byte[] byte_0, int int_0)
	{
		return BitConverter.ToInt32(byte_0, int_0);
	}

	static DESCryptoServiceProvider smethod_606()
	{
		return new DESCryptoServiceProvider();
	}

	static ICryptoTransform smethod_607(SymmetricAlgorithm symmetricAlgorithm_0, byte[] byte_0, byte[] byte_1)
	{
		return symmetricAlgorithm_0.CreateEncryptor(byte_0, byte_1);
	}

	static ICryptoTransform smethod_608(SymmetricAlgorithm symmetricAlgorithm_0, byte[] byte_0, byte[] byte_1)
	{
		return symmetricAlgorithm_0.CreateDecryptor(byte_0, byte_1);
	}

	static string smethod_609(string string_0, object object_0)
	{
		return string.Format(string_0, object_0);
	}

	static IntPtr smethod_610(IntPtr intptr_0)
	{
		return Marshal.ReadIntPtr(intptr_0);
	}

	static IntPtr smethod_611(IntPtr intptr_0, int int_0)
	{
		return Marshal.ReadIntPtr(intptr_0, int_0);
	}

	static void smethod_612(IntPtr intptr_0, byte[] byte_0, int int_0, int int_1)
	{
		Marshal.Copy(intptr_0, byte_0, int_0, int_1);
	}

	static Delegate smethod_613(IntPtr intptr_0, Type type_0)
	{
		return Marshal.GetDelegateForFunctionPointer(intptr_0, type_0);
	}

	static void smethod_614(Array array_0, RuntimeFieldHandle runtimeFieldHandle_0)
	{
		RuntimeHelpers.InitializeArray(array_0, runtimeFieldHandle_0);
	}

	static IAsyncResult smethod_615(Control control_0, Delegate delegate_0)
	{
		return control_0.BeginInvoke(delegate_0);
	}

	static void smethod_616(int int_0)
	{
		Thread.Sleep(int_0);
	}

	static Win32Exception smethod_617(int int_0)
	{
		return new Win32Exception(int_0);
	}

	static string smethod_618(Exception exception_0)
	{
		return exception_0.Message;
	}

	static string smethod_619(string string_0)
	{
		return Path.GetFileNameWithoutExtension(string_0);
	}

	static string smethod_620(string string_0)
	{
		return Path.GetExtension(string_0);
	}

	static string smethod_621(object[] object_0)
	{
		return string.Concat(object_0);
	}

	static void smethod_622(string string_0, string string_1)
	{
		File.Copy(string_0, string_1);
	}

	static object smethod_623(Type type_0, object[] object_0)
	{
		return Activator.CreateInstance(type_0, object_0);
	}

	static Exception smethod_624(string string_0)
	{
		return new Exception(string_0);
	}

	static FileVersionInfo smethod_625(string string_0)
	{
		return FileVersionInfo.GetVersionInfo(string_0);
	}

	static string smethod_626(FileVersionInfo fileVersionInfo_0)
	{
		return fileVersionInfo_0.CompanyName;
	}

	static CheckBox smethod_627()
	{
		return new CheckBox();
	}

	static bool smethod_628(CheckBox checkBox_0)
	{
		return checkBox_0.Checked;
	}

	static bool smethod_629(string string_0, string string_1, StringComparison stringComparison_0)
	{
		return string_0.StartsWith(string_1, stringComparison_0);
	}

	static Process smethod_630(string string_0)
	{
		return Process.Start(string_0);
	}

	static bool smethod_631(Type type_0, Type type_1)
	{
		return type_0.IsSubclassOf(type_1);
	}

	static ArgumentOutOfRangeException smethod_632()
	{
		return new ArgumentOutOfRangeException();
	}

	static void smethod_633(ListControl listControl_0, int int_0)
	{
		listControl_0.SelectedIndex = int_0;
	}

	static void smethod_634(Control control_0, Color color_0)
	{
		control_0.BackColor = color_0;
	}

	static void smethod_635(NumericUpDown numericUpDown_0, decimal decimal_0)
	{
		numericUpDown_0.Value = decimal_0;
	}

	static string smethod_636(string string_0)
	{
		return Environment.GetEnvironmentVariable(string_0);
	}

	static WindowsIdentity smethod_637()
	{
		return WindowsIdentity.GetCurrent();
	}

	static WindowsPrincipal smethod_638(WindowsIdentity windowsIdentity_0)
	{
		return new WindowsPrincipal(windowsIdentity_0);
	}

	static bool smethod_639(WindowsPrincipal windowsPrincipal_0, WindowsBuiltInRole windowsBuiltInRole_0)
	{
		return windowsPrincipal_0.IsInRole(windowsBuiltInRole_0);
	}

	static int smethod_640(string string_0)
	{
		return string_0.Length;
	}

	static char smethod_641(string string_0, int int_0)
	{
		return string_0[int_0];
	}

	static DynamicMethod smethod_642(string string_0, Type type_0, Type[] type_1, Type type_2)
	{
		return new DynamicMethod(string_0, type_0, type_1, type_2);
	}

	static ILGenerator smethod_643(DynamicMethod dynamicMethod_0)
	{
		return dynamicMethod_0.GetILGenerator();
	}

	static void smethod_644(ILGenerator ilgenerator_0, OpCode opCode_0, byte byte_0)
	{
		ilgenerator_0.Emit(opCode_0, byte_0);
	}

	static Delegate smethod_645(DynamicMethod dynamicMethod_0, Type type_0)
	{
		return dynamicMethod_0.CreateDelegate(type_0);
	}

	static void smethod_646(Random random_0, byte[] byte_0)
	{
		random_0.NextBytes(byte_0);
	}

	static void smethod_647(Control control_0, Color color_0)
	{
		control_0.ForeColor = color_0;
	}

	static short smethod_648(BinaryReader binaryReader_0)
	{
		return binaryReader_0.ReadInt16();
	}

	static int smethod_649(BinaryReader binaryReader_0)
	{
		return binaryReader_0.ReadInt32();
	}

	static SHA512 smethod_650()
	{
		return SHA512.Create();
	}

	static int smethod_651(HashAlgorithm hashAlgorithm_0, byte[] byte_0, int int_0, int int_1, byte[] byte_1, int int_2)
	{
		return hashAlgorithm_0.TransformBlock(byte_0, int_0, int_1, byte_1, int_2);
	}

	static byte[] smethod_652(HashAlgorithm hashAlgorithm_0, byte[] byte_0, int int_0, int int_1)
	{
		return hashAlgorithm_0.TransformFinalBlock(byte_0, int_0, int_1);
	}

	static byte[] smethod_653(HashAlgorithm hashAlgorithm_0)
	{
		return hashAlgorithm_0.Hash;
	}

	static NumericUpDown smethod_654()
	{
		return new NumericUpDown();
	}

	static Panel smethod_655()
	{
		return new Panel();
	}

	static ColorDialog smethod_656()
	{
		return new ColorDialog();
	}

	static FileStream smethod_657(string string_0)
	{
		return File.OpenWrite(string_0);
	}

	static PictureBox smethod_658()
	{
		return new PictureBox();
	}

	static LinkLabel smethod_659()
	{
		return new LinkLabel();
	}

	static void smethod_660(Panel panel_0, BorderStyle borderStyle_0)
	{
		panel_0.BorderStyle = borderStyle_0;
	}

	static string smethod_661(Assembly assembly_0)
	{
		return assembly_0.Location;
	}

	static Encoding smethod_662()
	{
		return Encoding.UTF8;
	}

	static string smethod_663(byte[] byte_0)
	{
		return Convert.ToBase64String(byte_0);
	}

	static char[] smethod_664(string string_0)
	{
		return string_0.ToCharArray();
	}

	static string smethod_665(char[] char_0)
	{
		return new string(char_0);
	}

	static void smethod_666(string string_0, string string_1, bool bool_0)
	{
		File.Copy(string_0, string_1, bool_0);
	}

	static AppDomain smethod_667()
	{
		return AppDomain.CurrentDomain;
	}

	static void smethod_668(AppDomain appDomain_0, ResolveEventHandler resolveEventHandler_0)
	{
		appDomain_0.AssemblyResolve += resolveEventHandler_0;
	}

	static int smethod_669(ListControl listControl_0)
	{
		return listControl_0.SelectedIndex;
	}

	static Color smethod_670(Control control_0)
	{
		return control_0.BackColor;
	}

	static decimal smethod_671(NumericUpDown numericUpDown_0)
	{
		return numericUpDown_0.Value;
	}

	static DataGridViewImageColumn smethod_672()
	{
		return new DataGridViewImageColumn();
	}

	static void smethod_673(DataGridView dataGridView_0, bool bool_0)
	{
		dataGridView_0.AllowUserToAddRows = bool_0;
	}

	static void smethod_674(DataGridView dataGridView_0, bool bool_0)
	{
		dataGridView_0.AllowUserToDeleteRows = bool_0;
	}

	static void smethod_675(DataGridView dataGridView_0, bool bool_0)
	{
		dataGridView_0.AllowUserToResizeColumns = bool_0;
	}

	static void smethod_676(DataGridView dataGridView_0, bool bool_0)
	{
		dataGridView_0.AllowUserToResizeRows = bool_0;
	}

	static void smethod_677(DataGridView dataGridView_0, Color color_0)
	{
		dataGridView_0.BackgroundColor = color_0;
	}

	static void smethod_678(DataGridView dataGridView_0, DataGridViewCellBorderStyle dataGridViewCellBorderStyle_0)
	{
		dataGridView_0.CellBorderStyle = dataGridViewCellBorderStyle_0;
	}

	static void smethod_679(DataGridView dataGridView_0, DataGridViewColumnHeadersHeightSizeMode dataGridViewColumnHeadersHeightSizeMode_0)
	{
		dataGridView_0.ColumnHeadersHeightSizeMode = dataGridViewColumnHeadersHeightSizeMode_0;
	}

	static void smethod_680(DataGridView dataGridView_0, bool bool_0)
	{
		dataGridView_0.ColumnHeadersVisible = bool_0;
	}

	static DataGridViewColumnCollection smethod_681(DataGridView dataGridView_0)
	{
		return dataGridView_0.Columns;
	}

	static void smethod_682(DataGridViewColumnCollection dataGridViewColumnCollection_0, DataGridViewColumn[] dataGridViewColumn_0)
	{
		dataGridViewColumnCollection_0.AddRange(dataGridViewColumn_0);
	}

	static void smethod_683(DataGridView dataGridView_0, DataGridViewEditMode dataGridViewEditMode_0)
	{
		dataGridView_0.EditMode = dataGridViewEditMode_0;
	}

	static CookieCollection smethod_684(HttpWebResponse httpWebResponse_0)
	{
		return httpWebResponse_0.Cookies;
	}

	static void smethod_685(CookieContainer cookieContainer_0, CookieCollection cookieCollection_0)
	{
		cookieContainer_0.Add(cookieCollection_0);
	}

	static ComboBox.ObjectCollection smethod_686(ComboBox comboBox_0)
	{
		return comboBox_0.Items;
	}

	static object smethod_687(ComboBox.ObjectCollection objectCollection_0, int int_0)
	{
		return objectCollection_0[int_0];
	}

	static Type smethod_688(Exception exception_0)
	{
		return exception_0.GetType();
	}

	static string smethod_689(Type type_0)
	{
		return type_0.FullName;
	}

	static string smethod_690(string string_0, string string_1, string string_2, string string_3)
	{
		return string_0 + string_1 + string_2 + string_3;
	}

	static Exception smethod_691(Exception exception_0)
	{
		return exception_0.InnerException;
	}

	static string smethod_692(string string_0)
	{
		return Path.GetFullPath(string_0);
	}

	static IEnumerator smethod_693(IEnumerable ienumerable_0)
	{
		return ienumerable_0.GetEnumerator();
	}

	static object smethod_694(IEnumerator ienumerator_0)
	{
		return ienumerator_0.Current;
	}

	static Exception smethod_695()
	{
		return new Exception();
	}

	static void smethod_696(DataGridViewCell dataGridViewCell_0, string string_0)
	{
		dataGridViewCell_0.ToolTipText = string_0;
	}

	static void smethod_697(Form form_0)
	{
		form_0.Close();
	}

	static DialogResult smethod_698(string string_0, string string_1, MessageBoxButtons messageBoxButtons_0, MessageBoxIcon messageBoxIcon_0)
	{
		return MessageBox.Show(string_0, string_1, messageBoxButtons_0, messageBoxIcon_0);
	}

	static void smethod_699(System.Windows.Forms.Timer timer_0)
	{
		timer_0.Start();
	}

	static byte[] smethod_700(string string_0)
	{
		return Convert.FromBase64String(string_0);
	}

	static void smethod_701(Stream stream_0, byte[] byte_0, int int_0, int int_1)
	{
		stream_0.Write(byte_0, int_0, int_1);
	}

	static Type smethod_702(object object_0)
	{
		return object_0.GetType();
	}

	static OperatingSystem smethod_703()
	{
		return Environment.OSVersion;
	}

	static PlatformID smethod_704(OperatingSystem operatingSystem_0)
	{
		return operatingSystem_0.Platform;
	}

	static IEnumerable<int> smethod_705(int int_0, int int_1)
	{
		return Enumerable.Range(int_0, int_1);
	}

	static Image smethod_706(Control control_0)
	{
		return control_0.BackgroundImage;
	}

	static void smethod_707(Control control_0, Image image_0)
	{
		control_0.BackgroundImage = image_0;
	}

	static void smethod_708(Image image_0)
	{
		image_0.Dispose();
	}

	static void smethod_709(Control control_0)
	{
		control_0.ResetText();
	}

	static Cursor smethod_710()
	{
		return Cursors.Default;
	}

	static void smethod_711(Control control_0, Cursor cursor_0)
	{
		control_0.Cursor = cursor_0;
	}

	static Cursor smethod_712()
	{
		return Cursors.Hand;
	}

	static string smethod_713(FileVersionInfo fileVersionInfo_0)
	{
		return fileVersionInfo_0.FileDescription;
	}

	static string smethod_714(Control control_0)
	{
		return control_0.Text;
	}

	static Container smethod_715()
	{
		return new Container();
	}

	static DataGridViewCellStyle smethod_716()
	{
		return new DataGridViewCellStyle();
	}

	static System.Windows.Forms.Timer smethod_717(IContainer icontainer_0)
	{
		return new System.Windows.Forms.Timer(icontainer_0);
	}

	static DataGridViewCheckBoxColumn smethod_718()
	{
		return new DataGridViewCheckBoxColumn();
	}

	static DataGridViewButtonColumn smethod_719()
	{
		return new DataGridViewButtonColumn();
	}

	static Assembly smethod_720()
	{
		return Assembly.GetCallingAssembly();
	}

	static FormatException smethod_721(string string_0)
	{
		return new FormatException(string_0);
	}

	static int smethod_722(Stream stream_0, byte[] byte_0, int int_0, int int_1)
	{
		return stream_0.Read(byte_0, int_0, int_1);
	}

	static byte[] smethod_723(ICryptoTransform icryptoTransform_0, byte[] byte_0, int int_0, int int_1)
	{
		return icryptoTransform_0.TransformFinalBlock(byte_0, int_0, int_1);
	}

	static void smethod_724(Stream stream_0)
	{
		stream_0.Close();
	}

	static TabControl smethod_725()
	{
		return new TabControl();
	}

	static TabPage smethod_726()
	{
		return new TabPage();
	}

	static void smethod_727(Control control_0, AnchorStyles anchorStyles_0)
	{
		control_0.Anchor = anchorStyles_0;
	}

	static Win32Exception smethod_728(string string_0)
	{
		return new Win32Exception(string_0);
	}

	static string smethod_729(ResolveEventArgs resolveEventArgs_0)
	{
		return resolveEventArgs_0.Name;
	}

	static string[] smethod_730(string string_0, char[] char_0)
	{
		return string_0.Split(char_0);
	}

	static int smethod_731(string string_0, char char_0)
	{
		return string_0.IndexOf(char_0);
	}

	static Stream smethod_732(Assembly assembly_0, string string_0)
	{
		return assembly_0.GetManifestResourceStream(string_0);
	}

	static Assembly smethod_733(byte[] byte_0)
	{
		return Assembly.Load(byte_0);
	}

	static DirectoryInfo smethod_734(string string_0)
	{
		return Directory.CreateDirectory(string_0);
	}

	static Assembly smethod_735(string string_0)
	{
		return Assembly.LoadFile(string_0);
	}

	static int smethod_736(ComboBox.ObjectCollection objectCollection_0)
	{
		return objectCollection_0.Count;
	}

	static byte[] smethod_737(float float_0)
	{
		return BitConverter.GetBytes(float_0);
	}

	static AccessViolationException smethod_738(string string_0, Exception exception_0)
	{
		return new AccessViolationException(string_0, exception_0);
	}

	static bool smethod_739(string string_0, string string_1)
	{
		return string_0.Contains(string_1);
	}

	static RijndaelManaged smethod_740()
	{
		return new RijndaelManaged();
	}

	static int smethod_741(Stream stream_0)
	{
		return stream_0.ReadByte();
	}

	static bool smethod_742(string string_0)
	{
		return Path.IsPathRooted(string_0);
	}

	static RegistryKey smethod_743(RegistryKey registryKey_0, string string_0)
	{
		return registryKey_0.OpenSubKey(string_0);
	}

	static string[] smethod_744(RegistryKey registryKey_0)
	{
		return registryKey_0.GetValueNames();
	}

	static object smethod_745(RegistryKey registryKey_0, string string_0)
	{
		return registryKey_0.GetValue(string_0);
	}

	static void smethod_746(RegistryKey registryKey_0)
	{
		registryKey_0.Close();
	}

	static string smethod_747()
	{
		return Environment.CurrentDirectory;
	}

	static ArgumentException smethod_748(string string_0, string string_1)
	{
		return new ArgumentException(string_0, string_1);
	}

	static byte[] smethod_749(double double_0)
	{
		return BitConverter.GetBytes(double_0);
	}

	static long smethod_750(byte[] byte_0, int int_0)
	{
		return BitConverter.ToInt64(byte_0, int_0);
	}
}
internal sealed class Class86 : Class85
{
	public Class86(GClass2 gclass2_1)
		: base(gclass2_1)
	{
	}

	void Class82.________________________________________()
	{
		if (method_2() == IntPtr.Zero && method_0() != -1)
		{
			method_3(Class171.OpenProcess(Class124.Enum32.flag_2 | Class124.Enum32.flag_3 | Class124.Enum32.flag_4 | Class124.Enum32.flag_5 | Class124.Enum32.flag_9, bool_0: false, method_0()));
		}
	}

	public override IntPtr vmethod_7(string string_0)
	{
		if (!smethod_7(string_0))
		{
			string_0 = smethod_8(string_0);
		}
		if (smethod_9(string_0))
		{
			if (method_8(method_19().method_0()))
			{
				GClass1 gClass = Class171.smethod_42(method_19())[Class178.smethod_0(8549)];
				if (gClass == null)
				{
					throw smethod_11(Class178.smethod_0(12731));
				}
				IntPtr intPtr = Class171.smethod_221(gClass, Class178.smethod_0(28220), bool_0: false);
				if (!(intPtr == IntPtr.Zero))
				{
					IntPtr intptr_ = (Class171.smethod_419(method_19()) ? Class171.smethod_195(this, intPtr, gClass) : Class171.smethod_330(intPtr, this, gClass));
					int int_;
					int int_2;
					IntPtr intptr_2 = method_24(intptr_, string_0, out int_, out int_2);
					IntPtr intPtr2 = Class171.smethod_316((Class83)this, intptr_2, IntPtr.Zero);
					if (intPtr2 == IntPtr.Zero)
					{
						vmethod_6(intptr_2);
						throw smethod_14(Class178.smethod_0(12914));
					}
					Class171.smethod_152((Class83)this, intPtr2, -1);
					if (Class171.smethod_297(method_19()))
					{
						vmethod_6(intptr_2);
						throw smethod_15(Class178.smethod_0(28330));
					}
					uint num = method_11<uint>(intptr_2.smethod_8(int_2));
					if (num != 0)
					{
						vmethod_6(intptr_2);
						throw new Exception(Class178.smethod_0(28411) + num.ToString(Class178.smethod_0(28492)) + Class178.smethod_0(3656), Class171.smethod_209(num, (Class84)this));
					}
					IntPtr result = (Class171.smethod_419(method_19()) ? ((IntPtr)method_11<uint>(intptr_2.smethod_8(int_))) : method_11<IntPtr>(intptr_2.smethod_8(int_)));
					vmethod_6(intptr_2);
					Class171.smethod_108((Class83)this, intPtr2);
					return result;
				}
				throw smethod_13(Class178.smethod_0(28237));
			}
			throw smethod_12(Class178.smethod_0(12662));
		}
		throw smethod_11(smethod_10(Class178.smethod_0(28151), string_0, Class178.smethod_0(3656)));
	}

	private IntPtr method_24(IntPtr intptr_1, string string_0, out int int_1, out int int_2)
	{
		IntPtr intPtr = Class171.smethod_174((Class82)this, 4096L, Class124.Enum34.flag_2);
		if (!(intPtr == IntPtr.Zero))
		{
			Class53 @class = new Class53();
			Class47 class2 = new Class47(@class, method_19());
			class2.method_1(bool_3: true);
			Class47 class47_ = class2;
			Class58 class58_ = Class171.smethod_48(@class);
			Class58 class58_2 = Class171.smethod_48(@class);
			Class58 class3 = Class171.smethod_48(@class);
			Class58 class4 = Class171.smethod_48(@class);
			Class58 class58_3 = Class171.smethod_48(@class);
			Class58 class58_4 = Class171.smethod_48(@class);
			Class171.smethod_15(class47_);
			if (!Class127.bool_7)
			{
				if (!Class127.bool_5)
				{
					if (!Class127.bool_2)
					{
						Class171.smethod_54(class47_, new Class57(intptr_1), CallingConvention.StdCall, new object[6]
						{
							0,
							IntPtr.Zero,
							IntPtr.Zero,
							Class171.smethod_84(class47_, class58_2),
							Class171.smethod_84(class47_, class58_),
							1
						});
					}
					else
					{
						Class171.smethod_54(class47_, new Class57(intptr_1), CallingConvention.StdCall, new object[6]
						{
							Class171.smethod_84(class47_, class58_2),
							Class171.smethod_84(class47_, class58_4),
							0,
							1,
							0,
							Class171.smethod_84(class47_, class3)
						});
					}
				}
				else
				{
					CallingConvention callingConvention_ = (Class127.bool_6 ? CallingConvention.FastCall : CallingConvention.StdCall);
					Class171.smethod_54(class47_, new Class57(intptr_1), callingConvention_, new object[6]
					{
						Class171.smethod_84(class47_, class58_2),
						Class171.smethod_84(class47_, class58_4),
						0,
						1,
						Class171.smethod_84(class47_, class3),
						Class171.smethod_84(class47_, class4)
					});
				}
			}
			else
			{
				Class171.smethod_54(class47_, new Class57(intptr_1), CallingConvention.FastCall, new object[5]
				{
					Class171.smethod_84(class47_, class58_2),
					Class171.smethod_84(class47_, class58_4),
					0,
					1,
					Class171.smethod_84(class47_, class4)
				});
			}
			if (Class171.smethod_419(method_19()))
			{
				@class.struct18_0.uint_2 |= 8u;
			}
			Class171.smethod_75(@class, Class171.smethod_125(class58_3, 0L), Class49.class63_37);
			if (Class127.bool_2)
			{
				int num = (Class171.smethod_419(method_19()) ? 24 : 48);
				Class63 class63_ = (Class171.smethod_419(method_19()) ? Class49.class63_38 : Class49.class63_54);
				Class171.smethod_421(@class, class63_, Class171.smethod_217(class47_, Class127.bool_7 ? class4 : class3, 0L));
				Class171.smethod_421(@class, class63_, Class171.smethod_410(class63_, (long)num, class47_));
				Class171.smethod_75(@class, Class171.smethod_217(class47_, class58_, 0L), class63_);
			}
			Class171.smethod_222(class47_, -1);
			Class171.smethod_223(class47_);
			Class171.smethod_36(@class, class58_);
			int_1 = Class171.smethod_247(@class);
			Class171.smethod_331(class47_);
			Class171.smethod_223(class47_);
			Class171.smethod_36(@class, class58_3);
			int_2 = Class171.smethod_247(@class);
			Class171.smethod_431(@class, 0u);
			Class171.smethod_223(class47_);
			IntPtr intPtr2 = intPtr.smethod_8(Class171.smethod_247(@class));
			byte[] array = smethod_18(smethod_16(), smethod_17(string_0, Class178.smethod_0(12219)));
			Class171.smethod_315(@class, array);
			Class171.smethod_223(class47_);
			if (!Class127.bool_7)
			{
				if (Class127.bool_6)
				{
					Class171.smethod_36(@class, class58_4);
					Class171.smethod_331(class47_);
					Class171.smethod_331(class47_);
					Class171.smethod_331(class47_);
					Class171.smethod_281(class47_, intPtr2);
					Class171.smethod_331(class47_);
					Class171.smethod_331(class47_);
				}
				else if (Class127.bool_5)
				{
					Class171.smethod_36(@class, class58_4);
					Class171.smethod_331(class47_);
					Class171.smethod_281(class47_, intPtr2);
					Class171.smethod_105((ushort)1, @class);
				}
				else if (Class127.bool_2)
				{
					string string_ = smethod_20(new string[8]
					{
						smethod_19(method_19().method_4()),
						Class178.smethod_0(28566),
						Class127.string_1,
						Class178.smethod_0(28566),
						Class127.string_3,
						Class178.smethod_0(28566),
						Class127.string_0,
						Class178.smethod_0(12219)
					});
					Class171.smethod_223(class47_);
					IntPtr intPtr3 = intPtr.smethod_8(Class171.smethod_247(@class));
					byte[] array2 = smethod_18(smethod_16(), string_);
					Class171.smethod_315(@class, array2);
					Class171.smethod_223(class47_);
					Class171.smethod_36(@class, class58_4);
					Class171.smethod_52(@class, (ushort)(array2.Length - 2));
					Class171.smethod_52(@class, (ushort)array2.Length);
					Class171.smethod_223(class47_);
					Class171.smethod_281(class47_, intPtr3);
				}
			}
			else if (Class127.bool_8)
			{
				Class171.smethod_36(@class, class58_4);
				Class171.smethod_36(@class, class58_4);
				Class171.smethod_331(class47_);
				Class171.smethod_331(class47_);
				Class171.smethod_331(class47_);
				Class171.smethod_331(class47_);
				Class171.smethod_281(class47_, intPtr2);
				for (int i = 0; i < 7; i++)
				{
					Class171.smethod_331(class47_);
				}
				for (int j = 0; j < 8; j++)
				{
					Class171.smethod_431(@class, 0u);
				}
			}
			else
			{
				Class171.smethod_36(@class, class58_4);
				Class171.smethod_331(class47_);
				Class171.smethod_331(class47_);
				Class171.smethod_331(class47_);
				Class171.smethod_281(class47_, intPtr2);
				for (int k = 0; k < 7; k++)
				{
					Class171.smethod_331(class47_);
				}
				for (int l = 0; l < 8; l++)
				{
					Class171.smethod_431(@class, 0u);
				}
			}
			if (Class127.bool_5)
			{
				Class171.smethod_223(class47_);
				Class171.smethod_36(@class, class4);
				Class171.smethod_281(class47_, (IntPtr)1);
				if (Class127.bool_7)
				{
					for (int m = 0; m < 6; m++)
					{
						Class171.smethod_331(class47_);
					}
				}
			}
			Class171.smethod_223(class47_);
			int num2 = Class171.smethod_247(@class);
			Class171.smethod_36(@class, class58_2);
			Class171.smethod_52(@class, (ushort)(array.Length - 2));
			Class171.smethod_52(@class, (ushort)array.Length);
			Class171.smethod_223(class47_);
			Class171.smethod_281(class47_, intPtr2);
			Class171.smethod_223(class47_);
			Class171.smethod_36(@class, class3);
			Class171.smethod_281(class47_, intPtr.smethod_8(num2));
			if (Class171.smethod_435(intPtr, @class, (Class84)this) == IntPtr.Zero)
			{
				vmethod_6(intPtr);
				throw smethod_21(Class178.smethod_0(28571));
			}
			return intPtr;
		}
		throw smethod_14(Class178.smethod_0(28497));
	}

	static bool smethod_7(string string_0)
	{
		return Path.IsPathRooted(string_0);
	}

	static string smethod_8(string string_0)
	{
		return Path.GetFullPath(string_0);
	}

	static bool smethod_9(string string_0)
	{
		return File.Exists(string_0);
	}

	static string smethod_10(string string_0, string string_1, string string_2)
	{
		return string_0 + string_1 + string_2;
	}

	static FileNotFoundException smethod_11(string string_0)
	{
		return new FileNotFoundException(string_0);
	}

	static UnauthorizedAccessException smethod_12(string string_0)
	{
		return new UnauthorizedAccessException(string_0);
	}

	static MissingMethodException smethod_13(string string_0)
	{
		return new MissingMethodException(string_0);
	}

	static AccessViolationException smethod_14(string string_0)
	{
		return new AccessViolationException(string_0);
	}

	static Exception smethod_15(string string_0)
	{
		return new Exception(string_0);
	}

	static Encoding smethod_16()
	{
		return Encoding.Unicode;
	}

	static string smethod_17(string string_0, string string_1)
	{
		return string_0 + string_1;
	}

	static byte[] smethod_18(Encoding encoding_0, string string_0)
	{
		return encoding_0.GetBytes(string_0);
	}

	static string smethod_19(string string_0)
	{
		return Path.GetDirectoryName(string_0);
	}

	static string smethod_20(string[] string_0)
	{
		return string.Concat(string_0);
	}

	static InvalidOperationException smethod_21(string string_0)
	{
		return new InvalidOperationException(string_0);
	}
}
internal abstract class Class85 : Class84
{
	protected Class85(GClass2 gclass2_1)
		: base(gclass2_1)
	{
	}

	public abstract IntPtr vmethod_7(string string_0);
}
internal sealed class Class91 : Class84
{
	public Class91(GClass2 gclass2_1)
		: base(gclass2_1)
	{
		method_8(gclass2_1.method_0());
	}

	void Class82.________________________________________()
	{
		if (method_2() == IntPtr.Zero && method_0() != -1)
		{
			method_3(Class171.OpenProcess(Class124.Enum32.flag_2 | Class124.Enum32.flag_3 | Class124.Enum32.flag_4 | Class124.Enum32.flag_5 | Class124.Enum32.flag_9, bool_0: false, method_0()));
		}
	}
}
internal sealed class Class87 : Class85
{
	public Class87(GClass2 gclass2_1)
		: base(gclass2_1)
	{
	}

	void Class82.________________________________________()
	{
		if (method_2() == IntPtr.Zero && method_0() != -1)
		{
			method_3(Class171.OpenProcess(Class124.Enum32.flag_2 | Class124.Enum32.flag_3 | Class124.Enum32.flag_4 | Class124.Enum32.flag_5 | Class124.Enum32.flag_9, bool_0: false, method_0()));
		}
	}

	public override IntPtr vmethod_7(string string_0)
	{
		if (!method_8(method_19().method_0()))
		{
			throw smethod_7(Class178.smethod_0(12662));
		}
		IntPtr intPtr = Class171.smethod_221(Class171.smethod_42(method_19())[Class178.smethod_0(8503)] ?? throw smethod_8(Class178.smethod_0(28636)), Class178.smethod_0(28709), bool_0: false);
		if (!(intPtr == IntPtr.Zero))
		{
			byte[] array = smethod_12(smethod_10(), smethod_11(string_0, Class178.smethod_0(12219)));
			IntPtr intPtr2 = Class171.smethod_174((Class82)this, (long)array.Length, Class124.Enum34.flag_6);
			if (!(intPtr2 == IntPtr.Zero))
			{
				if (!method_16(intPtr2, array))
				{
					throw smethod_13(Class178.smethod_0(28892));
				}
				IntPtr intPtr3 = Class171.smethod_316((Class83)this, intPtr, intPtr2);
				if (intPtr3 == IntPtr.Zero)
				{
					vmethod_6(intPtr2);
					throw smethod_13(Class178.smethod_0(12914));
				}
				Class171.smethod_152((Class83)this, intPtr3, -1);
				vmethod_6(intPtr2);
				Class171.smethod_108((Class83)this, intPtr3);
				return Class171.smethod_42(method_19()).method_0(smethod_14(string_0));
			}
			throw smethod_13(Class178.smethod_0(28823));
		}
		throw smethod_9(Class178.smethod_0(28726));
	}

	static UnauthorizedAccessException smethod_7(string string_0)
	{
		return new UnauthorizedAccessException(string_0);
	}

	static FileNotFoundException smethod_8(string string_0)
	{
		return new FileNotFoundException(string_0);
	}

	static MissingMethodException smethod_9(string string_0)
	{
		return new MissingMethodException(string_0);
	}

	static Encoding smethod_10()
	{
		return Encoding.Unicode;
	}

	static string smethod_11(string string_0, string string_1)
	{
		return string_0 + string_1;
	}

	static byte[] smethod_12(Encoding encoding_0, string string_0)
	{
		return encoding_0.GetBytes(string_0);
	}

	static AccessViolationException smethod_13(string string_0)
	{
		return new AccessViolationException(string_0);
	}

	static string smethod_14(string string_0)
	{
		return Path.GetFileName(string_0);
	}
}
internal sealed class Class88 : Class85
{
	public Class88(GClass2 gclass2_1)
		: base(gclass2_1)
	{
	}

	void Class82.________________________________________()
	{
		if (method_2() == IntPtr.Zero && method_0() != -1)
		{
			method_3(Class171.OpenProcess(Class124.Enum32.flag_2 | Class124.Enum32.flag_3 | Class124.Enum32.flag_4 | Class124.Enum32.flag_5 | Class124.Enum32.flag_9, bool_0: false, method_0()));
		}
	}

	public override IntPtr vmethod_7(string string_0)
	{
		if (!smethod_7(string_0))
		{
			string_0 = smethod_8(string_0);
		}
		if (smethod_9(string_0))
		{
			if (!method_8(method_19().method_0()))
			{
				throw smethod_12(Class178.smethod_0(12662));
			}
			IntPtr intPtr = Class171.smethod_221(Class171.smethod_42(method_19())[Class178.smethod_0(8549)] ?? throw smethod_11(Class178.smethod_0(12731)), Class178.smethod_0(28220), bool_0: false);
			if (intPtr == IntPtr.Zero)
			{
				throw smethod_13(Class178.smethod_0(28237));
			}
			int int_;
			int int_2;
			IntPtr intptr_ = method_24(intPtr, string_0, out int_, out int_2);
			IntPtr intPtr2 = Class171.smethod_316((Class83)this, intptr_, IntPtr.Zero);
			if (!(intPtr2 == IntPtr.Zero))
			{
				Class171.smethod_152((Class83)this, intPtr2, -1);
				if (!Class171.smethod_297(method_19()))
				{
					uint num = method_11<uint>(intptr_.smethod_8(int_2));
					if (num != 0)
					{
						vmethod_6(intptr_);
						throw new Exception(Class178.smethod_0(28411) + num.ToString(Class178.smethod_0(28492)) + Class178.smethod_0(3656), Class171.smethod_209(num, (Class84)this));
					}
					IntPtr result = (Class171.smethod_419(method_19()) ? ((IntPtr)method_11<uint>(intptr_.smethod_8(int_))) : method_11<IntPtr>(intptr_.smethod_8(int_)));
					vmethod_6(intptr_);
					Class171.smethod_108((Class83)this, intPtr2);
					return result;
				}
				vmethod_6(intptr_);
				throw smethod_15(Class178.smethod_0(28330));
			}
			vmethod_6(intptr_);
			throw smethod_14(Class178.smethod_0(12914));
		}
		throw smethod_11(smethod_10(Class178.smethod_0(28151), string_0, Class178.smethod_0(3656)));
	}

	private IntPtr method_24(IntPtr intptr_1, string string_0, out int int_1, out int int_2)
	{
		IntPtr intPtr = Class171.smethod_174((Class82)this, 4096L, Class124.Enum34.flag_2);
		if (intPtr == IntPtr.Zero)
		{
			throw smethod_14(Class178.smethod_0(28957));
		}
		Class53 @class = new Class53();
		Class47 class2 = new Class47(@class, method_19());
		class2.method_1(bool_3: true);
		Class47 class47_ = class2;
		Class58 class58_ = Class171.smethod_48(@class);
		Class58 class58_2 = Class171.smethod_48(@class);
		Class58 class58_3 = Class171.smethod_48(@class);
		Class171.smethod_15(class47_);
		Class171.smethod_54(class47_, new Class57(intptr_1), CallingConvention.StdCall, new object[4]
		{
			IntPtr.Zero,
			IntPtr.Zero,
			Class171.smethod_84(class47_, class58_2),
			Class171.smethod_84(class47_, class58_)
		});
		if (Class171.smethod_419(method_19()))
		{
			@class.struct18_0.uint_2 |= 8u;
		}
		Class171.smethod_75(@class, Class171.smethod_125(class58_3, 0L), Class49.class63_37);
		Class171.smethod_222(class47_, -1);
		Class171.smethod_223(class47_);
		Class171.smethod_36(@class, class58_);
		int_1 = Class171.smethod_247(@class);
		Class171.smethod_331(class47_);
		Class171.smethod_223(class47_);
		Class171.smethod_36(@class, class58_3);
		int_2 = Class171.smethod_247(@class);
		Class171.smethod_431(@class, 0u);
		Class171.smethod_223(class47_);
		IntPtr intPtr2 = intPtr.smethod_8(Class171.smethod_247(@class));
		byte[] array = smethod_18(smethod_16(), smethod_17(string_0, Class178.smethod_0(12219)));
		Class171.smethod_315(@class, array);
		Class171.smethod_223(class47_);
		Class171.smethod_36(@class, class58_2);
		Class171.smethod_52(@class, (ushort)(array.Length - 2));
		Class171.smethod_52(@class, (ushort)array.Length);
		Class171.smethod_223(class47_);
		Class171.smethod_281(class47_, intPtr2);
		if (Class171.smethod_435(intPtr, @class, (Class84)this) == IntPtr.Zero)
		{
			vmethod_6(intPtr);
			throw smethod_19(Class178.smethod_0(28571));
		}
		return intPtr;
	}

	static bool smethod_7(string string_0)
	{
		return Path.IsPathRooted(string_0);
	}

	static string smethod_8(string string_0)
	{
		return Path.GetFullPath(string_0);
	}

	static bool smethod_9(string string_0)
	{
		return File.Exists(string_0);
	}

	static string smethod_10(string string_0, string string_1, string string_2)
	{
		return string_0 + string_1 + string_2;
	}

	static FileNotFoundException smethod_11(string string_0)
	{
		return new FileNotFoundException(string_0);
	}

	static UnauthorizedAccessException smethod_12(string string_0)
	{
		return new UnauthorizedAccessException(string_0);
	}

	static MissingMethodException smethod_13(string string_0)
	{
		return new MissingMethodException(string_0);
	}

	static AccessViolationException smethod_14(string string_0)
	{
		return new AccessViolationException(string_0);
	}

	static Exception smethod_15(string string_0)
	{
		return new Exception(string_0);
	}

	static Encoding smethod_16()
	{
		return Encoding.Unicode;
	}

	static string smethod_17(string string_0, string string_1)
	{
		return string_0 + string_1;
	}

	static byte[] smethod_18(Encoding encoding_0, string string_0)
	{
		return encoding_0.GetBytes(string_0);
	}

	static InvalidOperationException smethod_19(string string_0)
	{
		return new InvalidOperationException(string_0);
	}
}
internal sealed class Class89 : Class85
{
	[Flags]
	internal enum Enum44
	{
		flag_0 = 1,
		flag_1 = 2,
		flag_2 = 4,
		flag_3 = 8,
		flag_4 = 0x10,
		flag_5 = 0x20,
		flag_6 = 0x40,
		flag_7 = 0x80
	}

	internal sealed class Class172
	{
		[CompilerGenerated]
		private Class154 class154_0;

		[CompilerGenerated]
		private IntPtr intptr_0;

		[CompilerGenerated]
		private string string_0;

		[CompilerGenerated]
		private string string_1;

		[CompilerGenerated]
		private Enum44 enum44_0;

		[CompilerGenerated]
		private IntPtr intptr_1;

		[CompilerGenerated]
		private IntPtr intptr_2;

		[CompilerGenerated]
		private List<int> list_0;

		[SpecialName]
		[CompilerGenerated]
		public Class154 method_0()
		{
			return class154_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_1(Class154 class154_1)
		{
			class154_0 = class154_1;
		}

		[SpecialName]
		[CompilerGenerated]
		public IntPtr method_2()
		{
			return intptr_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_3(IntPtr intptr_3)
		{
			intptr_0 = intptr_3;
		}

		[SpecialName]
		[CompilerGenerated]
		public string method_4()
		{
			return string_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_5(string string_2)
		{
			string_0 = string_2;
		}

		[SpecialName]
		[CompilerGenerated]
		public string method_6()
		{
			return string_1;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_7(string string_2)
		{
			string_1 = string_2;
		}

		[SpecialName]
		[CompilerGenerated]
		public Enum44 method_8()
		{
			return enum44_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_9(Enum44 enum44_1)
		{
			enum44_0 = enum44_1;
		}

		[SpecialName]
		[CompilerGenerated]
		public IntPtr method_10()
		{
			return intptr_1;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_11(IntPtr intptr_3)
		{
			intptr_1 = intptr_3;
		}

		[SpecialName]
		[CompilerGenerated]
		public IntPtr method_12()
		{
			return intptr_2;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_13(IntPtr intptr_3)
		{
			intptr_2 = intptr_3;
		}

		[SpecialName]
		[CompilerGenerated]
		public List<int> method_14()
		{
			return list_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public void method_15(List<int> list_1)
		{
			list_0 = list_1;
		}

		public Class172()
		{
			IntPtr intptr_;
			method_13(intptr_ = Class124.intptr_0);
			method_11(intptr_);
			method_15(new List<int>());
		}
	}

	[CompilerGenerated]
	private bool bool_2;

	[CompilerGenerated]
	private bool bool_3;

	[CompilerGenerated]
	private bool bool_4;

	[CompilerGenerated]
	private bool bool_5;

	[CompilerGenerated]
	private bool bool_6;

	[CompilerGenerated]
	private Exception exception_0;

	private static readonly Class124.Enum34[][][] enum34_0 = new Class124.Enum34[2][][]
	{
		new Class124.Enum34[2][]
		{
			new Class124.Enum34[2]
			{
				Class124.Enum34.flag_4,
				Class124.Enum34.flag_7
			},
			new Class124.Enum34[2]
			{
				Class124.Enum34.flag_5,
				Class124.Enum34.flag_6
			}
		},
		new Class124.Enum34[2][]
		{
			new Class124.Enum34[2]
			{
				Class124.Enum34.flag_0,
				Class124.Enum34.flag_3
			},
			new Class124.Enum34[2]
			{
				Class124.Enum34.flag_1,
				Class124.Enum34.flag_2
			}
		}
	};

	private List<Class172> list_0 = new List<Class172>();

	public Class89(GClass2 gclass2_1)
		: base(gclass2_1)
	{
	}

	[SpecialName]
	[CompilerGenerated]
	public bool method_24()
	{
		return bool_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_25(bool bool_7)
	{
		bool_2 = bool_7;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool method_26()
	{
		return bool_3;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_27(bool bool_7)
	{
		bool_3 = bool_7;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool method_28()
	{
		return bool_4;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_29(bool bool_7)
	{
		bool_4 = bool_7;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool method_30()
	{
		return bool_5;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_31(bool bool_7)
	{
		bool_5 = bool_7;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool method_32()
	{
		return bool_6;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_33(bool bool_7)
	{
		bool_6 = bool_7;
	}

	[SpecialName]
	[CompilerGenerated]
	public Exception method_34()
	{
		return exception_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public void method_35(Exception exception_1)
	{
		exception_0 = exception_1;
	}

	void Class82.________________________________________()
	{
		if (method_2() == IntPtr.Zero && method_0() != -1)
		{
			method_3(Class171.OpenProcess(Class124.Enum32.flag_2 | Class124.Enum32.flag_3 | Class124.Enum32.flag_4 | Class124.Enum32.flag_5 | Class124.Enum32.flag_9, bool_0: false, method_0()));
		}
	}

	public override IntPtr vmethod_7(string string_0)
	{
		method_35(null);
		if (!smethod_8(string_0))
		{
			string_0 = smethod_9(string_0);
		}
		Enum44 enum44_ = Class171.smethod_203(this);
		return method_36(string_0, enum44_);
	}

	internal IntPtr method_36(string string_0, Enum44 enum44_0)
	{
		if (!smethod_10(string_0))
		{
			Class171.smethod_254(this);
			throw smethod_12(smethod_11(Class178.smethod_0(28151), string_0, Class178.smethod_0(3656)));
		}
		if (!method_8(method_19().method_0()))
		{
			Class171.smethod_254(this);
			throw smethod_13(Class178.smethod_0(12662));
		}
		if (!method_19().method_8())
		{
			enum44_0 |= Enum44.flag_1;
		}
		IntPtr intPtr = method_38(string_0, enum44_0);
		if (!(intPtr == IntPtr.Zero))
		{
			foreach (Class172 item in list_0)
			{
				if (method_37(item, 1u))
				{
					if (method_26())
					{
						uint num = item.method_0().method_6().method_3()
							.imethod_31();
						if (!vmethod_5(item.method_2(), num, Class124.Enum28.const_1))
						{
							method_14(item.method_2(), num, Class124.Enum34.flag_4);
						}
						Class171.smethod_363(item);
					}
					else
					{
						Class171.smethod_363(item);
					}
					continue;
				}
				Class171.smethod_363(item);
				return IntPtr.Zero;
			}
			list_0.Clear();
			return intPtr;
		}
		Class171.smethod_254(this);
		return IntPtr.Zero;
	}

	private bool method_37(Class172 class172_0, uint uint_0)
	{
		GClass1 gClass = Class171.smethod_42(method_19())[Class178.smethod_0(8549)];
		if (gClass != null)
		{
			IntPtr intPtr = Class171.smethod_221(gClass, Class178.smethod_0(29026), bool_0: false);
			IntPtr intPtr2 = Class171.smethod_221(gClass, Class178.smethod_0(29067), bool_0: false);
			Class53 @class = new Class53();
			Class47 class47_ = new Class47(@class, method_19());
			Class58 class58_ = Class171.smethod_48(@class);
			Class63 class2 = (Class171.smethod_419(method_19()) ? Class49.class63_37 : Class49.class63_53);
			Class171.smethod_15(class47_);
			if (class172_0.method_12() != Class124.intptr_0)
			{
				Class171.smethod_54(class47_, new Class57(intPtr), CallingConvention.StdCall, new object[3]
				{
					IntPtr.Zero,
					class172_0.method_12(),
					Class171.smethod_84(class47_, class58_)
				});
			}
			uint num = class172_0.method_0().method_6().method_3()
				.imethod_11();
			if (uint_0 == 1 || uint_0 == 2)
			{
				foreach (int item in class172_0.method_14())
				{
					Class171.smethod_54(class47_, new Class57(class172_0.method_2().smethod_8(item)), CallingConvention.StdCall, new object[3]
					{
						class172_0.method_2(),
						uint_0,
						IntPtr.Zero
					});
				}
				if (num != 0)
				{
					Class171.smethod_54(class47_, new Class57(class172_0.method_2().smethod_9(num)), CallingConvention.StdCall, new object[3]
					{
						class172_0.method_2(),
						uint_0,
						IntPtr.Zero
					});
				}
			}
			else
			{
				if (num != 0)
				{
					Class171.smethod_54(class47_, new Class57(class172_0.method_2().smethod_9(num)), CallingConvention.StdCall, new object[3]
					{
						class172_0.method_2(),
						uint_0,
						IntPtr.Zero
					});
				}
				foreach (int item2 in class172_0.method_14())
				{
					Class171.smethod_54(class47_, new Class57(class172_0.method_2().smethod_8(item2)), CallingConvention.StdCall, new object[3]
					{
						class172_0.method_2(),
						uint_0,
						IntPtr.Zero
					});
				}
			}
			if (class172_0.method_12() != Class124.intptr_0)
			{
				Class171.smethod_421(@class, class2, Class171.smethod_217(class47_, class58_, 0L));
				Class171.smethod_54(class47_, new Class57(intPtr2), CallingConvention.StdCall, new object[2]
				{
					IntPtr.Zero,
					class2
				});
			}
			Class171.smethod_222(class47_, -1);
			Class171.smethod_223(class47_);
			Class171.smethod_36(@class, class58_);
			Class171.smethod_331(class47_);
			if (!Class171.smethod_234(@class, (Class84)this))
			{
				return Class171.smethod_127(this, (Exception)smethod_14(Class178.smethod_0(29108)));
			}
			return true;
		}
		return Class171.smethod_127(this, (Exception)smethod_12(Class178.smethod_0(12731)));
	}

	private IntPtr method_38(string string_0, Enum44 enum44_0)
	{
		Class172 @class = new Class172();
		@class.method_5(string_0);
		@class.method_7(smethod_15(string_0));
		@class.method_9(enum44_0);
		@class.method_3(Class171.smethod_42(method_19()).method_0(string_0));
		Class172 class2 = @class;
		if (class2.method_2() != IntPtr.Zero)
		{
			return class2.method_2();
		}
		try
		{
			class2.method_1(Class171.smethod_81(Enum39.const_0, string_0));
			if (class2.method_0() == null)
			{
				return IntPtr.Zero;
			}
		}
		catch (Exception)
		{
			return IntPtr.Zero;
		}
		class2.method_3(method_15((IntPtr)(long)class2.method_0().method_6().method_3()
			.imethod_17(), class2.method_0().method_6().method_3()
			.imethod_29(), Class124.Enum34.flag_2));
		if (class2.method_2() == IntPtr.Zero)
		{
			return IntPtr.Zero;
		}
		Class154 class3 = class2.method_0();
		IntPtr intPtr = class2.method_2();
		Class171.smethod_237(this, class2);
		if ((enum44_0 & Enum44.flag_6) == 0 && !Class171.smethod_26(this, class2))
		{
			Class171.smethod_363(class2);
			vmethod_6(class2.method_2());
			return IntPtr.Zero;
		}
		if (method_44(class2) && method_43(class2))
		{
			Class171.smethod_261(Class171.smethod_42(method_19()), class3, intPtr, Class171.smethod_419(method_19()));
			if (method_42(class2, class3.method_10()))
			{
				if ((enum44_0 & Enum44.flag_7) == 0 && class3.method_12() != null && !method_42(class2, class3.method_12()))
				{
					Class171.smethod_278(intPtr, Class171.smethod_42(method_19()));
					Class171.smethod_363(class2);
					vmethod_6(class2.method_2());
					return IntPtr.Zero;
				}
				if (!method_41(class2))
				{
					Class171.smethod_278(intPtr, Class171.smethod_42(method_19()));
					Class171.smethod_363(class2);
					vmethod_6(class2.method_2());
					return IntPtr.Zero;
				}
				if ((enum44_0 & Enum44.flag_1) == 0 && !Class171.smethod_416(this, class2))
				{
					Class171.smethod_278(intPtr, Class171.smethod_42(method_19()));
					Class171.smethod_363(class2);
					vmethod_6(class2.method_2());
					return IntPtr.Zero;
				}
				method_39(class2);
				list_0.Add(class2);
				return class2.method_2();
			}
			Class171.smethod_278(intPtr, Class171.smethod_42(method_19()));
			Class171.smethod_363(class2);
			vmethod_6(class2.method_2());
			return IntPtr.Zero;
		}
		Class171.smethod_363(class2);
		vmethod_6(class2.method_2());
		return IntPtr.Zero;
	}

	private void method_39(Class172 class172_0)
	{
		if (class172_0.method_0().method_20() == null)
		{
			return;
		}
		foreach (ulong item2 in class172_0.method_0().method_20().list_0)
		{
			int item = (int)(item2 - class172_0.method_0().method_6().method_3()
				.imethod_17());
			class172_0.method_14().Add(item);
		}
	}

	internal bool method_40()
	{
		if (!Class127.bool_1)
		{
			return true;
		}
		GClass1 gClass = Class171.smethod_42(method_19())[Class178.smethod_0(8549)];
		if (gClass != null)
		{
			IntPtr intPtr = Class171.smethod_221(gClass, Class178.smethod_0(29169), bool_0: false);
			if (intPtr == IntPtr.Zero)
			{
				return Class171.smethod_127(this, (Exception)smethod_16(Class178.smethod_0(29182)));
			}
			byte[] byte_ = method_10<byte>(intPtr, 300);
			int num = Class171.smethod_412(byte_, Class178.smethod_0(29239), Class178.smethod_0(29260), 0);
			if (num != -1)
			{
				num += 2;
				int num2 = method_11<int>(intPtr.smethod_8(num));
				IntPtr intptr_ = intPtr.smethod_8(num + num2 + 4);
				byte_ = method_10<byte>(intptr_, 2);
				if (Class171.smethod_335(Class178.smethod_0(29350), 0, byte_))
				{
					byte_ = method_10<byte>(intptr_, 200);
					if ((num = Class171.smethod_373(byte_, Class178.smethod_0(29424), 0)) != -1)
					{
						if (num == 0)
						{
							return true;
						}
						byte_ = method_10<byte>(intptr_.smethod_8(num), 50);
						if ((num = Class171.smethod_412(byte_, Class178.smethod_0(29429), Class178.smethod_0(29438), 0)) == -1)
						{
							return Class171.smethod_127(this, (Exception)smethod_17(Class178.smethod_0(29443)));
						}
						ushort ushort_ = smethod_18(byte_, num + 1);
						if (!vmethod_3(intptr_, 5L, Class124.Enum34.flag_2, out var enum34_))
						{
							return Class171.smethod_127(this, (Exception)smethod_14(Class178.smethod_0(29512)));
						}
						byte[] array = new byte[5];
						smethod_19((Array)array, (RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/);
						byte[] array2 = array;
						smethod_21((Array)smethod_20(ushort_), 0, (Array)array2, 3, 2);
						bool flag = method_16(intptr_, array2);
						if (!(!method_14(intptr_, 5L, enum34_) && flag))
						{
							return true;
						}
						return Class171.smethod_127(this, (Exception)smethod_14(Class178.smethod_0(29589)));
					}
					return Class171.smethod_127(this, (Exception)smethod_17(Class178.smethod_0(29359)));
				}
				return Class171.smethod_127(this, (Exception)smethod_17(Class178.smethod_0(29359)));
			}
			return Class171.smethod_127(this, (Exception)smethod_17(Class178.smethod_0(29277)));
		}
		return Class171.smethod_127(this, (Exception)smethod_12(Class178.smethod_0(12731)));
	}

	private bool method_41(Class172 class172_0)
	{
		foreach (GClass5 item in class172_0.method_0().method_8())
		{
			IntPtr intptr_ = class172_0.method_2().smethod_9(item.method_4());
			if ((item.method_18() & Enum41.flag_28) == Enum41.flag_28)
			{
				vmethod_5(intptr_, item.method_2(), Class124.Enum28.const_0);
				continue;
			}
			bool flag = ((uint)item.method_18() & 0x80000000u) == 2147483648u;
			bool flag2 = (item.method_18() & Enum41.flag_33) == Enum41.flag_33;
			bool flag3 = (item.method_18() & Enum41.flag_32) == Enum41.flag_32;
			Class124.Enum34 @enum = enum34_0[flag3 ? 1 : 0][flag2 ? 1 : 0][flag ? 1 : 0];
			if ((item.method_18() & Enum41.flag_29) == Enum41.flag_29)
			{
				@enum |= Class124.Enum34.flag_9;
			}
			if (method_14(intptr_, item.method_2(), @enum))
			{
				continue;
			}
			return Class171.smethod_127(this, (Exception)smethod_14(Class178.smethod_0(29678)));
		}
		return true;
	}

	private bool method_42(Class172 class172_0, Class148 class148_0)
	{
		if (class148_0 == null)
		{
			return true;
		}
		int num = 0;
		while (true)
		{
			if (num < class148_0.list_0.Count)
			{
				Class160 @class = class148_0.list_0[num];
				string text = @class.method_12();
				IntPtr intPtr = Class171.smethod_67(class172_0, this, text);
				if (intPtr == IntPtr.Zero)
				{
					break;
				}
				GClass1 gClass = Class171.smethod_194(Class171.smethod_42(method_19()), intPtr);
				if (gClass != null)
				{
					IntPtr intptr_ = class172_0.method_2().smethod_9(@class.method_6());
					foreach (Class164 item in @class.method_8())
					{
						IntPtr intPtr2 = (item.method_7() ? Class171.smethod_243(gClass, item.method_2(), bool_0: false) : Class171.smethod_221(gClass, item.method_4(), bool_0: false));
						if (!(intPtr2 == IntPtr.Zero))
						{
							if (Class171.smethod_419(method_19()) ? method_13(intptr_, (uint)(int)intPtr2) : method_13(intptr_, intPtr2))
							{
								intptr_ = intptr_.smethod_8(Class171.smethod_73(method_19()));
								continue;
							}
							return Class171.smethod_127(this, (Exception)new AccessViolationException(Class178.smethod_0(29882)));
						}
						return Class171.smethod_127(this, (Exception)new MissingMethodException(Class178.smethod_0(29808) + (item.method_7() ? item.method_2().ToString() : item.method_4()) + Class178.smethod_0(29853) + text));
					}
					num++;
					continue;
				}
				return Class171.smethod_127(this, smethod_23(smethod_22(Class178.smethod_0(29755), text)));
			}
			return true;
		}
		return false;
	}

	private bool method_43(Class172 class172_0)
	{
		Class154 @class = class172_0.method_0();
		IntPtr intPtr = class172_0.method_2();
		long num = intPtr.ToInt64() - (long)@class.method_6().method_3().imethod_17();
		if (num == 0L)
		{
			return true;
		}
		if (@class.method_16() == null && (IntPtr)(long)class172_0.method_0().method_6().method_3()
			.imethod_17() != intPtr)
		{
			return Class171.smethod_127(this, (Exception)new InvalidOperationException(Class178.smethod_0(29963) + class172_0.method_6()));
		}
		if (@class.method_16() != null)
		{
			foreach (Class145 item in @class.method_16().list_0)
			{
				foreach (Class144 item2 in item.list_0)
				{
					if (item2.method_2() == GEnum0.Absolute)
					{
						continue;
					}
					IntPtr intptr_ = intPtr.smethod_9(item.method_0() + item2.method_0());
					if (item2.method_2() != GEnum0.HighLow)
					{
						if (item2.method_2() != GEnum0.Dir64)
						{
							return Class171.smethod_127(this, (Exception)new InvalidOperationException(Class178.smethod_0(30129) + item2.method_2()));
						}
						IntPtr intPtr2 = method_11<IntPtr>(intptr_);
						if (!method_13(intptr_, intPtr2.smethod_9(num)))
						{
							return Class171.smethod_127(this, (Exception)new AccessViolationException(Class178.smethod_0(30068)));
						}
					}
					else
					{
						uint num2 = method_11<uint>(intptr_);
						if (!method_13(intptr_, (uint)(num2 + num)))
						{
							return Class171.smethod_127(this, (Exception)new AccessViolationException(Class178.smethod_0(30068)));
						}
					}
				}
			}
			return true;
		}
		return true;
	}

	private bool method_44(Class172 class172_0)
	{
		IntPtr intptr_ = class172_0.method_2();
		Class154 @class = class172_0.method_0();
		if (!method_16(intptr_, Class171.smethod_8((long)@class.method_6().method_3().imethod_31(), @class, 0L)))
		{
			return Class171.smethod_127(this, (Exception)smethod_14(Class178.smethod_0(30194)));
		}
		if (!method_14(intptr_, @class.method_6().method_3().imethod_31(), Class124.Enum34.flag_5))
		{
			return Class171.smethod_127(this, (Exception)smethod_14(Class178.smethod_0(30255)));
		}
		foreach (GClass5 item in @class.method_8())
		{
			if ((item.method_18() & (Enum41.flag_32 | Enum41.flag_33 | Enum41.flag_34)) != 0 && (item.method_18() & Enum41.flag_28) == 0)
			{
				IntPtr intptr_2 = intptr_.smethod_9(item.method_4());
				long long_ = item.method_8();
				long long_2 = item.method_6();
				if (!method_16(intptr_2, Class171.smethod_8(long_2, @class, long_)))
				{
					return Class171.smethod_127(this, (Exception)smethod_14(Class178.smethod_0(30316)));
				}
			}
		}
		return true;
	}

	internal static byte[] smethod_7(Class154 class154_0)
	{
		if (class154_0.method_23() == null)
		{
			return null;
		}
		foreach (Class138 item in class154_0.method_23().method_0().method_6())
		{
			if (!Class171.smethod_89((Class137)item) || item.method_2() != 24 || item.method_6().Count != 1 || item.method_6()[0].method_4().Count != 1)
			{
				continue;
			}
			Class139 @class = item.method_6()[0].method_4()[0];
			long num = Class171.smethod_134(class154_0, @class.method_4());
			if (num == -1L)
			{
				continue;
			}
			byte[] array = new byte[@class.method_6()];
			Stream stream = Class171.smethod_259(class154_0, num, (int)@class.method_6());
			try
			{
				smethod_24(stream, array, 0, array.Length);
			}
			finally
			{
				if (stream != null)
				{
					smethod_25((IDisposable)stream);
				}
			}
			return array;
		}
		return null;
	}

	static bool smethod_8(string string_0)
	{
		return Path.IsPathRooted(string_0);
	}

	static string smethod_9(string string_0)
	{
		return Path.GetFullPath(string_0);
	}

	static bool smethod_10(string string_0)
	{
		return File.Exists(string_0);
	}

	static string smethod_11(string string_0, string string_1, string string_2)
	{
		return string_0 + string_1 + string_2;
	}

	static FileNotFoundException smethod_12(string string_0)
	{
		return new FileNotFoundException(string_0);
	}

	static UnauthorizedAccessException smethod_13(string string_0)
	{
		return new UnauthorizedAccessException(string_0);
	}

	static AccessViolationException smethod_14(string string_0)
	{
		return new AccessViolationException(string_0);
	}

	static string smethod_15(string string_0)
	{
		return Path.GetFileName(string_0);
	}

	static MissingMethodException smethod_16(string string_0)
	{
		return new MissingMethodException(string_0);
	}

	static InvalidOperationException smethod_17(string string_0)
	{
		return new InvalidOperationException(string_0);
	}

	static ushort smethod_18(byte[] byte_0, int int_1)
	{
		return BitConverter.ToUInt16(byte_0, int_1);
	}

	static void smethod_19(Array array_0, RuntimeFieldHandle runtimeFieldHandle_0)
	{
		RuntimeHelpers.InitializeArray(array_0, runtimeFieldHandle_0);
	}

	static byte[] smethod_20(ushort ushort_0)
	{
		return BitConverter.GetBytes(ushort_0);
	}

	static void smethod_21(Array array_0, int int_1, Array array_1, int int_2, int int_3)
	{
		Array.Copy(array_0, int_1, array_1, int_2, int_3);
	}

	static string smethod_22(string string_0, string string_1)
	{
		return string_0 + string_1;
	}

	static Exception smethod_23(string string_0)
	{
		return new Exception(string_0);
	}

	static int smethod_24(Stream stream_0, byte[] byte_0, int int_1, int int_2)
	{
		return stream_0.Read(byte_0, int_1, int_2);
	}

	static void smethod_25(IDisposable idisposable_0)
	{
		idisposable_0.Dispose();
	}
}
internal sealed class Class90 : Class85
{
	public Class90(GClass2 gclass2_1)
		: base(gclass2_1)
	{
	}

	void Class82.________________________________________()
	{
		if (method_2() == IntPtr.Zero && method_0() != -1)
		{
			method_3(Class171.OpenProcess(Class124.Enum32.flag_3 | Class124.Enum32.flag_4 | Class124.Enum32.flag_5, bool_0: false, method_0()));
		}
	}

	public override IntPtr vmethod_7(string string_0)
	{
		if (Class127.bool_0 && !Class127.bool_1)
		{
			throw smethod_7(Class178.smethod_0(30373));
		}
		if (!smethod_8(string_0))
		{
			string_0 = smethod_9(string_0);
		}
		if (smethod_10(string_0))
		{
			if (method_8(method_19().method_0()))
			{
				GClass1 gclass1_ = Class171.smethod_42(method_19())[Class178.smethod_0(8503)] ?? throw smethod_12(Class178.smethod_0(28636));
				IntPtr intPtr = Class171.smethod_221(gclass1_, Class178.smethod_0(28709), bool_0: false);
				if (intPtr == IntPtr.Zero)
				{
					throw smethod_14(Class178.smethod_0(28726));
				}
				IntPtr intPtr2 = Class171.smethod_221(gclass1_, Class178.smethod_0(30450), bool_0: false);
				if (intPtr2 == IntPtr.Zero)
				{
					throw smethod_14(Class178.smethod_0(30467));
				}
				List<Class75> list = Class171.smethod_178(method_19());
				if (list.Count == 0)
				{
					throw smethod_15(Class178.smethod_0(30564));
				}
				Class75 @class = list[0];
				Class124.Enum31 @enum = Class124.Enum31.flag_1 | Class124.Enum31.flag_2 | Class124.Enum31.flag_3;
				if (Class127.bool_0 && Class171.smethod_419(method_19()))
				{
					@enum |= Class124.Enum31.flag_5;
				}
				IntPtr intPtr3 = Class171.OpenThread(@enum, bool_0: false, @class.method_0());
				if (intPtr3 == IntPtr.Zero)
				{
					throw smethod_13(Class178.smethod_0(30617));
				}
				if (Class171.SuspendThread(intPtr3) != -1)
				{
					byte[] byte_ = smethod_18(smethod_16(), smethod_17(string_0, Class178.smethod_0(12219)));
					int int_;
					int int_2;
					int int_3;
					IntPtr intptr_ = ((!Class171.smethod_419(method_19())) ? method_25(intPtr3, intPtr, intPtr2, byte_, out int_, out int_2, out int_3) : method_24(intPtr3, intPtr, intPtr2, byte_, out int_, out int_2, out int_3));
					if (Class171.ResumeThread(intPtr3) == -1)
					{
						Class171.smethod_108((Class83)this, intPtr3);
						throw smethod_13(Class178.smethod_0(30775));
					}
					bool flag;
					while (!(flag = Class171.smethod_297(method_19())) && method_11<uint>(intptr_.smethod_8(int_)) == 0)
					{
						smethod_19(100);
					}
					if (flag)
					{
						throw smethod_20(Class178.smethod_0(28330));
					}
					int num = method_11<int>(intptr_.smethod_8(int_3));
					if (num != 0)
					{
						vmethod_6(intptr_);
						Class171.smethod_108((Class83)this, intPtr3);
						throw smethod_22(Class178.smethod_0(30909), (Exception)smethod_21(num));
					}
					IntPtr result = (Class171.smethod_419(method_19()) ? ((IntPtr)method_11<uint>(intptr_.smethod_8(int_2))) : method_11<IntPtr>(intptr_.smethod_8(int_2)));
					vmethod_6(intptr_);
					Class171.smethod_108((Class83)this, intPtr3);
					return result;
				}
				Class171.smethod_108((Class83)this, intPtr3);
				throw smethod_13(Class178.smethod_0(30694));
			}
			throw smethod_13(Class178.smethod_0(12662));
		}
		throw smethod_12(smethod_11(Class178.smethod_0(28151), string_0, Class178.smethod_0(3656)));
	}

	private IntPtr method_24(IntPtr intptr_1, IntPtr intptr_2, IntPtr intptr_3, byte[] byte_0, out int int_1, out int int_2, out int int_3)
	{
		Class124.Struct53 @struct = default(Class124.Struct53);
		@struct.enum21_0 = Class124.Enum21.flag_2;
		Class124.Struct53 struct53_ = @struct;
		if (!(Class127.bool_0 ? Class171.Wow64GetThreadContext(intptr_1, ref struct53_) : Class171.GetThreadContext(intptr_1, ref struct53_)))
		{
			Class171.ResumeThread(intptr_1);
			Class171.smethod_108((Class83)this, intptr_1);
			throw smethod_13(Class178.smethod_0(30974));
		}
		if (struct53_.uint_18 != 51)
		{
			IntPtr intPtr = Class171.smethod_141(this, intptr_2, intptr_3, byte_0, out struct53_, out int_1, out int_2, ref int_3);
			if (intPtr == IntPtr.Zero)
			{
				vmethod_6(intPtr);
				Class171.ResumeThread(intptr_1);
				Class171.smethod_108((Class83)this, intptr_1);
				throw smethod_15(Class178.smethod_0(31039));
			}
			struct53_.uint_17 = (uint)(int)intPtr;
			if (!(Class127.bool_0 ? Class171.Wow64SetThreadContext(intptr_1, ref struct53_) : Class171.SetThreadContext_1(intptr_1, ref struct53_)))
			{
				vmethod_6(intPtr);
				Class171.ResumeThread(intptr_1);
				Class171.smethod_108((Class83)this, intptr_1);
				throw smethod_13(Class178.smethod_0(31140));
			}
			return intPtr;
		}
		Class171.ResumeThread(intptr_1);
		smethod_19(1);
		Class171.SuspendThread(intptr_1);
		return method_24(intptr_1, intptr_2, intptr_3, byte_0, out int_1, out int_2, out int_3);
	}

	private IntPtr method_25(IntPtr intptr_1, IntPtr intptr_2, IntPtr intptr_3, byte[] byte_0, out int int_1, out int int_2, out int int_3)
	{
		Class124.Struct54 @struct = default(Class124.Struct54);
		@struct.enum22_0 = Class124.Enum22.flag_1;
		Class124.Struct54 struct54_ = @struct;
		if (!Class171.smethod_387(ref struct54_, intptr_1))
		{
			Class171.ResumeThread(intptr_1);
			Class171.smethod_108((Class83)this, intptr_1);
			throw smethod_13(Class178.smethod_0(30974));
		}
		IntPtr intPtr = Class171.smethod_177(this, intptr_2, intptr_3, byte_0, out struct54_, out int_1, out int_2, ref int_3);
		if (!(intPtr == IntPtr.Zero))
		{
			struct54_.ulong_28 = (ulong)(long)intPtr;
			if (!Class171.smethod_368(ref struct54_, intptr_1))
			{
				vmethod_6(intPtr);
				Class171.ResumeThread(intptr_1);
				Class171.smethod_108((Class83)this, intptr_1);
				throw smethod_13(Class178.smethod_0(31140));
			}
			return intPtr;
		}
		vmethod_6(intPtr);
		Class171.ResumeThread(intptr_1);
		Class171.smethod_108((Class83)this, intptr_1);
		throw smethod_15(Class178.smethod_0(31039));
	}

	static PlatformNotSupportedException smethod_7(string string_0)
	{
		return new PlatformNotSupportedException(string_0);
	}

	static bool smethod_8(string string_0)
	{
		return Path.IsPathRooted(string_0);
	}

	static string smethod_9(string string_0)
	{
		return Path.GetFullPath(string_0);
	}

	static bool smethod_10(string string_0)
	{
		return File.Exists(string_0);
	}

	static string smethod_11(string string_0, string string_1, string string_2)
	{
		return string_0 + string_1 + string_2;
	}

	static FileNotFoundException smethod_12(string string_0)
	{
		return new FileNotFoundException(string_0);
	}

	static UnauthorizedAccessException smethod_13(string string_0)
	{
		return new UnauthorizedAccessException(string_0);
	}

	static MissingMethodException smethod_14(string string_0)
	{
		return new MissingMethodException(string_0);
	}

	static InvalidOperationException smethod_15(string string_0)
	{
		return new InvalidOperationException(string_0);
	}

	static Encoding smethod_16()
	{
		return Encoding.Unicode;
	}

	static string smethod_17(string string_0, string string_1)
	{
		return string_0 + string_1;
	}

	static byte[] smethod_18(Encoding encoding_0, string string_0)
	{
		return encoding_0.GetBytes(string_0);
	}

	static void smethod_19(int int_1)
	{
		Thread.Sleep(int_1);
	}

	static Exception smethod_20(string string_0)
	{
		return new Exception(string_0);
	}

	static Win32Exception smethod_21(int int_1)
	{
		return new Win32Exception(int_1);
	}

	static Exception smethod_22(string string_0, Exception exception_0)
	{
		return new Exception(string_0, exception_0);
	}
}
internal sealed class Class92 : Class84
{
	internal struct Struct69
	{
		public IntPtr intptr_0;

		public IntPtr intptr_1;
	}

	internal struct Struct70
	{
		public IntPtr intptr_0;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 250)]
		public Struct69[] struct69_0;
	}

	internal byte[] byte_0;

	internal IntPtr intptr_1;

	internal IntPtr intptr_2;

	internal IntPtr intptr_3;

	public Class92(GClass2 gclass2_1)
	{
		byte[] array_ = new byte[366];
		smethod_7((Array)array_, (RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/);
		byte_0 = array_;
		base..ctor(gclass2_1);
		method_8(gclass2_1.method_0());
	}

	void Class82.________________________________________()
	{
		if (method_2() == IntPtr.Zero && method_0() != -1)
		{
			method_3(Class171.OpenProcess(Class124.Enum32.flag_2 | Class124.Enum32.flag_3 | Class124.Enum32.flag_4 | Class124.Enum32.flag_5 | Class124.Enum32.flag_9, bool_0: false, method_0()));
		}
	}

	static void smethod_7(Array array_0, RuntimeFieldHandle runtimeFieldHandle_0)
	{
		RuntimeHelpers.InitializeArray(array_0, runtimeFieldHandle_0);
	}
}
[CompilerGenerated]
internal sealed class Class173
{
	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 3)]
	internal struct Struct71
	{
	}

	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 5)]
	private struct Struct72
	{
	}

	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 6)]
	private struct Struct73
	{
	}

	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 9)]
	private struct Struct74
	{
	}

	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 20)]
	internal struct Struct75
	{
	}

	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 36)]
	internal struct Struct76
	{
	}

	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 366)]
	private struct Struct77
	{
	}

	internal static readonly Struct71 struct71_0/* Not supported: data(8B 04 24) */;

	internal static readonly Struct71 struct71_1/* Not supported: data(C6 01 60) */;

	internal static readonly Struct77 struct77_0/* Not supported: data(55 8B EC 83 EC 18 60 B8 7A DA AD DE 89 45 F4 B8 D2 C0 AD DE 89 45 EC 64 8B 1D 00 00 00 00 64 8B 0D 30 00 00 00 89 5D F8 8B 81 A4 00 00 00 83 F8 06 72 09 83 B9 A8 00 00 00 02 73 11 83 F8 0A 73 0C 8B 7D F4 C6 45 FF 00 83 C7 0C EB 0A 8B 7D F4 C6 45 FF 01 83 C7 10 8B 45 EC 89 7D E8 85 C0 74 07 6A 00 FF D0 8B 45 EC 85 DB 0F 84 EA 00 00 00 83 FB FF 0F 84 DE 00 00 00 83 3B FF 0F 84 D5 00 00 00 8B 45 F4 33 F6 89 75 F0 39 30 0F 86 B5 00 00 00 83 C7 04 8B 4B 04 8B 17 3B CA 0F 82 8E 00 00 00 8B 47 04 03 C2 3B C8 0F 87 81 00 00 00 80 7D FF 00 74 08 85 F6 0F 84 8A 00 00 00 FF 77 FC B8 DE C0 AD DE FF D0 8B D8 8B CB 85 DB 74 5E 8D B3 00 04 00 00 3B CE 73 54 8B 11 85 D2 74 13 8B 07 03 C2 8B 55 F8 3B 42 04 74 42 83 C1 04 75 E5 EB 3B 8B 45 F8 8B 40 04 2B 07 89 01 B9 00 00 00 00 FF 47 08 74 27 8B 47 08 48 3B C1 76 19 8B FF 8B 74 83 FC 8B 14 83 3B F2 76 07 89 54 83 FC 89 34 83 48 3B C1 77 E9 41 3B 4F 08 72 D9 8B 5D F8 8B 4D F0 83 C7 10 8B 45 F4 41 89 4D F0 8B F1 3B 08 0F 82 4E FF FF FF 8B 1B 8B 7D E8 89 5D F8 85 DB 0F 85 19 FF FF FF 8B 45 EC 85 C0 74 04 6A 01 FF D0 61 8B E5 5D B8 00 00 00 00 C2 04 00) */;

	internal static readonly Struct76 struct76_0/* Not supported: data(00 00 00 00 01 00 00 00 02 00 00 00 03 00 00 00 05 00 00 00 06 00 00 00 09 00 00 00 0A 00 00 00 0C 00 00 00) */;

	internal static readonly Struct71 struct71_2/* Not supported: data(83 C7 07) */;

	internal static readonly Struct71 struct71_3/* Not supported: data(83 C0 07) */;

	internal static readonly Struct71 struct71_4/* Not supported: data(83 C7 06) */;

	internal static readonly Struct71 struct71_5/* Not supported: data(C6 02 60) */;

	internal static readonly Struct71 struct71_6/* Not supported: data(8B 1C 24) */;

	internal static readonly Struct71 struct71_7/* Not supported: data(C6 02 E9) */;

	internal static readonly Struct72 struct72_0/* Not supported: data(B0 01 C2 00 00) */;

	internal static readonly Struct71 struct71_8/* Not supported: data(8B 3C 24) */;

	internal static readonly Struct71 struct71_9/* Not supported: data(8B 0C 24) */;

	internal static readonly Struct71 struct71_10/* Not supported: data(83 C2 06) */;

	internal static readonly Struct71 struct71_11/* Not supported: data(C6 07 E9) */;

	internal static readonly Struct73 struct73_0/* Not supported: data(90 90 90 C2 0C 00) */;

	internal static readonly Struct71 struct71_12/* Not supported: data(83 C3 06) */;

	internal static readonly Struct75 struct75_0/* Not supported: data(01 00 00 00 02 00 00 00 04 00 00 00 08 00 00 00 00 40 00 00) */;

	internal static readonly Struct74 struct74_0/* Not supported: data(00 01 03 07 0F 1F 3F 7F FF) */;

	internal static readonly Struct71 struct71_13/* Not supported: data(8B 14 24) */;

	internal static readonly Struct71 struct71_14/* Not supported: data(C6 03 E9) */;

	internal static readonly Struct71 struct71_15/* Not supported: data(83 C0 06) */;

	internal static readonly Struct71 struct71_16/* Not supported: data(C6 07 60) */;

	internal static readonly Struct71 struct71_17/* Not supported: data(83 C1 06) */;

	internal static readonly Struct71 struct71_18/* Not supported: data(C6 01 E9) */;

	internal static readonly Struct71 struct71_19/* Not supported: data(83 C2 07) */;

	internal static readonly Struct71 struct71_20/* Not supported: data(83 C3 07) */;

	internal static readonly Struct71 struct71_21/* Not supported: data(C6 03 60) */;

	internal static readonly Struct71 struct71_22/* Not supported: data(83 C1 07) */;
}
internal sealed class Class174
{
}
internal sealed class Class175
{
	internal struct Struct78
	{
		public string string_0;

		public Version version_0;

		public string string_1;

		public string string_2;

		public string method_0(bool bool_0)
		{
			StringBuilder stringBuilder = smethod_0();
			smethod_1(stringBuilder, string_0);
			if (bool_0 && smethod_2(version_0, (Version)null))
			{
				smethod_1(stringBuilder, ", Version=");
				smethod_3(stringBuilder, (object)version_0);
			}
			smethod_1(stringBuilder, ", Culture=");
			smethod_1(stringBuilder, (smethod_4(string_1) == 0) ? "neutral" : string_1);
			smethod_1(stringBuilder, ", PublicKeyToken=");
			smethod_1(stringBuilder, (smethod_4(string_2) == 0) ? "null" : string_2);
			return smethod_5((object)stringBuilder);
		}

		public Struct78(string string_3)
		{
			version_0 = null;
			string_1 = string.Empty;
			string_2 = string.Empty;
			string_0 = string.Empty;
			string[] array = smethod_6(string_3, new char[1] { ',' });
			foreach (string string_4 in array)
			{
				string string_5 = smethod_7(string_4);
				if (smethod_8(string_5, "Version="))
				{
					version_0 = smethod_10(smethod_9(string_5, 8));
				}
				else if (smethod_8(string_5, "Culture="))
				{
					string_1 = smethod_9(string_5, 8);
					if (smethod_11(string_1, "neutral"))
					{
						string_1 = string.Empty;
					}
				}
				else if (smethod_8(string_5, "PublicKeyToken="))
				{
					string_2 = smethod_9(string_5, 15);
					if (smethod_11(string_2, "null"))
					{
						string_2 = string.Empty;
					}
				}
				else
				{
					string_0 = string_5;
				}
			}
		}

		static StringBuilder smethod_0()
		{
			return new StringBuilder();
		}

		static StringBuilder smethod_1(StringBuilder stringBuilder_0, string string_3)
		{
			return stringBuilder_0.Append(string_3);
		}

		static bool smethod_2(Version version_1, Version version_2)
		{
			return version_1 != version_2;
		}

		static StringBuilder smethod_3(StringBuilder stringBuilder_0, object object_0)
		{
			return stringBuilder_0.Append(object_0);
		}

		static int smethod_4(string string_3)
		{
			return string_3.Length;
		}

		static string smethod_5(object object_0)
		{
			return object_0.ToString();
		}

		static string[] smethod_6(string string_3, char[] char_0)
		{
			return string_3.Split(char_0);
		}

		static string smethod_7(string string_3)
		{
			return string_3.Trim();
		}

		static bool smethod_8(string string_3, string string_4)
		{
			return string_3.StartsWith(string_4);
		}

		static string smethod_9(string string_3, int int_0)
		{
			return string_3.Substring(int_0);
		}

		static Version smethod_10(string string_3)
		{
			return new Version(string_3);
		}

		static bool smethod_11(string string_3, string string_4)
		{
			return string_3 == string_4;
		}
	}

	internal const string string_0 = "{71461f04-2faa-4bb9-a0dd-28a79101b599}";

	private const int int_0 = 4;

	internal static Dictionary<string, Assembly> dictionary_0 = new Dictionary<string, Assembly>();

	internal static bool Boolean_0
	{
		get
		{
			try
			{
				string string_ = smethod_3(smethod_2(smethod_1(smethod_0())));
				if (smethod_4(string_, "w3wp.exe"))
				{
					return true;
				}
				if (smethod_4(string_, "aspnet_wp.exe"))
				{
					return true;
				}
			}
			catch
			{
			}
			return false;
		}
	}

	static Process smethod_0()
	{
		return Process.GetCurrentProcess();
	}

	static ProcessModule smethod_1(Process process_0)
	{
		return process_0.MainModule;
	}

	static string smethod_2(ProcessModule processModule_0)
	{
		return processModule_0.ModuleName;
	}

	static string smethod_3(string string_1)
	{
		return string_1.ToLower();
	}

	static bool smethod_4(string string_1, string string_2)
	{
		return string_1 == string_2;
	}
}
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Constructor | AttributeTargets.Method)]
internal sealed class Attribute1 : Attribute
{
}
public sealed class GClass6
{
	internal static GClass6 gclass6_0;

	private long long_0 = DateTime.Now.Ticks;

	[DllImport("kernel32")]
	private static extern int SetProcessWorkingSetSize(IntPtr intptr_0, IntPtr intptr_1, IntPtr intptr_2);

	private void method_0()
	{
		try
		{
			using (Process process_ = smethod_0())
			{
				SetProcessWorkingSetSize(smethod_1(process_), new IntPtr(-1), new IntPtr(-1));
			}
		}
		catch
		{
		}
	}

	private void method_1(object sender, EventArgs e)
	{
		try
		{
			long ticks = DateTime.Now.Ticks;
			if (ticks - long_0 > 10000000L)
			{
				long_0 = ticks;
				method_0();
			}
		}
		catch
		{
		}
	}

	internal GClass6()
	{
		Application.Idle += new EventHandler(method_1);
		method_0();
	}

	static Process smethod_0()
	{
		return Process.GetCurrentProcess();
	}

	static IntPtr smethod_1(Process process_0)
	{
		return process_0.Handle;
	}
}
internal sealed class Class176
{
}
internal sealed class Class177
{
	private static Assembly assembly_0 = null;

	private static string[] string_0 = new string[0];

	internal static void smethod_0()
	{
		try
		{
			smethod_4(smethod_3(), new ResolveEventHandler(smethod_1));
		}
		catch (Exception)
		{
		}
	}

	private static Assembly smethod_1(object object_0, ResolveEventArgs resolveEventArgs_0)
	{
		if ((object)assembly_0 == null)
		{
			string[] object_;
			smethod_5((object)(object_ = string_0));
			try
			{
				assembly_0 = smethod_6("{9e3cbe08-1702-4f9b-b2bd-b3e7a1898aa8}, PublicKeyToken=3e56350693f7355e");
				if ((object)assembly_0 != null)
				{
					string_0 = smethod_7(assembly_0);
				}
			}
			finally
			{
				smethod_8((object)object_);
			}
		}
		string string_ = smethod_9(resolveEventArgs_0);
		int num = 0;
		while (true)
		{
			if (num < string_0.Length)
			{
				if (smethod_10(string_0[num], string_))
				{
					break;
				}
				num++;
				continue;
			}
			return null;
		}
		if (smethod_2())
		{
			return assembly_0;
		}
		return null;
	}

	private static bool smethod_2()
	{
		try
		{
			StackFrame[] array = smethod_12(smethod_11());
			int num = 2;
			while (true)
			{
				if (num < array.Length)
				{
					StackFrame stackFrame_ = array[num];
					if ((object)smethod_15(smethod_14((MemberInfo)smethod_13(stackFrame_))) == smethod_16())
					{
						break;
					}
					num++;
					continue;
				}
				return false;
			}
			return true;
		}
		catch
		{
			return true;
		}
	}

	static AppDomain smethod_3()
	{
		return AppDomain.CurrentDomain;
	}

	static void smethod_4(AppDomain appDomain_0, ResolveEventHandler resolveEventHandler_0)
	{
		appDomain_0.ResourceResolve += resolveEventHandler_0;
	}

	static void smethod_5(object object_0)
	{
		Monitor.Enter(object_0);
	}

	static Assembly smethod_6(string string_1)
	{
		return Assembly.Load(string_1);
	}

	static string[] smethod_7(Assembly assembly_1)
	{
		return assembly_1.GetManifestResourceNames();
	}

	static void smethod_8(object object_0)
	{
		Monitor.Exit(object_0);
	}

	static string smethod_9(ResolveEventArgs resolveEventArgs_0)
	{
		return resolveEventArgs_0.Name;
	}

	static bool smethod_10(string string_1, string string_2)
	{
		return string_1 == string_2;
	}

	static StackTrace smethod_11()
	{
		return new StackTrace();
	}

	static StackFrame[] smethod_12(StackTrace stackTrace_0)
	{
		return stackTrace_0.GetFrames();
	}

	static MethodBase smethod_13(StackFrame stackFrame_0)
	{
		return stackFrame_0.GetMethod();
	}

	static Module smethod_14(MemberInfo memberInfo_0)
	{
		return memberInfo_0.Module;
	}

	static Assembly smethod_15(Module module_0)
	{
		return module_0.Assembly;
	}

	static Assembly smethod_16()
	{
		return Assembly.GetExecutingAssembly();
	}
}
internal sealed class Class178
{
	private static readonly string string_0;

	private static readonly string string_1;

	private static readonly byte[] byte_0;

	private static readonly Dictionary<int, string> dictionary_0;

	private static readonly object object_0;

	private static readonly bool bool_0;

	private static readonly int int_0;

	public static string smethod_0(int int_1)
	{
		int_1 -= int_0;
		if (bool_0)
		{
			object object_;
			smethod_1(object_ = object_0);
			try
			{
				dictionary_0.TryGetValue(int_1, out var value);
				if (value != null)
				{
					return value;
				}
			}
			finally
			{
				smethod_2(object_);
			}
		}
		int int_2 = int_1;
		int num = byte_0[int_2++];
		int num2;
		if (((uint)num & 0x80u) != 0)
		{
			num2 = ((((uint)num & 0x40u) != 0) ? (((num & 0x1F) << 24) + (byte_0[int_2++] << 16) + (byte_0[int_2++] << 8) + byte_0[int_2++]) : (((num & 0x3F) << 8) + byte_0[int_2++]));
		}
		else
		{
			num2 = num;
			if (num2 == 0)
			{
				return string.Empty;
			}
		}
		try
		{
			byte[] array = smethod_5(smethod_4(smethod_3(), byte_0, int_2, num2));
			string text = smethod_6(smethod_4(smethod_3(), array, 0, array.Length));
			if (bool_0)
			{
				try
				{
					object object_2;
					smethod_1(object_2 = object_0);
					try
					{
						dictionary_0.Add(int_1, text);
					}
					finally
					{
						smethod_2(object_2);
					}
				}
				catch
				{
				}
			}
			return text;
		}
		catch
		{
			return null;
		}
	}

	static Class178()
	{
		string_0 = "1";
		string_1 = "24";
		byte_0 = null;
		object_0 = smethod_7();
		bool_0 = false;
		int_0 = 0;
		if (smethod_8(string_0, "1"))
		{
			bool_0 = true;
			dictionary_0 = new Dictionary<int, string>();
		}
		int_0 = smethod_9(string_1);
		Assembly assembly_ = smethod_10();
		Stream stream = smethod_11(assembly_, "{f4f5d655-d3f5-4ecf-9a53-3a2fe4afba9b}");
		try
		{
			int num = smethod_13(smethod_12(stream));
			byte[] byte_ = new byte[num];
			smethod_14(stream, byte_, 0, num);
			byte_0 = Class171.smethod_388(byte_);
			smethod_15(stream);
		}
		finally
		{
			if (stream != null)
			{
				smethod_16((IDisposable)stream);
			}
		}
	}

	static void smethod_1(object object_1)
	{
		Monitor.Enter(object_1);
	}

	static void smethod_2(object object_1)
	{
		Monitor.Exit(object_1);
	}

	static Encoding smethod_3()
	{
		return Encoding.UTF8;
	}

	static string smethod_4(Encoding encoding_0, byte[] byte_1, int int_1, int int_2)
	{
		return encoding_0.GetString(byte_1, int_1, int_2);
	}

	static byte[] smethod_5(string string_2)
	{
		return Convert.FromBase64String(string_2);
	}

	static string smethod_6(string string_2)
	{
		return string.Intern(string_2);
	}

	static object smethod_7()
	{
		return new object();
	}

	static bool smethod_8(string string_2, string string_3)
	{
		return string_2 == string_3;
	}

	static int smethod_9(string string_2)
	{
		return Convert.ToInt32(string_2);
	}

	static Assembly smethod_10()
	{
		return Assembly.GetExecutingAssembly();
	}

	static Stream smethod_11(Assembly assembly_0, string string_2)
	{
		return assembly_0.GetManifestResourceStream(string_2);
	}

	static long smethod_12(Stream stream_0)
	{
		return stream_0.Length;
	}

	static int smethod_13(long long_0)
	{
		return Convert.ToInt32(long_0);
	}

	static int smethod_14(Stream stream_0, byte[] byte_1, int int_1, int int_2)
	{
		return stream_0.Read(byte_1, int_1, int_2);
	}

	static void smethod_15(Stream stream_0)
	{
		stream_0.Close();
	}

	static void smethod_16(IDisposable idisposable_0)
	{
		idisposable_0.Dispose();
	}
}
[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Module | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Constructor | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Event | AttributeTargets.Interface | AttributeTargets.Parameter | AttributeTargets.Delegate)]
internal sealed class Attribute2 : Attribute
{
}
[AttributeUsage(AttributeTargets.Method)]
internal sealed class Attribute3 : Attribute
{
}
internal static class Class179
{
	internal sealed class Class180
	{
		internal static readonly int[] int_0;

		internal static readonly int[] int_1;

		internal static readonly int[] int_2;

		internal static readonly int[] int_3;

		internal int int_4;

		internal int int_5;

		internal int int_6;

		internal int int_7;

		internal int int_8;

		internal bool bool_0;

		internal Class181 class181_0;

		internal Class182 class182_0;

		internal Class184 class184_0;

		internal Class183 class183_0;

		internal Class183 class183_1;

		public Class180(byte[] byte_0)
		{
			class181_0 = new Class181();
			class182_0 = new Class182();
			int_4 = 2;
			Class171.smethod_246(byte_0.Length, byte_0, 0, class181_0);
		}

		static Class180()
		{
			int[] array_ = new int[29];
			smethod_0((Array)array_, (RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/);
			int_0 = array_;
			int[] array_2 = new int[29];
			smethod_0((Array)array_2, (RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/);
			int_1 = array_2;
			int[] array_3 = new int[30];
			smethod_0((Array)array_3, (RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/);
			int_2 = array_3;
			int[] array_4 = new int[30];
			smethod_0((Array)array_4, (RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/);
			int_3 = array_4;
		}

		static void smethod_0(Array array_0, RuntimeFieldHandle runtimeFieldHandle_0)
		{
			RuntimeHelpers.InitializeArray(array_0, runtimeFieldHandle_0);
		}
	}

	internal sealed class Class181
	{
		internal byte[] byte_0;

		internal int int_0;

		internal int int_1;

		internal uint uint_0;

		internal int int_2;
	}

	internal sealed class Class182
	{
		internal byte[] byte_0 = new byte[32768];

		internal int int_0;

		internal int int_1;
	}

	internal sealed class Class183
	{
		internal short[] short_0;

		public static readonly Class183 class183_0;

		public static readonly Class183 class183_1;

		static Class183()
		{
			byte[] array = new byte[288];
			int num = 0;
			while (num < 144)
			{
				array[num++] = 8;
			}
			while (num < 256)
			{
				array[num++] = 9;
			}
			while (num < 280)
			{
				array[num++] = 7;
			}
			while (num < 288)
			{
				array[num++] = 8;
			}
			class183_0 = new Class183(array);
			array = new byte[32];
			num = 0;
			while (num < 32)
			{
				array[num++] = 5;
			}
			class183_1 = new Class183(array);
		}

		public Class183(byte[] byte_0)
		{
			Class171.smethod_244(byte_0, this);
		}
	}

	internal sealed class Class184
	{
		internal static readonly int[] int_0;

		internal static readonly int[] int_1;

		internal byte[] byte_0;

		internal byte[] byte_1;

		internal Class183 class183_0;

		internal int int_2;

		internal int int_3;

		internal int int_4;

		internal int int_5;

		internal int int_6;

		internal int int_7;

		internal byte byte_2;

		internal int int_8;

		internal static readonly int[] int_9;

		static Class184()
		{
			int[] array_ = new int[3];
			smethod_0((Array)array_, (RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/);
			int_0 = array_;
			int[] array_2 = new int[3];
			smethod_0((Array)array_2, (RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/);
			int_1 = array_2;
			int[] array_3 = new int[19];
			smethod_0((Array)array_3, (RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/);
			int_9 = array_3;
		}

		static void smethod_0(Array array_0, RuntimeFieldHandle runtimeFieldHandle_0)
		{
			RuntimeHelpers.InitializeArray(array_0, runtimeFieldHandle_0);
		}
	}

	internal sealed class Class185
	{
		private static readonly int[] int_0;

		internal static readonly byte[] byte_0;

		private static readonly short[] short_0;

		private static readonly byte[] byte_1;

		private static readonly short[] short_1;

		private static readonly byte[] byte_2;

		static Class185()
		{
			int[] array_ = new int[19];
			smethod_0((Array)array_, (RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/);
			int_0 = array_;
			byte[] array_2 = new byte[16];
			smethod_0((Array)array_2, (RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/);
			byte_0 = array_2;
			short_0 = new short[286];
			byte_1 = new byte[286];
			int num = 0;
			while (num < 144)
			{
				short_0[num] = Class171.smethod_317(48 + num << 8);
				byte_1[num++] = 8;
			}
			while (num < 256)
			{
				short_0[num] = Class171.smethod_317(256 + num << 7);
				byte_1[num++] = 9;
			}
			while (num < 280)
			{
				short_0[num] = Class171.smethod_317(-256 + num << 9);
				byte_1[num++] = 7;
			}
			while (num < 286)
			{
				short_0[num] = Class171.smethod_317(-88 + num << 8);
				byte_1[num++] = 8;
			}
			short_1 = new short[30];
			byte_2 = new byte[30];
			for (num = 0; num < 30; num++)
			{
				short_1[num] = Class171.smethod_317(num << 11);
				byte_2[num] = 5;
			}
		}

		static void smethod_0(Array array_0, RuntimeFieldHandle runtimeFieldHandle_0)
		{
			RuntimeHelpers.InitializeArray(array_0, runtimeFieldHandle_0);
		}
	}

	internal sealed class Stream1 : MemoryStream
	{
		public Stream1(byte[] byte_0)
			: base(byte_0, writable: false)
		{
		}
	}
}
[CompilerGenerated]
internal sealed class Class186
{
	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 16)]
	internal struct Struct79
	{
	}

	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 116)]
	private struct Struct80
	{
	}

	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 120)]
	private struct Struct81
	{
	}

	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 12)]
	private struct Struct82
	{
	}

	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 76)]
	private struct Struct83
	{
	}

	internal static long long_0/* Not supported: data(F5 23 76 52 9F 02 B3 43) */;

	internal static long long_1/* Not supported: data(95 7C 65 C9 C6 B7 10 C8) */;

	internal static Struct79 struct79_0/* Not supported: data(01 01 01 01 01 01 01 01 01 01 01 01 01 01 01 01) */;

	internal static Struct79 struct79_1/* Not supported: data(02 02 02 02 02 02 02 02 02 02 02 02 02 02 02 02) */;

	internal static Struct80 struct80_0/* Not supported: data(03 00 00 00 04 00 00 00 05 00 00 00 06 00 00 00 07 00 00 00 08 00 00 00 09 00 00 00 0A 00 00 00 0B 00 00 00 0D 00 00 00 0F 00 00 00 11 00 00 00 13 00 00 00 17 00 00 00 1B 00 00 00 1F 00 00 00 23 00 00 00 2B 00 00 00 33 00 00 00 3B 00 00 00 43 00 00 00 53 00 00 00 63 00 00 00 73 00 00 00 83 00 00 00 A3 00 00 00 C3 00 00 00 E3 00 00 00 02 01 00 00) */;

	internal static Struct80 struct80_1/* Not supported: data(00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 01 00 00 00 01 00 00 00 01 00 00 00 01 00 00 00 02 00 00 00 02 00 00 00 02 00 00 00 02 00 00 00 03 00 00 00 03 00 00 00 03 00 00 00 03 00 00 00 04 00 00 00 04 00 00 00 04 00 00 00 04 00 00 00 05 00 00 00 05 00 00 00 05 00 00 00 05 00 00 00 00 00 00 00) */;

	internal static Struct81 struct81_0/* Not supported: data(01 00 00 00 02 00 00 00 03 00 00 00 04 00 00 00 05 00 00 00 07 00 00 00 09 00 00 00 0D 00 00 00 11 00 00 00 19 00 00 00 21 00 00 00 31 00 00 00 41 00 00 00 61 00 00 00 81 00 00 00 C1 00 00 00 01 01 00 00 81 01 00 00 01 02 00 00 01 03 00 00 01 04 00 00 01 06 00 00 01 08 00 00 01 0C 00 00 01 10 00 00 01 18 00 00 01 20 00 00 01 30 00 00 01 40 00 00 01 60 00 00) */;

	internal static Struct81 struct81_1/* Not supported: data(00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 01 00 00 00 01 00 00 00 02 00 00 00 02 00 00 00 03 00 00 00 03 00 00 00 04 00 00 00 04 00 00 00 05 00 00 00 05 00 00 00 06 00 00 00 06 00 00 00 07 00 00 00 07 00 00 00 08 00 00 00 08 00 00 00 09 00 00 00 09 00 00 00 0A 00 00 00 0A 00 00 00 0B 00 00 00 0B 00 00 00 0C 00 00 00 0C 00 00 00 0D 00 00 00 0D 00 00 00) */;

	internal static Struct82 struct82_0/* Not supported: data(03 00 00 00 03 00 00 00 0B 00 00 00) */;

	internal static Struct82 struct82_1/* Not supported: data(02 00 00 00 03 00 00 00 07 00 00 00) */;

	internal static Struct83 struct83_0/* Not supported: data(10 00 00 00 11 00 00 00 12 00 00 00 00 00 00 00 08 00 00 00 07 00 00 00 09 00 00 00 06 00 00 00 0A 00 00 00 05 00 00 00 0B 00 00 00 04 00 00 00 0C 00 00 00 03 00 00 00 0D 00 00 00 02 00 00 00 0E 00 00 00 01 00 00 00 0F 00 00 00) */;

	internal static Struct83 struct83_1/* Not supported: data(10 00 00 00 11 00 00 00 12 00 00 00 00 00 00 00 08 00 00 00 07 00 00 00 09 00 00 00 06 00 00 00 0A 00 00 00 05 00 00 00 0B 00 00 00 04 00 00 00 0C 00 00 00 03 00 00 00 0D 00 00 00 02 00 00 00 0E 00 00 00 01 00 00 00 0F 00 00 00) */;

	internal static Struct79 struct79_2/* Not supported: data(00 08 04 0C 02 0A 06 0E 01 09 05 0D 03 0B 07 0F) */;
}
namespace ns0
{
	public static class GClass7
	{
		private static Delegate50 delegate50_0;

		public static void smethod_0()
		{
			try
			{
				using (FileStream fileStream = new FileStream(string.IsNullOrEmpty(Assembly.GetExecutingAssembly().Location) ? Assembly.GetEntryAssembly().Location : Assembly.GetExecutingAssembly().Location, FileMode.Open, FileAccess.Read, FileShare.Read))
				{
					using (BinaryReader binaryReader_ = new BinaryReader(fileStream))
					{
						smethod_1(fileStream, binaryReader_);
					}
				}
			}
			catch
			{
				Environment.FailFast(null);
			}
		}

		private static void smethod_1(FileStream fileStream_0, BinaryReader binaryReader_0)
		{
			if (delegate50_0 == null)
			{
				delegate50_0 = (Delegate50)Class187.smethod_2(0).CreateDelegate(typeof(Delegate50));
			}
			delegate50_0(fileStream_0, binaryReader_0);
		}
	}
}
internal static class Class187
{
	private static byte[] byte_0;

	private static Func<int, MethodBase> func_0;

	private static Delegate49 delegate49_0;

	static Class187()
	{
		using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(GClass10.smethod_0("_", 128, 48)))
		{
			using (MemoryStream memoryStream = new MemoryStream())
			{
				GClass8 gClass = new GClass8();
				byte[] array = new byte[5];
				stream.Read(array, 0, array.Length);
				gClass.method_5(array);
				array = new byte[8];
				stream.Read(array, 0, array.Length);
				long long_ = BitConverter.ToInt64(array, 0);
				gClass.method_4(stream, memoryStream, long_);
				byte_0 = memoryStream.ToArray();
			}
		}
	}

	private static int smethod_0(this BinaryReader binaryReader_0)
	{
		return binaryReader_0.ReadInt32() ^ 0x28B4E8A0;
	}

	private static byte[] smethod_1(this BinaryReader binaryReader_0, int int_0)
	{
		byte[] array = binaryReader_0.ReadBytes(int_0);
		for (int i = 0; i < int_0; i++)
		{
			array[i] ^= 60;
		}
		return array;
	}

	internal static DynamicMethod smethod_2(int int_0)
	{
		using (MemoryStream memoryStream = new MemoryStream(byte_0, writable: false))
		{
			using (BinaryReader binaryReader_ = new BinaryReader(memoryStream))
			{
				memoryStream.Position = int_0;
				return smethod_3(binaryReader_);
			}
		}
	}

	private static DynamicMethod smethod_3(BinaryReader binaryReader_0)
	{
		if (delegate49_0 == null)
		{
			DynamicMethod dynamicMethod = new DynamicMethod(GClass10.smethod_0(GClass10.smethod_0("jlll___", 145, 49), 205, 0), typeof(DynamicMethod), new Type[1] { typeof(BinaryReader) }, restrictedSkipVisibility: true);
			dynamicMethod.InitLocals = true;
			ILGenerator iLGenerator = dynamicMethod.GetILGenerator();
			System.Reflection.Emit.Label[] array = new System.Reflection.Emit.Label[21]
			{
				iLGenerator.DefineLabel(),
				iLGenerator.DefineLabel(),
				iLGenerator.DefineLabel(),
				iLGenerator.DefineLabel(),
				iLGenerator.DefineLabel(),
				iLGenerator.DefineLabel(),
				iLGenerator.DefineLabel(),
				iLGenerator.DefineLabel(),
				iLGenerator.DefineLabel(),
				iLGenerator.DefineLabel(),
				iLGenerator.DefineLabel(),
				iLGenerator.DefineLabel(),
				iLGenerator.DefineLabel(),
				iLGenerator.DefineLabel(),
				iLGenerator.DefineLabel(),
				iLGenerator.DefineLabel(),
				iLGenerator.DefineLabel(),
				iLGenerator.DefineLabel(),
				iLGenerator.DefineLabel(),
				iLGenerator.DefineLabel(),
				iLGenerator.DefineLabel()
			};
			LocalBuilder[] array2 = new LocalBuilder[35]
			{
				iLGenerator.DeclareLocal(typeof(string)),
				iLGenerator.DeclareLocal(typeof(Type)),
				iLGenerator.DeclareLocal(typeof(ushort)),
				iLGenerator.DeclareLocal(typeof(bool)),
				iLGenerator.DeclareLocal(typeof(int)),
				iLGenerator.DeclareLocal(typeof(Type[])),
				iLGenerator.DeclareLocal(typeof(int)),
				iLGenerator.DeclareLocal(typeof(Type[])),
				iLGenerator.DeclareLocal(typeof(Type)),
				iLGenerator.DeclareLocal(typeof(DynamicMethod)),
				iLGenerator.DeclareLocal(typeof(DynamicILInfo)),
				iLGenerator.DeclareLocal(typeof(SignatureHelper)),
				iLGenerator.DeclareLocal(typeof(byte[])),
				iLGenerator.DeclareLocal(typeof(int)),
				iLGenerator.DeclareLocal(typeof(int)),
				iLGenerator.DeclareLocal(typeof(int)),
				iLGenerator.DeclareLocal(typeof(byte[])),
				iLGenerator.DeclareLocal(typeof(int)),
				iLGenerator.DeclareLocal(typeof(int)),
				iLGenerator.DeclareLocal(typeof(int)),
				iLGenerator.DeclareLocal(typeof(Type)),
				iLGenerator.DeclareLocal(typeof(int)),
				iLGenerator.DeclareLocal(typeof(byte)),
				iLGenerator.DeclareLocal(typeof(int)),
				iLGenerator.DeclareLocal(typeof(int)),
				iLGenerator.DeclareLocal(typeof(string)),
				iLGenerator.DeclareLocal(typeof(Type)),
				iLGenerator.DeclareLocal(typeof(Type)),
				iLGenerator.DeclareLocal(typeof(MethodBase)),
				iLGenerator.DeclareLocal(typeof(Type)),
				iLGenerator.DeclareLocal(typeof(MethodBase)),
				iLGenerator.DeclareLocal(typeof(int)),
				iLGenerator.DeclareLocal(typeof(Type[])),
				iLGenerator.DeclareLocal(typeof(Type)),
				iLGenerator.DeclareLocal(typeof(int))
			};
			iLGenerator.Emit(OpCodes.Ldarg_0);
			iLGenerator.Emit(OpCodes.Call, (MethodInfo)typeof(Class187).Module.ResolveMethod(100666486));
			iLGenerator.Emit(OpCodes.Stloc_0);
			iLGenerator.Emit(OpCodes.Ldarg_0);
			iLGenerator.Emit(OpCodes.Call, (MethodInfo)typeof(Class187).Module.ResolveMethod(100666487));
			iLGenerator.Emit(OpCodes.Stloc_1);
			iLGenerator.Emit(OpCodes.Ldarg_0);
			iLGenerator.Emit(OpCodes.Callvirt, Class192.smethod_0(typeof(BinaryReader), GClass10.smethod_0(GClass10.smethod_0("©___®²__ÊÍ", 33, 50), 218, 1), new Type[0]));
			iLGenerator.Emit(OpCodes.Stloc_2);
			iLGenerator.Emit(OpCodes.Ldarg_0);
			iLGenerator.Emit(OpCodes.Callvirt, Class192.smethod_0(typeof(BinaryReader), GClass10.smethod_0(GClass10.smethod_0("cTPUs^^]TP_", 129, 51), 176, 2), new Type[0]));
			iLGenerator.Emit(OpCodes.Stloc_3);
			iLGenerator.Emit(OpCodes.Ldarg_0);
			iLGenerator.Emit(OpCodes.Call, (MethodInfo)typeof(Class187).Module.ResolveMethod(100666482));
			iLGenerator.Emit(OpCodes.Stloc_S, array2[4]);
			iLGenerator.Emit(OpCodes.Ldloc_S, array2[4]);
			iLGenerator.Emit(OpCodes.Newarr, typeof(Type));
			iLGenerator.Emit(OpCodes.Stloc_S, array2[5]);
			iLGenerator.Emit(OpCodes.Ldc_I4_0);
			iLGenerator.Emit(OpCodes.Stloc_S, array2[14]);
			iLGenerator.Emit(OpCodes.Br_S, array[0]);
			iLGenerator.MarkLabel(array[1]);
			iLGenerator.Emit(OpCodes.Ldloc_S, array2[5]);
			iLGenerator.Emit(OpCodes.Ldloc_S, array2[14]);
			iLGenerator.Emit(OpCodes.Ldarg_0);
			iLGenerator.Emit(OpCodes.Call, (MethodInfo)typeof(Class187).Module.ResolveMethod(100666487));
			iLGenerator.Emit(OpCodes.Stelem_Ref);
			iLGenerator.Emit(OpCodes.Ldloc_S, array2[14]);
			iLGenerator.Emit(OpCodes.Ldc_I4_1);
			iLGenerator.Emit(OpCodes.Add);
			iLGenerator.Emit(OpCodes.Stloc_S, array2[14]);
			iLGenerator.MarkLabel(array[0]);
			iLGenerator.Emit(OpCodes.Ldloc_S, array2[14]);
			iLGenerator.Emit(OpCodes.Ldloc_S, array2[4]);
			iLGenerator.Emit(OpCodes.Blt_S, array[1]);
			iLGenerator.Emit(OpCodes.Ldarg_0);
			iLGenerator.Emit(OpCodes.Call, (MethodInfo)typeof(Class187).Module.ResolveMethod(100666482));
			iLGenerator.Emit(OpCodes.Stloc_S, array2[6]);
			iLGenerator.Emit(OpCodes.Ldloc_S, array2[6]);
			iLGenerator.Emit(OpCodes.Newarr, typeof(Type));
			iLGenerator.Emit(OpCodes.Stloc_S, array2[7]);
			iLGenerator.Emit(OpCodes.Ldc_I4_0);
			iLGenerator.Emit(OpCodes.Stloc_S, array2[15]);
			iLGenerator.Emit(OpCodes.Br_S, array[2]);
			iLGenerator.MarkLabel(array[3]);
			iLGenerator.Emit(OpCodes.Ldloc_S, array2[7]);
			iLGenerator.Emit(OpCodes.Ldloc_S, array2[15]);
			iLGenerator.Emit(OpCodes.Ldarg_0);
			iLGenerator.Emit(OpCodes.Call, (MethodInfo)typeof(Class187).Module.ResolveMethod(100666487));
			iLGenerator.Emit(OpCodes.Stelem_Ref);
			iLGenerator.Emit(OpCodes.Ldloc_S, array2[15]);
			iLGenerator.Emit(OpCodes.Ldc_I4_1);
			iLGenerator.Emit(OpCodes.Add);
			iLGenerator.Emit(OpCodes.Stloc_S, array2[15]);
			iLGenerator.MarkLabel(array[2]);
			iLGenerator.Emit(OpCodes.Ldloc_S, array2[15]);
			iLGenerator.Emit(OpCodes.Ldloc_S, array2[6]);
			iLGenerator.Emit(OpCodes.Blt_S, array[3]);
			iLGenerator.Emit(OpCodes.Call, (MethodInfo)typeof(Class187).Module.ResolveMethod(100666490));
			iLGenerator.Emit(OpCodes.Stloc_S, array2[8]);
			iLGenerator.Emit(OpCodes.Ldloc_0);
			iLGenerator.Emit(OpCodes.Ldloc_1);
			iLGenerator.Emit(OpCodes.Ldloc_S, array2[5]);
			iLGenerator.Emit(OpCodes.Ldloc_S, array2[8]);
			iLGenerator.Emit(OpCodes.Ldc_I4_1);
			iLGenerator.Emit(OpCodes.Newobj, typeof(DynamicMethod).GetConstructor(new Type[5]
			{
				typeof(string),
				typeof(Type),
				typeof(Type[]),
				typeof(Type),
				typeof(bool)
			}));
			iLGenerator.Emit(OpCodes.Dup);
			iLGenerator.Emit(OpCodes.Ldloc_3);
			iLGenerator.Emit(OpCodes.Callvirt, Class192.smethod_0(typeof(DynamicMethod), GClass10.smethod_0(GClass10.smethod_0("___¤²___·_____", 18, 52), 233, 3), new Type[1] { typeof(bool) }));
			iLGenerator.Emit(OpCodes.Stloc_S, array2[9]);
			iLGenerator.Emit(OpCodes.Ldloc_S, array2[9]);
			iLGenerator.Emit(OpCodes.Callvirt, Class192.smethod_0(typeof(DynamicMethod), GClass10.smethod_0(GClass10.smethod_0("_:+_&1>26<___190", 238, 53), 177, 4), new Type[0]));
			iLGenerator.Emit(OpCodes.Stloc_S, array2[10]);
			iLGenerator.Emit(OpCodes.Call, Class192.smethod_0(typeof(SignatureHelper), GClass10.smethod_0(GClass10.smethod_0("ûÙÈðÓßÝÐêÝÎïÕÛôÙÐÌÙÎ", 135, 54), 59, 5), new Type[0]));
			iLGenerator.Emit(OpCodes.Stloc_S, array2[11]);
			iLGenerator.Emit(OpCodes.Ldloc_S, array2[11]);
			iLGenerator.Emit(OpCodes.Ldloc_S, array2[7]);
			iLGenerator.Emit(OpCodes.Ldnull);
			iLGenerator.Emit(OpCodes.Ldnull);
			iLGenerator.Emit(OpCodes.Callvirt, Class192.smethod_0(typeof(SignatureHelper), GClass10.smethod_0(GClass10.smethod_0("ÃææÃðå÷ïçìöñ", 39, 55), 165, 6), new Type[3]
			{
				typeof(Type[]),
				typeof(Type[][]),
				typeof(Type[][])
			}));
			iLGenerator.Emit(OpCodes.Ldloc_S, array2[10]);
			iLGenerator.Emit(OpCodes.Ldloc_S, array2[11]);
			iLGenerator.Emit(OpCodes.Callvirt, Class192.smethod_0(typeof(SignatureHelper), GClass10.smethod_0(GClass10.smethod_0("º__®________", 199, 56), 58, 7), new Type[0]));
			iLGenerator.Emit(OpCodes.Callvirt, Class192.smethod_0(typeof(DynamicILInfo), GClass10.smethod_0(GClass10.smethod_0(")__6____)______\b_", 143, 57), 245, 8), new Type[1] { typeof(byte[]) }));
			iLGenerator.Emit(OpCodes.Ldarg_0);
			iLGenerator.Emit(OpCodes.Callvirt, Class192.smethod_0(typeof(BinaryReader), GClass10.smethod_0(GClass10.smethod_0("÷ÀÄÁçÊÊÉÀÄË", 27, 58), 190, 9), new Type[0]));
			iLGenerator.Emit(OpCodes.Brfalse_S, array[4]);
			iLGenerator.Emit(OpCodes.Ldarg_0);
			iLGenerator.Emit(OpCodes.Ldarg_0);
			iLGenerator.Emit(OpCodes.Call, (MethodInfo)typeof(Class187).Module.ResolveMethod(100666482));
			iLGenerator.Emit(OpCodes.Call, (MethodInfo)typeof(Class187).Module.ResolveMethod(100666483));
			iLGenerator.Emit(OpCodes.Stloc_S, array2[16]);
			iLGenerator.Emit(OpCodes.Ldarg_0);
			iLGenerator.Emit(OpCodes.Call, (MethodInfo)typeof(Class187).Module.ResolveMethod(100666482));
			iLGenerator.Emit(OpCodes.Stloc_S, array2[17]);
			iLGenerator.Emit(OpCodes.Ldc_I4_0);
			iLGenerator.Emit(OpCodes.Stloc_S, array2[18]);
			iLGenerator.Emit(OpCodes.Br_S, array[5]);
			iLGenerator.MarkLabel(array[6]);
			iLGenerator.Emit(OpCodes.Ldarg_0);
			iLGenerator.Emit(OpCodes.Call, (MethodInfo)typeof(Class187).Module.ResolveMethod(100666482));
			iLGenerator.Emit(OpCodes.Stloc_S, array2[19]);
			iLGenerator.Emit(OpCodes.Ldarg_0);
			iLGenerator.Emit(OpCodes.Call, (MethodInfo)typeof(Class187).Module.ResolveMethod(100666487));
			iLGenerator.Emit(OpCodes.Stloc_S, array2[20]);
			iLGenerator.Emit(OpCodes.Ldloc_S, array2[10]);
			iLGenerator.Emit(OpCodes.Ldloc_S, array2[20]);
			iLGenerator.Emit(OpCodes.Callvirt, Class192.smethod_0(typeof(Type), GClass10.smethod_0(GClass10.smethod_0("___¶½___¡_____", 46, 59), 199, 10), new Type[0]));
			iLGenerator.Emit(OpCodes.Callvirt, Class192.smethod_0(typeof(DynamicILInfo), GClass10.smethod_0(GClass10.smethod_0("àÂÓóÈÌÂÉáÈÕ", 73, 60), 238, 11), new Type[1] { typeof(RuntimeTypeHandle) }));
			iLGenerator.Emit(OpCodes.Call, Class192.smethod_0(typeof(BitConverter), GClass10.smethod_0(GClass10.smethod_0("_]LzAL]K", 14, 61), 54, 12), new Type[1] { typeof(int) }));
			iLGenerator.Emit(OpCodes.Ldloc_S, array2[16]);
			iLGenerator.Emit(OpCodes.Ldloc_S, array2[19]);
			iLGenerator.Emit(OpCodes.Callvirt, Class192.smethod_0(typeof(Array), GClass10.smethod_0(GClass10.smethod_0("_¢½__¢", 212, 62), 25, 13), new Type[2]
			{
				typeof(Array),
				typeof(int)
			}));
			iLGenerator.Emit(OpCodes.Ldloc_S, array2[18]);
			iLGenerator.Emit(OpCodes.Ldc_I4_1);
			iLGenerator.Emit(OpCodes.Add);
			iLGenerator.Emit(OpCodes.Stloc_S, array2[18]);
			iLGenerator.MarkLabel(array[5]);
			iLGenerator.Emit(OpCodes.Ldloc_S, array2[18]);
			iLGenerator.Emit(OpCodes.Ldloc_S, array2[17]);
			iLGenerator.Emit(OpCodes.Blt_S, array[6]);
			iLGenerator.Emit(OpCodes.Ldloc_S, array2[10]);
			iLGenerator.Emit(OpCodes.Ldloc_S, array2[16]);
			iLGenerator.Emit(OpCodes.Callvirt, Class192.smethod_0(typeof(DynamicILInfo), GClass10.smethod_0(GClass10.smethod_0("ýËÚëÖÍËÞÚÇÁÀÝ", 90, 63), 244, 14), new Type[1] { typeof(byte[]) }));
			iLGenerator.MarkLabel(array[4]);
			iLGenerator.Emit(OpCodes.Ldarg_0);
			iLGenerator.Emit(OpCodes.Ldarg_0);
			iLGenerator.Emit(OpCodes.Call, (MethodInfo)typeof(Class187).Module.ResolveMethod(100666482));
			iLGenerator.Emit(OpCodes.Call, (MethodInfo)typeof(Class187).Module.ResolveMethod(100666483));
			iLGenerator.Emit(OpCodes.Stloc_S, array2[12]);
			iLGenerator.Emit(OpCodes.Ldarg_0);
			iLGenerator.Emit(OpCodes.Call, (MethodInfo)typeof(Class187).Module.ResolveMethod(100666482));
			iLGenerator.Emit(OpCodes.Stloc_S, array2[13]);
			iLGenerator.Emit(OpCodes.Ldc_I4_0);
			iLGenerator.Emit(OpCodes.Stloc_S, array2[21]);
			iLGenerator.Emit(OpCodes.Br, array[7]);
			iLGenerator.MarkLabel(array[20]);
			iLGenerator.Emit(OpCodes.Ldarg_0);
			iLGenerator.Emit(OpCodes.Callvirt, Class192.smethod_0(typeof(BinaryReader), GClass10.smethod_0(GClass10.smethod_0("_¤_¥__µ¤", 198, 64), 7, 15), new Type[0]));
			iLGenerator.Emit(OpCodes.Stloc_S, array2[22]);
			iLGenerator.Emit(OpCodes.Ldc_I4_M1);
			iLGenerator.Emit(OpCodes.Stloc_S, array2[23]);
			iLGenerator.Emit(OpCodes.Ldc_I4_M1);
			iLGenerator.Emit(OpCodes.Stloc_S, array2[24]);
			iLGenerator.Emit(OpCodes.Ldloc_S, array2[22]);
			iLGenerator.Emit(OpCodes.Switch, new System.Reflection.Emit.Label[8]
			{
				array[8],
				array[8],
				array[9],
				array[9],
				array[10],
				array[11],
				array[12],
				array[13]
			});
			iLGenerator.Emit(OpCodes.Br, array[14]);
			iLGenerator.MarkLabel(array[8]);
			iLGenerator.Emit(OpCodes.Ldloc_S, array2[22]);
			iLGenerator.Emit(OpCodes.Ldarg_0);
			iLGenerator.Emit(OpCodes.Call, (MethodInfo)typeof(Class187).Module.ResolveMethod(100666488));
			iLGenerator.Emit(OpCodes.Stloc_S, array2[27]);
			iLGenerator.Emit(OpCodes.Ldloc_S, array2[10]);
			iLGenerator.Emit(OpCodes.Ldloc_S, array2[27]);
			iLGenerator.Emit(OpCodes.Callvirt, Class192.smethod_0(typeof(Type), GClass10.smethod_0(GClass10.smethod_0("___¦­___±_____", 77, 65), 180, 16), new Type[0]));
			iLGenerator.Emit(OpCodes.Callvirt, Class192.smethod_0(typeof(DynamicILInfo), GClass10.smethod_0(GClass10.smethod_0("º__©____»__", 106, 66), 151, 17), new Type[1] { typeof(RuntimeTypeHandle) }));
			iLGenerator.Emit(OpCodes.Stloc_S, array2[23]);
			iLGenerator.Emit(OpCodes.Br, array[15]);
			iLGenerator.MarkLabel(array[9]);
			iLGenerator.Emit(OpCodes.Ldloc_S, array2[22]);
			iLGenerator.Emit(OpCodes.Ldarg_0);
			iLGenerator.Emit(OpCodes.Call, (MethodInfo)typeof(Class187).Module.ResolveMethod(100666491));
			iLGenerator.Emit(OpCodes.Stloc_S, array2[28]);
			iLGenerator.Emit(OpCodes.Ldloc_S, array2[28]);
			iLGenerator.Emit(OpCodes.Callvirt, Class192.smethod_0(typeof(MemberInfo), GClass10.smethod_0(GClass10.smethod_0("kixSHio`m~ebkXu|i", 33, 67), 45, 18), new Type[0]));
			iLGenerator.Emit(OpCodes.Stloc_S, array2[29]);
			iLGenerator.Emit(OpCodes.Ldloc_S, array2[29]);
			iLGenerator.Emit(OpCodes.Ldnull);
			iLGenerator.Emit(OpCodes.Call, Class192.smethod_0(typeof(Type), GClass10.smethod_0(GClass10.smethod_0("±®__°»_«¿²·ª§", 27, 68), 197, 19), new Type[2]
			{
				typeof(Type),
				typeof(Type)
			}));
			iLGenerator.Emit(OpCodes.Brfalse_S, array[16]);
			iLGenerator.Emit(OpCodes.Ldloc_S, array2[10]);
			iLGenerator.Emit(OpCodes.Ldloc_S, array2[28]);
			iLGenerator.Emit(OpCodes.Callvirt, Class192.smethod_0(typeof(MethodBase), GClass10.smethod_0(GClass10.smethod_0("_¶§__¶§»¼·_²½·¿¶", 184, 69), 107, 20), new Type[0]));
			iLGenerator.Emit(OpCodes.Ldloc_S, array2[29]);
			iLGenerator.Emit(OpCodes.Callvirt, Class192.smethod_0(typeof(Type), GClass10.smethod_0(GClass10.smethod_0("ýÿîÅÎãêÿÒûôþöÿ", 60, 70), 166, 21), new Type[0]));
			iLGenerator.Emit(OpCodes.Callvirt, Class192.smethod_0(typeof(DynamicILInfo), GClass10.smethod_0(GClass10.smethod_0("_¢³__¬¢©__µ", 211, 71), 20, 22), new Type[2]
			{
				typeof(RuntimeMethodHandle),
				typeof(RuntimeTypeHandle)
			}));
			iLGenerator.Emit(OpCodes.Stloc_S, array2[23]);
			iLGenerator.Emit(OpCodes.Br, array[15]);
			iLGenerator.MarkLabel(array[16]);
			iLGenerator.Emit(OpCodes.Ldloc_S, array2[10]);
			iLGenerator.Emit(OpCodes.Ldloc_S, array2[28]);
			iLGenerator.Emit(OpCodes.Callvirt, Class192.smethod_0(typeof(MethodBase), GClass10.smethod_0(GClass10.smethod_0("tvgL^vg{|w[r}w_v", 50, 72), 33, 23), new Type[0]));
			iLGenerator.Emit(OpCodes.Callvirt, Class192.smethod_0(typeof(DynamicILInfo), GClass10.smethod_0(GClass10.smethod_0("_'6_-)',_-0", 141, 73), 207, 24), new Type[1] { typeof(RuntimeMethodHandle) }));
			iLGenerator.Emit(OpCodes.Stloc_S, array2[23]);
			iLGenerator.Emit(OpCodes.Br, array[15]);
			iLGenerator.MarkLabel(array[10]);
			iLGenerator.Emit(OpCodes.Ldloc_S, array2[10]);
			iLGenerator.Emit(OpCodes.Ldarg_0);
			iLGenerator.Emit(OpCodes.Call, (MethodInfo)typeof(Class187).Module.ResolveMethod(100666486));
			iLGenerator.Emit(OpCodes.Callvirt, Class192.smethod_0(typeof(DynamicILInfo), GClass10.smethod_0(GClass10.smethod_0("_-<_'#-&_':", 203, 74), 131, 25), new Type[1] { typeof(string) }));
			iLGenerator.Emit(OpCodes.Stloc_S, array2[23]);
			iLGenerator.Emit(OpCodes.Br, array[15]);
			iLGenerator.MarkLabel(array[11]);
			iLGenerator.Emit(OpCodes.Ldarg_0);
			iLGenerator.Emit(OpCodes.Call, (MethodInfo)typeof(Class187).Module.ResolveMethod(100666486));
			iLGenerator.Emit(OpCodes.Stloc_S, array2[25]);
			iLGenerator.Emit(OpCodes.Ldarg_0);
			iLGenerator.Emit(OpCodes.Call, (MethodInfo)typeof(Class187).Module.ResolveMethod(100666487));
			iLGenerator.Emit(OpCodes.Stloc_S, array2[26]);
			iLGenerator.Emit(OpCodes.Ldloc_S, array2[10]);
			iLGenerator.Emit(OpCodes.Ldloc_S, array2[26]);
			iLGenerator.Emit(OpCodes.Ldloc_S, array2[25]);
			iLGenerator.Emit(OpCodes.Ldc_I4_S, (sbyte)102);
			iLGenerator.Emit(OpCodes.Callvirt, Class192.smethod_0(typeof(Type), GClass10.smethod_0(GClass10.smethod_0("ÙûêØ÷ûòú", 108, 75), 242, 26), new Type[2]
			{
				typeof(string),
				typeof(BindingFlags)
			}));
			iLGenerator.Emit(OpCodes.Callvirt, Class192.smethod_0(typeof(FieldInfo), GClass10.smethod_0(GClass10.smethod_0("___²«____¥_____", 122, 76), 151, 27), new Type[0]));
			iLGenerator.Emit(OpCodes.Callvirt, Class192.smethod_0(typeof(DynamicILInfo), GClass10.smethod_0(GClass10.smethod_0("ûÙÈèÓ×ÙÒúÓÎ", 217, 77), 101, 28), new Type[1] { typeof(RuntimeFieldHandle) }));
			iLGenerator.Emit(OpCodes.Stloc_S, array2[23]);
			iLGenerator.Emit(OpCodes.Br, array[15]);
			iLGenerator.MarkLabel(array[12]);
			iLGenerator.Emit(OpCodes.Ldloc_S, array2[10]);
			iLGenerator.Emit(OpCodes.Ldtoken, typeof(Class187));
			iLGenerator.Emit(OpCodes.Call, Class192.smethod_0(typeof(Type), GClass10.smethod_0(GClass10.smethod_0("__±_¼µ__·ª__¤«¡©_", 94, 78), 155, 29), new Type[1] { typeof(RuntimeTypeHandle) }));
			iLGenerator.Emit(OpCodes.Callvirt, Class192.smethod_0(typeof(Type), GClass10.smethod_0(GClass10.smethod_0("éëúÑÃáêûâë", 121, 79), 247, 30), new Type[0]));
			iLGenerator.Emit(OpCodes.Ldarg_0);
			iLGenerator.Emit(OpCodes.Call, (MethodInfo)typeof(Class187).Module.ResolveMethod(100666482));
			iLGenerator.Emit(OpCodes.Callvirt, Class192.smethod_0(typeof(Module), GClass10.smethod_0(GClass10.smethod_0("°______¤____", 153, 80), 123, 31), new Type[1] { typeof(int) }));
			iLGenerator.Emit(OpCodes.Callvirt, Class192.smethod_0(typeof(FieldInfo), GClass10.smethod_0(GClass10.smethod_0("_º«__¶º³»_¾±»³º", 91, 81), 132, 32), new Type[0]));
			iLGenerator.Emit(OpCodes.Callvirt, Class192.smethod_0(typeof(DynamicILInfo), GClass10.smethod_0(GClass10.smethod_0("IkzZaek`Ha|", 24, 82), 22, 33), new Type[1] { typeof(RuntimeFieldHandle) }));
			iLGenerator.Emit(OpCodes.Stloc_S, array2[23]);
			iLGenerator.Emit(OpCodes.Br, array[15]);
			iLGenerator.MarkLabel(array[13]);
			iLGenerator.Emit(OpCodes.Ldarg_0);
			iLGenerator.Emit(OpCodes.Call, (MethodInfo)typeof(Class187).Module.ResolveMethod(100666493));
			iLGenerator.Emit(OpCodes.Stloc_S, array2[30]);
			iLGenerator.Emit(OpCodes.Ldarg_0);
			iLGenerator.Emit(OpCodes.Call, (MethodInfo)typeof(Class187).Module.ResolveMethod(100666482));
			iLGenerator.Emit(OpCodes.Stloc_S, array2[31]);
			iLGenerator.Emit(OpCodes.Ldloc_S, array2[31]);
			iLGenerator.Emit(OpCodes.Newarr, typeof(Type));
			iLGenerator.Emit(OpCodes.Stloc_S, array2[32]);
			iLGenerator.Emit(OpCodes.Ldc_I4_0);
			iLGenerator.Emit(OpCodes.Stloc_S, array2[34]);
			iLGenerator.Emit(OpCodes.Br_S, array[17]);
			iLGenerator.MarkLabel(array[18]);
			iLGenerator.Emit(OpCodes.Ldloc_S, array2[32]);
			iLGenerator.Emit(OpCodes.Ldloc_S, array2[34]);
			iLGenerator.Emit(OpCodes.Ldarg_0);
			iLGenerator.Emit(OpCodes.Call, (MethodInfo)typeof(Class187).Module.ResolveMethod(100666487));
			iLGenerator.Emit(OpCodes.Stelem_Ref);
			iLGenerator.Emit(OpCodes.Ldloc_S, array2[34]);
			iLGenerator.Emit(OpCodes.Ldc_I4_1);
			iLGenerator.Emit(OpCodes.Add);
			iLGenerator.Emit(OpCodes.Stloc_S, array2[34]);
			iLGenerator.MarkLabel(array[17]);
			iLGenerator.Emit(OpCodes.Ldloc_S, array2[34]);
			iLGenerator.Emit(OpCodes.Ldloc_S, array2[31]);
			iLGenerator.Emit(OpCodes.Blt_S, array[18]);
			iLGenerator.Emit(OpCodes.Ldloc_S, array2[30]);
			iLGenerator.Emit(OpCodes.Callvirt, Class192.smethod_0(typeof(MemberInfo), GClass10.smethod_0(GClass10.smethod_0("MO^unOIFKXCDM~SZO", 212, 83), 254, 34), new Type[0]));
			iLGenerator.Emit(OpCodes.Stloc_S, array2[33]);
			iLGenerator.Emit(OpCodes.Ldloc_S, array2[33]);
			iLGenerator.Emit(OpCodes.Ldnull);
			iLGenerator.Emit(OpCodes.Call, Class192.smethod_0(typeof(Type), GClass10.smethod_0(GClass10.smethod_0("(7__)\"62&+.3>", 123, 84), 60, 35), new Type[2]
			{
				typeof(Type),
				typeof(Type)
			}));
			iLGenerator.Emit(OpCodes.Brfalse_S, array[19]);
			iLGenerator.Emit(OpCodes.Ldloc_S, array2[10]);
			iLGenerator.Emit(OpCodes.Ldloc_S, array2[30]);
			iLGenerator.Emit(OpCodes.Castclass, typeof(MethodInfo));
			iLGenerator.Emit(OpCodes.Ldloc_S, array2[32]);
			iLGenerator.Emit(OpCodes.Callvirt, Class192.smethod_0(typeof(MethodInfo), GClass10.smethod_0(GClass10.smethod_0("ðÜÖØúØÓØÏÔÞðØÉÕÒÙ", 118, 85), 203, 36), new Type[1] { typeof(Type[]) }));
			iLGenerator.Emit(OpCodes.Callvirt, Class192.smethod_0(typeof(MethodBase), GClass10.smethod_0(GClass10.smethod_0("ìîÿÔÆîÿãäïÃêåïçî", 106, 86), 225, 37), new Type[0]));
			iLGenerator.Emit(OpCodes.Ldloc_S, array2[33]);
			iLGenerator.Emit(OpCodes.Callvirt, Class192.smethod_0(typeof(Type), GClass10.smethod_0(GClass10.smethod_0("___¬§___»_____", 149, 87), 102, 38), new Type[0]));
			iLGenerator.Emit(OpCodes.Callvirt, Class192.smethod_0(typeof(DynamicILInfo), GClass10.smethod_0(GClass10.smethod_0("WudD_{u~V_b", 143, 88), 159, 39), new Type[2]
			{
				typeof(RuntimeMethodHandle),
				typeof(RuntimeTypeHandle)
			}));
			iLGenerator.Emit(OpCodes.Stloc_S, array2[23]);
			iLGenerator.Emit(OpCodes.Br_S, array[15]);
			iLGenerator.MarkLabel(array[19]);
			iLGenerator.Emit(OpCodes.Ldloc_S, array2[10]);
			iLGenerator.Emit(OpCodes.Ldloc_S, array2[30]);
			iLGenerator.Emit(OpCodes.Castclass, typeof(MethodInfo));
			iLGenerator.Emit(OpCodes.Ldloc_S, array2[32]);
			iLGenerator.Emit(OpCodes.Callvirt, Class192.smethod_0(typeof(MethodInfo), GClass10.smethod_0(GClass10.smethod_0("oCIGeGLGPKAoGVJMF", 216, 89), 250, 40), new Type[1] { typeof(Type[]) }));
			iLGenerator.Emit(OpCodes.Callvirt, Class192.smethod_0(typeof(MethodBase), GClass10.smethod_0(GClass10.smethod_0("ìîÿÔÆîÿãäïÃêåïçî", 117, 90), 254, 41), new Type[0]));
			iLGenerator.Emit(OpCodes.Callvirt, Class192.smethod_0(typeof(DynamicILInfo), GClass10.smethod_0(GClass10.smethod_0("VteE~zt_W~c", 60, 91), 45, 42), new Type[1] { typeof(RuntimeMethodHandle) }));
			iLGenerator.Emit(OpCodes.Stloc_S, array2[23]);
			iLGenerator.Emit(OpCodes.Br_S, array[15]);
			iLGenerator.MarkLabel(array[14]);
			iLGenerator.Emit(OpCodes.Ldstr, GClass10.smethod_0(GClass10.smethod_0("©______Ü_____Ò", 198, 92), 58, 43));
			iLGenerator.Emit(OpCodes.Call, Class192.smethod_0(typeof(Environment), GClass10.smethod_0(GClass10.smethod_0("½___½___", 56, 93), 195, 44), new Type[1] { typeof(string) }));
			iLGenerator.MarkLabel(array[15]);
			iLGenerator.Emit(OpCodes.Ldarg_0);
			iLGenerator.Emit(OpCodes.Call, (MethodInfo)typeof(Class187).Module.ResolveMethod(100666482));
			iLGenerator.Emit(OpCodes.Stloc_S, array2[24]);
			iLGenerator.Emit(OpCodes.Ldloc_S, array2[23]);
			iLGenerator.Emit(OpCodes.Call, Class192.smethod_0(typeof(BitConverter), GClass10.smethod_0(GClass10.smethod_0("FduCxudr", 87, 94), 86, 45), new Type[1] { typeof(int) }));
			iLGenerator.Emit(OpCodes.Ldloc_S, array2[12]);
			iLGenerator.Emit(OpCodes.Ldloc_S, array2[24]);
			iLGenerator.Emit(OpCodes.Callvirt, Class192.smethod_0(typeof(Array), GClass10.smethod_0(GClass10.smethod_0("Dhw~Sh", 237, 95), 234, 46), new Type[2]
			{
				typeof(Array),
				typeof(int)
			}));
			iLGenerator.Emit(OpCodes.Ldloc_S, array2[21]);
			iLGenerator.Emit(OpCodes.Ldc_I4_1);
			iLGenerator.Emit(OpCodes.Add);
			iLGenerator.Emit(OpCodes.Stloc_S, array2[21]);
			iLGenerator.MarkLabel(array[7]);
			iLGenerator.Emit(OpCodes.Ldloc_S, array2[21]);
			iLGenerator.Emit(OpCodes.Ldloc_S, array2[13]);
			iLGenerator.Emit(OpCodes.Blt, array[20]);
			iLGenerator.Emit(OpCodes.Ldloc_S, array2[10]);
			iLGenerator.Emit(OpCodes.Ldloc_S, array2[12]);
			iLGenerator.Emit(OpCodes.Ldloc_2);
			iLGenerator.Emit(OpCodes.Callvirt, Class192.smethod_0(typeof(DynamicILInfo), GClass10.smethod_0(GClass10.smethod_0("ïÙÈÿÓØÙ", 43, 96), 151, 47), new Type[2]
			{
				typeof(byte[]),
				typeof(int)
			}));
			iLGenerator.Emit(OpCodes.Ldloc_S, array2[9]);
			iLGenerator.Emit(OpCodes.Ret);
			delegate49_0 = (Delegate49)dynamicMethod.CreateDelegate(typeof(Delegate49));
		}
		return delegate49_0(binaryReader_0);
	}

	private static string smethod_4(this BinaryReader binaryReader_0)
	{
		return Encoding.UTF8.GetString(smethod_1(binaryReader_0, smethod_0(binaryReader_0)));
	}

	private static Type smethod_5(BinaryReader binaryReader_0)
	{
		return smethod_6(binaryReader_0.ReadByte(), binaryReader_0);
	}

	private static Type smethod_6(byte byte_1, BinaryReader binaryReader_0)
	{
		if (byte_1 == 1)
		{
			int metadataToken = smethod_0(binaryReader_0);
			bool num = binaryReader_0.ReadBoolean();
			Type type = typeof(Class187).Module.ResolveType(metadataToken);
			if (!num)
			{
				return type;
			}
			return smethod_7(binaryReader_0, type);
		}
		string typeName = smethod_4(binaryReader_0);
		bool num2 = binaryReader_0.ReadBoolean();
		Type type2 = Type.GetType(typeName);
		if (!num2)
		{
			return type2;
		}
		return smethod_7(binaryReader_0, type2);
	}

	private static Type smethod_7(BinaryReader binaryReader_0, Type type_0)
	{
		int num = smethod_0(binaryReader_0);
		Type[] array = new Type[num];
		for (int i = 0; i < num; i++)
		{
			array[i] = smethod_5(binaryReader_0);
		}
		return type_0.MakeGenericType(array);
	}

	private static Type smethod_8()
	{
		if (func_0 == null)
		{
			Type type = Type.GetType(GClass10.smethod_0("_«¡¦·¿ü_»³µ¼½¡¦»±¡ü_¦³±¹__³¿·_·¾¢·_", 210, 97));
			if (type == null)
			{
				return new StackTrace(5).GetFrame(0).GetMethod().DeclaringType;
			}
			MethodInfo method = typeof(StackTrace).GetMethod(GClass10.smethod_0("3_\0'\0___2____\a=_\0_____", 116, 98), BindingFlags.Static | BindingFlags.NonPublic);
			if (method == null)
			{
				return new StackTrace(5).GetFrame(0).GetMethod().DeclaringType;
			}
			DynamicMethod dynamicMethod = new DynamicMethod(GClass10.smethod_0("0__$____#____1___", 119, 99), typeof(MethodBase), new Type[1] { typeof(int) }, typeof(StackTrace), skipVisibility: true);
			ILGenerator iLGenerator = dynamicMethod.GetILGenerator();
			iLGenerator.DeclareLocal(type);
			ConstructorInfo constructor = type.GetConstructor(new Type[2]
			{
				typeof(bool),
				typeof(Thread)
			});
			if (constructor != null)
			{
				iLGenerator.Emit(OpCodes.Ldc_I4_0);
				iLGenerator.Emit(OpCodes.Ldnull);
			}
			else if ((constructor = type.GetConstructor(new Type[1] { typeof(Thread) })) != null)
			{
				iLGenerator.Emit(OpCodes.Ldnull);
			}
			iLGenerator.Emit(OpCodes.Newobj, constructor);
			iLGenerator.Emit(OpCodes.Stloc_0);
			iLGenerator.Emit(OpCodes.Ldloc_0);
			iLGenerator.Emit(OpCodes.Ldarg_0);
			if (method.GetParameters()[2].ParameterType == typeof(bool))
			{
				iLGenerator.Emit(OpCodes.Ldc_I4_0);
			}
			iLGenerator.Emit(OpCodes.Ldnull);
			iLGenerator.Emit(OpCodes.Call, method);
			iLGenerator.Emit(OpCodes.Ldloc_0);
			iLGenerator.Emit(OpCodes.Ldc_I4_0);
			iLGenerator.Emit(OpCodes.Callvirt, type.GetMethod(GClass10.smethod_0("¬__¦_____©___", 235, 100)));
			iLGenerator.Emit(OpCodes.Ret);
			func_0 = (Func<int, MethodBase>)dynamicMethod.CreateDelegate(typeof(Func<int, MethodBase>));
		}
		return func_0(5).DeclaringType;
	}

	private static MethodBase smethod_9(byte byte_1, BinaryReader binaryReader_0)
	{
		Type type;
		Type[] array;
		string text;
		if (byte_1 == 3)
		{
			int metadataToken = smethod_0(binaryReader_0);
			bool num = binaryReader_0.ReadBoolean();
			MethodBase methodBase = typeof(Class187).Module.ResolveMethod(metadataToken);
			if (!num)
			{
				return methodBase;
			}
			type = smethod_5(binaryReader_0);
			int num2 = smethod_0(binaryReader_0);
			array = new Type[num2];
			for (int i = 0; i < num2; i++)
			{
				array[i] = smethod_5(binaryReader_0);
			}
			text = methodBase.Name;
			if (methodBase.Name != GClass10.smethod_0("ä©¾¥_", 202, 101))
			{
				return smethod_10(methodBase.Name, methodBase.GetGenericArguments().Length, type, array);
			}
		}
		else
		{
			text = smethod_4(binaryReader_0);
			type = smethod_5(binaryReader_0);
			int num3 = smethod_0(binaryReader_0);
			array = new Type[num3];
			for (int j = 0; j < num3; j++)
			{
				array[j] = smethod_5(binaryReader_0);
			}
			bool num4 = binaryReader_0.ReadBoolean();
			int int_ = 0;
			if (num4)
			{
				int_ = smethod_0(binaryReader_0);
			}
			if (num4 && text != GClass10.smethod_0("S_\t__", 125, 102))
			{
				MethodBase methodBase2 = smethod_10(text, int_, type, array);
				if (methodBase2 != null)
				{
					return methodBase2;
				}
			}
		}
		if (text == GClass10.smethod_0("é¤³_µ", 199, 103))
		{
			return type.GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, array, null);
		}
		return type.GetMethod(text, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic, null, array, null);
	}

	private static MethodBase smethod_10(string string_0, int int_0, Type type_0, Type[] type_1)
	{
		MethodInfo[] methods = type_0.GetMethods(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		int num = 0;
		MethodInfo methodInfo;
		while (true)
		{
			if (num < methods.Length)
			{
				methodInfo = methods[num];
				if (!(string_0 != methodInfo.Name))
				{
					ParameterInfo[] parameters = methodInfo.GetParameters();
					if (parameters.Length == type_1.Length)
					{
						bool flag = true;
						for (int i = 0; i < parameters.Length; i++)
						{
							Type parameterType = parameters[i].ParameterType;
							Type type = type_1[i];
							if (parameterType.IsGenericType && type.IsGenericType)
							{
								if (parameterType.GetGenericTypeDefinition() != type.GetGenericTypeDefinition())
								{
									flag = false;
								}
							}
							else if (parameterType != type)
							{
								flag = false;
							}
						}
						if (flag && methodInfo.GetGenericArguments().Length == int_0)
						{
							break;
						}
					}
				}
				num++;
				continue;
			}
			return null;
		}
		return methodInfo;
	}

	private static MethodBase smethod_11(BinaryReader binaryReader_0)
	{
		return smethod_9(binaryReader_0.ReadByte(), binaryReader_0);
	}
}
public class GClass8
{
	private class Class188
	{
		private Struct85 struct85_0;

		private Struct85 struct85_1;

		private Struct86 struct86_0 = new Struct86(8);

		private Struct86[] struct86_1 = new Struct86[16];

		private Struct86[] struct86_2 = new Struct86[16];

		private uint uint_0;

		public void method_0(uint uint_1)
		{
			for (uint num = uint_0; num < uint_1; num++)
			{
				struct86_1[num] = new Struct86(3);
				struct86_2[num] = new Struct86(3);
			}
			uint_0 = uint_1;
		}

		public void method_1()
		{
			struct85_0.method_0();
			for (uint num = 0u; num < uint_0; num++)
			{
				struct86_1[num].method_0();
				struct86_2[num].method_0();
			}
			struct85_1.method_0();
			struct86_0.method_0();
		}

		public uint method_2(Class190 class190_0, uint uint_1)
		{
			if (struct85_0.method_1(class190_0) == 0)
			{
				return struct86_1[uint_1].method_1(class190_0);
			}
			uint num = 8u;
			if (struct85_1.method_1(class190_0) == 0)
			{
				return num + struct86_2[uint_1].method_1(class190_0);
			}
			num += 8;
			return num + struct86_0.method_1(class190_0);
		}
	}

	private class Class189
	{
		private struct Struct84
		{
			private Struct85[] struct85_0;

			public void method_0()
			{
				struct85_0 = new Struct85[768];
			}

			public void method_1()
			{
				for (int i = 0; i < 768; i++)
				{
					struct85_0[i].method_0();
				}
			}

			public byte method_2(Class190 class190_0)
			{
				uint num = 1u;
				do
				{
					num = (num << 1) | struct85_0[num].method_1(class190_0);
				}
				while (num < 256);
				return (byte)num;
			}

			public byte method_3(Class190 class190_0, byte byte_0)
			{
				uint num = 1u;
				do
				{
					uint num2 = (uint)(byte_0 >> 7) & 1u;
					byte_0 <<= 1;
					uint num3 = struct85_0[(1 + num2 << 8) + num].method_1(class190_0);
					num = (num << 1) | num3;
					if (num2 != num3)
					{
						while (num < 256)
						{
							num = (num << 1) | struct85_0[num].method_1(class190_0);
						}
						break;
					}
				}
				while (num < 256);
				return (byte)num;
			}
		}

		private Struct84[] struct84_0;

		private int int_0;

		private int int_1;

		private uint uint_0;

		public void method_0(int int_2, int int_3)
		{
			if (struct84_0 == null || int_1 != int_3 || int_0 != int_2)
			{
				int_0 = int_2;
				uint_0 = (uint)((1 << int_2) - 1);
				int_1 = int_3;
				uint num = (uint)(1 << int_1 + int_0);
				struct84_0 = new Struct84[num];
				for (uint num2 = 0u; num2 < num; num2++)
				{
					struct84_0[num2].method_0();
				}
			}
		}

		public void method_1()
		{
			uint num = (uint)(1 << int_1 + int_0);
			for (uint num2 = 0u; num2 < num; num2++)
			{
				struct84_0[num2].method_1();
			}
		}

		private uint method_2(uint uint_1, byte byte_0)
		{
			return ((uint_1 & uint_0) << int_1) + (uint)(byte_0 >> 8 - int_1);
		}

		public byte method_3(Class190 class190_0, uint uint_1, byte byte_0)
		{
			return struct84_0[method_2(uint_1, byte_0)].method_2(class190_0);
		}

		public byte method_4(Class190 class190_0, uint uint_1, byte byte_0, byte byte_1)
		{
			return struct84_0[method_2(uint_1, byte_0)].method_3(class190_0, byte_1);
		}
	}

	private const bool bool_0 = default(bool);

	private uint uint_0;

	private uint uint_1;

	private Struct85[] struct85_0 = new Struct85[192];

	private Struct85[] struct85_1 = new Struct85[192];

	private Struct85[] struct85_2 = new Struct85[12];

	private Struct85[] struct85_3 = new Struct85[12];

	private Struct85[] struct85_4 = new Struct85[12];

	private Struct85[] struct85_5 = new Struct85[12];

	private Class188 class188_0 = new Class188();

	private Class189 class189_0 = new Class189();

	private GClass9 gclass9_0 = new GClass9();

	private Struct86 struct86_0 = new Struct86(4);

	private Struct85[] struct85_6 = new Struct85[114];

	private Struct86[] struct86_1 = new Struct86[4];

	private uint uint_2;

	private Class190 class190_0 = new Class190();

	private Class188 class188_1 = new Class188();

	public GClass8()
	{
		uint_0 = uint.MaxValue;
		for (int i = 0; i < 4L; i++)
		{
			struct86_1[i] = new Struct86(6);
		}
	}

	private void method_0(uint uint_3)
	{
		if (uint_0 != uint_3)
		{
			uint_0 = uint_3;
			uint_1 = Math.Max(uint_0, 1u);
			uint uint_4 = Math.Max(uint_1, 4096u);
			gclass9_0.method_0(uint_4);
		}
	}

	private void method_1(int int_0, int int_1)
	{
		if (int_0 > 8)
		{
			throw new Exception0();
		}
		if (int_1 > 8)
		{
			throw new Exception0();
		}
		class189_0.method_0(int_0, int_1);
	}

	private void method_2(int int_0)
	{
		if (int_0 > 4)
		{
			throw new Exception0();
		}
		uint num = (uint)(1 << int_0);
		class188_0.method_0(num);
		class188_1.method_0(num);
		uint_2 = num - 1;
	}

	private void method_3(Stream stream_0, Stream stream_1)
	{
		class190_0.method_0(stream_0);
		gclass9_0.method_1(stream_1, bool_0: false);
		for (uint num = 0u; num < 12; num++)
		{
			for (uint num2 = 0u; num2 <= uint_2; num2++)
			{
				uint num3 = (num << 4) + num2;
				struct85_0[num3].method_0();
				struct85_1[num3].method_0();
			}
			struct85_2[num].method_0();
			struct85_3[num].method_0();
			struct85_4[num].method_0();
			struct85_5[num].method_0();
		}
		class189_0.method_1();
		for (uint num = 0u; num < 4; num++)
		{
			struct86_1[num].method_0();
		}
		for (uint num = 0u; num < 114; num++)
		{
			struct85_6[num].method_0();
		}
		class188_0.method_1();
		class188_1.method_1();
		struct86_0.method_0();
	}

	public void method_4(Stream stream_0, Stream stream_1, long long_0)
	{
		method_3(stream_0, stream_1);
		Class191.Struct87 @struct = default(Class191.Struct87);
		@struct.method_0();
		uint num = 0u;
		uint num2 = 0u;
		uint num3 = 0u;
		uint num4 = 0u;
		ulong num5 = 0uL;
		if (0uL < (ulong)long_0)
		{
			if (struct85_0[@struct.uint_0 << 4].method_1(class190_0) != 0)
			{
				throw new Exception1();
			}
			@struct.method_1();
			byte byte_ = class189_0.method_3(class190_0, 0u, 0);
			gclass9_0.method_5(byte_);
			num5++;
		}
		while (num5 < (ulong)long_0)
		{
			uint num6 = (uint)(int)num5 & uint_2;
			if (struct85_0[(@struct.uint_0 << 4) + num6].method_1(class190_0) == 0)
			{
				byte byte_2 = gclass9_0.method_6(0u);
				byte byte_3 = (@struct.method_5() ? class189_0.method_3(class190_0, (uint)num5, byte_2) : class189_0.method_4(class190_0, (uint)num5, byte_2, gclass9_0.method_6(num)));
				gclass9_0.method_5(byte_3);
				@struct.method_1();
				num5++;
				continue;
			}
			uint num8;
			if (struct85_2[@struct.uint_0].method_1(class190_0) == 1)
			{
				if (struct85_3[@struct.uint_0].method_1(class190_0) == 0)
				{
					if (struct85_1[(@struct.uint_0 << 4) + num6].method_1(class190_0) == 0)
					{
						@struct.method_4();
						gclass9_0.method_5(gclass9_0.method_6(num));
						num5++;
						continue;
					}
				}
				else
				{
					uint num7;
					if (struct85_4[@struct.uint_0].method_1(class190_0) == 0)
					{
						num7 = num2;
					}
					else
					{
						if (struct85_5[@struct.uint_0].method_1(class190_0) == 0)
						{
							num7 = num3;
						}
						else
						{
							num7 = num4;
							num4 = num3;
						}
						num3 = num2;
					}
					num2 = num;
					num = num7;
				}
				num8 = class188_1.method_2(class190_0, num6) + 2;
				@struct.method_3();
			}
			else
			{
				num4 = num3;
				num3 = num2;
				num2 = num;
				num8 = 2 + class188_0.method_2(class190_0, num6);
				@struct.method_2();
				uint num9 = struct86_1[Class191.smethod_0(num8)].method_1(class190_0);
				if (num9 >= 4)
				{
					int num10 = (int)((num9 >> 1) - 1);
					num = (2 | (num9 & 1)) << num10;
					if (num9 < 14)
					{
						num += Struct86.smethod_0(struct85_6, num - num9 - 1, class190_0, num10);
					}
					else
					{
						num += class190_0.method_2(num10 - 4) << 4;
						num += struct86_0.method_2(class190_0);
					}
				}
				else
				{
					num = num9;
				}
			}
			if (num < gclass9_0.uint_0 + num5 && num < uint_1)
			{
				gclass9_0.method_4(num, num8);
				num5 += num8;
				continue;
			}
			if (num == uint.MaxValue)
			{
				break;
			}
			throw new Exception1();
		}
		gclass9_0.method_3();
		gclass9_0.method_2();
		class190_0.method_1();
	}

	public void method_5(byte[] byte_0)
	{
		if (byte_0.Length < 5)
		{
			throw new Exception0();
		}
		int int_ = byte_0[0] % 9;
		int num = byte_0[0] / 9;
		int int_2 = num % 5;
		int num2 = num / 5;
		if (num2 > 4)
		{
			throw new Exception0();
		}
		uint num3 = 0u;
		for (int i = 0; i < 4; i++)
		{
			num3 += (uint)(byte_0[1 + i] << i * 8);
		}
		method_0(num3);
		method_1(int_2, int_);
		method_2(num2);
	}
}
internal struct Struct85
{
	public const int int_0 = default(int);

	public const uint uint_0 = default(uint);

	private const int int_1 = default(int);

	private uint uint_1;

	public void method_0()
	{
		uint_1 = 1024u;
	}

	public uint method_1(Class190 class190_0)
	{
		uint num = (class190_0.uint_2 >> 11) * uint_1;
		if (class190_0.uint_1 < num)
		{
			class190_0.uint_2 = num;
			uint_1 += 2048 - uint_1 >> 5;
			if (class190_0.uint_2 < 16777216)
			{
				class190_0.uint_1 = (class190_0.uint_1 << 8) | (byte)class190_0.stream_0.ReadByte();
				class190_0.uint_2 <<= 8;
			}
			return 0u;
		}
		class190_0.uint_2 -= num;
		class190_0.uint_1 -= num;
		uint_1 -= uint_1 >> 5;
		if (class190_0.uint_2 < 16777216)
		{
			class190_0.uint_1 = (class190_0.uint_1 << 8) | (byte)class190_0.stream_0.ReadByte();
			class190_0.uint_2 <<= 8;
		}
		return 1u;
	}
}
internal class Class190
{
	public const uint uint_0 = default(uint);

	public uint uint_1;

	public uint uint_2;

	public Stream stream_0;

	public void method_0(Stream stream_1)
	{
		stream_0 = stream_1;
		uint_1 = 0u;
		uint_2 = uint.MaxValue;
		for (int i = 0; i < 5; i++)
		{
			uint_1 = (uint_1 << 8) | (byte)stream_0.ReadByte();
		}
	}

	public void method_1()
	{
		stream_0 = null;
	}

	public uint method_2(int int_0)
	{
		uint num = uint_2;
		uint num2 = uint_1;
		uint num3 = 0u;
		for (int num4 = int_0; num4 > 0; num4--)
		{
			num >>= 1;
			uint num5 = num2 - num >> 31;
			num2 -= num & (num5 - 1);
			num3 = (num3 << 1) | (1 - num5);
			if (num < 16777216)
			{
				num2 = (num2 << 8) | (byte)stream_0.ReadByte();
				num <<= 8;
			}
		}
		uint_2 = num;
		uint_1 = num2;
		return num3;
	}
}
internal struct Struct86
{
	private Struct85[] struct85_0;

	private int int_0;

	public Struct86(int int_1)
	{
		int_0 = int_1;
		struct85_0 = new Struct85[1 << int_1];
	}

	public void method_0()
	{
		for (uint num = 1u; num < 1 << int_0; num++)
		{
			struct85_0[num].method_0();
		}
	}

	public uint method_1(Class190 class190_0)
	{
		uint num = 1u;
		for (int num2 = int_0; num2 > 0; num2--)
		{
			num = (num << 1) + struct85_0[num].method_1(class190_0);
		}
		return num - (uint)(1 << int_0);
	}

	public uint method_2(Class190 class190_0)
	{
		uint num = 1u;
		uint num2 = 0u;
		for (int i = 0; i < int_0; i++)
		{
			uint num3 = struct85_0[num].method_1(class190_0);
			num <<= 1;
			num += num3;
			num2 |= num3 << i;
		}
		return num2;
	}

	public static uint smethod_0(Struct85[] struct85_1, uint uint_0, Class190 class190_0, int int_1)
	{
		uint num = 1u;
		uint num2 = 0u;
		for (int i = 0; i < int_1; i++)
		{
			uint num3 = struct85_1[uint_0 + num].method_1(class190_0);
			num <<= 1;
			num += num3;
			num2 |= num3 << i;
		}
		return num2;
	}
}
public class GClass9
{
	public uint uint_0;

	private byte[] byte_0;

	private uint uint_1;

	private Stream stream_0;

	private uint uint_2;

	private uint uint_3;

	public void method_0(uint uint_4)
	{
		if (uint_3 != uint_4)
		{
			byte_0 = new byte[uint_4];
		}
		uint_3 = uint_4;
		uint_1 = 0u;
		uint_2 = 0u;
	}

	public void method_1(Stream stream_1, bool bool_0)
	{
		method_2();
		stream_0 = stream_1;
		if (!bool_0)
		{
			uint_2 = 0u;
			uint_1 = 0u;
			uint_0 = 0u;
		}
	}

	public void method_2()
	{
		method_3();
		stream_0 = null;
	}

	public void method_3()
	{
		uint num = uint_1 - uint_2;
		if (num != 0)
		{
			stream_0.Write(byte_0, (int)uint_2, (int)num);
			if (uint_1 >= uint_3)
			{
				uint_1 = 0u;
			}
			uint_2 = uint_1;
		}
	}

	public void method_4(uint uint_4, uint uint_5)
	{
		uint num = uint_1 - uint_4 - 1;
		if (num >= uint_3)
		{
			num += uint_3;
		}
		while (uint_5 != 0)
		{
			if (num >= uint_3)
			{
				num = 0u;
			}
			byte_0[uint_1++] = byte_0[num++];
			if (uint_1 >= uint_3)
			{
				method_3();
			}
			uint_5--;
		}
	}

	public void method_5(byte byte_1)
	{
		byte_0[uint_1++] = byte_1;
		if (uint_1 >= uint_3)
		{
			method_3();
		}
	}

	public byte method_6(uint uint_4)
	{
		uint num = uint_1 - uint_4 - 1;
		if (num >= uint_3)
		{
			num += uint_3;
		}
		return byte_0[num];
	}
}
internal class Exception0 : ApplicationException
{
	public Exception0()
		: base("Invalid Parameter")
	{
	}
}
internal abstract class Class191
{
	public struct Struct87
	{
		public uint uint_0;

		public void method_0()
		{
			uint_0 = 0u;
		}

		public void method_1()
		{
			if (uint_0 < 4)
			{
				uint_0 = 0u;
			}
			else if (uint_0 < 10)
			{
				uint_0 -= 3u;
			}
			else
			{
				uint_0 -= 6u;
			}
		}

		public void method_2()
		{
			uint_0 = ((uint_0 < 7) ? 7u : 10u);
		}

		public void method_3()
		{
			uint_0 = ((uint_0 < 7) ? 8u : 11u);
		}

		public void method_4()
		{
			uint_0 = ((uint_0 < 7) ? 9u : 11u);
		}

		public bool method_5()
		{
			return uint_0 < 7;
		}
	}

	public const uint uint_0 = default(uint);

	public const uint uint_1 = default(uint);

	public const int int_0 = default(int);

	public const int int_1 = default(int);

	public const uint uint_2 = default(uint);

	public const uint uint_3 = default(uint);

	public const int int_2 = default(int);

	public const uint uint_4 = default(uint);

	public const uint uint_5 = default(uint);

	public const uint uint_6 = default(uint);

	public const uint uint_7 = default(uint);

	public const uint uint_8 = default(uint);

	public const int int_3 = default(int);

	public const uint uint_9 = default(uint);

	public const int int_4 = default(int);

	public const uint uint_10 = default(uint);

	public const int int_5 = default(int);

	public const int int_6 = default(int);

	public const int int_7 = default(int);

	public const uint uint_11 = default(uint);

	public const uint uint_12 = default(uint);

	public const uint uint_13 = default(uint);

	public const uint uint_14 = default(uint);

	public static uint smethod_0(uint uint_15)
	{
		uint_15 -= 2;
		if (uint_15 < 4)
		{
			return uint_15;
		}
		return 3u;
	}
}
internal class Exception1 : ApplicationException
{
	public Exception1()
		: base("Data Error")
	{
	}
}
internal delegate DynamicMethod Delegate49(BinaryReader binaryReader_0);
internal static class Class192
{
	public static MethodInfo smethod_0(Type type_0, string string_0, Type[] type_1)
	{
		return type_0.GetMethod(string_0, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic, null, type_1, null);
	}
}
internal delegate void Delegate50(FileStream fileStream_0, BinaryReader binaryReader_0);
namespace ns1
{
	public static class GClass10
	{
		private static Dictionary<int, string> dictionary_0 = new Dictionary<int, string>();

		public static string smethod_0(string string_0, byte byte_0, int int_0)
		{
			if (dictionary_0.ContainsKey(int_0))
			{
				return dictionary_0[int_0];
			}
			char[] array = string_0.ToCharArray();
			for (int i = 0; i < string_0.Length; i++)
			{
				array[i] = (char)(array[i] ^ byte_0);
			}
			string text = new string(array);
			dictionary_0.Add(int_0, text);
			return text;
		}
	}
}
namespace Xenocode.Client.Attributes.AssemblyAttributes
{
	internal class ProcessedByXenocode : Attribute
	{
	}
}
internal class ObfuscatedByGoliath : Attribute
{
	public ObfuscatedByGoliath(string string_0)
	{
	}
}
internal class DotfuscatorAttribute : Attribute
{
}
