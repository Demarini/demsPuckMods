using System;
using DG.Tweening;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public class MatchAbandonment
{
	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("MatchAbandonment");

	private Tween timeout;

	public string SteamId { get; }

	public float AbandonmentTimeout { get; }

	public MatchAbandonmentPhase Phase { get; private set; }

	public float RemainingSeconds
	{
		get
		{
			if (timeout == null || !timeout.IsActive())
			{
				return 0f;
			}
			return Mathf.Max(0f, timeout.Duration() - timeout.Elapsed());
		}
	}

	public bool HasAbandoned => Phase == MatchAbandonmentPhase.Abandoned;

	public bool IsPaused => Phase == MatchAbandonmentPhase.Paused;

	public event Action<MatchAbandonment> Abandoned;

	public MatchAbandonment(string steamId, float abandonmentTimeout)
	{
		SteamId = steamId;
		AbandonmentTimeout = Mathf.Max(0f, abandonmentTimeout);
		Phase = MatchAbandonmentPhase.Paused;
		StartTimeout(AbandonmentTimeout);
		timeout?.Pause();
	}

	public void Pause()
	{
		if (Phase == MatchAbandonmentPhase.Running)
		{
			Phase = MatchAbandonmentPhase.Paused;
			timeout?.Pause();
			Logger.Info($"{SteamId} abandonment paused with {RemainingSeconds:F2} s of budget remaining");
		}
	}

	public void Resume()
	{
		if (Phase == MatchAbandonmentPhase.Paused)
		{
			Phase = MatchAbandonmentPhase.Running;
			timeout?.Play();
			Logger.Info($"{SteamId} abandonment running with {RemainingSeconds:F2} s of budget remaining");
		}
	}

	public void Dispose()
	{
		if (Phase != MatchAbandonmentPhase.Disposed)
		{
			Phase = MatchAbandonmentPhase.Disposed;
			KillTimeout();
			this.Abandoned = null;
		}
	}

	private void StartTimeout(float duration)
	{
		timeout = TimeManager.Delay(duration, Abandon, Clock.App).SetTarget(this);
	}

	private void KillTimeout()
	{
		timeout?.Kill();
		timeout = null;
	}

	private void Abandon()
	{
		if (Phase == MatchAbandonmentPhase.Running)
		{
			timeout = null;
			Phase = MatchAbandonmentPhase.Abandoned;
			Logger.Info(SteamId + " abandoned the match");
			this.Abandoned?.Invoke(this);
		}
	}
}
