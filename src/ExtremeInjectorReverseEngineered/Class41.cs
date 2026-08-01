using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;

internal sealed class SortableKeyedCollection<T, U> : KeyedCollection<T, U>
{
	[CompilerGenerated]
	private sealed class Class42
	{
		public IComparer<T> icomparer_0;

		public SortableKeyedCollection<T, U> class41_0;

		internal int method_0(U gparam_0, U gparam_1)
		{
			return icomparer_0.Compare(class41_0.GetKeyForItem(gparam_0), class41_0.GetKeyForItem(gparam_1));
		}
	}

	[CompilerGenerated]
	private sealed class Class43
	{
		public Comparison<T> comparison_0;

		public SortableKeyedCollection<T, U> class41_0;

		internal int method_0(U gparam_0, U gparam_1)
		{
			return comparison_0(class41_0.GetKeyForItem(gparam_0), class41_0.GetKeyForItem(gparam_1));
		}
	}

	private const string string_0 = "Delegate passed cannot be null";

	private readonly Func<U, T> func_0;

	public SortableKeyedCollection(Func<U, T> func_1)
	{
		if (func_1 == null)
		{
			throw new ArgumentNullException("Delegate passed cannot be null");
		}
		func_0 = func_1;
	}

	public SortableKeyedCollection(Func<U, T> func_1, IEqualityComparer<T> iequalityComparer_0)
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

	public void SortByKey()
	{
		Comparer<T> @default = Comparer<T>.Default;
		SortByKey(@default);
	}

	public void SortByKey(IComparer<T> icomparer_0)
	{
		ComparisonComparer<U> icomparer_ = new ComparisonComparer<U>((U gparam_0, U gparam_1) => icomparer_0.Compare(GetKeyForItem(gparam_0), GetKeyForItem(gparam_1)));
		SortItems(icomparer_);
	}

	public void SortByKey(Comparison<T> comparison_0)
	{
		ComparisonComparer<U> icomparer_ = new ComparisonComparer<U>((U gparam_0, U gparam_1) => comparison_0(GetKeyForItem(gparam_0), GetKeyForItem(gparam_1)));
		SortItems(icomparer_);
	}

	public void SortItems()
	{
		Comparer<U> @default = Comparer<U>.Default;
		SortItems(@default);
	}

	public void SortItems(Comparison<U> comparison_0)
	{
		ComparisonComparer<U> icomparer_ = new ComparisonComparer<U>(comparison_0);
		SortItems(icomparer_);
	}

	public void SortItems(IComparer<U> icomparer_0)
	{
		if (base.Items is List<U> list)
		{
			list.Sort(icomparer_0);
		}
	}
}
