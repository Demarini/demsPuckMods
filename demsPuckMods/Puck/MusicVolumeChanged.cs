using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000464 RID: 1124
public readonly struct MusicVolumeChanged : IEquatable<MusicVolumeChanged>
{
	// Token: 0x06002760 RID: 10080 RVA: 0x0006AFEB File Offset: 0x000691EB
	public MusicVolumeChanged(float OldValue, float NewValue)
	{
		this.OldValue = OldValue;
		this.NewValue = NewValue;
	}

	// Token: 0x17000618 RID: 1560
	// (get) Token: 0x06002761 RID: 10081 RVA: 0x0006AFFB File Offset: 0x000691FB
	// (set) Token: 0x06002762 RID: 10082 RVA: 0x0006B003 File Offset: 0x00069203
	public float OldValue { get; set; }

	// Token: 0x17000619 RID: 1561
	// (get) Token: 0x06002763 RID: 10083 RVA: 0x0006B00C File Offset: 0x0006920C
	// (set) Token: 0x06002764 RID: 10084 RVA: 0x0006B014 File Offset: 0x00069214
	public float NewValue { get; set; }

	// Token: 0x06002765 RID: 10085 RVA: 0x0006B020 File Offset: 0x00069220
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("MusicVolumeChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002766 RID: 10086 RVA: 0x0006B06C File Offset: 0x0006926C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldValue = ");
		builder.Append(this.OldValue.ToString());
		builder.Append(", NewValue = ");
		builder.Append(this.NewValue.ToString());
		return true;
	}

	// Token: 0x06002767 RID: 10087 RVA: 0x0006B0C8 File Offset: 0x000692C8
	[CompilerGenerated]
	public static bool operator !=(MusicVolumeChanged left, MusicVolumeChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06002768 RID: 10088 RVA: 0x0006B0D4 File Offset: 0x000692D4
	[CompilerGenerated]
	public static bool operator ==(MusicVolumeChanged left, MusicVolumeChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002769 RID: 10089 RVA: 0x0006B0DE File Offset: 0x000692DE
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<float>.Default.GetHashCode(this.<OldValue>k__BackingField) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(this.<NewValue>k__BackingField);
	}

	// Token: 0x0600276A RID: 10090 RVA: 0x0006B107 File Offset: 0x00069307
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is MusicVolumeChanged && this.Equals((MusicVolumeChanged)obj);
	}

	// Token: 0x0600276B RID: 10091 RVA: 0x0006B11F File Offset: 0x0006931F
	[CompilerGenerated]
	public bool Equals(MusicVolumeChanged other)
	{
		return EqualityComparer<float>.Default.Equals(this.<OldValue>k__BackingField, other.<OldValue>k__BackingField) && EqualityComparer<float>.Default.Equals(this.<NewValue>k__BackingField, other.<NewValue>k__BackingField);
	}

	// Token: 0x0600276C RID: 10092 RVA: 0x0006B151 File Offset: 0x00069351
	[CompilerGenerated]
	public void Deconstruct(out float OldValue, out float NewValue)
	{
		OldValue = this.OldValue;
		NewValue = this.NewValue;
	}
}
