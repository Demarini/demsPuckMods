using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000344 RID: 836
public readonly struct PlayerIsPatreonLevelHiddenChangeRequested : IServerEvent, IEquatable<PlayerIsPatreonLevelHiddenChangeRequested>
{
	// Token: 0x06001C65 RID: 7269 RVA: 0x00049461 File Offset: 0x00047661
	public PlayerIsPatreonLevelHiddenChangeRequested(Player Player, bool IsPatreonLevelHidden)
	{
		this.Player = Player;
		this.IsPatreonLevelHidden = IsPatreonLevelHidden;
	}

	// Token: 0x17000494 RID: 1172
	// (get) Token: 0x06001C66 RID: 7270 RVA: 0x00049471 File Offset: 0x00047671
	// (set) Token: 0x06001C67 RID: 7271 RVA: 0x00049479 File Offset: 0x00047679
	public Player Player { get; set; }

	// Token: 0x17000495 RID: 1173
	// (get) Token: 0x06001C68 RID: 7272 RVA: 0x00049482 File Offset: 0x00047682
	// (set) Token: 0x06001C69 RID: 7273 RVA: 0x0004948A File Offset: 0x0004768A
	public bool IsPatreonLevelHidden { get; set; }

	// Token: 0x06001C6A RID: 7274 RVA: 0x00049494 File Offset: 0x00047694
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerIsPatreonLevelHiddenChangeRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001C6B RID: 7275 RVA: 0x000494E0 File Offset: 0x000476E0
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Player = ");
		builder.Append(this.Player);
		builder.Append(", IsPatreonLevelHidden = ");
		builder.Append(this.IsPatreonLevelHidden.ToString());
		return true;
	}

	// Token: 0x06001C6C RID: 7276 RVA: 0x0004952E File Offset: 0x0004772E
	[CompilerGenerated]
	public static bool operator !=(PlayerIsPatreonLevelHiddenChangeRequested left, PlayerIsPatreonLevelHiddenChangeRequested right)
	{
		return !(left == right);
	}

	// Token: 0x06001C6D RID: 7277 RVA: 0x0004953A File Offset: 0x0004773A
	[CompilerGenerated]
	public static bool operator ==(PlayerIsPatreonLevelHiddenChangeRequested left, PlayerIsPatreonLevelHiddenChangeRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001C6E RID: 7278 RVA: 0x00049544 File Offset: 0x00047744
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<Player>.Default.GetHashCode(this.<Player>k__BackingField) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<IsPatreonLevelHidden>k__BackingField);
	}

	// Token: 0x06001C6F RID: 7279 RVA: 0x0004956D File Offset: 0x0004776D
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerIsPatreonLevelHiddenChangeRequested && this.Equals((PlayerIsPatreonLevelHiddenChangeRequested)obj);
	}

	// Token: 0x06001C70 RID: 7280 RVA: 0x00049585 File Offset: 0x00047785
	[CompilerGenerated]
	public bool Equals(PlayerIsPatreonLevelHiddenChangeRequested other)
	{
		return EqualityComparer<Player>.Default.Equals(this.<Player>k__BackingField, other.<Player>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<IsPatreonLevelHidden>k__BackingField, other.<IsPatreonLevelHidden>k__BackingField);
	}

	// Token: 0x06001C71 RID: 7281 RVA: 0x000495B7 File Offset: 0x000477B7
	[CompilerGenerated]
	public void Deconstruct(out Player Player, out bool IsPatreonLevelHidden)
	{
		Player = this.Player;
		IsPatreonLevelHidden = this.IsPatreonLevelHidden;
	}
}
