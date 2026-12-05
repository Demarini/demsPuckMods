using System;
using System.Collections.Generic;
using Unity.Netcode;

public class CompressedNetworkVariable<TRaw, TNetwork> : NetworkVariable<TNetwork> where TRaw : struct where TNetwork : struct
{
	private readonly Func<TRaw, TNetwork> compressor;

	private readonly Func<TNetwork, TRaw> decompressor;

	private TRaw rawValue;

	public new TRaw Value
	{
		get
		{
			return rawValue;
		}
		set
		{
			base.Value = compressor(value);
			SetRawValue(value);
		}
	}

	public event Action<TRaw, TRaw> OnRawValueChanged;

	public CompressedNetworkVariable(Func<TRaw, TNetwork> compressor, Func<TNetwork, TRaw> decompressor, TRaw initialValue = default(TRaw), NetworkVariableReadPermission readPerm = NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission writePerm = NetworkVariableWritePermission.Server)
		: base(compressor(initialValue), readPerm, writePerm)
	{
		this.compressor = compressor;
		this.decompressor = decompressor;
		rawValue = initialValue;
	}

	public override void ReadField(FastBufferReader reader)
	{
		base.ReadField(reader);
		rawValue = decompressor(base.Value);
	}

	public override void ReadDelta(FastBufferReader reader, bool keepDirtyDelta)
	{
		base.ReadDelta(reader, keepDirtyDelta);
		SetRawValue(decompressor(base.Value));
	}

	private void SetRawValue(TRaw value)
	{
		TRaw val = rawValue;
		rawValue = value;
		if (!EqualityComparer<TRaw>.Default.Equals(rawValue, val))
		{
			this.OnRawValueChanged?.Invoke(val, rawValue);
		}
	}

	public static CompressedNetworkVariable<float, byte> CreateFloatToByte(float minValue, float maxValue, float initialValue = 0f, NetworkVariableReadPermission readPerm = NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission writePerm = NetworkVariableWritePermission.Server)
	{
		return new CompressedNetworkVariable<float, byte>(delegate(float value)
		{
			float val = (value - minValue) / (maxValue - minValue);
			return (byte)(Math.Max(0f, Math.Min(1f, val)) * 255f);
		}, delegate(byte compressed)
		{
			float num = (float)(int)compressed / 255f;
			return minValue + num * (maxValue - minValue);
		}, initialValue, readPerm, writePerm);
	}
}
