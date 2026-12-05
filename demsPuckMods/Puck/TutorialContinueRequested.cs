using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000527 RID: 1319
public readonly struct TutorialContinueRequested : IEquatable<TutorialContinueRequested>
{
	// Token: 0x06002F62 RID: 12130 RVA: 0x0007B2AB File Offset: 0x000794AB
	public TutorialContinueRequested(int LessonIndex, int ObjectiveIndex)
	{
		this.LessonIndex = LessonIndex;
		this.ObjectiveIndex = ObjectiveIndex;
	}

	// Token: 0x1700072F RID: 1839
	// (get) Token: 0x06002F63 RID: 12131 RVA: 0x0007B2BB File Offset: 0x000794BB
	// (set) Token: 0x06002F64 RID: 12132 RVA: 0x0007B2C3 File Offset: 0x000794C3
	public int LessonIndex { get; set; }

	// Token: 0x17000730 RID: 1840
	// (get) Token: 0x06002F65 RID: 12133 RVA: 0x0007B2CC File Offset: 0x000794CC
	// (set) Token: 0x06002F66 RID: 12134 RVA: 0x0007B2D4 File Offset: 0x000794D4
	public int ObjectiveIndex { get; set; }

	// Token: 0x06002F67 RID: 12135 RVA: 0x0007B2E0 File Offset: 0x000794E0
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("TutorialContinueRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002F68 RID: 12136 RVA: 0x0007B32C File Offset: 0x0007952C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("LessonIndex = ");
		builder.Append(this.LessonIndex.ToString());
		builder.Append(", ObjectiveIndex = ");
		builder.Append(this.ObjectiveIndex.ToString());
		return true;
	}

	// Token: 0x06002F69 RID: 12137 RVA: 0x0007B388 File Offset: 0x00079588
	[CompilerGenerated]
	public static bool operator !=(TutorialContinueRequested left, TutorialContinueRequested right)
	{
		return !(left == right);
	}

	// Token: 0x06002F6A RID: 12138 RVA: 0x0007B394 File Offset: 0x00079594
	[CompilerGenerated]
	public static bool operator ==(TutorialContinueRequested left, TutorialContinueRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002F6B RID: 12139 RVA: 0x0007B39E File Offset: 0x0007959E
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<int>.Default.GetHashCode(this.<LessonIndex>k__BackingField) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.<ObjectiveIndex>k__BackingField);
	}

	// Token: 0x06002F6C RID: 12140 RVA: 0x0007B3C7 File Offset: 0x000795C7
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is TutorialContinueRequested && this.Equals((TutorialContinueRequested)obj);
	}

	// Token: 0x06002F6D RID: 12141 RVA: 0x0007B3DF File Offset: 0x000795DF
	[CompilerGenerated]
	public bool Equals(TutorialContinueRequested other)
	{
		return EqualityComparer<int>.Default.Equals(this.<LessonIndex>k__BackingField, other.<LessonIndex>k__BackingField) && EqualityComparer<int>.Default.Equals(this.<ObjectiveIndex>k__BackingField, other.<ObjectiveIndex>k__BackingField);
	}

	// Token: 0x06002F6E RID: 12142 RVA: 0x0007B411 File Offset: 0x00079611
	[CompilerGenerated]
	public void Deconstruct(out int LessonIndex, out int ObjectiveIndex)
	{
		LessonIndex = this.LessonIndex;
		ObjectiveIndex = this.ObjectiveIndex;
	}
}
