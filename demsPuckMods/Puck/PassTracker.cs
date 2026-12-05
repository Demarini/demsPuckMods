using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000269 RID: 617
public class PassTracker
{
	// Token: 0x1400001F RID: 31
	// (add) Token: 0x060013B5 RID: 5045 RVA: 0x0002EA04 File Offset: 0x0002CC04
	// (remove) Token: 0x060013B6 RID: 5046 RVA: 0x0002EA3C File Offset: 0x0002CC3C
	public event Action<Puck, PlayerSnapshot> Attempted;

	// Token: 0x060013B7 RID: 5047 RVA: 0x0002EA71 File Offset: 0x0002CC71
	public PassTracker(MatchStatistics statistics)
	{
		this.statistics = statistics;
	}

	// Token: 0x060013B8 RID: 5048 RVA: 0x0002EA96 File Offset: 0x0002CC96
	public void Clear()
	{
		this.passes.Clear();
	}

	// Token: 0x060013B9 RID: 5049 RVA: 0x0002EAA4 File Offset: 0x0002CCA4
	public void Update()
	{
		this.endedPasses.Clear();
		foreach (KeyValuePair<Puck, PassTracker.Pass> keyValuePair in this.passes)
		{
			if (keyValuePair.Value.HasLeftPasser && !this.KeepFollowing(keyValuePair.Key, keyValuePair.Value))
			{
				this.endedPasses.Add(keyValuePair.Key);
			}
		}
		for (int i = 0; i < this.endedPasses.Count; i++)
		{
			this.passes.Remove(this.endedPasses[i]);
		}
	}

	// Token: 0x060013BA RID: 5050 RVA: 0x0002EB60 File Offset: 0x0002CD60
	public void HandleRelease(Puck puck, PlayerSnapshot passer)
	{
		this.passes[puck] = new PassTracker.Pass
		{
			Passer = passer
		};
	}

	// Token: 0x060013BB RID: 5051 RVA: 0x0002EB7C File Offset: 0x0002CD7C
	public void HandleStickTouch(Puck puck, PlayerSnapshot toucher)
	{
		PassTracker.Pass pass;
		if (this.passes.TryGetValue(puck, out pass) && !pass.HasLeftPasser && pass.Passer.SteamId == toucher.SteamId)
		{
			this.passes.Remove(puck);
		}
	}

	// Token: 0x060013BC RID: 5052 RVA: 0x0002EBC8 File Offset: 0x0002CDC8
	public void HandleControlLost(Puck puck, PlayerSnapshot player, PuckControlLossReason reason)
	{
		PassTracker.Pass pass;
		if (reason != PuckControlLossReason.LeftReach || !this.passes.TryGetValue(puck, out pass))
		{
			return;
		}
		if (pass.Passer.SteamId == player.SteamId)
		{
			pass.HasLeftPasser = true;
		}
	}

	// Token: 0x060013BD RID: 5053 RVA: 0x0002EC0C File Offset: 0x0002CE0C
	public void HandleControlGained(Puck puck, PlayerSnapshot controller)
	{
		PassTracker.Pass pass;
		if (this.passes.Remove(puck, out pass) && PassTracker.IsTeammate(pass, controller))
		{
			this.Complete(puck, pass);
		}
	}

	// Token: 0x060013BE RID: 5054 RVA: 0x0002EC3C File Offset: 0x0002CE3C
	public void HandleGoal(Puck puck, PlayerSnapshot? scorer)
	{
		PassTracker.Pass pass;
		if (this.passes.Remove(puck, out pass) && scorer != null)
		{
			PlayerSnapshot valueOrDefault = scorer.GetValueOrDefault();
			if (PassTracker.IsTeammate(pass, valueOrDefault))
			{
				this.Complete(puck, pass);
			}
		}
	}

	// Token: 0x060013BF RID: 5055 RVA: 0x0002EC7B File Offset: 0x0002CE7B
	public void Forget(Puck puck)
	{
		this.passes.Remove(puck);
	}

