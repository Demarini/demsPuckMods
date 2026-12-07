using System;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public static class VideoClipManager
{
	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly HashSet<StreamingVideoPlayer> players = new HashSet<StreamingVideoPlayer>();

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static GameObject host;

	public static void Dispose()
	{
		foreach (StreamingVideoPlayer player in players)
		{
			player.Dispose();
		}
		players.Clear();
		ObjectUtils.DestroyOwned(host);
		host = null;
	}

	public static StreamingVideoPlayer Play(string streamingAssetsPath, Action<RenderTexture> prepared)
	{
		if (!host)
		{
			BuildHost();
		}
		StreamingVideoPlayer streamingVideoPlayer = new StreamingVideoPlayer(host, streamingAssetsPath, prepared);
		players.Add(streamingVideoPlayer);
		return streamingVideoPlayer;
	}

	public static void Stop(StreamingVideoPlayer player)
	{
		if (players.Remove(player))
		{
			player.Dispose();
		}
	}

	private static void BuildHost()
	{
		host = new GameObject("Video Clip Host");
		UnityEngine.Object.DontDestroyOnLoad(host);
	}
}
