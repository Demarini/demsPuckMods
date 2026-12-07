using System.Collections.Generic;

public readonly record struct UIHighlightsChangeRequested(string Source, IReadOnlyCollection<UIHighlight> Highlights);
