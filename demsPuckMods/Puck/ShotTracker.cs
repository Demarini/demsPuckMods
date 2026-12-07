using System.Collections.Generic;

public class ShotTracker
{
	private class Shot
	{
		public bool IsInFlight;

		public bool IsOnTarget;

		public PlayerSnapshot? PendingShooter;

		public PlayerSnapshot? Stopper;

		public bool IsStopSave;

		public PlayerSnapshot? LastStickToucher;
	}

	private readonly MatchStatistics statistics;

	private readonly Dictionary<Puck, Shot> shots = new Dictionary<Puck, Shot>();

	public ShotTracker(MatchStatistics statistics)
	{
		this.statistics = statistics;
	}

	public bool IsTracking(Puck puck)
	{
		return shots.ContainsKey(puck);
	}

	public void Clear()
	{
		shots.Clear();
	}

	public void Update()
	{
		foreach (KeyValuePair<Puck, Shot> shot in shots)
		{
			ResolveFromPuck(shot.Key, shot.Value);
		}
	}

	public void HandleTouch(Puck puck, PlayerSnapshot toucher, bool isStick)
	{
		Shot orAddShot = GetOrAddShot(puck);
		if (IsUnreleasedShotAtGoalie(puck, orAddShot, toucher))
		{
			StartShot(orAddShot, orAddShot.LastStickToucher.Value, isOnTarget: true);
		}
		ResolvePendingStop(puck, orAddShot, toucher);
		bool flag = TryStopShot(orAddShot, toucher);
		if (!flag)
		{
			ResolvePendingShot(orAddShot, toucher);
		}
		if (isStick)
		{
			orAddShot.LastStickToucher = toucher;
		}
		if (isStick || flag)
		{
			orAddShot.IsInFlight = false;
		}
	}

	public void HandleRelease(Puck puck, PuckRelease release)
	{
		if (shots.TryGetValue(puck, out var value))
		{
			if (release.Kind == PuckReleaseKind.Shot)
			{
				StartShot(value, release.Releaser, release.IsOnTarget);
			}
			else
			{
				value.IsInFlight = false;
			}
		}
	}

	public void HandlePassAttempted(Puck puck, PlayerSnapshot passer)
	{
		if (shots.TryGetValue(puck, out var value) && !value.IsOnTarget && !value.Stopper.HasValue)
		{
			PlayerSnapshot? pendingShooter = value.PendingShooter;
			if (pendingShooter.HasValue && pendingShooter.GetValueOrDefault().SteamId == passer.SteamId)
			{
				value.PendingShooter = null;
				value.IsInFlight = false;
			}
		}
	}

	public void HandleControlGained(Puck puck, PlayerSnapshot controller)
	{
		if (shots.TryGetValue(puck, out var value))
		{
			PlayerSnapshot? stopper = value.Stopper;
			if (stopper.HasValue && stopper.GetValueOrDefault().SteamId == controller.SteamId)
			{
				ConfirmStop(value);
			}
		}
	}

	public void HandleGoal(Puck puck, PlayerSnapshot? scorer)
	{
		if (shots.Remove(puck, out var value))
		{
			PlayerSnapshot? pendingShooter = value.PendingShooter;
			if (pendingShooter.HasValue)
			{
				PlayerSnapshot valueOrDefault = pendingShooter.GetValueOrDefault();
				if (valueOrDefault.Team != scorer?.Team)
				{
					statistics.RecordShotAttempt(valueOrDefault);
				}
			}
		}
		if (scorer.HasValue)
		{
			PlayerSnapshot valueOrDefault2 = scorer.GetValueOrDefault();
			statistics.RecordShotAttempt(valueOrDefault2);
			statistics.RecordShotOnGoal(valueOrDefault2);
		}
	}

	public void Resolve(Puck puck)
	{
		if (shots.Remove(puck, out var value))
		{
			ResolveUnfinishedShot(value);
		}
	}

	public void ResolveAll()
	{
		foreach (Shot value in shots.Values)
		{
			ResolveUnfinishedShot(value);
		}
		shots.Clear();
	}

	private Shot GetOrAddShot(Puck puck)
	{
		if (!shots.TryGetValue(puck, out var value))
		{
			value = new Shot();
			shots.Add(puck, value);
		}
		return value;
	}

	private void ResolveFromPuck(Puck puck, Shot shot)
	{
		PlayerSnapshot? pendingShooter = shot.PendingShooter;
		if (!pendingShooter.HasValue)
		{
			return;
		}
		PlayerSnapshot valueOrDefault = pendingShooter.GetValueOrDefault();
		if (shot.Stopper.HasValue)
		{
			if (!IsThreateningGoal(puck, valueOrDefault))
			{
				ConfirmStop(shot);
			}
		}
		else if (shot.IsInFlight)
		{
			if (!IsThreateningGoal(puck, valueOrDefault))
			{
				CommitPendingShot(shot);
			}
		}
		else if (!puck.HasStickContact)
		{
			CommitPendingShot(shot);
		}
	}

	private void StartShot(Shot shot, PlayerSnapshot shooter, bool isOnTarget)
	{
		PlayerSnapshot? pendingShooter = shot.PendingShooter;
		if (pendingShooter.HasValue && pendingShooter.GetValueOrDefault().SteamId != shooter.SteamId)
		{
			CommitPendingShot(shot);
		}
		shot.IsInFlight = true;
		shot.PendingShooter = shooter;
		shot.IsOnTarget = isOnTarget;
	}

