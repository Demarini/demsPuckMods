using System;
using System.Collections;
using System.IO;
using System.Threading.Tasks;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public class SongLoader : MonoBehaviour
{
	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("SongLoader");

	private Task<AudioReader> pendingOpenTask;

	public void LoadCoverTexture(Song song)
	{
		try
		{
			Texture2D texture2D = new Texture2D(2, 2);
			if (texture2D.LoadImage(File.ReadAllBytes(song.CoverFilePath), markNonReadable: true))
			{
				song.CoverTexture = texture2D;
			}
			else
			{
				Logger.Error("Failed to load cover for song " + song.Id);
			}
		}
		catch (Exception ex)
		{
			Logger.Error("Failed to load cover for song " + song.Id + ": " + ex.Message);
		}
	}

	public void CancelPendingLoad()
	{
		if (pendingOpenTask != null)
		{
			pendingOpenTask.ContinueWith(delegate(Task<AudioReader> task)
			{
				task.Result?.Dispose();
			}, TaskContinuationOptions.OnlyOnRanToCompletion);
			pendingOpenTask = null;
		}
	}

	public IEnumerator ILoadAudioClip(Song song)
	{
		Task<AudioReader> openTask = (pendingOpenTask = Task.Run(() => AudioUtils.Open(song.AudioFilePath)));
		while (!openTask.IsCompleted)
		{
			yield return null;
		}
		if (pendingOpenTask == openTask)
		{
			pendingOpenTask = null;
			AudioReader result = openTask.Result;
			song.AudioClip = AudioUtils.CreateAudioClip(song.Id, result);
			if (song.AudioClip == null)
			{
				result?.Dispose();
				Logger.Error("Failed to load audio for song " + song.Id);
			}
			else
			{
				StartCoroutine(IDecodeIntoAudioClip(result, song.AudioClip));
			}
		}
	}

	private IEnumerator IDecodeIntoAudioClip(AudioReader reader, AudioClip audioClip)
	{
		Func<AudioChunk> readChunk = reader.ReadChunk;
		while (!reader.IsComplete && audioClip != null)
		{
			Task<AudioChunk> chunkTask = Task.Run(readChunk);
			while (!chunkTask.IsCompleted)
			{
				yield return null;
			}
			if (chunkTask.IsFaulted)
			{
				Logger.Error("Failed to decode audio: " + chunkTask.Exception?.GetBaseException().Message);
				break;
			}
			if (audioClip != null && chunkTask.Result.Samples.Length != 0)
			{
				audioClip.SetData(chunkTask.Result.Samples, chunkTask.Result.SampleOffset);
			}
		}
		reader.Dispose();
	}
}
