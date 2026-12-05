using System;
using Unity.Collections;
using Unity.Netcode;

// Token: 0x0200027E RID: 638
public struct VoteState : INetworkSerializable, IEquatable<VoteState>
{
	// Token: 0x060014AC RID: 5292 RVA: 0x00031963 File Offset: 0x0002FB63
	public bool IncludesTeam(PlayerTeam team)
	{
		return (this.TeamMask & VoteState.GetTeamBit(team)) != 0;
	}

	// Token: 0x060014AD RID: 5293 RVA: 0x00031978 File Offset: 0x0002FB78
	public static int GetTeamMask(PlayerTeam[] teams)
	{
		int num = 0;
		foreach (PlayerTeam team in teams)
		{
			num |= VoteState.GetTeamBit(team);
		}
		return num;
	}

	// Token: 0x060014AE RID: 5294 RVA: 0x000319A5 File Offset: 0x0002FBA5
	private static int GetTeamBit(PlayerTeam team)
	{
		return 1 << (int)team;
	}

	// Token: 0x060014AF RID: 5295 RVA: 0x000319B0 File Offset: 0x0002FBB0
	public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
	{
		serializer.SerializeValue<int>(ref this.Id, default(FastBufferWriter.ForPrimitives));
		serializer.SerializeValue<FixedString32Bytes>(ref this.Name, default(FastBufferWriter.ForFixedStrings));
		serializer.SerializeValue<FixedString128Bytes>(ref this.Title, default(FastBufferWriter.ForFixedStrings));
		serializer.SerializeValue<FixedString64Bytes>(ref this.Description, default(FastBufferWriter.ForFixedStrings));
		serializer.SerializeValue<int>(ref this.TeamMask, default(FastBufferWriter.ForPrimitives));
		serializer.SerializeValue<FixedString32Bytes>(ref this.SteamId, default(FastBufferWriter.ForFixedStrings));
		serializer.SerializeValue<FixedString64Bytes>(ref this.Data, default(FastBufferWriter.ForFixedStrings));
		serializer.SerializeValue<FixedString128Bytes>(ref this.Question, default(FastBufferWriter.ForFixedStrings));
		serializer.SerializeValue<VoteOutcome>(ref this.Outcome, default(FastBufferWriter.ForEnums));
	}

	// Token: 0x060014B0 RID: 5296 RVA: 0x00031A83 File Offset: 0x0002FC83
	public override int GetHashCode()
	{
		return this.Id;
	}

	// Token: 0x060014B1 RID: 5297 RVA: 0x00031A8C File Offset: 0x0002FC8C
	public bool Equals(VoteState other)
	{
		return this.Id == other.Id && this.Name == other.Name && this.Title == other.Title && this.Description == other.Description && this.TeamMask == other.TeamMask && this.SteamId == other.SteamId && this.Data == other.Data && this.Question == other.Question && this.Outcome == other.Outcome;
	}

	// Token: 0x04000766 RID: 1894
	public int Id;

	// Token: 0x04000767 RID: 1895
	public FixedString32Bytes Name;

	// Token: 0x04000768 RID: 1896
	public FixedString128Bytes Title;

	// Token: 0x04000769 RID: 1897
	public FixedString64Bytes Description;

	// Token: 0x0400076A RID: 1898
	public int TeamMask;

	// Token: 0x0400076B RID: 1899
	public FixedString32Bytes SteamId;

	// Token: 0x0400076C RID: 1900
	public FixedString64Bytes Data;

	// Token: 0x0400076D RID: 1901
	public FixedString128Bytes Question;

	// Token: 0x0400076E RID: 1902
	public VoteOutcome Outcome;
}
