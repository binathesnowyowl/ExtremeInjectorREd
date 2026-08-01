using System;
using System.Collections.Generic;

internal sealed class ComparisonComparer<T> : Comparer<T>
{
	private readonly Comparison<T> comparison_0;

	public ComparisonComparer(Comparison<T> comparison_1)
	{
		if (comparison_1 == null)
		{
			throw new ArgumentNullException("comparison");
		}
		comparison_0 = comparison_1;
	}

	public override int Compare(T x, T y)
	{
		return comparison_0(x, y);
	}
}
