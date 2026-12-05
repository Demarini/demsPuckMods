using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000221 RID: 545
public class LineupAbandonment
{
	// Token: 0x14000016 RID: 22
	// (add) Token: 0x060010DF RID: 4319 RVA: 0x00026AD8 File Offset: 0x00024CD8
	// (remove) Token: 0x060010E0 RID: 4320 RVA: 0x00026B10 File Offset: 0x00024D10
	public event Action<string> PlayerAbandoned;

	// Token: 0x14000017 RID: 23
	// (add) Token: 0x060010E1 RID: 4321 RVA: 0x00026B48 File Offset: 0x00024D48
	// (remove) Token: 0x060010E2 RID: 4322 RVA: 0x00026B80 File Offset: 0x00024D80
	public event Action<PlayerTeam> TeamAbandoned;

	// Token: 0x060010E3 RID: 4323 RVA: 0x00026BB5 File Offset: 0x00024DB5
	public LineupAbandonment(ChatManager chatManager)
	{
		this.chatManager = chatManager;
	}

	// Token: 0x060010E4 RID: 4324 RVA: 0x00026BD0 File Offset: 0x00024DD0
	public void Begin(MatchLineup lineup)
	{
		foreach (KeyValuePair<PlayerTeam, string[]> keyValuePair in lineup.TeamAssignments)
		{
			foreach (string steamId in keyValuePair.Value)
			{
				this.AddLineupMember(steamId, keyValuePair.Key);
			}
		}
	}

	// Token: 0x060010E5 RID: 4325 RVA: 0x00026C48 File Offset: 0x00024E48
	public void Clear()
	{
		foreach (LineupAbandonment.LineupMember lineupMember in this.steamIdLineupMemberMap.Values)
		{
			lineupMember.MatchAbandonment.Dispose();
		}
		this.steamIdLineupMemberMap.Clear();
	}

	// Token: 0x060010E6 RID: 4326 RVA: 0x00026CB0 File Offset: 0x00024EB0
	public void HandlePlayerJoined(Player player)
	{
		LineupAbandonment.LineupMember lineupMember;
		if (this.steamIdLineupMemberMap.TryGetValue(player.SteamId, out lineupMember))
		{
			lineupMember.MatchAbandonment.Pause();
		}
	}

	// Token: 0x060010E7 RID: 4327 RVA: 0x00026CE0 File Offset: 0x00024EE0
	public void HandlePlayerLeft(Player player)
	{
		LineupAbandonment.LineupMember lineupMember;
		if (!this.steamIdLineupMemberMap.TryGetValue(player.SteamId, out lineupMember))
		{
			return;
		}
		MatchAbandonment matchAbandonment = lineupMember.MatchAbandonment;
		matchAbandonment.Resume();
		if (matchAbandonment.HasAbandoned)
		{
			return;
		}
		if (this.BroadcastForfeitWarning(lineupMember.Team))
		{
			return;
		}
		this.BroadcastAbandonmentWarning(player, matchAbandonment);
	}

	// Token: 0x060010E8 RID: 4328 RVA: 0x00026D34 File Offset: 0x00024F34
	private void AddLineupMember(string steamId, PlayerTeam team)
	{
		if (this.steamIdLineupMemberMap.ContainsKey(steamId))
		{
			return;
		}
		MatchAbandonment matchAbandonment = new MatchAbandonment(steamId, 120f);
		matchAbandonment.Abandoned += this.OnMatchAbandonmentAbandoned;
		this.steamIdLineupMemberMap.Add(steamId, new LineupAbandonment.LineupMember(team, matchAbandonment));
	}

	// Token: 0x060010E9 RID: 4329 RVA: 0x00026D84 File Offset: 0x00024F84
	private MatchAbandonment[] GetTeamMatchAbandonments(PlayerTeam team)
	{
		return (from lineupMember in this.steamIdLineupMemberMap.Values
		where lineupMember.Team == team
		select lineupMember.MatchAbandonment).ToArray<MatchAbandonment>();
	}

	// Token: 0x060010EA RID: 4330 RVA: 0x00026DE4 File Offset: 0x00024FE4
	private void OnMatchAbandonmentAbandoned(MatchAbandonment matchAbandonment)
	{
		PlayerTeam team = this.steamIdLineupMemberMap[matchAbandonment.SteamId].Team;
		Action<string> playerAbandoned = this.PlayerAbandoned;
		if (playerAbandoned != null)
		{
			playerAbandoned(matchAbandonment.SteamId);
		}
		if (this.GetTeamMatchAbandonments(team).All((MatchAbandonment m) => m.HasAbandoned))
		{
			Action<PlayerTeam> teamAbandoned = this.TeamAbandoned;
			if (teamAbandoned == null)
			{
				return;
			}
			teamAbandoned(team);
		}
	}

