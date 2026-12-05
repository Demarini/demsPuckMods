using System;
using Unity.Netcode;

// Token: 0x02000056 RID: 86
public struct AudioLevel : INetworkSerializable, IEquatable<AudioLevel>
{
	// Token: 0x0600026B RID: 619 RVA: 0x000075B8 File Offset: 0x000057B8
	public AudioLevel(float value)
	{
		this = new AudioLevel(value, false, 0f, default(AudioFade), 0);
	}

	// Token: 0x0600026C RID: 620 RVA: 0x000075DC File Offset: 0x000057DC
	public AudioLevel(float value, AudioFade fade, byte sequence)
	{
		this = new AudioLevel(value, false, 0f, fade, sequence);
	}

	// Token: 0x0600026D RID: 621 RVA: 0x000075ED File Offset: 0x000057ED
	public AudioLevel(float from, float value, AudioFade fade, byte sequence)
	{
		this = new AudioLevel(value, true, from, fade, sequence);
	}

	// Token: 0x0600026E RID: 622 RVA: 0x000075FC File Offset: 0x000057FC
	private AudioLevel(float value, bool hasFrom, float from, AudioFade fade, byte sequence)
	{
		this.Value = AudioLevel.Quantize(value);
		this.HasFrom = hasFrom;
		this.From = (hasFrom ? AudioLevel.Quantize(from) : 0f);
		this.Fade = fade;
		this.Sequence = (fade.IsInstant ? 0 : sequence);
	}

	// Token: 0x0600026F RID: 623 RVA: 0x00007650 File Offset: 0x00005850
	public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
	{
		short value = AudioLevel.Compress(this.Value);
		short value2 = AudioLevel.Compress(this.From);
		bool flag = !this.Fade.IsInstant;
		serializer.SerializeValue<short>(ref value, default(FastBufferWriter.ForPrimitives));
		serializer.SerializeValue<bool>(ref flag, default(FastBufferWriter.ForPrimitives));
		if (flag)
		{
			serializer.SerializeValue<AudioFade>(ref this.Fade, default(FastBufferWriter.ForNetworkSerializable));
			serializer.SerializeValue(ref this.Sequence);
			serializer.SerializeValue<bool>(ref this.HasFrom, default(FastBufferWriter.ForPrimitives));
			if (this.HasFrom)
			{
				serializer.SerializeValue<short>(ref value2, default(FastBufferWriter.ForPrimitives));
			}
		}
		if (serializer.IsReader)
		{
			this.Value = AudioLevel.Decompress(value);
			if (!flag)
			{
				this.Fade = default(AudioFade);
				this.Sequence = 0;
				this.HasFrom = false;
			}
			this.From = (this.HasFrom ? AudioLevel.Decompress(value2) : 0f);
		}
	}

	// Token: 0x06000270 RID: 624 RVA: 0x0000774C File Offset: 0x0000594C
	public bool Equals(AudioLevel other)
	{
		return this.Value == other.Value && this.HasFrom == other.HasFrom && this.From == other.From && this.Fade.Equals(other.Fade) && this.Sequence == other.Sequence;
	}

	// Token: 0x06000271 RID: 625 RVA: 0x000077A8 File Offset: 0x000059A8
	public override bool Equals(object obj)
	{
		if (obj is AudioLevel)
		{
			AudioLevel other = (AudioLevel)obj;
			return this.Equals(other);
		}
		return false;
	}

	// Token: 0x06000272 RID: 626 RVA: 0x000077CD File Offset: 0x000059CD
	public override int GetHashCode()
	{
		return HashCode.Combine<float, bool, float, AudioFade, byte>(this.Value, this.HasFrom, this.From, this.Fade, this.Sequence);
	}

	// Token: 0x06000273 RID: 627 RVA: 0x000077F2 File Offset: 0x000059F2
	private static float Quantize(float value)
	{
		return AudioLevel.Decompress(AudioLevel.Compress(value));
	}

	// Token: 0x06000274 RID: 628 RVA: 0x000077FF File Offset: 0x000059FF
	private static short Compress(float value)
	{
		return NetworkUtils.CompressFloatToShort(value, 0f, 3f);
	}

	// Token: 0x06000275 RID: 629 RVA: 0x00007811 File Offset: 0x00005A11
	private static float Decompress(short value)
	{
		return NetworkUtils.DecompressShortToFloat(value, 0f, 3f);
	}

	// Token: 0x04000137 RID: 311
	private const float MinValue = 0f;

	// Token: 0x04000138 RID: 312
	private const float MaxValue = 3f;

	// Token: 0x04000139 RID: 313
	public float Value;

	// Token: 0x0400013A RID: 314
	public bool HasFrom;

	// Token: 0x0400013B RID: 315
	public float From;

	// Token: 0x0400013C RID: 316
	public AudioFade Fade;

	// Token: 0x0400013D RID: 317
	public byte Sequence;
}
