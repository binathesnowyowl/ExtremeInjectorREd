using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;

public interface Interface1<T, U> : IDictionary<T, U>, ICollection<KeyValuePair<T, U>>, IEnumerable<KeyValuePair<T, U>>, IEnumerable, IOrderedDictionary, IDictionary, ICollection
{
	new U this[int index] { get; set; }

	new U this[T key] { get; set; }

	int Int32_0 { get; }

	ICollection<T> Prop_0 { get; }

	ICollection<U> Prop_1 { get; }

	bool Boolean_0 { get; }

	void imethod_0(T key, U value);

	void imethod_1();

	void imethod_2(int index, T key, U value);

	int imethod_3(T key);

	bool imethod_4(U value);

	bool imethod_5(U value, IEqualityComparer<U> comparer);

	bool imethod_6(T key);

	KeyValuePair<T, U> imethod_7(int index);

	IEnumerator<KeyValuePair<T, U>> imethod_8();

	bool imethod_9(T key);

	void imethod_10(int index);

	bool imethod_11(T key, out U value);
}
