using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000466 RID: 1126
public readonly struct NetworkBufferingChanged : IEquatable<NetworkBufferingChanged>
{
	// Token: 0x0600277A RID: 10106 RVA: 0x0006B2DB File Offset: 0x000694DB
	public NetworkBufferingChanged(NetworkBuffering OldValue, NetworkBuffering NewValue)
	{
		this.OldValue = OldValue;
		this.NewValue = NewValue;
	}

	// Token: 0x1700061C RID: 1564
	// (get) Token: 0x0600277B RID: 10107 RVA: 0x0006B2EB File Offset: 0x000694EB
	// (set) Token: 0x0600277C RID: 10108 RVA: 0x0006B2F3 File Offset: 0x000694F3
	public NetworkBuffering OldValue { get; set; }

	// Token: 0x1700061D RID: 1565
	// (get) Token: 0x0600277D RID: 10109 RVA: 0x0006B2FC File Offset: 0x000694FC
	// (set) Token: 0x0600277E RID: 10110 RVA: 0x0006B304 File Offset: 0x00069504
	public NetworkBuffering NewValue { get; set; }

	// Token: 0x0600277F RID: 10111 RVA: 0x0006B310 File Offset: 0x00069510
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("NetworkBufferingChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002780 RID: 10112 RVA: 0x0006B35C File Offset: 0x0006955C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldValue = ");
		builder.Append(this.OldValue.ToString());
		builder.Append(", NewValue = ");
		builder.Append(this.NewValue.ToString());
		return true;
	}

	// Token: 0x06002781 RID: 10113 RVA: 0x0006B3B8 File Offset: 0x000695B8
	[CompilerGenerated]
	public static bool operator !=(NetworkBufferingChanged left, NetworkBufferingChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06002782 RID: 10114 RVA: 0x0006B3C4 File Offset: 0x000695C4
	[CompilerGenerated]
	public static bool operator ==(NetworkBufferingChanged left, NetworkBufferingChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002783 RID: 10115 RVA: 0x0006B3CE File Offset: 0x000695CE
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<NetworkBuffering>.Default.GetHashCode(this.<OldValue>k__BackingField) * -1521134295 + EqualityComparer<NetworkBuffering>.Default.GetHashCode(this.<NewValue>k__BackingField);
	}

	// Token: 0x06002784 RID: 10116 RVA: 0x0006B3F7 File Offset: 0x000695F7
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is NetworkBufferingChanged && this.Equals((NetworkBufferingChanged)obj);
	}

	// Token: 0x06002785 RID: 10117 RVA: 0x0006B40F File Offset: 0x0006960F
	[CompilerGenerated]
	public bool Equals(NetworkBufferingChanged other)
	{
		return EqualityComparer<NetworkBuffering>.Default.Equals(this.<OldValue>k__BackingField, other.<OldValue>k__BackingField) && EqualityComparer<NetworkBuffering>.Default.Equals(this.<NewValue>k__BackingField, other.<NewValue>k__BackingField);
	}

	// Token: 0x06002786 RID: 10118 RVA: 0x0006B441 File Offset: 0x00069641
	[CompilerGenerated]
	public void Deconstruct(out NetworkBuffering OldValue, out NetworkBuffering NewValue)
	{
		OldValue = this.OldValue;
		NewValue = this.NewValue;
	}
}
