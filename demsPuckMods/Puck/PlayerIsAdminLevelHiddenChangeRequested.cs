using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000345 RID: 837
public readonly struct PlayerIsAdminLevelHiddenChangeRequested : IServerEvent, IEquatable<PlayerIsAdminLevelHiddenChangeRequested>
{
	// Token: 0x06001C72 RID: 7282 RVA: 0x000495C9 File Offset: 0x000477C9
	public PlayerIsAdminLevelHiddenChangeRequested(Player Player, bool IsAdminLevelHidden)
	{
		this.Player = Player;
		this.IsAdminLevelHidden = IsAdminLevelHidden;
	}

	// Token: 0x17000496 RID: 1174
	// (get) Token: 0x06001C73 RID: 7283 RVA: 0x000495D9 File Offset: 0x000477D9
	// (set) Token: 0x06001C74 RID: 7284 RVA: 0x000495E1 File Offset: 0x000477E1
	public Player Player { get; set; }

	// Token: 0x17000497 RID: 1175
	// (get) Token: 0x06001C75 RID: 7285 RVA: 0x000495EA File Offset: 0x000477EA
	// (set) Token: 0x06001C76 RID: 7286 RVA: 0x000495F2 File Offset: 0x000477F2
	public bool IsAdminLevelHidden { get; set; }

	// Token: 0x06001C77 RID: 7287 RVA: 0x000495FC File Offset: 0x000477FC
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerIsAdminLevelHiddenChangeRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001C78 RID: 7288 RVA: 0x00049648 File Offset: 0x00047848
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Player = ");
		builder.Append(this.Player);
		builder.Append(", IsAdminLevelHidden = ");
		builder.Append(this.IsAdminLevelHidden.ToString());
		return true;
	}

	// Token: 0x06001C79 RID: 7289 RVA: 0x00049696 File Offset: 0x00047896
	[CompilerGenerated]
	public static bool operator !=(PlayerIsAdminLevelHiddenChangeRequested left, PlayerIsAdminLevelHiddenChangeRequested right)
	{
		return !(left == right);
	}

	// Token: 0x06001C7A RID: 7290 RVA: 0x000496A2 File Offset: 0x000478A2
	[CompilerGenerated]
	public static bool operator ==(PlayerIsAdminLevelHiddenChangeRequested left, PlayerIsAdminLevelHiddenChangeRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001C7B RID: 7291 RVA: 0x000496AC File Offset: 0x000478AC
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<Player>.Default.GetHashCode(this.<Player>k__BackingField) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<IsAdminLevelHidden>k__BackingField);
	}

	// Token: 0x06001C7C RID: 7292 RVA: 0x000496D5 File Offset: 0x000478D5
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerIsAdminLevelHiddenChangeRequested && this.Equals((PlayerIsAdminLevelHiddenChangeRequested)obj);
	}

	// Token: 0x06001C7D RID: 7293 RVA: 0x000496ED File Offset: 0x000478ED
	[CompilerGenerated]
	public bool Equals(PlayerIsAdminLevelHiddenChangeRequested other)
	{
		return EqualityComparer<Player>.Default.Equals(this.<Player>k__BackingField, other.<Player>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<IsAdminLevelHidden>k__BackingField, other.<IsAdminLevelHidden>k__BackingField);
	}

	// Token: 0x06001C7E RID: 7294 RVA: 0x0004971F File Offset: 0x0004791F
	[CompilerGenerated]
	public void Deconstruct(out Player Player, out bool IsAdminLevelHidden)
	{
		Player = this.Player;
		IsAdminLevelHidden = this.IsAdminLevelHidden;
	}
}
