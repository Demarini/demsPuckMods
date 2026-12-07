using System;
using System.Collections.Generic;
using UnityEngine;

public class PassTracker
{
	private class Pass
	{
		public PlayerSnapshot Passer;

		public bool HasLeftPasser;

		public bool IsAttemptRecorded;
	}

	private readonly MatchStatistics statistics;

	private readonly Dictionary<Puck, Pass> passes = new Dictionary<Puck, Pass>();

	private readonly List<Puck> endedPasses = new List<Puck>();

	public event Action<Puck, PlayerSnapshot> Attempted;

	public PassTracker(MatchStatistics statistics)
	{
		this.statistics = statistics;
	}

	public void Clear()
	{
		passes.Clear();
	}

	public void Update()
	{
		endedPasses.Clear();
		foreach (KeyValuePair<Puck, Pass> pass in passes)
		{
			if (pass.Value.HasLeftPasser && !KeepFollowing(pass.Key, pass.Value))
			{
				endedPasses.Add(pass.Key);
			}
		}
		for (int i = 0; i < endedPasses.Count; i++)
		{
			passes.Remove(endedPasses[i]);
		}
	}

	public void HandleRelease(Puck puck, PlayerSnapshot passer)
	{
		passes[puck] = new Pass
		{
			Passer = passer
		};
	}

	public void HandleStickTouch(Puck puck, PlayerSnapshot toucher)
	{
		if (passes.TryGetValue(puck, out var value) && !value.HasLeftPasser && value.Passer.SteamId == toucher.SteamId)
		{
			passes.Remove(puck);
		}
	}

	public void HandleControlLost(Puck puck, PlayerSnapshot player, PuckControlLossReason reason)
	{
		if (reason == PuckControlLossReason.LeftReach && passes.TryGetValue(puck, out var value) && value.Passer.SteamId == player.SteamId)
		{
			value.HasLeftPasser = true;
		}
	}

	public void HandleControlGained(Puck puck, PlayerSnapshot controller)
	{
		if (passes.Remove(puck, out var value) && IsTeammate(value, controller))
		{
			Complete(puck, value);
		}
	}

	public void HandleGoal(Puck puck, PlayerSnapshot? scorer)
	{
		if (passes.Remove(puck, out var value) && scorer.HasValue)
		{
			PlayerSnapshot valueOrDefault = scorer.GetValueOrDefault();
			if (IsTeammate(value, valueOrDefault))
			{
				Complete(puck, value);
			}
		}
	}

	public void Forget(Puck puck)
	{
		passes.Remove(puck);
	}

	private bool KeepFollowing(Puck puck, Pass pass)
	{
		if (!puck || IsAtRest(puck))
		{
			return false;
		}
		if (!pass.IsAttemptRecorded && IsHeadingToTeammate(puck, pass.Passer))
		{
			RecordAttempt(puck, pass);
		}
		return true;
	}

	private static bool IsTeammate(Pass pass, PlayerSnapshot player)
	{
		if (player.Team == pass.Passer.Team)
		{
			return player.SteamId != pass.Passer.SteamId;
		}
		return false;
	}

	private static bool IsAtRest(Puck puck)
	{
		if (!puck.HasStickContact)
		{
			return puck.Rigidbody.linearVelocity.magnitude < 0.25f;
		}
		return false;
	}

	private static bool IsHeadingToTeammate(Puck puck, PlayerSnapshot passer)
	{
		Vector3 position = puck.transform.position;
		Vector3 normalized = puck.Rigidbody.linearVelocity.normalized;
		IReadOnlyList<Player> players = PlayerRegistry.GetPlayers();
		for (int i = 0; i < players.Count; i++)
		{
			Player player = players[i];
			if (player.Team == passer.Team && !(player.SteamId == passer.SteamId) && player.IsCharacterSpawned && IsInTube(player, position, normalized))
			{
				return true;
			}
		}
		return false;
	}

	private static bool IsInTube(Player teammate, Vector3 puckPosition, Vector3 direction)
	{
		StickPositioner stickPositioner = teammate.StickPositioner;
		float num = Vector3.Dot(stickPositioner.RaycastOriginPosition - puckPosition, direction);
		if (num > 0f)
		{
			return stickPositioner.IsWithinReach(puckPosition + direction * num);
		}
		return false;
	}

	private void Complete(Puck puck, Pass pass)
	{
		RecordAttempt(puck, pass);
		statistics.RecordPassCompleted(pass.Passer);
	}

	private void RecordAttempt(Puck puck, Pass pass)
	{
		if (!pass.IsAttemptRecorded)
		{
			pass.IsAttemptRecorded = true;
			statistics.RecordPassAttempted(pass.Passer);
			this.Attempted?.Invoke(puck, pass.Passer);
		}
	}
}
