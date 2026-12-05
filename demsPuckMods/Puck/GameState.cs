using System;
using Unity.Netcode;

// Token: 0x02000237 RID: 567
public struct GameState : INetworkSerializable, IEquatable<GameState>
{
	// Token: 0x060011FE RID: 4606 RVA: 0x0002A788 File Offset: 0x00028988
	public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
	{
		if (serializer.IsReader)
		{
			FastBufferReader fastBufferReader = serializer.GetFastBufferReader();
			fastBufferReader.ReadValueSafe<GamePhase>(out this.Phase, default(FastBufferWriter.ForEnums));
			fastBufferReader.ReadValueSafe<int>(out this.Tick, default(FastBufferWriter.ForPrimitives));
			fastBufferReader.ReadValueSafe<int>(out this.Period, default(FastBufferWriter.ForPrimitives));
			fastBufferReader.ReadValueSafe<int>(out this.BlueScore, default(FastBufferWriter.ForPrimitives));
			fastBufferReader.ReadValueSafe<int>(out this.RedScore, default(FastBufferWriter.ForPrimitives));
			fastBufferReader.ReadValueSafe<bool>(out this.IsOvertime, default(FastBufferWriter.ForPrimitives));
			return;
		}
		FastBufferWriter fastBufferWriter = serializer.GetFastBufferWriter();
		fastBufferWriter.WriteValueSafe<GamePhase>(this.Phase, default(FastBufferWriter.ForEnums));
		fastBufferWriter.WriteValueSafe<int>(this.Tick, default(FastBufferWriter.ForPrimitives));
		fastBufferWriter.WriteValueSafe<int>(this.Period, default(FastBufferWriter.ForPrimitives));
		fastBufferWriter.WriteValueSafe<int>(this.BlueScore, default(FastBufferWriter.ForPrimitives));
		fastBufferWriter.WriteValueSafe<int>(this.RedScore, default(FastBufferWriter.ForPrimitives));
		fastBufferWriter.WriteValueSafe<bool>(this.IsOvertime, default(FastBufferWriter.ForPrimitives));
	}

	// Token: 0x060011FF RID: 4607 RVA: 0x0002A8BC File Offset: 0x00028ABC
	public bool Equals(GameState other)
	{
		return this.Phase == other.Phase && this.Tick == other.Tick && this.Period == other.Period && this.BlueScore == other.BlueScore && this.RedScore == other.RedScore && this.IsOvertime == other.IsOvertime;
	}

	// Token: 0x04000647 RID: 1607
	public GamePhase Phase;

	// Token: 0x04000648 RID: 1608
	public int Tick;

	// Token: 0x04000649 RID: 1609
	public int Period;

	// Token: 0x0400064A RID: 1610
	public int BlueScore;

	// Token: 0x0400064B RID: 1611
	public int RedScore;

	// Token: 0x0400064C RID: 1612
	public bool IsOvertime;
}
