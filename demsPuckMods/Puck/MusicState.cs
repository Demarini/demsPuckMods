using System;
using Unity.Collections;
using Unity.Netcode;

public struct MusicState : INetworkSerializable, IEquatable<MusicState>
{
	public FixedString64Bytes SongId;

	public float Position;

	public bool IsPlaying;

	public uint Sequence;

	public uint PositionSequence;

	public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
	{
		serializer.SerializeValue(ref SongId, default(FastBufferWriter.ForFixedStrings));
		serializer.SerializeValue(ref Position, default(FastBufferWriter.ForPrimitives));
		serializer.SerializeValue(ref IsPlaying, default(FastBufferWriter.ForPrimitives));
		serializer.SerializeValue(ref Sequence, default(FastBufferWriter.ForPrimitives));
		serializer.SerializeValue(ref PositionSequence, default(FastBufferWriter.ForPrimitives));
	}

	public bool Equals(MusicState other)
	{
		if (SongId == other.SongId && Position == other.Position && IsPlaying == other.IsPlaying && Sequence == other.Sequence)
		{
			return PositionSequence == other.PositionSequence;
		}
		return false;
	}
}
