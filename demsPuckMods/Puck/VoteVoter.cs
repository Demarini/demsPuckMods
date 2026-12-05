using System;
using Unity.Collections;
using Unity.Netcode;

// Token: 0x0200027F RID: 639
public struct VoteVoter : INetworkSerializable, IEquatable<VoteVoter>
{
	// Token: 0x060014B2 RID: 5298 RVA: 0x00031B44 File Offset: 0x0002FD44
	public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
	{
		serializer.SerializeValue<int>(ref this.VoteId, default(FastBufferWriter.ForPrimitives));
		serializer.SerializeValue<FixedString32Bytes>(ref this.SteamId, default(FastBufferWriter.ForFixedStrings));
		serializer.SerializeValue<VoteBallot>(ref this.Ballot, default(FastBufferWriter.ForEnums));
	}

	// Token: 0x060014B3 RID: 5299 RVA: 0x00031B93 File Offset: 0x0002FD93
	public bool Equals(VoteVoter other)
	{
		return this.VoteId == other.VoteId && this.SteamId == other.SteamId && this.Ballot == other.Ballot;
	}

	// Token: 0x0400076F RID: 1903
	public int VoteId;

	// Token: 0x04000770 RID: 1904
	public FixedString32Bytes SteamId;

	// Token: 0x04000771 RID: 1905
	public VoteBallot Ballot;
}
