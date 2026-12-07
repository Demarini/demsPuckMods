using System.Collections.Generic;

public readonly record struct MatchmakingSelectedPoolsChanged(IReadOnlyList<string> OldPoolIds, IReadOnlyList<string> NewPoolIds);
