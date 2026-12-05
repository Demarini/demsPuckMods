using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000473 RID: 1139
public readonly struct SettingsFovChangeRequested : IEquatable<SettingsFovChangeRequested>
{
	// Token: 0x06002815 RID: 10261 RVA: 0x0006C23F File Offset: 0x0006A43F
	public SettingsFovChangeRequested(float Value)
	{
		this.Value = Value;
	}

	// Token: 0x1700062F RID: 1583
	// (get) Token: 0x06002816 RID: 10262 RVA: 0x0006C248 File Offset: 0x0006A448
	// (set) Token: 0x06002817 RID: 10263 RVA: 0x0006C23F File Offset: 0x0006A43F
	public float Value { get; set; }

	// Token: 0x06002818 RID: 10264 RVA: 0x0006C250 File Offset: 0x0006A450
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SettingsFovChangeRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002819 RID: 10265 RVA: 0x0006C29C File Offset: 0x0006A49C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Value = ");
		builder.Append(this.Value.ToString());
		return true;
	}

	// Token: 0x0600281A RID: 10266 RVA: 0x0006C2D1 File Offset: 0x0006A4D1
	[CompilerGenerated]
	public static bool operator !=(SettingsFovChangeRequested left, SettingsFovChangeRequested right)
	{
		return !(left == right);
	}

	// Token: 0x0600281B RID: 10267 RVA: 0x0006C2DD File Offset: 0x0006A4DD
	[CompilerGenerated]
	public static bool operator ==(SettingsFovChangeRequested left, SettingsFovChangeRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600281C RID: 10268 RVA: 0x0006C2E7 File Offset: 0x0006A4E7
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<float>.Default.GetHashCode(this.<Value>k__BackingField);
	}

	// Token: 0x0600281D RID: 10269 RVA: 0x0006C2F9 File Offset: 0x0006A4F9
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is SettingsFovChangeRequested && this.Equals((SettingsFovChangeRequested)obj);
	}

	// Token: 0x0600281E RID: 10270 RVA: 0x0006C311 File Offset: 0x0006A511
	[CompilerGenerated]
	public bool Equals(SettingsFovChangeRequested other)
	{
		return EqualityComparer<float>.Default.Equals(this.<Value>k__BackingField, other.<Value>k__BackingField);
	}

	// Token: 0x0600281F RID: 10271 RVA: 0x0006C329 File Offset: 0x0006A529
	[CompilerGenerated]
	public void Deconstruct(out float Value)
	{
		Value = this.Value;
	}
}
