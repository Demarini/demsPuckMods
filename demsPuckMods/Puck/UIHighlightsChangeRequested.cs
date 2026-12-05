using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200000C RID: 12
public readonly struct UIHighlightsChangeRequested : IEquatable<UIHighlightsChangeRequested>
{
	// Token: 0x06000052 RID: 82 RVA: 0x0000290B File Offset: 0x00000B0B
	public UIHighlightsChangeRequested(string Source, IReadOnlyCollection<UIHighlight> Highlights)
	{
		this.Source = Source;
		this.Highlights = Highlights;
	}

	// Token: 0x1700000C RID: 12
	// (get) Token: 0x06000053 RID: 83 RVA: 0x0000291B File Offset: 0x00000B1B
	// (set) Token: 0x06000054 RID: 84 RVA: 0x00002923 File Offset: 0x00000B23
	public string Source { get; set; }

	// Token: 0x1700000D RID: 13
	// (get) Token: 0x06000055 RID: 85 RVA: 0x0000292C File Offset: 0x00000B2C
	// (set) Token: 0x06000056 RID: 86 RVA: 0x00002934 File Offset: 0x00000B34
	public IReadOnlyCollection<UIHighlight> Highlights { get; set; }

	// Token: 0x06000057 RID: 87 RVA: 0x00002940 File Offset: 0x00000B40
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("UIHighlightsChangeRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000058 RID: 88 RVA: 0x0000298C File Offset: 0x00000B8C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Source = ");
		builder.Append(this.Source);
		builder.Append(", Highlights = ");
		builder.Append(this.Highlights);
		return true;
	}

	// Token: 0x06000059 RID: 89 RVA: 0x000029C1 File Offset: 0x00000BC1
	[CompilerGenerated]
	public static bool operator !=(UIHighlightsChangeRequested left, UIHighlightsChangeRequested right)
	{
		return !(left == right);
	}

	// Token: 0x0600005A RID: 90 RVA: 0x000029CD File Offset: 0x00000BCD
	[CompilerGenerated]
	public static bool operator ==(UIHighlightsChangeRequested left, UIHighlightsChangeRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600005B RID: 91 RVA: 0x000029D7 File Offset: 0x00000BD7
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<string>.Default.GetHashCode(this.<Source>k__BackingField) * -1521134295 + EqualityComparer<IReadOnlyCollection<UIHighlight>>.Default.GetHashCode(this.<Highlights>k__BackingField);
	}

	// Token: 0x0600005C RID: 92 RVA: 0x00002A00 File Offset: 0x00000C00
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is UIHighlightsChangeRequested && this.Equals((UIHighlightsChangeRequested)obj);
	}

	// Token: 0x0600005D RID: 93 RVA: 0x00002A18 File Offset: 0x00000C18
	[CompilerGenerated]
	public bool Equals(UIHighlightsChangeRequested other)
	{
		return EqualityComparer<string>.Default.Equals(this.<Source>k__BackingField, other.<Source>k__BackingField) && EqualityComparer<IReadOnlyCollection<UIHighlight>>.Default.Equals(this.<Highlights>k__BackingField, other.<Highlights>k__BackingField);
	}

	// Token: 0x0600005E RID: 94 RVA: 0x00002A4A File Offset: 0x00000C4A
	[CompilerGenerated]
	public void Deconstruct(out string Source, out IReadOnlyCollection<UIHighlight> Highlights)
	{
		Source = this.Source;
		Highlights = this.Highlights;
	}
}
