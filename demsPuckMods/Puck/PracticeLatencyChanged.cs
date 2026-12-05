using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000468 RID: 1128
public readonly struct PracticeLatencyChanged : IEquatable<PracticeLatencyChanged>
{
	// Token: 0x06002794 RID: 10132 RVA: 0x0006B5CB File Offset: 0x000697CB
	public PracticeLatencyChanged(int OldValue, int NewValue)
	{
		this.OldValue = OldValue;
		this.NewValue = NewValue;
	}

	// Token: 0x17000620 RID: 1568
	// (get) Token: 0x06002795 RID: 10133 RVA: 0x0006B5DB File Offset: 0x000697DB
	// (set) Token: 0x06002796 RID: 10134 RVA: 0x0006B5E3 File Offset: 0x000697E3
	public int OldValue { get; set; }

	// Token: 0x17000621 RID: 1569
	// (get) Token: 0x06002797 RID: 10135 RVA: 0x0006B5EC File Offset: 0x000697EC
	// (set) Token: 0x06002798 RID: 10136 RVA: 0x0006B5F4 File Offset: 0x000697F4
	public int NewValue { get; set; }

	// Token: 0x06002799 RID: 10137 RVA: 0x0006B600 File Offset: 0x00069800
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PracticeLatencyChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x0600279A RID: 10138 RVA: 0x0006B64C File Offset: 0x0006984C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldValue = ");
		builder.Append(this.OldValue.ToString());
		builder.Append(", NewValue = ");
		builder.Append(this.NewValue.ToString());
		return true;
	}

	// Token: 0x0600279B RID: 10139 RVA: 0x0006B6A8 File Offset: 0x000698A8
	[CompilerGenerated]
	public static bool operator !=(PracticeLatencyChanged left, PracticeLatencyChanged right)
	{
		return !(left == right);
	}

	// Token: 0x0600279C RID: 10140 RVA: 0x0006B6B4 File Offset: 0x000698B4
	[CompilerGenerated]
	public static bool operator ==(PracticeLatencyChanged left, PracticeLatencyChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600279D RID: 10141 RVA: 0x0006B6BE File Offset: 0x000698BE
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<int>.Default.GetHashCode(this.<OldValue>k__BackingField) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.<NewValue>k__BackingField);
	}

	// Token: 0x0600279E RID: 10142 RVA: 0x0006B6E7 File Offset: 0x000698E7
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PracticeLatencyChanged && this.Equals((PracticeLatencyChanged)obj);
	}

	// Token: 0x0600279F RID: 10143 RVA: 0x0006B6FF File Offset: 0x000698FF
	[CompilerGenerated]
	public bool Equals(PracticeLatencyChanged other)
	{
		return EqualityComparer<int>.Default.Equals(this.<OldValue>k__BackingField, other.<OldValue>k__BackingField) && EqualityComparer<int>.Default.Equals(this.<NewValue>k__BackingField, other.<NewValue>k__BackingField);
	}

	// Token: 0x060027A0 RID: 10144 RVA: 0x0006B731 File Offset: 0x00069931
	[CompilerGenerated]
	public void Deconstruct(out int OldValue, out int NewValue)
	{
		OldValue = this.OldValue;
		NewValue = this.NewValue;
	}
}
