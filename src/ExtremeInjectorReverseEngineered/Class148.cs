using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;

internal class Class148
{
	[CompilerGenerated]
	internal sealed class Class150 : IEnumerable<string>, IEnumerator<string>
	{
		internal int int_0;
		private string string_0;
		private readonly int int_1;
		private IEnumerable<Class164> ienumerable_0;
		public IEnumerable<Class164> ienumerable_1;
		private string string_1;
		public string string_2;
		private Class164 class164_0;
		internal IEnumerator<Class164> ienumerator_0;

		public Class150(int state)
		{
			int_0 = state;
			int_1 = Thread.CurrentThread.ManagedThreadId;
		}

		void IDisposable.Dispose()
		{
			int state = int_0;
			if (state != -3 && state != 1 && state != 2)
			{
				return;
			}
			try
			{
			}
			finally
			{
				Class171.smethod_43(this);
			}
		}

		bool IEnumerator.MoveNext()
		{
			try
			{
				switch (int_0)
				{
				case 0:
					int_0 = -1;
					ienumerator_0 = ienumerable_0.GetEnumerator();
					int_0 = -3;
					break;
				case 1:
				case 2:
					int_0 = -3;
					class164_0 = null;
					break;
				default:
					return false;
				}

				if (!ienumerator_0.MoveNext())
				{
					Class171.smethod_43(this);
					ienumerator_0 = null;
					return false;
				}

				class164_0 = ienumerator_0.Current;
				if (class164_0.method_7())
				{
					int separator = string_1.LastIndexOf(".dll", StringComparison.OrdinalIgnoreCase);
					if (separator != -1)
					{
						string_1 = string_1.Substring(0, separator);
					}
					string_0 = string_1 + "." + class164_0.method_2();
					int_0 = 1;
				}
				else
				{
					string_0 = class164_0.method_4();
					int_0 = 2;
				}
				return true;
			}
			catch
			{
				((IDisposable)this).Dispose();
				throw;
			}
		}

		string IEnumerator<string>.Current => string_0;

		object IEnumerator.Current => string_0;

		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		IEnumerator<string> IEnumerable<string>.GetEnumerator()
		{
			Class150 iterator;
			if (int_0 == -2 && int_1 == Thread.CurrentThread.ManagedThreadId)
			{
				int_0 = 0;
				iterator = this;
			}
			else
			{
				iterator = new Class150(0);
			}
			iterator.string_1 = string_2;
			iterator.ienumerable_0 = ienumerable_1;
			return iterator;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<string>)this).GetEnumerator();
		}
	}

	public SortableOrderedDictionary<string, List<string>> gclass0_0 = new SortableOrderedDictionary<string, List<string>>(smethod_0());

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
