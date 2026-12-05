using System;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Unity.Netcode;

// Token: 0x02000055 RID: 85
[Serializable]
public struct AudioFade : INetworkSerializable, IEquatable<AudioFade>
{
	// Token: 0x06000264 RID: 612 RVA: 0x0000748F File Offset: 0x0000568F
	public AudioFade(float seconds, Ease ease, float overshoot = 0f)
	{
		this.Seconds = seconds;
		this.Ease = ease;
		this.Overshoot = overshoot;
	}

	// Token: 0x17000069 RID: 105
	// (get) Token: 0x06000265 RID: 613 RVA: 0x000074A6 File Offset: 0x000056A6
	public bool IsInstant
	{
		get
		{
			return this.Seconds <= 0f;
		}
	}

	// Token: 0x06000266 RID: 614 RVA: 0x000074B8 File Offset: 0x000056B8
	public Tween To(DOGetter<float> getter, DOSetter<float> setter, float value)
	{
		return DOTween.To(getter, setter, value, this.Seconds).SetEase((this.Ease == Ease.Unset) ? Ease.Linear : this.Ease, (this.Overshoot > 0f) ? this.Overshoot : DOTween.defaultEaseOvershootOrAmplitude);
	}

	// Token: 0x06000267 RID: 615 RVA: 0x000074F8 File Offset: 0x000056F8
	public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
	{
		byte ease = (byte)this.Ease;
		serializer.SerializeValue<float>(ref this.Seconds, default(FastBufferWriter.ForPrimitives));
		serializer.SerializeValue(ref ease);
		serializer.SerializeValue<float>(ref this.Overshoot, default(FastBufferWriter.ForPrimitives));
		this.Ease = (Ease)ease;
	}

	// Token: 0x06000268 RID: 616 RVA: 0x00007549 File Offset: 0x00005749
	public bool Equals(AudioFade other)
	{
		return this.Seconds == other.Seconds && this.Ease == other.Ease && this.Overshoot == other.Overshoot;
	}

	// Token: 0x06000269 RID: 617 RVA: 0x00007578 File Offset: 0x00005778
	public override bool Equals(object obj)
	{
		if (obj is AudioFade)
		{
			AudioFade other = (AudioFade)obj;
			return this.Equals(other);
		}
		return false;
	}

	// Token: 0x0600026A RID: 618 RVA: 0x0000759D File Offset: 0x0000579D
	public override int GetHashCode()
	{
		return HashCode.Combine<float, Ease, float>(this.Seconds, this.Ease, this.Overshoot);
	}

	// Token: 0x04000134 RID: 308
	public float Seconds;

	// Token: 0x04000135 RID: 309
	public Ease Ease;

	// Token: 0x04000136 RID: 310
	public float Overshoot;
}
