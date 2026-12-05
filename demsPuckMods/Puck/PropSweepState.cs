using System;
using Unity.Netcode;
using UnityEngine;

// Token: 0x0200039D RID: 925
public struct PropSweepState : INetworkSerializable, IEquatable<PropSweepState>
{
	// Token: 0x0600205B RID: 8283 RVA: 0x0005745C File Offset: 0x0005565C
	public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
	{
		serializer.SerializeValue<bool>(ref this.IsSweeping, default(FastBufferWriter.ForPrimitives));
		serializer.SerializeValue(ref this.HomePosition);
		serializer.SerializeValue(ref this.HomeRotation);
	}

	// Token: 0x0600205C RID: 8284 RVA: 0x00057499 File Offset: 0x00055699
	public bool Equals(PropSweepState other)
	{
		return this.IsSweeping == other.IsSweeping && this.HomePosition.Equals(other.HomePosition) && this.HomeRotation.Equals(other.HomeRotation);
	}

	// Token: 0x0600205D RID: 8285 RVA: 0x000574D0 File Offset: 0x000556D0
	public override bool Equals(object obj)
	{
		if (obj is PropSweepState)
		{
			PropSweepState other = (PropSweepState)obj;
			return this.Equals(other);
		}
		return false;
	}

	// Token: 0x0600205E RID: 8286 RVA: 0x000574F5 File Offset: 0x000556F5
	public override int GetHashCode()
	{
		return HashCode.Combine<bool, Vector3, Quaternion>(this.IsSweeping, this.HomePosition, this.HomeRotation);
	}

	// Token: 0x04000C74 RID: 3188
	public bool IsSweeping;

	// Token: 0x04000C75 RID: 3189
	public Vector3 HomePosition;

	// Token: 0x04000C76 RID: 3190
	public Quaternion HomeRotation;
}
