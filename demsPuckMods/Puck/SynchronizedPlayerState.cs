using System.Collections.Generic;
using Unity.Netcode;

public class SynchronizedPlayerState
{
	public Player Player;

	public BaseRpcTarget RpcTarget;

	public uint SendTickCount;

	public SynchronizedObjectTickHeader LastSentTickHeader;

	public bool HasSentTickHeader;

	public readonly SynchronizedObjectRecordHistory SentHistory = new SynchronizedObjectRecordHistory();

	public readonly SynchronizedObjectSequenceWindow Acknowledged = new SynchronizedObjectSequenceWindow();

	private Dictionary<ulong, SynchronizedObjectSendState> sendStates = new Dictionary<ulong, SynchronizedObjectSendState>();

	public ushort SendSequenceNumber => (ushort)SendTickCount;

	public SynchronizedObjectSendState GetOrAddSendState(ulong networkObjectId)
	{
		if (sendStates.TryGetValue(networkObjectId, out var value))
		{
			return value;
		}
		value = new SynchronizedObjectSendState();
		sendStates[networkObjectId] = value;
		return value;
	}

	public void Forget(ulong networkObjectId)
	{
		sendStates.Remove(networkObjectId);
		SentHistory.Forget((ushort)networkObjectId);
	}

	public void Dispose()
	{
		RpcTarget?.Dispose();
		RpcTarget = null;
	}
}
