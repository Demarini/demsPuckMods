using Unity.Netcode;
using UnityEngine;

public struct SynchronizedObjectData : INetworkSerializable
{
	public const ushort CHANGE_MASK_POSITION_X = 1;

	public const ushort CHANGE_MASK_POSITION_Y = 2;

	public const ushort CHANGE_MASK_POSITION_Z = 4;

	public const ushort CHANGE_MASK_ROTATION = 8;

	public const ushort CHANGE_MASK_LINEAR_VELOCITY_X = 16;

	public const ushort CHANGE_MASK_LINEAR_VELOCITY_Y = 32;

	public const ushort CHANGE_MASK_LINEAR_VELOCITY_Z = 64;

	public const ushort CHANGE_MASK_ANGULAR_VELOCITY_X = 128;

	public const ushort CHANGE_MASK_ANGULAR_VELOCITY_Y = 256;

	public const ushort CHANGE_MASK_ANGULAR_VELOCITY_Z = 512;

	public const ushort CHANGE_MASK_HIGH_PRECISION_ROTATION = 1024;

	public const ushort CHANGE_MASK_TICK_RATE_DIVISOR = 2048;

	public const ushort CHANGE_MASK_ASLEEP = 4096;

	public const ushort CHANGE_MASK_POSITION = 7;

	public const ushort CHANGE_MASK_LINEAR_VELOCITY = 112;

	public const ushort CHANGE_MASK_ANGULAR_VELOCITY = 896;

	public const ushort CHANGE_MASK_MOTION_COMPONENTS = 1023;

	public const ushort CHANGE_MASK_ALL_COMPONENTS = 3071;

	private const float PositionChangeThreshold = 0.002f;

	private const float RotationChangeThreshold = 0.05f;

	private const float LinearVelocityChangeThreshold = 0.05f;

	private const float AngularVelocityChangeThreshold = 0.1f;

	private const float PositionMinX = -25f;

	private const float PositionMaxX = 25f;

	private const float PositionMinY = -50f;

	private const float PositionMaxY = 50f;

	private const float PositionMinZ = -50f;

	private const float PositionMaxZ = 50f;

	private const float RotationMin = -1f;

	private const float RotationMax = 1f;

	private const float LinearVelocityMin = -100f;

	private const float LinearVelocityMax = 100f;

	private const float AngularVelocityMin = -100f;

	private const float AngularVelocityMax = 100f;

	public ushort NetworkObjectId;

	public ushort ChangeMask;

	public byte TickRateDivisor;

	public short X;

	public short Y;

	public short Z;

	public uint CompressedRotation;

	public short Rx;

	public short Ry;

	public short Rz;

	public short Rw;

	public short Vx;

	public short Vy;

	public short Vz;

	public short Ax;

	public short Ay;

	public short Az;

	public bool HasAllComponents => (ChangeMask & 0xBFF) == 3071;

	public bool IsAsleep => (ChangeMask & 0x1000) != 0;

	public Quaternion Rotation => GetRotation((ChangeMask & 0x400) != 0);

	public Vector3 LinearVelocity => new Vector3(NetworkUtils.DecompressShortToFloat(Vx, -100f, 100f), NetworkUtils.DecompressShortToFloat(Vy, -100f, 100f), NetworkUtils.DecompressShortToFloat(Vz, -100f, 100f));

	public Vector3 AngularVelocity => new Vector3(NetworkUtils.DecompressShortToFloat(Ax, -100f, 100f), NetworkUtils.DecompressShortToFloat(Ay, -100f, 100f), NetworkUtils.DecompressShortToFloat(Az, -100f, 100f));

	public Vector3 GetPosition()
	{
		return new Vector3(NetworkUtils.DecompressShortToFloat(X, -25f, 25f), NetworkUtils.DecompressShortToFloat(Y, -50f, 50f), NetworkUtils.DecompressShortToFloat(Z, -50f, 50f));
	}

