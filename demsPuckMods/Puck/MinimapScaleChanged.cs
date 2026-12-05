using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000461 RID: 1121
public readonly struct MinimapScaleChanged : IEquatable<MinimapScaleChanged>
{
	// Token: 0x06002739 RID: 10041 RVA: 0x0006AB83 File Offset: 0x00068D83
	public MinimapScaleChanged(float OldValue, float NewValue)
	{
		this.OldValue = OldValue;
		this.NewValue = NewValue;
	}

	// Token: 0x17000612 RID: 1554
	// (get) Token: 0x0600273A RID: 10042 RVA: 0x0006AB93 File Offset: 0x00068D93
	// (set) Token: 0x0600273B RID: 10043 RVA: 0x0006AB9B File Offset: 0x00068D9B
	public float OldValue { get; set; }

	// Token: 0x17000613 RID: 1555
	// (get) Token: 0x0600273C RID: 10044 RVA: 0x0006ABA4 File Offset: 0x00068DA4
	// (set) Token: 0x0600273D RID: 10045 RVA: 0x0006ABAC File Offset: 0x00068DAC
	public float NewValue { get; set; }

	// Token: 0x0600273E RID: 10046 RVA: 0x0006ABB8 File Offset: 0x00068DB8
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("MinimapScaleChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x0600273F RID: 10047 RVA: 0x0006AC04 File Offset: 0x00068E04
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldValue = ");
		builder.Append(this.OldValue.ToString());
		builder.Append(", NewValue = ");
		builder.Append(this.NewValue.ToString());
		return true;
	}

	// Token: 0x06002740 RID: 10048 RVA: 0x0006AC60 File Offset: 0x00068E60
	[CompilerGenerated]
	public static bool operator !=(MinimapScaleChanged left, MinimapScaleChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06002741 RID: 10049 RVA: 0x0006AC6C File Offset: 0x00068E6C
	[CompilerGenerated]
	public static bool operator ==(MinimapScaleChanged left, MinimapScaleChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002742 RID: 10050 RVA: 0x0006AC76 File Offset: 0x00068E76
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<float>.Default.GetHashCode(this.<OldValue>k__BackingField) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(this.<NewValue>k__BackingField);
	}

	// Token: 0x06002743 RID: 10051 RVA: 0x0006AC9F File Offset: 0x00068E9F
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is MinimapScaleChanged && this.Equals((MinimapScaleChanged)obj);
	}

	// Token: 0x06002744 RID: 10052 RVA: 0x0006ACB7 File Offset: 0x00068EB7
	[CompilerGenerated]
	public bool Equals(MinimapScaleChanged other)
	{
		return EqualityComparer<float>.Default.Equals(this.<OldValue>k__BackingField, other.<OldValue>k__BackingField) && EqualityComparer<float>.Default.Equals(this.<NewValue>k__BackingField, other.<NewValue>k__BackingField);
	}

	// Token: 0x06002745 RID: 10053 RVA: 0x0006ACE9 File Offset: 0x00068EE9
	[CompilerGenerated]
	public void Deconstruct(out float OldValue, out float NewValue)
	{
		OldValue = this.OldValue;
		NewValue = this.NewValue;
	}
}
