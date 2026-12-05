using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000526 RID: 1318
public readonly struct TutorialCompletedChanged : IEquatable<TutorialCompletedChanged>
{
	// Token: 0x06002F55 RID: 12117 RVA: 0x0007B135 File Offset: 0x00079335
	public TutorialCompletedChanged(bool OldValue, bool NewValue)
	{
		this.OldValue = OldValue;
		this.NewValue = NewValue;
	}

	// Token: 0x1700072D RID: 1837
	// (get) Token: 0x06002F56 RID: 12118 RVA: 0x0007B145 File Offset: 0x00079345
	// (set) Token: 0x06002F57 RID: 12119 RVA: 0x0007B14D File Offset: 0x0007934D
	public bool OldValue { get; set; }

	// Token: 0x1700072E RID: 1838
	// (get) Token: 0x06002F58 RID: 12120 RVA: 0x0007B156 File Offset: 0x00079356
	// (set) Token: 0x06002F59 RID: 12121 RVA: 0x0007B15E File Offset: 0x0007935E
	public bool NewValue { get; set; }

	// Token: 0x06002F5A RID: 12122 RVA: 0x0007B168 File Offset: 0x00079368
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("TutorialCompletedChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002F5B RID: 12123 RVA: 0x0007B1B4 File Offset: 0x000793B4
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldValue = ");
		builder.Append(this.OldValue.ToString());
		builder.Append(", NewValue = ");
		builder.Append(this.NewValue.ToString());
		return true;
	}

	// Token: 0x06002F5C RID: 12124 RVA: 0x0007B210 File Offset: 0x00079410
	[CompilerGenerated]
	public static bool operator !=(TutorialCompletedChanged left, TutorialCompletedChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06002F5D RID: 12125 RVA: 0x0007B21C File Offset: 0x0007941C
	[CompilerGenerated]
	public static bool operator ==(TutorialCompletedChanged left, TutorialCompletedChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002F5E RID: 12126 RVA: 0x0007B226 File Offset: 0x00079426
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<bool>.Default.GetHashCode(this.<OldValue>k__BackingField) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<NewValue>k__BackingField);
	}

	// Token: 0x06002F5F RID: 12127 RVA: 0x0007B24F File Offset: 0x0007944F
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is TutorialCompletedChanged && this.Equals((TutorialCompletedChanged)obj);
	}

	// Token: 0x06002F60 RID: 12128 RVA: 0x0007B267 File Offset: 0x00079467
	[CompilerGenerated]
	public bool Equals(TutorialCompletedChanged other)
	{
		return EqualityComparer<bool>.Default.Equals(this.<OldValue>k__BackingField, other.<OldValue>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<NewValue>k__BackingField, other.<NewValue>k__BackingField);
	}

	// Token: 0x06002F61 RID: 12129 RVA: 0x0007B299 File Offset: 0x00079499
	[CompilerGenerated]
	public void Deconstruct(out bool OldValue, out bool NewValue)
	{
		OldValue = this.OldValue;
		NewValue = this.NewValue;
	}
}