	private Quaternion GetRotation(bool useHighPrecisionRotation)
	{
		if (useHighPrecisionRotation)
		{
			return Quaternion.Normalize(new Quaternion(NetworkUtils.DecompressShortToFloat(Rx, -1f, 1f), NetworkUtils.DecompressShortToFloat(Ry, -1f, 1f), NetworkUtils.DecompressShortToFloat(Rz, -1f, 1f), NetworkUtils.DecompressShortToFloat(Rw, -1f, 1f)));
		}
		Quaternion quaternion = Quaternion.identity;
		QuaternionCompressor.DecompressQuaternion(ref quaternion, CompressedRotation);
		return quaternion;
	}

	public SynchronizedObjectData(ulong networkObjectId, Vector3 position, Quaternion rotation, Vector3 linearVelocity, Vector3 angularVelocity)
	{
		NetworkObjectId = (ushort)networkObjectId;
		ChangeMask = 4095;
		X = NetworkUtils.CompressFloatToShort(position.x, -25f, 25f);
		Y = NetworkUtils.CompressFloatToShort(position.y, -50f, 50f);
		Z = NetworkUtils.CompressFloatToShort(position.z, -50f, 50f);
		Rx = NetworkUtils.CompressFloatToShort(rotation.x, -1f, 1f);
		Ry = NetworkUtils.CompressFloatToShort(rotation.y, -1f, 1f);
		Rz = NetworkUtils.CompressFloatToShort(rotation.z, -1f, 1f);
		Rw = NetworkUtils.CompressFloatToShort(rotation.w, -1f, 1f);
		CompressedRotation = QuaternionCompressor.CompressQuaternion(ref rotation);
		Vx = NetworkUtils.CompressFloatToShort(linearVelocity.x, -100f, 100f);
		Vy = NetworkUtils.CompressFloatToShort(linearVelocity.y, -100f, 100f);
		Vz = NetworkUtils.CompressFloatToShort(linearVelocity.z, -100f, 100f);
		Ax = NetworkUtils.CompressFloatToShort(angularVelocity.x, -100f, 100f);
		Ay = NetworkUtils.CompressFloatToShort(angularVelocity.y, -100f, 100f);
		Az = NetworkUtils.CompressFloatToShort(angularVelocity.z, -100f, 100f);
		TickRateDivisor = 1;
	}

	public SynchronizedObjectData WithTickRateDivisor(byte tickRateDivisor)
	{
		SynchronizedObjectData result = this;
		result.TickRateDivisor = tickRateDivisor;
		return result;
	}

	public ushort GetChangeMask(SynchronizedObjectData other, bool useHighPrecisionRotation)
	{
		ushort num = GetAxisChangeMask(GetPosition(), other.GetPosition(), 0.002f, 1, 2, 4);
		if (HasRotationChanged(other, useHighPrecisionRotation) && GetAngleDegrees(GetRotation(useHighPrecisionRotation), other.GetRotation(useHighPrecisionRotation)) > 0.05f)
		{
			num |= 8;
		}
		num |= GetAxisChangeMask(LinearVelocity, other.LinearVelocity, 0.05f, 16, 32, 64);
		num |= GetAxisChangeMask(AngularVelocity, other.AngularVelocity, 0.1f, 128, 256, 512);
		if (TickRateDivisor != other.TickRateDivisor)
		{
			num |= 0x800;
		}
		return num;
	}

	public SynchronizedObjectData WithAsleep()
	{
		SynchronizedObjectData result = this;
		result.ChangeMask |= 4096;
		return result;
	}

	public SynchronizedObjectData WithComponentMask(ushort componentMask, bool useHighPrecisionRotation)
	{
		SynchronizedObjectData result = this;
		result.ChangeMask = (ushort)(componentMask & 0xBFF);
		if (useHighPrecisionRotation && (result.ChangeMask & 8) != 0)
		{
			result.ChangeMask |= 1024;
		}
		return result;
	}

