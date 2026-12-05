using System;
using Unity.Netcode;
using UnityEngine;

// Token: 0x020003E8 RID: 1000
public struct SynchronizedObjectData : INetworkSerializable
{
	// Token: 0x17000579 RID: 1401
	// (get) Token: 0x060022BD RID: 8893 RVA: 0x0005F64A File Offset: 0x0005D84A
	public bool HasAllComponents
	{
		get
		{
			return (this.ChangeMask & 3071) == 3071;
		}
	}

	// Token: 0x1700057A RID: 1402
	// (get) Token: 0x060022BE RID: 8894 RVA: 0x0005F65F File Offset: 0x0005D85F
	public bool IsAsleep
	{
		get
		{
			return (this.ChangeMask & 4096) > 0;
		}
	}

	// Token: 0x060022BF RID: 8895 RVA: 0x0005F670 File Offset: 0x0005D870
	public Vector3 GetPosition()
	{
		return new Vector3(NetworkUtils.DecompressShortToFloat(this.X, -25f, 25f), NetworkUtils.DecompressShortToFloat(this.Y, -50f, 50f), NetworkUtils.DecompressShortToFloat(this.Z, -50f, 50f));
	}

	// Token: 0x1700057B RID: 1403
	// (get) Token: 0x060022C0 RID: 8896 RVA: 0x0005F6C1 File Offset: 0x0005D8C1
	public Quaternion Rotation
	{
		get
		{
			return this.GetRotation((this.ChangeMask & 1024) > 0);
		}
	}

	// Token: 0x060022C1 RID: 8897 RVA: 0x0005F6D8 File Offset: 0x0005D8D8
	private Quaternion GetRotation(bool useHighPrecisionRotation)
	{
		if (useHighPrecisionRotation)
		{
			return Quaternion.Normalize(new Quaternion(NetworkUtils.DecompressShortToFloat(this.Rx, -1f, 1f), NetworkUtils.DecompressShortToFloat(this.Ry, -1f, 1f), NetworkUtils.DecompressShortToFloat(this.Rz, -1f, 1f), NetworkUtils.DecompressShortToFloat(this.Rw, -1f, 1f)));
		}
		Quaternion identity = Quaternion.identity;
		QuaternionCompressor.DecompressQuaternion(ref identity, this.CompressedRotation);
		return identity;
	}

	// Token: 0x1700057C RID: 1404
	// (get) Token: 0x060022C2 RID: 8898 RVA: 0x0005F75C File Offset: 0x0005D95C
	public Vector3 LinearVelocity
	{
		get
		{
			return new Vector3(NetworkUtils.DecompressShortToFloat(this.Vx, -100f, 100f), NetworkUtils.DecompressShortToFloat(this.Vy, -100f, 100f), NetworkUtils.DecompressShortToFloat(this.Vz, -100f, 100f));
		}
	}

	// Token: 0x1700057D RID: 1405
	// (get) Token: 0x060022C3 RID: 8899 RVA: 0x0005F7B0 File Offset: 0x0005D9B0
	public Vector3 AngularVelocity
	{
		get
		{
			return new Vector3(NetworkUtils.DecompressShortToFloat(this.Ax, -100f, 100f), NetworkUtils.DecompressShortToFloat(this.Ay, -100f, 100f), NetworkUtils.DecompressShortToFloat(this.Az, -100f, 100f));
		}
	}

