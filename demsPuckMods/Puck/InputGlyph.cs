public readonly record struct InputGlyph(InputGlyphKind Kind, string Engraving, float WidthRatio, InputMouseControl MouseControl, InputGlyphSide Side)
{
	public static InputGlyph Key(string engraving, float widthRatio = 1f, InputGlyphSide side = InputGlyphSide.None)
	{
		return new InputGlyph(InputGlyphKind.Key, engraving, widthRatio, InputMouseControl.None, side);
	}

	public static InputGlyph Mouse(InputMouseControl mouseControl)
	{
		return new InputGlyph(InputGlyphKind.Mouse, null, 1f, mouseControl, InputGlyphSide.None);
	}
}
