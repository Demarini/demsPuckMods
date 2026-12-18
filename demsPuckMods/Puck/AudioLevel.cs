using System;
using Unity.Netcode;

public struct AudioLevel : INetworkSerializable, IEquatable<AudioLevel>
{
	private const float MinValue = 0f;

	private const float MaxValue = 3f;

	public float Value;

	public bool HasFrom;

	public float From;

	public AudioFade Fade;

	public byte Sequence;

	public bool IsInstant => Fade.IsInstant;

	public short CompressedValue => Compress(Value);

	public AudioLevel(float value)
		: this(value, hasFrom: false, 0f, default(AudioFade), 0)
	{
	}

	public AudioLevel(float value, AudioFade fade, byte sequence)
		: this(value, hasFrom: false, 0f, fade, sequence)
	{
	}

	public AudioLevel(float from, float value, AudioFade fade, byte sequence)
		: this(value, hasFrom: true, from, fade, sequence)
	{
	}

	private AudioLevel(float value, bool hasFrom, float from, AudioFade fade, byte sequence)
	{
		Value = Quantize(value);
		HasFrom = hasFrom;
		From = (hasFrom ? Quantize(from) : 0f);
		Fade = fade;
		Sequence = (byte)((!fade.IsInstant) ? sequence : 0);
	}

	public static AudioLevel FromCompressedValue(short compressedValue)
	{
		return new AudioLevel(Decompress(compressedValue));
	}

	public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
	{
		short value = Compress(Value);
		short value2 = Compress(From);
		bool value3 = !Fade.IsInstant;
		serializer.SerializeValue(ref value, default(FastBufferWriter.ForPrimitives));
		serializer.SerializeValue(ref value3, default(FastBufferWriter.ForPrimitives));
		if (value3)
		{
			serializer.SerializeValue(ref Fade, default(FastBufferWriter.ForNetworkSerializable));
			serializer.SerializeValue(ref Sequence);
			serializer.SerializeValue(ref HasFrom, default(FastBufferWriter.ForPrimitives));
			if (HasFrom)
			{
				serializer.SerializeValue(ref value2, default(FastBufferWriter.ForPrimitives));
			}
		}
		if (serializer.IsReader)
		{
			Value = Decompress(value);
			if (!value3)
			{
				Fade = default(AudioFade);
				Sequence = 0;
				HasFrom = false;
			}
			From = (HasFrom ? Decompress(value2) : 0f);
		}
	}

	public bool Equals(AudioLevel other)
	{
		if (Value == other.Value && HasFrom == other.HasFrom && From == other.From && Fade.Equals(other.Fade))
		{
			return Sequence == other.Sequence;
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (obj is AudioLevel other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(Value, HasFrom, From, Fade, Sequence);
	}

	private static float Quantize(float value)
	{
		return Decompress(Compress(value));
	}

	private static short Compress(float value)
	{
		return NetworkUtils.CompressFloatToShort(value, 0f, 3f);
	}

	private static float Decompress(short value)
	{
		return NetworkUtils.DecompressShortToFloat(value, 0f, 3f);
	}
}
