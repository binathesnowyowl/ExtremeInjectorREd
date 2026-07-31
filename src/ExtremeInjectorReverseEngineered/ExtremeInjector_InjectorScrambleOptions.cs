using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;

namespace ExtremeInjector
{
	[DataContract(Namespace = "")]
	internal sealed class InjectorScrambleOptions
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class ClosureCache_ExtremeInjector_InjectorScrambleOptions
		{
			public static readonly ClosureCache_ExtremeInjector_InjectorScrambleOptions CacheSlot_ExtremeInjector_InjectorScrambleOptions_9 = new ClosureCache_ExtremeInjector_InjectorScrambleOptions();

			public static Func<int, int> Delegate_ExtremeInjector_InjectorScrambleOptions_9_13_0;

			public static Func<object, bool> Delegate_ExtremeInjector_InjectorScrambleOptions_9_13_1;

			internal int Lambda_ExtremeInjector_InjectorScrambleOptions_Detect_13_0(int int_0)
			{
				return int_0;
			}

			internal bool Lambda_ExtremeInjector_InjectorScrambleOptions_Detect_13_1(object object_0)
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
						object obj = smethod_2((MemberInfo)fieldInfo, bool_0: false).FirstOrDefault((object object_0) => ClosureCache_ExtremeInjector_InjectorScrambleOptions.smethod_2(ClosureCache_ExtremeInjector_InjectorScrambleOptions.smethod_0(object_0), ClosureCache_ExtremeInjector_InjectorScrambleOptions.smethod_1(typeof(Attribute0).TypeHandle)));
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
