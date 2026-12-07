using System;
using Unity.Netcode;

public struct PuckShooterSettings : INetworkSerializable, IEquatable<PuckShooterSettings>
{
	public bool IsOn;

	public int Height;

	public int Speed;

	public int Rate;

	public int Sweep;

	public int Distance;

	public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
	{
		serializer.SerializeValue(ref IsOn, default(FastBufferWriter.ForPrimitives));
		serializer.SerializeValue(ref Height, default(FastBufferWriter.ForPrimitives));
		serializer.SerializeValue(ref Speed, default(FastBufferWriter.ForPrimitives));
		serializer.SerializeValue(ref Rate, default(FastBufferWriter.ForPrimitives));
		serializer.SerializeValue(ref Sweep, default(FastBufferWriter.ForPrimitives));
		serializer.SerializeValue(ref Distance, default(FastBufferWriter.ForPrimitives));
	}

	public bool Equals(PuckShooterSettings other)
	{
		if (IsOn == other.IsOn && Height == other.Height && Speed == other.Speed && Rate == other.Rate && Sweep == other.Sweep)
		{
			return Distance == other.Distance;
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (obj is PuckShooterSettings other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(IsOn, Height, Speed, Rate, Sweep, Distance);
	}
}
