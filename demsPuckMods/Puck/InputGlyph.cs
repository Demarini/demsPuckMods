using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200029B RID: 667
public readonly struct InputGlyph : IEquatable<InputGlyph>
{
	// Token: 0x06001573 RID: 5491 RVA: 0x00032D93 File Offset: 0x00030F93
	public InputGlyph(InputGlyphKind Kind, string Engraving, float WidthRatio, InputMouseControl MouseControl, InputGlyphSide Side)
	{
		this.Kind = Kind;
		this.Engraving = Engraving;
		this.WidthRatio = WidthRatio;
		this.MouseControl = MouseControl;
		this.Side = Side;
	}

	// Token: 0x1700036C RID: 876
	// (get) Token: 0x06001574 RID: 5492 RVA: 0x00032DBA File Offset: 0x00030FBA
	// (set) Token: 0x06001575 RID: 5493 RVA: 0x00032DC2 File Offset: 0x00030FC2
	public InputGlyphKind Kind { get; set; }

	// Token: 0x1700036D RID: 877
	// (get) Token: 0x06001576 RID: 5494 RVA: 0x00032DCB File Offset: 0x00030FCB
	// (set) Token: 0x06001577 RID: 5495 RVA: 0x00032DD3 File Offset: 0x00030FD3
	public string Engraving { get; set; }

	// Token: 0x1700036E RID: 878
	// (get) Token: 0x06001578 RID: 5496 RVA: 0x00032DDC File Offset: 0x00030FDC
	// (set) Token: 0x06001579 RID: 5497 RVA: 0x00032DE4 File Offset: 0x00030FE4
	public float WidthRatio { get; set; }

	// Token: 0x1700036F RID: 879
	// (get) Token: 0x0600157A RID: 5498 RVA: 0x00032DED File Offset: 0x00030FED
	// (set) Token: 0x0600157B RID: 5499 RVA: 0x00032DF5 File Offset: 0x00030FF5
	public InputMouseControl MouseControl { get; set; }

	// Token: 0x17000370 RID: 880
	// (get) Token: 0x0600157C RID: 5500 RVA: 0x00032DFE File Offset: 0x00030FFE
	// (set) Token: 0x0600157D RID: 5501 RVA: 0x00032E06 File Offset: 0x00031006
	public InputGlyphSide Side { get; set; }

	// Token: 0x0600157E RID: 5502 RVA: 0x00032E0F File Offset: 0x0003100F
	public static InputGlyph Key(string engraving, float widthRatio = 1f, InputGlyphSide side = InputGlyphSide.None)
	{
		return new InputGlyph(InputGlyphKind.Key, engraving, widthRatio, InputMouseControl.None, side);
	}

	// Token: 0x0600157F RID: 5503 RVA: 0x00032E1B File Offset: 0x0003101B
	public static InputGlyph Mouse(InputMouseControl mouseControl)
	{
		return new InputGlyph(InputGlyphKind.Mouse, null, 1f, mouseControl, InputGlyphSide.None);
	}

	// Token: 0x06001580 RID: 5504 RVA: 0x00032E2C File Offset: 0x0003102C
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("InputGlyph");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001581 RID: 5505 RVA: 0x00032E78 File Offset: 0x00031078
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Kind = ");
		builder.Append(this.Kind.ToString());
		builder.Append(", Engraving = ");
		builder.Append(this.Engraving);
		builder.Append(", WidthRatio = ");
		builder.Append(this.WidthRatio.ToString());
		builder.Append(", MouseControl = ");
		builder.Append(this.MouseControl.ToString());
		builder.Append(", Side = ");
		builder.Append(this.Side.ToString());
		return true;
	}

	// Token: 0x06001582 RID: 5506 RVA: 0x00032F3B File Offset: 0x0003113B
	[CompilerGenerated]
	public static bool operator !=(InputGlyph left, InputGlyph right)
	{
		return !(left == right);
	}

	// Token: 0x06001583 RID: 5507 RVA: 0x00032F47 File Offset: 0x00031147
	[CompilerGenerated]
	public static bool operator ==(InputGlyph left, InputGlyph right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001584 RID: 5508 RVA: 0x00032F54 File Offset: 0x00031154
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (((EqualityComparer<InputGlyphKind>.Default.GetHashCode(this.<Kind>k__BackingField) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.<Engraving>k__BackingField)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(this.<WidthRatio>k__BackingField)) * -1521134295 + EqualityComparer<InputMouseControl>.Default.GetHashCode(this.<MouseControl>k__BackingField)) * -1521134295 + EqualityComparer<InputGlyphSide>.Default.GetHashCode(this.<Side>k__BackingField);
	}

	// Token: 0x06001585 RID: 5509 RVA: 0x00032FCD File Offset: 0x000311CD
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is InputGlyph && this.Equals((InputGlyph)obj);
	}

	// Token: 0x06001586 RID: 5510 RVA: 0x00032FE8 File Offset: 0x000311E8
	[CompilerGenerated]
	public bool Equals(InputGlyph other)
	{
		return EqualityComparer<InputGlyphKind>.Default.Equals(this.<Kind>k__BackingField, other.<Kind>k__BackingField) && EqualityComparer<string>.Default.Equals(this.<Engraving>k__BackingField, other.<Engraving>k__BackingField) && EqualityComparer<float>.Default.Equals(this.<WidthRatio>k__BackingField, other.<WidthRatio>k__BackingField) && EqualityComparer<InputMouseControl>.Default.Equals(this.<MouseControl>k__BackingField, other.<MouseControl>k__BackingField) && EqualityComparer<InputGlyphSide>.Default.Equals(this.<Side>k__BackingField, other.<Side>k__BackingField);
	}

	// Token: 0x06001587 RID: 5511 RVA: 0x0003306D File Offset: 0x0003126D
	[CompilerGenerated]
	public void Deconstruct(out InputGlyphKind Kind, out string Engraving, out float WidthRatio, out InputMouseControl MouseControl, out InputGlyphSide Side)
	{
		Kind = this.Kind;
		Engraving = this.Engraving;
		WidthRatio = this.WidthRatio;
		MouseControl = this.MouseControl;
		Side = this.Side;
	}
}
