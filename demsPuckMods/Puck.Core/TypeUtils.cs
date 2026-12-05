using System;

public static class TypeUtils
{
	private const char GENERIC_ARITY_SEPARATOR = '`';

	public static string GetReadableTypeName(Type type)
	{
		return type.Name.Split('`')[0];
	}
}
