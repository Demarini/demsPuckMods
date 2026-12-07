using System.Collections.Generic;

public readonly record struct ProbeRttsMeasured(IReadOnlyDictionary<string, int> ProbeIdRttMap);
