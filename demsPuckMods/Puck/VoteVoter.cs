using System;
using Unity.Collections;
using Unity.Netcode;

public struct VoteVoter : INetworkSerializable, IEquatable<VoteVoter>
{
	public int VoteId;

	public FixedString32Bytes SteamId;

	public VoteBallot Ballot;

	public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
	{
		serializer.SerializeValue(ref VoteId, default(FastBufferWriter.ForPrimitives));
		serializer.SerializeValue(ref SteamId, default(FastBufferWriter.ForFixedStrings));
		serializer.SerializeValue(ref Ballot, default(FastBufferWriter.ForEnums));
	}

	public bool Equals(VoteVoter other)
	{
		if (VoteId == other.VoteId && SteamId == other.SteamId)
		{
			return Ballot == other.Ballot;
		}
		return false;
	}
}