	// Token: 0x060022C4 RID: 8900 RVA: 0x0005F804 File Offset: 0x0005DA04
	public SynchronizedObjectData(ulong networkObjectId, Vector3 position, Quaternion rotation, Vector3 linearVelocity, Vector3 angularVelocity)
	{
		this.NetworkObjectId = (ushort)networkObjectId;
		this.ChangeMask = 4095;
		this.X = NetworkUtils.CompressFloatToShort(position.x, -25f, 25f);
		this.Y = NetworkUtils.CompressFloatToShort(position.y, -50f, 50f);
		this.Z = NetworkUtils.CompressFloatToShort(position.z, -50f, 50f);
		this.Rx = NetworkUtils.CompressFloatToShort(rotation.x, -1f, 1f);
		this.Ry = NetworkUtils.CompressFloatToShort(rotation.y, -1f, 1f);
		this.Rz = NetworkUtils.CompressFloatToShort(rotation.z, -1f, 1f);
		this.Rw = NetworkUtils.CompressFloatToShort(rotation.w, -1f, 1f);
		this.CompressedRotation = QuaternionCompressor.CompressQuaternion(ref rotation);
		this.Vx = NetworkUtils.CompressFloatToShort(linearVelocity.x, -100f, 100f);
		this.Vy = NetworkUtils.CompressFloatToShort(linearVelocity.y, -100f, 100f);
		this.Vz = NetworkUtils.CompressFloatToShort(linearVelocity.z, -100f, 100f);
		this.Ax = NetworkUtils.CompressFloatToShort(angularVelocity.x, -100f, 100f);
		this.Ay = NetworkUtils.CompressFloatToShort(angularVelocity.y, -100f, 100f);
		this.Az = NetworkUtils.CompressFloatToShort(angularVelocity.z, -100f, 100f);
		this.TickRateDivisor = 1;
	}

	// Token: 0x060022C5 RID: 8901 RVA: 0x0005F9A0 File Offset: 0x0005DBA0
	public SynchronizedObjectData WithTickRateDivisor(byte tickRateDivisor)
	{
		SynchronizedObjectData result = this;
		result.TickRateDivisor = tickRateDivisor;
		return result;
	}

	// Token: 0x060022C6 RID: 8902 RVA: 0x0005F9C0 File Offset: 0x0005DBC0
	public ushort GetChangeMask(SynchronizedObjectData other, bool useHighPrecisionRotation)
	{
		ushort num = SynchronizedObjectData.GetAxisChangeMask(this.GetPosition(), other.GetPosition(), 0.002f, 1, 2, 4);
		if (this.HasRotationChanged(other, useHighPrecisionRotation) && SynchronizedObjectData.GetAngleDegrees(this.GetRotation(useHighPrecisionRotation), other.GetRotation(useHighPrecisionRotation)) > 0.05f)
		{
			num |= 8;
		}
		num |= SynchronizedObjectData.GetAxisChangeMask(this.LinearVelocity, other.LinearVelocity, 0.05f, 16, 32, 64);
		num |= SynchronizedObjectData.GetAxisChangeMask(this.AngularVelocity, other.AngularVelocity, 0.1f, 128, 256, 512);
		if (this.TickRateDivisor != other.TickRateDivisor)
		{
			num |= 2048;
		}
		return num;
	}

	// Token: 0x060022C7 RID: 8903 RVA: 0x0005FA78 File Offset: 0x0005DC78
	public SynchronizedObjectData WithAsleep()
	{
		SynchronizedObjectData result = this;
		result.ChangeMask |= 4096;
		return result;
	}

	// Token: 0x060022C8 RID: 8904 RVA: 0x0005FAA0 File Offset: 0x0005DCA0
	public SynchronizedObjectData WithComponentMask(ushort componentMask, bool useHighPrecisionRotation)
	{
		SynchronizedObjectData synchronizedObjectData = this;
		synchronizedObjectData.ChangeMask = (componentMask & 3071);
		if (useHighPrecisionRotation && (synchronizedObjectData.ChangeMask & 8) != 0)
		{
			synchronizedObjectData.ChangeMask |= 1024;
		}
		return synchronizedObjectData;
	}

