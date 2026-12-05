using System;
using Unity.Collections;
using Unity.Netcode;

// Token: 0x0200041F RID: 1055
public struct Server : INetworkSerializable, IEquatable<Server>
{
	// Token: 0x0600245D RID: 9309 RVA: 0x00064914 File Offset: 0x00062B14
	public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
	{
		if (serializer.IsReader)
		{
			FastBufferReader fastBufferReader = serializer.GetFastBufferReader();
			fastBufferReader.ReadValueSafe<FixedString32Bytes>(out this.IpAddress, default(FastBufferWriter.ForFixedStrings));
			fastBufferReader.ReadValueSafe<ushort>(out this.Port, default(FastBufferWriter.ForPrimitives));
			fastBufferReader.ReadValueSafe<FixedString128Bytes>(out this.Name, default(FastBufferWriter.ForFixedStrings));
			fastBufferReader.ReadValueSafe<int>(out this.MaxPlayers, default(FastBufferWriter.ForPrimitives));
			fastBufferReader.ReadValueSafe<int>(out this.FrameRate, default(FastBufferWriter.ForPrimitives));
			fastBufferReader.ReadValueSafe<bool>(out this.UseVoip, default(FastBufferWriter.ForPrimitives));
			fastBufferReader.ReadValueSafe<FixedString64Bytes>(out this.GameMode, default(FastBufferWriter.ForFixedStrings));
			fastBufferReader.ReadValueSafe<AuthenticationPhase>(out this.AuthenticationPhase, default(FastBufferWriter.ForEnums));
			fastBufferReader.ReadValueSafe<bool>(out this.IsTrusted, default(FastBufferWriter.ForPrimitives));
			return;
		}
		FastBufferWriter fastBufferWriter = serializer.GetFastBufferWriter();
		fastBufferWriter.WriteValueSafe<FixedString32Bytes>(this.IpAddress, default(FastBufferWriter.ForFixedStrings));
		fastBufferWriter.WriteValueSafe<ushort>(this.Port, default(FastBufferWriter.ForPrimitives));
		fastBufferWriter.WriteValueSafe<FixedString128Bytes>(this.Name, default(FastBufferWriter.ForFixedStrings));
		fastBufferWriter.WriteValueSafe<int>(this.MaxPlayers, default(FastBufferWriter.ForPrimitives));
		fastBufferWriter.WriteValueSafe<int>(this.FrameRate, default(FastBufferWriter.ForPrimitives));
		fastBufferWriter.WriteValueSafe<bool>(this.UseVoip, default(FastBufferWriter.ForPrimitives));
		fastBufferWriter.WriteValueSafe<FixedString64Bytes>(this.GameMode, default(FastBufferWriter.ForFixedStrings));
		fastBufferWriter.WriteValueSafe<AuthenticationPhase>(this.AuthenticationPhase, default(FastBufferWriter.ForEnums));
		fastBufferWriter.WriteValueSafe<bool>(this.IsTrusted, default(FastBufferWriter.ForPrimitives));
	}

	// Token: 0x170005A0 RID: 1440
	// (get) Token: 0x0600245E RID: 9310 RVA: 0x00064ACB File Offset: 0x00062CCB
	public bool IsCompetitive
	{
		get
		{
			return this.GameMode == "competitive";
		}
	}

	// Token: 0x170005A1 RID: 1441
	// (get) Token: 0x0600245F RID: 9311 RVA: 0x00064ADD File Offset: 0x00062CDD
	public bool IsPractice
	{
		get
		{
			return this.GameMode == "practice";
		}
	}

	// Token: 0x170005A2 RID: 1442
	// (get) Token: 0x06002460 RID: 9312 RVA: 0x00064AEF File Offset: 0x00062CEF
	public bool IsTutorial
	{
		get
		{
			return this.GameMode == "tutorial";
		}
	}

	// Token: 0x06002461 RID: 9313 RVA: 0x00064B04 File Offset: 0x00062D04
	public bool Equals(Server other)
	{
		return this.IpAddress == other.IpAddress && this.Port == other.Port && this.Name == other.Name && this.MaxPlayers == other.MaxPlayers && this.FrameRate == other.FrameRate && this.UseVoip == other.UseVoip && this.GameMode == other.GameMode && this.AuthenticationPhase == other.AuthenticationPhase && this.IsTrusted == other.IsTrusted;
	}

	// Token: 0x06002462 RID: 9314 RVA: 0x00064BA4 File Offset: 0x00062DA4
	public override bool Equals(object obj)
	{
		if (obj is Server)
		{
			Server other = (Server)obj;
			return this.Equals(other);
		}
		return false;
	}

	// Token: 0x06002463 RID: 9315 RVA: 0x00064BCC File Offset: 0x00062DCC
	public override int GetHashCode()
	{
		return HashCode.Combine<int, AuthenticationPhase, bool>(HashCode.Combine<FixedString32Bytes, ushort, FixedString128Bytes, int, int, bool, FixedString64Bytes>(this.IpAddress, this.Port, this.Name, this.MaxPlayers, this.FrameRate, this.UseVoip, this.GameMode), this.AuthenticationPhase, this.IsTrusted);
	}

	// Token: 0x04000F22 RID: 3874
	public FixedString32Bytes IpAddress;

	// Token: 0x04000F23 RID: 3875
	public ushort Port;

	// Token: 0x04000F24 RID: 3876
	public FixedString128Bytes Name;

	// Token: 0x04000F25 RID: 3877
	public int MaxPlayers;

	// Token: 0x04000F26 RID: 3878
	public int FrameRate;

	// Token: 0x04000F27 RID: 3879
	public bool UseVoip;

	// Token: 0x04000F28 RID: 3880
	public FixedString64Bytes GameMode;

	// Token: 0x04000F29 RID: 3881
	public AuthenticationPhase AuthenticationPhase;

	// Token: 0x04000F2A RID: 3882
	public bool IsTrusted;
}
