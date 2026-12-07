using System.Collections.Generic;

public readonly record struct AreaMarkersChangeRequested(string Source, IReadOnlyList<MarkerArea> Areas);
