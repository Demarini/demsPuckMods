using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000356 RID: 854
public readonly struct PlayerCanSpawnPropsChanged : IEveryoneEvent, IEquatable<PlayerCanSpawnPropsChanged>
{
	// Token: 0x06001D5D RID: 7517 RVA: 0x0004B0DB File Offset: 0x000492DB
	public PlayerCanSpawnPropsChanged(Player Player, bool OldCanSpawnProps, bool NewCanSpawnProps)
	{
		this.Player = Player;
		this.OldCanSpawnProps = OldCanSpawnProps;
		this.NewCanSpawnProps = NewCanSpawnProps;
	}

	// Token: 0x170004BF RID: 1215
	// (get) Token: 0x06001D5E RID: 7518 RVA: 0x0004B0F2 File Offset: 0x000492F2
	// (set) Token: 0x06001D5F RID: 7519 RVA: 0x0004B0FA File Offset: 0x000492FA
	public Player Player { get; set; }

	// Token: 0x170004C0 RID: 1216
	// (get) Token: 0x06001D60 RID: 7520 RVA: 0x0004B103 File Offset: 0x00049303
	// (set) Token: 0x06001D61 RID: 7521 RVA: 0x0004B10B File Offset: 0x0004930B
	public bool OldCanSpawnProps { get; set; }

	// Token: 0x170004C1 RID: 1217
	// (get) Token: 0x06001D62 RID: 7522 RVA: 0x0004B114 File Offset: 0x00049314
	// (set) Token: 0x06001D63 RID: 7523 RVA: 0x0004B11C File Offset: 0x0004931C
	public bool NewCanSpawnProps { get; set; }

	// Token: 0x06001D64 RID: 7524 RVA: 0x0004B128 File Offset: 0x00049328
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerCanSpawnPropsChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001D65 RID: 7525 RVA: 0x0004B174 File Offset: 0x00049374
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Player = ");
		builder.Append(this.Player);
		builder.Append(", OldCanSpawnProps = ");
		builder.Append(this.OldCanSpawnProps.ToString());
		builder.Append(", NewCanSpawnProps = ");
		builder.Append(this.NewCanSpawnProps.ToString());
		return true;
	}

	// Token: 0x06001D66 RID: 7526 RVA: 0x0004B1E9 File Offset: 0x000493E9
	[CompilerGenerated]
	public static bool operator !=(PlayerCanSpawnPropsChanged left, PlayerCanSpawnPropsChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06001D67 RID: 7527 RVA: 0x0004B1F5 File Offset: 0x000493F5
	[CompilerGenerated]
	public static bool operator ==(PlayerCanSpawnPropsChanged left, PlayerCanSpawnPropsChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001D68 RID: 7528 RVA: 0x0004B1FF File Offset: 0x000493FF
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<Player>.Default.GetHashCode(this.<Player>k__BackingField) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<OldCanSpawnProps>k__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<NewCanSpawnProps>k__BackingField);
	}

	// Token: 0x06001D69 RID: 7529 RVA: 0x0004B23F File Offset: 0x0004943F
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerCanSpawnPropsChanged && this.Equals((PlayerCanSpawnPropsChanged)obj);
	}

	// Token: 0x06001D6A RID: 7530 RVA: 0x0004B258 File Offset: 0x00049458
	[CompilerGenerated]
	public bool Equals(PlayerCanSpawnPropsChanged other)
	{
		return EqualityComparer<Player>.Default.Equals(this.<Player>k__BackingField, other.<Player>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<OldCanSpawnProps>k__BackingField, other.<OldCanSpawnProps>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<NewCanSpawnProps>k__BackingField, other.<NewCanSpawnProps>k__BackingField);
	}

	// Token: 0x06001D6B RID: 7531 RVA: 0x0004B2AD File Offset: 0x000494AD
	[CompilerGenerated]
	public void Deconstruct(out Player Player, out bool OldCanSpawnProps, out bool NewCanSpawnProps)
	{
		Player = this.Player;
		OldCanSpawnProps = this.OldCanSpawnProps;
		NewCanSpawnProps = this.NewCanSpawnProps;
	}
}
