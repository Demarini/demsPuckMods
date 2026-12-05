using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000359 RID: 857
public readonly struct PlayerIsAdminLevelHiddenChanged : IEveryoneEvent, IEquatable<PlayerIsAdminLevelHiddenChanged>
{
	// Token: 0x06001D8A RID: 7562 RVA: 0x0004B69F File Offset: 0x0004989F
	public PlayerIsAdminLevelHiddenChanged(Player Player, bool OldIsAdminLevelHidden, bool NewIsAdminLevelHidden)
	{
		this.Player = Player;
		this.OldIsAdminLevelHidden = OldIsAdminLevelHidden;
		this.NewIsAdminLevelHidden = NewIsAdminLevelHidden;
	}

	// Token: 0x170004C8 RID: 1224
	// (get) Token: 0x06001D8B RID: 7563 RVA: 0x0004B6B6 File Offset: 0x000498B6
	// (set) Token: 0x06001D8C RID: 7564 RVA: 0x0004B6BE File Offset: 0x000498BE
	public Player Player { get; set; }

	// Token: 0x170004C9 RID: 1225
	// (get) Token: 0x06001D8D RID: 7565 RVA: 0x0004B6C7 File Offset: 0x000498C7
	// (set) Token: 0x06001D8E RID: 7566 RVA: 0x0004B6CF File Offset: 0x000498CF
	public bool OldIsAdminLevelHidden { get; set; }

	// Token: 0x170004CA RID: 1226
	// (get) Token: 0x06001D8F RID: 7567 RVA: 0x0004B6D8 File Offset: 0x000498D8
	// (set) Token: 0x06001D90 RID: 7568 RVA: 0x0004B6E0 File Offset: 0x000498E0
	public bool NewIsAdminLevelHidden { get; set; }

	// Token: 0x06001D91 RID: 7569 RVA: 0x0004B6EC File Offset: 0x000498EC
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerIsAdminLevelHiddenChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001D92 RID: 7570 RVA: 0x0004B738 File Offset: 0x00049938
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Player = ");
		builder.Append(this.Player);
		builder.Append(", OldIsAdminLevelHidden = ");
		builder.Append(this.OldIsAdminLevelHidden.ToString());
		builder.Append(", NewIsAdminLevelHidden = ");
		builder.Append(this.NewIsAdminLevelHidden.ToString());
		return true;
	}

	// Token: 0x06001D93 RID: 7571 RVA: 0x0004B7AD File Offset: 0x000499AD
	[CompilerGenerated]
	public static bool operator !=(PlayerIsAdminLevelHiddenChanged left, PlayerIsAdminLevelHiddenChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06001D94 RID: 7572 RVA: 0x0004B7B9 File Offset: 0x000499B9
	[CompilerGenerated]
	public static bool operator ==(PlayerIsAdminLevelHiddenChanged left, PlayerIsAdminLevelHiddenChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001D95 RID: 7573 RVA: 0x0004B7C3 File Offset: 0x000499C3
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<Player>.Default.GetHashCode(this.<Player>k__BackingField) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<OldIsAdminLevelHidden>k__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<NewIsAdminLevelHidden>k__BackingField);
	}

	// Token: 0x06001D96 RID: 7574 RVA: 0x0004B803 File Offset: 0x00049A03
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerIsAdminLevelHiddenChanged && this.Equals((PlayerIsAdminLevelHiddenChanged)obj);
	}

	// Token: 0x06001D97 RID: 7575 RVA: 0x0004B81C File Offset: 0x00049A1C
	[CompilerGenerated]
	public bool Equals(PlayerIsAdminLevelHiddenChanged other)
	{
		return EqualityComparer<Player>.Default.Equals(this.<Player>k__BackingField, other.<Player>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<OldIsAdminLevelHidden>k__BackingField, other.<OldIsAdminLevelHidden>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<NewIsAdminLevelHidden>k__BackingField, other.<NewIsAdminLevelHidden>k__BackingField);
	}

	// Token: 0x06001D98 RID: 7576 RVA: 0x0004B871 File Offset: 0x00049A71
	[CompilerGenerated]
	public void Deconstruct(out Player Player, out bool OldIsAdminLevelHidden, out bool NewIsAdminLevelHidden)
	{
		Player = this.Player;
		OldIsAdminLevelHidden = this.OldIsAdminLevelHidden;
		NewIsAdminLevelHidden = this.NewIsAdminLevelHidden;
	}
}
