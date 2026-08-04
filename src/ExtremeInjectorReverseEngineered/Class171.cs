using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Linq;
#if !MODDED
using System.Net;
using System.Net.NetworkInformation;
#endif
using System.Reflection;
using System.Reflection.Emit;
using System.Resources;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using ExtremeInjector;
using Microsoft.Win32;

internal sealed class Class171
{
	internal static void smethod_0(GClass4 gclass4_0)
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

	internal static long smethod_1(GClass4 gclass4_0, byte[] byte_0, long long_0 = 0L)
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

	internal static bool smethod_2(TargetProcess gclass2_0)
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

	internal static Class147 smethod_3(Class154 class154_0, Class5 class5_0)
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

	internal static void smethod_4(FileDropMessageFilter class10_0, IntPtr intptr_0)
	{
		if (Class127.bool_2)
		{
			FileDropMessageFilter.Struct5 @struct = default(FileDropMessageFilter.Struct5);
			@struct.uint_0 = (uint)smethod_450(smethod_449(typeof(FileDropMessageFilter.Struct5).TypeHandle));
			FileDropMessageFilter.Struct5 struct5_ = @struct;
			ChangeWindowMessageFilterEx(intptr_0, 563u, FileDropMessageFilter.Enum1.const_1, ref struct5_);
			ChangeWindowMessageFilterEx(intptr_0, 74u, FileDropMessageFilter.Enum1.const_1, ref struct5_);
			ChangeWindowMessageFilterEx(intptr_0, 73u, FileDropMessageFilter.Enum1.const_1, ref struct5_);
		}
		else if (Class127.bool_1)
		{
			ChangeWindowMessageFilter(563u, FileDropMessageFilter.Enum2.const_0);
			ChangeWindowMessageFilter(74u, FileDropMessageFilter.Enum2.const_0);
			ChangeWindowMessageFilter(73u, FileDropMessageFilter.Enum2.const_0);
		}
		DragAcceptFiles(intptr_0, bool_0: true);
	}

