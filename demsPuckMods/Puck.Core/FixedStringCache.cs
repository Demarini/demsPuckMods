using System;

public sealed class FixedStringCache<T> where T : unmanaged, IEquatable<T>
{
	private T source;

	private string value = string.Empty;

	public string Get(T current)
	{
		if (!current.Equals(source))
		{
			source = current;
			value = current.ToString();
		}
		return value;
	}
}
