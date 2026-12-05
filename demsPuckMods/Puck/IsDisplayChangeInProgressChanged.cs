using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000007 RID: 7
public readonly struct IsDisplayChangeInProgressChanged : IEquatable<IsDisplayChangeInProgressChanged>
{
	// Token: 0x06000011 RID: 17 RVA: 0x000021A3 File Offset: 0x000003A3
	public IsDisplayChangeInProgressChanged(bool OldIsDisplayChangeInProgress, bool NewIsDisplayChangeInProgress)
	{
		this.OldIsDisplayChangeInProgress = OldIsDisplayChangeInProgress;
		this.NewIsDisplayChangeInProgress = NewIsDisplayChangeInProgress;
	}

	// Token: 0x17000002 RID: 2
	// (get) Token: 0x06000012 RID: 18 RVA: 0x000021B3 File Offset: 0x000003B3
	// (set) Token: 0x06000013 RID: 19 RVA: 0x000021BB File Offset: 0x000003BB
	public bool OldIsDisplayChangeInProgress { get; set; }

	// Token: 0x17000003 RID: 3
	// (get) Token: 0x06000014 RID: 20 RVA: 0x000021C4 File Offset: 0x000003C4
	// (set) Token: 0x06000015 RID: 21 RVA: 0x000021CC File Offset: 0x000003CC
	public bool NewIsDisplayChangeInProgress { get; set; }

	// Token: 0x06000016 RID: 22 RVA: 0x000021D8 File Offset: 0x000003D8
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("IsDisplayChangeInProgressChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000017 RID: 23 RVA: 0x00002224 File Offset: 0x00000424
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldIsDisplayChangeInProgress = ");
		builder.Append(this.OldIsDisplayChangeInProgress.ToString());
		builder.Append(", NewIsDisplayChangeInProgress = ");
		builder.Append(this.NewIsDisplayChangeInProgress.ToString());
		return true;
	}

	// Token: 0x06000018 RID: 24 RVA: 0x00002280 File Offset: 0x00000480
	[CompilerGenerated]
	public static bool operator !=(IsDisplayChangeInProgressChanged left, IsDisplayChangeInProgressChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06000019 RID: 25 RVA: 0x0000228C File Offset: 0x0000048C
	[CompilerGenerated]
	public static bool operator ==(IsDisplayChangeInProgressChanged left, IsDisplayChangeInProgressChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600001A RID: 26 RVA: 0x00002296 File Offset: 0x00000496
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<bool>.Default.GetHashCode(this.<OldIsDisplayChangeInProgress>k__BackingField) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<NewIsDisplayChangeInProgress>k__BackingField);
	}

	// Token: 0x0600001B RID: 27 RVA: 0x000022BF File Offset: 0x000004BF
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is IsDisplayChangeInProgressChanged && this.Equals((IsDisplayChangeInProgressChanged)obj);
	}

	// Token: 0x0600001C RID: 28 RVA: 0x000022D7 File Offset: 0x000004D7
	[CompilerGenerated]
	public bool Equals(IsDisplayChangeInProgressChanged other)
	{
		return EqualityComparer<bool>.Default.Equals(this.<OldIsDisplayChangeInProgress>k__BackingField, other.<OldIsDisplayChangeInProgress>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<NewIsDisplayChangeInProgress>k__BackingField, other.<NewIsDisplayChangeInProgress>k__BackingField);
	}

	// Token: 0x0600001D RID: 29 RVA: 0x00002309 File Offset: 0x00000509
	[CompilerGenerated]
	public void Deconstruct(out bool OldIsDisplayChangeInProgress, out bool NewIsDisplayChangeInProgress)
	{
		OldIsDisplayChangeInProgress = this.OldIsDisplayChangeInProgress;
		NewIsDisplayChangeInProgress = this.NewIsDisplayChangeInProgress;
	}
}
