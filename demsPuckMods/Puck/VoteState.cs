using System;
using Unity.Collections;
using Unity.Netcode;

public struct VoteState : INetworkSerializable, IEquatable<VoteState>
{
	public int Id;

	public FixedString32Bytes Name;

	public FixedString128Bytes Title;

	public FixedString64Bytes Description;

	public int TeamMask;

	public FixedString32Bytes SteamId;

	public FixedString64Bytes Data;

	public FixedString128Bytes Question;

	public VoteOutcome Outcome;

	public bool IncludesTeam(PlayerTeam team)
	{
		return (TeamMask & GetTeamBit(team)) != 0;
	}

	public static int GetTeamMask(PlayerTeam[] teams)
	{
		int num = 0;
		foreach (PlayerTeam team in teams)
		{
			num |= GetTeamBit(team);
		}
		return num;
	}

	private static int GetTeamBit(PlayerTeam team)
	{
		return 1 << (int)team;
	}

	public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
	{
		serializer.SerializeValue(ref Id, default(FastBufferWriter.ForPrimitives));
		serializer.SerializeValue(ref Name, default(FastBufferWriter.ForFixedStrings));
		serializer.SerializeValue(ref Title, default(FastBufferWriter.ForFixedStrings));
		serializer.SerializeValue(ref Description, default(FastBufferWriter.ForFixedStrings));
		serializer.SerializeValue(ref TeamMask, default(FastBufferWriter.ForPrimitives));
		serializer.SerializeValue(ref SteamId, default(FastBufferWriter.ForFixedStrings));
		serializer.SerializeValue(ref Data, default(FastBufferWriter.ForFixedStrings));
		serializer.SerializeValue(ref Question, default(FastBufferWriter.ForFixedStrings));
		serializer.SerializeValue(ref Outcome, default(FastBufferWriter.ForEnums));
	}

	public override int GetHashCode()
	{
		return Id;
	}

	public bool Equals(VoteState other)
	{
		if (Id == other.Id && Name == other.Name && Title == other.Title && Description == other.Description && TeamMask == other.TeamMask && SteamId == other.SteamId && Data == other.Data && Question == other.Question)
		{
			return Outcome == other.Outcome;
		}
		return false;
	}
}
