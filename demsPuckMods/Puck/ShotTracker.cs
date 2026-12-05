using System;
using System.Collections.Generic;

// Token: 0x02000270 RID: 624
public class ShotTracker
{
	// Token: 0x06001416 RID: 5142 RVA: 0x0002F7BC File Offset: 0x0002D9BC
	public ShotTracker(MatchStatistics statistics)
	{
		this.statistics = statistics;
	}

	// Token: 0x06001417 RID: 5143 RVA: 0x0002F7D6 File Offset: 0x0002D9D6
	public bool IsTracking(Puck puck)
	{
		return this.shots.ContainsKey(puck);
	}

	// Token: 0x06001418 RID: 5144 RVA: 0x0002F7E4 File Offset: 0x0002D9E4
	public void Clear()
	{
		this.shots.Clear();
	}

	// Token: 0x06001419 RID: 5145 RVA: 0x0002F7F4 File Offset: 0x0002D9F4
	public void Update()
	{
		foreach (KeyValuePair<Puck, ShotTracker.Shot> keyValuePair in this.shots)
		{
			this.ResolveFromPuck(keyValuePair.Key, keyValuePair.Value);
		}
	}

	// Token: 0x0600141A RID: 5146 RVA: 0x0002F854 File Offset: 0x0002DA54
	public void HandleTouch(Puck puck, PlayerSnapshot toucher, bool isStick)
	{
		ShotTracker.Shot orAddShot = this.GetOrAddShot(puck);
		if (ShotTracker.IsUnreleasedShotAtGoalie(puck, orAddShot, toucher))
		{
			this.StartShot(orAddShot, orAddShot.LastStickToucher.Value, true);
		}
		this.ResolvePendingStop(puck, orAddShot, toucher);
		bool flag = this.TryStopShot(orAddShot, toucher);
		if (!flag)
		{
			this.ResolvePendingShot(orAddShot, toucher);
		}
		if (isStick)
		{
			orAddShot.LastStickToucher = new PlayerSnapshot?(toucher);
		}
		if (isStick || flag)
		{
			orAddShot.IsInFlight = false;
		}
	}

	// Token: 0x0600141B RID: 5147 RVA: 0x0002F8C0 File Offset: 0x0002DAC0
	public void HandleRelease(Puck puck, PuckRelease release)
	{
		ShotTracker.Shot shot;
		if (!this.shots.TryGetValue(puck, out shot))
		{
			return;
		}
		if (release.Kind == PuckReleaseKind.Shot)
		{
			this.StartShot(shot, release.Releaser, release.IsOnTarget);
			return;
		}
		shot.IsInFlight = false;
	}

	// Token: 0x0600141C RID: 5148 RVA: 0x0002F908 File Offset: 0x0002DB08
	public void HandlePassAttempted(Puck puck, PlayerSnapshot passer)
	{
		ShotTracker.Shot shot;
		if (!this.shots.TryGetValue(puck, out shot) || shot.IsOnTarget || shot.Stopper != null)
		{
			return;
		}
		PlayerSnapshot? pendingShooter = shot.PendingShooter;
		if (pendingShooter != null && pendingShooter.GetValueOrDefault().SteamId == passer.SteamId)
		{
			shot.PendingShooter = null;
			shot.IsInFlight = false;
		}
	}

	// Token: 0x0600141D RID: 5149 RVA: 0x0002F97C File Offset: 0x0002DB7C
	public void HandleControlGained(Puck puck, PlayerSnapshot controller)
	{
		ShotTracker.Shot shot;
		if (this.shots.TryGetValue(puck, out shot))
		{
			PlayerSnapshot? stopper = shot.Stopper;
			if (stopper != null)
			{
				if (stopper.GetValueOrDefault().SteamId == controller.SteamId)
				{
					this.ConfirmStop(shot);
				}
				return;
			}
		}
	}