	public SynchronizedObjectData Merge(SynchronizedObjectData changes)
	{
		SynchronizedObjectData result = this;
		if ((changes.ChangeMask & 1) != 0)
		{
			result.X = changes.X;
		}
		if ((changes.ChangeMask & 2) != 0)
		{
			result.Y = changes.Y;
		}
		if ((changes.ChangeMask & 4) != 0)
		{
			result.Z = changes.Z;
		}
		if ((changes.ChangeMask & 8) != 0)
		{
			result.CompressedRotation = changes.CompressedRotation;
			result.Rx = changes.Rx;
			result.Ry = changes.Ry;
			result.Rz = changes.Rz;
			result.Rw = changes.Rw;
		}
		if ((changes.ChangeMask & 0x10) != 0)
		{
			result.Vx = changes.Vx;
		}
		if ((changes.ChangeMask & 0x20) != 0)
		{
			result.Vy = changes.Vy;
		}
		if ((changes.ChangeMask & 0x40) != 0)
		{
			result.Vz = changes.Vz;
		}
		if ((changes.ChangeMask & 0x80) != 0)
		{
			result.Ax = changes.Ax;
		}
		if ((changes.ChangeMask & 0x100) != 0)
		{
			result.Ay = changes.Ay;
		}
		if ((changes.ChangeMask & 0x200) != 0)
		{
			result.Az = changes.Az;
		}
		if ((changes.ChangeMask & 0x800) != 0)
		{
			result.TickRateDivisor = changes.TickRateDivisor;
		}
		ushort num = (((changes.ChangeMask & 8) != 0) ? changes.ChangeMask : ChangeMask);
		result.ChangeMask = (ushort)(0xBFF | (num & 0x400));
		return result;
	}

	private bool HasRotationChanged(SynchronizedObjectData other, bool useHighPrecisionRotation)
	{
		if (useHighPrecisionRotation)
		{
			if (Rx == other.Rx && Ry == other.Ry && Rz == other.Rz)
			{
				return Rw != other.Rw;
			}
			return true;
		}
		return CompressedRotation != other.CompressedRotation;
	}

	private static ushort GetAxisChangeMask(Vector3 value, Vector3 otherValue, float changeThreshold, ushort xAxisMask, ushort yAxisMask, ushort zAxisMask)
	{
		ushort num = 0;
		if (Mathf.Abs(value.x - otherValue.x) > changeThreshold)
		{
			num |= xAxisMask;
		}
		if (Mathf.Abs(value.y - otherValue.y) > changeThreshold)
		{
			num |= yAxisMask;
		}
		if (Mathf.Abs(value.z - otherValue.z) > changeThreshold)
		{
			num |= zAxisMask;
		}
		return num;
	}

	private static float GetAngleDegrees(Quaternion a, Quaternion b)
	{
		if (Quaternion.Dot(a, b) < 0f)
		{
			b = new Quaternion(0f - b.x, 0f - b.y, 0f - b.z, 0f - b.w);
		}
		float num = a.x - b.x;
		float num2 = a.y - b.y;
		float num3 = a.z - b.z;
		float num4 = a.w - b.w;
		float b2 = 0.5f * Mathf.Sqrt(num * num + num2 * num2 + num3 * num3 + num4 * num4);
		return 4f * Mathf.Asin(Mathf.Min(1f, b2)) * 57.29578f;
	}

	public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
	{
		if (serializer.IsReader)
		{
			Read(serializer.GetFastBufferReader());
		}
		else
		{
			Write(serializer.GetFastBufferWriter());
		}
	}

