using System;
using System.Collections.Generic;

public class SynchronizedObjectRecordHistory
{
	private class Ring
	{
		public readonly SynchronizedObjectData[] Records = new SynchronizedObjectData[32];

		public readonly uint[] Sequences = new uint[32];

		public readonly bool[] IsValid = new bool[32];
	}

	private const int RingLength = 32;

	private const int MinimumReferenceAge = 1;

	private readonly Dictionary<ushort, Ring> ringsById = new Dictionary<ushort, Ring>();

	private readonly List<ushort> staleIds = new List<ushort>();

	private readonly Stack<Ring> freeRings = new Stack<Ring>();

	public void Add(uint sequence, in SynchronizedObjectData record)
	{
		if (!ringsById.TryGetValue(record.NetworkObjectId, out var value))
		{
			value = ((freeRings.Count > 0) ? freeRings.Pop() : new Ring());
			ringsById[record.NetworkObjectId] = value;
		}
		int slot = GetSlot(sequence);
		if (!value.IsValid[slot] || (short)((ushort)value.Sequences[slot] - (ushort)sequence) <= 0)
		{
			value.Records[slot] = record;
			value.Sequences[slot] = sequence;
			value.IsValid[slot] = true;
		}
	}

	public bool TryGet(ushort networkObjectId, ushort sequence, out SynchronizedObjectData record)
	{
		record = default(SynchronizedObjectData);
		if (!ringsById.TryGetValue(networkObjectId, out var value))
		{
			return false;
		}
		int slot = GetSlot(sequence);
		if (!value.IsValid[slot] || (ushort)value.Sequences[slot] != sequence)
		{
			return false;
		}
		record = value.Records[slot];
		return true;
	}

	public bool TryGetNewestAcknowledged(ushort networkObjectId, uint sequence, SynchronizedObjectSequenceWindow acknowledged, out int age, out SynchronizedObjectData record)
	{
		age = 0;
		record = default(SynchronizedObjectData);
		if (!acknowledged.HasLatest || !ringsById.TryGetValue(networkObjectId, out var value))
		{
			return false;
		}
		int num = (short)((ushort)sequence - acknowledged.Latest);
		if (num >= 32)
		{
			return false;
		}
		for (int i = Math.Max(1, num); i < 32; i++)
		{
			uint num2 = sequence - (uint)i;
			int slot = GetSlot(num2);
			if (value.IsValid[slot] && value.Sequences[slot] == num2 && acknowledged.Contains((ushort)num2))
			{
				age = i;
				record = value.Records[slot];
				return true;
			}
		}
		return false;
	}

	public void RemoveOlderThan(ushort sequence, int maximumAge)
	{
		staleIds.Clear();
		foreach (KeyValuePair<ushort, Ring> item in ringsById)
		{
			if (!HasEntryWithin(item.Value, sequence, maximumAge))
			{
				staleIds.Add(item.Key);
			}
		}
		foreach (ushort staleId in staleIds)
		{
			Forget(staleId);
		}
	}

	public void Forget(ushort networkObjectId)
	{
		if (ringsById.Remove(networkObjectId, out var value))
		{
			Release(value);
		}
	}

	public void Clear()
	{
		foreach (Ring value in ringsById.Values)
		{
			Release(value);
		}
		ringsById.Clear();
	}

	private void Release(Ring ring)
	{
		Array.Clear(ring.IsValid, 0, 32);
		freeRings.Push(ring);
	}

	private static int GetSlot(uint sequence)
	{
		return (int)(sequence % 32);
	}

	private static bool HasEntryWithin(Ring ring, ushort sequence, int maximumAge)
	{
		for (int i = 0; i < 32; i++)
		{
			if (ring.IsValid[i])
			{
				int num = (short)(sequence - (ushort)ring.Sequences[i]);
				if (num >= 0 && num <= maximumAge)
				{
					return true;
				}
			}
		}
		return false;
	}
}
