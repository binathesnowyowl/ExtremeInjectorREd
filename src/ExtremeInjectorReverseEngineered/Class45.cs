using System;
using System.Collections;
using System.Collections.Generic;

internal sealed class DictionaryEnumeratorAdapter<T, U> : IDisposable, IEnumerator, IDictionaryEnumerator
{
	private readonly IEnumerator<KeyValuePair<T, U>> ienumerator_0;

	DictionaryEntry IDictionaryEnumerator.Entry { get
		{
			KeyValuePair<T, U> current = ienumerator_0.Current;
			return new DictionaryEntry(current.Key, current.Value);
		}
	}

	object IDictionaryEnumerator.Key { get
		{
			return ienumerator_0.Current.Key;
		}
	}

	object IDictionaryEnumerator.Value { get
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

	void IDisposable.Dispose()
	{
		ienumerator_0.Dispose();
	}

	public DictionaryEnumeratorAdapter(IEnumerable<KeyValuePair<T, U>> ienumerable_0)
	{
		ienumerator_0 = ienumerable_0.GetEnumerator();
	}

	void IEnumerator.Reset()
	{
		((IEnumerator)ienumerator_0).Reset();
	}

	bool IEnumerator.MoveNext()
	{
		return ienumerator_0.MoveNext();
	}
}
