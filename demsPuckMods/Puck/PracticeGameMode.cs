using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;

// Token: 0x02000229 RID: 553
public class PracticeGameMode<TConfig> : PublicGameMode<!0> where TConfig : PracticeGameModeConfig, new()
{
	// Token: 0x170002E1 RID: 737
	// (get) Token: 0x06001132 RID: 4402 RVA: 0x000154BD File Offset: 0x000136BD
	protected override bool CanCreateMatch
	{
		get
		{
			return false;
		}
	}

	// Token: 0x170002E2 RID: 738
	// (get) Token: 0x06001133 RID: 4403 RVA: 0x000154F1 File Offset: 0x000136F1
	protected override bool AllowSimulatedLatency
	{
		get
		{
			return true;
		}
	}

	// Token: 0x170002E3 RID: 739
	// (get) Token: 0x06001134 RID: 4404 RVA: 0x00027710 File Offset: 0x00025910
	protected override PlayerPropAllowance PlayerPropAllowance
	{
		get
		{
			return PlayerPropAllowance.Always;
		}
	}

	// Token: 0x06001135 RID: 4405 RVA: 0x00027713 File Offset: 0x00025913
	public PracticeGameMode(string defaultConfigFilePath, string configFilePathCliArgument = null, string configCliArgument = null, string configEnvVariable = null) : base(defaultConfigFilePath, configFilePathCliArgument, configCliArgument, configEnvVariable)
	{
	}

	// Token: 0x06001136 RID: 4406 RVA: 0x0002772C File Offset: 0x0002592C
	public override bool Dispose()
	{
		if (!base.Dispose())
		{
			return false;
		}
		foreach (Player player in this.puckRespawns.Keys.ToList<Player>())
		{
			this.DespawnRespawnedPuck(player);
		}
		this.puckRespawns.Clear();
		return true;
	}

	// Token: 0x06001137 RID: 4407 RVA: 0x000277A0 File Offset: 0x000259A0
	protected override void HandlePlayerLeft(Player player)
	{
		base.HandlePlayerLeft(player);
		this.DespawnRespawnedPuck(player);
		this.puckRespawns.Remove(player);
	}

	// Token: 0x06001138 RID: 4408 RVA: 0x000277C0 File Offset: 0x000259C0
	protected override void HandlePlayerPuckRespawnRequested(Player player, PuckSpawnLocation location)
	{
		base.HandlePlayerPuckRespawnRequested(player, location);
		PracticeGameMode<TConfig>.PuckRespawn puckRespawn;
		if ((this.puckRespawns.TryGetValue(player, out puckRespawn) && Time.time - puckRespawn.RespawnedAt < 3f) || !this.CanRespawnPuck(player))
		{
			return;
		}
		float respawnedAt = Time.time;
		this.DespawnRespawnedPuck(player);
		this.puckRespawns[player] = new PracticeGameMode<!0>.PuckRespawn(null, respawnedAt);
		EventManager.Trigger<PuckSpawnRequested>(new PuckSpawnRequested(PuckUtils.GetSpawnPositionAtStick(player, location), Quaternion.identity, false, delegate(Puck puck)
		{
			this.puckRespawns[player] = new PracticeGameMode<!0>.PuckRespawn(puck, respawnedAt);
			PuckUtils.MatchPlayerSpawnMotion(puck, player, location);
			this.HandlePuckRespawned(player);
		}));
	}

	// Token: 0x06001139 RID: 4409 RVA: 0x00027898 File Offset: 0x00025A98
	protected virtual bool CanRespawnPuck(Player player)
	{
		return player.IsCharacterSpawned;
	}

	// Token: 0x0600113A RID: 4410 RVA: 0x00005A24 File Offset: 0x00003C24
	protected virtual void HandlePuckRespawned(Player player)
	{
	}

	// Token: 0x0600113B RID: 4411 RVA: 0x000278A0 File Offset: 0x00025AA0
	protected void DespawnRespawnedPuck(Player player)
	{
		PracticeGameMode<TConfig>.PuckRespawn puckRespawn;
		if (!this.puckRespawns.TryGetValue(player, out puckRespawn))
		{
			return;
		}
		Dictionary<Player, PracticeGameMode<!0>.PuckRespawn> dictionary = this.puckRespawns;
		PracticeGameMode<TConfig>.PuckRespawn value = puckRespawn;
		value.Puck = null;
		dictionary[player] = value;
		if (puckRespawn.Puck != null && puckRespawn.Puck.IsSpawned)
		{
			EventManager.Trigger<PuckDespawnRequested>(new PuckDespawnRequested(puckRespawn.Puck));
		}
	}

