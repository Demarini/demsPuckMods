using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200046F RID: 1135
public readonly struct SettingsChatOpacityChangeRequested : IEquatable<SettingsChatOpacityChangeRequested>
{
	// Token: 0x060027E9 RID: 10217 RVA: 0x0006BE6F File Offset: 0x0006A06F
	public SettingsChatOpacityChangeRequested(float Value)
	{
		this.Value = Value;
	}

	// Token: 0x1700062B RID: 1579
	// (get) Token: 0x060027EA RID: 10218 RVA: 0x0006BE78 File Offset: 0x0006A078
	// (set) Token: 0x060027EB RID: 10219 RVA: 0x0006BE6F File Offset: 0x0006A06F
	public float Value { get; set; }

	// Token: 0x060027EC RID: 10220 RVA: 0x0006BE80 File Offset: 0x0006A080
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SettingsChatOpacityChangeRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060027ED RID: 10221 RVA: 0x0006BECC File Offset: 0x0006A0CC
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Value = ");
		builder.Append(this.Value.ToString());
		return true;
	}

	// Token: 0x060027EE RID: 10222 RVA: 0x0006BF01 File Offset: 0x0006A101
	[CompilerGenerated]
	public static bool operator !=(SettingsChatOpacityChangeRequested left, SettingsChatOpacityChangeRequested right)
	{
		return !(left == right);
	}

	// Token: 0x060027EF RID: 10223 RVA: 0x0006BF0D File Offset: 0x0006A10D
	[CompilerGenerated]
	public static bool operator ==(SettingsChatOpacityChangeRequested left, SettingsChatOpacityChangeRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x060027F0 RID: 10224 RVA: 0x0006BF17 File Offset: 0x0006A117
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<float>.Default.GetHashCode(this.<Value>k__BackingField);
	}

	// Token: 0x060027F1 RID: 10225 RVA: 0x0006BF29 File Offset: 0x0006A129
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is SettingsChatOpacityChangeRequested && this.Equals((SettingsChatOpacityChangeRequested)obj);
	}

	// Token: 0x060027F2 RID: 10226 RVA: 0x0006BF41 File Offset: 0x0006A141
	[CompilerGenerated]
	public bool Equals(SettingsChatOpacityChangeRequested other)
	{
		return EqualityComparer<float>.Default.Equals(this.<Value>k__BackingField, other.<Value>k__BackingField);
	}

	// Token: 0x060027F3 RID: 10227 RVA: 0x0006BF59 File Offset: 0x0006A159
	[CompilerGenerated]
	public void Deconstruct(out float Value)
	{
		Value = this.Value;
	}
}
