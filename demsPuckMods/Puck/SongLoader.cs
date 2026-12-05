using System;
using System.Collections;
using System.IO;
using System.Threading.Tasks;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

// Token: 0x02000067 RID: 103
public class SongLoader : MonoBehaviour
{
	// Token: 0x06000359 RID: 857 RVA: 0x0000A9EC File Offset: 0x00008BEC
	public void LoadCoverTexture(Song song)
	{
		try
		{
			Texture2D texture2D = new Texture2D(2, 2);
			if (texture2D.LoadImage(File.ReadAllBytes(song.CoverFilePath), true))
			{
				song.CoverTexture = texture2D;
			}
			else
			{
				SongLoader.Logger.Error("Failed to load cover for song " + song.Id);
			}
		}
		catch (Exception ex)
		{
			SongLoader.Logger.Error("Failed to load cover for song " + song.Id + ": " + ex.Message);
		}
	}

	// Token: 0x0600035A RID: 858 RVA: 0x0000AA74 File Offset: 0x00008C74
	public void CancelPendingLoad()
	{
		if (this.pendingOpenTask == null)
		{
			return;
		}
		this.pendingOpenTask.ContinueWith(delegate(Task<AudioReader> task)
		{
			AudioReader result = task.Result;
			if (result == null)
			{
				return;
			}
			result.Dispose();
		}, TaskContinuationOptions.OnlyOnRanToCompletion);
		this.pendingOpenTask = null;
	}

	// Token: 0x0600035B RID: 859 RVA: 0x0000AAC1 File Offset: 0x00008CC1
	public IEnumerator ILoadAudioClip(Song song)
	{
		Task<AudioReader> openTask = Task.Run<AudioReader>(() => AudioUtils.Open(song.AudioFilePath));
		this.pendingOpenTask = openTask;
		while (!openTask.IsCompleted)
		{
			yield return null;
		}
		if (this.pendingOpenTask != openTask)
		{
			yield break;
		}
		this.pendingOpenTask = null;
		AudioReader result = openTask.Result;
		song.AudioClip = AudioUtils.CreateAudioClip(song.Id, result);
		if (song.AudioClip == null)
		{
			if (result != null)
			{
				result.Dispose();
			}
			SongLoader.Logger.Error("Failed to load audio for song " + song.Id);
			yield break;
		}
		base.StartCoroutine(this.IDecodeIntoAudioClip(result, song.AudioClip));
		yield break;
	}

	// Token: 0x0600035C RID: 860 RVA: 0x0000AAD7 File Offset: 0x00008CD7
	private IEnumerator IDecodeIntoAudioClip(AudioReader reader, AudioClip audioClip)
	{
		Func<AudioChunk> readChunk = new Func<AudioChunk>(reader.ReadChunk);
		while (!reader.IsComplete && audioClip != null)
		{
			Task<AudioChunk> chunkTask = Task.Run<AudioChunk>(readChunk);
			while (!chunkTask.IsCompleted)
			{
				yield return null;
			}
			if (chunkTask.IsFaulted)
			{
				string str = "Failed to decode audio: ";
				AggregateException exception = chunkTask.Exception;
				SongLoader.Logger.Error(str + ((exception != null) ? exception.GetBaseException().Message : null));
				break;
			}
			if (audioClip != null && chunkTask.Result.Samples.Length != 0)
			{
				audioClip.SetData(chunkTask.Result.Samples, chunkTask.Result.SampleOffset);
			}
			chunkTask = null;
		}
		reader.Dispose();
		yield break;
	}

	// Token: 0x0400019F RID: 415
	[NoAutoStaticsCleanup]
	private static readonly global::Logger Logger = new global::Logger("SongLoader");

	// Token: 0x040001A0 RID: 416
	private Task<AudioReader> pendingOpenTask;
}
