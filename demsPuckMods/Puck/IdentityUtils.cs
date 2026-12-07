using System;

public static class IdentityUtils
{
	public static TimeSpan GetIdentityLockRemaining(PlayerData playerData)
	{
		double? num = playerData?.usernameLockedUntil;
		if (num.HasValue)
		{
			double valueOrDefault = num.GetValueOrDefault();
			return TimeUtils.GetTimeUntil(valueOrDefault);
		}
		return TimeSpan.Zero;
	}

	public static bool IsIdentityChanged(string username, int? number, PlayerData playerData)
	{
		if (playerData != null && !(username != playerData.username))
		{
			return number != playerData.number;
		}
		return true;
	}

	public static string GetUsernameChangeError(string username, PlayerData playerData)
	{
		if (playerData != null && username == playerData.username)
		{
			return null;
		}
		return GetUsernameError(username);
	}

	public static string GetNumberChangeError(string number, PlayerData playerData)
	{
		if (playerData != null && StringUtils.ParseDigits(number) == playerData.number)
		{
			return null;
		}
		return GetNumberError(number);
	}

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
			return $"Username must be {3} to {16} characters long";
		}
		if (ProfanityUtils.ContainsProfanity(username))
		{
			return "Username is not allowed";
		}
		return null;
	}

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
		switch (StringUtils.ParseDigits(number))
		{
		default:
			return $"Number must be {0} to {99}";
		case 0:
		case 1:
		case 2:
		case 3:
		case 4:
		case 5:
		case 6:
		case 7:
		case 8:
		case 9:
		case 10:
		case 11:
		case 12:
		case 13:
		case 14:
		case 15:
		case 16:
		case 17:
		case 18:
		case 19:
		case 20:
		case 21:
		case 22:
		case 23:
		case 24:
		case 25:
		case 26:
		case 27:
		case 28:
		case 29:
		case 30:
		case 31:
		case 32:
		case 33:
		case 34:
		case 35:
		case 36:
		case 37:
		case 38:
		case 39:
		case 40:
		case 41:
		case 42:
		case 43:
		case 44:
		case 45:
		case 46:
		case 47:
		case 48:
		case 49:
		case 50:
		case 51:
		case 52:
		case 53:
		case 54:
		case 55:
		case 56:
		case 57:
		case 58:
		case 59:
		case 60:
		case 61:
		case 62:
		case 63:
		case 64:
		case 65:
		case 66:
		case 67:
		case 68:
		case 69:
		case 70:
		case 71:
		case 72:
		case 73:
		case 74:
		case 75:
		case 76:
		case 77:
		case 78:
		case 79:
		case 80:
		case 81:
		case 82:
		case 83:
		case 84:
		case 85:
		case 86:
		case 87:
		case 88:
		case 89:
		case 90:
		case 91:
		case 92:
		case 93:
		case 94:
		case 95:
		case 96:
		case 97:
		case 98:
		case 99:
			return null;
		}
	}
}
