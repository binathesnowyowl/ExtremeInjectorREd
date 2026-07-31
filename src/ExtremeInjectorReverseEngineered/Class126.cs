using System;
using System.Security.Cryptography;

internal sealed class Class126<T> : Random where T : RandomNumberGenerator, new()
{
	private RandomNumberGenerator randomNumberGenerator_0;

	public Class126()
	{
		randomNumberGenerator_0 = new T();
	}

	public override int Next()
	{
		byte[] array = new byte[4];
		randomNumberGenerator_0.GetBytes(array);
		return BitConverter.ToInt32(array, 0) & int.MaxValue;
	}

	public override void NextBytes(byte[] buffer)
	{
		randomNumberGenerator_0.GetBytes(buffer);
	}

	public override int Next(int minValue, int maxValue)
	{
		if (maxValue < minValue)
		{
			throw new ArgumentOutOfRangeException("maxValue must be greater than or equal to minValue");
		}
		return minValue + base.Next(maxValue - minValue);
	}

	public override int Next(int maxValue)
	{
		return base.Next() % maxValue;
	}
}
