using System;
using Unity.Netcode;

// Token: 0x020003A5 RID: 933
public struct PuckShooterShot : INetworkSerializable, IEquatable<PuckShooterShot>
{
	// Token: 0x060020AF RID: 8367 RVA: 0x00058C64 File Offset: 0x00056E64
	public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
	{
		serializer.SerializeValue<int>(ref this.Height, default(FastBufferWriter.ForPrimitives));
		serializer.SerializeValue<int>(ref this.Speed, default(FastBufferWriter.ForPrimitives));
		serializer.SerializeValue<float>(ref this.Cooldown, default(FastBufferWriter.ForPrimitives));
	}

	// Token: 0x060020B0 RID: 8368 RVA: 0x00058CB3 File Offset: 0x00056EB3
	public bool Equals(PuckShooterShot other)
	{
		return this.Height == other.Height && this.Speed == other.Speed && this.Cooldown.Equals(other.Cooldown);
	}

	// Token: 0x060020B1 RID: 8369 RVA: 0x00058CE4 File Offset: 0x00056EE4
	public override bool Equals(object obj)
	{
		if (obj is PuckShooterShot)
		{
			PuckShooterShot other = (PuckShooterShot)obj;
			return this.Equals(other);
		}
		return false;
	}

	// Token: 0x060020B2 RID: 8370 RVA: 0x00058D09 File Offset: 0x00056F09
	public override int GetHashCode()
	{
		return HashCode.Combine<int, int, float>(this.Height, this.Speed, this.Cooldown);
	}

	// Token: 0x04000CC2 RID: 3266
	public int Height;

	// Token: 0x04000CC3 RID: 3267
	public int Speed;

	// Token: 0x04000CC4 RID: 3268
	public float Cooldown;
}
