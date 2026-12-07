using System;
using Unity.Netcode;

public struct PuckShooterShot : INetworkSerializable, IEquatable<PuckShooterShot>
{
	public int Height;

	public int Speed;

	public float Cooldown;

	public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
	{
		serializer.SerializeValue(ref Height, default(FastBufferWriter.ForPrimitives));
		serializer.SerializeValue(ref Speed, default(FastBufferWriter.ForPrimitives));
		serializer.SerializeValue(ref Cooldown, default(FastBufferWriter.ForPrimitives));
	}

	public bool Equals(PuckShooterShot other)
	{
		if (Height == other.Height && Speed == other.Speed)
		{
			return Cooldown.Equals(other.Cooldown);
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (obj is PuckShooterShot other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(Height, Speed, Cooldown);
	}
}