	// Token: 0x04000625 RID: 1573
	private readonly Dictionary<Player, PracticeGameMode<TConfig>.PuckRespawn> puckRespawns = new Dictionary<Player, PracticeGameMode<!0>.PuckRespawn>();

	// Token: 0x0200022A RID: 554
	private readonly struct PuckRespawn : IEquatable<PracticeGameMode<!0>.PuckRespawn>
	{
		// Token: 0x0600113C RID: 4412 RVA: 0x00027903 File Offset: 0x00025B03
		public PuckRespawn(Puck Puck, float RespawnedAt)
		{
			this.Puck = Puck;
			this.RespawnedAt = RespawnedAt;
		}

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x0600113D RID: 4413 RVA: 0x00027913 File Offset: 0x00025B13
		// (set) Token: 0x0600113E RID: 4414 RVA: 0x0002791B File Offset: 0x00025B1B
		public Puck Puck { get; set; }

		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x0600113F RID: 4415 RVA: 0x00027924 File Offset: 0x00025B24
		// (set) Token: 0x06001140 RID: 4416 RVA: 0x0002792C File Offset: 0x00025B2C
		public float RespawnedAt { get; set; }

		// Token: 0x06001141 RID: 4417 RVA: 0x00027938 File Offset: 0x00025B38
		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("PuckRespawn");
			stringBuilder.Append(" { ");
			if (this.PrintMembers(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		// Token: 0x06001142 RID: 4418 RVA: 0x00027984 File Offset: 0x00025B84
		[CompilerGenerated]
		private bool PrintMembers(StringBuilder builder)
		{
			builder.Append("Puck = ");
			builder.Append(this.Puck);
			builder.Append(", RespawnedAt = ");
			builder.Append(this.RespawnedAt.ToString());
			return true;
		}

		// Token: 0x06001143 RID: 4419 RVA: 0x000279D2 File Offset: 0x00025BD2
		[CompilerGenerated]
		public static bool operator !=(PracticeGameMode<TConfig>.PuckRespawn left, PracticeGameMode<TConfig>.PuckRespawn right)
		{
			return !(left == right);
		}

		// Token: 0x06001144 RID: 4420 RVA: 0x000279DE File Offset: 0x00025BDE
		[CompilerGenerated]
		public static bool operator ==(PracticeGameMode<TConfig>.PuckRespawn left, PracticeGameMode<TConfig>.PuckRespawn right)
		{
			return left.Equals(right);
		}

		// Token: 0x06001145 RID: 4421 RVA: 0x000279E8 File Offset: 0x00025BE8
		[CompilerGenerated]
		public override int GetHashCode()
		{
			return EqualityComparer<Puck>.Default.GetHashCode(this.<Puck>k__BackingField) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(this.<RespawnedAt>k__BackingField);
		}

		// Token: 0x06001146 RID: 4422 RVA: 0x00027A11 File Offset: 0x00025C11
		[CompilerGenerated]
		public override bool Equals(object obj)
		{
			return obj is PracticeGameMode<!0>.PuckRespawn && this.Equals((PracticeGameMode<!0>.PuckRespawn)obj);
		}

		// Token: 0x06001147 RID: 4423 RVA: 0x00027A29 File Offset: 0x00025C29
		[CompilerGenerated]
		public bool Equals(PracticeGameMode<TConfig>.PuckRespawn other)
		{
			return EqualityComparer<Puck>.Default.Equals(this.<Puck>k__BackingField, other.<Puck>k__BackingField) && EqualityComparer<float>.Default.Equals(this.<RespawnedAt>k__BackingField, other.<RespawnedAt>k__BackingField);
		}

		// Token: 0x06001148 RID: 4424 RVA: 0x00027A5B File Offset: 0x00025C5B
		[CompilerGenerated]
		public void Deconstruct(out Puck Puck, out float RespawnedAt)
		{
			Puck = this.Puck;
			RespawnedAt = this.RespawnedAt;
		}
	}
}