	// Token: 0x060013C0 RID: 5056 RVA: 0x0002EC8A File Offset: 0x0002CE8A
	private bool KeepFollowing(Puck puck, PassTracker.Pass pass)
	{
		if (!puck || PassTracker.IsAtRest(puck))
		{
			return false;
		}
		if (!pass.IsAttemptRecorded && PassTracker.IsHeadingToTeammate(puck, pass.Passer))
		{
			this.RecordAttempt(puck, pass);
		}
		return true;
	}

	// Token: 0x060013C1 RID: 5057 RVA: 0x0002ECBD File Offset: 0x0002CEBD
	private static bool IsTeammate(PassTracker.Pass pass, PlayerSnapshot player)
	{
		return player.Team == pass.Passer.Team && player.SteamId != pass.Passer.SteamId;
	}

	// Token: 0x060013C2 RID: 5058 RVA: 0x0002ECEC File Offset: 0x0002CEEC
	private static bool IsAtRest(Puck puck)
	{
		return !puck.HasStickContact && puck.Rigidbody.linearVelocity.magnitude < 0.25f;
	}

	// Token: 0x060013C3 RID: 5059 RVA: 0x0002ED20 File Offset: 0x0002CF20
	private static bool IsHeadingToTeammate(Puck puck, PlayerSnapshot passer)
	{
		Vector3 position = puck.transform.position;
		Vector3 normalized = puck.Rigidbody.linearVelocity.normalized;
		IReadOnlyList<Player> players = PlayerRegistry.GetPlayers(false);
		for (int i = 0; i < players.Count; i++)
		{
			Player player = players[i];
			if (player.Team == passer.Team && !(player.SteamId == passer.SteamId) && player.IsCharacterSpawned && PassTracker.IsInTube(player, position, normalized))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060013C4 RID: 5060 RVA: 0x0002EDB0 File Offset: 0x0002CFB0
	private static bool IsInTube(Player teammate, Vector3 puckPosition, Vector3 direction)
	{
		StickPositioner stickPositioner = teammate.StickPositioner;
		float num = Vector3.Dot(stickPositioner.RaycastOriginPosition - puckPosition, direction);
		return num > 0f && stickPositioner.IsWithinReach(puckPosition + direction * num);
	}

	// Token: 0x060013C5 RID: 5061 RVA: 0x0002EDF4 File Offset: 0x0002CFF4
	private void Complete(Puck puck, PassTracker.Pass pass)
	{
		this.RecordAttempt(puck, pass);
		this.statistics.RecordPassCompleted(pass.Passer);
	}

	// Token: 0x060013C6 RID: 5062 RVA: 0x0002EE0F File Offset: 0x0002D00F
	private void RecordAttempt(Puck puck, PassTracker.Pass pass)
	{
		if (pass.IsAttemptRecorded)
		{
			return;
		}
		pass.IsAttemptRecorded = true;
		this.statistics.RecordPassAttempted(pass.Passer);
		Action<Puck, PlayerSnapshot> attempted = this.Attempted;
		if (attempted == null)
		{
			return;
		}
		attempted(puck, pass.Passer);
	}

	// Token: 0x04000713 RID: 1811
	private readonly MatchStatistics statistics;

	// Token: 0x04000714 RID: 1812
	private readonly Dictionary<Puck, PassTracker.Pass> passes = new Dictionary<Puck, PassTracker.Pass>();

	// Token: 0x04000715 RID: 1813
	private readonly List<Puck> endedPasses = new List<Puck>();

	// Token: 0x0200026A RID: 618
	private class Pass
	{
		// Token: 0x04000717 RID: 1815
		public PlayerSnapshot Passer;

		// Token: 0x04000718 RID: 1816
		public bool HasLeftPasser;

		// Token: 0x04000719 RID: 1817
		public bool IsAttemptRecorded;
	}
}
