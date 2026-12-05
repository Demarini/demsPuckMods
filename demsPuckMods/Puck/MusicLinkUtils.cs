using System;

// Token: 0x0200005B RID: 91
public static class MusicLinkUtils
{
	// Token: 0x060002A9 RID: 681 RVA: 0x0000844C File Offset: 0x0000664C
	public static MusicLinkService GetMusicLinkService(string link)
	{
		Uri uri;
		if (!Uri.TryCreate(link, UriKind.Absolute, out uri))
		{
			return MusicLinkService.Unknown;
		}
		if (uri.Scheme == "spotify")
		{
			return MusicLinkService.Spotify;
		}
		if (MusicLinkUtils.IsHostWithinDomain(uri, "soundcloud.com") || MusicLinkUtils.IsHostWithinDomain(uri, "snd.sc"))
		{
			return MusicLinkService.SoundCloud;
		}
		if (MusicLinkUtils.IsHostWithinDomain(uri, "spotify.com") || MusicLinkUtils.IsHostWithinDomain(uri, "spotify.link"))
		{
			return MusicLinkService.Spotify;
		}
		return MusicLinkService.Unknown;
	}

	// Token: 0x060002AA RID: 682 RVA: 0x000084B4 File Offset: 0x000066B4
	private static bool IsHostWithinDomain(Uri uri, string domain)
	{
		string text = uri.Host.ToLowerInvariant();
		return text == domain || text.EndsWith("." + domain, StringComparison.Ordinal);
	}

	// Token: 0x0400014F RID: 335
	private const string SpotifyUriScheme = "spotify";
}
