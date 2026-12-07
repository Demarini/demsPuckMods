using System;
using System.Collections.Generic;
using System.Linq;

public class LineupAbandonment
{
	private readonly record struct LineupMember(PlayerTeam Team, MatchAbandonment MatchAbandonment);

	private readonly ChatManager chatManager;

	private readonly Dictionary<string, LineupMember> steamIdLineupMemberMap = new Dictionary<string, LineupMember>();

	public event Action<string> PlayerAbandoned;

	public event Action<PlayerTeam> TeamAbandoned;

	public LineupAbandonment(ChatManager chatManager)
	{
		this.chatManager = chatManager;
	}

	public void Begin(MatchLineup lineup)
	{
		foreach (KeyValuePair<PlayerTeam, string[]> teamAssignment in lineup.TeamAssignments)
		{
			string[] value = teamAssignment.Value;
			foreach (string steamId in value)
			{
				AddLineupMember(steamId, teamAssignment.Key);
			}
		}
	}

	public void Clear()
	{
		foreach (LineupMember value in steamIdLineupMemberMap.Values)
		{
			value.MatchAbandonment.Dispose();
		}
		steamIdLineupMemberMap.Clear();
	}

	public void HandlePlayerJoined(Player player)
	{
		if (steamIdLineupMemberMap.TryGetValue(player.SteamId, out var value))
		{
			value.MatchAbandonment.Pause();
		}
	}

	public void HandlePlayerLeft(Player player)
	{
		if (steamIdLineupMemberMap.TryGetValue(player.SteamId, out var value))
		{
			MatchAbandonment matchAbandonment = value.MatchAbandonment;
			matchAbandonment.Resume();
			if (!matchAbandonment.HasAbandoned && !BroadcastForfeitWarning(value.Team))
			{
				BroadcastAbandonmentWarning(player, matchAbandonment);
			}
		}
	}

	private void AddLineupMember(string steamId, PlayerTeam team)
	{
		if (!steamIdLineupMemberMap.ContainsKey(steamId))
		{
			MatchAbandonment matchAbandonment = new MatchAbandonment(steamId, GameplayTimings.Current.MatchPlayerAbandonmentTimeoutSeconds);
			matchAbandonment.Abandoned += OnMatchAbandonmentAbandoned;
			steamIdLineupMemberMap.Add(steamId, new LineupMember(team, matchAbandonment));
		}
	}

	private MatchAbandonment[] GetTeamMatchAbandonments(PlayerTeam team)
	{
		return (from lineupMember in steamIdLineupMemberMap.Values
			where lineupMember.Team == team
			select lineupMember.MatchAbandonment).ToArray();
	}

	private void OnMatchAbandonmentAbandoned(MatchAbandonment matchAbandonment)
	{
		PlayerTeam team = steamIdLineupMemberMap[matchAbandonment.SteamId].Team;
		this.PlayerAbandoned?.Invoke(matchAbandonment.SteamId);
		if (GetTeamMatchAbandonments(team).All((MatchAbandonment m) => m.HasAbandoned))
		{
			this.TeamAbandoned?.Invoke(team);
		}
	}

	private bool BroadcastForfeitWarning(PlayerTeam team)
	{
		MatchAbandonment[] array = (from m in GetTeamMatchAbandonments(team)
			where !m.HasAbandoned
			select m).ToArray();
		if (array.Length == 0 || array.Any((MatchAbandonment m) => m.IsPaused))
		{
			return false;
		}
		int num = (int)array.Max((MatchAbandonment m) => m.RemainingSeconds);
		chatManager.Server_BroadcastChatMessage($"{PlayerUtils.WrapInTeamColor(PlayerUtils.GetNameFromTeam(team), team)} team will auto-forfeit in {num} seconds, once all of its players have received a matchmaking cooldown", "#b8b8b8");
		return true;
	}

	private void BroadcastAbandonmentWarning(Player player, MatchAbandonment matchAbandonment)
	{
		chatManager.Server_BroadcastChatMessage($"{PlayerUtils.GetColoredUsername(player)} has {(int)matchAbandonment.RemainingSeconds} seconds to reconnect before receiving a matchmaking cooldown", "#b8b8b8");
	}
}
