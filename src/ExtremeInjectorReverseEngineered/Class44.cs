using System;
using System.Collections.Generic;

internal sealed class Class44<T> : Comparer<T>
{
	private readonly Comparison<T> comparison_0;

	public Class44(Comparison<T> comparison_1)
	{
		if (comparison_1 == null)
		{
			throw new ArgumentNullException(Class178.smethod_0(4439));
		}
		comparison_0 = comparison_1;
	}

	public override int Compare(T x, T y)
	{
		return comparison_0(x, y);
	}
}
