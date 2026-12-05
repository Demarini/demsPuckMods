using System;
using Unity.Netcode;

// Token: 0x020003A4 RID: 932
public struct PuckShooterSettings : INetworkSerializable, IEquatable<PuckShooterSettings>
{
	// Token: 0x060020AB RID: 8363 RVA: 0x00058B1C File Offset: 0x00056D1C
	public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
	{
		serializer.SerializeValue<bool>(ref this.IsOn, default(FastBufferWriter.ForPrimitives));
		serializer.SerializeValue<int>(ref this.Height, default(FastBufferWriter.ForPrimitives));
		serializer.SerializeValue<int>(ref this.Speed, default(FastBufferWriter.ForPrimitives));
		serializer.SerializeValue<int>(ref this.Rate, default(FastBufferWriter.ForPrimitives));
		serializer.SerializeValue<int>(ref this.Sweep, default(FastBufferWriter.ForPrimitives));
		serializer.SerializeValue<int>(ref this.Distance, default(FastBufferWriter.ForPrimitives));
	}

	// Token: 0x060020AC RID: 8364 RVA: 0x00058BB0 File Offset: 0x00056DB0
	public bool Equals(PuckShooterSettings other)
	{
		return this.IsOn == other.IsOn && this.Height == other.Height && this.Speed == other.Speed && this.Rate == other.Rate && this.Sweep == other.Sweep && this.Distance == other.Distance;
	}

	// Token: 0x060020AD RID: 8365 RVA: 0x00058C14 File Offset: 0x00056E14
	public override bool Equals(object obj)
	{
		if (obj is PuckShooterSettings)
		{
			PuckShooterSettings other = (PuckShooterSettings)obj;
			return this.Equals(other);
		}
		return false;
	}

	// Token: 0x060020AE RID: 8366 RVA: 0x00058C39 File Offset: 0x00056E39
	public override int GetHashCode()
	{
		return HashCode.Combine<bool, int, int, int, int, int>(this.IsOn, this.Height, this.Speed, this.Rate, this.Sweep, this.Distance);
	}

	// Token: 0x04000CBC RID: 3260
	public bool IsOn;

	// Token: 0x04000CBD RID: 3261
	public int Height;

	// Token: 0x04000CBE RID: 3262
	public int Speed;

	// Token: 0x04000CBF RID: 3263
	public int Rate;

	// Token: 0x04000CC0 RID: 3264
	public int Sweep;

	// Token: 0x04000CC1 RID: 3265
	public int Distance;
}
