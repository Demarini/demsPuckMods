using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000185 RID: 389
public readonly struct PlayerState : IEquatable<PlayerState>
{
	// Token: 0x17000226 RID: 550
	// (get) Token: 0x06000B7F RID: 2943 RVA: 0x00017CE1 File Offset: 0x00015EE1
	// (set) Token: 0x06000B80 RID: 2944 RVA: 0x00017CE9 File Offset: 0x00015EE9
	public AuthenticationPhase AuthenticationPhase { get; set; }

	// Token: 0x17000227 RID: 551
	// (get) Token: 0x06000B81 RID: 2945 RVA: 0x00017CF2 File Offset: 0x00015EF2
	// (set) Token: 0x06000B82 RID: 2946 RVA: 0x00017CFA File Offset: 0x00015EFA
	public PlayerData PlayerData { get; set; }

	// Token: 0x17000228 RID: 552
	// (get) Token: 0x06000B83 RID: 2947 RVA: 0x00017D03 File Offset: 0x00015F03
	// (set) Token: 0x06000B84 RID: 2948 RVA: 0x00017D0B File Offset: 0x00015F0B
	public PlayerPartyData PartyData { get; set; }

	// Token: 0x17000229 RID: 553
	// (get) Token: 0x06000B85 RID: 2949 RVA: 0x00017D14 File Offset: 0x00015F14
	// (set) Token: 0x06000B86 RID: 2950 RVA: 0x00017D1C File Offset: 0x00015F1C
	public PlayerGroupData GroupData { get; set; }

	// Token: 0x1700022A RID: 554
	// (get) Token: 0x06000B87 RID: 2951 RVA: 0x00017D25 File Offset: 0x00015F25
	// (set) Token: 0x06000B88 RID: 2952 RVA: 0x00017D2D File Offset: 0x00015F2D
	public PlayerLineupServerData LineupServerData { get; set; }

	// Token: 0x1700022B RID: 555
	// (get) Token: 0x06000B89 RID: 2953 RVA: 0x00017D36 File Offset: 0x00015F36
	// (set) Token: 0x06000B8A RID: 2954 RVA: 0x00017D3E File Offset: 0x00015F3E
	public IReadOnlyList<PlayerOwnedServerData> OwnedServers { get; set; }

	// Token: 0x1700022C RID: 556
	// (get) Token: 0x06000B8B RID: 2955 RVA: 0x00017D47 File Offset: 0x00015F47
	// (set) Token: 0x06000B8C RID: 2956 RVA: 0x00017D4F File Offset: 0x00015F4F
	public PlayerStatistics PlayerStatistics { get; set; }

	// Token: 0x1700022D RID: 557
	// (get) Token: 0x06000B8D RID: 2957 RVA: 0x00017D58 File Offset: 0x00015F58
	public bool IsPartyOwner
	{
		get
		{
			return this.PartyData != null && this.PlayerData != null && this.PartyData.ownerSteamId == this.PlayerData.steamId;
		}
	}

	// Token: 0x1700022E RID: 558
	// (get) Token: 0x06000B8E RID: 2958 RVA: 0x00017D87 File Offset: 0x00015F87
	public int PartySize
	{
		get
		{
			if (this.PartyData == null)
			{
				return 1;
			}
			return this.PartyData.memberSteamIds.Length;
		}
	}

	// Token: 0x1700022F RID: 559
	// (get) Token: 0x06000B8F RID: 2959 RVA: 0x00017DA0 File Offset: 0x00015FA0
	public bool CanStartMatchmaking
	{
		get
		{
			return this.PlayerData != null && (this.PartyData == null || this.IsPartyOwner) && this.GroupData == null && this.LineupServerData == null;
		}
	}

	// Token: 0x17000230 RID: 560
	// (get) Token: 0x06000B90 RID: 2960 RVA: 0x00017DCD File Offset: 0x00015FCD
	public bool HasLiveOwnedServer
	{
		get
		{
			if (this.OwnedServers != null)
			{
				return this.OwnedServers.Any((PlayerOwnedServerData server) => server.phase != ServerPhase.Terminating);
			}
			return false;
		}
	}

	// Token: 0x06000B91 RID: 2961 RVA: 0x00017E03 File Offset: 0x00016003
	public bool DoesPartyFit(int teamSize)
	{
		return this.PartySize <= teamSize;
	}

	// Token: 0x06000B92 RID: 2962 RVA: 0x00017E14 File Offset: 0x00016014
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerState");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000B93 RID: 2963 RVA: 0x00017E60 File Offset: 0x00016060
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("AuthenticationPhase = ");
		builder.Append(this.AuthenticationPhase.ToString());
		builder.Append(", PlayerData = ");
		builder.Append(this.PlayerData);
		builder.Append(", PartyData = ");
		builder.Append(this.PartyData);
		builder.Append(", GroupData = ");
		builder.Append(this.GroupData);
		builder.Append(", LineupServerData = ");
		builder.Append(this.LineupServerData);
		builder.Append(", OwnedServers = ");
		builder.Append(this.OwnedServers);
		builder.Append(", PlayerStatistics = ");
		builder.Append(this.PlayerStatistics);
		builder.Append(", IsPartyOwner = ");
		builder.Append(this.IsPartyOwner.ToString());
		builder.Append(", PartySize = ");
		builder.Append(this.PartySize.ToString());
		builder.Append(", CanStartMatchmaking = ");
		builder.Append(this.CanStartMatchmaking.ToString());
		builder.Append(", HasLiveOwnedServer = ");
		builder.Append(this.HasLiveOwnedServer.ToString());
		return true;
	}

	// Token: 0x06000B94 RID: 2964 RVA: 0x00017FC7 File Offset: 0x000161C7
	[CompilerGenerated]
	public static bool operator !=(PlayerState left, PlayerState right)
	{
		return !(left == right);
	}

	// Token: 0x06000B95 RID: 2965 RVA: 0x00017FD3 File Offset: 0x000161D3
	[CompilerGenerated]
	public static bool operator ==(PlayerState left, PlayerState right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000B96 RID: 2966 RVA: 0x00017FE0 File Offset: 0x000161E0
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (((((EqualityComparer<AuthenticationPhase>.Default.GetHashCode(this.<AuthenticationPhase>k__BackingField) * -1521134295 + EqualityComparer<PlayerData>.Default.GetHashCode(this.<PlayerData>k__BackingField)) * -1521134295 + EqualityComparer<PlayerPartyData>.Default.GetHashCode(this.<PartyData>k__BackingField)) * -1521134295 + EqualityComparer<PlayerGroupData>.Default.GetHashCode(this.<GroupData>k__BackingField)) * -1521134295 + EqualityComparer<PlayerLineupServerData>.Default.GetHashCode(this.<LineupServerData>k__BackingField)) * -1521134295 + EqualityComparer<IReadOnlyList<PlayerOwnedServerData>>.Default.GetHashCode(this.<OwnedServers>k__BackingField)) * -1521134295 + EqualityComparer<PlayerStatistics>.Default.GetHashCode(this.<PlayerStatistics>k__BackingField);
	}

	// Token: 0x06000B97 RID: 2967 RVA: 0x00018087 File Offset: 0x00016287
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerState && this.Equals((PlayerState)obj);
	}

	// Token: 0x06000B98 RID: 2968 RVA: 0x000180A0 File Offset: 0x000162A0
	[CompilerGenerated]
	public bool Equals(PlayerState other)
	{
		return EqualityComparer<AuthenticationPhase>.Default.Equals(this.<AuthenticationPhase>k__BackingField, other.<AuthenticationPhase>k__BackingField) && EqualityComparer<PlayerData>.Default.Equals(this.<PlayerData>k__BackingField, other.<PlayerData>k__BackingField) && EqualityComparer<PlayerPartyData>.Default.Equals(this.<PartyData>k__BackingField, other.<PartyData>k__BackingField) && EqualityComparer<PlayerGroupData>.Default.Equals(this.<GroupData>k__BackingField, other.<GroupData>k__BackingField) && EqualityComparer<PlayerLineupServerData>.Default.Equals(this.<LineupServerData>k__BackingField, other.<LineupServerData>k__BackingField) && EqualityComparer<IReadOnlyList<PlayerOwnedServerData>>.Default.Equals(this.<OwnedServers>k__BackingField, other.<OwnedServers>k__BackingField) && EqualityComparer<PlayerStatistics>.Default.Equals(this.<PlayerStatistics>k__BackingField, other.<PlayerStatistics>k__BackingField);
	}
}
