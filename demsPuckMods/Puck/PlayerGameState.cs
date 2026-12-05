using System;
using Unity.Netcode;

// Token: 0x0200035B RID: 859
public struct PlayerGameState : INetworkSerializable, IEquatable<PlayerGameState>
{
	// Token: 0x06001DA4 RID: 7588 RVA: 0x0004B968 File Offset: 0x00049B68
	public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
	{
		if (serializer.IsReader)
		{
			FastBufferReader fastBufferReader = serializer.GetFastBufferReader();
			fastBufferReader.ReadValueSafe<PlayerPhase>(out this.Phase, default(FastBufferWriter.ForEnums));
			fastBufferReader.ReadValueSafe<PlayerTeam>(out this.Team, default(FastBufferWriter.ForEnums));
			fastBufferReader.ReadValueSafe<PlayerRole>(out this.Role, default(FastBufferWriter.ForEnums));
			return;
		}
		FastBufferWriter fastBufferWriter = serializer.GetFastBufferWriter();
		fastBufferWriter.WriteValueSafe<PlayerPhase>(this.Phase, default(FastBufferWriter.ForEnums));
		fastBufferWriter.WriteValueSafe<PlayerTeam>(this.Team, default(FastBufferWriter.ForEnums));
		fastBufferWriter.WriteValueSafe<PlayerRole>(this.Role, default(FastBufferWriter.ForEnums));
	}

	// Token: 0x06001DA5 RID: 7589 RVA: 0x0004BA13 File Offset: 0x00049C13
	public bool Equals(PlayerGameState other)
	{
		return this.Phase == other.Phase && this.Team == other.Team && this.Role == other.Role;
	}

	// Token: 0x06001DA6 RID: 7590 RVA: 0x0004BA41 File Offset: 0x00049C41
	public override string ToString()
	{
		return string.Format("Phase: {0}, Team: {1}, Role: {2}", this.Phase, this.Team, this.Role);
	}

	// Token: 0x04000AFD RID: 2813
	public PlayerPhase Phase;

	// Token: 0x04000AFE RID: 2814
	public PlayerTeam Team;

	// Token: 0x04000AFF RID: 2815
	public PlayerRole Role;
}