	// Token: 0x060010EB RID: 4331 RVA: 0x00026E60 File Offset: 0x00025060
	private bool BroadcastForfeitWarning(PlayerTeam team)
	{
		MatchAbandonment[] array = (from m in this.GetTeamMatchAbandonments(team)
		where !m.HasAbandoned
		select m).ToArray<MatchAbandonment>();
		if (array.Length != 0)
		{
			if (!array.Any((MatchAbandonment m) => m.IsPaused))
			{
				int num = (int)array.Max((MatchAbandonment m) => m.RemainingSeconds);
				this.chatManager.Server_BroadcastChatMessage(string.Format("{0} team will auto-forfeit in {1} seconds, once all of its players have received a matchmaking cooldown", PlayerUtils.WrapInTeamColor(PlayerUtils.GetNameFromTeam(team), team), num), "#b8b8b8");
				return true;
			}
		}
		return false;
	}

	// Token: 0x060010EC RID: 4332 RVA: 0x00026F1F File Offset: 0x0002511F
	private void BroadcastAbandonmentWarning(Player player, MatchAbandonment matchAbandonment)
	{
		this.chatManager.Server_BroadcastChatMessage(string.Format("{0} has {1} seconds to reconnect before receiving a matchmaking cooldown", PlayerUtils.GetColoredUsername(player), (int)matchAbandonment.RemainingSeconds), "#b8b8b8");
	}

	// Token: 0x04000606 RID: 1542
	private readonly ChatManager chatManager;

	// Token: 0x04000607 RID: 1543
	private readonly Dictionary<string, LineupAbandonment.LineupMember> steamIdLineupMemberMap = new Dictionary<string, LineupAbandonment.LineupMember>();

	// Token: 0x02000222 RID: 546
	private readonly struct LineupMember : IEquatable<LineupAbandonment.LineupMember>
	{
		// Token: 0x060010ED RID: 4333 RVA: 0x00026F4D File Offset: 0x0002514D
		public LineupMember(PlayerTeam Team, MatchAbandonment MatchAbandonment)
		{
			this.Team = Team;
			this.MatchAbandonment = MatchAbandonment;
		}

		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x060010EE RID: 4334 RVA: 0x00026F5D File Offset: 0x0002515D
		// (set) Token: 0x060010EF RID: 4335 RVA: 0x00026F65 File Offset: 0x00025165
		public PlayerTeam Team { get; set; }

		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x060010F0 RID: 4336 RVA: 0x00026F6E File Offset: 0x0002516E
		// (set) Token: 0x060010F1 RID: 4337 RVA: 0x00026F76 File Offset: 0x00025176
		public MatchAbandonment MatchAbandonment { get; set; }

		// Token: 0x060010F2 RID: 4338 RVA: 0x00026F80 File Offset: 0x00025180
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("LineupMember");
			stringBuilder.Append(" { ");
			if (this.PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		// Token: 0x060010F3 RID: 4339 RVA: 0x00026FCC File Offset: 0x000251CC
		[CompilerGenerated]
		private bool PrintMembers(StringBuilder builder)
		{
			builder.Append("Team = ");
			builder.Append(this.Team.ToString());
			builder.Append(", MatchAbandonment = ");
			builder.Append(this.MatchAbandonment);
			return true;
		}

		// Token: 0x060010F4 RID: 4340 RVA: 0x0002701A File Offset: 0x0002521A
		[CompilerGenerated]
		public static bool operator !=(LineupAbandonment.LineupMember left, LineupAbandonment.LineupMember right)
		{
			return !(left == right);
		}

		// Token: 0x060010F5 RID: 4341 RVA: 0x00027026 File Offset: 0x00025226
		[CompilerGenerated]
		public static bool operator ==(LineupAbandonment.LineupMember left, LineupAbandonment.LineupMember right)
		{
			return left.Equals(right);
		}

		// Token: 0x060010F6 RID: 4342 RVA: 0x00027030 File Offset: 0x00025230
		[CompilerGenerated]
		public override int GetHashCode()
		{
			return EqualityComparer<PlayerTeam>.Default.GetHashCode(this.<Team>k__BackingField) * -1521134295 + EqualityComparer<MatchAbandonment>.Default.GetHashCode(this.<MatchAbandonment>k__BackingField);
		}

		// Token: 0x060010F7 RID: 4343 RVA: 0x00027059 File Offset: 0x00025259
		[CompilerGenerated]
		public override bool Equals(object obj)
		{
			return obj is LineupAbandonment.LineupMember && this.Equals((LineupAbandonment.LineupMember)obj);
		}

		// Token: 0x060010F8 RID: 4344 RVA: 0x00027071 File Offset: 0x00025271
		[CompilerGenerated]
		public bool Equals(LineupAbandonment.LineupMember other)
		{
			return EqualityComparer<PlayerTeam>.Default.Equals(this.<Team>k__BackingField, other.<Team>k__BackingField) && EqualityComparer<MatchAbandonment>.Default.Equals(this.<MatchAbandonment>k__BackingField, other.<MatchAbandonment>k__BackingField);
		}

		// Token: 0x060010F9 RID: 4345 RVA: 0x000270A3 File Offset: 0x000252A3
		[CompilerGenerated]
		public void Deconstruct(out PlayerTeam Team, out MatchAbandonment MatchAbandonment)
		{
			Team = this.Team;
			MatchAbandonment = this.MatchAbandonment;
		}
	}
}