	private void Read(FastBufferReader reader)
	{
		reader.ReadValueSafe(out NetworkObjectId, default(FastBufferWriter.ForPrimitives));
		reader.ReadValueSafe(out ChangeMask, default(FastBufferWriter.ForPrimitives));
		if ((ChangeMask & 1) != 0)
		{
			reader.ReadValueSafe(out X, default(FastBufferWriter.ForPrimitives));
		}
		if ((ChangeMask & 2) != 0)
		{
			reader.ReadValueSafe(out Y, default(FastBufferWriter.ForPrimitives));
		}
		if ((ChangeMask & 4) != 0)
		{
			reader.ReadValueSafe(out Z, default(FastBufferWriter.ForPrimitives));
		}
		if ((ChangeMask & 8) != 0)
		{
			if ((ChangeMask & 0x400) != 0)
			{
				reader.ReadValueSafe(out Rx, default(FastBufferWriter.ForPrimitives));
				reader.ReadValueSafe(out Ry, default(FastBufferWriter.ForPrimitives));
				reader.ReadValueSafe(out Rz, default(FastBufferWriter.ForPrimitives));
				reader.ReadValueSafe(out Rw, default(FastBufferWriter.ForPrimitives));
			}
			else
			{
				reader.ReadValueSafe(out CompressedRotation, default(FastBufferWriter.ForPrimitives));
			}
		}
		if ((ChangeMask & 0x10) != 0)
		{
			reader.ReadValueSafe(out Vx, default(FastBufferWriter.ForPrimitives));
		}
		if ((ChangeMask & 0x20) != 0)
		{
			reader.ReadValueSafe(out Vy, default(FastBufferWriter.ForPrimitives));
		}
		if ((ChangeMask & 0x40) != 0)
		{
			reader.ReadValueSafe(out Vz, default(FastBufferWriter.ForPrimitives));
		}
		if ((ChangeMask & 0x80) != 0)
		{
			reader.ReadValueSafe(out Ax, default(FastBufferWriter.ForPrimitives));
		}
		if ((ChangeMask & 0x100) != 0)
		{
			reader.ReadValueSafe(out Ay, default(FastBufferWriter.ForPrimitives));
		}
		if ((ChangeMask & 0x200) != 0)
		{
			reader.ReadValueSafe(out Az, default(FastBufferWriter.ForPrimitives));
		}
		if ((ChangeMask & 0x800) != 0)
		{
			reader.ReadValueSafe(out TickRateDivisor, default(FastBufferWriter.ForPrimitives));
		}
	}

	private void Write(FastBufferWriter writer)
	{
		writer.WriteValueSafe(in NetworkObjectId, default(FastBufferWriter.ForPrimitives));
		writer.WriteValueSafe(in ChangeMask, default(FastBufferWriter.ForPrimitives));
		if ((ChangeMask & 1) != 0)
		{
			writer.WriteValueSafe(in X, default(FastBufferWriter.ForPrimitives));
		}
		if ((ChangeMask & 2) != 0)
		{
			writer.WriteValueSafe(in Y, default(FastBufferWriter.ForPrimitives));
		}
		if ((ChangeMask & 4) != 0)
		{
			writer.WriteValueSafe(in Z, default(FastBufferWriter.ForPrimitives));
		}
		if ((ChangeMask & 8) != 0)
		{
			if ((ChangeMask & 0x400) != 0)
			{
				writer.WriteValueSafe(in Rx, default(FastBufferWriter.ForPrimitives));
				writer.WriteValueSafe(in Ry, default(FastBufferWriter.ForPrimitives));
				writer.WriteValueSafe(in Rz, default(FastBufferWriter.ForPrimitives));
				writer.WriteValueSafe(in Rw, default(FastBufferWriter.ForPrimitives));
			}
			else
			{
				writer.WriteValueSafe(in CompressedRotation, default(FastBufferWriter.ForPrimitives));
			}
		}
		if ((ChangeMask & 0x10) != 0)
		{
			writer.WriteValueSafe(in Vx, default(FastBufferWriter.ForPrimitives));
		}
		if ((ChangeMask & 0x20) != 0)
		{
			writer.WriteValueSafe(in Vy, default(FastBufferWriter.ForPrimitives));
		}
		if ((ChangeMask & 0x40) != 0)
		{
			writer.WriteValueSafe(in Vz, default(FastBufferWriter.ForPrimitives));
		}
		if ((ChangeMask & 0x80) != 0)
		{
			writer.WriteValueSafe(in Ax, default(FastBufferWriter.ForPrimitives));
		}
		if ((ChangeMask & 0x100) != 0)
		{
			writer.WriteValueSafe(in Ay, default(FastBufferWriter.ForPrimitives));
		}
		if ((ChangeMask & 0x200) != 0)
		{
			writer.WriteValueSafe(in Az, default(FastBufferWriter.ForPrimitives));
		}
		if ((ChangeMask & 0x800) != 0)
		{
			writer.WriteValueSafe(in TickRateDivisor, default(FastBufferWriter.ForPrimitives));
		}
	}
}
