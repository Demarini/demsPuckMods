using System.Collections.Generic;

public class SynchronizedAudioLevelSynchronizer
{
	private const int MaximumUnreliableMessageBytes = 900;

	private readonly List<SynchronizedAudioLevelChange> changes = new List<SynchronizedAudioLevelChange>();

	private readonly Dictionary<ulong, SynchronizedAudioClientDelivery> deliveriesByClientId = new Dictionary<ulong, SynchronizedAudioClientDelivery>();

	private readonly List<ulong> synchronizedClientIds = new List<ulong>();

	private int nextSourceIndex;

	private uint latestReceivedSequence;

	private bool hasReceivedSequence;

	public IReadOnlyList<ulong> SynchronizedClientIds => synchronizedClientIds;

	public void Server_AddClient(ulong clientId)
	{
		if (!deliveriesByClientId.ContainsKey(clientId))
		{
			deliveriesByClientId[clientId] = new SynchronizedAudioClientDelivery();
			synchronizedClientIds.Add(clientId);
		}
	}

	public void Server_RemoveClient(ulong clientId)
	{
		deliveriesByClientId.Remove(clientId);
		synchronizedClientIds.Remove(clientId);
	}

	public void Server_Forget(SynchronizedAudio synchronizedAudio)
	{
		foreach (SynchronizedAudioClientDelivery value in deliveriesByClientId.Values)
		{
			value.Forget(synchronizedAudio.NetworkObjectId, synchronizedAudio.NetworkBehaviourId);
		}
	}

	public void Clear()
	{
		changes.Clear();
		deliveriesByClientId.Clear();
		synchronizedClientIds.Clear();
		nextSourceIndex = 0;
		hasReceivedSequence = false;
	}

	public void Server_AdvanceSourceIndex()
	{
		nextSourceIndex++;
	}

	public bool Server_TryTakePendingChanges(ulong clientId, out SynchronizedAudioLevelChanges levelChanges)
	{
		levelChanges = default(SynchronizedAudioLevelChanges);
		changes.Clear();
		if (!deliveriesByClientId.TryGetValue(clientId, out var value))
		{
			return false;
		}
		IReadOnlyList<SynchronizedAudio> synchronizedAudios = SynchronizedAudioRegistry.SynchronizedAudios;
		int count = synchronizedAudios.Count;
		int num = 0;
		for (int i = 0; i < count; i++)
		{
			SynchronizedAudio synchronizedAudio = synchronizedAudios[(nextSourceIndex + i) % count];
			if (value.TryGetPendingChange(synchronizedAudio.Server_GetLevels(), out var change))
			{
				num += SynchronizedAudioLevelChanges.GetMaximumByteCount(in change);
				if (num > 900)
				{
					break;
				}
				changes.Add(change);
			}
		}
		if (changes.Count == 0)
		{
			return false;
		}
		uint num2 = value.RecordSent(changes);
		levelChanges = new SynchronizedAudioLevelChanges
		{
			Changes = changes,
			Sequence = (ushort)num2
		};
		return true;
	}

	public void Server_Acknowledge(ulong clientId, ushort sequence)
	{
		if (deliveriesByClientId.TryGetValue(clientId, out var value))
		{
			value.Acknowledge(sequence);
		}
	}

	public bool Client_TryApply(SynchronizedAudioLevelChanges levelChanges)
	{
		if (levelChanges.Changes == null)
		{
			return true;
		}
		uint sequence = ExpandReceivedSequence(levelChanges.Sequence);
		bool result = true;
		foreach (SynchronizedAudioLevelChange change2 in levelChanges.Changes)
		{
			SynchronizedAudioLevelChange change = change2;
			if (SynchronizedAudioRegistry.TryGet(change.NetworkObjectId, change.NetworkBehaviourId, out var synchronizedAudio))
			{
				synchronizedAudio.Client_ApplyLevelChange(in change, sequence);
			}
			else
			{
				result = false;
			}
		}
		return result;
	}

	private uint ExpandReceivedSequence(ushort wireSequence)
	{
		if (!hasReceivedSequence)
		{
			latestReceivedSequence = wireSequence;
			hasReceivedSequence = true;
			return latestReceivedSequence;
		}
		uint num = NetworkUtils.ExpandSequence(wireSequence, latestReceivedSequence);
		if (num > latestReceivedSequence)
		{
			latestReceivedSequence = num;
		}
		return num;
	}
}