	// Token: 0x0600141E RID: 5150 RVA: 0x0002F9D0 File Offset: 0x0002DBD0
	public void HandleGoal(Puck puck, PlayerSnapshot? scorer)
	{
		ShotTracker.Shot shot;
		if (this.shots.Remove(puck, out shot))
		{
			PlayerSnapshot? pendingShooter = shot.PendingShooter;
			if (pendingShooter != null)
			{
				PlayerSnapshot valueOrDefault = pendingShooter.GetValueOrDefault();
				PlayerTeam team = valueOrDefault.Team;
				PlayerTeam? playerTeam = (scorer != null) ? new PlayerTeam?(scorer.GetValueOrDefault().Team) : null;
				if (!(team == playerTeam.GetValueOrDefault() & playerTeam != null))
				{
					this.statistics.RecordShotAttempt(valueOrDefault);
				}
			}
		}
		if (scorer != null)
		{
			PlayerSnapshot valueOrDefault2 = scorer.GetValueOrDefault();
			this.statistics.RecordShotAttempt(valueOrDefault2);
			this.statistics.RecordShotOnGoal(valueOrDefault2);
			return;
		}
	}

	// Token: 0x0600141F RID: 5151 RVA: 0x0002FA84 File Offset: 0x0002DC84
	public void Resolve(Puck puck)
	{
		ShotTracker.Shot shot;
		if (this.shots.Remove(puck, out shot))
		{
			this.ResolveUnfinishedShot(shot);
		}
	}

	// Token: 0x06001420 RID: 5152 RVA: 0x0002FAA8 File Offset: 0x0002DCA8
	public void ResolveAll()
	{
		foreach (ShotTracker.Shot shot in this.shots.Values)
		{
			this.ResolveUnfinishedShot(shot);
		}
		this.shots.Clear();
	}

	// Token: 0x06001421 RID: 5153 RVA: 0x0002FB0C File Offset: 0x0002DD0C
	private ShotTracker.Shot GetOrAddShot(Puck puck)
	{
		ShotTracker.Shot shot;
		if (!this.shots.TryGetValue(puck, out shot))
		{
			shot = new ShotTracker.Shot();
			this.shots.Add(puck, shot);
		}
		return shot;
	}

	// Token: 0x06001422 RID: 5154 RVA: 0x0002FB40 File Offset: 0x0002DD40
	private void ResolveFromPuck(Puck puck, ShotTracker.Shot shot)
	{
		PlayerSnapshot? pendingShooter = shot.PendingShooter;
		if (pendingShooter != null)
		{
			PlayerSnapshot valueOrDefault = pendingShooter.GetValueOrDefault();
			if (shot.Stopper != null)
			{
				if (!ShotTracker.IsThreateningGoal(puck, valueOrDefault))
				{
					this.ConfirmStop(shot);
					return;
				}
			}
			else if (shot.IsInFlight)
			{
				if (!ShotTracker.IsThreateningGoal(puck, valueOrDefault))
				{
					this.CommitPendingShot(shot);
					return;
				}
			}
			else if (!puck.HasStickContact)
			{
				this.CommitPendingShot(shot);
			}
			return;
		}
	}

	// Token: 0x06001423 RID: 5155 RVA: 0x0002FBB0 File Offset: 0x0002DDB0
	private void StartShot(ShotTracker.Shot shot, PlayerSnapshot shooter, bool isOnTarget)
	{
		PlayerSnapshot? pendingShooter = shot.PendingShooter;
		if (pendingShooter != null && pendingShooter.GetValueOrDefault().SteamId != shooter.SteamId)
		{
			this.CommitPendingShot(shot);
		}
		shot.IsInFlight = true;
		shot.PendingShooter = new PlayerSnapshot?(shooter);
		shot.IsOnTarget = isOnTarget;
	}

	// Token: 0x06001424 RID: 5156 RVA: 0x0002FC0B File Offset: 0x0002DE0B
	private void ResumeDeflectedShot(ShotTracker.Shot shot)
	{
		shot.Stopper = null;
		this.StartShot(shot, shot.PendingShooter.Value, true);
	}