	private void ResumeDeflectedShot(Shot shot)
	{
		shot.Stopper = null;
		StartShot(shot, shot.PendingShooter.Value, isOnTarget: true);
	}

	private void ResolvePendingStop(Puck puck, Shot shot, PlayerSnapshot toucher)
	{
		PlayerSnapshot? stopper = shot.Stopper;
		if (!stopper.HasValue)
		{
			return;
		}
		PlayerSnapshot valueOrDefault = stopper.GetValueOrDefault();
		if (!(valueOrDefault.SteamId == toucher.SteamId))
		{
			if (IsDeflectedTowardGoal(puck, shot, valueOrDefault, toucher))
			{
				ResumeDeflectedShot(shot);
			}
			else
			{
				ConfirmStop(shot);
			}
		}
	}

	private bool TryStopShot(Shot shot, PlayerSnapshot toucher)
	{
		if (shot.IsInFlight)
		{
			PlayerSnapshot? pendingShooter = shot.PendingShooter;
			if (pendingShooter.HasValue)
			{
				if (pendingShooter.GetValueOrDefault().Team == toucher.Team)
				{
					return false;
				}
				shot.Stopper = toucher;
				shot.IsStopSave = toucher.Role == PlayerRole.Goalie && shot.IsOnTarget;
				return true;
			}
		}
		return false;
	}

	private void ResolvePendingShot(Shot shot, PlayerSnapshot toucher)
	{
		if (shot.Stopper.HasValue)
		{
			return;
		}
		PlayerSnapshot? pendingShooter = shot.PendingShooter;
		if (pendingShooter.HasValue)
		{
			PlayerSnapshot valueOrDefault = pendingShooter.GetValueOrDefault();
			if (IsRedirect(shot, valueOrDefault, toucher))
			{
				shot.PendingShooter = toucher;
			}
			else if (toucher.SteamId == valueOrDefault.SteamId && shot.IsInFlight)
			{
				shot.PendingShooter = null;
			}
			else
			{
				CommitPendingShot(shot);
			}
		}
	}

	private void CommitPendingShot(Shot shot)
	{
		PlayerSnapshot? pendingShooter = shot.PendingShooter;
		if (pendingShooter.HasValue)
		{
			PlayerSnapshot valueOrDefault = pendingShooter.GetValueOrDefault();
			statistics.RecordShotAttempt(valueOrDefault);
		}
		shot.PendingShooter = null;
		shot.IsInFlight = false;
	}

	private void ConfirmStop(Shot shot)
	{
		PlayerSnapshot value = shot.Stopper.Value;
		PlayerSnapshot? pendingShooter = shot.PendingShooter;
		CommitPendingShot(shot);
		shot.Stopper = null;
		if (shot.IsStopSave)
		{
			RecordSave(pendingShooter, value);
		}
		else if (value.Role != PlayerRole.Goalie)
		{
			statistics.RecordBlockedShot(value);
		}
	}

	private void RecordSave(PlayerSnapshot? shooter, PlayerSnapshot goalie)
	{
		if (shooter.HasValue)
		{
			PlayerSnapshot valueOrDefault = shooter.GetValueOrDefault();
			statistics.RecordShotOnGoal(valueOrDefault);
		}
		statistics.RecordSave(goalie);
	}

	private void ResolveUnfinishedShot(Shot shot)
	{
		if (shot.Stopper.HasValue)
		{
			ConfirmStop(shot);
		}
		CommitPendingShot(shot);
	}

	private static bool IsUnreleasedShotAtGoalie(Puck puck, Shot shot, PlayerSnapshot toucher)
	{
		if (toucher.Role != PlayerRole.Goalie || shot.IsInFlight)
		{
			return false;
		}
		PlayerSnapshot? lastStickToucher = shot.LastStickToucher;
		if (lastStickToucher.HasValue)
		{
			PlayerSnapshot valueOrDefault = lastStickToucher.GetValueOrDefault();
			if (valueOrDefault.Team != toucher.Team)
			{
				return IsHeadingIntoGoal(puck, valueOrDefault.Team);
			}
		}
		return false;
	}

	private static bool IsDeflectedTowardGoal(Puck puck, Shot shot, PlayerSnapshot stopper, PlayerSnapshot toucher)
	{
		if (stopper.Role == PlayerRole.Goalie || toucher.Team != stopper.Team)
		{
			return false;
		}
		PlayerSnapshot? pendingShooter = shot.PendingShooter;
		if (pendingShooter.HasValue)
		{
			return IsHeadingIntoGoal(puck, pendingShooter.GetValueOrDefault().Team);
		}
		return false;
	}

	private static bool IsHeadingIntoGoal(Puck puck, PlayerTeam shootingTeam)
	{
		PuckTrajectory trajectory = puck.PredictTrajectory(puck.transform.position, puck.VelocityBeforeCollisions);
		return PuckReleaseClassifier.IsOnTarget(shootingTeam, trajectory);
	}

	private static bool IsThreateningGoal(Puck puck, PlayerSnapshot shooter)
	{
		if (!GoalMouth.TryGetAttackedBy(shooter.Team, out var mouth))
		{
			return false;
		}
		if (mouth.GetDistanceInFront(puck.transform.position) > 0f)
		{
			return mouth.GetApproachSpeed(puck.Rigidbody.linearVelocity) > 0.25f;
		}
		return false;
	}

	private static bool IsRedirect(Shot shot, PlayerSnapshot shooter, PlayerSnapshot toucher)
	{
		if (toucher.SteamId != shooter.SteamId && toucher.Team == shooter.Team)
		{
			return shot.IsInFlight;
		}
		return false;
	}
}
