using System;
using Unity.Collections;
using Unity.Netcode;

public struct Server : INetworkSerializable, IEquatable<Server>
{
	public FixedString32Bytes IpAddress;

	public ushort Port;

	public FixedString128Bytes Name;

	public int MaxPlayers;

	public int FrameRate;

	public bool UseVoip;

	public FixedString64Bytes GameMode;

	public AuthenticationPhase AuthenticationPhase;

	public bool IsTrusted;

	public bool IsCompetitive => GameMode == "competitive";

	public bool IsPractice => GameMode == "practice";

	public bool IsTutorial => GameMode == "tutorial";

	public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
	{
		if (serializer.IsReader)
		{
			FastBufferReader fastBufferReader = serializer.GetFastBufferReader();
			fastBufferReader.ReadValueSafe(out IpAddress, default(FastBufferWriter.ForFixedStrings));
			fastBufferReader.ReadValueSafe(out Port, default(FastBufferWriter.ForPrimitives));
			fastBufferReader.ReadValueSafe(out Name, default(FastBufferWriter.ForFixedStrings));
			fastBufferReader.ReadValueSafe(out MaxPlayers, default(FastBufferWriter.ForPrimitives));
			fastBufferReader.ReadValueSafe(out FrameRate, default(FastBufferWriter.ForPrimitives));
			fastBufferReader.ReadValueSafe(out UseVoip, default(FastBufferWriter.ForPrimitives));
			fastBufferReader.ReadValueSafe(out GameMode, default(FastBufferWriter.ForFixedStrings));
			fastBufferReader.ReadValueSafe(out AuthenticationPhase, default(FastBufferWriter.ForEnums));
			fastBufferReader.ReadValueSafe(out IsTrusted, default(FastBufferWriter.ForPrimitives));
		}
		else
		{
			FastBufferWriter fastBufferWriter = serializer.GetFastBufferWriter();
			fastBufferWriter.WriteValueSafe(in IpAddress, default(FastBufferWriter.ForFixedStrings));
			fastBufferWriter.WriteValueSafe(in Port, default(FastBufferWriter.ForPrimitives));
			fastBufferWriter.WriteValueSafe(in Name, default(FastBufferWriter.ForFixedStrings));
			fastBufferWriter.WriteValueSafe(in MaxPlayers, default(FastBufferWriter.ForPrimitives));
			fastBufferWriter.WriteValueSafe(in FrameRate, default(FastBufferWriter.ForPrimitives));
			fastBufferWriter.WriteValueSafe(in UseVoip, default(FastBufferWriter.ForPrimitives));
			fastBufferWriter.WriteValueSafe(in GameMode, default(FastBufferWriter.ForFixedStrings));
			fastBufferWriter.WriteValueSafe(in AuthenticationPhase, default(FastBufferWriter.ForEnums));
			fastBufferWriter.WriteValueSafe(in IsTrusted, default(FastBufferWriter.ForPrimitives));
		}
	}

	public bool Equals(Server other)
	{
		if (IpAddress == other.IpAddress && Port == other.Port && Name == other.Name && MaxPlayers == other.MaxPlayers && FrameRate == other.FrameRate && UseVoip == other.UseVoip && GameMode == other.GameMode && AuthenticationPhase == other.AuthenticationPhase)
		{
			return IsTrusted == other.IsTrusted;
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (obj is Server other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(HashCode.Combine(IpAddress, Port, Name, MaxPlayers, FrameRate, UseVoip, GameMode), AuthenticationPhase, IsTrusted);
	}
}
