using System;
using Unity.Netcode;
using UnityEngine;

// Token: 0x020001E9 RID: 489
public static class NetworkingUtils
{
	// Token: 0x06000E90 RID: 3728 RVA: 0x000445E4 File Offset: 0x000427E4
	public static Player GetPlayerFromNetworkObjectReference(NetworkObjectReference reference)
	{
		NetworkObject networkObject;
		if (reference.TryGet(out networkObject, null))
		{
			return networkObject.GetComponent<Player>();
		}
		return null;
	}

	// Token: 0x06000E91 RID: 3729 RVA: 0x00044608 File Offset: 0x00042808
	public static PlayerPosition GetPlayerPositionFromNetworkObjectReference(NetworkObjectReference reference)
	{
		NetworkObject networkObject;
		if (reference.TryGet(out networkObject, null))
		{
			return networkObject.GetComponent<PlayerPosition>();
		}
		return null;
	}

	// Token: 0x06000E92 RID: 3730 RVA: 0x0004462C File Offset: 0x0004282C
	public static Puck GetPuckFromNetworkObjectReference(NetworkObjectReference reference)
	{
		NetworkObject networkObject;
		if (reference.TryGet(out networkObject, null))
		{
			return networkObject.GetComponent<Puck>();
		}
		return null;
	}

	// Token: 0x06000E93 RID: 3731 RVA: 0x00044650 File Offset: 0x00042850
	public static byte CompressFloatToByte(float value, float minValue, float maxValue)
	{
		int num = -128;
		int num2 = 127;
		float t = Mathf.InverseLerp(minValue, maxValue, value);
		return (byte)((sbyte)Mathf.Clamp(Mathf.RoundToInt(Mathf.Lerp((float)num, (float)num2, t)), num, num2));
	}

	// Token: 0x06000E94 RID: 3732 RVA: 0x00044684 File Offset: 0x00042884
	public static short CompressFloatToShort(float value, float minValue, float maxValue)
	{
		int num = -32768;
		int num2 = 32767;
		float t = Mathf.InverseLerp(minValue, maxValue, value);
		return (short)Mathf.Clamp(Mathf.RoundToInt(Mathf.Lerp((float)num, (float)num2, t)), num, num2);
	}

	// Token: 0x06000E95 RID: 3733 RVA: 0x000446C0 File Offset: 0x000428C0
	public static float DecompressByteToFloat(byte compressedValue, float minValue, float maxValue)
	{
		float num = (float)-128;
		int num2 = 127;
		float t = Mathf.InverseLerp(num, (float)num2, (float)((sbyte)compressedValue));
		return Mathf.Lerp(minValue, maxValue, t);
	}

	// Token: 0x06000E96 RID: 3734 RVA: 0x000446E8 File Offset: 0x000428E8
	public static float DecompressShortToFloat(short compressedValue, float minValue, float maxValue)
	{
		float num = (float)-32768;
		int num2 = 32767;
		float t = Mathf.InverseLerp(num, (float)num2, (float)compressedValue);
		return Mathf.Lerp(minValue, maxValue, t);
	}
}
