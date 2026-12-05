using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000358 RID: 856
public readonly struct PlayerIsPatreonLevelHiddenChanged : IEveryoneEvent, IEquatable<PlayerIsPatreonLevelHiddenChanged>
{
	// Token: 0x06001D7B RID: 7547 RVA: 0x0004B4B3 File Offset: 0x000496B3
	public PlayerIsPatreonLevelHiddenChanged(Player Player, bool OldIsPatreonLevelHidden, bool NewIsPatreonLevelHidden)
	{
		this.Player = Player;
		this.OldIsPatreonLevelHidden = OldIsPatreonLevelHidden;
		this.NewIsPatreonLevelHidden = NewIsPatreonLevelHidden;
	}

	// Token: 0x170004C5 RID: 1221
	// (get) Token: 0x06001D7C RID: 7548 RVA: 0x0004B4CA File Offset: 0x000496CA
	// (set) Token: 0x06001D7D RID: 7549 RVA: 0x0004B4D2 File Offset: 0x000496D2
	public Player Player { get; set; }

	// Token: 0x170004C6 RID: 1222
	// (get) Token: 0x06001D7E RID: 7550 RVA: 0x0004B4DB File Offset: 0x000496DB
	// (set) Token: 0x06001D7F RID: 7551 RVA: 0x0004B4E3 File Offset: 0x000496E3
	public bool OldIsPatreonLevelHidden { get; set; }

	// Token: 0x170004C7 RID: 1223
	// (get) Token: 0x06001D80 RID: 7552 RVA: 0x0004B4EC File Offset: 0x000496EC
	// (set) Token: 0x06001D81 RID: 7553 RVA: 0x0004B4F4 File Offset: 0x000496F4
	public bool NewIsPatreonLevelHidden { get; set; }

	// Token: 0x06001D82 RID: 7554 RVA: 0x0004B500 File Offset: 0x00049700
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerIsPatreonLevelHiddenChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001D83 RID: 7555 RVA: 0x0004B54C File Offset: 0x0004974C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Player = ");
		builder.Append(this.Player);
		builder.Append(", OldIsPatreonLevelHidden = ");
		builder.Append(this.OldIsPatreonLevelHidden.ToString());
		builder.Append(", NewIsPatreonLevelHidden = ");
		builder.Append(this.NewIsPatreonLevelHidden.ToString());
		return true;
	}

	// Token: 0x06001D84 RID: 7556 RVA: 0x0004B5C1 File Offset: 0x000497C1
	[CompilerGenerated]
	public static bool operator !=(PlayerIsPatreonLevelHiddenChanged left, PlayerIsPatreonLevelHiddenChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06001D85 RID: 7557 RVA: 0x0004B5CD File Offset: 0x000497CD
	[CompilerGenerated]
	public static bool operator ==(PlayerIsPatreonLevelHiddenChanged left, PlayerIsPatreonLevelHiddenChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001D86 RID: 7558 RVA: 0x0004B5D7 File Offset: 0x000497D7
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<Player>.Default.GetHashCode(this.<Player>k__BackingField) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<OldIsPatreonLevelHidden>k__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<NewIsPatreonLevelHidden>k__BackingField);
	}

	// Token: 0x06001D87 RID: 7559 RVA: 0x0004B617 File Offset: 0x00049817
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerIsPatreonLevelHiddenChanged && this.Equals((PlayerIsPatreonLevelHiddenChanged)obj);
	}

	// Token: 0x06001D88 RID: 7560 RVA: 0x0004B630 File Offset: 0x00049830
	[CompilerGenerated]
	public bool Equals(PlayerIsPatreonLevelHiddenChanged other)
	{
		return EqualityComparer<Player>.Default.Equals(this.<Player>k__BackingField, other.<Player>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<OldIsPatreonLevelHidden>k__BackingField, other.<OldIsPatreonLevelHidden>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<NewIsPatreonLevelHidden>k__BackingField, other.<NewIsPatreonLevelHidden>k__BackingField);
	}

	// Token: 0x06001D89 RID: 7561 RVA: 0x0004B685 File Offset: 0x00049885
	[CompilerGenerated]
	public void Deconstruct(out Player Player, out bool OldIsPatreonLevelHidden, out bool NewIsPatreonLevelHidden)
	{
		Player = this.Player;
		OldIsPatreonLevelHidden = this.OldIsPatreonLevelHidden;
		NewIsPatreonLevelHidden = this.NewIsPatreonLevelHidden;
	}
}