	// Token: 0x06001425 RID: 5157 RVA: 0x0002FC2C File Offset: 0x0002DE2C
	private void ResolvePendingStop(Puck puck, ShotTracker.Shot shot, PlayerSnapshot toucher)
	{
		PlayerSnapshot? stopper = shot.Stopper;
		if (stopper != null)
		{
			PlayerSnapshot valueOrDefault = stopper.GetValueOrDefault();
			if (!(valueOrDefault.SteamId == toucher.SteamId))
			{
				if (ShotTracker.IsDeflectedTowardGoal(puck, shot, valueOrDefault, toucher))
				{
					this.ResumeDeflectedShot(shot);
					return;
				}
				this.ConfirmStop(shot);
				return;
			}
		}
	}

	// Token: 0x06001426 RID: 5158 RVA: 0x0002FC84 File Offset: 0x0002DE84
	private bool TryStopShot(ShotTracker.Shot shot, PlayerSnapshot toucher)
	{
		if (shot.IsInFlight)
		{
			PlayerSnapshot? pendingShooter = shot.PendingShooter;
			if (pendingShooter != null)
			{
				if (pendingShooter.GetValueOrDefault().Team == toucher.Team)
				{
					return false;
				}
				shot.Stopper = new PlayerSnapshot?(toucher);
				shot.IsStopSave = (toucher.Role == PlayerRole.Goalie && shot.IsOnTarget);
				return true;
			}
		}
		return false;
	}

	// Token: 0x06001427 RID: 5159 RVA: 0x0002FCF0 File Offset: 0x0002DEF0
	private void ResolvePendingShot(ShotTracker.Shot shot, PlayerSnapshot toucher)
	{
		if (shot.Stopper == null)
		{
			PlayerSnapshot? pendingShooter = shot.PendingShooter;
			if (pendingShooter != null)
			{
				PlayerSnapshot valueOrDefault = pendingShooter.GetValueOrDefault();
				if (ShotTracker.IsRedirect(shot, valueOrDefault, toucher))
				{
					shot.PendingShooter = new PlayerSnapshot?(toucher);
					return;
				}
				if (toucher.SteamId == valueOrDefault.SteamId && shot.IsInFlight)
				{
					shot.PendingShooter = null;
					return;
				}
				this.CommitPendingShot(shot);
				return;
			}
		}
	}

	// Token: 0x06001428 RID: 5160 RVA: 0x0002FD70 File Offset: 0x0002DF70
	private void CommitPendingShot(ShotTracker.Shot shot)
	{
		PlayerSnapshot? pendingShooter = shot.PendingShooter;
		if (pendingShooter != null)
		{
			PlayerSnapshot valueOrDefault = pendingShooter.GetValueOrDefault();
			this.statistics.RecordShotAttempt(valueOrDefault);
		}
		shot.PendingShooter = null;
		shot.IsInFlight = false;
	}

	// Token: 0x06001429 RID: 5161 RVA: 0x0002FDB4 File Offset: 0x0002DFB4
	private void ConfirmStop(ShotTracker.Shot shot)
	{
		PlayerSnapshot value = shot.Stopper.Value;
		PlayerSnapshot? pendingShooter = shot.PendingShooter;
		this.CommitPendingShot(shot);
		shot.Stopper = null;
		if (shot.IsStopSave)
		{
			this.RecordSave(pendingShooter, value);
			return;
		}
		if (value.Role != PlayerRole.Goalie)
		{
			this.statistics.RecordBlockedShot(value);
		}
	}

	// Token: 0x0600142A RID: 5162 RVA: 0x0002FE10 File Offset: 0x0002E010
	private void RecordSave(PlayerSnapshot? shooter, PlayerSnapshot goalie)
	{
		if (shooter != null)
		{
			PlayerSnapshot valueOrDefault = shooter.GetValueOrDefault();
			this.statistics.RecordShotOnGoal(valueOrDefault);
		}
		this.statistics.RecordSave(goalie);
	}

