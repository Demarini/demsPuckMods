using System;
using Unity.Netcode;
using UnityEngine;

public struct PropSweepState : INetworkSerializable, IEquatable<PropSweepState>
{
	public bool IsSweeping;

	public Vector3 HomePosition;

	public Quaternion HomeRotation;

	public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
	{
		serializer.SerializeValue(ref IsSweeping, default(FastBufferWriter.ForPrimitives));
		serializer.SerializeValue(ref HomePosition);
		serializer.SerializeValue(ref HomeRotation);
	}

	public bool Equals(PropSweepState other)
	{
		if (IsSweeping == other.IsSweeping && HomePosition.Equals(other.HomePosition))
		{
			return HomeRotation.Equals(other.HomeRotation);
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (obj is PropSweepState other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(IsSweeping, HomePosition, HomeRotation);
	}
}
