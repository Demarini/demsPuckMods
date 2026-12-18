using System.Collections.Generic;

public readonly record struct ItemRevealRequested(IReadOnlyList<int> ItemIds);