	// Token: 0x0600142B RID: 5163 RVA: 0x0002FE46 File Offset: 0x0002E046
	private void ResolveUnfinishedShot(ShotTracker.Shot shot)
	{
		if (shot.Stopper != null)
		{
			this.ConfirmStop(shot);
		}
		this.CommitPendingShot(shot);
	}

	// Token: 0x0600142C RID: 5164 RVA: 0x0002FE64 File Offset: 0x0002E064
	private static bool IsUnreleasedShotAtGoalie(Puck puck, ShotTracker.Shot shot, PlayerSnapshot toucher)
	{
		if (toucher.Role != PlayerRole.Goalie || shot.IsInFlight)
		{
			return false;
		}
		PlayerSnapshot? lastStickToucher = shot.LastStickToucher;
		if (lastStickToucher != null)
		{
			PlayerSnapshot valueOrDefault = lastStickToucher.GetValueOrDefault();
			if (valueOrDefault.Team != toucher.Team)
			{
				return ShotTracker.IsHeadingIntoGoal(puck, valueOrDefault.Team);
			}
		}
		return false;
	}

	// Token: 0x0600142D RID: 5165 RVA: 0x0002FEBC File Offset: 0x0002E0BC
	private static bool IsDeflectedTowardGoal(Puck puck, ShotTracker.Shot shot, PlayerSnapshot stopper, PlayerSnapshot toucher)
	{
		if (stopper.Role == PlayerRole.Goalie || toucher.Team != stopper.Team)
		{
			return false;
		}
		PlayerSnapshot? pendingShooter = shot.PendingShooter;
		return pendingShooter != null && ShotTracker.IsHeadingIntoGoal(puck, pendingShooter.GetValueOrDefault().Team);
	}

	// Token: 0x0600142E RID: 5166 RVA: 0x0002FF0C File Offset: 0x0002E10C
	private static bool IsHeadingIntoGoal(Puck puck, PlayerTeam shootingTeam)
	{
		PuckTrajectory trajectory = puck.PredictTrajectory(puck.transform.position, puck.VelocityBeforeCollisions);
		return PuckReleaseClassifier.IsOnTarget(shootingTeam, trajectory);
	}

	// Token: 0x0600142F RID: 5167 RVA: 0x0002FF38 File Offset: 0x0002E138
	private static bool IsThreateningGoal(Puck puck, PlayerSnapshot shooter)
	{
		GoalMouth goalMouth;
		return GoalMouth.TryGetAttackedBy(shooter.Team, out goalMouth) && goalMouth.GetDistanceInFront(puck.transform.position) > 0f && goalMouth.GetApproachSpeed(puck.Rigidbody.linearVelocity) > 0.25f;
	}

	// Token: 0x06001430 RID: 5168 RVA: 0x0002FF8B File Offset: 0x0002E18B
	private static bool IsRedirect(ShotTracker.Shot shot, PlayerSnapshot shooter, PlayerSnapshot toucher)
	{
		return toucher.SteamId != shooter.SteamId && toucher.Team == shooter.Team && shot.IsInFlight;
	}

	// Token: 0x04000733 RID: 1843
	private readonly MatchStatistics statistics;

	// Token: 0x04000734 RID: 1844
	private readonly Dictionary<Puck, ShotTracker.Shot> shots = new Dictionary<Puck, ShotTracker.Shot>();

	// Token: 0x02000271 RID: 625
	private class Shot
	{
		// Token: 0x04000735 RID: 1845
		public bool IsInFlight;

		// Token: 0x04000736 RID: 1846
		public bool IsOnTarget;

		// Token: 0x04000737 RID: 1847
		public PlayerSnapshot? PendingShooter;

		// Token: 0x04000738 RID: 1848
		public PlayerSnapshot? Stopper;

		// Token: 0x04000739 RID: 1849
		public bool IsStopSave;

		// Token: 0x0400073A RID: 1850
		public PlayerSnapshot? LastStickToucher;
	}
}
