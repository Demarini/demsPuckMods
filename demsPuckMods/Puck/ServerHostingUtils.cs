public static class ServerHostingUtils
{
	public static string GetServerNameError(string name)
	{
		if (string.IsNullOrWhiteSpace(name))
		{
			return "Server name is required";
		}
		if (char.IsWhiteSpace(name[0]))
		{
			return "Server name must not start with a space";
		}
		if (char.IsWhiteSpace(name[name.Length - 1]))
		{
			return "Server name must not end with a space";
		}
		if (name.Length < 3 || name.Length > 128)
		{
			return $"Server name must be {3} to {128} characters long";
		}
		if (ProfanityUtils.ContainsProfanity(name))
		{
			return "Server name is not allowed";
		}
		return null;
	}

	public static string GetPortError(string port)
	{
		if (string.IsNullOrEmpty(port))
		{
			return "Port is required";
		}
		if (!StringUtils.IsDigits(port))
		{
			return "Port may only contain digits";
		}
		int? num = StringUtils.ParseDigits(port);
		if (num.HasValue)
		{
			int valueOrDefault = num.GetValueOrDefault();
			if (valueOrDefault >= 1 && valueOrDefault <= 65535)
			{
				return null;
			}
		}
		return $"Port must be {(ushort)1} to {ushort.MaxValue}";
	}
}
