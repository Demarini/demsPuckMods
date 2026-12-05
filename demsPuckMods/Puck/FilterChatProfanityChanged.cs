using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200044A RID: 1098
public readonly struct FilterChatProfanityChanged : IEquatable<FilterChatProfanityChanged>
{
	// Token: 0x06002606 RID: 9734 RVA: 0x000687B3 File Offset: 0x000669B3
	public FilterChatProfanityChanged(bool OldValue, bool NewValue)
	{
		this.OldValue = OldValue;
		this.NewValue = NewValue;
	}

	// Token: 0x170005E0 RID: 1504
	// (get) Token: 0x06002607 RID: 9735 RVA: 0x000687C3 File Offset: 0x000669C3
	// (set) Token: 0x06002608 RID: 9736 RVA: 0x000687CB File Offset: 0x000669CB
	public bool OldValue { get; set; }

	// Token: 0x170005E1 RID: 1505
	// (get) Token: 0x06002609 RID: 9737 RVA: 0x000687D4 File Offset: 0x000669D4
	// (set) Token: 0x0600260A RID: 9738 RVA: 0x000687DC File Offset: 0x000669DC
	public bool NewValue { get; set; }

	// Token: 0x0600260B RID: 9739 RVA: 0x000687E8 File Offset: 0x000669E8
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("FilterChatProfanityChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x0600260C RID: 9740 RVA: 0x00068834 File Offset: 0x00066A34
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldValue = ");
		builder.Append(this.OldValue.ToString());
		builder.Append(", NewValue = ");
		builder.Append(this.NewValue.ToString());
		return true;
	}

	// Token: 0x0600260D RID: 9741 RVA: 0x00068890 File Offset: 0x00066A90
	[CompilerGenerated]
	public static bool operator !=(FilterChatProfanityChanged left, FilterChatProfanityChanged right)
	{
		return !(left == right);
	}

	// Token: 0x0600260E RID: 9742 RVA: 0x0006889C File Offset: 0x00066A9C
	[CompilerGenerated]
	public static bool operator ==(FilterChatProfanityChanged left, FilterChatProfanityChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600260F RID: 9743 RVA: 0x000688A6 File Offset: 0x00066AA6
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<bool>.Default.GetHashCode(this.<OldValue>k__BackingField) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<NewValue>k__BackingField);
	}

	// Token: 0x06002610 RID: 9744 RVA: 0x000688CF File Offset: 0x00066ACF
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is FilterChatProfanityChanged && this.Equals((FilterChatProfanityChanged)obj);
	}

	// Token: 0x06002611 RID: 9745 RVA: 0x000688E7 File Offset: 0x00066AE7
	[CompilerGenerated]
	public bool Equals(FilterChatProfanityChanged other)
	{
		return EqualityComparer<bool>.Default.Equals(this.<OldValue>k__BackingField, other.<OldValue>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<NewValue>k__BackingField, other.<NewValue>k__BackingField);
	}

	// Token: 0x06002612 RID: 9746 RVA: 0x00068919 File Offset: 0x00066B19
	[CompilerGenerated]
	public void Deconstruct(out bool OldValue, out bool NewValue)
	{
		OldValue = this.OldValue;
		NewValue = this.NewValue;
	}
}
