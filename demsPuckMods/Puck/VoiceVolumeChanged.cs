using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020004B2 RID: 1202
public readonly struct VoiceVolumeChanged : IEquatable<VoiceVolumeChanged>
{
	// Token: 0x06002AFC RID: 11004 RVA: 0x00070B23 File Offset: 0x0006ED23
	public VoiceVolumeChanged(float OldValue, float NewValue)
	{
		this.OldValue = OldValue;
		this.NewValue = NewValue;
	}

	// Token: 0x17000687 RID: 1671
	// (get) Token: 0x06002AFD RID: 11005 RVA: 0x00070B33 File Offset: 0x0006ED33
	// (set) Token: 0x06002AFE RID: 11006 RVA: 0x00070B3B File Offset: 0x0006ED3B
	public float OldValue { get; set; }

	// Token: 0x17000688 RID: 1672
	// (get) Token: 0x06002AFF RID: 11007 RVA: 0x00070B44 File Offset: 0x0006ED44
	// (set) Token: 0x06002B00 RID: 11008 RVA: 0x00070B4C File Offset: 0x0006ED4C
	public float NewValue { get; set; }

	// Token: 0x06002B01 RID: 11009 RVA: 0x00070B58 File Offset: 0x0006ED58
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("VoiceVolumeChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002B02 RID: 11010 RVA: 0x00070BA4 File Offset: 0x0006EDA4
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldValue = ");
		builder.Append(this.OldValue.ToString());
		builder.Append(", NewValue = ");
		builder.Append(this.NewValue.ToString());
		return true;
	}

	// Token: 0x06002B03 RID: 11011 RVA: 0x00070C00 File Offset: 0x0006EE00
	[CompilerGenerated]
	public static bool operator !=(VoiceVolumeChanged left, VoiceVolumeChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06002B04 RID: 11012 RVA: 0x00070C0C File Offset: 0x0006EE0C
	[CompilerGenerated]
	public static bool operator ==(VoiceVolumeChanged left, VoiceVolumeChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002B05 RID: 11013 RVA: 0x00070C16 File Offset: 0x0006EE16
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<float>.Default.GetHashCode(this.<OldValue>k__BackingField) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(this.<NewValue>k__BackingField);
	}

	// Token: 0x06002B06 RID: 11014 RVA: 0x00070C3F File Offset: 0x0006EE3F
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is VoiceVolumeChanged && this.Equals((VoiceVolumeChanged)obj);
	}

	// Token: 0x06002B07 RID: 11015 RVA: 0x00070C57 File Offset: 0x0006EE57
	[CompilerGenerated]
	public bool Equals(VoiceVolumeChanged other)
	{
		return EqualityComparer<float>.Default.Equals(this.<OldValue>k__BackingField, other.<OldValue>k__BackingField) && EqualityComparer<float>.Default.Equals(this.<NewValue>k__BackingField, other.<NewValue>k__BackingField);
	}

	// Token: 0x06002B08 RID: 11016 RVA: 0x00070C89 File Offset: 0x0006EE89
	[CompilerGenerated]
	public void Deconstruct(out float OldValue, out float NewValue)
	{
		OldValue = this.OldValue;
		NewValue = this.NewValue;
	}
}
