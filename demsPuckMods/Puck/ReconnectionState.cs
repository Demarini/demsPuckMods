using System;
using System.Collections.Generic;
using System.Linq;

public readonly record struct ReconnectionState()
{
	public ReconnectionPhase Phase { get; init; } = ReconnectionPhase.None;

	public IReadOnlyList<string> ClientRequiredModIds { get; init; } = Array.Empty<string>();

	public IReadOnlyList<string> PendingReadinessModIds { get; init; } = Array.Empty<string>();

	public IReadOnlyList<string> PendingEnablingModIds { get; init; } = Array.Empty<string>();

	public string[] PendingModIds => PendingReadinessModIds.Union(PendingEnablingModIds).ToArray();

	public bool IsPendingModId(string modId)
	{
		if (!PendingReadinessModIds.Contains(modId))
		{
			return PendingEnablingModIds.Contains(modId);
		}
		return true;
	}

	public bool Equals(ReconnectionState other)
	{
		if (Phase == other.Phase && ClientRequiredModIds.SequenceEqual(other.ClientRequiredModIds) && PendingReadinessModIds.SequenceEqual(other.PendingReadinessModIds))
		{
			return PendingEnablingModIds.SequenceEqual(other.PendingEnablingModIds);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(Phase, ClientRequiredModIds.Count, PendingReadinessModIds.Count, PendingEnablingModIds.Count);
	}

	public override string ToString()
	{
		return string.Format("Phase: {0}, ClientRequiredModIds: [{1}], PendingReadinessModIds: [{2}], PendingEnablingModIds: [{3}]", Phase, string.Join(", ", ClientRequiredModIds), string.Join(", ", PendingReadinessModIds), string.Join(", ", PendingEnablingModIds));
	}
}
