using System;
using System.Collections.Generic;
using Unity.Netcode;

// Token: 0x020003FD RID: 1021
public class SynchronizedPlayerState
{
	// Token: 0x0600234C RID: 9036 RVA: 0x000614DC File Offset: 0x0005F6DC
	public SynchronizedObjectSendState GetSendState(ulong networkObjectId)
	{
		SynchronizedObjectSendState result;
		if (this.sendStates.TryGetValue(networkObjectId, out result))
		{
			return result;
		}
		return new SynchronizedObjectSendState
		{
			LodSelection = SynchronizedObjectLodSelection.Default
		};
	}

	// Token: 0x0600234D RID: 9037 RVA: 0x00061510 File Offset: 0x0005F710
	public void SetSendState(ulong networkObjectId, SynchronizedObjectSendState sendState)
	{
		this.sendStates[networkObjectId] = sendState;
	}

	// Token: 0x0600234E RID: 9038 RVA: 0x0006151F File Offset: 0x0005F71F
	public void Forget(ulong networkObjectId)
	{
		this.sendStates.Remove(networkObjectId);
	}

	// Token: 0x0600234F RID: 9039 RVA: 0x0006152E File Offset: 0x0005F72E
	public void Dispose()
	{
		BaseRpcTarget rpcTarget = this.RpcTarget;
		if (rpcTarget != null)
		{
			rpcTarget.Dispose();
		}
		this.RpcTarget = null;
	}

	// Token: 0x04000E92 RID: 3730
	public Player Player;

	// Token: 0x04000E93 RID: 3731
	public BaseRpcTarget RpcTarget;

	// Token: 0x04000E94 RID: 3732
	public ushort SendSequenceNumber;

	// Token: 0x04000E95 RID: 3733
	public SynchronizedObjectTickHeader LastSentTickHeader;

	// Token: 0x04000E96 RID: 3734
	public bool HasSentTickHeader;

	// Token: 0x04000E97 RID: 3735
	private Dictionary<ulong, SynchronizedObjectSendState> sendStates = new Dictionary<ulong, SynchronizedObjectSendState>();
}
