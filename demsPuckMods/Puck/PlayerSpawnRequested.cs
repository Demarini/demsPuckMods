using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200033D RID: 829
public readonly struct PlayerSpawnRequested : IServerEvent, IEquatable<PlayerSpawnRequested>
{
	// Token: 0x06001BEE RID: 7150 RVA: 0x000483C8 File Offset: 0x000465C8
	public PlayerSpawnRequested(ulong ClientId, PlayerGameState GameState, PlayerCustomizationState CustomizationState, PlayerHandedness Handedness, string SteamId, string Username, int Number, int PatreonLevel, int AdminLevel, int Mmr, bool IsPatreonLevelHidden = false, bool IsAdminLevelHidden = false, bool IsMuted = false, bool IsServerAdmin = false, bool IsReplay = false, bool IsBot = false, Action<Player> Spawned = null)
	{
		this.ClientId = ClientId;
		this.GameState = GameState;
		this.CustomizationState = CustomizationState;
		this.Handedness = Handedness;
		this.SteamId = SteamId;
		this.Username = Username;
		this.Number = Number;
		this.PatreonLevel = PatreonLevel;
		this.AdminLevel = AdminLevel;
		this.Mmr = Mmr;
		this.IsPatreonLevelHidden = IsPatreonLevelHidden;
		this.IsAdminLevelHidden = IsAdminLevelHidden;
		this.IsMuted = IsMuted;
		this.IsServerAdmin = IsServerAdmin;
		this.IsReplay = IsReplay;
		this.IsBot = IsBot;
		this.Spawned = Spawned;
	}

	// Token: 0x17000478 RID: 1144
	// (get) Token: 0x06001BEF RID: 7151 RVA: 0x0004845A File Offset: 0x0004665A
	// (set) Token: 0x06001BF0 RID: 7152 RVA: 0x00048462 File Offset: 0x00046662
	public ulong ClientId { get; set; }

	// Token: 0x17000479 RID: 1145
	// (get) Token: 0x06001BF1 RID: 7153 RVA: 0x0004846B File Offset: 0x0004666B
	// (set) Token: 0x06001BF2 RID: 7154 RVA: 0x00048473 File Offset: 0x00046673
	public PlayerGameState GameState { get; set; }

	// Token: 0x1700047A RID: 1146
	// (get) Token: 0x06001BF3 RID: 7155 RVA: 0x0004847C File Offset: 0x0004667C
	// (set) Token: 0x06001BF4 RID: 7156 RVA: 0x00048484 File Offset: 0x00046684
	public PlayerCustomizationState CustomizationState { get; set; }

	// Token: 0x1700047B RID: 1147
	// (get) Token: 0x06001BF5 RID: 7157 RVA: 0x0004848D File Offset: 0x0004668D
	// (set) Token: 0x06001BF6 RID: 7158 RVA: 0x00048495 File Offset: 0x00046695
	public PlayerHandedness Handedness { get; set; }

	// Token: 0x1700047C RID: 1148
	// (get) Token: 0x06001BF7 RID: 7159 RVA: 0x0004849E File Offset: 0x0004669E
	// (set) Token: 0x06001BF8 RID: 7160 RVA: 0x000484A6 File Offset: 0x000466A6
	public string SteamId { get; set; }

	// Token: 0x1700047D RID: 1149
	// (get) Token: 0x06001BF9 RID: 7161 RVA: 0x000484AF File Offset: 0x000466AF
	// (set) Token: 0x06001BFA RID: 7162 RVA: 0x000484B7 File Offset: 0x000466B7
	public string Username { get; set; }

	// Token: 0x1700047E RID: 1150
	// (get) Token: 0x06001BFB RID: 7163 RVA: 0x000484C0 File Offset: 0x000466C0
	// (set) Token: 0x06001BFC RID: 7164 RVA: 0x000484C8 File Offset: 0x000466C8
	public int Number { get; set; }

	// Token: 0x1700047F RID: 1151
	// (get) Token: 0x06001BFD RID: 7165 RVA: 0x000484D1 File Offset: 0x000466D1
	// (set) Token: 0x06001BFE RID: 7166 RVA: 0x000484D9 File Offset: 0x000466D9
	public int PatreonLevel { get; set; }

	// Token: 0x17000480 RID: 1152
	// (get) Token: 0x06001BFF RID: 7167 RVA: 0x000484E2 File Offset: 0x000466E2
	// (set) Token: 0x06001C00 RID: 7168 RVA: 0x000484EA File Offset: 0x000466EA
	public int AdminLevel { get; set; }

	// Token: 0x17000481 RID: 1153
	// (get) Token: 0x06001C01 RID: 7169 RVA: 0x000484F3 File Offset: 0x000466F3
	// (set) Token: 0x06001C02 RID: 7170 RVA: 0x000484FB File Offset: 0x000466FB
	public int Mmr { get; set; }

	// Token: 0x17000482 RID: 1154
	// (get) Token: 0x06001C03 RID: 7171 RVA: 0x00048504 File Offset: 0x00046704
	// (set) Token: 0x06001C04 RID: 7172 RVA: 0x0004850C File Offset: 0x0004670C
	public bool IsPatreonLevelHidden { get; set; }

	// Token: 0x17000483 RID: 1155
	// (get) Token: 0x06001C05 RID: 7173 RVA: 0x00048515 File Offset: 0x00046715
	// (set) Token: 0x06001C06 RID: 7174 RVA: 0x0004851D File Offset: 0x0004671D
	public bool IsAdminLevelHidden { get; set; }

	// Token: 0x17000484 RID: 1156
	// (get) Token: 0x06001C07 RID: 7175 RVA: 0x00048526 File Offset: 0x00046726
	// (set) Token: 0x06001C08 RID: 7176 RVA: 0x0004852E File Offset: 0x0004672E
	public bool IsMuted { get; set; }

	// Token: 0x17000485 RID: 1157
	// (get) Token: 0x06001C09 RID: 7177 RVA: 0x00048537 File Offset: 0x00046737
	// (set) Token: 0x06001C0A RID: 7178 RVA: 0x0004853F File Offset: 0x0004673F
	public bool IsServerAdmin { get; set; }

	// Token: 0x17000486 RID: 1158
	// (get) Token: 0x06001C0B RID: 7179 RVA: 0x00048548 File Offset: 0x00046748
	// (set) Token: 0x06001C0C RID: 7180 RVA: 0x00048550 File Offset: 0x00046750
	public bool IsReplay { get; set; }

	// Token: 0x17000487 RID: 1159
	// (get) Token: 0x06001C0D RID: 7181 RVA: 0x00048559 File Offset: 0x00046759
	// (set) Token: 0x06001C0E RID: 7182 RVA: 0x00048561 File Offset: 0x00046761
	public bool IsBot { get; set; }

	// Token: 0x17000488 RID: 1160
	// (get) Token: 0x06001C0F RID: 7183 RVA: 0x0004856A File Offset: 0x0004676A
	// (set) Token: 0x06001C10 RID: 7184 RVA: 0x00048572 File Offset: 0x00046772
	public Action<Player> Spawned { get; set; }

	// Token: 0x06001C11 RID: 7185 RVA: 0x0004857C File Offset: 0x0004677C
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerSpawnRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001C12 RID: 7186 RVA: 0x000485C8 File Offset: 0x000467C8
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("ClientId = ");
		builder.Append(this.ClientId.ToString());
		builder.Append(", GameState = ");
		builder.Append(this.GameState.ToString());
		builder.Append(", CustomizationState = ");
		builder.Append(this.CustomizationState.ToString());
		builder.Append(", Handedness = ");
		builder.Append(this.Handedness.ToString());
		builder.Append(", SteamId = ");
		builder.Append(this.SteamId);
		builder.Append(", Username = ");
		builder.Append(this.Username);
		builder.Append(", Number = ");
		builder.Append(this.Number.ToString());
		builder.Append(", PatreonLevel = ");
		builder.Append(this.PatreonLevel.ToString());
		builder.Append(", AdminLevel = ");
		builder.Append(this.AdminLevel.ToString());
		builder.Append(", Mmr = ");
		builder.Append(this.Mmr.ToString());
		builder.Append(", IsPatreonLevelHidden = ");
		builder.Append(this.IsPatreonLevelHidden.ToString());
		builder.Append(", IsAdminLevelHidden = ");
		builder.Append(this.IsAdminLevelHidden.ToString());
		builder.Append(", IsMuted = ");
		builder.Append(this.IsMuted.ToString());
		builder.Append(", IsServerAdmin = ");
		builder.Append(this.IsServerAdmin.ToString());
		builder.Append(", IsReplay = ");
		builder.Append(this.IsReplay.ToString());
		builder.Append(", IsBot = ");
		builder.Append(this.IsBot.ToString());
		builder.Append(", Spawned = ");
		builder.Append(this.Spawned);
		return true;
	}

	// Token: 0x06001C13 RID: 7187 RVA: 0x0004884D File Offset: 0x00046A4D
	[CompilerGenerated]
	public static bool operator !=(PlayerSpawnRequested left, PlayerSpawnRequested right)
	{
		return !(left == right);
	}

	// Token: 0x06001C14 RID: 7188 RVA: 0x00048859 File Offset: 0x00046A59
	[CompilerGenerated]
	public static bool operator ==(PlayerSpawnRequested left, PlayerSpawnRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001C15 RID: 7189 RVA: 0x00048864 File Offset: 0x00046A64
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (((((((((((((((EqualityComparer<ulong>.Default.GetHashCode(this.<ClientId>k__BackingField) * -1521134295 + EqualityComparer<PlayerGameState>.Default.GetHashCode(this.<GameState>k__BackingField)) * -1521134295 + EqualityComparer<PlayerCustomizationState>.Default.GetHashCode(this.<CustomizationState>k__BackingField)) * -1521134295 + EqualityComparer<PlayerHandedness>.Default.GetHashCode(this.<Handedness>k__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.<SteamId>k__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.<Username>k__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.<Number>k__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.<PatreonLevel>k__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.<AdminLevel>k__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.<Mmr>k__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<IsPatreonLevelHidden>k__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<IsAdminLevelHidden>k__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<IsMuted>k__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<IsServerAdmin>k__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<IsReplay>k__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<IsBot>k__BackingField)) * -1521134295 + EqualityComparer<Action<Player>>.Default.GetHashCode(this.<Spawned>k__BackingField);
	}

	// Token: 0x06001C16 RID: 7190 RVA: 0x000489F1 File Offset: 0x00046BF1
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerSpawnRequested && this.Equals((PlayerSpawnRequested)obj);
	}

	// Token: 0x06001C17 RID: 7191 RVA: 0x00048A0C File Offset: 0x00046C0C
	[CompilerGenerated]
	public bool Equals(PlayerSpawnRequested other)
	{
		return EqualityComparer<ulong>.Default.Equals(this.<ClientId>k__BackingField, other.<ClientId>k__BackingField) && EqualityComparer<PlayerGameState>.Default.Equals(this.<GameState>k__BackingField, other.<GameState>k__BackingField) && EqualityComparer<PlayerCustomizationState>.Default.Equals(this.<CustomizationState>k__BackingField, other.<CustomizationState>k__BackingField) && EqualityComparer<PlayerHandedness>.Default.Equals(this.<Handedness>k__BackingField, other.<Handedness>k__BackingField) && EqualityComparer<string>.Default.Equals(this.<SteamId>k__BackingField, other.<SteamId>k__BackingField) && EqualityComparer<string>.Default.Equals(this.<Username>k__BackingField, other.<Username>k__BackingField) && EqualityComparer<int>.Default.Equals(this.<Number>k__BackingField, other.<Number>k__BackingField) && EqualityComparer<int>.Default.Equals(this.<PatreonLevel>k__BackingField, other.<PatreonLevel>k__BackingField) && EqualityComparer<int>.Default.Equals(this.<AdminLevel>k__BackingField, other.<AdminLevel>k__BackingField) && EqualityComparer<int>.Default.Equals(this.<Mmr>k__BackingField, other.<Mmr>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<IsPatreonLevelHidden>k__BackingField, other.<IsPatreonLevelHidden>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<IsAdminLevelHidden>k__BackingField, other.<IsAdminLevelHidden>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<IsMuted>k__BackingField, other.<IsMuted>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<IsServerAdmin>k__BackingField, other.<IsServerAdmin>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<IsReplay>k__BackingField, other.<IsReplay>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<IsBot>k__BackingField, other.<IsBot>k__BackingField) && EqualityComparer<Action<Player>>.Default.Equals(this.<Spawned>k__BackingField, other.<Spawned>k__BackingField);
	}

	// Token: 0x06001C18 RID: 7192 RVA: 0x00048BD4 File Offset: 0x00046DD4
	[CompilerGenerated]
	public void Deconstruct(out ulong ClientId, out PlayerGameState GameState, out PlayerCustomizationState CustomizationState, out PlayerHandedness Handedness, out string SteamId, out string Username, out int Number, out int PatreonLevel, out int AdminLevel, out int Mmr, out bool IsPatreonLevelHidden, out bool IsAdminLevelHidden, out bool IsMuted, out bool IsServerAdmin, out bool IsReplay, out bool IsBot, out Action<Player> Spawned)
	{
		ClientId = this.ClientId;
		GameState = this.GameState;
		CustomizationState = this.CustomizationState;
		Handedness = this.Handedness;
		SteamId = this.SteamId;
		Username = this.Username;
		Number = this.Number;
		PatreonLevel = this.PatreonLevel;
		AdminLevel = this.AdminLevel;
		Mmr = this.Mmr;
		IsPatreonLevelHidden = this.IsPatreonLevelHidden;
		IsAdminLevelHidden = this.IsAdminLevelHidden;
		IsMuted = this.IsMuted;
		IsServerAdmin = this.IsServerAdmin;
		IsReplay = this.IsReplay;
		IsBot = this.IsBot;
		Spawned = this.Spawned;
	}
}
