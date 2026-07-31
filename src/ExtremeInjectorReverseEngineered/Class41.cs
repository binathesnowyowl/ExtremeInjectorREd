using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;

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
			throw new ArgumentNullException("Delegate passed cannot be null");
		}
		func_0 = func_1;
	}

	public Class41(Func<U, T> func_1, IEqualityComparer<T> iequalityComparer_0)
		: base(iequalityComparer_0)
	{
		if (func_1 == null)
		{
			throw new ArgumentNullException("Delegate passed cannot be null");
		}
		func_0 = func_1;
	}

	protected override T GetKeyForItem(U item)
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
