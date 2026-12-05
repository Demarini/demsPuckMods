using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000352 RID: 850
public readonly struct PlayerBodyIsStoppingChanged : IEveryoneEvent, IEquatable<PlayerBodyIsStoppingChanged>
{
	// Token: 0x06001D21 RID: 7457 RVA: 0x0004A92B File Offset: 0x00048B2B
	public PlayerBodyIsStoppingChanged(PlayerBody PlayerBody, bool OldIsStopping, bool NewIsStopping)
	{
		this.PlayerBody = PlayerBody;
		this.OldIsStopping = OldIsStopping;
		this.NewIsStopping = NewIsStopping;
	}

	// Token: 0x170004B3 RID: 1203
	// (get) Token: 0x06001D22 RID: 7458 RVA: 0x0004A942 File Offset: 0x00048B42
	// (set) Token: 0x06001D23 RID: 7459 RVA: 0x0004A94A File Offset: 0x00048B4A
	public PlayerBody PlayerBody { get; set; }

	// Token: 0x170004B4 RID: 1204
	// (get) Token: 0x06001D24 RID: 7460 RVA: 0x0004A953 File Offset: 0x00048B53
	// (set) Token: 0x06001D25 RID: 7461 RVA: 0x0004A95B File Offset: 0x00048B5B
	public bool OldIsStopping { get; set; }

	// Token: 0x170004B5 RID: 1205
	// (get) Token: 0x06001D26 RID: 7462 RVA: 0x0004A964 File Offset: 0x00048B64
	// (set) Token: 0x06001D27 RID: 7463 RVA: 0x0004A96C File Offset: 0x00048B6C
	public bool NewIsStopping { get; set; }

	// Token: 0x06001D28 RID: 7464 RVA: 0x0004A978 File Offset: 0x00048B78
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerBodyIsStoppingChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001D29 RID: 7465 RVA: 0x0004A9C4 File Offset: 0x00048BC4
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("PlayerBody = ");
		builder.Append(this.PlayerBody);
		builder.Append(", OldIsStopping = ");
		builder.Append(this.OldIsStopping.ToString());
		builder.Append(", NewIsStopping = ");
		builder.Append(this.NewIsStopping.ToString());
		return true;
	}

	// Token: 0x06001D2A RID: 7466 RVA: 0x0004AA39 File Offset: 0x00048C39
	[CompilerGenerated]
	public static bool operator !=(PlayerBodyIsStoppingChanged left, PlayerBodyIsStoppingChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06001D2B RID: 7467 RVA: 0x0004AA45 File Offset: 0x00048C45
	[CompilerGenerated]
	public static bool operator ==(PlayerBodyIsStoppingChanged left, PlayerBodyIsStoppingChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001D2C RID: 7468 RVA: 0x0004AA4F File Offset: 0x00048C4F
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<PlayerBody>.Default.GetHashCode(this.<PlayerBody>k__BackingField) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<OldIsStopping>k__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<NewIsStopping>k__BackingField);
	}

	// Token: 0x06001D2D RID: 7469 RVA: 0x0004AA8F File Offset: 0x00048C8F
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerBodyIsStoppingChanged && this.Equals((PlayerBodyIsStoppingChanged)obj);
	}

	// Token: 0x06001D2E RID: 7470 RVA: 0x0004AAA8 File Offset: 0x00048CA8
	[CompilerGenerated]
	public bool Equals(PlayerBodyIsStoppingChanged other)
	{
		return EqualityComparer<PlayerBody>.Default.Equals(this.<PlayerBody>k__BackingField, other.<PlayerBody>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<OldIsStopping>k__BackingField, other.<OldIsStopping>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<NewIsStopping>k__BackingField, other.<NewIsStopping>k__BackingField);
	}

	// Token: 0x06001D2F RID: 7471 RVA: 0x0004AAFD File Offset: 0x00048CFD
	[CompilerGenerated]
	public void Deconstruct(out PlayerBody PlayerBody, out bool OldIsStopping, out bool NewIsStopping)
	{
		PlayerBody = this.PlayerBody;
		OldIsStopping = this.OldIsStopping;
		NewIsStopping = this.NewIsStopping;
	}
}
