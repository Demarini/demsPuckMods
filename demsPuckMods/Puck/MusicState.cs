using System;
using Unity.Collections;
using Unity.Netcode;

public struct MusicState : INetworkSerializable, IEquatable<MusicState>
{
	public FixedString64Bytes TrackId;

	public float Position;

	public bool IsPlaying;

	public uint Sequence;

	public uint PositionSequence;

	public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
	{
		serializer.SerializeValue(ref TrackId, default(FastBufferWriter.ForFixedStrings));
		serializer.SerializeValue(ref Position, default(FastBufferWriter.ForPrimitives));
		serializer.SerializeValue(ref IsPlaying, default(FastBufferWriter.ForPrimitives));
		serializer.SerializeValue(ref Sequence, default(FastBufferWriter.ForPrimitives));
		serializer.SerializeValue(ref PositionSequence, default(FastBufferWriter.ForPrimitives));
	}

	public bool Equals(MusicState other)
	{
		if (TrackId == other.TrackId && Position == other.Position && IsPlaying == other.IsPlaying && Sequence == other.Sequence)
		{
			return PositionSequence == other.PositionSequence;
		}
		return false;
	}
}
