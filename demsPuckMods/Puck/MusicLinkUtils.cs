using System;

public static class MusicLinkUtils
{
	private const string SpotifyUriScheme = "spotify";

	public static MusicLinkService GetMusicLinkService(string link)
	{
		if (!Uri.TryCreate(link, UriKind.Absolute, out var result))
		{
			return MusicLinkService.Unknown;
		}
		if (result.Scheme == "spotify")
		{
			return MusicLinkService.Spotify;
		}
		if (IsHostWithinDomain(result, "soundcloud.com") || IsHostWithinDomain(result, "snd.sc"))
		{
			return MusicLinkService.SoundCloud;
		}
		if (IsHostWithinDomain(result, "spotify.com") || IsHostWithinDomain(result, "spotify.link"))
		{
			return MusicLinkService.Spotify;
		}
		return MusicLinkService.Unknown;
	}

	private static bool IsHostWithinDomain(Uri uri, string domain)
	{
		string text = uri.Host.ToLowerInvariant();
		if (!(text == domain))
		{
			return text.EndsWith("." + domain, StringComparison.Ordinal);
		}
		return true;
	}
}
