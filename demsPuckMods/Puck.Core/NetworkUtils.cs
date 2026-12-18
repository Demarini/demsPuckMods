using Unity.Netcode;
using UnityEngine;

public static class NetworkUtils
{
	private const int QuaternionComponentCount = 4;

	private const int QuaternionComponentBits = 10;

	private const int QuaternionSignBitShift = 9;

	private const ushort QuaternionMagnitudeMask = 511;

	private const uint QuaternionSignBit = 512u;

	private const int QuaternionLargestIndexShift = 30;

	private const float QuaternionSmallestThreeMax = 0.70710677f;

	private const float QuaternionComponentEncodingScale = 722.66315f;

	private const float QuaternionComponentDecodingScale = 0.0013837706f;

	public static T GetComponentFromNetworkObjectReference<T>(NetworkObjectReference reference) where T : Component
	{
		if (reference.TryGet(out var networkObject))
		{
			return networkObject.GetComponent<T>();
		}
		return null;
	}

	public static byte CompressFloatToByte(float value, float minValue, float maxValue)
	{
		int num = -128;
		int num2 = 127;
		float t = Mathf.InverseLerp(minValue, maxValue, value);
		return (byte)(sbyte)Mathf.Clamp(Mathf.RoundToInt(Mathf.Lerp(num, num2, t)), num, num2);
	}

	public static byte CompressFloatToUnsignedByte(float value, float minValue, float maxValue)
	{
		return (byte)(Mathf.Clamp01((value - minValue) / (maxValue - minValue)) * 255f);
	}

	public static float DecompressUnsignedByteToFloat(byte compressedValue, float minValue, float maxValue)
	{
		float num = (float)(int)compressedValue / 255f;
		return minValue + num * (maxValue - minValue);
	}

	public static short CompressFloatToShort(float value, float minValue, float maxValue)
	{
		int num = -32768;
		int num2 = 32767;
		float t = Mathf.InverseLerp(minValue, maxValue, value);
		return (short)Mathf.Clamp(Mathf.RoundToInt(Mathf.Lerp(num, num2, t)), num, num2);
	}

	public static float DecompressByteToFloat(byte compressedValue, float minValue, float maxValue)
	{
		int num = 127;
		float t = Mathf.InverseLerp(-128f, num, (sbyte)compressedValue);
		return Mathf.Lerp(minValue, maxValue, t);
	}

	public static uint CompressQuaternion(Quaternion quaternion)
	{
		float num = Mathf.Abs(quaternion.x);
		float num2 = Mathf.Abs(quaternion.y);
		float num3 = Mathf.Abs(quaternion.z);
		float num4 = Mathf.Max(b: Mathf.Max(num3, Mathf.Abs(quaternion.w)), a: Mathf.Max(num, num2));
		int num5 = ((num != num4) ? ((num2 == num4) ? 1 : ((num3 == num4) ? 2 : 3)) : 0);
		bool flag = quaternion[num5] < 0f;
		uint num6 = (uint)num5;
		for (int i = 0; i < 4; i++)
		{
			if (i != num5)
			{
				float num7 = quaternion[i];
				uint num8 = ((num7 < 0f != flag) ? 1u : 0u);
				uint num9 = (ushort)Mathf.Round(722.66315f * Mathf.Abs(num7));
				num6 = (num6 << 10) | (num8 << 9) | num9;
			}
		}
		return num6;
	}

	public static Quaternion DecompressQuaternion(uint compressed)
	{
		Quaternion identity = Quaternion.identity;
		int num = (int)(compressed >> 30);
		float num2 = 0f;
		for (int num3 = 3; num3 >= 0; num3--)
		{
			if (num3 != num)
			{
				float num4 = (((compressed & 0x200) != 0) ? (-1f) : 1f);
				identity[num3] = num4 * ((float)(compressed & 0x1FF) * 0.0013837706f);
				num2 += identity[num3] * identity[num3];
				compressed >>= 10;
			}
		}
		identity[num] = Mathf.Sqrt(1f - num2);
		return identity;
	}

	public static float DecompressShortToFloat(short compressedValue, float minValue, float maxValue)
	{
		int num = 32767;
		float t = Mathf.InverseLerp(-32768f, num, compressedValue);
		return Mathf.Lerp(minValue, maxValue, t);
	}

	public static void StepTime(double deltaTime, ref double localTimeline, double localTimescale)
	{
		localTimeline += deltaTime * localTimescale;
	}

	public static bool IsNewerSequence(ushort sequence, ushort referenceSequence)
	{
		return (short)(sequence - referenceSequence) > 0;
	}

	public static uint ExpandSequence(ushort wireSequence, uint nearbySequence)
	{
		return (uint)(nearbySequence + (short)(wireSequence - (ushort)nearbySequence));
	}
}
