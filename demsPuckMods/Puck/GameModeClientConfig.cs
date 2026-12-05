using System;
using Unity.Netcode;

// Token: 0x0200021D RID: 541
public struct GameModeClientConfig : INetworkSerializable, IEquatable<GameModeClientConfig>
{
	// Token: 0x060010B6 RID: 4278 RVA: 0x000264EC File Offset: 0x000246EC
	public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
	{
		serializer.SerializeValue<bool>(ref this.GoalieCreaseProtection, default(FastBufferWriter.ForPrimitives));
		serializer.SerializeValue<int>(ref this.MaxPeriods, default(FastBufferWriter.ForPrimitives));
		serializer.SerializeValue<bool>(ref this.AllowVoteKick, default(FastBufferWriter.ForPrimitives));
		serializer.SerializeValue<bool>(ref this.AllowTeamAndPositionChanges, default(FastBufferWriter.ForPrimitives));
		serializer.SerializeValue<bool>(ref this.AllowSimulatedLatency, default(FastBufferWriter.ForPrimitives));
		serializer.SerializeValue<PlayerPropAllowance>(ref this.PlayerPropAllowance, default(FastBufferWriter.ForEnums));
	}

	// Token: 0x060010B7 RID: 4279 RVA: 0x00026580 File Offset: 0x00024780
	public bool Equals(GameModeClientConfig other)
	{
		return this.GoalieCreaseProtection == other.GoalieCreaseProtection && this.MaxPeriods == other.MaxPeriods && this.AllowVoteKick == other.AllowVoteKick && this.AllowTeamAndPositionChanges == other.AllowTeamAndPositionChanges && this.AllowSimulatedLatency == other.AllowSimulatedLatency && this.PlayerPropAllowance == other.PlayerPropAllowance;
	}

	// Token: 0x040005ED RID: 1517
	public bool GoalieCreaseProtection;

	// Token: 0x040005EE RID: 1518
	public int MaxPeriods;

	// Token: 0x040005EF RID: 1519
	public bool AllowVoteKick;

	// Token: 0x040005F0 RID: 1520
	public bool AllowTeamAndPositionChanges;

	// Token: 0x040005F1 RID: 1521
	public bool AllowSimulatedLatency;

	// Token: 0x040005F2 RID: 1522
	public PlayerPropAllowance PlayerPropAllowance;
}
