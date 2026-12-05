using System;

// Token: 0x02000437 RID: 1079
public static class ServerHostingUtils
{
	// Token: 0x0600253A RID: 9530 RVA: 0x000661A8 File Offset: 0x000643A8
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
			return string.Format("Server name must be {0} to {1} characters long", 3, 128);
		}
		if (ProfanityUtils.ContainsProfanity(name))
		{
			return "Server name is not allowed";
		}
		return null;
	}

	// Token: 0x0600253B RID: 9531 RVA: 0x00066234 File Offset: 0x00064434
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
		if (num != null)
		{
			int valueOrDefault = num.GetValueOrDefault();
			if (valueOrDefault >= 1 && valueOrDefault <= 65535)
			{
				return null;
			}
		}
		return string.Format("Port must be {0} to {1}", 1, ushort.MaxValue);
	}
}
