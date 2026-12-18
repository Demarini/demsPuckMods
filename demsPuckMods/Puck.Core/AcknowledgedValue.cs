using System;

public struct AcknowledgedValue<T> where T : IEquatable<T>
{
	private T acknowledged;

	private uint acknowledgedSequence;

	private bool hasAcknowledged;

	private T lastSent;

	private uint lastSentSequence;

	private uint lastSentChangedSequence;

	private bool hasSent;

	public bool IsPending(in T current)
	{
		if (hasAcknowledged)
		{
			ref T reference = ref acknowledged;
			T other = current;
			if (reference.Equals(other))
			{
				return lastSentChangedSequence > acknowledgedSequence;
			}
		}
		return true;
	}

	public void MarkSent(in T value, uint sequence)
	{
		if (hasSent)
		{
			ref T reference = ref lastSent;
			T other = value;
			if (reference.Equals(other))
			{
				goto IL_0028;
			}
		}
		lastSentChangedSequence = sequence;
		goto IL_0028;
		IL_0028:
		lastSent = value;
		lastSentSequence = sequence;
		hasSent = true;
	}

	public void Acknowledge(uint sequence)
	{
		if (hasSent && sequence >= lastSentChangedSequence && sequence <= lastSentSequence && (!hasAcknowledged || sequence > acknowledgedSequence))
		{
			acknowledged = lastSent;
			acknowledgedSequence = sequence;
			hasAcknowledged = true;
		}
	}
}
