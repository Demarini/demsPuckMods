using System;
using Unity.Netcode;

// Token: 0x020001DC RID: 476
public class CompressedNetworkVariable<TRaw, TNetwork> : NetworkVariable<TNetwork> where TRaw : struct where TNetwork : struct
{
	// Token: 0x14000001 RID: 1
	// (add) Token: 0x06000E55 RID: 3669 RVA: 0x00043D28 File Offset: 0x00041F28
	// (remove) Token: 0x06000E56 RID: 3670 RVA: 0x00043D60 File Offset: 0x00041F60
	public event Action<TRaw, TRaw> OnRawValueChanged;

	// Token: 0x06000E57 RID: 3671 RVA: 0x00043D98 File Offset: 0x00041F98
	public CompressedNetworkVariable(Func<TRaw, TNetwork> compressor, Func<TNetwork, TRaw> decompressor, TRaw initialValue = default(TRaw), NetworkVariableReadPermission readPerm = NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission writePerm = NetworkVariableWritePermission.Server) : base(compressor(initialValue), readPerm, writePerm)
	{
		this.compressor = compressor;
		this.decompressor = decompressor;
		this.cachedValue = initialValue;
		this.OnValueChanged = (NetworkVariable<TNetwork>.OnValueChangedDelegate)Delegate.Combine(this.OnValueChanged, new NetworkVariable<TNetwork>.OnValueChangedDelegate(this.OnCompressedValueChanged));
	}

	// Token: 0x17000121 RID: 289
	// (get) Token: 0x06000E58 RID: 3672 RVA: 0x00043DED File Offset: 0x00041FED
	// (set) Token: 0x06000E59 RID: 3673 RVA: 0x00043DF8 File Offset: 0x00041FF8
	public new TRaw Value
	{
		get
		{
			return this.cachedValue;
		}
		set
		{
			TRaw traw = this.cachedValue;
			this.cachedValue = value;
			base.Value = this.compressor(value);
			if (!this.cachedValue.Equals(traw))
			{
				Action<TRaw, TRaw> onRawValueChanged = this.OnRawValueChanged;
				if (onRawValueChanged == null)
				{
					return;
				}
				onRawValueChanged(traw, this.cachedValue);
			}
		}
	}

	// Token: 0x06000E5A RID: 3674 RVA: 0x00043E58 File Offset: 0x00042058
	private void OnCompressedValueChanged(TNetwork previousCompressed, TNetwork newCompressed)
	{
		TRaw arg = this.cachedValue;
		this.cachedValue = this.decompressor(newCompressed);
		Action<TRaw, TRaw> onRawValueChanged = this.OnRawValueChanged;
		if (onRawValueChanged == null)
		{
			return;
		}
		onRawValueChanged(arg, this.cachedValue);
	}

	// Token: 0x06000E5B RID: 3675 RVA: 0x00043E98 File Offset: 0x00042098
	public static CompressedNetworkVariable<float, short> CreateFloatToShort(float minValue, float maxValue, float initialValue = 0f, NetworkVariableReadPermission readPerm = NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission writePerm = NetworkVariableWritePermission.Server)
	{
		return new CompressedNetworkVariable<float, short>(delegate(float value)
		{
			float val = (value - minValue) / (maxValue - minValue);
			return (short)(Math.Max(0f, Math.Min(1f, val)) * 32767f);
		}, delegate(short compressed)
		{
			float num = (float)compressed / 32767f;
			return minValue + num * (maxValue - minValue);
		}, initialValue, readPerm, writePerm);
	}

	// Token: 0x06000E5C RID: 3676 RVA: 0x00043EDC File Offset: 0x000420DC
	public static CompressedNetworkVariable<float, byte> CreateFloatToByte(float minValue, float maxValue, float initialValue = 0f, NetworkVariableReadPermission readPerm = NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission writePerm = NetworkVariableWritePermission.Server)
	{
		return new CompressedNetworkVariable<float, byte>(delegate(float value)
		{
			float val = (value - minValue) / (maxValue - minValue);
			return (byte)(Math.Max(0f, Math.Min(1f, val)) * 255f);
		}, delegate(byte compressed)
		{
			float num = (float)compressed / 255f;
			return minValue + num * (maxValue - minValue);
		}, initialValue, readPerm, writePerm);
	}

	// Token: 0x04000871 RID: 2161
	private readonly Func<TRaw, TNetwork> compressor;

	// Token: 0x04000872 RID: 2162
	private readonly Func<TNetwork, TRaw> decompressor;

	// Token: 0x04000873 RID: 2163
	private TRaw cachedValue;
}