	// Token: 0x060022C9 RID: 8905 RVA: 0x0005FAE4 File Offset: 0x0005DCE4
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
		if ((changes.ChangeMask & 16) != 0)
		{
			result.Vx = changes.Vx;
		}
		if ((changes.ChangeMask & 32) != 0)
		{
			result.Vy = changes.Vy;
		}
		if ((changes.ChangeMask & 64) != 0)
		{
			result.Vz = changes.Vz;
		}
		if ((changes.ChangeMask & 128) != 0)
		{
			result.Ax = changes.Ax;
		}
		if ((changes.ChangeMask & 256) != 0)
		{
			result.Ay = changes.Ay;
		}
		if ((changes.ChangeMask & 512) != 0)
		{
			result.Az = changes.Az;
		}
		if ((changes.ChangeMask & 2048) != 0)
		{
			result.TickRateDivisor = changes.TickRateDivisor;
		}
		ushort num = ((changes.ChangeMask & 8) != 0) ? changes.ChangeMask : this.ChangeMask;
		result.ChangeMask = (3071 | (num & 1024));
		return result;
	}

	// Token: 0x060022CA RID: 8906 RVA: 0x0005FC6C File Offset: 0x0005DE6C
	private bool HasRotationChanged(SynchronizedObjectData other, bool useHighPrecisionRotation)
	{
		if (useHighPrecisionRotation)
		{
			return this.Rx != other.Rx || this.Ry != other.Ry || this.Rz != other.Rz || this.Rw != other.Rw;
		}
		return this.CompressedRotation != other.CompressedRotation;
	}

	// Token: 0x060022CB RID: 8907 RVA: 0x0005FCCC File Offset: 0x0005DECC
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

	// Token: 0x060022CC RID: 8908 RVA: 0x0005FD2C File Offset: 0x0005DF2C
	private static float GetAngleDegrees(Quaternion a, Quaternion b)
	{
		if (Quaternion.Dot(a, b) < 0f)
		{
			b = new Quaternion(-b.x, -b.y, -b.z, -b.w);
		}
		float num = a.x - b.x;
		float num2 = a.y - b.y;
		float num3 = a.z - b.z;
		float num4 = a.w - b.w;
		float b2 = 0.5f * Mathf.Sqrt(num * num + num2 * num2 + num3 * num3 + num4 * num4);
		return 4f * Mathf.Asin(Mathf.Min(1f, b2)) * 57.29578f;
	}

	// Token: 0x060022CD RID: 8909 RVA: 0x0005FDDB File Offset: 0x0005DFDB
	public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
	{
		if (serializer.IsReader)
		{
			this.Read(serializer.GetFastBufferReader());
			return;
		}
		this.Write(serializer.GetFastBufferWriter());
	}

	// Token: 0x060022CE RID: 8910 RVA: 0x0005FE04 File Offset: 0x0005E004
	private void Read(FastBufferReader reader)
	{
		reader.ReadValueSafe<ushort>(out this.NetworkObjectId, default(FastBufferWriter.ForPrimitives));
		reader.ReadValueSafe<ushort>(out this.ChangeMask, default(FastBufferWriter.ForPrimitives));
		if ((this.ChangeMask & 1) != 0)
		{
			reader.ReadValueSafe<short>(out this.X, default(FastBufferWriter.ForPrimitives));
		}
		if ((this.ChangeMask & 2) != 0)
		{
			reader.ReadValueSafe<short>(out this.Y, default(FastBufferWriter.ForPrimitives));
		}
		if ((this.ChangeMask & 4) != 0)
		{
			reader.ReadValueSafe<short>(out this.Z, default(FastBufferWriter.ForPrimitives));
		}
		if ((this.ChangeMask & 8) != 0)
		{
			if ((this.ChangeMask & 1024) != 0)
			{
				reader.ReadValueSafe<short>(out this.Rx, default(FastBufferWriter.ForPrimitives));
				reader.ReadValueSafe<short>(out this.Ry, default(FastBufferWriter.ForPrimitives));
				reader.ReadValueSafe<short>(out this.Rz, default(FastBufferWriter.ForPrimitives));
				reader.ReadValueSafe<short>(out this.Rw, default(FastBufferWriter.ForPrimitives));
			}
			else
			{
				reader.ReadValueSafe<uint>(out this.CompressedRotation, default(FastBufferWriter.ForPrimitives));
			}
		}
		if ((this.ChangeMask & 16) != 0)
		{
			reader.ReadValueSafe<short>(out this.Vx, default(FastBufferWriter.ForPrimitives));
		}
		if ((this.ChangeMask & 32) != 0)
		{
			reader.ReadValueSafe<short>(out this.Vy, default(FastBufferWriter.ForPrimitives));
		}
		if ((this.ChangeMask & 64) != 0)
		{
			reader.ReadValueSafe<short>(out this.Vz, default(FastBufferWriter.ForPrimitives));
		}
		if ((this.ChangeMask & 128) != 0)
		{
			reader.ReadValueSafe<short>(out this.Ax, default(FastBufferWriter.ForPrimitives));
		}
		if ((this.ChangeMask & 256) != 0)
		{
			reader.ReadValueSafe<short>(out this.Ay, default(FastBufferWriter.ForPrimitives));
		}
		if ((this.ChangeMask & 512) != 0)
		{
			reader.ReadValueSafe<short>(out this.Az, default(FastBufferWriter.ForPrimitives));
		}
		if ((this.ChangeMask & 2048) != 0)
		{
			reader.ReadValueSafe<byte>(out this.TickRateDivisor, default(FastBufferWriter.ForPrimitives));
		}
	}

	// Token: 0x060022CF RID: 8911 RVA: 0x00060018 File Offset: 0x0005E218
	private void Write(FastBufferWriter writer)
	{
		writer.WriteValueSafe<ushort>(this.NetworkObjectId, default(FastBufferWriter.ForPrimitives));
		writer.WriteValueSafe<ushort>(this.ChangeMask, default(FastBufferWriter.ForPrimitives));
		if ((this.ChangeMask & 1) != 0)
		{
			writer.WriteValueSafe<short>(this.X, default(FastBufferWriter.ForPrimitives));
		}
		if ((this.ChangeMask & 2) != 0)
		{
			writer.WriteValueSafe<short>(this.Y, default(FastBufferWriter.ForPrimitives));
		}
		if ((this.ChangeMask & 4) != 0)
		{
			writer.WriteValueSafe<short>(this.Z, default(FastBufferWriter.ForPrimitives));
		}
		if ((this.ChangeMask & 8) != 0)
		{
			if ((this.ChangeMask & 1024) != 0)
			{
				writer.WriteValueSafe<short>(this.Rx, default(FastBufferWriter.ForPrimitives));
				writer.WriteValueSafe<short>(this.Ry, default(FastBufferWriter.ForPrimitives));
				writer.WriteValueSafe<short>(this.Rz, default(FastBufferWriter.ForPrimitives));
				writer.WriteValueSafe<short>(this.Rw, default(FastBufferWriter.ForPrimitives));
			}
			else
			{
				writer.WriteValueSafe<uint>(this.CompressedRotation, default(FastBufferWriter.ForPrimitives));
			}
		}
		if ((this.ChangeMask & 16) != 0)
		{
			writer.WriteValueSafe<short>(this.Vx, default(FastBufferWriter.ForPrimitives));
		}
		if ((this.ChangeMask & 32) != 0)
		{
			writer.WriteValueSafe<short>(this.Vy, default(FastBufferWriter.ForPrimitives));
		}
		if ((this.ChangeMask & 64) != 0)
		{
			writer.WriteValueSafe<short>(this.Vz, default(FastBufferWriter.ForPrimitives));
		}
		if ((this.ChangeMask & 128) != 0)
		{
			writer.WriteValueSafe<short>(this.Ax, default(FastBufferWriter.ForPrimitives));
		}
		if ((this.ChangeMask & 256) != 0)
		{
			writer.WriteValueSafe<short>(this.Ay, default(FastBufferWriter.ForPrimitives));
		}
		if ((this.ChangeMask & 512) != 0)
		{
			writer.WriteValueSafe<short>(this.Az, default(FastBufferWriter.ForPrimitives));
		}
		if ((this.ChangeMask & 2048) != 0)
		{
			writer.WriteValueSafe<byte>(this.TickRateDivisor, default(FastBufferWriter.ForPrimitives));
		}
	}

	// Token: 0x04000E11 RID: 3601
	public const ushort CHANGE_MASK_POSITION_X = 1;

	// Token: 0x04000E12 RID: 3602
	public const ushort CHANGE_MASK_POSITION_Y = 2;

	// Token: 0x04000E13 RID: 3603
	public const ushort CHANGE_MASK_POSITION_Z = 4;

	// Token: 0x04000E14 RID: 3604
	public const ushort CHANGE_MASK_ROTATION = 8;

	// Token: 0x04000E15 RID: 3605
	public const ushort CHANGE_MASK_LINEAR_VELOCITY_X = 16;

	// Token: 0x04000E16 RID: 3606
	public const ushort CHANGE_MASK_LINEAR_VELOCITY_Y = 32;

	// Token: 0x04000E17 RID: 3607
	public const ushort CHANGE_MASK_LINEAR_VELOCITY_Z = 64;

	// Token: 0x04000E18 RID: 3608
	public const ushort CHANGE_MASK_ANGULAR_VELOCITY_X = 128;

	// Token: 0x04000E19 RID: 3609
	public const ushort CHANGE_MASK_ANGULAR_VELOCITY_Y = 256;

	// Token: 0x04000E1A RID: 3610
	public const ushort CHANGE_MASK_ANGULAR_VELOCITY_Z = 512;

	// Token: 0x04000E1B RID: 3611
	public const ushort CHANGE_MASK_HIGH_PRECISION_ROTATION = 1024;

	// Token: 0x04000E1C RID: 3612
	public const ushort CHANGE_MASK_TICK_RATE_DIVISOR = 2048;

	// Token: 0x04000E1D RID: 3613
	public const ushort CHANGE_MASK_ASLEEP = 4096;

	// Token: 0x04000E1E RID: 3614
	public const ushort CHANGE_MASK_POSITION = 7;

	// Token: 0x04000E1F RID: 3615
	public const ushort CHANGE_MASK_LINEAR_VELOCITY = 112;

	// Token: 0x04000E20 RID: 3616
	public const ushort CHANGE_MASK_ANGULAR_VELOCITY = 896;

	// Token: 0x04000E21 RID: 3617
	public const ushort CHANGE_MASK_MOTION_COMPONENTS = 1023;

	// Token: 0x04000E22 RID: 3618
	public const ushort CHANGE_MASK_ALL_COMPONENTS = 3071;

	// Token: 0x04000E23 RID: 3619
	private const float PositionChangeThreshold = 0.002f;

	// Token: 0x04000E24 RID: 3620
	private const float RotationChangeThreshold = 0.05f;

	// Token: 0x04000E25 RID: 3621
	private const float LinearVelocityChangeThreshold = 0.05f;

	// Token: 0x04000E26 RID: 3622
	private const float AngularVelocityChangeThreshold = 0.1f;

	// Token: 0x04000E27 RID: 3623
	private const float PositionMinX = -25f;

	// Token: 0x04000E28 RID: 3624
	private const float PositionMaxX = 25f;

	// Token: 0x04000E29 RID: 3625
	private const float PositionMinY = -50f;

	// Token: 0x04000E2A RID: 3626
	private const float PositionMaxY = 50f;

	// Token: 0x04000E2B RID: 3627
	private const float PositionMinZ = -50f;

	// Token: 0x04000E2C RID: 3628
	private const float PositionMaxZ = 50f;

	// Token: 0x04000E2D RID: 3629
	private const float RotationMin = -1f;

	// Token: 0x04000E2E RID: 3630
	private const float RotationMax = 1f;

	// Token: 0x04000E2F RID: 3631
	private const float LinearVelocityMin = -100f;

	// Token: 0x04000E30 RID: 3632
	private const float LinearVelocityMax = 100f;

	// Token: 0x04000E31 RID: 3633
	private const float AngularVelocityMin = -100f;

	// Token: 0x04000E32 RID: 3634
	private const float AngularVelocityMax = 100f;

	// Token: 0x04000E33 RID: 3635
	public ushort NetworkObjectId;

	// Token: 0x04000E34 RID: 3636
	public ushort ChangeMask;

	// Token: 0x04000E35 RID: 3637
	public byte TickRateDivisor;

	// Token: 0x04000E36 RID: 3638
	public short X;

	// Token: 0x04000E37 RID: 3639
	public short Y;

	// Token: 0x04000E38 RID: 3640
	public short Z;

	// Token: 0x04000E39 RID: 3641
	public uint CompressedRotation;

	// Token: 0x04000E3A RID: 3642
	public short Rx;

	// Token: 0x04000E3B RID: 3643
	public short Ry;

	// Token: 0x04000E3C RID: 3644
	public short Rz;

	// Token: 0x04000E3D RID: 3645
	public short Rw;

	// Token: 0x04000E3E RID: 3646
	public short Vx;

	// Token: 0x04000E3F RID: 3647
	public short Vy;

	// Token: 0x04000E40 RID: 3648
	public short Vz;

	// Token: 0x04000E41 RID: 3649
	public short Ax;

	// Token: 0x04000E42 RID: 3650
	public short Ay;

	// Token: 0x04000E43 RID: 3651
	public short Az;
}
