using System.Collections.Generic;

public class SynchronizedAudioClientDelivery
{
	private struct SourceDelivery
	{
		public AcknowledgedValue<AudioLevel> Volume;

		public AcknowledgedValue<AudioLevel> Pitch;
	}

	private readonly record struct SentLevels(ulong Key, byte ChangeMask);

	private readonly Dictionary<ulong, SourceDelivery> sourcesByKey = new Dictionary<ulong, SourceDelivery>();

	private readonly SentHistory<List<SentLevels>> sentHistory = new SentHistory<List<SentLevels>>();

	public bool TryGetPendingChange(in SynchronizedAudioLevelChange levels, out SynchronizedAudioLevelChange change)
	{
		change = levels;
		sourcesByKey.TryGetValue(GetKey(in change), out var value);
		bool flag = value.Volume.IsPending(in change.Volume);
		bool flag2 = value.Pitch.IsPending(in change.Pitch) && !IsSilent(change.Volume);
		change.ChangeMask = (byte)((flag ? 1u : 0u) | (uint)(flag2 ? 2 : 0));
		return change.ChangeMask != 0;
	}

	public uint RecordSent(List<SynchronizedAudioLevelChange> changes)
	{
		uint sequence;
		ref List<SentLevels> reference = ref sentHistory.Add(out sequence);
		if (reference == null)
		{
			reference = new List<SentLevels>();
		}
		reference.Clear();
		foreach (SynchronizedAudioLevelChange change2 in changes)
		{
			SynchronizedAudioLevelChange change = change2;
			reference.Add(new SentLevels(GetKey(in change), change.ChangeMask));
		}
		MarkChangesSent(changes, sequence);
		return sequence;
	}

	public void Acknowledge(ushort wireSequence)
	{
		if (!sentHistory.TryTakeAcknowledged(wireSequence, out var sequence, out var value))
		{
			return;
		}
		foreach (SentLevels item in value)
		{
			AcknowledgeLevels(item, sequence);
		}
	}

	public void Forget(ulong networkObjectId, ushort networkBehaviourId)
	{
		sourcesByKey.Remove(SynchronizedAudioRegistry.GetKey(networkObjectId, networkBehaviourId));
	}

	private void MarkChangesSent(List<SynchronizedAudioLevelChange> changes, uint sequence)
	{
		foreach (SynchronizedAudioLevelChange change2 in changes)
		{
			SynchronizedAudioLevelChange change = change2;
			ulong key = GetKey(in change);
			sourcesByKey.TryGetValue(key, out var value);
			if (change.HasVolume)
			{
				value.Volume.MarkSent(in change.Volume, sequence);
			}
			if (change.HasPitch)
			{
				value.Pitch.MarkSent(in change.Pitch, sequence);
			}
			sourcesByKey[key] = value;
		}
	}

	private void AcknowledgeLevels(SentLevels levels, uint sequence)
	{
		if (sourcesByKey.TryGetValue(levels.Key, out var value))
		{
			if ((levels.ChangeMask & 1) != 0)
			{
				value.Volume.Acknowledge(sequence);
			}
			if ((levels.ChangeMask & 2) != 0)
			{
				value.Pitch.Acknowledge(sequence);
			}
			sourcesByKey[levels.Key] = value;
		}
	}

	private static bool IsSilent(AudioLevel volume)
	{
		if (volume.Value == 0f)
		{
			return volume.IsInstant;
		}
		return false;
	}

	private static ulong GetKey(in SynchronizedAudioLevelChange change)
	{
		return SynchronizedAudioRegistry.GetKey(change.NetworkObjectId, change.NetworkBehaviourId);
	}
}
