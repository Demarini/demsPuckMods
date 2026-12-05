using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200052B RID: 1323
public readonly struct TutorialProgressChanged : IClientEvent, IEquatable<TutorialProgressChanged>
{
	// Token: 0x06002F7C RID: 12156 RVA: 0x0007B59B File Offset: 0x0007979B
	public TutorialProgressChanged(TutorialProgress OldProgress, TutorialProgress NewProgress)
	{
		this.OldProgress = OldProgress;
		this.NewProgress = NewProgress;
	}

	// Token: 0x17000733 RID: 1843
	// (get) Token: 0x06002F7D RID: 12157 RVA: 0x0007B5AB File Offset: 0x000797AB
	// (set) Token: 0x06002F7E RID: 12158 RVA: 0x0007B5B3 File Offset: 0x000797B3
	public TutorialProgress OldProgress { get; set; }

	// Token: 0x17000734 RID: 1844
	// (get) Token: 0x06002F7F RID: 12159 RVA: 0x0007B5BC File Offset: 0x000797BC
	// (set) Token: 0x06002F80 RID: 12160 RVA: 0x0007B5C4 File Offset: 0x000797C4
	public TutorialProgress NewProgress { get; set; }

	// Token: 0x06002F81 RID: 12161 RVA: 0x0007B5D0 File Offset: 0x000797D0
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("TutorialProgressChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002F82 RID: 12162 RVA: 0x0007B61C File Offset: 0x0007981C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldProgress = ");
		builder.Append(this.OldProgress.ToString());
		builder.Append(", NewProgress = ");
		builder.Append(this.NewProgress.ToString());
		return true;
	}

	// Token: 0x06002F83 RID: 12163 RVA: 0x0007B678 File Offset: 0x00079878
	[CompilerGenerated]
	public static bool operator !=(TutorialProgressChanged left, TutorialProgressChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06002F84 RID: 12164 RVA: 0x0007B684 File Offset: 0x00079884
	[CompilerGenerated]
	public static bool operator ==(TutorialProgressChanged left, TutorialProgressChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002F85 RID: 12165 RVA: 0x0007B68E File Offset: 0x0007988E
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<TutorialProgress>.Default.GetHashCode(this.<OldProgress>k__BackingField) * -1521134295 + EqualityComparer<TutorialProgress>.Default.GetHashCode(this.<NewProgress>k__BackingField);
	}

	// Token: 0x06002F86 RID: 12166 RVA: 0x0007B6B7 File Offset: 0x000798B7
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is TutorialProgressChanged && this.Equals((TutorialProgressChanged)obj);
	}

	// Token: 0x06002F87 RID: 12167 RVA: 0x0007B6CF File Offset: 0x000798CF
	[CompilerGenerated]
	public bool Equals(TutorialProgressChanged other)
	{
		return EqualityComparer<TutorialProgress>.Default.Equals(this.<OldProgress>k__BackingField, other.<OldProgress>k__BackingField) && EqualityComparer<TutorialProgress>.Default.Equals(this.<NewProgress>k__BackingField, other.<NewProgress>k__BackingField);
	}

	// Token: 0x06002F88 RID: 12168 RVA: 0x0007B701 File Offset: 0x00079901
	[CompilerGenerated]
	public void Deconstruct(out TutorialProgress OldProgress, out TutorialProgress NewProgress)
	{
		OldProgress = this.OldProgress;
		NewProgress = this.NewProgress;
	}
}
