using System;

public static class UrlUtils
{
	private const string SecureWebSocketUriScheme = "wss";

	public static bool IsWebUrl(string url)
	{
		if (Uri.TryCreate(url, UriKind.Absolute, out var result))
		{
			if (!(result.Scheme == Uri.UriSchemeHttp))
			{
				return result.Scheme == Uri.UriSchemeHttps;
			}
			return true;
		}
		return false;
	}

	public static bool IsSecureUrl(string url)
	{
		if (Uri.TryCreate(url, UriKind.Absolute, out var result))
		{
			if (!(result.Scheme == Uri.UriSchemeHttps))
			{
				return result.Scheme == "wss";
			}
			return true;
		}
		return false;
	}
}
