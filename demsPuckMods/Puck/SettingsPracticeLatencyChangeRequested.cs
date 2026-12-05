using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200048C RID: 1164
public readonly struct SettingsPracticeLatencyChangeRequested : IEquatable<SettingsPracticeLatencyChangeRequested>
{
	// Token: 0x06002928 RID: 10536 RVA: 0x0006DA13 File Offset: 0x0006BC13
	public SettingsPracticeLatencyChangeRequested(int Value)
	{
		this.Value = Value;
	}

	// Token: 0x17000648 RID: 1608
	// (get) Token: 0x06002929 RID: 10537 RVA: 0x0006DA1C File Offset: 0x0006BC1C
	// (set) Token: 0x0600292A RID: 10538 RVA: 0x0006DA13 File Offset: 0x0006BC13
	public int Value { get; set; }

	// Token: 0x0600292B RID: 10539 RVA: 0x0006DA24 File Offset: 0x0006BC24
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SettingsPracticeLatencyChangeRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x0600292C RID: 10540 RVA: 0x0006DA70 File Offset: 0x0006BC70
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Value = ");
		builder.Append(this.Value.ToString());
		return true;
	}

	// Token: 0x0600292D RID: 10541 RVA: 0x0006DAA5 File Offset: 0x0006BCA5
	[CompilerGenerated]
	public static bool operator !=(SettingsPracticeLatencyChangeRequested left, SettingsPracticeLatencyChangeRequested right)
	{
		return !(left == right);
	}

	// Token: 0x0600292E RID: 10542 RVA: 0x0006DAB1 File Offset: 0x0006BCB1
	[CompilerGenerated]
	public static bool operator ==(SettingsPracticeLatencyChangeRequested left, SettingsPracticeLatencyChangeRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600292F RID: 10543 RVA: 0x0006DABB File Offset: 0x0006BCBB
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<int>.Default.GetHashCode(this.<Value>k__BackingField);
	}

	// Token: 0x06002930 RID: 10544 RVA: 0x0006DACD File Offset: 0x0006BCCD
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is SettingsPracticeLatencyChangeRequested && this.Equals((SettingsPracticeLatencyChangeRequested)obj);
	}

	// Token: 0x06002931 RID: 10545 RVA: 0x0006DAE5 File Offset: 0x0006BCE5
	[CompilerGenerated]
	public bool Equals(SettingsPracticeLatencyChangeRequested other)
	{
		return EqualityComparer<int>.Default.Equals(this.<Value>k__BackingField, other.<Value>k__BackingField);
	}

	// Token: 0x06002932 RID: 10546 RVA: 0x0006DAFD File Offset: 0x0006BCFD
	[CompilerGenerated]
	public void Deconstruct(out int Value)
	{
		Value = this.Value;
	}
}
