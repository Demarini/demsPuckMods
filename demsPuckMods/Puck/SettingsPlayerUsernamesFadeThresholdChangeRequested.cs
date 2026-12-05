using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200048B RID: 1163
public readonly struct SettingsPlayerUsernamesFadeThresholdChangeRequested : IEquatable<SettingsPlayerUsernamesFadeThresholdChangeRequested>
{
	// Token: 0x0600291D RID: 10525 RVA: 0x0006D91F File Offset: 0x0006BB1F
	public SettingsPlayerUsernamesFadeThresholdChangeRequested(float Value)
	{
		this.Value = Value;
	}

	// Token: 0x17000647 RID: 1607
	// (get) Token: 0x0600291E RID: 10526 RVA: 0x0006D928 File Offset: 0x0006BB28
	// (set) Token: 0x0600291F RID: 10527 RVA: 0x0006D91F File Offset: 0x0006BB1F
	public float Value { get; set; }

	// Token: 0x06002920 RID: 10528 RVA: 0x0006D930 File Offset: 0x0006BB30
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SettingsPlayerUsernamesFadeThresholdChangeRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002921 RID: 10529 RVA: 0x0006D97C File Offset: 0x0006BB7C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Value = ");
		builder.Append(this.Value.ToString());
		return true;
	}

	// Token: 0x06002922 RID: 10530 RVA: 0x0006D9B1 File Offset: 0x0006BBB1
	[CompilerGenerated]
	public static bool operator !=(SettingsPlayerUsernamesFadeThresholdChangeRequested left, SettingsPlayerUsernamesFadeThresholdChangeRequested right)
	{
		return !(left == right);
	}

	// Token: 0x06002923 RID: 10531 RVA: 0x0006D9BD File Offset: 0x0006BBBD
	[CompilerGenerated]
	public static bool operator ==(SettingsPlayerUsernamesFadeThresholdChangeRequested left, SettingsPlayerUsernamesFadeThresholdChangeRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002924 RID: 10532 RVA: 0x0006D9C7 File Offset: 0x0006BBC7
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<float>.Default.GetHashCode(this.<Value>k__BackingField);
	}

	// Token: 0x06002925 RID: 10533 RVA: 0x0006D9D9 File Offset: 0x0006BBD9
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is SettingsPlayerUsernamesFadeThresholdChangeRequested && this.Equals((SettingsPlayerUsernamesFadeThresholdChangeRequested)obj);
	}

	// Token: 0x06002926 RID: 10534 RVA: 0x0006D9F1 File Offset: 0x0006BBF1
	[CompilerGenerated]
	public bool Equals(SettingsPlayerUsernamesFadeThresholdChangeRequested other)
	{
		return EqualityComparer<float>.Default.Equals(this.<Value>k__BackingField, other.<Value>k__BackingField);
	}

	// Token: 0x06002927 RID: 10535 RVA: 0x0006DA09 File Offset: 0x0006BC09
	[CompilerGenerated]
	public void Deconstruct(out float Value)
	{
		Value = this.Value;
	}
}
