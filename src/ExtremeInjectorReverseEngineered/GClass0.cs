using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Runtime.CompilerServices;

public sealed class SortableOrderedDictionary<T, U> : IDictionary<T, U>, ICollection<KeyValuePair<T, U>>, IEnumerable<KeyValuePair<T, U>>, Interface1<T, U>, IEnumerable, IOrderedDictionary, IDictionary, ICollection
{
	[Serializable]
	[CompilerGenerated]
	private sealed class Class38
	{
		public static readonly Class38 CacheSlot_GClass0_9 = new Class38();

		public static Func<KeyValuePair<T, U>, T> Delegate_GClass0_9_10_0;

		public static Func<KeyValuePair<T, U>, U> Delegate_GClass0_9_12_0;

		public static Func<KeyValuePair<T, U>, T> Delegate_GClass0_9_21_0;

		public static Func<KeyValuePair<T, U>, T> Delegate_GClass0_9_21_1;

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

	private SortableKeyedCollection<T, KeyValuePair<T, U>> class41_0;

	[CompilerGenerated]
	private IEqualityComparer<T> iequalityComparer_0;

	public U this[int int_0]
	{
		get
		{
			if (int_0 < 0 || int_0 >= class41_0.Count)
			{
				throw new ArgumentOutOfRangeException(string.Format("The index is outside the bounds of the dictionary: {0}", int_0));
			}
			return class41_0[int_0].Value;
		}
		set
		{
			if (int_0 < 0 || int_0 >= class41_0.Count)
			{
				throw new ArgumentOutOfRangeException(string.Format("The index is outside the bounds of the dictionary: {0}", int_0));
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
				throw new ArgumentOutOfRangeException(string.Format("The given key is not present in the dictionary: {0}", key));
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
			return ((ICollection)class41_0).Count;
		}
	}

	bool ICollection.IsSynchronized
	{
		get
		{
			return ((ICollection)class41_0).IsSynchronized;
		}
	}

	object ICollection.SyncRoot
	{
		get
		{
			return ((ICollection)class41_0).SyncRoot;
		}
	}

	public SortableOrderedDictionary()
	{
		method_0();
	}

	public SortableOrderedDictionary(IEqualityComparer<T> iequalityComparer_1)
	{
		method_0(iequalityComparer_1);
	}

	public SortableOrderedDictionary(Interface1<T, U> interface1_0)
	{
		method_0();
		IEnumerator<KeyValuePair<T, U>> enumerator = interface1_0.imethod_8();
		try
		{
			while (enumerator.MoveNext())
			{
				KeyValuePair<T, U> current = enumerator.Current;
				class41_0.Add(current);
			}
		}
		finally
		{
			if (enumerator != null)
			{
				enumerator.Dispose();
			}
		}
	}

	public SortableOrderedDictionary(Interface1<T, U> interface1_0, IEqualityComparer<T> iequalityComparer_1)
	{
		method_0(iequalityComparer_1);
		IEnumerator<KeyValuePair<T, U>> enumerator = interface1_0.imethod_8();
		try
		{
			while (enumerator.MoveNext())
			{
				KeyValuePair<T, U> current = enumerator.Current;
				class41_0.Add(current);
			}
		}
		finally
		{
			if (enumerator != null)
			{
				enumerator.Dispose();
			}
		}
	}

	private void method_0(IEqualityComparer<T> iequalityComparer_1 = null)
	{
		IEqualityComparer_0 = iequalityComparer_1;
		class41_0 = ((iequalityComparer_1 != null) ? new SortableKeyedCollection<T, KeyValuePair<T, U>>((KeyValuePair<T, U> keyValuePair_0) => keyValuePair_0.Key, iequalityComparer_1) : new SortableKeyedCollection<T, KeyValuePair<T, U>>((KeyValuePair<T, U> keyValuePair_0) => keyValuePair_0.Key));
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
			throw new ArgumentOutOfRangeException(string.Format("The index was outside the bounds of the dictionary: {0}", int_0));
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
			throw new ArgumentOutOfRangeException(string.Format("The index was outside the bounds of the dictionary: {0}", index));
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

	public void SortByKey()
	{
		class41_0.SortByKey();
	}

	public void SortByKey(IComparer<T> icomparer_0)
	{
		class41_0.SortByKey(icomparer_0);
	}

	public void SortByKey(Comparison<T> comparison_0)
	{
		class41_0.SortByKey(comparison_0);
	}

	public void SortByValue()
	{
		Comparer<U> @default = Comparer<U>.Default;
		SortByValue(@default);
	}

	public void SortByValue(IComparer<U> icomparer_0)
	{
		class41_0.SortItems((KeyValuePair<T, U> keyValuePair_0, KeyValuePair<T, U> keyValuePair_1) => icomparer_0.Compare(keyValuePair_0.Value, keyValuePair_1.Value));
	}

	public void SortByValue(Comparison<U> comparison_0)
	{
		class41_0.SortItems((KeyValuePair<T, U> keyValuePair_0, KeyValuePair<T, U> keyValuePair_1) => comparison_0(keyValuePair_0.Value, keyValuePair_1.Value));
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
		return new DictionaryEnumeratorAdapter<T, U>(this);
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
		return new DictionaryEnumeratorAdapter<T, U>(this);
	}

	void IDictionary.Remove(object key)
	{
		imethod_9((T)key);
	}

	void ICollection.CopyTo(Array array, int index)
	{
		((ICollection)class41_0).CopyTo(array, index);
	}
}
