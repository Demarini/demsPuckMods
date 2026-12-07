using System;
using DG.Tweening;
using DG.Tweening.Core;
using Unity.Netcode;

[Serializable]
public struct AudioFade(float seconds, Ease ease, float overshoot = 0f) : INetworkSerializable, IEquatable<AudioFade>
{
	public float Seconds = seconds;

	public Ease Ease = ease;

	public float Overshoot = overshoot;

	public bool IsInstant => Seconds <= 0f;

	public Tween To(DOGetter<float> getter, DOSetter<float> setter, float value)
	{
		return DOTween.To(getter, setter, value, Seconds).SetEase((Ease == Ease.Unset) ? Ease.Linear : Ease, (Overshoot > 0f) ? Overshoot : DOTween.defaultEaseOvershootOrAmplitude);
	}

	public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
	{
		byte value = (byte)Ease;
		serializer.SerializeValue(ref Seconds, default(FastBufferWriter.ForPrimitives));
		serializer.SerializeValue(ref value);
		serializer.SerializeValue(ref Overshoot, default(FastBufferWriter.ForPrimitives));
		Ease = (Ease)value;
	}

	public bool Equals(AudioFade other)
	{
		if (Seconds == other.Seconds && Ease == other.Ease)
		{
			return Overshoot == other.Overshoot;
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (obj is AudioFade other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(Seconds, Ease, Overshoot);
	}
}
