using System;
using DG.Tweening;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

// Token: 0x02000226 RID: 550
public class MatchAbandonment
{
	// Token: 0x14000018 RID: 24
	// (add) Token: 0x06001103 RID: 4355 RVA: 0x00027100 File Offset: 0x00025300
	// (remove) Token: 0x06001104 RID: 4356 RVA: 0x00027138 File Offset: 0x00025338
	public event Action<MatchAbandonment> Abandoned;

	// Token: 0x170002D6 RID: 726
	// (get) Token: 0x06001105 RID: 4357 RVA: 0x0002716D File Offset: 0x0002536D
	public string SteamId { get; }

	// Token: 0x170002D7 RID: 727
	// (get) Token: 0x06001106 RID: 4358 RVA: 0x00027175 File Offset: 0x00025375
	public float AbandonmentTimeout { get; }

	// Token: 0x170002D8 RID: 728
	// (get) Token: 0x06001107 RID: 4359 RVA: 0x0002717D File Offset: 0x0002537D
	// (set) Token: 0x06001108 RID: 4360 RVA: 0x00027185 File Offset: 0x00025385
	public MatchAbandonmentPhase Phase { get; private set; }

	// Token: 0x170002D9 RID: 729
	// (get) Token: 0x06001109 RID: 4361 RVA: 0x0002718E File Offset: 0x0002538E
	public float RemainingSeconds
	{
		get
		{
			if (this.timeout == null || !this.timeout.IsActive())
			{
				return 0f;
			}
			return Mathf.Max(0f, this.timeout.Duration(true) - this.timeout.Elapsed(true));
		}
	}

	// Token: 0x170002DA RID: 730
	// (get) Token: 0x0600110A RID: 4362 RVA: 0x000271CE File Offset: 0x000253CE
	public bool HasAbandoned
	{
		get
		{
			return this.Phase == MatchAbandonmentPhase.Abandoned;
		}
	}

	// Token: 0x170002DB RID: 731
	// (get) Token: 0x0600110B RID: 4363 RVA: 0x000271D9 File Offset: 0x000253D9
	public bool IsPaused
	{
		get
		{
			return this.Phase == MatchAbandonmentPhase.Paused;
		}
	}

	// Token: 0x0600110C RID: 4364 RVA: 0x000271E4 File Offset: 0x000253E4
	public MatchAbandonment(string steamId, float abandonmentTimeout)
	{
		this.SteamId = steamId;
		this.AbandonmentTimeout = Mathf.Max(0f, abandonmentTimeout);
		this.Phase = MatchAbandonmentPhase.Paused;
		this.StartTimeout(this.AbandonmentTimeout);
		Tween tween = this.timeout;
		if (tween == null)
		{
			return;
		}
		tween.Pause<Tween>();
	}

	// Token: 0x0600110D RID: 4365 RVA: 0x00027234 File Offset: 0x00025434
	public void Pause()
	{
		if (this.Phase != MatchAbandonmentPhase.Running)
		{
			return;
		}
		this.Phase = MatchAbandonmentPhase.Paused;
		Tween tween = this.timeout;
		if (tween != null)
		{
			tween.Pause<Tween>();
		}
		MatchAbandonment.Logger.Info(string.Format("{0} abandonment paused with {1:F2} s of budget remaining", this.SteamId, this.RemainingSeconds));
	}

	// Token: 0x0600110E RID: 4366 RVA: 0x0002728C File Offset: 0x0002548C
	public void Resume()
	{
		if (this.Phase != MatchAbandonmentPhase.Paused)
		{
			return;
		}
		this.Phase = MatchAbandonmentPhase.Running;
		Tween tween = this.timeout;
		if (tween != null)
		{
			tween.Play<Tween>();
		}
		MatchAbandonment.Logger.Info(string.Format("{0} abandonment running with {1:F2} s of budget remaining", this.SteamId, this.RemainingSeconds));
	}

	// Token: 0x0600110F RID: 4367 RVA: 0x000272E0 File Offset: 0x000254E0
	public void Dispose()
	{
		if (this.Phase == MatchAbandonmentPhase.Disposed)
		{
			return;
		}
		this.Phase = MatchAbandonmentPhase.Disposed;
		this.KillTimeout();
		this.Abandoned = null;
	}

	// Token: 0x06001110 RID: 4368 RVA: 0x00027300 File Offset: 0x00025500
	private void StartTimeout(float duration)
	{
		this.timeout = DOVirtual.DelayedCall(duration, new TweenCallback(this.Abandon), true).SetTarget(this);
	}

	// Token: 0x06001111 RID: 4369 RVA: 0x00027321 File Offset: 0x00025521
	private void KillTimeout()
	{
		Tween tween = this.timeout;
		if (tween != null)
		{
			tween.Kill(false);
		}
		this.timeout = null;
	}

	// Token: 0x06001112 RID: 4370 RVA: 0x0002733C File Offset: 0x0002553C
	private void Abandon()
	{
		if (this.Phase != MatchAbandonmentPhase.Running)
		{
			return;
		}
		this.timeout = null;
		this.Phase = MatchAbandonmentPhase.Abandoned;
		MatchAbandonment.Logger.Info(this.SteamId + " abandoned the match");
		Action<MatchAbandonment> abandoned = this.Abandoned;
		if (abandoned == null)
		{
			return;
		}
		abandoned(this);
	}

	// Token: 0x04000616 RID: 1558
	[NoAutoStaticsCleanup]
	private static readonly global::Logger Logger = new global::Logger("MatchAbandonment");

	// Token: 0x0400061B RID: 1563
	private Tween timeout;
}