	internal static TypeBuilder smethod_5(ModuleBuilder moduleBuilder_0)
	{
		TypeBuilder typeBuilder = smethod_452(moduleBuilder_0, smethod_451(smethod_418(), ".", smethod_418()), TypeAttributes.NotPublic);
		int num = smethod_453(ManagedPayloadWrapperBuilder.Random, 2, 20);
		for (int i = 0; i < num; i++)
		{
			Type type_ = ManagedPayloadWrapperBuilder.CandidateParameterTypes[smethod_443(ManagedPayloadWrapperBuilder.Random, ManagedPayloadWrapperBuilder.CandidateParameterTypes.Length)];
			ILGenerator ilgenerator_ = smethod_455(smethod_454(typeBuilder, smethod_418(), MethodAttributes.Assembly | MethodAttributes.Static, type_, new Type[0]));
			if (smethod_456(type_, smethod_449(typeof(void).TypeHandle)))
			{
				LocalBuilder localBuilder_ = smethod_457(ilgenerator_, type_);
				smethod_458(ilgenerator_, OpCodes.Ldloca_S, localBuilder_);
				smethod_459(ilgenerator_, OpCodes.Initobj, type_);
				smethod_460(ilgenerator_, OpCodes.Ldloc_0);
			}
			int num2 = smethod_443(ManagedPayloadWrapperBuilder.Random, 5);
			for (int j = 0; j < num2; j++)
			{
				smethod_460(ilgenerator_, OpCodes.Nop);
			}
			smethod_460(ilgenerator_, OpCodes.Ret);
		}
		num = smethod_453(ManagedPayloadWrapperBuilder.Random, 2, 20);
		for (int k = 0; k < num; k++)
		{
			Type type_2 = ManagedPayloadWrapperBuilder.CandidateParameterTypes[smethod_443(ManagedPayloadWrapperBuilder.Random, ManagedPayloadWrapperBuilder.CandidateParameterTypes.Length)];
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

	internal static void smethod_6(MainForm.Class21 class21_0)
	{
		smethod_171(class21_0.method_0());
		ApplicationSettings.Save();
	}

	internal static bool smethod_7(Class5 class5_0, uint uint_0, out Class162 class162_0)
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

	internal static byte[] smethod_8(long long_0, Class154 class154_0, long long_1)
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

	internal static IEnumerable<Class138> smethod_9(Class138 class138_0)
	{
		Stack<Class138> stack = new Stack<Class138>();
		stack.Push(class138_0);
		while (stack.Count > 0)
		{
			Class138 @class = stack.Pop();
			yield return @class;
			foreach (Class138 item in @class.method_6())
			{
				stack.Push(item);
			}
		}
	}

	internal static void smethod_10(MainForm gform0_0)
	{
		MainForm.Class24 @class = new MainForm.Class24();
		@class.gform0_0 = gform0_0;
		@class.class21_0 = smethod_153(gform0_0);
		if (@class.class21_0.Length == 0)
		{
			return;
		}
		InjectionDebugger.Section("Inject — Begin");
		InjectionDebugger.Detail("Target Process", gform0_0.gclass2_0 == null ? "<none>" : gform0_0.gclass2_0.method_2());
		InjectionDebugger.Detail("Modules Queued", @class.class21_0.Length);
		InjectionDebugger.Indent();
		InjectionDebugger.Section("Options Snapshot");
		{
			InjectorOptions opts = ApplicationSettings.class12_0.class14_0;
			InjectionDebugger.Detail("Injection Method (Enum4)", (int)opts.Enum4_0);
			InjectionDebugger.Detail("Injection Method Label", InjectionDebuggerNames.MethodName(opts.Enum4_0));
			InjectionDebugger.Detail("Auto Inject", opts.bool_0);
			InjectionDebugger.Detail("Close on Inject", opts.bool_1);
			InjectionDebugger.Detail("Stealth Inject", opts.bool_2);
			InjectionDebugger.Detail("Erase PE", opts.bool_3);
			InjectionDebugger.Detail("Hide Module", opts.bool_4);
			InjectionDebugger.Detail("Inject Delay (ms)", opts.int_1);
			InjectionDebugger.Detail("Delay Between (ms)", opts.int_2);
			ManualMapAdvancedOptions adv = opts.class13_0;
			InjectionDebugger.Detail("  ManualMap.HideFromDebugger", adv.HideFromDebugger);
			InjectionDebugger.Detail("  ManualMap.ManualResolveImports", adv.ManualResolveImports);
			InjectionDebugger.Detail("  ManualMap.DisableExceptionSupport", adv.DisableExceptionSupport);
			InjectionDebugger.Detail("  ManualMap.DisableSEHValidation", adv.DisableSehValidation);
#if MODDED
			InjectionDebugger.Detail("Direct Syscalls", opts.UseDirectSyscalls);
			InjectionDebugger.Detail("Debug Console Enabled", opts.EnableDebugConsole);
#endif
			InjectionDebugger.Detail("Scramble Preset (Enum3)", (int)ApplicationSettings.class12_0.class14_0.injectorScrambleOptions_0.Detect());
			InjectionDebugger.Detail("Scramble Preset Label", InjectionDebuggerNames.PresetName(ApplicationSettings.class12_0.class14_0.injectorScrambleOptions_0.Detect()));
			InjectionDebugger.Indent();
			InjectorScrambleOptions scr = opts.injectorScrambleOptions_0;
			InjectionDebugger.Detail("CreateNewEntryPoint", scr.CreateNewEntryPoint);
			InjectionDebugger.Detail("InsertExtraSections", scr.InsertExtraSections);
			InjectionDebugger.Detail("ModifyAssemblyCode", scr.ModifyAssemblyCode);
			InjectionDebugger.Detail("ScrambleHeaderFields", scr.ScrambleHeaderFields);
			InjectionDebugger.Detail("ModifyImportTable", scr.ModifyImportTable);
			InjectionDebugger.Detail("RenameSections", scr.RenameSections);
			InjectionDebugger.Detail("MoveRelocationTable", scr.MoveRelocationTable);
			InjectionDebugger.Detail("RemoveDebugData", scr.RemoveDebugData);
			InjectionDebugger.Detail("ShiftSectionData", scr.ShiftSectionData);
			InjectionDebugger.Detail("RemoveUselessData", scr.RemoveUselessData);
			InjectionDebugger.Detail("CreateFakeDebugDirectory", scr.CreateFakeDebugDirectory);
			InjectionDebugger.Detail("ShiftSectionMemory", scr.ShiftSectionMemory);
			InjectionDebugger.Detail("StripSectionCharacteristics", scr.StripSectionCharacteristics);
			InjectionDebugger.Outdent();
		}
		InjectionDebugger.Outdent();
		smethod_467(gform0_0.timer_0);
		smethod_468(gform0_0.button_5, bool_0: false);
		smethod_468(gform0_0.button_7, bool_0: false);
		WarningSettings class15_ = ApplicationSettings.class12_0.class15_0;
		if (Class127.bool_11)
		{
			Enum4 enum4_ = ApplicationSettings.class12_0.class14_0.Enum4_0;
			if (enum4_ == Enum4.const_3 && !class15_.bool_0)
			{
				smethod_469((IWin32Window)gform0_0, "It appears you are using a version of Windows that has not been properly tested with the LdrpLoadDll injection method. There is a chance that injection may fail or crash so use another injection method if it doesn't work and report the problem to me.", "Extreme Injector v3", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				class15_.bool_0 = true;
			}
			else if (enum4_ == Enum4.const_4 && !class15_.bool_1)
			{
				smethod_469((IWin32Window)gform0_0, "It appears you are using a version of Windows that has not been properly tested with the manual map injection method. There is a chance that injection may fail or crash so use another injection method if it doesn't work and report the problem to me. If it crashes, you may want to try ticking \"Disable SEH handler validation\" under Injection Method's Advanced settings.", "Extreme Injector v3", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				class15_.bool_1 = true;
			}
		}
		@class.enum3_0 = ApplicationSettings.class12_0.class14_0.injectorScrambleOptions_0.Detect();
		if (@class.enum3_0 != Enum3.const_0 && !class15_.bool_2)
		{
			smethod_469((IWin32Window)gform0_0, "It appears it's the first time you have used the scrambling feature. Sometimes scrambling may cause a DLL to stop working. If this happens, try lowering the scrambling preset (eg. Extreme -> Basic) or turn scrambling off completely.", "Extreme Injector v3", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			class15_.bool_2 = true;
		}
		smethod_470(new WaitCallback(@class.method_0));
	}

	internal static Icon smethod_11(string string_0, Enum18 enum18_0)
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

	internal static IntPtr smethod_13(ref Class124.Struct54 struct54_0)
	{
		IntPtr intptr_ = smethod_474(smethod_449(typeof(Class124.Struct54).TypeHandle).smethod_7() + 16);
		intptr_ = intptr_.smethod_9(-intptr_.ToInt64() & 0xFL);
		Marshal.StructureToPtr((object)struct54_0, intptr_, fDeleteOld: false);
		return intptr_;
	}

	internal static int smethod_14(Class179.Class182 class182_0)
	{
		return 32768 - class182_0.int_1;
	}

	internal static void smethod_15(Class47 class47_0)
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

	internal static Class56.Struct12 smethod_16(Class56 class56_0)
	{
		return Class56.smethod_0<Class56.Struct6, Class56.Struct12>(class56_0.method_0());
	}

	unsafe static int smethod_17(int int_0, string string_0, string string_1, byte[] byte_0)
	{
		fixed (byte* ptr3 = byte_0)
		{
			fixed (char* ptr = string_0)
			{
				fixed (char* ptr2 = string_1)
				{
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
			}
		}
		return -1;
	}

	internal static int smethod_18(Type type_0)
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
	internal static extern uint RtlDosApplyFileIsolationRedirection_Ustr(uint uint_0, ref Class124.Struct42 struct42_0, ref Class124.Struct42 struct42_1, ref Class124.Struct42 struct42_2, ref Class124.Struct42 struct42_3, ref IntPtr intptr_0, IntPtr intptr_1, UIntPtr uintptr_0, UIntPtr uintptr_1);

	internal static bool smethod_19(Class154 class154_0)
	{
		return class154_0.method_6().method_3().imethod_0() == 267;
	}

	internal static void smethod_20(Class53 class53_0)
	{
		if (!class53_0.method_0() && !Class49.bool_0)
		{
			throw smethod_479("This instruction is only available in x64 mode.");
		}
		smethod_31(class53_0, Enum7.const_466);
	}

	internal static List<NativeProcessInfo> EnumerateNativeProcesses()
	{
		List<NativeProcessInfo> processes = new List<NativeProcessInfo>();
		int bufferSize = 65536;
		IntPtr buffer = smethod_474(65536);
		uint status;
		int returnLength;
		while ((status = NtQuerySystemInformation(Class124.Enum24.const_5, buffer, bufferSize, out returnLength)) == 3221225476u)
		{
			smethod_480(buffer);
			bufferSize += 65536;
			buffer = smethod_474(bufferSize);
		}
		if (status != 0)
		{
			return processes;
		}
		IntPtr currentRecord = buffer;
		while (true)
		{
			NativeProcessInfo processInfo = new NativeProcessInfo();
			Class124.SystemProcessInformation processRecord = (Class124.SystemProcessInformation)smethod_481(currentRecord, smethod_449(typeof(Class124.SystemProcessInformation).TypeHandle));
			IntPtr threadRecordPointer = currentRecord.smethod_8(smethod_449(typeof(Class124.SystemProcessInformation).TypeHandle).smethod_7());
			for (int threadIndex = 0; threadIndex < processRecord.NumberOfThreads; threadIndex++)
			{
				Class124.SystemThreadInformation threadRecord = (Class124.SystemThreadInformation)smethod_481(threadRecordPointer, smethod_449(typeof(Class124.SystemThreadInformation).TypeHandle));
				processInfo.GetThreadRecords().Add(threadRecord);
				threadRecordPointer = threadRecordPointer.smethod_8(smethod_449(typeof(Class124.SystemThreadInformation).TypeHandle).smethod_7());
			}
			processInfo.SetProcessRecord(processRecord);
			processes.Add(processInfo);
			if (processRecord.NextEntryOffset == 0)
			{
				break;
			}
			currentRecord = currentRecord.smethod_9(processRecord.NextEntryOffset);
		}
		smethod_480(buffer);
		return processes;
	}

	internal static void smethod_22(ExportedFunctionsForm form0_0)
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
		form0_0.groupBox_0.Name = "exportGroupBox";
		form0_0.groupBox_0.Size = new Size(246, 256);
		form0_0.groupBox_0.TabIndex = 0;
		form0_0.groupBox_0.TabStop = false;
		form0_0.groupBox_0.Text = "Export Options";
		form0_0.button_0.Location = new Point(188, 227);
		form0_0.button_0.Name = "addButton";
		form0_0.button_0.Size = new Size(51, 23);
		form0_0.button_0.TabIndex = 8;
		form0_0.button_0.Text = "Add";
		form0_0.button_0.UseVisualStyleBackColor = true;
		form0_0.button_0.Click += new EventHandler(form0_0.method_7);
		form0_0.textBox_0.Location = new Point(92, 228);
		form0_0.textBox_0.Name = "argValueTextBox";
		form0_0.textBox_0.Size = new Size(90, 22);
		form0_0.textBox_0.TabIndex = 7;
		form0_0.comboBox_2.DropDownStyle = ComboBoxStyle.DropDownList;
		form0_0.comboBox_2.FormattingEnabled = true;
		form0_0.comboBox_2.Location = new Point(10, 229);
		form0_0.comboBox_2.Name = "paramTypeComboBox";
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
		form0_0.dataGridView_0.Name = "paramDataGridView";
		form0_0.dataGridView_0.ReadOnly = true;
		form0_0.dataGridView_0.RowHeadersVisible = false;
		form0_0.dataGridView_0.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
		form0_0.dataGridView_0.Size = new Size(229, 99);
		form0_0.dataGridView_0.TabIndex = 5;
		form0_0.dataGridView_0.RowsAdded += new DataGridViewRowsAddedEventHandler(form0_0.method_8);
		form0_0.dataGridView_0.RowsRemoved += new DataGridViewRowsRemovedEventHandler(form0_0.method_9);
		form0_0.dataGridViewTextBoxColumn_0.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
		form0_0.dataGridViewTextBoxColumn_0.HeaderText = "";
		form0_0.dataGridViewTextBoxColumn_0.Name = "NumberColumn";
		form0_0.dataGridViewTextBoxColumn_0.ReadOnly = true;
		form0_0.dataGridViewTextBoxColumn_0.Width = 19;
		form0_0.dataGridViewTextBoxColumn_1.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
		form0_0.dataGridViewTextBoxColumn_1.HeaderText = "Type";
		form0_0.dataGridViewTextBoxColumn_1.Name = "TypeColumn";
		form0_0.dataGridViewTextBoxColumn_1.ReadOnly = true;
		form0_0.dataGridViewTextBoxColumn_1.Width = 55;
		form0_0.dataGridViewTextBoxColumn_2.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
		form0_0.dataGridViewTextBoxColumn_2.HeaderText = "Value";
		form0_0.dataGridViewTextBoxColumn_2.Name = "ValueColumn";
		form0_0.dataGridViewTextBoxColumn_2.ReadOnly = true;
		form0_0.label_2.AutoSize = true;
		form0_0.label_2.Location = new Point(7, 108);
		form0_0.label_2.Name = "parametersLabel";
		form0_0.label_2.Size = new Size(126, 13);
		form0_0.label_2.TabIndex = 4;
		form0_0.label_2.Text = "Parameters/Arguments:";
		form0_0.comboBox_1.DropDownStyle = ComboBoxStyle.DropDownList;
		form0_0.comboBox_1.FormattingEnabled = true;
		form0_0.comboBox_1.Location = new Point(10, 80);
		form0_0.comboBox_1.Name = "callingConvComboBox";
		form0_0.comboBox_1.Size = new Size(229, 21);
		form0_0.comboBox_1.TabIndex = 3;
		form0_0.comboBox_1.SelectedIndexChanged += new EventHandler(form0_0.method_6);
		form0_0.label_1.AutoSize = true;
		form0_0.label_1.Location = new Point(7, 64);
		form0_0.label_1.Name = "callingConventionLabel";
		form0_0.label_1.Size = new Size(109, 13);
		form0_0.label_1.TabIndex = 2;
		form0_0.label_1.Text = "Calling Convention:";
		form0_0.comboBox_0.DropDownStyle = ComboBoxStyle.DropDownList;
		form0_0.comboBox_0.FormattingEnabled = true;
		form0_0.comboBox_0.Location = new Point(10, 37);
		form0_0.comboBox_0.Name = "exportFunctionComboBox";
		form0_0.comboBox_0.Size = new Size(229, 21);
		form0_0.comboBox_0.TabIndex = 1;
		form0_0.comboBox_0.SelectedIndexChanged += new EventHandler(form0_0.method_5);
		form0_0.label_0.AutoSize = true;
		form0_0.label_0.Location = new Point(7, 21);
		form0_0.label_0.Name = "exportFunctionLabel";
		form0_0.label_0.Size = new Size(137, 13);
		form0_0.label_0.TabIndex = 0;
		form0_0.label_0.Text = "Export Function/Routine:";
		form0_0.AutoScaleDimensions = new SizeF(6f, 13f);
		form0_0.AutoScaleMode = AutoScaleMode.Font;
		form0_0.ClientSize = new Size(270, 280);
		form0_0.Controls.Add(form0_0.groupBox_0);
		form0_0.Font = new Font("Segoe UI", 8.25f);
		form0_0.FormBorderStyle = FormBorderStyle.FixedToolWindow;
		form0_0.MaximizeBox = false;
		form0_0.MinimizeBox = false;
		form0_0.Name = "AdvancedModuleOptionsForm";
		form0_0.StartPosition = FormStartPosition.CenterParent;
		form0_0.Text = "Advanced Module Options";
		form0_0.Load += new EventHandler(form0_0.method_4);
		form0_0.groupBox_0.ResumeLayout(performLayout: false);
		form0_0.groupBox_0.PerformLayout();
		((ISupportInitialize)form0_0.dataGridView_0).EndInit();
		form0_0.ResumeLayout(performLayout: false);
	}

	internal static void smethod_23(Class63 class63_0, Class57 class57_0, Class53 class53_0)
	{
		smethod_136(class53_0, Enum7.const_10, (Class56)class63_0, (Class56)class57_0);
	}

	internal static Class148 smethod_24(Class154 class154_0, Class5 class5_0)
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

	internal static void smethod_25(ProcessSelectorForm form5_0)
	{
		smethod_495(smethod_494(form5_0.dataGridView_0));
		TargetProcess[] array = smethod_154();
		foreach (TargetProcess gClass in array)
		{
			Icon icon = smethod_11(gClass.method_4(), Enum18.const_1);
			Bitmap bitmap = ((icon == null) ? smethod_496(22, 22) : smethod_100(icon));
			int int_ = smethod_498(smethod_494(form5_0.dataGridView_0), new object[2]
			{
				bitmap,
				smethod_497("{0:X8}-{1}", (object)gClass.method_0(), (object)gClass.method_2())
			});
			smethod_500((DataGridViewBand)smethod_499(smethod_494(form5_0.dataGridView_0), int_), (object)gClass);
		}
		bool bool_ = smethod_501(smethod_494(form5_0.dataGridView_0)) > 0;
		smethod_468((Control)form5_0.button_2, bool_);
		smethod_502((DataGridViewBand)smethod_499(smethod_494(form5_0.dataGridView_0), 0), bool_);
	}

	internal static bool smethod_26(Class89 class89_0, Class89.Class172 class172_0)
	{
		byte[] array = Class89.smethod_7(class172_0.method_0());
		if (array == null)
		{
			return true;
		}
		ProcessModuleInfo gClass = EnumerateProcessModules(class89_0.method_19())["kernel32.dll"];
		if (gClass == null)
		{
			return true;
		}
		IntPtr intPtr = smethod_221(gClass, "CreateActCtxW", bool_0: false);
		if (!(intPtr == IntPtr.Zero))
		{
			string string_ = smethod_504();
			smethod_505(string_, array);
			IntPtr intPtr2 = smethod_174((Class82)class89_0, 4096L, Class124.Enum34.flag_2);
			if (intPtr2 == IntPtr.Zero)
			{
				smethod_506(string_);
				return smethod_127(class89_0, (Exception)smethod_507("Unable to allocate memory for activation context stub."));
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
				smethod_315(@class, smethod_510(smethod_508(), smethod_509(string_, "\u0000")));
				smethod_223(class2);
				smethod_36(@class, class58_);
				@class.method_2(gparam_);
			}
			else
			{
				Class124.Struct50 gparam_2 = default(Class124.Struct50);
				gparam_2.int_0 = smethod_449(typeof(Class124.Struct50).TypeHandle).smethod_7();
				gparam_2.uint_1 = (uint)((int)intPtr2 + smethod_247(@class));
				smethod_315(@class, smethod_510(smethod_508(), smethod_509(string_, "\u0000")));
				smethod_223(class2);
				smethod_36(@class, class58_);
				@class.method_2(gparam_2);
			}
			class172_0.method_13(class89_0.method_22<IntPtr>(class2, intPtr2));
			return true;
		}
		return smethod_127(class89_0, (Exception)smethod_503("Unable to find CreateActCtxW inside kernel32.dll."));
	}

	internal static bool smethod_27(TargetProcess gclass2_0, IntPtr intptr_0)
	{
		if (gclass2_0.method_10() != intptr_0)
		{
			return CloseHandle(intptr_0);
		}
		return true;
	}

	internal static void smethod_28()
	{
		try
		{
			smethod_321();
		}
		catch (Exception)
		{
		}
	}

	internal static void smethod_29(DependencyDownloaderForm form3_0, string string_0, string string_1, string string_2)
	{
		form3_0.string_0 = string_0;
		form3_0.string_1 = string_1;
		form3_0.string_2 = string_2;
		form3_0.bool_0 = true;
	}

	internal static IntPtr[] smethod_30(TargetProcess gclass2_0, bool bool_0 = false)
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

	internal static void smethod_31(Class53 class53_0, Enum7 enum7_0)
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

	internal static void smethod_32(Enum12 enum12_0, Class58 class58_0, Class53 class53_0)
	{
		smethod_251(class58_0, enum12_0, class53_0, Enum7.const_225);
	}

	internal static uint smethod_33(IEnumerable<GClass4.Class132> ienumerable_0, uint uint_0)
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

	internal static bool smethod_34(string string_0)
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
				fixed (char* ptr = string_0)
				{
					fixed (char* ptr2 = string_1)
					{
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

	internal static void smethod_36(Class53 class53_0, Class58 class58_0)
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

	internal static bool smethod_37(MainForm.Class21 class21_0, IntPtr intptr_0, MainForm gform0_0)
	{
		MainForm.Class22 closure8_0 = new MainForm.Class22();
		closure8_0.class21_0 = class21_0;
		InjectionDebugger.Section("smethod_37 — Export Routine");
		InjectionDebugger.Detail("Module DLL", smethod_238(closure8_0.class21_0));
		InjectionDebugger.Detail("Export name", closure8_0.class21_0.method_0().string_1);
		InjectionDebugger.Detail("Remote base (for export lookup)", intptr_0);
		InjectionDebugger.Detail("Calling convention", closure8_0.class21_0.method_0().callingConvention_0);
		InjectionDebugger.Detail("Parameter count", closure8_0.class21_0.method_0().list_0 == null ? 0 : closure8_0.class21_0.method_0().list_0.Count);
		if (smethod_297(gform0_0.gclass2_0))
		{
			InjectionDebugger.Line("!! Target process is no longer active. Export routine cannot run.");
			throw smethod_479("The target process is no longer active.");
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
					throw smethod_513("Unable to detect export directory in the specified module.");
				}
				class2 = @class.method_14().list_1.FirstOrDefault(new Func<Class152, bool>(closure8_0.method_0));
				if (class2 == null)
				{
					throw smethod_503(smethod_451("Unable to find the exported routine, '", closure8_0.class21_0.method_0().string_1, "'."));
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
			closure8_0.class21_0.method_0().list_0 = new List<ExportParameter>();
		}
		object[] array = closure8_0.class21_0.method_0().list_0.Select(new Func<ExportParameter, object>(Class171.smethod_137)).ToArray();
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
			bool exportResult = smethod_139(class5, class3);
			InjectionDebugger.Detail("Export routine remote-call result", exportResult);
			return exportResult;
		}
		finally
		{
			if (class5 != null)
			{
				smethod_446((IDisposable)class5);
			}
		}
	}

	internal static void smethod_38(List<GClass4.Class132> list_0, GClass4 gclass4_0)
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

	internal static void smethod_39(Class63 class63_0, Class47 class47_0, Class47.Enum6 enum6_0)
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

	internal static bool smethod_40(int int_0, string string_0, byte[] byte_0, string string_1)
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

	internal static void smethod_41(GClass5 gclass5_0, GClass4 gclass4_0)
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
				smethod_520(binaryWriter, smethod_510(smethod_514(), smethod_509(smethod_420(gclass4_0), "\u0000")));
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

	internal static ProcessModuleCollection EnumerateProcessModules(TargetProcess targetProcess)
	{
		ProcessModuleCollection modules = new ProcessModuleCollection(targetProcess);
		IntPtr[] moduleAddresses;
		if (!targetProcess.bool_2)
		{
			moduleAddresses = smethod_30(targetProcess, bool_0: false);
			foreach (IntPtr moduleAddress in moduleAddresses)
			{
				ProcessModuleInfo module = new ProcessModuleInfo(targetProcess, modules, moduleAddress, bool_2: true);
				if (smethod_241(module))
				{
					modules.Add(module);
				}
			}
			modules.AddRange(targetProcess.list_1.Where((ProcessModuleInfo module) => module.method_10()));
		}
		moduleAddresses = smethod_30(targetProcess, bool_0: true);
		foreach (IntPtr moduleAddress in moduleAddresses)
		{
			ProcessModuleInfo module = new ProcessModuleInfo(targetProcess, modules, moduleAddress, bool_2: false);
			if (smethod_241(module))
			{
				modules.Add(module);
			}
		}
		modules.AddRange(targetProcess.list_1.Where((ProcessModuleInfo module) => smethod_109(module)));
		return modules;
	}

	internal static void smethod_43(Class148.Class150 class150_0)
	{
		class150_0.int_0 = -1;
		if (class150_0.ienumerator_0 != null)
		{
			smethod_446((IDisposable)class150_0.ienumerator_0);
		}
	}

	[DllImport("psapi.dll")]
	internal static extern uint GetModuleBaseName(IntPtr intptr_0, IntPtr intptr_1, StringBuilder stringBuilder_0, int int_0);

	[DllImport("ntdll.dll", SetLastError = true)]
	internal static extern uint NtQueryInformationProcess(IntPtr intptr_0, Class124.Enum26 enum26_0, out Class124.Struct44 struct44_0, int int_0, out int int_1);

	internal static int smethod_44(Class179.Stream1 stream1_0)
	{
		return smethod_430(stream1_0) | (smethod_430(stream1_0) << 16);
	}

	[DllImport("kernel32.dll", SetLastError = true)]
	internal static extern bool WriteProcessMemory(IntPtr intptr_0, IntPtr intptr_1, IntPtr intptr_2, UIntPtr uintptr_0, out UIntPtr uintptr_1);

	internal static TargetProcess smethod_45()
	{
		ProcessSelectorForm form = new ProcessSelectorForm();
		if (smethod_521((Form)form) == DialogResult.OK)
		{
			return form.method_0();
		}
		return null;
	}

	internal static void smethod_46(GClass4 gclass4_0)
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

	internal static TargetProcess smethod_47(int int_0)
	{
		TargetProcess gClass = new TargetProcess((uint)int_0);
		if (smethod_102(gClass))
		{
			return gClass;
		}
		return null;
	}

	[DllImport("kernel32.dll")]
	internal static extern IntPtr GetCurrentProcess();

	internal static Class58 smethod_48(Class53 class53_0)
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

	internal static bool smethod_49(Class56 class56_0, Class56 class56_1)
	{
		return !smethod_323(class56_0, class56_1);
	}

	internal static void smethod_50(DependencyDownloaderForm form3_0, string string_0, string string_1)
	{
		form3_0.string_0 = string_0;
		form3_0.string_1 = string_1;
		form3_0.bool_0 = false;
	}

	[DllImport("kernel32.dll", SetLastError = true)]
	internal static extern bool ReadProcessMemory(IntPtr intptr_0, IntPtr intptr_1, IntPtr intptr_2, UIntPtr uintptr_0, out UIntPtr uintptr_1);

	internal static AsmJitMemoryManager GetAsmJitMemoryManager()
	{
		return new NativeAsmJitMemoryManager(AsmJitMemoryManager.GetGlobalMemoryManager());
	}

	internal static void smethod_52(Class53 class53_0, ushort ushort_0)
	{
		smethod_303(2L, (object)ushort_0, class53_0);
	}

	internal static void smethod_53(Class53 class53_0)
	{
		if (!class53_0.method_0() && Class49.bool_0)
		{
			throw smethod_479("This instruction is only available in x86 mode.");
		}
		smethod_31(class53_0, Enum7.const_422);
	}

	internal static void smethod_54(Class47 class47_0, Class57 class57_0, CallingConvention callingConvention_0, object[] object_0)
	{
		smethod_83(object_0, callingConvention_0, (Class56)class57_0, class47_0);
	}

	internal static void smethod_55(Class53 class53_0)
	{
		if (!class53_0.method_0() && Class49.bool_0)
		{
			throw smethod_479("This instruction is only available in x86 mode.");
		}
		smethod_31(class53_0, Enum7.const_420);
	}

	internal static void smethod_56(List<GClass4.Class132> list_0, GClass4 gclass4_0)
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

	internal static void smethod_57(Class56.Struct13 struct13_0, Class56 class56_0)
	{
		class56_0.method_1(Class56.smethod_0<Class56.Struct13, Class56.Struct6>(struct13_0));
	}

	internal static void smethod_58(GClass4 gclass4_0, Stream stream_0)
	{
		smethod_310(stream_0, gclass4_0.class154_0);
	}

	internal static Class57 smethod_59(sbyte sbyte_0)
	{
		return new Class57((IntPtr)sbyte_0);
	}

	[DllImport("advapi32.dll", SetLastError = true)]
	internal static extern bool OpenProcessToken(IntPtr intptr_0, uint uint_0, out IntPtr intptr_1);

	internal static int smethod_60(Class179.Class181 class181_0, int int_0)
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
	internal static extern uint GetModuleFileNameEx(IntPtr intptr_0, IntPtr intptr_1, StringBuilder stringBuilder_0, int int_0);

	internal static IntPtr smethod_61(Class53 class53_0, Class84 class84_0)
	{
		return smethod_435(IntPtr.Zero, class53_0, class84_0);
	}

	internal static Class179.Class183 smethod_62(Class179.Class184 class184_0)
	{
		byte[] array = new byte[class184_0.int_4];
		smethod_522((Array)class184_0.byte_1, class184_0.int_3, (Array)array, 0, class184_0.int_4);
		return new Class179.Class183(array);
	}

	internal static Class179.Class183 smethod_63(Class179.Class184 class184_0)
	{
		byte[] array = new byte[class184_0.int_3];
		smethod_522((Array)class184_0.byte_1, 0, (Array)array, 0, class184_0.int_3);
		return new Class179.Class183(array);
	}

	internal static long smethod_64(Class154 class154_0, ulong ulong_0)
	{
		if (ulong_0 < class154_0.method_6().method_3().imethod_17())
		{
			return -1L;
		}
		return smethod_134(class154_0, (uint)(ulong_0 - class154_0.method_6().method_3().imethod_17()));
	}

	internal static int smethod_65(Class179.Class181 class181_0, byte[] byte_0, int int_0, int int_1)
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

	internal static IEnumerable<int> smethod_66(TargetProcess gclass2_0)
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
	internal static extern bool IsWindowVisible(IntPtr intptr_0);

	internal static IntPtr smethod_67(Class89.Class172 class172_0, Class89 class89_0, string string_0)
	{
		Class89.Enum44 enum44_ = Class89.Enum44.flag_5 | Class89.Enum44.flag_6 | Class89.Enum44.flag_7;
		IntPtr intPtr = EnumerateProcessModules(class89_0.method_19()).FindBaseAddress(string_0);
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
			class89_0.method_35(smethod_524(smethod_509("Unable to resolve path for dependency: ", string_0)));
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
				class89_0.method_35(smethod_525(smethod_509("Failed to load the requested depedency: ", text), exception_));
				return IntPtr.Zero;
			}
		}
		Class89 @class = new Class89(class89_0.method_19());
		@class.method_20(class89_0.method_19());
		Class89 class2 = @class;
		IntPtr intPtr2 = class2.method_36(text, enum44_);
		if (intPtr2 == IntPtr.Zero)
		{
			class89_0.method_35(smethod_525(smethod_509("Failed to load the requested depedency: ", text), class2.method_34()));
		}
		return intPtr2;
	}

	internal static void smethod_68(Class53 class53_0, Class65 class65_0, Class63 class63_0)
	{
		if (!class53_0.method_0() && !Class49.bool_0)
		{
			throw smethod_479("This instruction is only available in x64 mode.");
		}
		smethod_136(class53_0, Enum7.const_289, (Class56)class65_0, (Class56)class63_0);
	}

	[DllImport("advapi32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	internal static extern bool LookupPrivilegeValue(string string_0, string string_1, out Class121.Struct34 struct34_0);

	[DllImport("kernel32.dll", SetLastError = true)]
	internal static extern bool VirtualFree(IntPtr intptr_0, UIntPtr uintptr_0, Class124.Enum28 enum28_0);

	internal static bool smethod_69()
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
				return uint_ == 2u || uint_ == 3u;
			}
			CloseHandle(intptr_);
			return false;
		}
		return false;
	}

	internal static bool PopulateThreadInfo(ProcessThreadInfo threadInfo)
	{
		IntPtr threadHandle = OpenThread(Class124.Enum31.flag_5, bool_0: false, threadInfo.GetThreadId());
		if (threadHandle == IntPtr.Zero)
		{
			return false;
		}
		if (NtQueryInformationThread(threadHandle, Class124.ThreadInformationClass.ThreadBasicInformation, out Class124.Struct48 nativeThreadInfo, smethod_449(typeof(Class124.Struct48).TypeHandle).smethod_7(), out int returnLength) != 0)
		{
			CloseHandle(threadHandle);
			return false;
		}
		threadInfo.SetBasePriority((int)nativeThreadInfo.uint_2);
		threadInfo.SetPriority((int)nativeThreadInfo.uint_1);
		threadInfo.SetTebAddress(nativeThreadInfo.intptr_0);
		if (NtQueryInformationThread_1(threadHandle, Class124.ThreadInformationClass.ThreadQuerySetWin32StartAddress, out IntPtr startAddress, IntPtr.Size, out returnLength) == 0)
		{
			threadInfo.SetStartAddress(startAddress);
			threadInfo.SetPriorityLevel((ThreadPriorityLevel)GetThreadPriority(threadHandle));
			CloseHandle(threadHandle);
			return true;
		}
		CloseHandle(threadHandle);
		return false;
	}

	internal static void smethod_71(Class165 class165_0)
	{
		smethod_440(class165_0.stream_0, (long)class165_0.class154_0.method_4().method_0());
		Stream stream_ = class165_0.stream_0;
		smethod_440(stream_, smethod_442(stream_) + 4L);
		smethod_158(class165_0);
		smethod_162(class165_0);
	}

	internal static Class57 smethod_72(byte byte_0)
	{
		return new Class57((IntPtr)byte_0, bool_0: true);
	}

	internal static int smethod_73(TargetProcess gclass2_0)
	{
		if (!smethod_419(gclass2_0))
		{
			return 8;
		}
		return 4;
	}

	internal static bool TerminateProcessThread(ProcessThreadInfo threadInfo)
	{
		IntPtr threadHandle = OpenThread(Class124.Enum31.flag_0, bool_0: false, threadInfo.GetThreadId());
		if (!(threadHandle == IntPtr.Zero))
		{
			bool result = TerminateThread(threadHandle, 0);
			CloseHandle(threadHandle);
			return result;
		}
		return false;
	}

	internal static void smethod_75(Class53 class53_0, Class59 class59_0, Class63 class63_0)
	{
		smethod_136(class53_0, Enum7.const_266, (Class56)class59_0, (Class56)class63_0);
	}

	internal static void smethod_76(Stream stream_0, Class165 class165_0)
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

	internal static void smethod_77(Class179.Class182 class182_0, int int_0)
	{
		if (class182_0.int_1++ == 32768)
		{
			throw smethod_527();
		}
		class182_0.byte_0[class182_0.int_0++] = (byte)int_0;
		class182_0.int_0 &= 32767;
	}

	internal static void smethod_78(byte[] byte_0, GClass4 gclass4_0)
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

	internal static void smethod_79(MainForm gform0_0)
	{
		StringBuilder stringBuilder = smethod_528("Extreme Injector v");
		Version version_ = smethod_531(smethod_530(smethod_529(smethod_449(typeof(MainForm).TypeHandle))));
		smethod_533(smethod_534(smethod_533(stringBuilder, smethod_532(version_)), '.'), smethod_535(version_));
		if (smethod_536(version_) != 0)
		{
			smethod_533(smethod_534(stringBuilder, '.'), smethod_536(version_));
		}
		smethod_537(stringBuilder, " by master131");
		smethod_539((Control)gform0_0, smethod_538((object)stringBuilder));
	}

	internal static Class59 smethod_80(long long_0, Class47 class47_0, Class58 class58_0)
	{
		if (class47_0.bool_0)
		{
			class47_0.class53_0.struct18_0.uint_2 |= 8u;
		}
		return smethod_125(class58_0, long_0);
	}

	internal static Class154 smethod_81(Enum39 enum39_0, string string_0)
	{
		return Class6.smethod_5(smethod_512(string_0, FileMode.Open, FileAccess.Read, FileShare.ReadWrite), string_0, bool_0: true, enum39_0);
	}

	internal static void smethod_82(Class53 class53_0, Class63 class63_0)
	{
		smethod_347((Class56)class63_0, Enum7.const_463, class53_0);
	}

	[DllImport("kernel32.dll")]
	internal static extern IntPtr CreateRemoteThread(IntPtr intptr_0, IntPtr intptr_1, UIntPtr uintptr_0, IntPtr intptr_2, IntPtr intptr_3, uint uint_0, IntPtr intptr_4);

	internal static void smethod_83(object[] object_0, CallingConvention callingConvention_0, Class56 class56_0, Class47 class47_0)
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
	internal static extern bool EnumWindows(Class124.Delegate46 delegate46_0, IntPtr intptr_0);

	internal static object smethod_84(Class47 class47_0, Class58 class58_0)
	{
		return new Class47.Class48(class58_0);
	}

	internal static bool smethod_85(Class152 class152_0)
	{
		return class152_0.method_8() != null;
	}

	internal static void smethod_86(Class117 class117_0, IntPtr intptr_0)
	{
		class117_0.method_18(intptr_0);
	}

	internal static bool smethod_87(TargetProcess gclass2_0)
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
	internal static extern uint QueryDosDevice(string string_0, [Out] StringBuilder stringBuilder_0, int int_0);

	[DllImport("kernel32.dll", CharSet = CharSet.Auto)]
	internal static extern IntPtr GetModuleHandle(string string_0);

	internal static void UpdateThreadActionButton(ProcessToolsForm form)
	{
		NativeThreadInfo threadInfo = ((ProcessThreadInfo)smethod_546((DataGridViewBand)smethod_545(smethod_544(form.dataGridView_1), 0))).GetNativeThreadInfo();
		if (threadInfo.ThreadRecord.ThreadState == 5 && threadInfo.ThreadRecord.WaitReason == Class124.Enum23.const_5)
		{
			smethod_539((Control)form.button_3, "Resume");
		}
		else
		{
			smethod_539((Control)form.button_3, "Suspend");
		}
	}

	internal static bool smethod_89(Class137 class137_0)
	{
		return !smethod_382(class137_0);
	}

	[DllImport("advapi32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	internal static extern bool AdjustTokenPrivileges(IntPtr intptr_0, [MarshalAs(UnmanagedType.Bool)] bool bool_0, ref Class121.Struct33 struct33_0, uint uint_0, IntPtr intptr_1, IntPtr intptr_2);

	internal static string smethod_90(int int_0, Class166 class166_0)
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

	internal static void smethod_91(Class58 class58_0, Enum12 enum12_0, Class53 class53_0)
	{
		smethod_148(Enum7.const_240, class58_0, class53_0, enum12_0);
	}

	internal static Class143 smethod_92(Class5 class5_0, Class154 class154_0)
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

	internal static void smethod_93(IEnumerable<GClass4.Class132> ienumerable_0, GClass4 gclass4_0)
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

	internal static void smethod_94(Class53 class53_0)
	{
		if (!class53_0.method_0() && Class49.bool_0)
		{
			throw smethod_479("This instruction is only available in x86 mode.");
		}
		smethod_31(class53_0, Enum7.const_465);
	}

	internal static void smethod_95(GClass4 gclass4_0)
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

	internal static int smethod_96(Class179.Class183 class183_0, Class179.Class181 class181_0)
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

	internal static bool ResumeProcessThread(ProcessThreadInfo threadInfo)
	{
		IntPtr threadHandle = OpenThread(Class124.Enum31.flag_1, bool_0: false, threadInfo.GetThreadId());
		if (threadHandle == IntPtr.Zero)
		{
			return false;
		}
		int previousSuspendCount = ResumeThread(threadHandle);
		CloseHandle(threadHandle);
		return previousSuspendCount != -1;
	}

	internal static void smethod_98(Class53 class53_0, ulong ulong_0)
	{
		smethod_303(8L, (object)ulong_0, class53_0);
	}

	internal static byte[] LoadBeaEngineX64()
	{
		return (byte[])smethod_548(GetEmbeddedResourceManager(), "BeaEnginex64", EmbeddedResources.Culture);
	}

	internal static Bitmap smethod_100(Icon icon_0)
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

	internal static void smethod_101(long long_0, Class166 class166_0, Class138 class138_0)
	{
		class138_0.method_5(new List<Class139>());
		class138_0.method_7(new List<Class138>());
		class138_0.class166_0 = class166_0;
		class138_0.long_0 = long_0;
		smethod_407(class138_0);
	}

	internal static bool smethod_102(TargetProcess gclass2_0)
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

	internal static bool smethod_103(ProcessModuleInfo gclass1_0, Class93 class93_0)
	{
		Class93.Class120 closure8_0 = new Class93.Class120();
		closure8_0.gclass1_0 = gclass1_0;
		if (smethod_380(class93_0, closure8_0.gclass1_0) > 0)
		{
			if (class93_0.method_8(class93_0.method_19().method_0()))
			{
				IntPtr intPtr = smethod_221(EnumerateProcessModules(class93_0.method_19()).FirstOrDefault(new Func<ProcessModuleInfo, bool>(closure8_0.method_0)) ?? throw smethod_524("Unable to find ntdll.dll in the specified process."), "LdrUnloadDll", bool_0: false);
				if (intPtr == IntPtr.Zero)
				{
					throw smethod_503("Unable to find the LdrUnloadDll function inside the specified process.");
				}
				IntPtr intPtr2 = CreateInjectionThread((Class83)class93_0, intPtr, closure8_0.gclass1_0.method_0());
				if (!(intPtr2 == IntPtr.Zero))
				{
					smethod_152((Class83)class93_0, intPtr2, -1);
					GetExitCodeThread(intPtr2, out uint uint_);
					smethod_108((Class83)class93_0, intPtr2);
					if (uint_ == 0)
					{
						return EnumerateProcessModules(class93_0.method_19()).All((ProcessModuleInfo gclass1_1) => gclass1_1.method_0() != closure8_0.gclass1_0.method_0());
					}
					return false;
				}
				throw smethod_507("Unable to create thread in the specified process.");
			}
			throw smethod_555("Unable to open the specified process for injection.");
		}
		return false;
	}

	internal static void smethod_104(ScrambleOptionsForm gform1_0, IEnumerable<ScrambleOptionsForm.Class32> ienumerable_0)
	{
		IEnumerator<ScrambleOptionsForm.Class32> enumerator = ienumerable_0.GetEnumerator();
		try
		{
			while (smethod_511((IEnumerator)enumerator))
			{
				ScrambleOptionsForm.Class32 current = enumerator.Current;
				smethod_556((Control)current.method_0(), (object)current.method_2());
				smethod_557(current.method_0(), new EventHandler(ScrambleOptionsForm.Class34.CacheSlot_GForm1_9.method_0));
				smethod_559(current.method_0(), (bool)smethod_558(current.method_2(), (object)ApplicationSettings.class12_0.class14_0.injectorScrambleOptions_0));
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

	internal static void smethod_105(ushort ushort_0, Class53 class53_0)
	{
		smethod_303(2L, (object)ushort_0, class53_0);
	}

	[DllImport("kernel32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	internal static extern bool TerminateProcess(IntPtr intptr_0, int int_0);

	[DllImport("user32.dll")]
	internal static extern uint GetClassLong(IntPtr intptr_0, int int_0);

	internal static bool smethod_106(Class179.Class181 class181_0)
	{
		return class181_0.int_0 == class181_0.int_1;
	}

	internal static void smethod_107(GClass4 gclass4_0)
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
	internal static extern uint NtQueryInformationProcess_1(IntPtr intptr_0, Class124.Enum26 enum26_0, out IntPtr intptr_1, int int_0, out int int_1);

	[DllImport("kernel32")]
	internal static extern bool MoveFileEx(string string_0, string string_1, int int_0);

	[DllImport("kernel32.dll")]
	internal static extern bool GetThreadContext(IntPtr intptr_0, ref Class124.Struct53 struct53_0);

	[DllImport("shell32.dll")]
	internal static extern void DragFinish(IntPtr intptr_0);

	internal static void smethod_108(Class83 class83_0, IntPtr intptr_0)
	{
		CloseHandle(intptr_0);
	}

	internal static bool smethod_109(ProcessModuleInfo gclass1_0)
	{
		return !gclass1_0.method_10();
	}

	internal static void smethod_110(Class57 class57_0, Class59 class59_0, Class53 class53_0)
	{
		smethod_136(class53_0, Enum7.const_64, (Class56)class59_0, (Class56)class57_0);
	}

	[DllImport("kernel32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	internal static extern bool GetExitCodeProcess(IntPtr intptr_0, out uint uint_0);

	internal static void smethod_111(MainForm gform0_0, int int_0)
	{
		if (int_0 != -1)
		{
			DataGridViewRow dataGridViewRow = smethod_499(smethod_494(gform0_0.dataGridView_0), int_0);
			bool flag = !(bool)smethod_562(smethod_561(smethod_560(dataGridViewRow), 0));
			smethod_563(smethod_561(smethod_560(dataGridViewRow), 0), (object)flag);
			((MainForm.Class21)smethod_546((DataGridViewBand)dataGridViewRow)).method_0().bool_0 = flag;
			ApplicationSettings.Save();
		}
	}

	internal static void smethod_112(Class47.Enum6 enum6_0, Class57 class57_0, Class47 class47_0)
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

	internal static void smethod_113(DependencyDownloaderForm form3_0)
	{
		ComponentResourceManager componentResourceManager = smethod_564(smethod_449(typeof(DependencyDownloaderForm).TypeHandle));
		form3_0.label_0 = smethod_488();
		form3_0.progressBar_0 = smethod_565();
		smethod_491((Control)form3_0);
		smethod_566((Control)form3_0.label_0, bool_0: true);
		smethod_568((Control)form3_0.label_0, smethod_567("Segoe UI", 8.75f));
		form3_0.label_0.Location = new Point(9, 9);
		form3_0.label_0.Name = "statusLabel";
		form3_0.label_0.Size = new Size(170, 15);
		form3_0.label_0.TabIndex = 0;
		#if MODDED
		form3_0.label_0.Text = "Waiting for a local dependency package...";
		#else
		form3_0.label_0.Text = "Connecting to download link...";
		#endif
		form3_0.progressBar_0.Location = new Point(12, 29);
		form3_0.progressBar_0.Name = "mainProgressBar";
		form3_0.progressBar_0.Size = new Size(448, 23);
		form3_0.progressBar_0.TabIndex = 1;
		form3_0.AutoScaleDimensions = new SizeF(96f, 96f);
		form3_0.AutoScaleMode = AutoScaleMode.Dpi;
		form3_0.ClientSize = new Size(472, 64);
		form3_0.Controls.Add(form3_0.progressBar_0);
		form3_0.Controls.Add(form3_0.label_0);
		form3_0.Font = new Font("Segoe UI", 8.25f);
		form3_0.FormBorderStyle = FormBorderStyle.FixedSingle;
		form3_0.Icon = (Icon)componentResourceManager.GetObject("$this.Icon");
		form3_0.MaximizeBox = false;
		form3_0.MinimizeBox = false;
		form3_0.Name = "DepedencyDownloadForm";
		#if MODDED
		form3_0.Text = "Offline Dependency Installer";
		#else
		form3_0.Text = "Dependency Downloader";
		#endif
		form3_0.FormClosing += new FormClosingEventHandler(form3_0.method_3);
		form3_0.Load += new EventHandler(form3_0.method_2);
		form3_0.ResumeLayout(performLayout: false);
		form3_0.PerformLayout();
	}

	internal static void smethod_114(Class53 class53_0)
	{
		class53_0.struct18_0.struct14_0.method_0();
		class53_0.struct18_0.struct16_0.method_0();
		class53_0.struct18_0.struct17_1.method_0();
		class53_0.struct18_0.struct17_0.method_0();
		class53_0.struct18_0.uint_0 = 0u;
	}

	[DllImport("user32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	internal static extern bool IsWindow(IntPtr intptr_0);

	[DllImport("kernel32.dll", SetLastError = true)]
	internal static extern int SuspendThread(IntPtr intptr_0);

	internal static Class59 smethod_115(Class58 class58_0, long long_0, Class47 class47_0)
	{
		if (class47_0.bool_0)
		{
			class47_0.class53_0.struct18_0.uint_2 |= 8u;
		}
		return smethod_359(class58_0, long_0);
	}

	internal static int smethod_116(Type type_0)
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
			throw smethod_479(smethod_571((object)"Unregistered PlatformStruct detected. (", (object)type_0, (object)")"));
		}
		return value[value.Length - 1];
	}

	internal static void smethod_117(Class53 class53_0, IntPtr intptr_0)
	{
		smethod_303((long)IntPtr.Size, (object)(long)intptr_0, class53_0);
	}

	internal static void smethod_118(Class100 class100_0)
	{
		Class100 @class = class100_0.vmethod_12();
		Class100 class2 = class100_0.vmethod_11();
		@class.vmethod_8(class100_0.vmethod_7());
		class2.vmethod_10(class100_0.vmethod_9());
	}

	[DllImport("kernel32.dll", ExactSpelling = true, SetLastError = true)]
	internal static extern bool VirtualFreeEx(IntPtr intptr_0, IntPtr intptr_1, UIntPtr uintptr_0, Class124.Enum28 enum28_0);

	internal static void smethod_119(IntPtr intptr_0)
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

	internal static void smethod_120(Class47 class47_0, Class57 class57_0, int int_0, bool bool_0)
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

	internal static ThreadWaitReason GetThreadWaitReason(NativeThreadInfo threadInfo)
	{
		return (ThreadWaitReason)threadInfo.ThreadRecord.WaitReason;
	}

	internal static int smethod_122(byte[] byte_0, byte[] byte_1, int int_0 = 0)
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
	internal static extern bool EnumProcessModulesEx(IntPtr intptr_0, IntPtr[] intptr_1, uint uint_0, out uint uint_1, uint uint_2);

	internal static ResourceManager GetEmbeddedResourceManager()
	{
		if (EmbeddedResources.ResourceManager == null)
		{
			EmbeddedResources.ResourceManager = smethod_574("\u0002.\u0005", smethod_529(smethod_449(typeof(EmbeddedResources).TypeHandle)));
		}
		return EmbeddedResources.ResourceManager;
	}

	internal static Class57 smethod_124(ulong ulong_0)
	{
		if (!Class127.bool_0)
		{
			return new Class57((IntPtr)(int)ulong_0);
		}
		return new Class57((IntPtr)(long)ulong_0);
	}

	internal static Class59 smethod_125(Class58 class58_0, long long_0 = 0L)
	{
		return smethod_160(4u, (IntPtr)long_0, class58_0);
	}

	internal static void smethod_126(Class57 class57_0, Class59 class59_0, Class53 class53_0)
	{
		smethod_136(class53_0, Enum7.const_266, (Class56)class59_0, (Class56)class57_0);
	}

	internal static bool smethod_127(Class89 class89_0, Exception exception_0)
	{
		class89_0.method_35(exception_0);
		return false;
	}

	internal static int smethod_128(Class93 class93_0, Class117 class117_0, IntPtr intptr_0)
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

	internal static int smethod_129(byte[] byte_0, int int_0, int int_1, Class179.Class180 class180_0)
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

	internal static List<Class152> smethod_130(ProcessModuleInfo gclass1_0)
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

	internal static void smethod_131(Class179.Class182 class182_0, int int_0, int int_1)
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

	internal static bool smethod_132(Class129 class129_0, Class117 class117_0, IntPtr intptr_0)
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

	internal static bool smethod_133(Class62 class62_0, Class62 class62_1)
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

	internal static long smethod_134(Class154 class154_0, uint uint_0)
	{
		return class154_0.interface3_0.imethod_0(class154_0, uint_0);
	}

	internal static bool smethod_135(ref string string_0, IntPtr intptr_0)
	{
		if (smethod_576(string_0, ".dll"))
		{
			string_0 = smethod_577(string_0, 0, smethod_476(string_0) - 4);
		}
		RtlInitUnicodeString(out Class124.Struct42 struct42_, ".dll");
		RtlInitUnicodeString(out Class124.Struct42 struct42_2, string_0);
		RtlInitUnicodeString(out Class124.Struct42 struct42_3, "");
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
			string_0 = smethod_509(string_0, ".dll");
		}
		smethod_480(intptr_);
		return false;
	}

	internal static void smethod_136(Class53 class53_0, Enum7 enum7_0, Class56 class56_0, Class56 class56_1)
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
	internal static extern bool TerminateThread(IntPtr intptr_0, int int_0);

	internal static object smethod_137(ExportParameter class17_0)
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
	internal static extern IntPtr LoadLibrary(string string_0);

	internal static bool smethod_138(ref string string_0, [Out] ExportedFunctionsForm form0_0, string string_1)
	{
		if (!smethod_580(string_1, "0x") && !smethod_580(string_1, "&H"))
		{
			string_0 = string_1;
			return false;
		}
		string_0 = smethod_581(string_1, 2);
		return true;
	}

	internal static bool smethod_139(Class91 class91_0, Class53 class53_0)
	{
		return smethod_234(class53_0, (Class84)class91_0);
	}

	internal static void smethod_140(Class179.Class181 class181_0)
	{
		class181_0.uint_0 >>= class181_0.int_2 & 7;
		class181_0.int_2 &= -8;
	}

	[DllImport("ntdll.dll")]
	internal static extern void RtlFreeUnicodeString(ref Class124.Struct42 struct42_0);

	internal static IntPtr smethod_141(Class90 class90_0, IntPtr intptr_0, IntPtr intptr_1, byte[] byte_0, ref Class124.Struct53 struct53_0, out int int_0, out int int_1, ref int int_2)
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

	internal static void smethod_142(byte[] byte_0, byte[] byte_1, GClass4 gclass4_0)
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

	internal static byte[] smethod_143(Class166 class166_0, int int_0)
	{
		return smethod_448((BinaryReader)class166_0.class5_0, int_0);
	}

	internal static void smethod_144(ProcessSelectorForm form5_0)
	{
		smethod_495(smethod_494(form5_0.dataGridView_0));
		Class77[] array = smethod_406();
		foreach (Class77 @class in array)
		{
			string text = smethod_326(@class);
			if (smethod_282(@class) && smethod_476(text) != 0)
			{
				TargetProcess gClass = smethod_47(@class.method_2());
				if (gClass != null)
				{
					Icon icon = smethod_269(@class);
					Bitmap bitmap = ((icon == null) ? smethod_496(22, 22) : smethod_100(icon));
					int int_ = smethod_498(smethod_494(form5_0.dataGridView_0), new object[2]
					{
						bitmap,
						smethod_497("{0:X8}-{1}", (object)@class.method_2(), (object)text)
					});
					smethod_500((DataGridViewBand)smethod_499(smethod_494(form5_0.dataGridView_0), int_), (object)gClass);
				}
			}
		}
	}

	internal static IntPtr CreateInjectionThreadCore(IntPtr parameter, IntPtr startAddress, bool hideFromDebugger, Class83 injectionMethod)
	{
		if (Class127.bool_1 && NtCreateThreadEx(out IntPtr threadHandle, 2097151u, IntPtr.Zero, injectionMethod.method_2(), startAddress, parameter, hideFromDebugger ? 4u : 0u, 0u, 0u, 0u, IntPtr.Zero) == 0)
		{
			return threadHandle;
		}
		if (hideFromDebugger && Class127.bool_3)
		{
			threadHandle = CreateRemoteThread(injectionMethod.method_2(), IntPtr.Zero, UIntPtr.Zero, startAddress, parameter, 4u, IntPtr.Zero);
			if (threadHandle != IntPtr.Zero)
			{
				NtSetInformationThread(threadHandle, Class124.ThreadInformationClass.ThreadHideFromDebugger, IntPtr.Zero, 0);
				ResumeThread(threadHandle);
			}
		}
		else
		{
			threadHandle = CreateRemoteThread(injectionMethod.method_2(), IntPtr.Zero, UIntPtr.Zero, startAddress, parameter, 0u, IntPtr.Zero);
		}
		return threadHandle;
	}

	[DllImport("user32.dll", SetLastError = true)]
	internal static extern int GetWindowThreadProcessId(IntPtr intptr_0, out int int_0);

	internal static string smethod_146(string string_0)
	{
		string string_2;
		string string_;
		do
		{
			string_ = smethod_582();
			string_2 = smethod_509(smethod_577(smethod_583(Guid.NewGuid().ToString(), "-", ""), 0, smethod_453(Class127.random_0, 5, 10)), string_0);
		}
		while (smethod_585(string_ = smethod_584(string_, string_2)));
		return string_;
	}

	internal static TargetProcess[] smethod_147(string string_0, bool bool_0 = true)
	{
		List<TargetProcess> list = new List<TargetProcess>();
		TargetProcess[] array = smethod_154();
		foreach (TargetProcess gClass in array)
		{
			string string_ = gClass.method_2();
			if (!bool_0 && smethod_586(string_, ".exe", StringComparison.OrdinalIgnoreCase))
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

	internal static void smethod_148(Enum7 enum7_0, Class58 class58_0, Class53 class53_0, Enum12 enum12_0)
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
	internal static extern bool IsWow64Process(IntPtr intptr_0, out bool bool_0);

	[DllImport("psapi.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	internal static extern bool EnumProcessModules(IntPtr intptr_0, [Out][MarshalAs(UnmanagedType.LPArray)] IntPtr[] intptr_1, uint uint_0, out uint uint_1);

	internal static void smethod_149(Class56 class56_0, Class56.Struct11 struct11_0)
	{
		class56_0.method_1(Class56.smethod_0<Class56.Struct11, Class56.Struct6>(struct11_0));
	}

	internal static bool smethod_150(Class77 class77_0)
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

	internal static bool smethod_152(Class83 class83_0, IntPtr intptr_0, int int_0)
	{
		return WaitForSingleObject(intptr_0, (int_0 == -1) ? uint.MaxValue : ((uint)int_0)) == 0;
	}

	[DllImport("shell32.dll")]
	internal static extern uint DragQueryFile(IntPtr intptr_0, uint uint_0, [Out] StringBuilder stringBuilder_0, uint uint_1);

	internal static MainForm.Class21[] smethod_153(MainForm gform0_0)
	{
		return smethod_494(gform0_0.dataGridView_0).Cast<DataGridViewRow>()
			.Select(new Func<DataGridViewRow, MainForm.Class21>(MainForm.Class23.CacheSlot_GForm0_9.method_1))
			.Where(new Func<MainForm.Class21, bool>(MainForm.Class23.CacheSlot_GForm0_9.method_2))
			.ToArray();
	}

	internal static TargetProcess[] smethod_154()
	{
		uint num = 0u;
		List<TargetProcess> list = new List<TargetProcess>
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
				TargetProcess gClass = new TargetProcess(array[num4]);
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
	internal static extern bool Thread32First(IntPtr intptr_0, ref Class124.Struct43 struct43_0);

	internal static void smethod_155(Stream0 stream0_0)
	{
		if (!stream0_0.bool_0)
		{
			throw smethod_588((string)null, "Can not access a closed Stream.");
		}
	}

	internal static void smethod_156(Class5 class5_0, long long_0)
	{
		smethod_440(smethod_463((BinaryReader)class5_0), long_0);
	}

	internal static void smethod_157(MainForm gform0_0, string string_0, Exception exception_0)
	{
		MainForm.Class31 @class = new MainForm.Class31
		{
			gform0_0 = gform0_0,
			string_0 = string_0,
			exception_0 = exception_0
		};
		smethod_589(gform0_0, new MethodInvoker(@class.method_0));
	}

	[DllImport("kernel32.dll", SetLastError = true)]
	internal static extern uint WaitForSingleObject(IntPtr intptr_0, uint uint_0);

	internal static void smethod_158(Class165 class165_0)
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

	internal static Class167 smethod_159(Class154 class154_0, Class5 class5_0)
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

	internal static Class59 smethod_160(uint uint_0, IntPtr intptr_0, Class58 class58_0)
	{
		Class59 @class = new Class59();
		Class52.smethod_51()(@class, class58_0, intptr_0, uint_0);
		return @class;
	}

	[DllImport("kernel32.dll")]
	internal static extern bool SetThreadContext(IntPtr intptr_0, IntPtr intptr_1);

	internal static List<Class164> smethod_161(Class5 class5_0, Class148 class148_0, Class154 class154_0)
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

	internal static void smethod_162(Class165 class165_0)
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

	internal static void smethod_163(Class53 class53_0, Class63 class63_0, Class63 class63_1)
	{
		smethod_136(class53_0, Enum7.const_575, (Class56)class63_0, (Class56)class63_1);
	}

	internal static Class113[] smethod_164(Class112 class112_0)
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

	internal static byte smethod_165()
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

	internal static Class57 smethod_166(int int_0)
	{
		return new Class57((IntPtr)int_0);
	}

	internal static void smethod_167(Class179.Class182 class182_0, int int_0, int int_1, int int_2)
	{
		while (int_1-- > 0)
		{
			class182_0.byte_0[class182_0.int_0++] = class182_0.byte_0[int_0++];
			class182_0.int_0 &= 32767;
			int_0 &= 0x7FFF;
		}
	}

	internal static void smethod_168(Class59 class59_0, Class63 class63_0, Class53 class53_0)
	{
		smethod_136(class53_0, Enum7.const_1, (Class56)class63_0, (Class56)class59_0);
	}

	internal static int smethod_169(Class179.Class182 class182_0, Class179.Class181 class181_0, int int_0)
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

	internal static void smethod_170(Class53 class53_0, Class63 class63_0)
	{
		smethod_347((Class56)class63_0, Enum7.const_419, class53_0);
	}

	internal static void smethod_171(InjectionModule class16_0)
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
			((IDisposable)@class)?.Dispose();
		}
		ExportedFunctionsForm form = new ExportedFunctionsForm();
		form.method_1(class16_0);
		form.method_3(@class);
		smethod_521((Form)form);
	}

	internal static void smethod_172(Class53 class53_0)
	{
		if (!class53_0.method_0() && Class49.bool_0)
		{
			throw smethod_479("This instruction is only available in x86 mode.");
		}
		smethod_31(class53_0, Enum7.const_464);
	}

	internal static Stream smethod_173(Class154 class154_0)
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
	internal static extern IntPtr VirtualAlloc(IntPtr intptr_0, UIntPtr uintptr_0, Class124.Enum33 enum33_0, Class124.Enum34 enum34_0);

	internal static IntPtr smethod_174(Class82 class82_0, long long_0, Class124.Enum34 enum34_0)
	{
		return class82_0.method_15(IntPtr.Zero, long_0, enum34_0);
	}

	internal static bool smethod_175(Class166 class166_0, int int_0)
	{
		return smethod_277(class166_0, (long)(int)(smethod_442(smethod_463((BinaryReader)class166_0.class5_0)) - class166_0.long_0), int_0);
	}

	internal static void smethod_176(string string_0, MainForm gform0_0, string string_1)
	{
		smethod_469((IWin32Window)gform0_0, smethod_596(new string[5]
		{
			"The DLL you have selected, \"",
			string_1, "\" requires \"",
			string_0, "\" in order to work properly, but you are running Windows XP which does not support it. Please notify the creator of the DLL to build in Release mode with XP compatibility."
		}), "Extreme Injector v3", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
	}

	internal static IntPtr smethod_177(Class90 class90_0, IntPtr intptr_0, IntPtr intptr_1, byte[] byte_0, ref Class124.Struct54 struct54_0, out int int_0, out int int_1, ref int int_2)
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
	internal static extern int VirtualQuery(IntPtr intptr_0, out Class124.Struct46 struct46_0, uint uint_0);

	internal static List<ProcessThreadInfo> EnumerateProcessThreads(TargetProcess targetProcess)
	{
		List<ProcessThreadInfo> threads = new List<ProcessThreadInfo>();
		IEnumerator<int> threadIds = smethod_66(targetProcess).GetEnumerator();
		try
		{
			while (smethod_511((IEnumerator)threadIds))
			{
				int threadId = threadIds.Current;
				ProcessThreadInfo threadInfo = new ProcessThreadInfo(targetProcess, threadId);
				if (PopulateThreadInfo(threadInfo))
				{
					threads.Add(threadInfo);
				}
			}
			return threads;
		}
		finally
		{
			if (threadIds != null)
			{
				smethod_446((IDisposable)threadIds);
			}
		}
	}

	[DllImport("kernel32", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
	internal static extern IntPtr GetProcAddress(IntPtr intptr_0, string string_0);

	[DllImport("kernel32.dll", SetLastError = true)]
	internal static extern bool VirtualProtect(IntPtr intptr_0, UIntPtr uintptr_0, Class124.Enum34 enum34_0, out Class124.Enum34 enum34_1);

	internal static byte[] LoadBeaEngineX86()
	{
		return (byte[])smethod_548(GetEmbeddedResourceManager(), "BeaEnginex86", EmbeddedResources.Culture);
	}

	internal static void smethod_180(object object_0, Class47 class47_0, Class47.Enum6 enum6_0)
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
				throw smethod_479("Unknown object type.");
			}
			smethod_423(enum6_0, class47_0, class59_);
		}
		else
		{
			smethod_112(enum6_0, class2, class47_0);
		}
	}

	internal static string smethod_181(ThreadPriorityLevel threadPriorityLevel_0)
	{
		string text = threadPriorityLevel_0.ToString();
		int num = smethod_476(text);
		for (int i = 1; i < num; i++)
		{
			if (char.IsUpper(smethod_517(text, i)))
			{
				text = smethod_598(text, i, " ");
				break;
			}
		}
		return text;
	}

	internal static TargetProcess smethod_182(IntPtr intptr_0, int int_0)
	{
		TargetProcess gClass = new TargetProcess((uint)int_0);
		gClass.method_11(intptr_0);
		TargetProcess gClass2 = gClass;
		if (smethod_102(gClass2))
		{
			return gClass2;
		}
		return null;
	}

	internal static bool smethod_183(IntPtr intptr_0)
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

	internal static void smethod_184(Encoding encoding_0, GClass4 gclass4_0, string string_0)
	{
		smethod_78(smethod_510(encoding_0, string_0), gclass4_0);
	}

	internal static string smethod_185(IEnumerable<byte> ienumerable_0)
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

	internal static Class96.Class168 smethod_186(Type type_0, int int_0)
	{
		return new Class96.Class168
		{
			int_0 = smethod_240(type_0) + int_0,
			bool_0 = true
		};
	}

	internal static Class56.Struct8 smethod_187(Class56 class56_0)
	{
		return Class56.smethod_0<Class56.Struct6, Class56.Struct8>(class56_0.method_0());
	}

	internal static void smethod_188(IntPtr intptr_0)
	{
		if (Class49.delegate0_0 == null)
		{
			Class49.delegate0_0 = smethod_204();
		}
		Class49.delegate0_0(intptr_0);
	}

	internal static void smethod_189(Class63 class63_0, Class57 class57_0, Class53 class53_0)
	{
		smethod_136(class53_0, Enum7.const_560, (Class56)class63_0, (Class56)class57_0);
	}

	internal static void smethod_190()
	{
		try
		{
			Class177.smethod_0();
		}
		catch (Exception)
		{
		}
	}

	internal static bool smethod_191(out string string_0)
	{
		#if MODDED
		string_0 = null;
		return false;
		#else
		string_0 = null;
		try
		{
			if (smethod_600())
			{
				CookieWebClient @class = new CookieWebClient();
				try
				{
					string_0 = smethod_601((WebClient)@class, "https://raw.githubusercontent.com/master131/ExtremeInjector/master/version");
					Version version_ = smethod_531(smethod_530(smethod_602()));
					string text = smethod_497("{0}.{1}", (object)smethod_532(version_), (object)smethod_535(version_));
					if (smethod_536(version_) != 0)
					{
						text = smethod_571((object)text, (object)".", (object)smethod_536(version_));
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
		#endif
	}

	internal static Class96.Class168 smethod_192(Type type_0, int int_0)
	{
		return new Class96.Class168
		{
			int_0 = smethod_240(type_0) * int_0
		};
	}

	internal static Class57 smethod_193(long long_0)
	{
		if (!Class127.bool_0)
		{
			return new Class57((IntPtr)(int)long_0);
		}
		return new Class57((IntPtr)long_0);
	}

	internal static ProcessModuleInfo FindModuleByBaseAddress(ProcessModuleCollection modules, IntPtr baseAddress)
	{
		ProcessModuleCollection.BaseAddressLookup lookup = new ProcessModuleCollection.BaseAddressLookup();
		lookup.BaseAddress = baseAddress;
		return modules.Find((ProcessModuleInfo module) => module.method_0() == lookup.BaseAddress);
	}

	internal unsafe static IntPtr smethod_195(Class86 class86_0, IntPtr intptr_0, ProcessModuleInfo gclass1_0)
	{
		byte[] array = class86_0.method_10<byte>(intptr_0, 512);
		int num = smethod_373(array, "\u00C2\u0010\u0000", 0);
		if (num == -1)
		{
			throw smethod_479("Unable to find function end of LdrLoadDll.");
		}
		Array.Resize(ref array, num);
		num = smethod_373(array, "j\u0001", 0);
		if (num == -1)
		{
			throw smethod_479("Unable to detect signature for LdrpLoadDll.");
		}
		fixed (byte* ptr = array)
		{
			Struct30 @struct = default(Struct30);
			@struct.uint_1 = 0u;
			@struct.pByte_0 = ptr + num;
			Struct30 struct30_ = @struct;
			byte* ptr2 = ptr + array.Length;
			int num2;
			while (struct30_.pByte_0 < ptr2 && (num2 = DisassembleInstruction(ref struct30_)) > 0)
			{
				if (!smethod_604(struct30_.struct26_0.method_0(), "call "))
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
					string string_ = "h\u0000\u0000\u0000\u0000h\u0000\u0000\u0000\u0000\u00E8";
					string string_2 = "x????x????x";
					if (!smethod_40(0, string_, array, string_2))
					{
						throw smethod_503("Unable to verify the guessed function is LdrpLoadDll.");
					}
				}
				return intPtr;
			}
			throw smethod_503("The function thought to be LdrpLoadDll is outside ntdll.dll.");
		}
		throw smethod_503("Unable to find call to LdrpLoadDll function inside LdrLoadDll.");
	}

	internal static ICryptoTransform smethod_196(bool bool_0, byte[] byte_0, byte[] byte_1)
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

	internal static void smethod_197(int int_0, Class47 class47_0, Class63 class63_0)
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

	internal static void smethod_198(Class53 class53_0, uint uint_0)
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

	internal static uint smethod_199(uint uint_0, uint uint_1)
	{
		if (uint_1 % uint_0 != 0)
		{
			return uint_1 + uint_0 - uint_1 % uint_0;
		}
		return uint_1;
	}

	[DllImport("kernel32.dll", EntryPoint = "SetThreadContext")]
	internal static extern bool SetThreadContext_1(IntPtr intptr_0, ref Class124.Struct53 struct53_0);

	internal static void smethod_200(Class5 class5_0, uint uint_0)
	{
		smethod_440(smethod_463((BinaryReader)class5_0), (long)uint_0);
	}

	internal static void smethod_201(string string_0, string string_1, string string_2, Class154 class154_0, string string_3, MainForm gform0_0, string string_4, bool bool_0, string string_5, bool bool_1, string string_6)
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
		else if (smethod_332(gform0_0, class154_0.method_2(), string_2, string_3, bool_1, smethod_609("Microsoft Visual C++ {0} Runtime", (object)string_6)))
		{
			DependencyDownloaderForm form = new DependencyDownloaderForm();
			#if MODDED
			smethod_29(form, smethod_609("Microsoft Visual C++ {0} Runtime", (object)string_6), (string)null, smethod_451("vcredist_", smethod_19(class154_0) ? "x86" : "x64", ".exe"));
			#else
			smethod_29(form, string_0, string_1, smethod_451("vcredist_", smethod_19(class154_0) ? "x86" : "x64", ".exe"));
			#endif
			smethod_521((Form)form);
		}
	}

	internal static void smethod_202(Class63 class63_0, Class53 class53_0, Class63 class63_1)
	{
		smethod_136(class53_0, Enum7.const_64, (Class56)class63_0, (Class56)class63_1);
	}

	internal static Class89.Enum44 smethod_203(Class89 class89_0)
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
	internal static extern bool EnumProcesses(uint[] uint_0, uint uint_1, out uint uint_2);

	[DllImport("shell32.dll")]
	internal static extern void DragAcceptFiles(IntPtr intptr_0, bool bool_0);

	internal static Class49.Delegate0 smethod_204()
	{
		IntPtr intptr_ = smethod_611(smethod_610(((NativeAsmJitMemoryManager)GetAsmJitMemoryManager()).NativeInstance), 4 * IntPtr.Size);
		if (Class49.bool_0)
		{
			byte[] array = new byte[100];
			smethod_612(intptr_, array, 0, array.Length);
			int num = smethod_412(array, "\u00E8\u0000\u0000\u0000\u0000H\u008B\u00CB\u00E8", "x????xxxx", 0);
			if (num == -1)
			{
				return null;
			}
			int num2 = smethod_605(array, num + 1);
			return (Class49.Delegate0)smethod_613(intptr_.smethod_8(num + num2 + 5), smethod_449(typeof(Class49.Delegate0).TypeHandle));
		}
		byte[] array2 = new byte[20];
		smethod_612(intptr_, array2, 0, array2.Length);
		int num3 = smethod_412(array2, "j\u0000\u00E8", "xxx", 0);
		if (num3 == -1)
		{
			return null;
		}
		int num4 = smethod_605(array2, num3 + 3);
		IntPtr intptr_2 = intptr_.smethod_8(num3 + 2 + num4 + 5);
		array2 = new byte[100];
		smethod_612(intptr_2, array2, 0, array2.Length);
		num3 = smethod_412(array2, "\u00E8\u0000\u0000\u0000\u0000V\u00E8\u0000\u0000\u0000\u0000\u0083\u00C4\u0008", "x????xx????xxx", 0);
		if (num3 == -1)
		{
			return null;
		}
		num4 = smethod_605(array2, num3 + 1);
		return (Class49.Delegate0)smethod_613(intptr_2.smethod_8(num3 + num4 + 5), smethod_449(typeof(Class49.Delegate0).TypeHandle));
	}

	internal static void smethod_205(GClass4 gclass4_0)
	{
		if (gclass4_0.class154_0.method_16() == null)
		{
			return;
		}
		int[] array = new int[9];
		smethod_614((Array)array, Class173.struct76_0);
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

	internal static bool smethod_206(Assembly assembly_0, Assembly assembly_1)
	{
		return true;
	}

	internal static TargetProcess smethod_207()
	{
		return smethod_182(GetCurrentProcess(), (int)GetCurrentProcessId());
	}

	internal static void smethod_208(MainForm gform0_0, int int_0, string string_0)
	{
		MainForm.Class27 @class = new MainForm.Class27();
		@class.gform0_0 = gform0_0;
		@class.string_0 = string_0;
		@class.int_0 = int_0;
		for (int i = 0; i < @class.int_0; i += 100)
		{
			MainForm.Class28 closure8_0 = new MainForm.Class28();
			closure8_0.class27_0 = @class;
			closure8_0.int_0 = i;
			smethod_615(gform0_0, new Action(closure8_0.method_0));
			smethod_616(100);
		}
	}

	internal static Win32Exception smethod_209(uint uint_0, Class84 class84_0)
	{
		int num = RtlNtStatusToDosError(uint_0);
		if (num == 317L)
		{
			return null;
		}
		Win32Exception ex = smethod_617(num);
		if (!smethod_580(smethod_618((Exception)ex), "Unknown error (0x"))
		{
			return ex;
		}
		return null;
	}

	internal static void smethod_210(TargetProcess gclass2_0)
	{
		ProcessToolsForm form = new ProcessToolsForm();
		form.method_1(gclass2_0);
		smethod_521((Form)form);
	}

	internal static Class154 smethod_211(ProcessModuleInfo gclass1_0)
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

	internal static bool smethod_212(ref IntPtr intptr_0, MainForm gform0_0, [Out] Enum3 enum3_0, string string_0)
	{
		InjectionDebugger.Section("smethod_212 — Inject DLL (dispatch)");
		InjectionDebugger.Detail("Source DLL", string_0);
		InjectionDebugger.Detail("Requested Scramble Preset", InjectionDebuggerNames.PresetName(enum3_0));
		MainForm.Class30 @class = new MainForm.Class30();
		@class.gform0_0 = gform0_0;
		@class.string_0 = string_0;
		intptr_0 = IntPtr.Zero;
		FileStream fileStream = smethod_512(@class.string_0, FileMode.Open, FileAccess.Read, FileShare.Read);
		try
		{
			Class154 class154_ = Class7.smethod_13(fileStream, @class.string_0, bool_0: false, Enum39.const_0);
			if (smethod_19(class154_) != smethod_419(gform0_0.gclass2_0))
			{
				InjectionDebugger.Line("!! Architecture mismatch — DLL bitness does not match target process. Aborting this DLL.");
				InjectionDebugger.Detail("DLL bitness", smethod_19(class154_) ? "32-bit" : "64-bit");
				InjectionDebugger.Detail("Process bitness", smethod_419(gform0_0.gclass2_0) ? "32-bit" : "64-bit");
				MainForm.Class29 closure8_0 = new MainForm.Class29();
				closure8_0.class30_0 = @class;
				closure8_0.string_0 = (smethod_19(class154_) ? "32-bit" : "64-bit");
				closure8_0.string_1 = (smethod_419(gform0_0.gclass2_0) ? "32-bit" : "64-bit");
				smethod_589(gform0_0, new MethodInvoker(closure8_0.method_0));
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
		InjectorOptions class14_ = ApplicationSettings.class12_0.class14_0;
		string string_ = @class.string_0;
		InjectionDebugger.Section("Stage DLL");
		InjectionDebugger.Detail("Stealth Inject (random temp name)", class14_.bool_2);
		if (class14_.bool_2)
		{
			@class.string_0 = smethod_146(".dll");
		}
		if (enum3_0 != Enum3.const_0)
		{
			InjectionDebugger.Line("Scramble preset active — producing scrambled copy of the DLL before injection.");
			InjectionDebugger.Detail("Original staged path", string_);
			if (smethod_604(string_, @class.string_0))
			{
				string text = smethod_584(smethod_523(@class.string_0), smethod_509(smethod_619(@class.string_0), "_Scrambled"));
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
						text, "_",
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
			InjectionDebugger.Section("Run Injection Method");
			InjectionDebugger.Detail("Selected Method", InjectionDebuggerNames.MethodName(enum4_));
			InjectionDebugger.Detail("Staged DLL path", @class.string_0);
			InjectionDebugger.Indent();
			if (enum4_ == Enum4.const_4)
			{
				InjectionDebugger.Line("Branch: Manual Map (Class89). Mapping the image by hand instead of via the loader.");
				InjectionDebugger.Detail("HideFromDebugger", class14_.class13_0.HideFromDebugger);
				InjectionDebugger.Detail("DisableExceptionSupport", class14_.class13_0.DisableExceptionSupport);
				InjectionDebugger.Detail("ManualResolveImports", class14_.class13_0.ManualResolveImports);
				InjectionDebugger.Detail("DisableSEHValidation", class14_.class13_0.DisableSehValidation);
				InjectionDebugger.Detail("Erase PE after map", class14_.bool_3);
#if MODDED
				InjectionDebugger.Detail("Direct syscalls in use", class14_.UseDirectSyscalls && Class127.bool_1);
#endif
				ManualMapAdvancedOptions class13_ = class14_.class13_0;
				Class89 class2 = new Class89(gform0_0.gclass2_0);
				try
				{
#if MODDED
					if (class14_.UseDirectSyscalls && Class127.bool_1)
					{
						class2.method_7(DirectSyscallBackend.Instance);
					}
#endif
					class2.HideFromDebugger = class13_.HideFromDebugger;
					class2.method_25(class13_.DisableExceptionSupport);
					class2.method_31(class13_.ManualResolveImports);
					class2.method_27(class14_.bool_3);
					class2.method_33(class13_.DisableSehValidation);
					intptr_0 = class2.vmethod_7(@class.string_0);
					InjectionDebugger.Detail("Manual Map — mapped base address", intptr_0);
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
				InjectionDebugger.Line("Branch: loader-based method via " + MainForm.dictionary_0[enum4_].Name + " (Class85 subclass).");
				InjectionDebugger.Detail("HideFromDebugger", class14_.class13_0.HideFromDebugger);
				InjectionDebugger.Detail("Erase PE after inject", class14_.bool_3);
				InjectionDebugger.Detail("Hide Module after inject", class14_.bool_4);
#if MODDED
				InjectionDebugger.Detail("Direct syscalls in use", class14_.UseDirectSyscalls && Class127.bool_1);
#endif
				Class85 class3 = (Class85)smethod_623(MainForm.dictionary_0[enum4_], new object[1] { gform0_0.gclass2_0 });
#if MODDED
				if (class14_.UseDirectSyscalls && Class127.bool_1)
				{
					class3.method_7(DirectSyscallBackend.Instance);
				}
#endif
				class3.HideFromDebugger = class14_.class13_0.HideFromDebugger;
				intptr_0 = class3.vmethod_7(@class.string_0);
				InjectionDebugger.Detail("Injected module base address", intptr_0);
				if (class14_.bool_3)
				{
					InjectionDebugger.Line("Post-inject: Erasing PE headers from the injected module (Class94).");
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
						InjectionDebugger.Failure("Erase PE", exception_);
						smethod_157(gform0_0, smethod_451("An error occurred while erasing the PE for \"", smethod_542(string_), "\""), exception_);
					}
				}
				if (class14_.bool_4)
				{
					InjectionDebugger.Line("Post-inject: Hiding the module from the PEB loader lists (Class129).");
					try
					{
						smethod_322(new Class129(gform0_0.gclass2_0), intptr_0);
					}
					catch (Exception exception_2)
					{
						InjectionDebugger.Failure("Hide Module", exception_2);
						smethod_157(gform0_0, smethod_451("An error occurred while hiding the module (", smethod_542(string_), ")."), exception_2);
					}
				}
			}
			if (intptr_0 == IntPtr.Zero)
			{
				throw smethod_624("The injection method used returned NULL (injection failed).");
			}
			InjectionDebugger.Outdent();
			InjectionDebugger.Section("smethod_212 — Inject DLL (success)");
			InjectionDebugger.Detail("Returned base address", intptr_0);
			return true;
		}
		catch (Exception exception_3)
		{
			InjectionDebugger.Outdent();
			InjectionDebugger.Failure("smethod_212 (inject)", exception_3);
			smethod_157(gform0_0, smethod_596(new string[5]
			{
				"An error occurred while injecting \"",
				smethod_542(string_),
				"\" into \"",
				gform0_0.gclass2_0.method_2(),
				"\"."
			}), exception_3);
			return false;
		}
	}

	internal static void smethod_213(Class5 class5_0, int int_0)
	{
		Stream stream_ = smethod_463((BinaryReader)class5_0);
		smethod_440(stream_, smethod_442(stream_) + int_0);
	}

	internal static Class56.Struct7 smethod_214(Class56 class56_0)
	{
		return Class56.smethod_0<Class56.Struct6, Class56.Struct7>(class56_0.method_0());
	}

	internal static Class56.Struct11 smethod_215(Class56 class56_0)
	{
		return Class56.smethod_0<Class56.Struct6, Class56.Struct11>(class56_0.method_0());
	}

	internal static void smethod_216(Enum12 enum12_0, Class58 class58_0, Class53 class53_0)
	{
		smethod_251(class58_0, enum12_0, class53_0, Enum7.const_223);
	}

	internal static Class59 smethod_217(Class47 class47_0, Class58 class58_0, long long_0 = 0L)
	{
		if (class47_0.bool_0)
		{
			class47_0.class53_0.struct18_0.uint_2 |= 8u;
			return smethod_125(class58_0, long_0);
		}
		return smethod_324(class58_0, long_0);
	}

	[DllImport("psapi.dll")]
	internal static extern uint GetProcessImageFileName(IntPtr intptr_0, [Out] StringBuilder stringBuilder_0, uint uint_0);

	internal static void smethod_218(Class53 class53_0, int int_0)
	{
		smethod_303(4L, (object)int_0, class53_0);
	}

	internal static IntPtr smethod_219(Class96 class96_0, int int_0)
	{
		return class96_0.method_17().smethod_8(class96_0.int_1[int_0]);
	}

	internal static int DisassembleInstruction(ref Struct30 disassembly)
	{
		return BeaEngineDisassembler.Disassemble(ref disassembly);
	}

	internal static IntPtr smethod_221(ProcessModuleInfo gclass1_0, string string_0, bool bool_0 = false)
	{
		return gclass1_0.method_14(string_0, bool_0);
	}

	internal static void smethod_222(Class47 class47_0, int int_0)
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

	internal static void smethod_223(Class47 class47_0)
	{
		smethod_198(class47_0.class53_0, class47_0.bool_0 ? 4u : 8u);
	}

	internal static bool smethod_224(Class129 class129_0, ProcessModuleInfo gclass1_0)
	{
		return smethod_132(class129_0, gclass1_0.method_10() ? ((Class117)smethod_250(class129_0.method_0())) : ((Class117)smethod_364(class129_0.method_0())), gclass1_0.method_0());
	}

	internal static Class146 smethod_225(Class154 class154_0, Class5 class5_0)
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

	internal static ProcessModuleInfo smethod_226(ProcessModuleInfo gclass1_0, string string_0)
	{
		string string_ = smethod_432(string_0, (string)null, (string)null, Enum43.flag_2 | (smethod_374(gclass1_0.gclass2_0) ? Enum43.flag_4 : Enum43.flag_0), 0, IntPtr.Zero);
		if (smethod_543(string_))
		{
			return null;
		}
		try
		{
			if (!smethod_603(smethod_626(smethod_625(string_)), "Microsoft Corporation"))
			{
				Class87 @class = new Class87(gclass1_0.gclass2_0);
				try
				{
					IntPtr intPtr = @class.vmethod_7(string_);
					return (intPtr == IntPtr.Zero) ? null : FindModuleByBaseAddress(EnumerateProcessModules(gclass1_0.gclass2_0), intPtr);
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

	internal static int smethod_227(Type type_0)
	{
		if (!Class127.dictionary_0.TryGetValue(type_0, out var value))
		{
			Class127.dictionary_0.Add(type_0, value = smethod_18(type_0));
		}
		return value;
	}

	internal static void smethod_228(ManualMapOptionsForm form2_0)
	{
		ComponentResourceManager componentResourceManager = smethod_564(smethod_449(typeof(ManualMapOptionsForm).TypeHandle));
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
		form2_0.groupBox_0.Name = "manualMapGroupBox";
		form2_0.groupBox_0.Size = new Size(199, 93);
		form2_0.groupBox_0.TabIndex = 1;
		form2_0.groupBox_0.TabStop = false;
		form2_0.groupBox_0.Text = "Manual Map Options";
		form2_0.checkBox_3.AutoSize = true;
		form2_0.checkBox_3.Location = new Point(10, 67);
		form2_0.checkBox_3.Name = "disableHandlerValidationCheckBox";
		form2_0.checkBox_3.Size = new Size(184, 17);
		form2_0.checkBox_3.TabIndex = 2;
		form2_0.checkBox_3.Text = "Disable SEH handler validation";
		form2_0.checkBox_3.UseVisualStyleBackColor = true;
		form2_0.checkBox_3.CheckedChanged += new EventHandler(form2_0.method_3);
		form2_0.checkBox_0.AutoSize = true;
		form2_0.checkBox_0.Location = new Point(10, 44);
		form2_0.checkBox_0.Name = "disableExceptionsCheckBox";
		form2_0.checkBox_0.Size = new Size(161, 17);
		form2_0.checkBox_0.TabIndex = 1;
		form2_0.checkBox_0.Text = "Disable exception support";
		form2_0.checkBox_0.UseVisualStyleBackColor = true;
		form2_0.checkBox_0.CheckedChanged += new EventHandler(form2_0.method_2);
		form2_0.checkBox_1.AutoSize = true;
		form2_0.checkBox_1.Location = new Point(10, 21);
		form2_0.checkBox_1.Name = "manuallyResolveCheckBox";
		form2_0.checkBox_1.Size = new Size(140, 17);
		form2_0.checkBox_1.TabIndex = 0;
		form2_0.checkBox_1.Text = "Manually map imports";
		form2_0.checkBox_1.UseVisualStyleBackColor = true;
		form2_0.checkBox_1.CheckedChanged += new EventHandler(form2_0.method_1);
		form2_0.groupBox_1.Controls.Add(form2_0.checkBox_2);
		form2_0.groupBox_1.Location = new Point(12, 12);
		form2_0.groupBox_1.Name = "generalOptions";
		form2_0.groupBox_1.Size = new Size(199, 47);
		form2_0.groupBox_1.TabIndex = 2;
		form2_0.groupBox_1.TabStop = false;
		form2_0.groupBox_1.Text = "General";
		form2_0.checkBox_2.AutoSize = true;
		form2_0.checkBox_2.Location = new Point(10, 21);
		form2_0.checkBox_2.Name = "hideFromDebuggerCheckBox";
		form2_0.checkBox_2.Size = new Size(173, 17);
		form2_0.checkBox_2.TabIndex = 1;
		form2_0.checkBox_2.Text = "Hide threads from debugger";
		form2_0.checkBox_2.UseVisualStyleBackColor = true;
		form2_0.checkBox_2.CheckedChanged += new EventHandler(form2_0.method_0);
		form2_0.AutoScaleDimensions = new SizeF(96f, 96f);
		form2_0.AutoScaleMode = AutoScaleMode.Dpi;
		form2_0.ClientSize = new Size(223, 170);
		form2_0.Controls.Add(form2_0.groupBox_1);
		form2_0.Controls.Add(form2_0.groupBox_0);
		form2_0.Font = new Font("Segoe UI", 8.25f);
		form2_0.FormBorderStyle = FormBorderStyle.FixedToolWindow;
		form2_0.Icon = (Icon)componentResourceManager.GetObject("$this.Icon");
		form2_0.Name = "AdvancedSettingsForm";
		form2_0.StartPosition = FormStartPosition.CenterParent;
		form2_0.Text = "Advanced Settings";
		form2_0.groupBox_0.ResumeLayout(performLayout: false);
		form2_0.groupBox_0.PerformLayout();
		form2_0.groupBox_1.ResumeLayout(performLayout: false);
		form2_0.groupBox_1.PerformLayout();
		form2_0.ResumeLayout(performLayout: false);
	}

	internal static void smethod_229(ScrambleOptionsForm gform1_0)
	{
		ComponentResourceManager componentResourceManager = smethod_564(smethod_449(typeof(ScrambleOptionsForm).TypeHandle));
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
		gform1_0.groupBox_0.Name = "headersGroupBox";
		gform1_0.groupBox_0.Size = new Size(187, 68);
		gform1_0.groupBox_0.TabIndex = 0;
		gform1_0.groupBox_0.TabStop = false;
		gform1_0.groupBox_0.Text = "Header Options";
		gform1_0.checkBox_1.AutoSize = true;
		gform1_0.checkBox_1.Location = new Point(9, 44);
		gform1_0.checkBox_1.Name = "removeUselessDataCheckBox";
		gform1_0.checkBox_1.Size = new Size(132, 17);
		gform1_0.checkBox_1.TabIndex = 1;
		gform1_0.checkBox_1.Text = "Remove useless data";
		gform1_0.checkBox_1.UseVisualStyleBackColor = true;
		gform1_0.checkBox_0.AutoSize = true;
		gform1_0.checkBox_0.Location = new Point(9, 21);
		gform1_0.checkBox_0.Name = "scrambleFieldsCheckBox";
		gform1_0.checkBox_0.Size = new Size(142, 17);
		gform1_0.checkBox_0.TabIndex = 0;
		gform1_0.checkBox_0.Text = "Scramble header fields";
		gform1_0.checkBox_0.UseVisualStyleBackColor = true;
		gform1_0.groupBox_1.Controls.Add(gform1_0.checkBox_11);
		gform1_0.groupBox_1.Controls.Add(gform1_0.checkBox_12);
		gform1_0.groupBox_1.Controls.Add(gform1_0.checkBox_6);
		gform1_0.groupBox_1.Controls.Add(gform1_0.checkBox_5);
		gform1_0.groupBox_1.Controls.Add(gform1_0.checkBox_4);
		gform1_0.groupBox_1.Controls.Add(gform1_0.checkBox_2);
		gform1_0.groupBox_1.Controls.Add(gform1_0.checkBox_3);
		gform1_0.groupBox_1.Location = new Point(12, 86);
		gform1_0.groupBox_1.Name = "sectionsGroupBox";
		gform1_0.groupBox_1.Size = new Size(187, 186);
		gform1_0.groupBox_1.TabIndex = 1;
		gform1_0.groupBox_1.TabStop = false;
		gform1_0.groupBox_1.Text = "Section Options";
		gform1_0.checkBox_6.AutoSize = true;
		gform1_0.checkBox_6.Location = new Point(9, 159);
		gform1_0.checkBox_6.Name = "createEntryPointCheckBox";
		gform1_0.checkBox_6.Size = new Size(141, 17);
		gform1_0.checkBox_6.TabIndex = 4;
		gform1_0.checkBox_6.Text = "Create new entrypoint";
		gform1_0.checkBox_6.UseVisualStyleBackColor = true;
		gform1_0.checkBox_5.AutoSize = true;
		gform1_0.checkBox_5.Location = new Point(9, 90);
		gform1_0.checkBox_5.Name = "renameSectionsCheckBox";
		gform1_0.checkBox_5.Size = new Size(112, 17);
		gform1_0.checkBox_5.TabIndex = 3;
		gform1_0.checkBox_5.Text = "Rename sections";
		gform1_0.checkBox_5.UseVisualStyleBackColor = true;
		gform1_0.checkBox_4.AutoSize = true;
		gform1_0.checkBox_4.Location = new Point(9, 67);
		gform1_0.checkBox_4.Name = "modifyCodeCheckBox";
		gform1_0.checkBox_4.Size = new Size(139, 17);
		gform1_0.checkBox_4.TabIndex = 2;
		gform1_0.checkBox_4.Text = "Modify assembly code";
		gform1_0.checkBox_4.UseVisualStyleBackColor = true;
		gform1_0.checkBox_2.AutoSize = true;
		gform1_0.checkBox_2.Location = new Point(9, 44);
		gform1_0.checkBox_2.Name = "shiftSectionDataCheckBox";
		gform1_0.checkBox_2.Size = new Size(116, 17);
		gform1_0.checkBox_2.TabIndex = 1;
		gform1_0.checkBox_2.Text = "Shift section data";
		gform1_0.checkBox_2.UseVisualStyleBackColor = true;
		gform1_0.checkBox_3.AutoSize = true;
		gform1_0.checkBox_3.Location = new Point(9, 21);
		gform1_0.checkBox_3.Name = "insertSectionsCheckBox";
		gform1_0.checkBox_3.Size = new Size(128, 17);
		gform1_0.checkBox_3.TabIndex = 0;
		gform1_0.checkBox_3.Text = "Insert extra sections";
		gform1_0.checkBox_3.UseVisualStyleBackColor = true;
		gform1_0.groupBox_2.Controls.Add(gform1_0.checkBox_10);
		gform1_0.groupBox_2.Controls.Add(gform1_0.checkBox_9);
		gform1_0.groupBox_2.Controls.Add(gform1_0.checkBox_7);
		gform1_0.groupBox_2.Controls.Add(gform1_0.checkBox_8);
		gform1_0.groupBox_2.Location = new Point(12, 278);
		gform1_0.groupBox_2.Name = "directoryOptionsGroupBox";
		gform1_0.groupBox_2.Size = new Size(187, 120);
		gform1_0.groupBox_2.TabIndex = 2;
		gform1_0.groupBox_2.TabStop = false;
		gform1_0.groupBox_2.Text = "Directory Options";
		gform1_0.checkBox_10.AutoSize = true;
		gform1_0.checkBox_10.Location = new Point(9, 44);
		gform1_0.checkBox_10.Name = "removeDebugDataCheckBox";
		gform1_0.checkBox_10.Size = new Size(129, 17);
		gform1_0.checkBox_10.TabIndex = 6;
		gform1_0.checkBox_10.Text = "Remove debug data";
		gform1_0.checkBox_10.UseVisualStyleBackColor = true;
		gform1_0.checkBox_9.AutoSize = true;
		gform1_0.checkBox_9.Location = new Point(9, 90);
		gform1_0.checkBox_9.Name = "createFakeDebugDirectoryCheckBox";
		gform1_0.checkBox_9.Size = new Size(169, 17);
		gform1_0.checkBox_9.TabIndex = 5;
		gform1_0.checkBox_9.Text = "Create fake debug directory";
		gform1_0.checkBox_9.UseVisualStyleBackColor = true;
		gform1_0.checkBox_7.AutoSize = true;
		gform1_0.checkBox_7.Location = new Point(9, 67);
		gform1_0.checkBox_7.Name = "moveRelocationTableCheckBox";
		gform1_0.checkBox_7.Size = new Size(138, 17);
		gform1_0.checkBox_7.TabIndex = 4;
		gform1_0.checkBox_7.Text = "Move relocation table";
		gform1_0.checkBox_7.UseVisualStyleBackColor = true;
		gform1_0.checkBox_8.AutoSize = true;
		gform1_0.checkBox_8.Location = new Point(9, 21);
		gform1_0.checkBox_8.Name = "modifyImportTableCheckBox";
		gform1_0.checkBox_8.Size = new Size(128, 17);
		gform1_0.checkBox_8.TabIndex = 3;
		gform1_0.checkBox_8.Text = "Modify import table";
		gform1_0.checkBox_8.UseVisualStyleBackColor = true;
		gform1_0.checkBox_12.AutoSize = true;
		gform1_0.checkBox_12.Location = new Point(9, 113);
		gform1_0.checkBox_12.Name = "shiftSectionMemoryCheckBox";
		gform1_0.checkBox_12.Size = new Size(133, 17);
		gform1_0.checkBox_12.TabIndex = 5;
		gform1_0.checkBox_12.Text = "Shift section memory";
		gform1_0.checkBox_12.UseVisualStyleBackColor = true;
		gform1_0.checkBox_11.AutoSize = true;
		gform1_0.checkBox_11.Location = new Point(9, 136);
		gform1_0.checkBox_11.Name = "stripCharacteristicsCheckBox";
		gform1_0.checkBox_11.Size = new Size(165, 17);
		gform1_0.checkBox_11.TabIndex = 6;
		gform1_0.checkBox_11.Text = "Strip section characteristics";
		gform1_0.checkBox_11.UseVisualStyleBackColor = true;
		gform1_0.AutoScaleDimensions = new SizeF(96f, 96f);
		gform1_0.AutoScaleMode = AutoScaleMode.Dpi;
		gform1_0.ClientSize = new Size(213, 411);
		gform1_0.Controls.Add(gform1_0.groupBox_2);
		gform1_0.Controls.Add(gform1_0.groupBox_1);
		gform1_0.Controls.Add(gform1_0.groupBox_0);
		gform1_0.Font = new Font("Segoe UI", 8.25f);
		gform1_0.FormBorderStyle = FormBorderStyle.FixedToolWindow;
		gform1_0.Icon = (Icon)componentResourceManager.GetObject("$this.Icon");
		gform1_0.Name = "AdvancedScrambleForm";
		gform1_0.StartPosition = FormStartPosition.CenterParent;
		gform1_0.Text = "Advanced Scramble Settings";
		gform1_0.groupBox_0.ResumeLayout(performLayout: false);
		gform1_0.groupBox_0.PerformLayout();
		gform1_0.groupBox_1.ResumeLayout(performLayout: false);
		gform1_0.groupBox_1.PerformLayout();
		gform1_0.groupBox_2.ResumeLayout(performLayout: false);
		gform1_0.groupBox_2.PerformLayout();
		gform1_0.ResumeLayout(performLayout: false);
	}

	internal static bool smethod_230(GClass4 gclass4_0)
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

	internal static void smethod_231(int int_0, Class58 class58_0, Class47 class47_0)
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
	internal static extern bool QueryFullProcessImageName([In] IntPtr intptr_0, [In] int int_0, [Out] StringBuilder stringBuilder_0, ref int int_1);

	internal static void smethod_232(ScrambleOptionsForm gform1_0)
	{
		bool bool_ = smethod_628(gform1_0.checkBox_3);
		smethod_468((Control)gform1_0.checkBox_9, bool_);
		smethod_468((Control)gform1_0.checkBox_7, bool_);
		smethod_468((Control)gform1_0.checkBox_6, bool_);
	}

	internal static Class59 smethod_233(Class63 class63_0, long long_0 = 0L)
	{
		return smethod_425((IntPtr)long_0, 8u, class63_0);
	}

	internal static bool smethod_234(Class53 class53_0, Class84 class84_0)
	{
		IntPtr intPtr = smethod_61(class53_0, class84_0);
		if (!(intPtr == IntPtr.Zero))
		{
			IntPtr intPtr2 = CreateInjectionThread((Class83)class84_0, intPtr, IntPtr.Zero);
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
	internal static extern bool ChangeWindowMessageFilter(uint uint_0, FileDropMessageFilter.Enum2 enum2_0);

	internal static void smethod_235(Class154 class154_0, string string_0, MainForm gform0_0)
	{
		if (!smethod_629(string_0, "msvc", StringComparison.OrdinalIgnoreCase))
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
		bool flag2 = smethod_586(string_0, "d.dll", StringComparison.OrdinalIgnoreCase);
		string string_ = ((!Class127.bool_0 || !smethod_19(class154_0)) ? Class127.string_1 : Class127.string_2);
		if (!smethod_426(string_0, "100"))
		{
			if (smethod_426(string_0, "110"))
			{
				string string_2 = "2012";
				#if MODDED
				smethod_201((string)null, string_, string_0, class154_0, text, gform0_0, (string)null, flag2, (string)null, flag, string_2);
				#else
				string string_3 = "https://cdn.rawgit.com/master131/ExtremeInjector/398da9b1/VC/Microsoft%20Visual%20C%2B%2B%202012%20x86%20(Debug).zip";
				string string_4 = "https://cdn.rawgit.com/master131/ExtremeInjector/398da9b1/VC/Microsoft%20Visual%20C%2B%2B%202012%20x64%20(Debug).zip";
				string string_5 = "http://www.microsoft.com/download/details.aspx?id=30679";
				smethod_201(string_5, string_, string_0, class154_0, text, gform0_0, string_3, flag2, string_4, flag, string_2);
				#endif
			}
			else if (smethod_426(string_0, "120"))
			{
				string string_2 = "2013";
				#if MODDED
				smethod_201((string)null, string_, string_0, class154_0, text, gform0_0, (string)null, flag2, (string)null, flag, string_2);
				#else
				string string_3 = "https://cdn.rawgit.com/master131/ExtremeInjector/398da9b1/VC/Microsoft%20Visual%20C%2B%2B%202013%20x86%20(Debug).zip";
				string string_4 = "https://cdn.rawgit.com/master131/ExtremeInjector/398da9b1/VC/Microsoft%20Visual%20C%2B%2B%202013%20x64%20(Debug).zip";
				string string_5 = "http://www.microsoft.com/download/details.aspx?id=40784";
				smethod_201(string_5, string_, string_0, class154_0, text, gform0_0, string_3, flag2, string_4, flag, string_2);
				#endif
			}
			else if (smethod_426(string_0, "140"))
			{
				string string_2 = "2015";
				#if MODDED
				smethod_201((string)null, string_, string_0, class154_0, text, gform0_0, (string)null, flag2, (string)null, flag2, string_2);
				#else
				string string_3 = "https://cdn.rawgit.com/master131/ExtremeInjector/398da9b1/VC/Microsoft%20Visual%20C%2B%2B%202015%20x86%20(Debug).zip";
				string string_4 = "https://cdn.rawgit.com/master131/ExtremeInjector/398da9b1/VC/Microsoft%20Visual%20C%2B%2B%202015%20x64%20(Debug).zip";
				string string_5 = "https://www.microsoft.com/download/details.aspx?id=53840";
				smethod_201(string_5, string_, string_0, class154_0, text, gform0_0, string_3, flag2, string_4, flag2, string_2);
				#endif
			}
		}
		else if (!flag2)
		{
			if (smethod_332(gform0_0, class154_0.method_2(), string_0, text, flag, "Microsoft Visual C++ 2010 Runtime"))
			{
				#if MODDED
				DependencyDownloaderForm form = new DependencyDownloaderForm();
				smethod_29(form, "Microsoft Visual C++ 2010 Runtime", (string)null, smethod_451("vcredist_", smethod_19(class154_0) ? "x86" : "x64", ".exe"));
				smethod_521((Form)form);
				#else
				if (!smethod_19(class154_0))
				{
					smethod_630("http://www.microsoft.com/download/details.aspx?id=13523");
				}
				else
				{
					smethod_630("http://www.microsoft.com/download/details.aspx?id=8328");
				}
				#endif
			}
		}
		else
		{
			#if MODDED
			smethod_398(class154_0.method_2(), gform0_0, string_, (string)null, string_0);
			#else
			string string_6 = (smethod_19(class154_0) ? "https://cdn.rawgit.com/master131/ExtremeInjector/398da9b1/VC/Microsoft%20Visual%20C%2B%2B%202010%20x86%20(Debug).zip" : "https://cdn.rawgit.com/master131/ExtremeInjector/398da9b1/VC/Microsoft%20Visual%20C%2B%2B%202010%20x64%20(Debug).zip");
			smethod_398(class154_0.method_2(), gform0_0, string_, string_6, string_0);
			#endif
		}
	}

	internal static void smethod_236(IntPtr intptr_0)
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

	internal static void smethod_237(Class89 class89_0, Class89.Class172 class172_0)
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
	internal static extern bool DragQueryPoint(IntPtr intptr_0, out FileDropMessageFilter.Struct4 struct4_0);

	[DllImport("kernel32.dll")]
	internal static extern ulong VerSetConditionMask(ulong ulong_0, uint uint_0, byte byte_0);

	internal static string smethod_238(MainForm.Class21 class21_0)
	{
		return class21_0.method_0().string_0;
	}

	internal static void smethod_239(TargetProcess gclass2_0)
	{
		SettingsForm gForm = new SettingsForm();
		gForm.method_1(gclass2_0);
		smethod_468((Control)gForm.button_6, gclass2_0 != null);
		smethod_521((Form)gForm);
	}

	internal static int smethod_240(Type type_0)
	{
		if (!smethod_631(type_0, smethod_449(typeof(Class96).TypeHandle)))
		{
			return smethod_227(type_0);
		}
		return smethod_116(type_0);
	}

	internal static bool smethod_241(ProcessModuleInfo gclass1_0)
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

	internal static void smethod_242(Class53 class53_0, Class58 class58_0)
	{
		smethod_347((Class56)class58_0, Enum7.const_247, class53_0);
	}

	internal static IntPtr smethod_243(ProcessModuleInfo gclass1_0, ushort ushort_0, bool bool_0 = false)
	{
		return gclass1_0.method_14(ushort_0, bool_0);
	}

	internal static void smethod_244(byte[] byte_0, Class179.Class183 class183_0)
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

	internal static IntPtr smethod_245(TargetProcess gclass2_0, Class124.Enum32 enum32_0, bool bool_0, int int_0)
	{
		if (gclass2_0.method_10() != IntPtr.Zero)
		{
			return gclass2_0.method_10();
		}
		return OpenProcess(enum32_0, bool_0, int_0);
	}

	internal static void smethod_246(int int_0, byte[] byte_0, int int_1, Class179.Class181 class181_0)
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

	internal static int smethod_247(Class53 class53_0)
	{
		return (int)(class53_0.struct18_0.struct16_0.intptr_1.ToInt64() - class53_0.struct18_0.struct16_0.intptr_0.ToInt64() + class53_0.struct18_0.intptr_3.ToInt64());
	}

	internal static IntPtr smethod_248(int int_0, Enum15 enum15_0)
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

	internal static void smethod_249(FileDropMessageFilter class10_0, Message message_0)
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
		DragQueryPoint(message_0.WParam, out FileDropMessageFilter.Struct4 struct4_);
		DragFinish(message_0.WParam);
		FileDropEventArgs eventArgs = new FileDropEventArgs();
		eventArgs.SetWindowHandle(message_0.HWnd);
		eventArgs.SetFiles(list);
		eventArgs.SetDropX(struct4_.int_0);
		eventArgs.SetDropY(struct4_.int_1);
		FileDropEventArgs e = eventArgs;
		if (class10_0.FileDropped != null)
		{
			class10_0.FileDropped(class10_0, e);
		}
	}

	internal static Class119 smethod_250(TargetProcess gclass2_0)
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

	internal static void smethod_251(Class58 class58_0, Enum12 enum12_0, Class53 class53_0, Enum7 enum7_0)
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

	internal static Class59 smethod_252(Class58 class58_0, long long_0 = 0L)
	{
		return smethod_160(1u, (IntPtr)long_0, class58_0);
	}

	internal static void smethod_253(SettingsForm gform2_0)
	{
		InjectorOptions class14_ = ApplicationSettings.class12_0.class14_0;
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

	internal static void smethod_254(Class89 class89_0)
	{
		class89_0.method_31(bool_7: false);
		class89_0.method_29(bool_7: false);
		class89_0.method_27(bool_7: false);
		class89_0.method_25(bool_7: false);
		class89_0.HideFromDebugger = false;
	}

	[DllImport("kernel32.dll")]
	internal static extern IntPtr OpenProcess(Class124.Enum32 enum32_0, [MarshalAs(UnmanagedType.Bool)] bool bool_0, int int_0);

	internal static bool smethod_255(TargetProcess gclass2_0)
	{
		if (Class127.bool_0 && gclass2_0.method_6())
		{
			gclass2_0.method_9(bool_6: true);
			return true;
		}
		if (!TargetProcess.bool_5)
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

	internal static void smethod_256(Class154 class154_0, MainForm gform0_0)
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

	internal static bool smethod_257(Class166 class166_0, long long_0)
	{
		if (!smethod_277(class166_0, long_0, 0))
		{
			return false;
		}
		smethod_440(smethod_463((BinaryReader)class166_0.class5_0), class166_0.long_0 + long_0);
		return true;
	}

	internal static void smethod_258(Class53 class53_0, Class63 class63_0, Class59 class59_0)
	{
		smethod_136(class53_0, Enum7.const_251, (Class56)class63_0, (Class56)class59_0);
	}

	internal static Stream smethod_259(Class154 class154_0, long long_0, int int_0)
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

	internal static int smethod_260(int int_0, Class179.Class182 class182_0, int int_1, byte[] byte_0)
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

	internal static void TrackMappedModule(ProcessModuleCollection modules, Class154 image, IntPtr baseAddress, bool moduleKindFlag)
	{
		ProcessModuleInfo module = new ProcessModuleInfo(modules.TargetProcess, null, baseAddress, moduleKindFlag, bool_3: true);
		string filePath = image.method_0();
		string moduleName = smethod_542(image.method_0());
		IntPtr entryPoint = baseAddress.smethod_9(image.method_6().method_3().imethod_11());
		uint imageSize = image.method_6().method_3().imethod_29();
		smethod_308(filePath, moduleName, entryPoint, module, imageSize);
		modules.TargetProcess.list_1.Add(module);
	}

	internal static void smethod_262(Encoding encoding_0, GClass4 gclass4_0, string string_0)
	{
		byte[] byte_ = smethod_510(encoding_0, string_0);
		byte[] byte_2 = smethod_510(encoding_0, smethod_270(smethod_476(string_0)));
		smethod_142(byte_2, byte_, gclass4_0);
	}

	internal static string smethod_263()
	{
		StringBuilder stringBuilder = smethod_540(255);
		if (GetWindowsDirectory(stringBuilder, smethod_541(stringBuilder)) != 0)
		{
			return smethod_538((object)stringBuilder);
		}
		return smethod_636("windir");
	}

	internal static void smethod_264(Class53 class53_0, long long_0)
	{
		smethod_303(8L, (object)long_0, class53_0);
	}

	internal static IntPtr smethod_265(Class117 class117_0)
	{
		return class117_0.method_17();
	}

	internal static bool smethod_266(ref Class161 class161_0, [Out] Class5 class5_0)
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

	internal static bool smethod_267()
	{
		return smethod_639(smethod_638(smethod_637()), WindowsBuiltInRole.Administrator);
	}

	internal static string smethod_268(GClass4 gclass4_0)
	{
		StringBuilder stringBuilder = smethod_528(".");
		for (int i = 0; i < smethod_453(gclass4_0.random_0, 4, 8); i++)
		{
			smethod_534(stringBuilder, smethod_641("abcdefghijklmnopqrstuvwxyz0123456789", smethod_443(gclass4_0.random_0, smethod_640("abcdefghijklmnopqrstuvwxyz0123456789"))));
		}
		return smethod_538((object)stringBuilder);
	}

	internal static Icon smethod_269(Class77 class77_0)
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

	internal static string smethod_270(int int_0)
	{
		StringBuilder stringBuilder = smethod_599();
		for (int i = 0; i < int_0; i++)
		{
			char c = smethod_641("abcdefghijklmnopqrstuvwxyz0123456789", smethod_443(Class127.random_0, smethod_640("abcdefghijklmnopqrstuvwxyz0123456789")));
			smethod_534(stringBuilder, (smethod_443(Class127.random_0, 2) == 1) ? c : char.ToUpper(c));
		}
		return smethod_538((object)stringBuilder);
	}

	internal static Class127.Delegate47 smethod_271(int int_0 = -1)
	{
		DynamicMethod dynamicMethod_ = smethod_642("Memcpy", smethod_449(typeof(void).TypeHandle), new Type[3]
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

	internal static uint smethod_272(Class112 class112_0)
	{
		return class112_0.method_21<uint>(1);
	}

	internal static bool smethod_273(Class59 class59_0, Class59 class59_1)
	{
		return !smethod_314(class59_0, class59_1);
	}

	internal static void smethod_274(Class56 class56_0, Class56.Struct7 struct7_0)
	{
		class56_0.method_1(Class56.smethod_0<Class56.Struct7, Class56.Struct6>(struct7_0));
	}

	[DllImport("kernel32.dll", SetLastError = true)]
	internal static extern IntPtr CreateToolhelp32Snapshot(Class124.Enum27 enum27_0, int int_0);

	internal static void smethod_275(Class56 class56_0, Class56.Struct8 struct8_0)
	{
		class56_0.method_1(Class56.smethod_0<Class56.Struct8, Class56.Struct6>(struct8_0));
	}

	internal static bool smethod_276(Class118 class118_0)
	{
		if (Class127.bool_0)
		{
			IntPtr intPtr = OpenProcess(Class124.Enum32.flag_4 | Class124.Enum32.flag_9, bool_0: false, class118_0.gclass2_0.method_0());
			if (!(intPtr == IntPtr.Zero))
			{
				if (NtQueryInformationProcess(intPtr, Class124.Enum26.ProcessBasicInformation, out Class124.Struct44 struct44_, smethod_449(typeof(Class124.Struct44).TypeHandle).smethod_7(), out int _) != 0)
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

	internal static bool smethod_277(Class166 class166_0, long long_0, int int_0)
	{
		if (long_0 >= 0L && long_0 + int_0 >= long_0)
		{
			return (uint)(long_0 + int_0) <= class166_0.uint_0;
		}
		return false;
	}

	internal static void UntrackMappedModule(IntPtr baseAddress, ProcessModuleCollection modules)
	{
		int moduleIndex = modules.TargetProcess.list_1.Count - 1;
		while (moduleIndex >= 0)
		{
			if (!(modules.TargetProcess.list_1[moduleIndex].method_0() == baseAddress))
			{
				moduleIndex--;
				continue;
			}
			modules.TargetProcess.list_1.RemoveAt(moduleIndex);
			break;
		}
	}

	internal static void smethod_279(GClass4 gclass4_0, GClass5 gclass5_0)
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
			int num4 = GClass4.smethod_0(num3, new GClass4.Delegate48<int>(gclass4_0.method_10));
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
			smethod_614((Array)array17, Class173.struct71_15);
			smethod_520(binaryWriter_17, array17);
			smethod_520(gclass4_0.binaryWriter_0, new byte[3] { 198, 0, 96 });
			smethod_444(gclass4_0.binaryWriter_0, GClass4.smethod_0<byte>(96, new GClass4.Delegate48<byte>(Class171.smethod_165)));
			BinaryWriter binaryWriter_18 = gclass4_0.binaryWriter_0;
			byte[] array18 = new byte[3];
			smethod_614((Array)array18, Class173.struct71_3);
			smethod_520(binaryWriter_18, array18);
			smethod_520(gclass4_0.binaryWriter_0, new byte[3] { 198, 0, 233 });
			break;
		}
		case 1:
		{
			BinaryWriter binaryWriter_13 = gclass4_0.binaryWriter_0;
			byte[] array13 = new byte[3];
			smethod_614((Array)array13, Class173.struct71_17);
			smethod_520(binaryWriter_13, array13);
			BinaryWriter binaryWriter_14 = gclass4_0.binaryWriter_0;
			byte[] array14 = new byte[3];
			smethod_614((Array)array14, Class173.struct71_1);
			smethod_520(binaryWriter_14, array14);
			smethod_444(gclass4_0.binaryWriter_0, GClass4.smethod_0<byte>(96, new GClass4.Delegate48<byte>(Class171.smethod_165)));
			BinaryWriter binaryWriter_15 = gclass4_0.binaryWriter_0;
			byte[] array15 = new byte[3];
			smethod_614((Array)array15, Class173.struct71_22);
			smethod_520(binaryWriter_15, array15);
			BinaryWriter binaryWriter_16 = gclass4_0.binaryWriter_0;
			byte[] array16 = new byte[3];
			smethod_614((Array)array16, Class173.struct71_18);
			smethod_520(binaryWriter_16, array16);
			break;
		}
		case 2:
		{
			BinaryWriter binaryWriter_9 = gclass4_0.binaryWriter_0;
			byte[] array9 = new byte[3];
			smethod_614((Array)array9, Class173.struct71_10);
			smethod_520(binaryWriter_9, array9);
			BinaryWriter binaryWriter_10 = gclass4_0.binaryWriter_0;
			byte[] array10 = new byte[3];
			smethod_614((Array)array10, Class173.struct71_5);
			smethod_520(binaryWriter_10, array10);
			smethod_444(gclass4_0.binaryWriter_0, GClass4.smethod_0<byte>(96, new GClass4.Delegate48<byte>(Class171.smethod_165)));
			BinaryWriter binaryWriter_11 = gclass4_0.binaryWriter_0;
			byte[] array11 = new byte[3];
			smethod_614((Array)array11, Class173.struct71_19);
			smethod_520(binaryWriter_11, array11);
			BinaryWriter binaryWriter_12 = gclass4_0.binaryWriter_0;
			byte[] array12 = new byte[3];
			smethod_614((Array)array12, Class173.struct71_7);
			smethod_520(binaryWriter_12, array12);
			break;
		}
		case 3:
		{
			BinaryWriter binaryWriter_5 = gclass4_0.binaryWriter_0;
			byte[] array5 = new byte[3];
			smethod_614((Array)array5, Class173.struct71_12);
			smethod_520(binaryWriter_5, array5);
			BinaryWriter binaryWriter_6 = gclass4_0.binaryWriter_0;
			byte[] array6 = new byte[3];
			smethod_614((Array)array6, Class173.struct71_21);
			smethod_520(binaryWriter_6, array6);
			smethod_444(gclass4_0.binaryWriter_0, GClass4.smethod_0<byte>(96, new GClass4.Delegate48<byte>(Class171.smethod_165)));
			BinaryWriter binaryWriter_7 = gclass4_0.binaryWriter_0;
			byte[] array7 = new byte[3];
			smethod_614((Array)array7, Class173.struct71_20);
			smethod_520(binaryWriter_7, array7);
			BinaryWriter binaryWriter_8 = gclass4_0.binaryWriter_0;
			byte[] array8 = new byte[3];
			smethod_614((Array)array8, Class173.struct71_14);
			smethod_520(binaryWriter_8, array8);
			break;
		}
		case 4:
		{
			BinaryWriter binaryWriter_ = gclass4_0.binaryWriter_0;
			byte[] array = new byte[3];
			smethod_614((Array)array, Class173.struct71_4);
			smethod_520(binaryWriter_, array);
			BinaryWriter binaryWriter_2 = gclass4_0.binaryWriter_0;
			byte[] array2 = new byte[3];
			smethod_614((Array)array2, Class173.struct71_16);
			smethod_520(binaryWriter_2, array2);
			smethod_444(gclass4_0.binaryWriter_0, GClass4.smethod_0<byte>(96, new GClass4.Delegate48<byte>(Class171.smethod_165)));
			BinaryWriter binaryWriter_3 = gclass4_0.binaryWriter_0;
			byte[] array3 = new byte[3];
			smethod_614((Array)array3, Class173.struct71_2);
			smethod_520(binaryWriter_3, array3);
			BinaryWriter binaryWriter_4 = gclass4_0.binaryWriter_0;
			byte[] array4 = new byte[3];
			smethod_614((Array)array4, Class173.struct71_11);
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
			smethod_614((Array)array23, Class173.struct71_0);
			smethod_520(binaryWriter_23, array23);
			smethod_444(gclass4_0.binaryWriter_0, (byte)195);
			break;
		}
		case 1:
		{
			BinaryWriter binaryWriter_22 = gclass4_0.binaryWriter_0;
			byte[] array22 = new byte[3];
			smethod_614((Array)array22, Class173.struct71_9);
			smethod_520(binaryWriter_22, array22);
			smethod_444(gclass4_0.binaryWriter_0, (byte)195);
			break;
		}
		case 2:
		{
			BinaryWriter binaryWriter_21 = gclass4_0.binaryWriter_0;
			byte[] array21 = new byte[3];
			smethod_614((Array)array21, Class173.struct71_13);
			smethod_520(binaryWriter_21, array21);
			smethod_444(gclass4_0.binaryWriter_0, (byte)195);
			break;
		}
		case 3:
		{
			BinaryWriter binaryWriter_20 = gclass4_0.binaryWriter_0;
			byte[] array20 = new byte[3];
			smethod_614((Array)array20, Class173.struct71_6);
			smethod_520(binaryWriter_20, array20);
			smethod_444(gclass4_0.binaryWriter_0, (byte)195);
			break;
		}
		case 4:
		{
			BinaryWriter binaryWriter_19 = gclass4_0.binaryWriter_0;
			byte[] array19 = new byte[3];
			smethod_614((Array)array19, Class173.struct71_8);
			smethod_520(binaryWriter_19, array19);
			smethod_444(gclass4_0.binaryWriter_0, (byte)195);
			break;
		}
		}
		smethod_440(gclass4_0.class154_0.method_28(), num + 1L);
		smethod_518(gclass4_0.binaryWriter_0, num10 - 23);
		gclass4_0.class154_0.method_6().method_3().imethod_12(gclass5_0.method_4());
	}

	internal static GClass3 smethod_280(TargetProcess gclass2_0)
	{
		return gclass2_0.gclass3_0 ?? (gclass2_0.gclass3_0 = new GClass3(gclass2_0));
	}

	[DllImport("user32.dll")]
	internal static extern IntPtr GetClassLongPtr(IntPtr intptr_0, int int_0);

	internal static void smethod_281(Class47 class47_0, IntPtr intptr_0)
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

	internal static bool smethod_282(Class77 class77_0)
	{
		return IsWindowVisible(class77_0.method_0());
	}

	internal static void smethod_283(Class53 class53_0)
	{
		class53_0.struct18_0.uint_2 |= 8u;
	}

	internal static void smethod_284(MainForm gform0_0)
	{
		Color color_ = ApplicationSettings.class12_0.class14_0.Color_2;
		smethod_647((Control)gform0_0.label_0, color_);
		smethod_647((Control)gform0_0.label_1, color_);
		smethod_647((Control)gform0_0.label_2, color_);
	}

	internal static Class59 smethod_285(Class58 class58_0, long long_0, Class47 class47_0)
	{
		if (class47_0.bool_0)
		{
			class47_0.class53_0.struct18_0.uint_2 |= 8u;
		}
		return smethod_252(class58_0, long_0);
	}

	internal static void smethod_286(string string_0)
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

	internal static byte[] LoadAsmJitX86()
	{
		return (byte[])smethod_548(GetEmbeddedResourceManager(), "AsmJitx86", EmbeddedResources.Culture);
	}

	[DllImport("shell32.dll")]
	internal static extern IntPtr SHGetFileInfo(string string_0, uint uint_0, ref Class122.Struct35 struct35_0, uint uint_1, Class122.Enum19 enum19_0);

	internal static Class149 smethod_288(Class5 class5_0, Class154 class154_0)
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
	internal static extern bool GetExitCodeThread(IntPtr intptr_0, out uint uint_0);

	[DllImport("kernel32.dll")]
	internal static extern IntPtr OpenThread(Class124.Enum31 enum31_0, bool bool_0, int int_0);

	[DllImport("ntdll.dll", SetLastError = true)]
	internal static extern uint NtQueryInformationThread(IntPtr intptr_0, Class124.ThreadInformationClass threadInformationClass, out Class124.Struct48 struct48_0, int int_0, out int int_1);

#if MODDED
	[DllImport("ntdll.dll", SetLastError = true)]
	internal static extern uint NtQueueApcThread(IntPtr threadHandle, IntPtr apcRoutine, IntPtr arg1, IntPtr arg2, IntPtr arg3);

	[DllImport("ntdll.dll", SetLastError = true)]
	internal static extern uint NtTestAlert(IntPtr threadHandle);

	internal static int PickApcCandidateThread(TargetProcess target)
	{
		List<ProcessThreadInfo> threads = EnumerateProcessThreads(target);
		int fallback = 0;
		foreach (ProcessThreadInfo t in threads)
		{
			if (fallback == 0)
			{
				fallback = t.GetThreadId();
			}
			NativeThreadInfo native = t.GetNativeThreadInfo();
			if (native == null)
			{
				continue;
			}
			uint state = native.ThreadRecord.ThreadState;
			uint reason = (uint)native.ThreadRecord.WaitReason;
			// ThreadState.Waiting == 5, DelayExecution == 1, UserRequest == 8
			// (see KTHREAD_STATE / _KWAIT_REASON).
			if (state == 5u && (reason == 1u || reason == 8u))
			{
				return t.GetThreadId();
			}
		}
		return fallback;
	}
#endif

	internal static void smethod_289(SettingsForm gform2_0)
	{
		ComponentResourceManager componentResourceManager = smethod_564(smethod_449(typeof(SettingsForm).TypeHandle));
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
		gform2_0.groupBox_0.Name = "injectionMethodGroupBox";
		gform2_0.groupBox_0.Size = new Size(180, 84);
		gform2_0.groupBox_0.TabIndex = 0;
		gform2_0.groupBox_0.TabStop = false;
		gform2_0.groupBox_0.Text = "Injection Method:";
		gform2_0.button_0.Location = new Point(9, 48);
		gform2_0.button_0.Name = "advancedInjectOptions";
		gform2_0.button_0.Size = new Size(162, 23);
		gform2_0.button_0.TabIndex = 1;
		gform2_0.button_0.Text = "Advanced";
		gform2_0.button_0.UseVisualStyleBackColor = true;
		gform2_0.button_0.Click += new EventHandler(gform2_0.method_4);
		gform2_0.comboBox_0.DropDownStyle = ComboBoxStyle.DropDownList;
		gform2_0.comboBox_0.FormattingEnabled = true;
		gform2_0.comboBox_0.Items.AddRange(new object[]
		{
			"Standard Injection",
			"Thread Hijacking",
			"LdrLoadDll Stub",
			"LdrpLoadDll Stub",
			"Manual Map",
#if MODDED
			"APC Injection"
#endif
		});
		gform2_0.comboBox_0.Location = new Point(9, 21);
		gform2_0.comboBox_0.Name = "injectionMethodComboBox";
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
		gform2_0.groupBox_1.Name = "injectionOptionsGroupBox";
		gform2_0.groupBox_1.Size = new Size(180, 149);
		gform2_0.groupBox_1.TabIndex = 1;
		gform2_0.groupBox_1.TabStop = false;
		gform2_0.groupBox_1.Text = "Injection Options:";
		gform2_0.numericUpDown_0.Increment = new decimal(new int[4] { 100, 0, 0, 0 });
		gform2_0.numericUpDown_0.Location = new Point(98, 115);
		gform2_0.numericUpDown_0.Maximum = new decimal(new int[4] { 30000, 0, 0, 0 });
		gform2_0.numericUpDown_0.Name = "delayBetweenNumericUpDown";
		gform2_0.numericUpDown_0.Size = new Size(73, 22);
		gform2_0.numericUpDown_0.TabIndex = 6;
		gform2_0.label_0.AutoSize = true;
		gform2_0.label_0.Location = new Point(6, 117);
		gform2_0.label_0.Name = "delayBetweenLabel";
		gform2_0.label_0.Size = new Size(86, 13);
		gform2_0.label_0.TabIndex = 5;
		gform2_0.label_0.Text = "Delay between:";
		gform2_0.numericUpDown_1.Increment = new decimal(new int[4] { 100, 0, 0, 0 });
		gform2_0.numericUpDown_1.Location = new Point(98, 90);
		gform2_0.numericUpDown_1.Maximum = new decimal(new int[4] { 30000, 0, 0, 0 });
		gform2_0.numericUpDown_1.Name = "injectDelayNumericUpDown";
		gform2_0.numericUpDown_1.Size = new Size(73, 22);
		gform2_0.numericUpDown_1.TabIndex = 4;
		gform2_0.label_1.AutoSize = true;
		gform2_0.label_1.Location = new Point(6, 92);
		gform2_0.label_1.Name = "injectDelayLabel";
		gform2_0.label_1.Size = new Size(68, 13);
		gform2_0.label_1.TabIndex = 3;
		gform2_0.label_1.Text = "Inject delay:";
		gform2_0.checkBox_0.AutoSize = true;
		gform2_0.checkBox_0.Location = new Point(9, 67);
		gform2_0.checkBox_0.Name = "stealthInjectCheckBox";
		gform2_0.checkBox_0.Size = new Size(93, 17);
		gform2_0.checkBox_0.TabIndex = 2;
		gform2_0.checkBox_0.Text = "Stealth Inject";
		gform2_0.checkBox_0.UseVisualStyleBackColor = true;
		gform2_0.checkBox_1.AutoSize = true;
		gform2_0.checkBox_1.Location = new Point(9, 44);
		gform2_0.checkBox_1.Name = "closeOnInjectCheckBox";
		gform2_0.checkBox_1.Size = new Size(102, 17);
		gform2_0.checkBox_1.TabIndex = 1;
		gform2_0.checkBox_1.Text = "Close on inject";
		gform2_0.checkBox_1.UseVisualStyleBackColor = true;
		gform2_0.checkBox_2.AutoSize = true;
		gform2_0.checkBox_2.Location = new Point(9, 21);
		gform2_0.checkBox_2.Name = "autoInjectCheckBox";
		gform2_0.checkBox_2.Size = new Size(82, 17);
		gform2_0.checkBox_2.TabIndex = 0;
		gform2_0.checkBox_2.Text = "Auto Inject";
		gform2_0.checkBox_2.UseVisualStyleBackColor = true;
		gform2_0.checkBox_2.CheckedChanged += new EventHandler(gform2_0.method_2);
		gform2_0.groupBox_2.Controls.Add(gform2_0.button_1);
		gform2_0.groupBox_2.Controls.Add(gform2_0.comboBox_1);
		gform2_0.groupBox_2.Location = new Point(203, 12);
		gform2_0.groupBox_2.Name = "scrambleGroupBox";
		gform2_0.groupBox_2.Size = new Size(180, 84);
		gform2_0.groupBox_2.TabIndex = 2;
		gform2_0.groupBox_2.TabStop = false;
		gform2_0.groupBox_2.Text = "Scrambling Options:";
		gform2_0.button_1.Location = new Point(9, 48);
		gform2_0.button_1.Name = "advancedScramblingOptions";
		gform2_0.button_1.Size = new Size(162, 23);
		gform2_0.button_1.TabIndex = 3;
		gform2_0.button_1.Text = "Advanced";
		gform2_0.button_1.UseVisualStyleBackColor = true;
		gform2_0.button_1.Click += new EventHandler(gform2_0.method_3);
		gform2_0.comboBox_1.DropDownStyle = ComboBoxStyle.DropDownList;
		gform2_0.comboBox_1.FormattingEnabled = true;
		gform2_0.comboBox_1.Items.AddRange(new object[5]
		{
			"None",
			"Basic",
			"Standard",
			"Extreme",
			"Custom"
		});
		gform2_0.comboBox_1.Location = new Point(9, 21);
		gform2_0.comboBox_1.Name = "scramblePresetCheckBox";
		gform2_0.comboBox_1.Size = new Size(162, 21);
		gform2_0.comboBox_1.TabIndex = 3;
		gform2_0.comboBox_1.SelectedIndexChanged += new EventHandler(gform2_0.method_6);
		gform2_0.groupBox_3.Controls.Add(gform2_0.checkBox_3);
		gform2_0.groupBox_3.Controls.Add(gform2_0.checkBox_4);
		gform2_0.groupBox_3.Location = new Point(12, 257);
		gform2_0.groupBox_3.Name = "postInjectGroupBox";
		gform2_0.groupBox_3.Size = new Size(180, 48);
		gform2_0.groupBox_3.TabIndex = 3;
		gform2_0.groupBox_3.TabStop = false;
		gform2_0.groupBox_3.Text = "Post-Inject Options:";
		gform2_0.checkBox_3.AutoSize = true;
		gform2_0.checkBox_3.Location = new Point(83, 21);
		gform2_0.checkBox_3.Name = "hideModuleCheckBox";
		gform2_0.checkBox_3.Size = new Size(93, 17);
		gform2_0.checkBox_3.TabIndex = 1;
		gform2_0.checkBox_3.Text = "Hide Module";
		gform2_0.checkBox_3.UseVisualStyleBackColor = true;
		gform2_0.checkBox_4.AutoSize = true;
		gform2_0.checkBox_4.Location = new Point(9, 21);
		gform2_0.checkBox_4.Name = "erasePECheckBox";
		gform2_0.checkBox_4.Size = new Size(68, 17);
		gform2_0.checkBox_4.TabIndex = 0;
		gform2_0.checkBox_4.Text = "Erase PE";
		gform2_0.checkBox_4.UseVisualStyleBackColor = true;
		gform2_0.groupBox_4.Controls.Add(gform2_0.label_2);
		gform2_0.groupBox_4.Controls.Add(gform2_0.panel_0);
		gform2_0.groupBox_4.Controls.Add(gform2_0.panel_1);
		gform2_0.groupBox_4.Controls.Add(gform2_0.label_3);
		gform2_0.groupBox_4.Controls.Add(gform2_0.label_4);
		gform2_0.groupBox_4.Controls.Add(gform2_0.panel_2);
		gform2_0.groupBox_4.Location = new Point(202, 102);
		gform2_0.groupBox_4.Name = "themeOptionsGroupBox";
		gform2_0.groupBox_4.Size = new Size(181, 102);
		gform2_0.groupBox_4.TabIndex = 4;
		gform2_0.groupBox_4.TabStop = false;
		gform2_0.groupBox_4.Text = "Theme Options:";
		gform2_0.label_2.AutoSize = true;
		gform2_0.label_2.Location = new Point(7, 71);
		gform2_0.label_2.Name = "backgroundColor2Label";
		gform2_0.label_2.Size = new Size(120, 13);
		gform2_0.label_2.TabIndex = 5;
		gform2_0.label_2.Text = "Background Color #2:";
		gform2_0.panel_0.BorderStyle = BorderStyle.FixedSingle;
		gform2_0.panel_0.Cursor = Cursors.Hand;
		gform2_0.panel_0.Location = new Point(152, 67);
		gform2_0.panel_0.Name = "backgroundColor2Box";
		gform2_0.panel_0.Size = new Size(20, 20);
		gform2_0.panel_0.TabIndex = 4;
		gform2_0.panel_0.Click += new EventHandler(gform2_0.method_15);
		gform2_0.panel_1.BorderStyle = BorderStyle.FixedSingle;
		gform2_0.panel_1.Cursor = Cursors.Hand;
		gform2_0.panel_1.Location = new Point(152, 44);
		gform2_0.panel_1.Name = "backgroundColor1Box";
		gform2_0.panel_1.Size = new Size(20, 20);
		gform2_0.panel_1.TabIndex = 3;
		gform2_0.panel_1.Click += new EventHandler(gform2_0.method_14);
		gform2_0.label_3.AutoSize = true;
		gform2_0.label_3.Location = new Point(7, 48);
		gform2_0.label_3.Name = "backgroundColor1Label";
		gform2_0.label_3.Size = new Size(120, 13);
		gform2_0.label_3.TabIndex = 2;
		gform2_0.label_3.Text = "Background Color #1:";
		gform2_0.label_4.AutoSize = true;
		gform2_0.label_4.Location = new Point(7, 25);
		gform2_0.label_4.Name = "textColorLabel";
		gform2_0.label_4.Size = new Size(61, 13);
		gform2_0.label_4.TabIndex = 1;
		gform2_0.label_4.Text = "Text Color:";
		gform2_0.panel_2.BorderStyle = BorderStyle.FixedSingle;
		gform2_0.panel_2.Cursor = Cursors.Hand;
		gform2_0.panel_2.Location = new Point(152, 21);
		gform2_0.panel_2.Name = "textColorBox";
		gform2_0.panel_2.Size = new Size(20, 20);
		gform2_0.panel_2.TabIndex = 0;
		gform2_0.panel_2.Click += new EventHandler(gform2_0.method_13);
		gform2_0.button_2.Location = new Point(12, 315);
		gform2_0.button_2.Name = "resetButton";
		gform2_0.button_2.Size = new Size(110, 23);
		gform2_0.button_2.TabIndex = 5;
		gform2_0.button_2.Text = "Reset";
		gform2_0.button_2.UseVisualStyleBackColor = true;
		gform2_0.button_2.Click += new EventHandler(gform2_0.method_7);
		gform2_0.button_3.Location = new Point(273, 315);
		gform2_0.button_3.Name = "okButton";
		gform2_0.button_3.Size = new Size(110, 23);
		gform2_0.button_3.TabIndex = 7;
		gform2_0.button_3.Text = "OK";
		gform2_0.button_3.UseVisualStyleBackColor = true;
		gform2_0.button_3.Click += new EventHandler(gform2_0.method_8);
		gform2_0.groupBox_5.Controls.Add(gform2_0.button_4);
		gform2_0.groupBox_5.Controls.Add(gform2_0.button_5);
		gform2_0.groupBox_5.Controls.Add(gform2_0.button_6);
		gform2_0.groupBox_5.Location = new Point(203, 210);
		gform2_0.groupBox_5.Name = "toolsGroupBox";
		gform2_0.groupBox_5.Size = new Size(180, 95);
		gform2_0.groupBox_5.TabIndex = 8;
		gform2_0.groupBox_5.TabStop = false;
		gform2_0.groupBox_5.Text = "Tools:";
		gform2_0.button_4.Location = new Point(9, 65);
		gform2_0.button_4.Name = "startInSecureModeButton";
		gform2_0.button_4.Size = new Size(162, 23);
		gform2_0.button_4.TabIndex = 2;
		gform2_0.button_4.Text = "Start in Secure Mode";
		gform2_0.button_4.UseVisualStyleBackColor = true;
		gform2_0.button_4.Click += new EventHandler(gform2_0.method_12);
		gform2_0.button_5.Location = new Point(9, 41);
		gform2_0.button_5.Name = "scrambleDLLButton";
		gform2_0.button_5.Size = new Size(162, 23);
		gform2_0.button_5.TabIndex = 1;
		gform2_0.button_5.Text = "Scramble DLL";
		gform2_0.button_5.UseVisualStyleBackColor = true;
		gform2_0.button_5.Click += new EventHandler(gform2_0.method_11);
		gform2_0.button_6.Location = new Point(9, 17);
		gform2_0.button_6.Name = "viewProcessInformationButton";
		gform2_0.button_6.Size = new Size(162, 23);
		gform2_0.button_6.TabIndex = 0;
		gform2_0.button_6.Text = "View Process Information";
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
		gform2_0.Font = new Font("Segoe UI", 8.25f);
		gform2_0.FormBorderStyle = FormBorderStyle.FixedToolWindow;
		gform2_0.Icon = (Icon)componentResourceManager.GetObject("$this.Icon");
		gform2_0.MaximizeBox = false;
		gform2_0.MinimizeBox = false;
		gform2_0.Name = "SettingsForm";
		gform2_0.Text = "Settings";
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

	internal static bool smethod_290(int int_0, ushort ushort_0, int int_1, int int_2 = -1)
	{
		Class124.Struct37 @struct;
		if (GetProcAddress(GetModuleHandle("ntdll.dll"), "RtlGetVersion") != IntPtr.Zero)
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

	internal static void smethod_291(MainForm.Class21 class21_0, string string_0)
	{
		class21_0.method_0().string_0 = string_0;
	}

	internal static void smethod_292(Class53 class53_0)
	{
		if (!class53_0.method_0() && !Class49.bool_0)
		{
			throw smethod_479("This instruction is only available in x64 mode.");
		}
		smethod_31(class53_0, Enum7.const_423);
	}

	internal static void smethod_293(Class53 class53_0, Class57 class57_0)
	{
		smethod_347((Class56)class57_0, Enum7.const_463, class53_0);
	}

	internal static void smethod_294(string string_0, Class154 class154_0)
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

	internal static bool SuspendProcessThread(ProcessThreadInfo threadInfo)
	{
		IntPtr threadHandle = OpenThread(Class124.Enum31.flag_1, bool_0: false, threadInfo.GetThreadId());
		if (threadHandle == IntPtr.Zero)
		{
			return false;
		}
		int previousSuspendCount = SuspendThread(threadHandle);
		CloseHandle(threadHandle);
		return previousSuspendCount != -1;
	}

	internal static Class57 smethod_296(UIntPtr uintptr_0)
	{
		return new Class57((IntPtr)(long)(ulong)uintptr_0, bool_0: true);
	}

	internal static bool smethod_297(TargetProcess gclass2_0)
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
	internal static extern bool ChangeWindowMessageFilterEx(IntPtr intptr_0, uint uint_0, FileDropMessageFilter.Enum1 enum1_0, ref FileDropMessageFilter.Struct5 struct5_0);

	internal static Class141 smethod_298(Class154 class154_0, Class5 class5_0)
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

	internal static void smethod_299(GClass4 gclass4_0, GClass5 gclass5_0)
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

	internal static bool smethod_300(Class179.Class184 class184_0, Class179.Class181 class181_0)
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

	internal static void smethod_301(Class53 class53_0, Class63 class63_0, Class57 class57_0)
	{
		smethod_136(class53_0, Enum7.const_266, (Class56)class63_0, (Class56)class57_0);
	}

	internal static void smethod_302(AboutForm form1_0)
	{
		ComponentResourceManager componentResourceManager = smethod_564(smethod_449(typeof(AboutForm).TypeHandle));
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
		form1_0.panel_0.Name = "whiteBackPanel";
		form1_0.panel_0.Size = new Size(346, 89);
		form1_0.panel_0.TabIndex = 0;
		form1_0.pictureBox_0.BackgroundImage = (Image)componentResourceManager.GetObject("logoPictureBox.BackgroundImage");
		form1_0.pictureBox_0.Location = new Point(15, 16);
		form1_0.pictureBox_0.Name = "logoPictureBox";
		form1_0.pictureBox_0.Size = new Size(48, 48);
		form1_0.pictureBox_0.TabIndex = 2;
		form1_0.pictureBox_0.TabStop = false;
		form1_0.label_0.AutoSize = true;
		form1_0.label_0.Font = new Font("Segoe UI", 11.25f);
		form1_0.label_0.Location = new Point(80, 45);
		form1_0.label_0.Name = "versionLabel";
		form1_0.label_0.Size = new Size(0, 20);
		form1_0.label_0.TabIndex = 1;
		form1_0.label_1.AutoSize = true;
		form1_0.label_1.Font = new Font("Segoe UI Semibold", 15.75f, FontStyle.Bold);
		form1_0.label_1.Location = new Point(79, 12);
		form1_0.label_1.Name = "extremeInjectorLabel";
		form1_0.label_1.Size = new Size(171, 30);
		form1_0.label_1.TabIndex = 0;
		form1_0.label_1.Text = "Extreme Injector";
		form1_0.label_2.Font = new Font("Segoe UI", 9f, FontStyle.Italic, GraphicsUnit.Point, 0);
		form1_0.label_2.Location = new Point(24, 96);
		form1_0.label_2.Name = "descriptionLabel";
		form1_0.label_2.Size = new Size(294, 24);
		form1_0.label_2.TabIndex = 1;
		form1_0.label_2.Text = "A powerful and advanced injector in a simple GUI!";
		form1_0.label_2.TextAlign = ContentAlignment.TopCenter;
		form1_0.label_3.Font = new Font("Segoe UI", 8.75f);
		form1_0.label_3.Location = new Point(44, 120);
		form1_0.label_3.Name = "thanksLabel";
		form1_0.label_3.Size = new Size(254, 18);
		form1_0.label_3.TabIndex = 2;
		form1_0.label_3.Text = "Special thanks to Darawk and DarthTon.";
		form1_0.label_3.TextAlign = ContentAlignment.TopCenter;
		form1_0.linkLabel_0.Location = new Point(19, 140);
		form1_0.linkLabel_0.Name = "githubLabel";
		form1_0.linkLabel_0.Size = new Size(305, 21);
		form1_0.linkLabel_0.TabIndex = 4;
		form1_0.linkLabel_0.TabStop = true;
		#if MODDED
		form1_0.linkLabel_0.Text = "Offline build - network links disabled";
		form1_0.linkLabel_0.TabStop = false;
		#else
		form1_0.linkLabel_0.Text = "Report Issues && Donate";
		#endif
		form1_0.linkLabel_0.TextAlign = ContentAlignment.MiddleCenter;
		#if !MODDED
		form1_0.linkLabel_0.LinkClicked += new LinkLabelLinkClickedEventHandler(form1_0.method_0);
		#endif
		form1_0.label_4.Font = new Font("Segoe UI", 8.75f);
		form1_0.label_4.Location = new Point(0, 167);
		form1_0.label_4.Name = "copyrightLabel";
		form1_0.label_4.Size = new Size(342, 18);
		form1_0.label_4.TabIndex = 5;
		form1_0.label_4.Text = "Copyright \u00A9 2011-2017 master131 | RE by HUTAOSHUSBAND";
		form1_0.label_4.TextAlign = ContentAlignment.TopCenter;
		form1_0.AutoScaleDimensions = new SizeF(96f, 96f);
		form1_0.AutoScaleMode = AutoScaleMode.Dpi;
		form1_0.ClientSize = new Size(342, 192);
		form1_0.Controls.Add(form1_0.label_4);
		form1_0.Controls.Add(form1_0.linkLabel_0);
		form1_0.Controls.Add(form1_0.label_3);
		form1_0.Controls.Add(form1_0.label_2);
		form1_0.Controls.Add(form1_0.panel_0);
		form1_0.Font = new Font("Segoe UI", 8.25f);
		form1_0.FormBorderStyle = FormBorderStyle.FixedDialog;
		form1_0.MaximizeBox = false;
		form1_0.MinimizeBox = false;
		form1_0.Name = "AboutForm";
		form1_0.StartPosition = FormStartPosition.CenterParent;
		form1_0.Text = "About Extreme Injector";
		form1_0.panel_0.ResumeLayout(performLayout: false);
		form1_0.panel_0.PerformLayout();
		((ISupportInitialize)form1_0.pictureBox_0).EndInit();
		form1_0.ResumeLayout(performLayout: false);
	}

	internal static void smethod_303(long long_0, object object_0, Class53 class53_0)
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
	internal static extern uint GetWindowsDirectory(StringBuilder stringBuilder_0, int int_0);

	internal static byte[] LoadAsmJitX64()
	{
		return (byte[])smethod_548(GetEmbeddedResourceManager(), "AsmJitx64", EmbeddedResources.Culture);
	}

	internal static void smethod_305(Class63 class63_0, Class63 class63_1, Class53 class53_0)
	{
		smethod_136(class53_0, Enum7.const_565, (Class56)class63_0, (Class56)class63_1);
	}

	[DllImport("kernel32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	internal static extern bool GetProcessDEPPolicy(IntPtr intptr_0, out uint uint_0, out bool bool_0);

	internal static void smethod_306()
	{
		Class49.class63_0 = Class51.smethod_1<Class63>("?no_reg@AsmJit@@3UGPReg@1@B");
		Class49.class63_1 = Class51.smethod_1<Class63>("?al@AsmJit@@3UGPReg@1@B");
		Class49.class63_2 = Class51.smethod_1<Class63>("?cl@AsmJit@@3UGPReg@1@B");
		Class49.class63_3 = Class51.smethod_1<Class63>("?dl@AsmJit@@3UGPReg@1@B");
		Class49.class63_4 = Class51.smethod_1<Class63>("?bl@AsmJit@@3UGPReg@1@B");
		if (Class49.bool_0)
		{
			Class49.class63_5 = Class51.smethod_1<Class63>("?spl@AsmJit@@3UGPReg@1@B");
			Class49.class63_6 = Class51.smethod_1<Class63>("?bpl@AsmJit@@3UGPReg@1@B");
			Class49.class63_7 = Class51.smethod_1<Class63>("?sil@AsmJit@@3UGPReg@1@B");
			Class49.class63_8 = Class51.smethod_1<Class63>("?dil@AsmJit@@3UGPReg@1@B");
			Class49.class63_9 = Class51.smethod_1<Class63>("?r8b@AsmJit@@3UGPReg@1@B");
			Class49.class63_10 = Class51.smethod_1<Class63>("?r9b@AsmJit@@3UGPReg@1@B");
			Class49.class63_11 = Class51.smethod_1<Class63>("?r10b@AsmJit@@3UGPReg@1@B");
			Class49.class63_12 = Class51.smethod_1<Class63>("?r11b@AsmJit@@3UGPReg@1@B");
			Class49.class63_13 = Class51.smethod_1<Class63>("?r12b@AsmJit@@3UGPReg@1@B");
			Class49.class63_14 = Class51.smethod_1<Class63>("?r13b@AsmJit@@3UGPReg@1@B");
			Class49.class63_15 = Class51.smethod_1<Class63>("?r14b@AsmJit@@3UGPReg@1@B");
			Class49.class63_16 = Class51.smethod_1<Class63>("?r15b@AsmJit@@3UGPReg@1@B");
		}
		Class49.class63_17 = Class51.smethod_1<Class63>("?ah@AsmJit@@3UGPReg@1@B");
		Class49.class63_18 = Class51.smethod_1<Class63>("?ch@AsmJit@@3UGPReg@1@B");
		Class49.class63_19 = Class51.smethod_1<Class63>("?dh@AsmJit@@3UGPReg@1@B");
		Class49.class63_20 = Class51.smethod_1<Class63>("?bh@AsmJit@@3UGPReg@1@B");
		Class49.class63_21 = Class51.smethod_1<Class63>("?ax@AsmJit@@3UGPReg@1@B");
		Class49.class63_22 = Class51.smethod_1<Class63>("?cx@AsmJit@@3UGPReg@1@B");
		Class49.class63_23 = Class51.smethod_1<Class63>("?dx@AsmJit@@3UGPReg@1@B");
		Class49.class63_24 = Class51.smethod_1<Class63>("?bx@AsmJit@@3UGPReg@1@B");
		Class49.class63_25 = Class51.smethod_1<Class63>("?sp@AsmJit@@3UGPReg@1@B");
		Class49.class63_26 = Class51.smethod_1<Class63>("?bp@AsmJit@@3UGPReg@1@B");
		Class49.class63_27 = Class51.smethod_1<Class63>("?si@AsmJit@@3UGPReg@1@B");
		Class49.class63_28 = Class51.smethod_1<Class63>("?di@AsmJit@@3UGPReg@1@B");
		if (Class49.bool_0)
		{
			Class49.class63_29 = Class51.smethod_1<Class63>("?r8w@AsmJit@@3UGPReg@1@B");
			Class49.class63_30 = Class51.smethod_1<Class63>("?r9w@AsmJit@@3UGPReg@1@B");
			Class49.class63_31 = Class51.smethod_1<Class63>("?r10w@AsmJit@@3UGPReg@1@B");
			Class49.class63_32 = Class51.smethod_1<Class63>("?r11w@AsmJit@@3UGPReg@1@B");
			Class49.class63_33 = Class51.smethod_1<Class63>("?r12w@AsmJit@@3UGPReg@1@B");
			Class49.class63_34 = Class51.smethod_1<Class63>("?r13w@AsmJit@@3UGPReg@1@B");
			Class49.class63_35 = Class51.smethod_1<Class63>("?r14w@AsmJit@@3UGPReg@1@B");
			Class49.class63_36 = Class51.smethod_1<Class63>("?r15w@AsmJit@@3UGPReg@1@B");
		}
		Class49.class63_37 = Class51.smethod_1<Class63>("?eax@AsmJit@@3UGPReg@1@B");
		Class49.class63_38 = Class51.smethod_1<Class63>("?ecx@AsmJit@@3UGPReg@1@B");
		Class49.class63_39 = Class51.smethod_1<Class63>("?edx@AsmJit@@3UGPReg@1@B");
		Class49.class63_40 = Class51.smethod_1<Class63>("?ebx@AsmJit@@3UGPReg@1@B");
		Class49.class63_41 = Class51.smethod_1<Class63>("?esp@AsmJit@@3UGPReg@1@B");
		Class49.class63_42 = Class51.smethod_1<Class63>("?ebp@AsmJit@@3UGPReg@1@B");
		Class49.class63_43 = Class51.smethod_1<Class63>("?esi@AsmJit@@3UGPReg@1@B");
		Class49.class63_44 = Class51.smethod_1<Class63>("?edi@AsmJit@@3UGPReg@1@B");
		if (Class49.bool_0)
		{
			Class49.class63_45 = Class51.smethod_1<Class63>("?r8d@AsmJit@@3UGPReg@1@B");
			Class49.class63_46 = Class51.smethod_1<Class63>("?r9d@AsmJit@@3UGPReg@1@B");
			Class49.class63_47 = Class51.smethod_1<Class63>("?r10d@AsmJit@@3UGPReg@1@B");
			Class49.class63_48 = Class51.smethod_1<Class63>("?r11d@AsmJit@@3UGPReg@1@B");
			Class49.class63_49 = Class51.smethod_1<Class63>("?r12d@AsmJit@@3UGPReg@1@B");
			Class49.class63_50 = Class51.smethod_1<Class63>("?r13d@AsmJit@@3UGPReg@1@B");
			Class49.class63_51 = Class51.smethod_1<Class63>("?r14d@AsmJit@@3UGPReg@1@B");
			Class49.class63_52 = Class51.smethod_1<Class63>("?r15d@AsmJit@@3UGPReg@1@B");
		}
		if (Class49.bool_0)
		{
			Class49.class63_53 = Class51.smethod_1<Class63>("?rax@AsmJit@@3UGPReg@1@B");
			Class49.class63_54 = Class51.smethod_1<Class63>("?rcx@AsmJit@@3UGPReg@1@B");
			Class49.class63_55 = Class51.smethod_1<Class63>("?rdx@AsmJit@@3UGPReg@1@B");
			Class49.class63_56 = Class51.smethod_1<Class63>("?rbx@AsmJit@@3UGPReg@1@B");
			Class49.class63_57 = Class51.smethod_1<Class63>("?rsp@AsmJit@@3UGPReg@1@B");
			Class49.class63_58 = Class51.smethod_1<Class63>("?rbp@AsmJit@@3UGPReg@1@B");
			Class49.class63_59 = Class51.smethod_1<Class63>("?rsi@AsmJit@@3UGPReg@1@B");
			Class49.class63_60 = Class51.smethod_1<Class63>("?rdi@AsmJit@@3UGPReg@1@B");
			Class49.class63_61 = Class51.smethod_1<Class63>("?r8@AsmJit@@3UGPReg@1@B");
			Class49.class63_62 = Class51.smethod_1<Class63>("?r9@AsmJit@@3UGPReg@1@B");
			Class49.class63_63 = Class51.smethod_1<Class63>("?r10@AsmJit@@3UGPReg@1@B");
			Class49.class63_64 = Class51.smethod_1<Class63>("?r11@AsmJit@@3UGPReg@1@B");
			Class49.class63_65 = Class51.smethod_1<Class63>("?r12@AsmJit@@3UGPReg@1@B");
			Class49.class63_66 = Class51.smethod_1<Class63>("?r13@AsmJit@@3UGPReg@1@B");
			Class49.class63_67 = Class51.smethod_1<Class63>("?r14@AsmJit@@3UGPReg@1@B");
			Class49.class63_68 = Class51.smethod_1<Class63>("?r15@AsmJit@@3UGPReg@1@B");
		}
		Class49.class63_69 = Class51.smethod_1<Class63>("?nax@AsmJit@@3UGPReg@1@B");
		Class49.class63_70 = Class51.smethod_1<Class63>("?ncx@AsmJit@@3UGPReg@1@B");
		Class49.class63_71 = Class51.smethod_1<Class63>("?ndx@AsmJit@@3UGPReg@1@B");
		Class49.class63_72 = Class51.smethod_1<Class63>("?nbx@AsmJit@@3UGPReg@1@B");
		Class49.class63_73 = Class51.smethod_1<Class63>("?nsp@AsmJit@@3UGPReg@1@B");
		Class49.class63_74 = Class51.smethod_1<Class63>("?nbp@AsmJit@@3UGPReg@1@B");
		Class49.class63_75 = Class51.smethod_1<Class63>("?nsi@AsmJit@@3UGPReg@1@B");
		Class49.class63_76 = Class51.smethod_1<Class63>("?ndi@AsmJit@@3UGPReg@1@B");
		Class49.class64_0 = Class51.smethod_1<Class64>("?mm0@AsmJit@@3UMMReg@1@B");
		Class49.class64_1 = Class51.smethod_1<Class64>("?mm1@AsmJit@@3UMMReg@1@B");
		Class49.class64_2 = Class51.smethod_1<Class64>("?mm2@AsmJit@@3UMMReg@1@B");
		Class49.class64_3 = Class51.smethod_1<Class64>("?mm3@AsmJit@@3UMMReg@1@B");
		Class49.class64_4 = Class51.smethod_1<Class64>("?mm4@AsmJit@@3UMMReg@1@B");
		Class49.class64_5 = Class51.smethod_1<Class64>("?mm5@AsmJit@@3UMMReg@1@B");
		Class49.class64_6 = Class51.smethod_1<Class64>("?mm6@AsmJit@@3UMMReg@1@B");
		Class49.class64_7 = Class51.smethod_1<Class64>("?mm7@AsmJit@@3UMMReg@1@B");
		Class49.class65_0 = Class51.smethod_1<Class65>("?xmm0@AsmJit@@3UXMMReg@1@B");
		Class49.class65_1 = Class51.smethod_1<Class65>("?xmm1@AsmJit@@3UXMMReg@1@B");
		Class49.class65_2 = Class51.smethod_1<Class65>("?xmm2@AsmJit@@3UXMMReg@1@B");
		Class49.class65_3 = Class51.smethod_1<Class65>("?xmm3@AsmJit@@3UXMMReg@1@B");
		Class49.class65_4 = Class51.smethod_1<Class65>("?xmm4@AsmJit@@3UXMMReg@1@B");
		Class49.class65_5 = Class51.smethod_1<Class65>("?xmm5@AsmJit@@3UXMMReg@1@B");
		Class49.class65_6 = Class51.smethod_1<Class65>("?xmm6@AsmJit@@3UXMMReg@1@B");
		Class49.class65_7 = Class51.smethod_1<Class65>("?xmm7@AsmJit@@3UXMMReg@1@B");
		if (Class49.bool_0)
		{
			Class49.class65_8 = Class51.smethod_1<Class65>("?xmm8@AsmJit@@3UXMMReg@1@B");
			Class49.class65_9 = Class51.smethod_1<Class65>("?xmm9@AsmJit@@3UXMMReg@1@B");
			Class49.class65_10 = Class51.smethod_1<Class65>("?xmm10@AsmJit@@3UXMMReg@1@B");
			Class49.class65_11 = Class51.smethod_1<Class65>("?xmm11@AsmJit@@3UXMMReg@1@B");
			Class49.class65_12 = Class51.smethod_1<Class65>("?xmm12@AsmJit@@3UXMMReg@1@B");
			Class49.class65_13 = Class51.smethod_1<Class65>("?xmm13@AsmJit@@3UXMMReg@1@B");
			Class49.class65_14 = Class51.smethod_1<Class65>("?xmm14@AsmJit@@3UXMMReg@1@B");
			Class49.class65_15 = Class51.smethod_1<Class65>("?xmm15@AsmJit@@3UXMMReg@1@B");
		}
	}

	[DllImport("kernel32.dll")]
	internal static extern bool Wow64SetThreadContext(IntPtr intptr_0, ref Class124.Struct53 struct53_0);

	internal static Class142 smethod_307(Class154 class154_0, Class5 class5_0)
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

	internal static void smethod_308(string string_0, string string_1, IntPtr intptr_0, ProcessModuleInfo gclass1_0, uint uint_0)
	{
		gclass1_0.method_7(string_0);
		gclass1_0.method_9(string_1);
		gclass1_0.method_3(intptr_0);
		gclass1_0.method_5(uint_0);
	}

	[DllImport("kernel32.dll", SetLastError = true)]
	internal static extern bool VirtualProtectEx(IntPtr intptr_0, IntPtr intptr_1, UIntPtr uintptr_0, Class124.Enum34 enum34_0, out Class124.Enum34 enum34_1);

	internal static uint smethod_309(Class166 class166_0)
	{
		return smethod_441((BinaryReader)class166_0.class5_0);
	}

	internal static void smethod_310(Stream stream_0, Class154 class154_0)
	{
		smethod_76(stream_0, new Class165(class154_0));
	}

	internal static Class96.Class168 smethod_311(Type type_0)
	{
		int int_ = smethod_240(type_0);
		return new Class96.Class168
		{
			int_0 = int_
		};
	}

	internal static string smethod_312()
	{
		string string_ = smethod_584(smethod_661(smethod_602()), "settings.xml");
		char[] array = smethod_664(smethod_663(smethod_510(smethod_662(), string_)));
		smethod_597((Array)array);
		return smethod_665(array);
	}

	internal static void smethod_313(Class53 class53_0, Class63 class63_0, Class63 class63_1)
	{
		smethod_136(class53_0, Enum7.const_266, (Class56)class63_0, (Class56)class63_1);
	}

	internal static bool smethod_314(Class59 class59_0, Class59 class59_1)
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
	internal static extern uint GetCurrentProcessId();

	internal static void smethod_315(Class53 class53_0, byte[] byte_0)
	{
		smethod_303((long)byte_0.Length, (object)byte_0, class53_0);
	}

	[DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	internal static extern int GetWindowText(IntPtr intptr_0, StringBuilder stringBuilder_0, int int_0);

	internal static IntPtr CreateInjectionThread(Class83 injectionMethod, IntPtr startAddress, IntPtr parameter)
	{
		return CreateInjectionThreadCore(parameter, startAddress, injectionMethod.HideFromDebugger, injectionMethod);
	}

	internal static short smethod_317(int int_0)
	{
		return (short)((Class179.Class185.byte_0[int_0 & 0xF] << 12) | (Class179.Class185.byte_0[(int_0 >> 4) & 0xF] << 8) | (Class179.Class185.byte_0[(int_0 >> 8) & 0xF] << 4) | Class179.Class185.byte_0[int_0 >> 12]);
	}

	[DllImport("kernel32.dll", SetLastError = true)]
	internal static extern int ResumeThread(IntPtr intptr_0);

	internal static IntPtr smethod_318(Class113 class113_0)
	{
		return (IntPtr)class113_0.method_21<uint>(1);
	}

	internal static void smethod_319(Class59 class59_0, Class47 class47_0, int int_0)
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

	internal static void smethod_320(MainForm gform0_0, string string_0, string string_1)
	{
		InjectorScrambleOptions injectorScrambleOptions_ = ApplicationSettings.class12_0.class14_0.injectorScrambleOptions_0;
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

	internal static void smethod_321()
	{
		try
		{
			smethod_668(smethod_667(), new ResolveEventHandler(Class171.smethod_409));
		}
		catch
		{
		}
	}

	internal static bool smethod_322(Class129 class129_0, IntPtr intptr_0)
	{
		Class129.Class130 closure8_0 = new Class129.Class130();
		closure8_0.intptr_0 = intptr_0;
		ProcessModuleInfo gClass = EnumerateProcessModules(class129_0.method_0()).FirstOrDefault((ProcessModuleInfo gclass1_0) => gclass1_0.method_0() == closure8_0.intptr_0);
		if (gClass == null)
		{
			throw smethod_479("Unable to find the specified module in the process.");
		}
		return smethod_224(class129_0, gClass);
	}

	internal static bool smethod_323(Class56 class56_0, Class56 class56_1)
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
	internal static extern bool Thread32Next(IntPtr intptr_0, ref Class124.Struct43 struct43_0);

	internal static Class59 smethod_324(Class58 class58_0, long long_0 = 0L)
	{
		return smethod_160(8u, (IntPtr)long_0, class58_0);
	}

	internal static void smethod_325(SettingsForm gform2_0)
	{
		InjectorOptions class14_ = ApplicationSettings.class12_0.class14_0;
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
		ApplicationSettings.Save();
	}

	internal static string smethod_326(Class77 class77_0)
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

	internal static void smethod_327(Enum12 enum12_0, Class53 class53_0, Class58 class58_0)
	{
		smethod_251(class58_0, enum12_0, class53_0, Enum7.const_232);
	}

	[DllImport("Kernel32.dll", SetLastError = true)]
	internal static extern void ReleaseActCtx(IntPtr intptr_0);

	internal static void smethod_328(Class165 class165_0)
	{
		smethod_440(class165_0.stream_0, 60L);
		smethod_516(class165_0.binaryWriter_0, class165_0.class154_0.method_4().method_0());
	}

	internal static void smethod_329(ProcessSelectorForm form5_0)
	{
		ComponentResourceManager componentResourceManager = smethod_564(smethod_449(typeof(ProcessSelectorForm).TypeHandle));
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
		form5_0.dataGridView_0.Name = "processWindowDataGridView";
		form5_0.dataGridView_0.ReadOnly = true;
		form5_0.dataGridView_0.RowHeadersVisible = false;
		form5_0.dataGridView_0.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
		form5_0.dataGridView_0.RowTemplate.Resizable = DataGridViewTriState.False;
		form5_0.dataGridView_0.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
		form5_0.dataGridView_0.Size = new Size(248, 204);
		form5_0.dataGridView_0.TabIndex = 0;
		form5_0.dataGridView_0.CellContentDoubleClick += new DataGridViewCellEventHandler(form5_0.method_5);
		form5_0.dataGridViewImageColumn_0.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
		form5_0.dataGridViewImageColumn_0.HeaderText = "";
		form5_0.dataGridViewImageColumn_0.Name = "ProcessWindowIcon";
		form5_0.dataGridViewImageColumn_0.ReadOnly = true;
		form5_0.dataGridViewImageColumn_0.Width = 32;
		form5_0.dataGridViewTextBoxColumn_0.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
		form5_0.dataGridViewTextBoxColumn_0.HeaderText = "";
		form5_0.dataGridViewTextBoxColumn_0.Name = "ProcessWindowName";
		form5_0.dataGridViewTextBoxColumn_0.ReadOnly = true;
		form5_0.button_0.Location = new Point(10, 223);
		form5_0.button_0.Name = "processListButton";
		form5_0.button_0.Size = new Size(122, 23);
		form5_0.button_0.TabIndex = 1;
		form5_0.button_0.Text = "Process List";
		form5_0.button_0.UseVisualStyleBackColor = true;
		form5_0.button_0.Click += new EventHandler(form5_0.method_4);
		form5_0.button_1.Location = new Point(138, 223);
		form5_0.button_1.Name = "windowListButton";
		form5_0.button_1.Size = new Size(122, 23);
		form5_0.button_1.TabIndex = 2;
		form5_0.button_1.Text = "Window List";
		form5_0.button_1.UseVisualStyleBackColor = true;
		form5_0.button_1.Click += new EventHandler(form5_0.method_6);
		form5_0.button_2.Location = new Point(10, 252);
		form5_0.button_2.Name = "selectButton";
		form5_0.button_2.Size = new Size(122, 23);
		form5_0.button_2.TabIndex = 3;
		form5_0.button_2.Text = "Select";
		form5_0.button_2.UseVisualStyleBackColor = true;
		form5_0.button_2.Click += new EventHandler(form5_0.method_3);
		form5_0.button_3.Location = new Point(138, 252);
		form5_0.button_3.Name = "closeButton";
		form5_0.button_3.Size = new Size(122, 23);
		form5_0.button_3.TabIndex = 4;
		form5_0.button_3.Text = "Close";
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
		form5_0.Font = new Font("Segoe UI", 8.25f);
		form5_0.FormBorderStyle = FormBorderStyle.FixedToolWindow;
		form5_0.Icon = (Icon)componentResourceManager.GetObject("$this.Icon");
		form5_0.MaximizeBox = false;
		form5_0.MinimizeBox = false;
		form5_0.Name = "ProcessSelectForm";
		form5_0.Text = "Process List";
		((ISupportInitialize)form5_0.dataGridView_0).EndInit();
		form5_0.ResumeLayout(performLayout: false);
	}

	internal unsafe static IntPtr smethod_330(IntPtr intptr_0, Class86 class86_0, ProcessModuleInfo gclass1_0)
	{
		byte[] array = class86_0.method_10<byte>(intptr_0, 512);
		int num = smethod_373(array, "A\u00B1\u0001", 0);
		if (num == -1)
		{
			num = smethod_412(array, "L\u008DD\u0000\u0001", "xxx?x", 0);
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
				while (struct30_.pByte_0 < ptr2 && (num2 = DisassembleInstruction(ref struct30_)) > 0)
				{
					if (!smethod_604(struct30_.struct26_0.method_0(), "call "))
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
					num = smethod_412(array, "WATAUAVAWH\u0081\u00EC\u0000\u0000\u0000\u0000H\u008B\u0005", "xxxxxxxxxxxx????xxx", 0);
					if (!Class127.bool_7 && num == -1)
					{
						throw smethod_503("Unable to verify the guessed function is LdrpLoadDll.");
					}
					return intPtr;
				}
				throw smethod_503("The function thought to be LdrpLoadDll is outside ntdll.dll.");
			}
			throw smethod_503("Unable to find call to LdrpLoadDll function inside LdrLoadDll.");
		}
		throw smethod_479("Unable to find signature for LdrpLoadDll.");
	}

	[DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	internal static extern int GetWindowTextLength(IntPtr intptr_0);

	internal static void smethod_331(Class47 class47_0)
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
	internal static extern uint NtQuerySystemInformation(Class124.Enum24 enum24_0, IntPtr intptr_0, int int_0, out int int_1);

	internal static bool smethod_332(MainForm gform0_0, string string_0, string string_1, string string_2, bool bool_0, string string_3)
	{
		#if MODDED
		string problem = bool_0
			? smethod_596(new string[7]
			{
				"The DLL you have selected, \"", string_0, "\" requires \"", string_1,
				"\", but an incompatible copy is installed at \"", string_2, "\"."
			})
			: smethod_596(new string[5]
			{
				"The DLL you have selected, \"", string_0, "\" requires \"", string_1, "\", but it is not installed."
			});
		return smethod_469((IWin32Window)gform0_0,
			problem + "\n\nThe MODDED build has no network access. Would you like to select a previously downloaded offline package for " + string_3 + " now?",
			"Extreme Injector v3", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.Yes;
		#else
		if (bool_0)
		{
			if (smethod_469((IWin32Window)gform0_0, smethod_596(new string[11]
			{
				"The DLL you have selected, \"",
				string_0, "\" requires \"",
				string_1, "\" in order to work properly but it appears you have an incorrect version installed. In order to fix this, you need to delete \"",
				string_2, "\" (check carefully) and then re-install the ",
				string_3, ". Would you like to install the ",
				string_3, " now?"
			}), "Extreme Injector v3", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) != DialogResult.Yes)
			{
				return false;
			}
		}
		else if (smethod_469((IWin32Window)gform0_0, smethod_596(new string[7]
		{
			"The DLL you have selected, \"",
			string_0, "\" requires \"",
			string_1, "\" in order to work properly but it appears you have not installed the required files. Would you like to install the ",
			string_3, "?"
		}), "Extreme Injector v3", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) != DialogResult.Yes)
		{
			return false;
		}
		return true;
		#endif
	}

	internal static uint smethod_333(Class62 class62_0)
	{
		return smethod_187((Class56)class62_0).uint_1;
	}

	#if !MODDED
	internal static void smethod_334(CookieWebClient class20_0, WebResponse webResponse_0)
	{
		if (webResponse_0 is HttpWebResponse httpWebResponse_)
		{
			CookieCollection cookieCollection_ = smethod_684(httpWebResponse_);
			smethod_685(class20_0.GetCookieContainer(), cookieCollection_);
		}
	}
	#endif

	internal static bool smethod_335(string string_0, int int_0, byte[] byte_0)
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

	internal static void smethod_336()
	{
		smethod_34("SeDebugPrivilege");
	}

	internal static bool smethod_337(ExportedFunctionsForm form0_0, string string_0, Enum5 enum5_0, bool bool_0)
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
				form0_0.method_0().list_0 = new List<ExportParameter>();
			}
			form0_0.method_0().list_0.Add(new ExportParameter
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
			fixed (char* ptr = string_0)
			{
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
		}
		return -1;
	}

	internal static Class57 smethod_339(short short_0)
	{
		return new Class57((IntPtr)short_0);
	}

	internal static string smethod_340(string string_0, Exception exception_0, bool bool_0 = true)
	{
		Type type_ = smethod_688(exception_0);
		string string_ = string_0;
		if (bool_0)
		{
			string_ = smethod_509(string_, "\n\n");
		}
		string_ = smethod_690(string_, smethod_689(type_), ": ", smethod_618(exception_0));
		if (!smethod_576(string_, "."))
		{
			string_ = smethod_509(string_, ".");
		}
		if (smethod_691(exception_0) != null)
		{
			return smethod_340(smethod_509(string_, "\n\n"), smethod_691(exception_0), bool_0: false);
		}
		return string_;
	}

	internal static void smethod_341(IntPtr intptr_0)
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

	internal static void smethod_342(Class53 class53_0)
	{
		smethod_31(class53_0, Enum7.const_502);
	}

	[DllImport("ntdll.dll")]
	internal static extern uint RtlGetVersion(ref Class124.Struct37 struct37_0);

	internal static bool smethod_343(Class179.Class180 class180_0)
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
	internal static extern uint NtCreateThreadEx(out IntPtr intptr_0, uint uint_0, IntPtr intptr_1, IntPtr intptr_2, IntPtr intptr_3, IntPtr intptr_4, uint uint_1, uint uint_2, uint uint_3, uint uint_4, IntPtr intptr_5);

	[DllImport("shlwapi.dll", CharSet = CharSet.Unicode)]
	internal static extern long StrFormatByteSize(long long_0, StringBuilder stringBuilder_0, int int_0);

	internal static void smethod_344(bool bool_0, InjectionModule class16_0, bool bool_1, MainForm gform0_0, string string_0 = null)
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
					if (smethod_587(smethod_238((MainForm.Class21)smethod_546((DataGridViewBand)(DataGridViewRow)smethod_694(enumerator))), string_0, StringComparison.OrdinalIgnoreCase))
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
					MainForm.Class21 class2 = new MainForm.Class21(class16_0);
					smethod_291(class2, string_0);
					MainForm.Class21 class3 = class2;
					smethod_500((DataGridViewBand)smethod_499(smethod_494(gform0_0.dataGridView_0), int_), (object)class3);
					smethod_696(smethod_561(smethod_560(smethod_499(smethod_494(gform0_0.dataGridView_0), int_)), 1), string_0);
					smethod_696(smethod_561(smethod_560(smethod_499(smethod_494(gform0_0.dataGridView_0), int_)), 2), "Advanced Options");
					if (class16_0 == null)
					{
						ApplicationSettings.class12_0.list_0.Add(class3.method_0());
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
				smethod_469((IWin32Window)gform0_0, smethod_451("The file specified (", smethod_542(string_0), ") is not a valid DLL."), "Extreme Injector v3", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			}
		}
	}

	internal static void smethod_345(bool bool_0, MainForm gform0_0)
	{
		if (!ApplicationSettings.class12_0.class14_0.bool_1 && !ApplicationSettings.class12_0.class14_0.bool_0)
		{
			if (bool_0)
			{
				smethod_698("Injection has completed successfully!", "Extreme Injector v3", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
			TargetProcess gclass2_ = gform0_0.gclass2_0;
			smethod_375(gform0_0, (TargetProcess)null);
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

	internal static void smethod_346(Class154 class154_0, string string_0, MainForm gform0_0)
	{
		if (!smethod_629(string_0, "d3dx9_", StringComparison.OrdinalIgnoreCase))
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
		if (smethod_332(gform0_0, class154_0.method_2(), string_0, text, bool_0: false, "DirectX 9 Runtime"))
		{
			DependencyDownloaderForm form = new DependencyDownloaderForm();
			#if MODDED
			smethod_29(form, "DirectX End-User Runtimes (June 2010)", (string)null, "DXSETUP.exe");
			#else
			smethod_29(form, "https://www.microsoft.com/download/details.aspx?id=35", (string)null, "dxwebsetup.exe");
			#endif
			smethod_521((Form)form);
		}
	}

	internal static void smethod_347(Class56 class56_0, Enum7 enum7_0, Class53 class53_0)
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

	internal static string smethod_348(Class154 class154_0, string string_0)
	{
		Enum43 @enum = Enum43.flag_2;
		if (Class127.bool_0 && smethod_19(class154_0))
		{
			@enum |= Enum43.flag_4;
		}
		return smethod_432(string_0, class154_0.method_0(), smethod_523(class154_0.method_0()), @enum, 0, Class124.intptr_0);
	}

	internal static void smethod_349(string[] string_0)
	{
		Program.bool_0 = true;
		char[] array = smethod_664(string_0[0]);
		smethod_597((Array)array);
		try
		{
			string text = smethod_547(smethod_662(), smethod_700(smethod_665(array)));
			if (smethod_585(text))
			{
				ApplicationSettings.class12_0 = ApplicationSettings.Load(text);
			}
		}
		catch
		{
		}
	}

	internal static Class151 smethod_350(Class154 class154_0, Class5 class5_0)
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

	internal static Class154 smethod_351(byte[] byte_0, Enum39 enum39_0 = Enum39.const_0)
	{
		MemoryStream stream_ = smethod_465();
		smethod_701((Stream)stream_, byte_0, 0, byte_0.Length);
		smethod_440((Stream)stream_, 0L);
		return Class6.smethod_4(stream_, bool_0: true, enum39_0);
	}

	internal static void smethod_352(GClass3 gclass3_0)
	{
		ProcessModuleInfo obj = EnumerateProcessModules(gclass3_0.method_19())["ntdll.dll"] ?? throw smethod_524("Unable to find ntdll.dll in the specified process.");
		GClass5 gClass = smethod_211(obj).method_8().FirstOrDefault(new Func<GClass5, bool>(GClass3.Class81.CacheSlot_GClass3_9.method_0));
		if (gClass == null)
		{
			throw smethod_479("Unable to find .text section in ntdll.dll.");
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
					int num = smethod_373(byte_, "SVW\u008B\u00DA\u008B\u00F9P", 0);
					if (num == -1)
					{
						num = smethod_373(byte_, "\u008DE\u00F4\u0089U\u00F8P\u008DU\u00FC", 0);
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
					num = smethod_373(byte_, "\u0083}\u0008\u0000\u008B5", 0);
					if (num != -1)
					{
						gclass3_0.method_29(intPtr.smethod_8(num - 18));
					}
				}
				else if (Class127.bool_5)
				{
					int num2 = smethod_373(byte_, "\u008B\u00FFU\u008B\u00ECQQSW\u008B}\u0008\u008DE\u00F8", 0);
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
						int num3 = smethod_373(byte_, "\u008B\u00FFU\u008B\u00ECVj\u0001", 0);
						if (num3 != -1)
						{
							gclass3_0.method_25(intPtr.smethod_8(num3));
						}
						num3 = smethod_412(byte_, "\u00FFv \u00FFv\u0018h\u0000\u0000\u0000\u0000\u00E8", "xxxxxxx????x", 0);
						if (num3 != -1)
						{
							gclass3_0.method_27((IntPtr)smethod_605(byte_, num3 + 7));
						}
					}
				}
				else
				{
					int num4 = smethod_373(byte_, "\u008B\u00FFU\u008B\u00ECVh", 0);
					if (num4 != -1)
					{
						gclass3_0.method_25(intPtr.smethod_8(num4));
					}
					num4 = smethod_412(byte_, "\u00FFv \u00FFv\u0018h\u0000\u0000\u0000\u0000\u00E8", "xxxxxxx????x", 0);
					if (num4 != -1)
					{
						gclass3_0.method_27((IntPtr)smethod_605(byte_, num4 + 7));
					}
				}
				return;
			}
			int num5 = smethod_373(byte_, "\u008DE\u00F0\u0089U\u00F8P\u008DU\u00F4", 0);
			if (num5 != -1)
			{
				gclass3_0.method_25(intPtr.smethod_8(num5 - 11));
				gclass3_0.method_27((IntPtr)smethod_605(byte_, num5 + 76));
			}
			else if ((num5 = smethod_373(byte_, "3\u00F6F;\u00C6t8", 0)) != -1)
			{
				int num6 = smethod_373(byte_, "\u008B\u00CE3u\u00FC\u0083\u00E1\u001F", 0);
				if (num6 != -1)
				{
					gclass3_0.method_25(intPtr.smethod_8(num6 - 33));
					gclass3_0.method_27((IntPtr)smethod_605(byte_, num5 - 27));
				}
			}
			num5 = smethod_373(byte_, "u$\u0085\u00F6u\u0008", 0);
			if (num5 != -1)
			{
				gclass3_0.method_29(intPtr.smethod_8(num5 - 28));
			}
		}
		else
		{
			int num7 = smethod_373(byte_, "SVW\u008DE\u00F8\u008B\u00FA", 0);
			if (num7 != -1)
			{
				gclass3_0.method_25(intPtr.smethod_8(num7 - 8));
			}
			num7 = smethod_373(byte_, "3\u00F6F;\u00C6", 0);
			if (num7 != -1)
			{
				gclass3_0.method_27((IntPtr)smethod_605(byte_, num7 - 27));
			}
			num7 = smethod_373(byte_, "u$\u0085\u00F6u\u0008", 0);
			if (num7 != -1)
			{
				gclass3_0.method_29(intPtr.smethod_8(num7 - 28));
			}
		}
	}

	[DllImport("psapi.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	internal static extern bool GetModuleInformation(IntPtr intptr_0, IntPtr intptr_1, out Class124.Struct45 struct45_0, int int_0);

	internal static void smethod_353(Class56 class56_0, object[] object_0, CallingConvention callingConvention_0, Class47 class47_0)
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
			throw smethod_479("Unknown function pointer type");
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

	internal static void smethod_354()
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

	internal static void smethod_355(Class53 class53_0, Class57 class57_0)
	{
		smethod_347((Class56)class57_0, Enum7.const_502, class53_0);
	}

	internal unsafe static void smethod_356(long long_0, IntPtr intptr_0, byte byte_0)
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

	internal static int smethod_357(Type type_0)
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
					throw smethod_479(smethod_571((object)"Unregistered PlatformStruct detected. (", (object)type_0, (object)")"));
				}
				return smethod_357(type_0);
			}
			return Class96.dictionary_0[type_0].Last();
		}
		throw smethod_479("The type must be a PlatformStruct.");
	}

	internal static void smethod_358(Class53 class53_0, Class63 class63_0, Class57 class57_0)
	{
		smethod_136(class53_0, Enum7.const_1, (Class56)class63_0, (Class56)class57_0);
	}

	internal static Class59 smethod_359(Class58 class58_0, long long_0 = 0L)
	{
		return smethod_160(2u, (IntPtr)long_0, class58_0);
	}

	internal static void smethod_360(Class47 class47_0, Class56 class56_0, object[] object_0)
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
			throw smethod_479("Unknown function pointer type");
		}
		smethod_358(class47_0.class53_0, Class49.class63_57, smethod_166(num + 8));
	}

	internal static uint smethod_361(Class112 class112_0)
	{
		return class112_0.method_21<uint>(0);
	}

	[DllImport("kernel32.dll", ExactSpelling = true, SetLastError = true)]
	internal static extern IntPtr VirtualAllocEx(IntPtr intptr_0, IntPtr intptr_1, UIntPtr uintptr_0, Class124.Enum33 enum33_0, Class124.Enum34 enum34_0);

	internal static void smethod_362(string string_0, GClass4 gclass4_0)
	{
		smethod_294(string_0, gclass4_0.class154_0);
	}

	internal static void smethod_363(Class89.Class172 class172_0)
	{
		if (class172_0.method_0() != null)
		{
			((IDisposable)class172_0.method_0()).Dispose();
			class172_0.method_1(null);
		}
		if (class172_0.method_10() != Class124.intptr_0)
		{
			ReleaseActCtx(class172_0.method_10());
			class172_0.method_11(Class124.intptr_0);
		}
	}

	internal static Class118 smethod_364(TargetProcess gclass2_0)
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

	internal static ushort smethod_365(Class166 class166_0)
	{
		return smethod_464((BinaryReader)class166_0.class5_0);
	}

	internal static void smethod_366(Class53 class53_0, Class59 class59_0)
	{
		smethod_347((Class56)class59_0, Enum7.const_463, class53_0);
	}

	internal static void smethod_367(Class63 class63_0, Class53 class53_0)
	{
		smethod_347((Class56)class63_0, Enum7.const_26, class53_0);
	}

	internal static bool smethod_368(ref Class124.Struct54 struct54_0, IntPtr intptr_0)
	{
		IntPtr intPtr = smethod_13(ref struct54_0);
		bool result = SetThreadContext(intptr_0, intPtr);
		struct54_0 = (Class124.Struct54)smethod_481(intPtr, smethod_449(typeof(Class124.Struct54).TypeHandle));
		smethod_480(intPtr);
		return result;
	}

	internal static Class57 smethod_369(uint uint_0)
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

	internal static void smethod_371(GClass4 gclass4_0)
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

	internal static void smethod_372(GClass4 gclass4_0, long long_0, long long_1)
	{
		byte[] byte_ = new byte[long_1];
		smethod_440(gclass4_0.class154_0.method_28(), long_0);
		smethod_520(gclass4_0.binaryWriter_0, byte_);
	}

	internal static int smethod_373(byte[] byte_0, string string_0, int int_0 = 0)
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

	internal static bool smethod_374(TargetProcess gclass2_0)
	{
		if (smethod_419(gclass2_0))
		{
			return Class127.bool_0;
		}
		return false;
	}

	internal static void smethod_375(MainForm gform0_0, TargetProcess gclass2_0)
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
			string text = "No description";
			try
			{
				FileVersionInfo fileVersionInfo_ = smethod_625(gclass2_0.method_4());
				if (!smethod_543(smethod_713(fileVersionInfo_)))
				{
					text = smethod_713(fileVersionInfo_);
				}
				if (smethod_476(text) > 50)
				{
					text = smethod_509(smethod_577(text, 0, 50), "...");
				}
			}
			catch
			{
			}
			smethod_539((Control)gform0_0.label_1, smethod_497("{0}\nProcess ID: 0x{1:X} ({1})", (object)text, (object)gclass2_0.method_0()));
			ApplicationSettings.class12_0.string_0 = smethod_714((Control)gform0_0.textBox_0);
			ApplicationSettings.Save();
			if (!ApplicationSettings.class12_0.class14_0.bool_0)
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

	internal static void smethod_376(Class56.Struct12 struct12_0, Class56 class56_0)
	{
		class56_0.method_1(Class56.smethod_0<Class56.Struct12, Class56.Struct6>(struct12_0));
	}

	[DllImport("Kernel32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	internal static extern bool ActivateActCtx(IntPtr intptr_0, out IntPtr intptr_1);

	internal static void smethod_377(GClass4 gclass4_0)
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
		smethod_614((Array)array, Class173.struct75_0);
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

	internal static void smethod_378(MainForm gform0_0)
	{
		gform0_0.icontainer_0 = smethod_715();
		DataGridViewCellStyle dataGridViewCellStyle = smethod_716();
		ComponentResourceManager componentResourceManager = smethod_564(smethod_449(typeof(MainForm).TypeHandle));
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
		gform0_0.label_0.Name = "processNameLabel";
		gform0_0.label_0.Size = new Size(80, 13);
		gform0_0.label_0.TabIndex = 0;
		gform0_0.label_0.Text = "Process Name:";
		gform0_0.textBox_0.Location = new Point(53, 26);
		gform0_0.textBox_0.Name = "processNameTextBox";
		gform0_0.textBox_0.Size = new Size(223, 22);
		gform0_0.textBox_0.TabIndex = 1;
		gform0_0.textBox_0.TextChanged += new EventHandler(gform0_0.method_1);
		gform0_0.button_0.BackColor = Color.Transparent;
		gform0_0.button_0.Location = new Point(281, 25);
		gform0_0.button_0.Name = "selectProcessButton";
		gform0_0.button_0.Size = new Size(71, 24);
		gform0_0.button_0.TabIndex = 2;
		gform0_0.button_0.Text = "Select";
		gform0_0.button_0.UseVisualStyleBackColor = false;
		gform0_0.button_0.Click += new EventHandler(gform0_0.method_0);
		gform0_0.pictureBox_0.BackColor = Color.Transparent;
		gform0_0.pictureBox_0.BackgroundImageLayout = ImageLayout.Zoom;
		gform0_0.pictureBox_0.Location = new Point(11, 16);
		gform0_0.pictureBox_0.Name = "processIconPictureBox";
		gform0_0.pictureBox_0.Size = new Size(32, 32);
		gform0_0.pictureBox_0.TabIndex = 3;
		gform0_0.pictureBox_0.TabStop = false;
		gform0_0.pictureBox_0.Click += new EventHandler(gform0_0.method_9);
		gform0_0.label_1.BackColor = Color.Transparent;
		gform0_0.label_1.Font = new Font("Segoe UI", 8.25f, FontStyle.Italic, GraphicsUnit.Point, 0);
		gform0_0.label_1.Location = new Point(50, 51);
		gform0_0.label_1.Name = "processDescriptionLabel";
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
		gform0_0.panel_0.Name = "mainPanel";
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
		gform0_0.dataGridView_0.Name = "injectDataGridView";
		gform0_0.dataGridView_0.RowHeadersVisible = false;
		gform0_0.dataGridView_0.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
		gform0_0.dataGridView_0.Size = new Size(211, 106);
		gform0_0.dataGridView_0.TabIndex = 4;
		gform0_0.dataGridView_0.CellMouseUp += new DataGridViewCellMouseEventHandler(gform0_0.method_8);
		gform0_0.dataGridViewCheckBoxColumn_0.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
		gform0_0.dataGridViewCheckBoxColumn_0.HeaderText = "";
		gform0_0.dataGridViewCheckBoxColumn_0.Name = "enableColumn";
		gform0_0.dataGridViewCheckBoxColumn_0.Resizable = DataGridViewTriState.False;
		gform0_0.dataGridViewCheckBoxColumn_0.Width = 25;
		gform0_0.dataGridViewTextBoxColumn_0.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
		gform0_0.dataGridViewTextBoxColumn_0.HeaderText = "DLL Name";
		gform0_0.dataGridViewTextBoxColumn_0.Name = "dllNameColumn";
		gform0_0.dataGridViewTextBoxColumn_0.ReadOnly = true;
		gform0_0.dataGridViewTextBoxColumn_0.Resizable = DataGridViewTriState.True;
		dataGridViewCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dataGridViewCellStyle.NullValue = "...";
		gform0_0.dataGridViewButtonColumn_0.DefaultCellStyle = dataGridViewCellStyle;
		gform0_0.dataGridViewButtonColumn_0.HeaderText = "";
		gform0_0.dataGridViewButtonColumn_0.Name = "ExportOptions";
		gform0_0.dataGridViewButtonColumn_0.Text = "";
		gform0_0.dataGridViewButtonColumn_0.Width = 20;
		gform0_0.button_1.Location = new Point(11, 93);
		gform0_0.button_1.Name = "clearButton";
		gform0_0.button_1.Size = new Size(98, 22);
		gform0_0.button_1.TabIndex = 3;
		gform0_0.button_1.Text = "Clear";
		gform0_0.button_1.UseVisualStyleBackColor = true;
		gform0_0.button_1.Click += new EventHandler(gform0_0.method_4);
		gform0_0.button_2.Location = new Point(11, 65);
		gform0_0.button_2.Name = "removeButton";
		gform0_0.button_2.Size = new Size(98, 22);
		gform0_0.button_2.TabIndex = 2;
		gform0_0.button_2.Text = "Remove";
		gform0_0.button_2.UseVisualStyleBackColor = true;
		gform0_0.button_2.Click += new EventHandler(gform0_0.method_5);
		gform0_0.button_3.Location = new Point(11, 37);
		gform0_0.button_3.Name = "toggleButton";
		gform0_0.button_3.Size = new Size(98, 22);
		gform0_0.button_3.TabIndex = 1;
		gform0_0.button_3.Text = "Enable/Disable";
		gform0_0.button_3.UseVisualStyleBackColor = true;
		gform0_0.button_3.Click += new EventHandler(gform0_0.method_6);
		gform0_0.button_4.Location = new Point(11, 9);
		gform0_0.button_4.Name = "addDLLButton";
		gform0_0.button_4.Size = new Size(98, 22);
		gform0_0.button_4.TabIndex = 0;
		gform0_0.button_4.Text = "Add DLL";
		gform0_0.button_4.UseVisualStyleBackColor = true;
		gform0_0.button_4.Click += new EventHandler(gform0_0.method_7);
		gform0_0.label_2.AutoSize = true;
		gform0_0.label_2.BackColor = Color.Transparent;
		gform0_0.label_2.Location = new Point(20, 82);
		gform0_0.label_2.Name = "injectListLabel";
		gform0_0.label_2.Size = new Size(55, 13);
		gform0_0.label_2.TabIndex = 6;
		gform0_0.label_2.Text = "Inject List";
		gform0_0.button_5.Enabled = false;
		gform0_0.button_5.Location = new Point(252, 221);
		gform0_0.button_5.Name = "injectButton";
		gform0_0.button_5.Size = new Size(98, 22);
		gform0_0.button_5.TabIndex = 7;
		gform0_0.button_5.Text = "Inject";
		gform0_0.button_5.UseVisualStyleBackColor = true;
		gform0_0.button_5.Click += new EventHandler(gform0_0.method_13);
		gform0_0.button_6.Location = new Point(11, 221);
		gform0_0.button_6.Name = "aboutButton";
		gform0_0.button_6.Size = new Size(98, 22);
		gform0_0.button_6.TabIndex = 8;
		gform0_0.button_6.Text = "About";
		gform0_0.button_6.UseVisualStyleBackColor = true;
		gform0_0.button_6.Click += new EventHandler(gform0_0.method_11);
		gform0_0.button_7.Location = new Point(131, 221);
		gform0_0.button_7.Name = "settingsButton";
		gform0_0.button_7.Size = new Size(98, 22);
		gform0_0.button_7.TabIndex = 9;
		gform0_0.button_7.Text = "Settings";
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
		gform0_0.Font = new Font("Segoe UI", 8.25f);
		gform0_0.FormBorderStyle = FormBorderStyle.FixedSingle;
		gform0_0.Icon = (Icon)componentResourceManager.GetObject("$this.Icon");
		gform0_0.MaximizeBox = false;
		gform0_0.Name = "MainForm";
		gform0_0.Text = "Extreme Injector by master131";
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

	internal static Class57 smethod_379(ushort ushort_0)
	{
		return new Class57((IntPtr)ushort_0);
	}

	internal static int smethod_380(Class93 class93_0, ProcessModuleInfo gclass1_0)
	{
		if (gclass1_0.method_10())
		{
			return smethod_128(class93_0, (Class117)smethod_250(class93_0.method_19()), gclass1_0.method_0());
		}
		return smethod_128(class93_0, (Class117)smethod_364(class93_0.method_19()), gclass1_0.method_0());
	}

	[DllImport("kernel32.dll")]
	internal static extern int GetThreadPriority(IntPtr intptr_0);

	internal static Class56.Struct10 smethod_381(Class56 class56_0)
	{
		return Class56.smethod_0<Class56.Struct6, Class56.Struct10>(class56_0.method_0());
	}

	internal static bool smethod_382(Class137 class137_0)
	{
		return class137_0.method_0() != null;
	}

	internal static void smethod_383(Class82 class82_0)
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

	internal static Class166 smethod_384(Class154 class154_0, Class5 class5_0)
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

	internal static void smethod_385(Class47 class47_0, object object_0, int int_0)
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
			throw smethod_479("Unknown object type.");
		}
		smethod_319(class59_, class47_0, int_0);
	}

	internal static bool smethod_386(Class62 class62_0, Class62 class62_1)
	{
		return !smethod_133(class62_0, class62_1);
	}

	internal static bool smethod_387(ref Class124.Struct54 struct54_0, IntPtr intptr_0)
	{
		IntPtr intPtr = smethod_13(ref struct54_0);
		bool threadContext_ = GetThreadContext_1(intptr_0, intPtr);
		struct54_0 = (Class124.Struct54)smethod_481(intPtr, smethod_449(typeof(Class124.Struct54).TypeHandle));
		smethod_480(intPtr);
		return threadContext_;
	}

	internal static byte[] smethod_388(byte[] byte_0)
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
				smethod_614((Array)array4, Class186.long_0);
				byte[] byte_3 = array4;
				byte[] array5 = new byte[8];
				smethod_614((Array)array5, Class186.long_1);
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
				smethod_614((Array)array6, Class186.struct79_0);
				byte[] byte_6 = array6;
				byte[] array7 = new byte[16];
				smethod_614((Array)array7, Class186.struct79_1);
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

	internal static Class59 smethod_389(long long_0, Class63 class63_0)
	{
		return smethod_425((IntPtr)long_0, 4u, class63_0);
	}

	[DllImport("ntdll.dll")]
	internal static extern int RtlNtStatusToDosError(uint uint_0);

	internal static void smethod_390(Class179.Class181 class181_0, int int_0)
	{
		class181_0.uint_0 >>= int_0;
		class181_0.int_2 -= int_0;
	}

	internal static IntPtr smethod_391(Class53 class53_0)
	{
		if (!Class49.bool_0)
		{
			return Class52.smethod_18()(ref class53_0.struct18_0);
		}
		return Class52.smethod_20()(ref class53_0.struct18_0);
	}

	internal static bool smethod_392(Class5 class5_0, uint uint_0, out Class163 class163_0)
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
	internal static extern bool GetThreadContext_1(IntPtr intptr_0, IntPtr intptr_1);

	internal static void smethod_393(IntPtr intptr_0, Class109 class109_0)
	{
		class109_0.method_18(intptr_0);
	}

	internal static int smethod_394(Class179.Class181 class181_0)
	{
		return class181_0.int_1 - class181_0.int_0 + (class181_0.int_2 >> 3);
	}

	internal static ThreadState GetThreadState(NativeThreadInfo threadInfo)
	{
		return (ThreadState)threadInfo.ThreadRecord.ThreadState;
	}

	[DllImport("kernel32.dll", EntryPoint = "WriteProcessMemory", SetLastError = true)]
	internal static extern unsafe bool WriteProcessMemory_1(IntPtr intptr_0, IntPtr intptr_1, byte* pByte_0, UIntPtr uintptr_0, UIntPtr* pUintPtr_0);

	[DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	internal static extern IntPtr SendMessageTimeout(IntPtr intptr_0, uint uint_0, UIntPtr uintptr_0, IntPtr intptr_1, Class124.Enum20 enum20_0, uint uint_1, out IntPtr intptr_2);

	internal static Class56.Struct13 smethod_396(Class56 class56_0)
	{
		return Class56.smethod_0<Class56.Struct6, Class56.Struct13>(class56_0.method_0());
	}

	internal static string smethod_397(Class5 class5_0)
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

	internal static void smethod_398(string string_0, MainForm gform0_0, string string_1, string string_2, string string_3)
	{
		#if MODDED
		DialogResult result = smethod_469((IWin32Window)gform0_0, smethod_596(new string[5]
		{
			"The DLL you have selected, \"",
			string_0, "\" requires \"",
			string_3, "\" in order to work properly. The MODDED build never downloads dependencies. Obtain the correct file manually from a trusted source, then choose 'Yes' to select that local file or 'No' to ignore it."
		}), "Extreme Injector v3", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation);
		if (result == DialogResult.Yes)
		{
			if (smethod_267())
			{
				DependencyDownloaderForm form = new DependencyDownloaderForm();
				smethod_50(form, string_3, string_1);
				smethod_521((Form)form);
			}
			else
			{
				smethod_469((IWin32Window)gform0_0, "Restart Extreme Injector as an administrator so it can copy the selected local file to the required Windows directory.", "Extreme Injector v3", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			}
		}
		#else
		switch (smethod_469((IWin32Window)gform0_0, smethod_596(new string[5]
		{
			"The DLL you have selected, \"",
			string_0, "\" requires \"",
			string_3, "\" in order to work properly, but it appears you do not have this file on the system or have installed it incorrectly. Extreme Injector can download this file automatically for you. Click 'Yes' to do it automatically, 'No' to do it manually or 'Cancel' to ignore."
		}), "Extreme Injector v3", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Exclamation))
		{
		case DialogResult.Yes:
			if (smethod_267())
			{
				DependencyDownloaderForm form = new DependencyDownloaderForm();
				smethod_50(form, string_2, string_1);
				smethod_521((Form)form);
			}
			else
			{
				smethod_469((IWin32Window)gform0_0, "You must restart Extreme Injector as an administrator in order to do this otherwise it will not be able to save the files properly.", "Extreme Injector v3", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			}
			break;
		case DialogResult.No:
			smethod_469((IWin32Window)gform0_0, smethod_451("When the page appears, download and extract the DLL files inside the ZIP file to \"", string_1, "\" (look at the path carefully)."), "Extreme Injector v3", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			smethod_630(string_2);
			break;
		}
		#endif
	}

	internal static void smethod_399(ProcessToolsForm form4_0)
	{
		form4_0.icontainer_0 = smethod_715();
		ComponentResourceManager componentResourceManager = smethod_564(smethod_449(typeof(ProcessToolsForm).TypeHandle));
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
		form4_0.button_1.Name = "unloadButton";
		form4_0.button_1.Size = new Size(97, 22);
		form4_0.button_1.TabIndex = 14;
		form4_0.button_1.Text = "Unload Module";
		form4_0.button_1.UseVisualStyleBackColor = true;
		form4_0.button_1.Click += new EventHandler(form4_0.method_9);
		form4_0.button_0.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
		form4_0.button_0.Location = new Point(199, 442);
		form4_0.button_0.Name = "killButton";
		form4_0.button_0.Size = new Size(97, 22);
		form4_0.button_0.TabIndex = 13;
		form4_0.button_0.Text = "Kill Process";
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
		form4_0.dataGridView_0.Name = "modulesDataGridView";
		form4_0.dataGridView_0.ReadOnly = true;
		form4_0.dataGridView_0.RowHeadersVisible = false;
		form4_0.dataGridView_0.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
		form4_0.dataGridView_0.Size = new Size(379, 209);
		form4_0.dataGridView_0.TabIndex = 11;
		form4_0.dataGridView_0.SelectionChanged += new EventHandler(form4_0.method_6);
		form4_0.dataGridView_0.SortCompare += new DataGridViewSortCompareEventHandler(form4_0.method_7);
		form4_0.dataGridViewTextBoxColumn_0.HeaderText = "Module Name";
		form4_0.dataGridViewTextBoxColumn_0.Name = "moduleNameColumn";
		form4_0.dataGridViewTextBoxColumn_0.ReadOnly = true;
		form4_0.dataGridViewTextBoxColumn_0.Width = 150;
		form4_0.dataGridViewTextBoxColumn_1.HeaderText = "Module Base";
		form4_0.dataGridViewTextBoxColumn_1.Name = "moduleBaseColumn";
		form4_0.dataGridViewTextBoxColumn_1.ReadOnly = true;
		form4_0.dataGridViewTextBoxColumn_1.Width = 120;
		form4_0.dataGridViewTextBoxColumn_2.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
		form4_0.dataGridViewTextBoxColumn_2.HeaderText = "Module Size";
		form4_0.dataGridViewTextBoxColumn_2.Name = "moduleSizeColumn";
		form4_0.dataGridViewTextBoxColumn_2.ReadOnly = true;
		form4_0.groupBox_0.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
		form4_0.groupBox_0.Controls.Add(form4_0.label_0);
		form4_0.groupBox_0.Controls.Add(form4_0.pictureBox_0);
		form4_0.groupBox_0.Location = new Point(12, 12);
		form4_0.groupBox_0.Name = "processGroupBox";
		form4_0.groupBox_0.Size = new Size(387, 154);
		form4_0.groupBox_0.TabIndex = 10;
		form4_0.groupBox_0.TabStop = false;
		form4_0.groupBox_0.Text = "Process";
		form4_0.label_0.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
		form4_0.label_0.Location = new Point(47, 21);
		form4_0.label_0.Name = "processDetailsLabel";
		form4_0.label_0.Size = new Size(334, 123);
		form4_0.label_0.TabIndex = 5;
		form4_0.label_0.Text = "Process Name";
		form4_0.pictureBox_0.BackColor = Color.Transparent;
		form4_0.pictureBox_0.Location = new Point(9, 21);
		form4_0.pictureBox_0.Name = "processPictureBox";
		form4_0.pictureBox_0.Size = new Size(32, 32);
		form4_0.pictureBox_0.TabIndex = 4;
		form4_0.pictureBox_0.TabStop = false;
		form4_0.timer_0.Interval = 250;
		form4_0.timer_0.Tick += new EventHandler(form4_0.method_5);
		form4_0.button_2.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
		form4_0.button_2.Location = new Point(302, 442);
		form4_0.button_2.Name = "closeButton";
		form4_0.button_2.Size = new Size(97, 22);
		form4_0.button_2.TabIndex = 12;
		form4_0.button_2.Text = "Close";
		form4_0.button_2.UseVisualStyleBackColor = true;
		form4_0.button_2.Click += new EventHandler(form4_0.method_3);
		form4_0.tabControl_0.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
		form4_0.tabControl_0.Controls.Add(form4_0.tabPage_0);
		form4_0.tabControl_0.Controls.Add(form4_0.tabPage_1);
		form4_0.tabControl_0.Location = new Point(12, 172);
		form4_0.tabControl_0.Name = "mainTabControl";
		form4_0.tabControl_0.SelectedIndex = 0;
		form4_0.tabControl_0.Size = new Size(387, 266);
		form4_0.tabControl_0.TabIndex = 15;
		form4_0.tabPage_0.Controls.Add(form4_0.dataGridView_0);
		form4_0.tabPage_0.Controls.Add(form4_0.button_1);
		form4_0.tabPage_0.Location = new Point(4, 22);
		form4_0.tabPage_0.Name = "modulesTabPage";
		form4_0.tabPage_0.Size = new Size(379, 240);
		form4_0.tabPage_0.TabIndex = 0;
		form4_0.tabPage_0.Text = "Modules";
		form4_0.tabPage_0.UseVisualStyleBackColor = true;
		form4_0.tabPage_1.Controls.Add(form4_0.button_4);
		form4_0.tabPage_1.Controls.Add(form4_0.button_3);
		form4_0.tabPage_1.Controls.Add(form4_0.dataGridView_1);
		form4_0.tabPage_1.Location = new Point(4, 22);
		form4_0.tabPage_1.Name = "threadsTabPage";
		form4_0.tabPage_1.Size = new Size(379, 240);
		form4_0.tabPage_1.TabIndex = 1;
		form4_0.tabPage_1.Text = "Threads";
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
		form4_0.dataGridView_1.Name = "threadsDataGridView";
		form4_0.dataGridView_1.ReadOnly = true;
		form4_0.dataGridView_1.RowHeadersVisible = false;
		form4_0.dataGridView_1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
		form4_0.dataGridView_1.Size = new Size(379, 209);
		form4_0.dataGridView_1.TabIndex = 12;
		form4_0.dataGridView_1.SelectionChanged += new EventHandler(form4_0.method_10);
		form4_0.dataGridView_1.SortCompare += new DataGridViewSortCompareEventHandler(form4_0.method_7);
		form4_0.dataGridViewTextBoxColumn_3.HeaderText = "Thread ID";
		form4_0.dataGridViewTextBoxColumn_3.Name = "threadIDColumn";
		form4_0.dataGridViewTextBoxColumn_3.ReadOnly = true;
		form4_0.dataGridViewTextBoxColumn_4.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
		form4_0.dataGridViewTextBoxColumn_4.HeaderText = "Start Address";
		form4_0.dataGridViewTextBoxColumn_4.Name = "threadStartAddressColumn";
		form4_0.dataGridViewTextBoxColumn_4.ReadOnly = true;
		form4_0.dataGridViewTextBoxColumn_5.HeaderText = "Priority";
		form4_0.dataGridViewTextBoxColumn_5.Name = "threadStateColumn";
		form4_0.dataGridViewTextBoxColumn_5.ReadOnly = true;
		form4_0.button_3.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
		form4_0.button_3.Enabled = false;
		form4_0.button_3.Location = new Point(279, 215);
		form4_0.button_3.Name = "resumeSuspendButton";
		form4_0.button_3.Size = new Size(97, 22);
		form4_0.button_3.TabIndex = 15;
		form4_0.button_3.Text = "Suspend";
		form4_0.button_3.UseVisualStyleBackColor = true;
		form4_0.button_3.Click += new EventHandler(form4_0.method_11);
		form4_0.button_4.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
		form4_0.button_4.Enabled = false;
		form4_0.button_4.Location = new Point(176, 215);
		form4_0.button_4.Name = "killThreadButton";
		form4_0.button_4.Size = new Size(97, 22);
		form4_0.button_4.TabIndex = 16;
		form4_0.button_4.Text = "Kill";
		form4_0.button_4.UseVisualStyleBackColor = true;
		form4_0.button_4.Click += new EventHandler(form4_0.method_12);
		form4_0.AutoScaleDimensions = new SizeF(96f, 96f);
		form4_0.AutoScaleMode = AutoScaleMode.Dpi;
		form4_0.ClientSize = new Size(410, 469);
		form4_0.Controls.Add(form4_0.tabControl_0);
		form4_0.Controls.Add(form4_0.button_0);
		form4_0.Controls.Add(form4_0.button_2);
		form4_0.Controls.Add(form4_0.groupBox_0);
		form4_0.Font = new Font("Segoe UI", 8.25f);
		form4_0.FormBorderStyle = FormBorderStyle.SizableToolWindow;
		form4_0.Icon = (Icon)componentResourceManager.GetObject("$this.Icon");
		form4_0.MaximizeBox = false;
		form4_0.MinimizeBox = false;
		form4_0.Name = "ProcessInfoForm";
		form4_0.Text = "Process Information";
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

	internal static long smethod_400(Stream0 stream0_0, IntPtr intptr_0)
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
	internal static extern IntPtr GetCurrentProcess_1();

	internal static void smethod_401()
	{
		#if MODDED
		return;
		#else
		if (smethod_191(out string string_))
		{
			smethod_698(smethod_451("A new version of Extreme Injector has been detected (v", string_, ").\n\nTo obtain the latest version either visit the place where you downloaded the injector or head over to Github:\n\nhttps://github.com/master131/ExtremeInjector"), "Extreme Injector v3", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		#endif
	}

	internal static bool smethod_402(Class119 class119_0)
	{
		if (smethod_374(class119_0.gclass2_0))
		{
			IntPtr intPtr = OpenProcess(Class124.Enum32.flag_4 | Class124.Enum32.flag_9, bool_0: false, class119_0.gclass2_0.method_0());
			if (intPtr == IntPtr.Zero)
			{
				return false;
			}
			if (NtQueryInformationProcess_1(intPtr, Class124.Enum26.ProcessWow64Information, out IntPtr intptr_, IntPtr.Size, out int _) == 0)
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
			if (NtQueryInformationProcess(intPtr2, Class124.Enum26.ProcessBasicInformation, out Class124.Struct44 struct44_, smethod_449(typeof(Class124.Struct44).TypeHandle).smethod_7(), out int _) != 0)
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

	internal static bool smethod_403(bool bool_0, ulong ulong_0, Class92 class92_0, IntPtr intptr_0)
	{
		ProcessModuleInfo gClass = EnumerateProcessModules(class92_0.method_19())["ntdll.dll"];
		if (gClass == null)
		{
			throw smethod_524("Unable to find ntdll.dll in the specified process.");
		}
		Class53 @class = new Class53();
		if (!class92_0.method_19().method_6())
		{
			IntPtr intPtr = smethod_221(gClass, "RtlDecodeSystemPointer", bool_0: false);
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
				throw new AccessViolationException("Unable to allocate memory for the VEH.");
			}
			if (!class92_0.method_16(class92_0.intptr_2, class92_0.byte_0))
			{
				throw new AccessViolationException("Unable to write memory for the VEH.");
			}
		}
		else
		{
			if (class92_0.intptr_1 == IntPtr.Zero)
			{
				class92_0.intptr_1 = smethod_174((Class82)class92_0, 4096L, Class124.Enum34.flag_6);
				if (class92_0.intptr_1 == IntPtr.Zero)
				{
					throw smethod_507("Unable to allocate memory for VEH handler.");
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
		smethod_54(class2, new Class57(smethod_221(gClass, "RtlAddVectoredExceptionHandler", bool_0: false)), CallingConvention.StdCall, new object[2] { 0, class92_0.intptr_2 });
		class2.method_4<IntPtr>();
		smethod_222(class2, -1);
		return (class92_0.intptr_3 = class92_0.method_21<IntPtr>(class2)) != IntPtr.Zero;
	}

	internal static void smethod_404(TargetProcess gclass2_0)
	{
		IntPtr intPtr = smethod_245(gclass2_0, Class124.Enum32.flag_1, bool_0: false, gclass2_0.method_0());
		if (!(intPtr == IntPtr.Zero))
		{
			bool num = TerminateProcess(intPtr, -1);
			smethod_27(gclass2_0, intPtr);
			if (!num)
			{
				throw smethod_728("TerminateProcess returned FALSE.");
			}
			return;
		}
		throw smethod_479("OpenProcess returned NULL.");
	}

	internal static IEnumerable<string> smethod_405(string string_0, IEnumerable<Class164> ienumerable_0, Class148 class148_0)
	{
		return new Class148.Class150(-2)
		{
			string_2 = string_0,
			ienumerable_1 = ienumerable_0
		};
	}

	internal static Class77[] smethod_406()
	{
		Class77.Class78 obj = new Class77.Class78
		{
			list_0 = new List<Class77>()
		};
		EnumWindows(new Class124.Delegate46(obj.method_0), IntPtr.Zero);
		return obj.list_0.ToArray();
	}

	internal static void smethod_407(Class138 class138_0)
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

	internal static void smethod_408(GClass4 gclass4_0)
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

	internal static Assembly smethod_409(object object_0, ResolveEventArgs resolveEventArgs_0)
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

	internal static Class59 smethod_410(Class63 class63_0, long long_0, Class47 class47_0)
	{
		if (class47_0.bool_0)
		{
			class47_0.class53_0.struct18_0.uint_2 |= 8u;
			return smethod_389(long_0, class63_0);
		}
		return smethod_233(class63_0, long_0);
	}

	internal static void smethod_411(byte byte_0, Class53 class53_0)
	{
		smethod_303(1L, (object)byte_0, class53_0);
	}

	internal static int smethod_412(byte[] byte_0, string string_0, string string_1, int int_0 = 0)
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

	internal static void smethod_413(List<GClass4.Class132> list_0, GClass4 gclass4_0)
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
	internal static extern unsafe bool ReadProcessMemory_1(IntPtr intptr_0, IntPtr intptr_1, byte* pByte_0, UIntPtr uintptr_0, UIntPtr* pUintPtr_0);

	internal static void smethod_414(SettingsForm gform2_0)
	{
		Enum3 @enum = ApplicationSettings.class12_0.class14_0.injectorScrambleOptions_0.Detect();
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

	internal static Class57 smethod_415(float float_0)
	{
		return new Class57((IntPtr)smethod_605(smethod_737(float_0), 0));
	}

	internal static bool smethod_416(Class89 class89_0, Class89.Class172 class172_0)
	{
		bool bool_ = (class172_0.method_8() & Class89.Enum44.flag_5) != 0;
		if (class89_0.method_19().method_6())
		{
			Class157 @class = class172_0.method_0().method_6().method_3()
				.imethod_49()[3];
			if (@class.method_0() != 0 && @class.method_2() != 0)
			{
				ProcessModuleInfo gClass = EnumerateProcessModules(class89_0.method_19())["ntdll.dll"];
				if (gClass == null)
				{
					return smethod_127(class89_0, (Exception)smethod_524("Unable to find ntdll.dll in the specified process."));
				}
				IntPtr intptr_ = smethod_221(gClass, "RtlAddFunctionTable", bool_0: false);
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
						return smethod_127(class89_0, smethod_624("RtlAddFunctionTable returned NULL."));
					}
				}
				catch (Exception exception_)
				{
					return smethod_127(class89_0, (Exception)smethod_738("Unable to add function table.", exception_));
				}
				try
				{
					Class92 class92_ = new Class92(class89_0.method_19());
					IntPtr intptr_2 = class172_0.method_2();
					ulong ulong_ = class172_0.method_0().method_6().method_3()
						.imethod_29();
					if (!smethod_403(bool_, ulong_, class92_, intptr_2))
					{
						return smethod_127(class89_0, smethod_624("AddVectoredExceptionHandler returned NULL."));
					}
					return true;
				}
				catch (Exception exception_2)
				{
					return smethod_127(class89_0, smethod_525("Unable to create VEH for exception handling.", exception_2));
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
					return smethod_127(class89_0, smethod_525("Unable to create VEH for exception handling.", exception_3));
				}
			}
			return true;
		}
		return class89_0.method_40();
	}

	internal static uint smethod_417(Class113 class113_0)
	{
		return class113_0.method_21<uint>(3);
	}

	internal static string smethod_418()
	{
		StringBuilder stringBuilder = smethod_599();
		int num = smethod_453(ManagedPayloadWrapperBuilder.Random, 5, 30);
		for (int i = 0; i < num; i++)
		{
			smethod_534(stringBuilder, (smethod_443(ManagedPayloadWrapperBuilder.Random, 2) == 1) ? char.ToUpper(smethod_641("abcdefghijklmnopqrstuvwxyz0123456789", smethod_443(ManagedPayloadWrapperBuilder.Random, smethod_640("abcdefghijklmnopqrstuvwxyz0123456789")))) : smethod_641("abcdefghijklmnopqrstuvwxyz0123456789", smethod_443(ManagedPayloadWrapperBuilder.Random, smethod_640("abcdefghijklmnopqrstuvwxyz0123456789"))));
		}
		return smethod_538((object)stringBuilder);
	}

	[DllImport("ntdll.dll", EntryPoint = "NtQueryInformationThread", SetLastError = true)]
	internal static extern uint NtQueryInformationThread_1(IntPtr intptr_0, Class124.ThreadInformationClass threadInformationClass, out IntPtr intptr_1, int int_0, out int int_1);

	internal static bool smethod_419(TargetProcess gclass2_0)
	{
		return !gclass2_0.method_6();
	}

	[DllImport("Kernel32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	internal static extern bool DeactivateActCtx(int int_0, IntPtr intptr_0);

	internal static string smethod_420(GClass4 gclass4_0)
	{
		StringBuilder stringBuilder_ = smethod_599();
		smethod_534(smethod_534(stringBuilder_, smethod_641("ABCDEFGHIJKLMNOPQRSTUVWXYZ", smethod_443(gclass4_0.random_0, smethod_640("ABCDEFGHIJKLMNOPQRSTUVWXYZ")))), ':');
		for (int i = 0; i < smethod_453(gclass4_0.random_0, 4, 8); i++)
		{
			smethod_537(stringBuilder_, "\\");
			for (int j = 0; j < smethod_453(gclass4_0.random_0, 4, 20); j++)
			{
				smethod_534(stringBuilder_, smethod_641("abcdefghijklmnopqrstuvwxyz0123456789", smethod_443(gclass4_0.random_0, smethod_640("abcdefghijklmnopqrstuvwxyz0123456789"))));
			}
		}
		return smethod_538((object)smethod_537(stringBuilder_, ".pdb"));
	}

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	internal static extern IntPtr CreateActCtx(ref Class124.Struct49 struct49_0);

	internal static void smethod_421(Class53 class53_0, Class63 class63_0, Class59 class59_0)
	{
		smethod_136(class53_0, Enum7.const_266, (Class56)class63_0, (Class56)class59_0);
	}

	internal static void smethod_422(MainForm gform0_0)
	{
		TargetProcess[] array;
		if (smethod_739(smethod_714((Control)gform0_0.textBox_0), ".") && (array = smethod_147(smethod_714((Control)gform0_0.textBox_0), bool_0: true)).Length != 0)
		{
			smethod_375(gform0_0, array[0]);
		}
		else
		{
			smethod_375(gform0_0, (TargetProcess)null);
		}
	}

	[DllImport("ntdll.dll")]
	internal static extern void RtlInitUnicodeString(out Class124.Struct42 struct42_0, [MarshalAs(UnmanagedType.LPWStr)] string string_0);

	internal static void smethod_423(Class47.Enum6 enum6_0, Class47 class47_0, Class59 class59_0)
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

	internal static void smethod_424(Class56.Struct10 struct10_0, Class56 class56_0)
	{
		class56_0.method_1(Class56.smethod_0<Class56.Struct10, Class56.Struct6>(struct10_0));
	}

	[DllImport("kernel32.dll", SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	internal static extern bool CloseHandle(IntPtr intptr_0);

	internal static Class59 smethod_425(IntPtr intptr_0, uint uint_0, Class63 class63_0)
	{
		Class59 @class = new Class59();
		Class52.smethod_60()(@class, class63_0, intptr_0, uint_0);
		return @class;
	}

	internal static bool smethod_426(string string_0, string string_1)
	{
		if (!smethod_629(string_0, smethod_509("msvcr", string_1), StringComparison.OrdinalIgnoreCase) && !smethod_629(string_0, smethod_509("msvcp", string_1), StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		if (smethod_586(string_0, "d.dll", StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		return smethod_586(string_0, ".dll", StringComparison.OrdinalIgnoreCase);
	}

	internal static ICryptoTransform smethod_427(bool bool_0, byte[] byte_0, byte[] byte_1)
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

	internal static bool smethod_428(Class179.Class180 class180_0)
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
	internal static extern bool VerifyVersionInfo([In] ref Class124.Struct37 struct37_0, uint uint_0, ulong ulong_0);

	internal static void smethod_429(GClass4 gclass4_0, long long_0, long long_1)
	{
		byte[] byte_ = new byte[long_1];
		smethod_646(gclass4_0.random_0, byte_);
		smethod_440(gclass4_0.class154_0.method_28(), long_0);
		smethod_520(gclass4_0.binaryWriter_0, byte_);
	}

	[DllImport("kernel32.dll")]
	internal static extern bool Wow64GetThreadContext(IntPtr intptr_0, ref Class124.Struct53 struct53_0);

	internal static int smethod_430(Class179.Stream1 stream1_0)
	{
		return smethod_741((Stream)stream1_0) | (smethod_741((Stream)stream1_0) << 8);
	}

	[DllImport("ntdll.dll")]
	internal static extern uint NtSetInformationThread(IntPtr intptr_0, Class124.ThreadInformationClass threadInformationClass, IntPtr intptr_1, int int_0);

	internal static void smethod_431(Class53 class53_0, uint uint_0)
	{
		smethod_303(4L, (object)uint_0, class53_0);
	}

	[DllImport("advapi32.dll", SetLastError = true)]
	internal static extern bool GetTokenInformation(IntPtr intptr_0, Class121.Enum16 enum16_0, out uint uint_0, uint uint_1, out uint uint_2);

	internal static string smethod_432(string string_0, string string_1, string string_2, Enum43 enum43_0, int int_0, IntPtr intptr_0)
	{
		Class169.Class170 closure8_0 = new Class169.Class170();
		string_0 = smethod_573(string_0);
		string_1 = (smethod_543(string_1) ? string.Empty : smethod_573(string_1));
		closure8_0.string_0 = smethod_542(string_0);
		if (!Class127.bool_7 && smethod_580(closure8_0.string_0, "ext-ms-"))
		{
			closure8_0.string_0 = smethod_581(closure8_0.string_0, 4);
		}
		KeyValuePair<string, List<string>> keyValuePair = Class169.dictionary_0.FirstOrDefault(new Func<KeyValuePair<string, List<string>>, bool>(closure8_0.method_0));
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
			registryKey = smethod_743(Registry.LocalMachine, "SYSTEM\\CurrentControlSet\\Control\\Session Manager\\KnownDLLs");
			if (registryKey != null)
			{
				string[] array = smethod_744(registryKey);
				foreach (string string_3 in array)
				{
					if (smethod_745(registryKey, string_3) is string text && smethod_587(text, closure8_0.string_0, StringComparison.OrdinalIgnoreCase) && smethod_745(registryKey, ((enum43_0 & Enum43.flag_4) != 0) ? "DllDirectory32" : "DllDirectory") is string string_4)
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
		string text3 = smethod_636("PATH");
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

	internal static int smethod_433(Class53 class53_0, IntPtr intptr_0, IntPtr intptr_1)
	{
		if (intptr_0 == IntPtr.Zero)
		{
			throw smethod_748("The value cannot be IntPtr.Zero.", "dst");
		}
		return (Class49.bool_0 ? Class52.smethod_26()(ref class53_0.struct18_0, intptr_0, intptr_1) : Class52.smethod_24()(ref class53_0.struct18_0, intptr_0, intptr_1)).ToInt32();
	}

	internal static string smethod_434(long long_0)
	{
		StringBuilder stringBuilder = smethod_540(255);
		StrFormatByteSize(long_0, stringBuilder, smethod_541(stringBuilder));
		return smethod_538((object)stringBuilder);
	}

	internal static IntPtr smethod_435(IntPtr intptr_0, Class53 class53_0, Class84 class84_0)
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
		GetAsmJitMemoryManager().Free(intPtr);
		smethod_114(class53_0);
		class84_0.method_16(intptr_0, array);
		return intptr_0;
	}

	internal static bool smethod_436(ref Class158 class158_0, [Out] Class5 class5_0)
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

	internal static IntPtr smethod_437(IntPtr intptr_0, int int_0)
	{
		if (Class127.bool_0)
		{
			return GetClassLongPtr(intptr_0, int_0);
		}
		return (IntPtr)GetClassLong(intptr_0, int_0);
	}

	internal static Class57 smethod_438(double double_0)
	{
		return new Class57((IntPtr)smethod_750(smethod_749(double_0), 0));
	}

	internal static BinaryReader smethod_439(Stream stream_0)
	{
		return new BinaryReader(stream_0);
	}

	internal static void smethod_440(Stream stream_0, long long_0)
	{
		stream_0.Position = long_0;
	}

	internal static uint smethod_441(BinaryReader binaryReader_0)
	{
		return binaryReader_0.ReadUInt32();
	}

	internal static long smethod_442(Stream stream_0)
	{
		return stream_0.Position;
	}

	internal static int smethod_443(Random random_0, int int_0)
	{
		return random_0.Next(int_0);
	}

	internal static void smethod_444(BinaryWriter binaryWriter_0, byte byte_0)
	{
		binaryWriter_0.Write(byte_0);
	}

	internal static byte smethod_445(BinaryReader binaryReader_0)
	{
		return binaryReader_0.ReadByte();
	}

	internal static void smethod_446(IDisposable idisposable_0)
	{
		idisposable_0.Dispose();
	}

	internal static long smethod_447(Stream stream_0)
	{
		return stream_0.Length;
	}

	internal static byte[] smethod_448(BinaryReader binaryReader_0, int int_0)
	{
		return binaryReader_0.ReadBytes(int_0);
	}

	internal static Type smethod_449(RuntimeTypeHandle runtimeTypeHandle_0)
	{
		return Type.GetTypeFromHandle(runtimeTypeHandle_0);
	}

	internal static int smethod_450(Type type_0)
	{
		return Marshal.SizeOf(type_0);
	}

	internal static string smethod_451(string string_0, string string_1, string string_2)
	{
		return string_0 + string_1 + string_2;
	}

	internal static TypeBuilder smethod_452(ModuleBuilder moduleBuilder_0, string string_0, TypeAttributes typeAttributes_0)
	{
		return moduleBuilder_0.DefineType(string_0, typeAttributes_0);
	}

	internal static int smethod_453(Random random_0, int int_0, int int_1)
	{
		return random_0.Next(int_0, int_1);
	}

	internal static MethodBuilder smethod_454(TypeBuilder typeBuilder_0, string string_0, MethodAttributes methodAttributes_0, Type type_0, Type[] type_1)
	{
		return typeBuilder_0.DefineMethod(string_0, methodAttributes_0, type_0, type_1);
	}

	internal static ILGenerator smethod_455(MethodBuilder methodBuilder_0)
	{
		return methodBuilder_0.GetILGenerator();
	}

	internal static bool smethod_456(Type type_0, Type type_1)
	{
		return type_0 != type_1;
	}

	internal static LocalBuilder smethod_457(ILGenerator ilgenerator_0, Type type_0)
	{
		return ilgenerator_0.DeclareLocal(type_0);
	}

	internal static void smethod_458(ILGenerator ilgenerator_0, OpCode opCode_0, LocalBuilder localBuilder_0)
	{
		ilgenerator_0.Emit(opCode_0, localBuilder_0);
	}

	internal static void smethod_459(ILGenerator ilgenerator_0, OpCode opCode_0, Type type_0)
	{
		ilgenerator_0.Emit(opCode_0, type_0);
	}

	internal static void smethod_460(ILGenerator ilgenerator_0, OpCode opCode_0)
	{
		ilgenerator_0.Emit(opCode_0);
	}

	internal static bool smethod_461(Type type_0, Type type_1)
	{
		return type_0 == type_1;
	}

	internal static FieldBuilder smethod_462(TypeBuilder typeBuilder_0, string string_0, Type type_0, FieldAttributes fieldAttributes_0)
	{
		return typeBuilder_0.DefineField(string_0, type_0, fieldAttributes_0);
	}

	internal static Stream smethod_463(BinaryReader binaryReader_0)
	{
		return binaryReader_0.BaseStream;
	}

	internal static ushort smethod_464(BinaryReader binaryReader_0)
	{
		return binaryReader_0.ReadUInt16();
	}

	internal static MemoryStream smethod_465()
	{
		return new MemoryStream();
	}

	internal static byte[] smethod_466(MemoryStream memoryStream_0)
	{
		return memoryStream_0.ToArray();
	}

	internal static void smethod_467(System.Windows.Forms.Timer timer_0)
	{
		timer_0.Stop();
	}

	internal static void smethod_468(Control control_0, bool bool_0)
	{
		control_0.Enabled = bool_0;
	}

	internal static DialogResult smethod_469(IWin32Window iwin32Window_0, string string_0, string string_1, MessageBoxButtons messageBoxButtons_0, MessageBoxIcon messageBoxIcon_0)
	{
		return MessageBox.Show(iwin32Window_0, string_0, string_1, messageBoxButtons_0, messageBoxIcon_0);
	}

	internal static bool smethod_470(WaitCallback waitCallback_0)
	{
		return ThreadPool.QueueUserWorkItem(waitCallback_0);
	}

	internal static int smethod_471(object object_0)
	{
		return Marshal.SizeOf(object_0);
	}

	internal static Icon smethod_472(IntPtr intptr_0)
	{
		return Icon.FromHandle(intptr_0);
	}

	internal static object smethod_473(Icon icon_0)
	{
		return icon_0.Clone();
	}

	internal static IntPtr smethod_474(int int_0)
	{
		return Marshal.AllocHGlobal(int_0);
	}

	internal static int smethod_475()
	{
		return RuntimeHelpers.OffsetToStringData;
	}

	internal static int smethod_476(string string_0)
	{
		return string_0.Length;
	}

	internal static bool smethod_477(Type type_0, Type type_1)
	{
		return type_0.IsAssignableFrom(type_1);
	}

	internal static Type smethod_478(Type type_0)
	{
		return Enum.GetUnderlyingType(type_0);
	}

	internal static InvalidOperationException smethod_479(string string_0)
	{
		return new InvalidOperationException(string_0);
	}

	internal static void smethod_480(IntPtr intptr_0)
	{
		Marshal.FreeHGlobal(intptr_0);
	}

	internal static object smethod_481(IntPtr intptr_0, Type type_0)
	{
		return Marshal.PtrToStructure(intptr_0, type_0);
	}

	internal static GroupBox smethod_482()
	{
		return new GroupBox();
	}

	internal static Button smethod_483()
	{
		return new Button();
	}

	internal static TextBox smethod_484()
	{
		return new TextBox();
	}

	internal static ComboBox smethod_485()
	{
		return new ComboBox();
	}

	internal static DataGridView smethod_486()
	{
		return new DataGridView();
	}

	internal static DataGridViewTextBoxColumn smethod_487()
	{
		return new DataGridViewTextBoxColumn();
	}

	internal static System.Windows.Forms.Label smethod_488()
	{
		return new System.Windows.Forms.Label();
	}

	internal static void smethod_489(Control control_0)
	{
		control_0.SuspendLayout();
	}

	internal static void smethod_490(ISupportInitialize isupportInitialize_0)
	{
		isupportInitialize_0.BeginInit();
	}

	internal static void smethod_491(Control control_0)
	{
		control_0.SuspendLayout();
	}

	internal static Control.ControlCollection smethod_492(Control control_0)
	{
		return control_0.Controls;
	}

	internal static void smethod_493(Control.ControlCollection controlCollection_0, Control control_0)
	{
		controlCollection_0.Add(control_0);
	}

	internal static DataGridViewRowCollection smethod_494(DataGridView dataGridView_0)
	{
		return dataGridView_0.Rows;
	}

	internal static void smethod_495(DataGridViewRowCollection dataGridViewRowCollection_0)
	{
		dataGridViewRowCollection_0.Clear();
	}

	internal static Bitmap smethod_496(int int_0, int int_1)
	{
		return new Bitmap(int_0, int_1);
	}

	internal static string smethod_497(string string_0, object object_0, object object_1)
	{
		return string.Format(string_0, object_0, object_1);
	}

	internal static int smethod_498(DataGridViewRowCollection dataGridViewRowCollection_0, object[] object_0)
	{
		return dataGridViewRowCollection_0.Add(object_0);
	}

	internal static DataGridViewRow smethod_499(DataGridViewRowCollection dataGridViewRowCollection_0, int int_0)
	{
		return dataGridViewRowCollection_0[int_0];
	}

	internal static void smethod_500(DataGridViewBand dataGridViewBand_0, object object_0)
	{
		dataGridViewBand_0.Tag = object_0;
	}

	internal static int smethod_501(DataGridViewRowCollection dataGridViewRowCollection_0)
	{
		return dataGridViewRowCollection_0.Count;
	}

	internal static void smethod_502(DataGridViewBand dataGridViewBand_0, bool bool_0)
	{
		dataGridViewBand_0.Selected = bool_0;
	}

	internal static MissingMethodException smethod_503(string string_0)
	{
		return new MissingMethodException(string_0);
	}

	internal static string smethod_504()
	{
		return Path.GetTempFileName();
	}

	internal static void smethod_505(string string_0, byte[] byte_0)
	{
		File.WriteAllBytes(string_0, byte_0);
	}

	internal static void smethod_506(string string_0)
	{
		File.Delete(string_0);
	}

	internal static AccessViolationException smethod_507(string string_0)
	{
		return new AccessViolationException(string_0);
	}

	internal static Encoding smethod_508()
	{
		return Encoding.Unicode;
	}

	internal static string smethod_509(string string_0, string string_1)
	{
		return string_0 + string_1;
	}

	internal static byte[] smethod_510(Encoding encoding_0, string string_0)
	{
		return encoding_0.GetBytes(string_0);
	}

	internal static bool smethod_511(IEnumerator ienumerator_0)
	{
		return ienumerator_0.MoveNext();
	}

	internal static FileStream smethod_512(string string_0, FileMode fileMode_0, FileAccess fileAccess_0, FileShare fileShare_0)
	{
		return new FileStream(string_0, fileMode_0, fileAccess_0, fileShare_0);
	}

	internal static MissingFieldException smethod_513(string string_0)
	{
		return new MissingFieldException(string_0);
	}

	internal static Encoding smethod_514()
	{
		return Encoding.ASCII;
	}

	internal static BinaryWriter smethod_515(Stream stream_0)
	{
		return new BinaryWriter(stream_0);
	}

	internal static void smethod_516(BinaryWriter binaryWriter_0, uint uint_0)
	{
		binaryWriter_0.Write(uint_0);
	}

	internal static char smethod_517(string string_0, int int_0)
	{
		return string_0[int_0];
	}

	internal static void smethod_518(BinaryWriter binaryWriter_0, int int_0)
	{
		binaryWriter_0.Write(int_0);
	}

	internal static int smethod_519(Random random_0)
	{
		return random_0.Next();
	}

	internal static void smethod_520(BinaryWriter binaryWriter_0, byte[] byte_0)
	{
		binaryWriter_0.Write(byte_0);
	}

	internal static DialogResult smethod_521(Form form_0)
	{
		return form_0.ShowDialog();
	}

	internal static void smethod_522(Array array_0, int int_0, Array array_1, int int_1, int int_2)
	{
		Array.Copy(array_0, int_0, array_1, int_1, int_2);
	}

	internal static string smethod_523(string string_0)
	{
		return Path.GetDirectoryName(string_0);
	}

	internal static FileNotFoundException smethod_524(string string_0)
	{
		return new FileNotFoundException(string_0);
	}

	internal static Exception smethod_525(string string_0, Exception exception_0)
	{
		return new Exception(string_0, exception_0);
	}

	internal static void smethod_526(Stream stream_0, long long_0)
	{
		stream_0.SetLength(long_0);
	}

	internal static InvalidOperationException smethod_527()
	{
		return new InvalidOperationException();
	}

	internal static StringBuilder smethod_528(string string_0)
	{
		return new StringBuilder(string_0);
	}

	internal static Assembly smethod_529(Type type_0)
	{
		return type_0.Assembly;
	}

	internal static AssemblyName smethod_530(Assembly assembly_0)
	{
		return assembly_0.GetName();
	}

	internal static Version smethod_531(AssemblyName assemblyName_0)
	{
		return assemblyName_0.Version;
	}

	internal static int smethod_532(Version version_0)
	{
		return version_0.Major;
	}

	internal static StringBuilder smethod_533(StringBuilder stringBuilder_0, int int_0)
	{
		return stringBuilder_0.Append(int_0);
	}

	internal static StringBuilder smethod_534(StringBuilder stringBuilder_0, char char_0)
	{
		return stringBuilder_0.Append(char_0);
	}

	internal static int smethod_535(Version version_0)
	{
		return version_0.Minor;
	}

	internal static int smethod_536(Version version_0)
	{
		return version_0.Build;
	}

	internal static StringBuilder smethod_537(StringBuilder stringBuilder_0, string string_0)
	{
		return stringBuilder_0.Append(string_0);
	}

	internal static string smethod_538(object object_0)
	{
		return object_0.ToString();
	}

	internal static void smethod_539(Control control_0, string string_0)
	{
		control_0.Text = string_0;
	}

	internal static StringBuilder smethod_540(int int_0)
	{
		return new StringBuilder(int_0);
	}

	internal static int smethod_541(StringBuilder stringBuilder_0)
	{
		return stringBuilder_0.Capacity;
	}

	internal static string smethod_542(string string_0)
	{
		return Path.GetFileName(string_0);
	}

	internal static bool smethod_543(string string_0)
	{
		return string.IsNullOrEmpty(string_0);
	}

	internal static DataGridViewSelectedRowCollection smethod_544(DataGridView dataGridView_0)
	{
		return dataGridView_0.SelectedRows;
	}

	internal static DataGridViewRow smethod_545(DataGridViewSelectedRowCollection dataGridViewSelectedRowCollection_0, int int_0)
	{
		return dataGridViewSelectedRowCollection_0[int_0];
	}

	internal static object smethod_546(DataGridViewBand dataGridViewBand_0)
	{
		return dataGridViewBand_0.Tag;
	}

	internal static string smethod_547(Encoding encoding_0, byte[] byte_0)
	{
		return encoding_0.GetString(byte_0);
	}

	internal static object smethod_548(ResourceManager resourceManager_0, string string_0, CultureInfo cultureInfo_0)
	{
		return resourceManager_0.GetObject(string_0, cultureInfo_0);
	}

	internal static Bitmap smethod_549(Icon icon_0)
	{
		return icon_0.ToBitmap();
	}

	internal static Graphics smethod_550(Image image_0)
	{
		return Graphics.FromImage(image_0);
	}

	internal static void smethod_551(Graphics graphics_0, InterpolationMode interpolationMode_0)
	{
		graphics_0.InterpolationMode = interpolationMode_0;
	}

	internal static int smethod_552(Image image_0)
	{
		return image_0.Width;
	}

	internal static int smethod_553(Image image_0)
	{
		return image_0.Height;
	}

	internal static void smethod_554(Graphics graphics_0, Image image_0, int int_0, int int_1, int int_2, int int_3)
	{
		graphics_0.DrawImage(image_0, int_0, int_1, int_2, int_3);
	}

	internal static UnauthorizedAccessException smethod_555(string string_0)
	{
		return new UnauthorizedAccessException(string_0);
	}

	internal static void smethod_556(Control control_0, object object_0)
	{
		control_0.Tag = object_0;
	}

	internal static void smethod_557(CheckBox checkBox_0, EventHandler eventHandler_0)
	{
		checkBox_0.CheckedChanged += eventHandler_0;
	}

	internal static object smethod_558(FieldInfo fieldInfo_0, object object_0)
	{
		return fieldInfo_0.GetValue(object_0);
	}

	internal static void smethod_559(CheckBox checkBox_0, bool bool_0)
	{
		checkBox_0.Checked = bool_0;
	}

	internal static DataGridViewCellCollection smethod_560(DataGridViewRow dataGridViewRow_0)
	{
		return dataGridViewRow_0.Cells;
	}

	internal static DataGridViewCell smethod_561(DataGridViewCellCollection dataGridViewCellCollection_0, int int_0)
	{
		return dataGridViewCellCollection_0[int_0];
	}

	internal static object smethod_562(DataGridViewCell dataGridViewCell_0)
	{
		return dataGridViewCell_0.Value;
	}

	internal static void smethod_563(DataGridViewCell dataGridViewCell_0, object object_0)
	{
		dataGridViewCell_0.Value = object_0;
	}

	internal static ComponentResourceManager smethod_564(Type type_0)
	{
		return new ComponentResourceManager(type_0);
	}

	internal static ProgressBar smethod_565()
	{
		return new ProgressBar();
	}

	internal static void smethod_566(Control control_0, bool bool_0)
	{
		control_0.AutoSize = bool_0;
	}

	internal static Font smethod_567(string string_0, float float_0)
	{
		return new Font(string_0, float_0);
	}

	internal static void smethod_568(Control control_0, Font font_0)
	{
		control_0.Font = font_0;
	}

	internal static RuntimeTypeHandle smethod_569(Type type_0)
	{
		return type_0.TypeHandle;
	}

	internal static void smethod_570(RuntimeTypeHandle runtimeTypeHandle_0)
	{
		RuntimeHelpers.RunClassConstructor(runtimeTypeHandle_0);
	}

	internal static string smethod_571(object object_0, object object_1, object object_2)
	{
		return string.Concat(object_0, object_1, object_2);
	}

	internal static string smethod_572(IntPtr intptr_0, int int_0)
	{
		return Marshal.PtrToStringUni(intptr_0, int_0);
	}

	internal static string smethod_573(string string_0)
	{
		return string_0.ToLowerInvariant();
	}

	internal static ResourceManager smethod_574(string string_0, Assembly assembly_0)
	{
		return new ResourceManager(string_0, assembly_0);
	}

	internal static bool smethod_575(object object_0, object object_1)
	{
		return object_0.Equals(object_1);
	}

	internal static bool smethod_576(string string_0, string string_1)
	{
		return string_0.EndsWith(string_1);
	}

	internal static string smethod_577(string string_0, int int_0, int int_1)
	{
		return string_0.Substring(int_0, int_1);
	}

	internal static Int64Converter smethod_578()
	{
		return new Int64Converter();
	}

	internal static object smethod_579(TypeConverter typeConverter_0, string string_0)
	{
		return typeConverter_0.ConvertFromString(string_0);
	}

	internal static bool smethod_580(string string_0, string string_1)
	{
		return string_0.StartsWith(string_1);
	}

	internal static string smethod_581(string string_0, int int_0)
	{
		return string_0.Substring(int_0);
	}

	internal static string smethod_582()
	{
		return Path.GetTempPath();
	}

	internal static string smethod_583(string string_0, string string_1, string string_2)
	{
		return string_0.Replace(string_1, string_2);
	}

	internal static string smethod_584(string string_0, string string_1)
	{
		return Path.Combine(string_0, string_1);
	}

	internal static bool smethod_585(string string_0)
	{
		return File.Exists(string_0);
	}

	internal static bool smethod_586(string string_0, string string_1, StringComparison stringComparison_0)
	{
		return string_0.EndsWith(string_1, stringComparison_0);
	}

	internal static bool smethod_587(string string_0, string string_1, StringComparison stringComparison_0)
	{
		return string_0.Equals(string_1, stringComparison_0);
	}

	internal static ObjectDisposedException smethod_588(string string_0, string string_1)
	{
		return new ObjectDisposedException(string_0, string_1);
	}

	internal static object smethod_589(Control control_0, Delegate delegate_0)
	{
		return control_0.Invoke(delegate_0);
	}

	internal static void smethod_590(BinaryWriter binaryWriter_0, ushort ushort_0)
	{
		binaryWriter_0.Write(ushort_0);
	}

	internal static ulong smethod_591(BinaryReader binaryReader_0)
	{
		return binaryReader_0.ReadUInt64();
	}

	internal static void smethod_592(BinaryWriter binaryWriter_0, ulong ulong_0)
	{
		binaryWriter_0.Write(ulong_0);
	}

	internal static int smethod_593(int int_0, int int_1)
	{
		return Math.Min(int_0, int_1);
	}

	internal static void smethod_594(object object_0)
	{
		Monitor.Enter(object_0);
	}

	internal static void smethod_595(object object_0)
	{
		Monitor.Exit(object_0);
	}

	internal static string smethod_596(string[] string_0)
	{
		return string.Concat(string_0);
	}

	internal static void smethod_597(Array array_0)
	{
		Array.Reverse(array_0);
	}

	internal static string smethod_598(string string_0, int int_0, string string_1)
	{
		return string_0.Insert(int_0, string_1);
	}

	internal static StringBuilder smethod_599()
	{
		return new StringBuilder();
	}

	#if !MODDED
	internal static bool smethod_600()
	{
		return NetworkInterface.GetIsNetworkAvailable();
	}

	internal static string smethod_601(WebClient webClient_0, string string_0)
	{
		return webClient_0.DownloadString(string_0);
	}
	#endif

	internal static Assembly smethod_602()
	{
		return Assembly.GetExecutingAssembly();
	}

	internal static bool smethod_603(string string_0, string string_1)
	{
		return string_0 != string_1;
	}

	internal static bool smethod_604(string string_0, string string_1)
	{
		return string_0 == string_1;
	}

	internal static int smethod_605(byte[] byte_0, int int_0)
	{
		return BitConverter.ToInt32(byte_0, int_0);
	}

	internal static DESCryptoServiceProvider smethod_606()
	{
		return new DESCryptoServiceProvider();
	}

	internal static ICryptoTransform smethod_607(SymmetricAlgorithm symmetricAlgorithm_0, byte[] byte_0, byte[] byte_1)
	{
		return symmetricAlgorithm_0.CreateEncryptor(byte_0, byte_1);
	}

	internal static ICryptoTransform smethod_608(SymmetricAlgorithm symmetricAlgorithm_0, byte[] byte_0, byte[] byte_1)
	{
		return symmetricAlgorithm_0.CreateDecryptor(byte_0, byte_1);
	}

	internal static string smethod_609(string string_0, object object_0)
	{
		return string.Format(string_0, object_0);
	}

	internal static IntPtr smethod_610(IntPtr intptr_0)
	{
		return Marshal.ReadIntPtr(intptr_0);
	}

	internal static IntPtr smethod_611(IntPtr intptr_0, int int_0)
	{
		return Marshal.ReadIntPtr(intptr_0, int_0);
	}

	internal static void smethod_612(IntPtr intptr_0, byte[] byte_0, int int_0, int int_1)
	{
		Marshal.Copy(intptr_0, byte_0, int_0, int_1);
	}

	internal static Delegate smethod_613(IntPtr intptr_0, Type type_0)
	{
		return Marshal.GetDelegateForFunctionPointer(intptr_0, type_0);
	}

	internal static void smethod_614(Array array_0, byte[] byte_0)
	{
		Buffer.BlockCopy(byte_0, 0, array_0, 0, byte_0.Length);
	}

	internal static IAsyncResult smethod_615(Control control_0, Delegate delegate_0)
	{
		return control_0.BeginInvoke(delegate_0);
	}

	internal static void smethod_616(int int_0)
	{
		Thread.Sleep(int_0);
	}

	internal static Win32Exception smethod_617(int int_0)
	{
		return new Win32Exception(int_0);
	}

	internal static string smethod_618(Exception exception_0)
	{
		return exception_0.Message;
	}

	internal static string smethod_619(string string_0)
	{
		return Path.GetFileNameWithoutExtension(string_0);
	}

	internal static string smethod_620(string string_0)
	{
		return Path.GetExtension(string_0);
	}

	internal static string smethod_621(object[] object_0)
	{
		return string.Concat(object_0);
	}

	internal static void smethod_622(string string_0, string string_1)
	{
		File.Copy(string_0, string_1);
	}

	internal static object smethod_623(Type type_0, object[] object_0)
	{
		return Activator.CreateInstance(type_0, object_0);
	}

	internal static Exception smethod_624(string string_0)
	{
		return new Exception(string_0);
	}

	internal static FileVersionInfo smethod_625(string string_0)
	{
		return FileVersionInfo.GetVersionInfo(string_0);
	}

	internal static string smethod_626(FileVersionInfo fileVersionInfo_0)
	{
		return fileVersionInfo_0.CompanyName;
	}

	internal static CheckBox smethod_627()
	{
		return new CheckBox();
	}

	internal static bool smethod_628(CheckBox checkBox_0)
	{
		return checkBox_0.Checked;
	}

	internal static bool smethod_629(string string_0, string string_1, StringComparison stringComparison_0)
	{
		return string_0.StartsWith(string_1, stringComparison_0);
	}

	#if !MODDED
	internal static Process smethod_630(string string_0)
	{
		return Process.Start(string_0);
	}
	#endif

	internal static bool smethod_631(Type type_0, Type type_1)
	{
		return type_0.IsSubclassOf(type_1);
	}

	internal static ArgumentOutOfRangeException smethod_632()
	{
		return new ArgumentOutOfRangeException();
	}

	internal static void smethod_633(ListControl listControl_0, int int_0)
	{
		listControl_0.SelectedIndex = int_0;
	}

	internal static void smethod_634(Control control_0, Color color_0)
	{
		control_0.BackColor = color_0;
	}

	internal static void smethod_635(NumericUpDown numericUpDown_0, decimal decimal_0)
	{
		numericUpDown_0.Value = decimal_0;
	}

	internal static string smethod_636(string string_0)
	{
		return Environment.GetEnvironmentVariable(string_0);
	}

	internal static WindowsIdentity smethod_637()
	{
		return WindowsIdentity.GetCurrent();
	}

	internal static WindowsPrincipal smethod_638(WindowsIdentity windowsIdentity_0)
	{
		return new WindowsPrincipal(windowsIdentity_0);
	}

	internal static bool smethod_639(WindowsPrincipal windowsPrincipal_0, WindowsBuiltInRole windowsBuiltInRole_0)
	{
		return windowsPrincipal_0.IsInRole(windowsBuiltInRole_0);
	}

	internal static int smethod_640(string string_0)
	{
		return string_0.Length;
	}

	internal static char smethod_641(string string_0, int int_0)
	{
		return string_0[int_0];
	}

	internal static DynamicMethod smethod_642(string string_0, Type type_0, Type[] type_1, Type type_2)
	{
		return new DynamicMethod(string_0, type_0, type_1, type_2);
	}

	internal static ILGenerator smethod_643(DynamicMethod dynamicMethod_0)
	{
		return dynamicMethod_0.GetILGenerator();
	}

	internal static void smethod_644(ILGenerator ilgenerator_0, OpCode opCode_0, byte byte_0)
	{
		ilgenerator_0.Emit(opCode_0, byte_0);
	}

	internal static Delegate smethod_645(DynamicMethod dynamicMethod_0, Type type_0)
	{
		return dynamicMethod_0.CreateDelegate(type_0);
	}

	internal static void smethod_646(Random random_0, byte[] byte_0)
	{
		random_0.NextBytes(byte_0);
	}

	internal static void smethod_647(Control control_0, Color color_0)
	{
		control_0.ForeColor = color_0;
	}

	internal static short smethod_648(BinaryReader binaryReader_0)
	{
		return binaryReader_0.ReadInt16();
	}

	internal static int smethod_649(BinaryReader binaryReader_0)
	{
		return binaryReader_0.ReadInt32();
	}

	internal static SHA512 smethod_650()
	{
		return SHA512.Create();
	}

	internal static int smethod_651(HashAlgorithm hashAlgorithm_0, byte[] byte_0, int int_0, int int_1, byte[] byte_1, int int_2)
	{
		return hashAlgorithm_0.TransformBlock(byte_0, int_0, int_1, byte_1, int_2);
	}

	internal static byte[] smethod_652(HashAlgorithm hashAlgorithm_0, byte[] byte_0, int int_0, int int_1)
	{
		return hashAlgorithm_0.TransformFinalBlock(byte_0, int_0, int_1);
	}

	internal static byte[] smethod_653(HashAlgorithm hashAlgorithm_0)
	{
		return hashAlgorithm_0.Hash;
	}

	internal static NumericUpDown smethod_654()
	{
		return new NumericUpDown();
	}

	internal static Panel smethod_655()
	{
		return new Panel();
	}

	internal static ColorDialog smethod_656()
	{
		return new ColorDialog();
	}

	internal static FileStream smethod_657(string string_0)
	{
		return File.OpenWrite(string_0);
	}

	internal static PictureBox smethod_658()
	{
		return new PictureBox();
	}

	internal static LinkLabel smethod_659()
	{
		return new LinkLabel();
	}

	internal static void smethod_660(Panel panel_0, BorderStyle borderStyle_0)
	{
		panel_0.BorderStyle = borderStyle_0;
	}

	internal static string smethod_661(Assembly assembly_0)
	{
		return assembly_0.Location;
	}

	internal static Encoding smethod_662()
	{
		return Encoding.UTF8;
	}

	internal static string smethod_663(byte[] byte_0)
	{
		return Convert.ToBase64String(byte_0);
	}

	internal static char[] smethod_664(string string_0)
	{
		return string_0.ToCharArray();
	}

	internal static string smethod_665(char[] char_0)
	{
		return new string(char_0);
	}

	internal static void smethod_666(string string_0, string string_1, bool bool_0)
	{
		File.Copy(string_0, string_1, bool_0);
	}

	internal static AppDomain smethod_667()
	{
		return AppDomain.CurrentDomain;
	}

	internal static void smethod_668(AppDomain appDomain_0, ResolveEventHandler resolveEventHandler_0)
	{
		appDomain_0.AssemblyResolve += resolveEventHandler_0;
	}

	internal static int smethod_669(ListControl listControl_0)
	{
		return listControl_0.SelectedIndex;
	}

	internal static Color smethod_670(Control control_0)
	{
		return control_0.BackColor;
	}

	internal static decimal smethod_671(NumericUpDown numericUpDown_0)
	{
		return numericUpDown_0.Value;
	}

	internal static DataGridViewImageColumn smethod_672()
	{
		return new DataGridViewImageColumn();
	}

	internal static void smethod_673(DataGridView dataGridView_0, bool bool_0)
	{
		dataGridView_0.AllowUserToAddRows = bool_0;
	}

	internal static void smethod_674(DataGridView dataGridView_0, bool bool_0)
	{
		dataGridView_0.AllowUserToDeleteRows = bool_0;
	}

	internal static void smethod_675(DataGridView dataGridView_0, bool bool_0)
	{
		dataGridView_0.AllowUserToResizeColumns = bool_0;
	}

	internal static void smethod_676(DataGridView dataGridView_0, bool bool_0)
	{
		dataGridView_0.AllowUserToResizeRows = bool_0;
	}

	internal static void smethod_677(DataGridView dataGridView_0, Color color_0)
	{
		dataGridView_0.BackgroundColor = color_0;
	}

	internal static void smethod_678(DataGridView dataGridView_0, DataGridViewCellBorderStyle dataGridViewCellBorderStyle_0)
	{
		dataGridView_0.CellBorderStyle = dataGridViewCellBorderStyle_0;
	}

	internal static void smethod_679(DataGridView dataGridView_0, DataGridViewColumnHeadersHeightSizeMode dataGridViewColumnHeadersHeightSizeMode_0)
	{
		dataGridView_0.ColumnHeadersHeightSizeMode = dataGridViewColumnHeadersHeightSizeMode_0;
	}

	internal static void smethod_680(DataGridView dataGridView_0, bool bool_0)
	{
		dataGridView_0.ColumnHeadersVisible = bool_0;
	}

	internal static DataGridViewColumnCollection smethod_681(DataGridView dataGridView_0)
	{
		return dataGridView_0.Columns;
	}

	internal static void smethod_682(DataGridViewColumnCollection dataGridViewColumnCollection_0, DataGridViewColumn[] dataGridViewColumn_0)
	{
		dataGridViewColumnCollection_0.AddRange(dataGridViewColumn_0);
	}

	internal static void smethod_683(DataGridView dataGridView_0, DataGridViewEditMode dataGridViewEditMode_0)
	{
		dataGridView_0.EditMode = dataGridViewEditMode_0;
	}

	#if !MODDED
	internal static CookieCollection smethod_684(HttpWebResponse httpWebResponse_0)
	{
		return httpWebResponse_0.Cookies;
	}

	internal static void smethod_685(CookieContainer cookieContainer_0, CookieCollection cookieCollection_0)
	{
		cookieContainer_0.Add(cookieCollection_0);
	}
	#endif

	internal static ComboBox.ObjectCollection smethod_686(ComboBox comboBox_0)
	{
		return comboBox_0.Items;
	}

	internal static object smethod_687(ComboBox.ObjectCollection objectCollection_0, int int_0)
	{
		return objectCollection_0[int_0];
	}

	internal static Type smethod_688(Exception exception_0)
	{
		return exception_0.GetType();
	}

	internal static string smethod_689(Type type_0)
	{
		return type_0.FullName;
	}

	internal static string smethod_690(string string_0, string string_1, string string_2, string string_3)
	{
		return string_0 + string_1 + string_2 + string_3;
	}

	internal static Exception smethod_691(Exception exception_0)
	{
		return exception_0.InnerException;
	}

	internal static string smethod_692(string string_0)
	{
		return Path.GetFullPath(string_0);
	}

	internal static IEnumerator smethod_693(IEnumerable ienumerable_0)
	{
		return ienumerable_0.GetEnumerator();
	}

	internal static object smethod_694(IEnumerator ienumerator_0)
	{
		return ienumerator_0.Current;
	}

	internal static Exception smethod_695()
	{
		return new Exception();
	}

	internal static void smethod_696(DataGridViewCell dataGridViewCell_0, string string_0)
	{
		dataGridViewCell_0.ToolTipText = string_0;
	}

	internal static void smethod_697(Form form_0)
	{
		form_0.Close();
	}

	internal static DialogResult smethod_698(string string_0, string string_1, MessageBoxButtons messageBoxButtons_0, MessageBoxIcon messageBoxIcon_0)
	{
		return MessageBox.Show(string_0, string_1, messageBoxButtons_0, messageBoxIcon_0);
	}

	internal static void smethod_699(System.Windows.Forms.Timer timer_0)
	{
		timer_0.Start();
	}

	internal static byte[] smethod_700(string string_0)
	{
		return Convert.FromBase64String(string_0);
	}

	internal static void smethod_701(Stream stream_0, byte[] byte_0, int int_0, int int_1)
	{
		stream_0.Write(byte_0, int_0, int_1);
	}

	internal static Type smethod_702(object object_0)
	{
		return object_0.GetType();
	}

	internal static OperatingSystem smethod_703()
	{
		return Environment.OSVersion;
	}

	internal static PlatformID smethod_704(OperatingSystem operatingSystem_0)
	{
		return operatingSystem_0.Platform;
	}

	internal static IEnumerable<int> smethod_705(int int_0, int int_1)
	{
		return Enumerable.Range(int_0, int_1);
	}

	internal static Image smethod_706(Control control_0)
	{
		return control_0.BackgroundImage;
	}

	internal static void smethod_707(Control control_0, Image image_0)
	{
		control_0.BackgroundImage = image_0;
	}

	internal static void smethod_708(Image image_0)
	{
		image_0.Dispose();
	}

	internal static void smethod_709(Control control_0)
	{
		control_0.ResetText();
	}

	internal static Cursor smethod_710()
	{
		return Cursors.Default;
	}

	internal static void smethod_711(Control control_0, Cursor cursor_0)
	{
		control_0.Cursor = cursor_0;
	}

	internal static Cursor smethod_712()
	{
		return Cursors.Hand;
	}

	internal static string smethod_713(FileVersionInfo fileVersionInfo_0)
	{
		return fileVersionInfo_0.FileDescription;
	}

	internal static string smethod_714(Control control_0)
	{
		return control_0.Text;
	}

	internal static Container smethod_715()
	{
		return new Container();
	}

	internal static DataGridViewCellStyle smethod_716()
	{
		return new DataGridViewCellStyle();
	}

	internal static System.Windows.Forms.Timer smethod_717(IContainer icontainer_0)
	{
		return new System.Windows.Forms.Timer(icontainer_0);
	}

	internal static DataGridViewCheckBoxColumn smethod_718()
	{
		return new DataGridViewCheckBoxColumn();
	}

	internal static DataGridViewButtonColumn smethod_719()
	{
		return new DataGridViewButtonColumn();
	}

	internal static Assembly smethod_720()
	{
		return Assembly.GetCallingAssembly();
	}

	internal static FormatException smethod_721(string string_0)
	{
		return new FormatException(string_0);
	}

	internal static int smethod_722(Stream stream_0, byte[] byte_0, int int_0, int int_1)
	{
		return stream_0.Read(byte_0, int_0, int_1);
	}

	internal static byte[] smethod_723(ICryptoTransform icryptoTransform_0, byte[] byte_0, int int_0, int int_1)
	{
		return icryptoTransform_0.TransformFinalBlock(byte_0, int_0, int_1);
	}

	internal static void smethod_724(Stream stream_0)
	{
		stream_0.Close();
	}

	internal static TabControl smethod_725()
	{
		return new TabControl();
	}

	internal static TabPage smethod_726()
	{
		return new TabPage();
	}

	internal static void smethod_727(Control control_0, AnchorStyles anchorStyles_0)
	{
		control_0.Anchor = anchorStyles_0;
	}

	internal static Win32Exception smethod_728(string string_0)
	{
		return new Win32Exception(string_0);
	}

	internal static string smethod_729(ResolveEventArgs resolveEventArgs_0)
	{
		return resolveEventArgs_0.Name;
	}

	internal static string[] smethod_730(string string_0, char[] char_0)
	{
		return string_0.Split(char_0);
	}

	internal static int smethod_731(string string_0, char char_0)
	{
		return string_0.IndexOf(char_0);
	}

	internal static Stream smethod_732(Assembly assembly_0, string string_0)
	{
		return assembly_0.GetManifestResourceStream(string_0);
	}

	internal static Assembly smethod_733(byte[] byte_0)
	{
		return Assembly.Load(byte_0);
	}

	internal static DirectoryInfo smethod_734(string string_0)
	{
		return Directory.CreateDirectory(string_0);
	}

	internal static Assembly smethod_735(string string_0)
	{
		return Assembly.LoadFile(string_0);
	}

	internal static int smethod_736(ComboBox.ObjectCollection objectCollection_0)
	{
		return objectCollection_0.Count;
	}

	internal static byte[] smethod_737(float float_0)
	{
		return BitConverter.GetBytes(float_0);
	}

	internal static AccessViolationException smethod_738(string string_0, Exception exception_0)
	{
		return new AccessViolationException(string_0, exception_0);
	}

	internal static bool smethod_739(string string_0, string string_1)
	{
		return string_0.Contains(string_1);
	}

	internal static RijndaelManaged smethod_740()
	{
		return new RijndaelManaged();
	}

	internal static int smethod_741(Stream stream_0)
	{
		return stream_0.ReadByte();
	}

	internal static bool smethod_742(string string_0)
	{
		return Path.IsPathRooted(string_0);
	}

	internal static RegistryKey smethod_743(RegistryKey registryKey_0, string string_0)
	{
		return registryKey_0.OpenSubKey(string_0);
	}

	internal static string[] smethod_744(RegistryKey registryKey_0)
	{
		return registryKey_0.GetValueNames();
	}

	internal static object smethod_745(RegistryKey registryKey_0, string string_0)
	{
		return registryKey_0.GetValue(string_0);
	}

	internal static void smethod_746(RegistryKey registryKey_0)
	{
		registryKey_0.Close();
	}

	internal static string smethod_747()
	{
		return Environment.CurrentDirectory;
	}

	internal static ArgumentException smethod_748(string string_0, string string_1)
	{
		return new ArgumentException(string_0, string_1);
	}

	internal static byte[] smethod_749(double double_0)
	{
		return BitConverter.GetBytes(double_0);
	}

	internal static long smethod_750(byte[] byte_0, int int_0)
	{
		return BitConverter.ToInt64(byte_0, int_0);
	}
}
