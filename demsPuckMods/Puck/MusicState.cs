using System;
using Unity.Collections;
using Unity.Netcode;

// Token: 0x02000063 RID: 99
public struct MusicState : INetworkSerializable, IEquatable<MusicState>
{
	// Token: 0x06000322 RID: 802 RVA: 0x00009CFC File Offset: 0x00007EFC
	public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
	{
		serializer.SerializeValue<FixedString64Bytes>(ref this.TrackId, default(FastBufferWriter.ForFixedStrings));
		serializer.SerializeValue<float>(ref this.Position, default(FastBufferWriter.ForPrimitives));
		serializer.SerializeValue<bool>(ref this.IsPlaying, default(FastBufferWriter.ForPrimitives));
		serializer.SerializeValue<uint>(ref this.Sequence, default(FastBufferWriter.ForPrimitives));
		serializer.SerializeValue<uint>(ref this.PositionSequence, default(FastBufferWriter.ForPrimitives));
	}

	// Token: 0x06000323 RID: 803 RVA: 0x00009D78 File Offset: 0x00007F78
	public bool Equals(MusicState other)
	{
		return this.TrackId == other.TrackId && this.Position == other.Position && this.IsPlaying == other.IsPlaying && this.Sequence == other.Sequence && this.PositionSequence == other.PositionSequence;
	}

	// Token: 0x04000183 RID: 387
	public FixedString64Bytes TrackId;

	// Token: 0x04000184 RID: 388
	public float Position;

	// Token: 0x04000185 RID: 389
	public bool IsPlaying;

	// Token: 0x04000186 RID: 390
	public uint Sequence;

	// Token: 0x04000187 RID: 391
	public uint PositionSequence;
}
