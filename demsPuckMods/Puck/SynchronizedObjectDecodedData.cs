using UnityEngine;

public struct SynchronizedObjectDecodedData(SynchronizedObjectData data)
{
	private const float PositionChangeThreshold = 0.002f;

	private const float RotationChangeThreshold = 0.05f;

	private const float LinearVelocityChangeThreshold = 0.05f;

	private const float AngularVelocityChangeThreshold = 0.1f;

	public SynchronizedObjectData Data = data;

	private Vector3 position = data.GetPosition();

	private Quaternion rotation = data.GetRotation(useHighPrecisionRotation: false);

	private Quaternion highPrecisionRotation = data.GetRotation(useHighPrecisionRotation: true);

	private Vector3 linearVelocity = data.LinearVelocity;

	private Vector3 angularVelocity = data.AngularVelocity;

	public readonly SynchronizedObjectDecodedData WithTickRateDivisor(byte tickRateDivisor)
	{
		SynchronizedObjectDecodedData result = this;
		result.Data = Data.WithTickRateDivisor(tickRateDivisor);
		return result;
	}

	public readonly SynchronizedObjectDecodedData WithComponentMask(ushort componentMask, bool useHighPrecisionRotation)
	{
		SynchronizedObjectDecodedData result = this;
		result.Data = Data.WithComponentMask(componentMask, useHighPrecisionRotation);
		return result;
	}

	public readonly ushort GetChangeMask(in SynchronizedObjectDecodedData baseline, bool useHighPrecisionRotation)
	{
		ushort num = GetAxisChangeMask(position, baseline.position, 0.002f, 1, 2, 4);
		if (HasRotationChanged(in baseline.Data, useHighPrecisionRotation) && GetAngleDegrees(GetRotation(useHighPrecisionRotation), baseline.GetRotation(useHighPrecisionRotation)) > 0.05f)
		{
			num |= 8;
		}
		num |= GetAxisChangeMask(linearVelocity, baseline.linearVelocity, 0.05f, 16, 32, 64);
		num |= GetAxisChangeMask(angularVelocity, baseline.angularVelocity, 0.1f, 128, 256, 512);
		if (Data.TickRateDivisor != baseline.Data.TickRateDivisor)
		{
			num |= 0x800;
		}
		return num;
	}

	public readonly SynchronizedObjectDecodedData Merge(in SynchronizedObjectDecodedData changes)
	{
		SynchronizedObjectDecodedData result = this;
		ushort changeMask = changes.Data.ChangeMask;
		result.Data = Data.Merge(changes.Data);
		if ((changeMask & 1) != 0)
		{
			result.position.x = changes.position.x;
		}
		if ((changeMask & 2) != 0)
		{
			result.position.y = changes.position.y;
		}
		if ((changeMask & 4) != 0)
		{
			result.position.z = changes.position.z;
		}
		if ((changeMask & 8) != 0)
		{
			result.rotation = changes.rotation;
			result.highPrecisionRotation = changes.highPrecisionRotation;
		}
		if ((changeMask & 0x10) != 0)
		{
			result.linearVelocity.x = changes.linearVelocity.x;
		}
		if ((changeMask & 0x20) != 0)
		{
			result.linearVelocity.y = changes.linearVelocity.y;
		}
		if ((changeMask & 0x40) != 0)
		{
			result.linearVelocity.z = changes.linearVelocity.z;
		}
		if ((changeMask & 0x80) != 0)
		{
			result.angularVelocity.x = changes.angularVelocity.x;
		}
		if ((changeMask & 0x100) != 0)
		{
			result.angularVelocity.y = changes.angularVelocity.y;
		}
		if ((changeMask & 0x200) != 0)
		{
			result.angularVelocity.z = changes.angularVelocity.z;
		}
		return result;
	}

	private readonly Quaternion GetRotation(bool useHighPrecisionRotation)
	{
		if (!useHighPrecisionRotation)
		{
			return rotation;
		}
		return highPrecisionRotation;
	}

	private readonly bool HasRotationChanged(in SynchronizedObjectData baseline, bool useHighPrecisionRotation)
	{
		if (useHighPrecisionRotation)
		{
			if (Data.Rx == baseline.Rx && Data.Ry == baseline.Ry && Data.Rz == baseline.Rz)
			{
				return Data.Rw != baseline.Rw;
			}
			return true;
		}
		return Data.CompressedRotation != baseline.CompressedRotation;
	}

	private static ushort GetAxisChangeMask(Vector3 value, Vector3 baselineValue, float changeThreshold, ushort xAxisMask, ushort yAxisMask, ushort zAxisMask)
	{
		ushort num = 0;
		if (Mathf.Abs(value.x - baselineValue.x) > changeThreshold)
		{
			num |= xAxisMask;
		}
		if (Mathf.Abs(value.y - baselineValue.y) > changeThreshold)
		{
			num |= yAxisMask;
		}
		if (Mathf.Abs(value.z - baselineValue.z) > changeThreshold)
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
}
