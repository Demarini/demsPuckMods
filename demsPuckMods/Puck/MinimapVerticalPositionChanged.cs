using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000462 RID: 1122
public readonly struct MinimapVerticalPositionChanged : IEquatable<MinimapVerticalPositionChanged>
{
	// Token: 0x06002746 RID: 10054 RVA: 0x0006ACFB File Offset: 0x00068EFB
	public MinimapVerticalPositionChanged(float OldValue, float NewValue)
	{
		this.OldValue = OldValue;
		this.NewValue = NewValue;
	}

	// Token: 0x17000614 RID: 1556
	// (get) Token: 0x06002747 RID: 10055 RVA: 0x0006AD0B File Offset: 0x00068F0B
	// (set) Token: 0x06002748 RID: 10056 RVA: 0x0006AD13 File Offset: 0x00068F13
	public float OldValue { get; set; }

	// Token: 0x17000615 RID: 1557
	// (get) Token: 0x06002749 RID: 10057 RVA: 0x0006AD1C File Offset: 0x00068F1C
	// (set) Token: 0x0600274A RID: 10058 RVA: 0x0006AD24 File Offset: 0x00068F24
	public float NewValue { get; set; }

	// Token: 0x0600274B RID: 10059 RVA: 0x0006AD30 File Offset: 0x00068F30
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("MinimapVerticalPositionChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x0600274C RID: 10060 RVA: 0x0006AD7C File Offset: 0x00068F7C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldValue = ");
		builder.Append(this.OldValue.ToString());
		builder.Append(", NewValue = ");
		builder.Append(this.NewValue.ToString());
		return true;
	}

	// Token: 0x0600274D RID: 10061 RVA: 0x0006ADD8 File Offset: 0x00068FD8
	[CompilerGenerated]
	public static bool operator !=(MinimapVerticalPositionChanged left, MinimapVerticalPositionChanged right)
	{
		return !(left == right);
	}

	// Token: 0x0600274E RID: 10062 RVA: 0x0006ADE4 File Offset: 0x00068FE4
	[CompilerGenerated]
	public static bool operator ==(MinimapVerticalPositionChanged left, MinimapVerticalPositionChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600274F RID: 10063 RVA: 0x0006ADEE File Offset: 0x00068FEE
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<float>.Default.GetHashCode(this.<OldValue>k__BackingField) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(this.<NewValue>k__BackingField);
	}

	// Token: 0x06002750 RID: 10064 RVA: 0x0006AE17 File Offset: 0x00069017
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is MinimapVerticalPositionChanged && this.Equals((MinimapVerticalPositionChanged)obj);
	}

	// Token: 0x06002751 RID: 10065 RVA: 0x0006AE2F File Offset: 0x0006902F
	[CompilerGenerated]
	public bool Equals(MinimapVerticalPositionChanged other)
	{
		return EqualityComparer<float>.Default.Equals(this.<OldValue>k__BackingField, other.<OldValue>k__BackingField) && EqualityComparer<float>.Default.Equals(this.<NewValue>k__BackingField, other.<NewValue>k__BackingField);
	}

	// Token: 0x06002752 RID: 10066 RVA: 0x0006AE61 File Offset: 0x00069061
	[CompilerGenerated]
	public void Deconstruct(out float OldValue, out float NewValue)
	{
		OldValue = this.OldValue;
		NewValue = this.NewValue;
	}
}
