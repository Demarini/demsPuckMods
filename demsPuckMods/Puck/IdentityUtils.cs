using System;

// Token: 0x02000176 RID: 374
public static class IdentityUtils
{
	// Token: 0x06000B05 RID: 2821 RVA: 0x00016874 File Offset: 0x00014A74
	public static TimeSpan GetIdentityLockRemaining(PlayerData playerData)
	{
		double? num = (playerData != null) ? playerData.usernameLockedUntil : null;
		if (num != null)
		{
			double valueOrDefault = num.GetValueOrDefault();
			return TimeUtils.GetTimeUntil(valueOrDefault);
		}
		return TimeSpan.Zero;
	}

	// Token: 0x06000B06 RID: 2822 RVA: 0x000168B8 File Offset: 0x00014AB8
	public static bool IsIdentityChanged(string username, int? number, PlayerData playerData)
	{
		if (playerData != null && !(username != playerData.username))
		{
			int? num = number;
			int number2 = playerData.number;
			return !(num.GetValueOrDefault() == number2 & num != null);
		}
		return true;
	}

	// Token: 0x06000B07 RID: 2823 RVA: 0x000168F6 File Offset: 0x00014AF6
	public static string GetUsernameChangeError(string username, PlayerData playerData)
	{
		if (playerData != null && username == playerData.username)
		{
			return null;
		}
		return IdentityUtils.GetUsernameError(username);
	}

	// Token: 0x06000B08 RID: 2824 RVA: 0x00016914 File Offset: 0x00014B14
	public static string GetNumberChangeError(string number, PlayerData playerData)
	{
		if (playerData != null)
		{
			int? num = StringUtils.ParseDigits(number);
			int number2 = playerData.number;
			if (num.GetValueOrDefault() == number2 & num != null)
			{
				return null;
			}
		}
		return IdentityUtils.GetNumberError(number);
	}

	// Token: 0x06000B09 RID: 2825 RVA: 0x00016950 File Offset: 0x00014B50
	private static string GetUsernameError(string username)
	{
		if (StringUtils.FilterStringNotLettersOrSpaces(username) != username)
		{
			return "Username may only contain letters and spaces";
		}
		if (username.StartsWith(' '))
		{
			return "Username must not start with a space";
		}
		if (username.Contains("  "))
		{
			return "Username must not contain two spaces in a row";
		}
		if (username.EndsWith(' '))
		{
			return "Username must not end with a space";
		}
		if (username.Length < 3 || username.Length > 16)
		{
			return string.Format("Username must be {0} to {1} characters long", 3, 16);
		}
		if (ProfanityUtils.ContainsProfanity(username))
		{
			return "Username is not allowed";
		}
		return null;
	}

	// Token: 0x06000B0A RID: 2826 RVA: 0x000169E0 File Offset: 0x00014BE0
	private static string GetNumberError(string number)
	{
		if (string.IsNullOrEmpty(number))
		{
			return "Number is required";
		}
		if (!StringUtils.IsDigits(number))
		{
			return "Number may only contain digits";
		}
		int? num = StringUtils.ParseDigits(number);
		if (num != null)
		{
			int valueOrDefault = num.GetValueOrDefault();
			if (valueOrDefault >= 0 && valueOrDefault <= 99)
			{
				return null;
			}
		}
		return string.Format("Number must be {0} to {1}", 0, 99);
	}
}
