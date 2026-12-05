using System;
using Unity.Netcode;

// Token: 0x020003EB RID: 1003
public struct SynchronizedObjectTickHeader : INetworkSerializable
{
	// Token: 0x1700057E RID: 1406
	// (get) Token: 0x060022D0 RID: 8912 RVA: 0x0006022C File Offset: 0x0005E42C
	public bool HasTimeScale
	{
		get
		{
			return (this.ChangeMask & 1) > 0;
		}
	}

	// Token: 0x1700057F RID: 1407
	// (get) Token: 0x060022D1 RID: 8913 RVA: 0x00060239 File Offset: 0x0005E439
	public bool HasTickInterval
	{
		get
		{
			return (this.ChangeMask & 2) > 0;
		}
	}

	// Token: 0x060022D2 RID: 8914 RVA: 0x00060246 File Offset: 0x0005E446
	public SynchronizedObjectTickHeader(ushort sequenceNumber, double serverTime, float timeScale, float tickInterval)
	{
		this.ChangeMask = 3;
		this.SequenceNumber = sequenceNumber;
		this.ServerTime = serverTime;
		this.TimeScale = timeScale;
		this.TickInterval = tickInterval;
	}

	// Token: 0x060022D3 RID: 8915 RVA: 0x0006026C File Offset: 0x0005E46C
	public byte GetChangeMask(SynchronizedObjectTickHeader other)
	{
		byte b = 0;
		if (this.TimeScale != other.TimeScale)
		{
			b |= 1;
		}
		if (this.TickInterval != other.TickInterval)
		{
			b |= 2;
		}
		return b;
	}

	// Token: 0x060022D4 RID: 8916 RVA: 0x000602A4 File Offset: 0x0005E4A4
	public SynchronizedObjectTickHeader WithComponentMask(byte componentMask)
	{
		SynchronizedObjectTickHeader result = this;
		result.ChangeMask = (componentMask & 3);
		return result;
	}

	// Token: 0x060022D5 RID: 8917 RVA: 0x000602C4 File Offset: 0x0005E4C4
	public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
	{
		if (serializer.IsReader)
		{
			this.Read(serializer.GetFastBufferReader());
			return;
		}
		this.Write(serializer.GetFastBufferWriter());
	}

	// Token: 0x060022D6 RID: 8918 RVA: 0x000602EC File Offset: 0x0005E4EC
	private void Read(FastBufferReader reader)
	{
		reader.ReadValueSafe<byte>(out this.ChangeMask, default(FastBufferWriter.ForPrimitives));
		reader.ReadValueSafe<ushort>(out this.SequenceNumber, default(FastBufferWriter.ForPrimitives));
		reader.ReadValueSafe<double>(out this.ServerTime, default(FastBufferWriter.ForPrimitives));
		if (this.HasTimeScale)
		{
			reader.ReadValueSafe<float>(out this.TimeScale, default(FastBufferWriter.ForPrimitives));
		}
		if (this.HasTickInterval)
		{
			reader.ReadValueSafe<float>(out this.TickInterval, default(FastBufferWriter.ForPrimitives));
		}
	}

	// Token: 0x060022D7 RID: 8919 RVA: 0x00060378 File Offset: 0x0005E578
	private void Write(FastBufferWriter writer)
	{
		writer.WriteValueSafe<byte>(this.ChangeMask, default(FastBufferWriter.ForPrimitives));
		writer.WriteValueSafe<ushort>(this.SequenceNumber, default(FastBufferWriter.ForPrimitives));
		writer.WriteValueSafe<double>(this.ServerTime, default(FastBufferWriter.ForPrimitives));
		if (this.HasTimeScale)
		{
			writer.WriteValueSafe<float>(this.TimeScale, default(FastBufferWriter.ForPrimitives));
		}
		if (this.HasTickInterval)
		{
			writer.WriteValueSafe<float>(this.TickInterval, default(FastBufferWriter.ForPrimitives));
		}
	}

	// Token: 0x04000E4D RID: 3661
	public const byte CHANGE_MASK_TIME_SCALE = 1;

	// Token: 0x04000E4E RID: 3662
	public const byte CHANGE_MASK_TICK_INTERVAL = 2;

	// Token: 0x04000E4F RID: 3663
	public const byte CHANGE_MASK_ALL_COMPONENTS = 3;

	// Token: 0x04000E50 RID: 3664
	public byte ChangeMask;

	// Token: 0x04000E51 RID: 3665
	public ushort SequenceNumber;

	// Token: 0x04000E52 RID: 3666
	public double ServerTime;

	// Token: 0x04000E53 RID: 3667
	public float TimeScale;

	// Token: 0x04000E54 RID: 3668
	public float TickInterval;
}
