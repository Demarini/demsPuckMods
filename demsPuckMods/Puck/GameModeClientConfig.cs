using System;
using Unity.Netcode;

public struct GameModeClientConfig : INetworkSerializable, IEquatable<GameModeClientConfig>
{
	public bool GoalieCreaseProtection;

	public int MaxPeriods;

	public bool AllowVoteKick;

	public bool AllowTeamAndPositionChanges;

	public bool AllowSimulatedLatency;

	public PlayerPropAllowance PlayerPropAllowance;

	public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
	{
		serializer.SerializeValue(ref GoalieCreaseProtection, default(FastBufferWriter.ForPrimitives));
		serializer.SerializeValue(ref MaxPeriods, default(FastBufferWriter.ForPrimitives));
		serializer.SerializeValue(ref AllowVoteKick, default(FastBufferWriter.ForPrimitives));
		serializer.SerializeValue(ref AllowTeamAndPositionChanges, default(FastBufferWriter.ForPrimitives));
		serializer.SerializeValue(ref AllowSimulatedLatency, default(FastBufferWriter.ForPrimitives));
		serializer.SerializeValue(ref PlayerPropAllowance, default(FastBufferWriter.ForEnums));
	}

	public bool Equals(GameModeClientConfig other)
	{
		if (GoalieCreaseProtection == other.GoalieCreaseProtection && MaxPeriods == other.MaxPeriods && AllowVoteKick == other.AllowVoteKick && AllowTeamAndPositionChanges == other.AllowTeamAndPositionChanges && AllowSimulatedLatency == other.AllowSimulatedLatency)
		{
			return PlayerPropAllowance == other.PlayerPropAllowance;
		}
		return false;
	}
}
