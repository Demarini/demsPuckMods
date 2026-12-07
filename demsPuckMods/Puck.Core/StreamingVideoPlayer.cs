using System;
using System.IO;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Video;

public class StreamingVideoPlayer : IDisposable
{
	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("StreamingVideoPlayer");

	private readonly VideoPlayer videoPlayer;

	private readonly Action<RenderTexture> prepared;

	private RenderTexture texture;

	public StreamingVideoPlayer(GameObject host, string streamingAssetsPath, Action<RenderTexture> prepared)
	{
		this.prepared = prepared;
		videoPlayer = host.AddComponent<VideoPlayer>();
		videoPlayer.playOnAwake = false;
		videoPlayer.isLooping = true;
		videoPlayer.source = VideoSource.Url;
		videoPlayer.renderMode = VideoRenderMode.RenderTexture;
		videoPlayer.audioOutputMode = VideoAudioOutputMode.None;
		videoPlayer.url = Path.Combine(Application.streamingAssetsPath, streamingAssetsPath);
		videoPlayer.prepareCompleted += OnPrepareCompleted;
		videoPlayer.errorReceived += OnErrorReceived;
		videoPlayer.Prepare();
	}

	public void Dispose()
	{
		if ((bool)videoPlayer)
		{
			videoPlayer.prepareCompleted -= OnPrepareCompleted;
			videoPlayer.errorReceived -= OnErrorReceived;
		}
		ObjectUtils.DestroyOwned(videoPlayer);
		if ((bool)texture)
		{
			texture.Release();
		}
		ObjectUtils.DestroyOwned(texture);
		texture = null;
	}

	private void OnPrepareCompleted(VideoPlayer source)
	{
		texture = new RenderTexture((int)source.width, (int)source.height, 0)
		{
			name = "Video Clip"
		};
		texture.Create();
		source.targetTexture = texture;
		source.Play();
		prepared(texture);
	}

	private void OnErrorReceived(VideoPlayer source, string message)
	{
		Logger.Error("Video " + source.url + " failed: " + message);
	}
}
