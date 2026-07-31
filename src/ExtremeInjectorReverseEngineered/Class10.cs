using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;

internal sealed class Class10 : IMessageFilter
{
	internal struct Struct4
	{
		public int int_0;

		public int int_1;
	}

	internal enum Enum0 : uint
	{
		const_0,
		const_1,
		const_2,
		const_3
	}

	internal enum Enum1 : uint
	{
		const_0,
		const_1,
		const_2
	}

	internal enum Enum2 : uint
	{
		const_0 = 1u,
		const_1
	}

	internal struct Struct5
	{
		public uint uint_0;

		public Enum0 enum0_0;
	}

	public static Class10 class10_0 = new Class10();

	[CompilerGenerated]
	internal EventHandler<EventArgs0> eventHandler_0;

	[SpecialName]
	[CompilerGenerated]
	public void method_0(EventHandler<EventArgs0> eventHandler_1)
	{
		EventHandler<EventArgs0> eventHandler = eventHandler_0;
		EventHandler<EventArgs0> eventHandler2;
		do
		{
			eventHandler2 = eventHandler;
			EventHandler<EventArgs0> value = (EventHandler<EventArgs0>)smethod_0((Delegate)eventHandler2, (Delegate)eventHandler_1);
			eventHandler = Interlocked.CompareExchange(ref eventHandler_0, value, eventHandler2);
		}
		while ((object)eventHandler != eventHandler2);
	}

	protected Class10()
	{
		smethod_1((IMessageFilter)this);
	}

	public bool PreFilterMessage(ref Message m)
	{
		if (m.Msg == 563L)
		{
			Class171.smethod_249(this, m);
			return true;
		}
		return false;
	}

	static Delegate smethod_0(Delegate delegate_0, Delegate delegate_1)
	{
		return Delegate.Combine(delegate_0, delegate_1);
	}

	static void smethod_1(IMessageFilter imessageFilter_0)
	{
		Application.AddMessageFilter(imessageFilter_0);
	}
}
