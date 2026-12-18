using UnityEngine;

public struct SynchronizedObjectData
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

	public Quaternion GetRotation(bool useHighPrecisionRotation)
	{
		if (useHighPrecisionRotation)
		{
			return Quaternion.Normalize(new Quaternion(NetworkUtils.DecompressShortToFloat(Rx, -1f, 1f), NetworkUtils.DecompressShortToFloat(Ry, -1f, 1f), NetworkUtils.DecompressShortToFloat(Rz, -1f, 1f), NetworkUtils.DecompressShortToFloat(Rw, -1f, 1f)));
		}
		return NetworkUtils.DecompressQuaternion(CompressedRotation);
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
		CompressedRotation = NetworkUtils.CompressQuaternion(rotation);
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
}
