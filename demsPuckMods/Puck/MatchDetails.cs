using System;
using System.Collections.Generic;
using System.Linq;

// Token: 0x02000092 RID: 146
public class MatchDetails : MatchRecord
{
	// Token: 0x17000113 RID: 275
	// (get) Token: 0x060004AC RID: 1196 RVA: 0x0000C6E4 File Offset: 0x0000A8E4
	// (set) Token: 0x060004AD RID: 1197 RVA: 0x0000C6EC File Offset: 0x0000A8EC
	public MatchParticipant[] players { get; set; }

	// Token: 0x17000114 RID: 276
	// (get) Token: 0x060004AE RID: 1198 RVA: 0x0000C6F5 File Offset: 0x0000A8F5
	// (set) Token: 0x060004AF RID: 1199 RVA: 0x0000C6FD File Offset: 0x0000A8FD
	public MatchSkaterStatistics[] skaterStatistics { get; set; }

	// Token: 0x17000115 RID: 277
	// (get) Token: 0x060004B0 RID: 1200 RVA: 0x0000C706 File Offset: 0x0000A906
	// (set) Token: 0x060004B1 RID: 1201 RVA: 0x0000C70E File Offset: 0x0000A90E
	public MatchGoalieStatistics[] goalieStatistics { get; set; }

	// Token: 0x060004B2 RID: 1202 RVA: 0x0000C718 File Offset: 0x0000A918
	public MatchSkaterStatistics GetSkaterStatistics(MatchParticipant participant)
	{
		return this.skaterStatistics.FirstOrDefault((MatchSkaterStatistics statistics) => MatchDetails.IsOf(participant, statistics.steamId, statistics.team));
	}

	// Token: 0x060004B3 RID: 1203 RVA: 0x0000C74C File Offset: 0x0000A94C
	public MatchGoalieStatistics GetGoalieStatistics(MatchParticipant participant)
	{
		return this.goalieStatistics.FirstOrDefault((MatchGoalieStatistics statistics) => MatchDetails.IsOf(participant, statistics.steamId, statistics.team));
	}

	// Token: 0x060004B4 RID: 1204 RVA: 0x0000C77D File Offset: 0x0000A97D
	public int GetGoals(MatchParticipant participant)
	{
		return this.GetRoleStatistics(participant).Sum((RoleStatistics statistics) => statistics.goals);
	}

	// Token: 0x060004B5 RID: 1205 RVA: 0x0000C7AA File Offset: 0x0000A9AA
	public int GetAssists(MatchParticipant participant)
	{
		return this.GetRoleStatistics(participant).Sum((RoleStatistics statistics) => statistics.primaryAssists + statistics.secondaryAssists);
	}

	// Token: 0x060004B6 RID: 1206 RVA: 0x0000C7D8 File Offset: 0x0000A9D8
	private IEnumerable<RoleStatistics> GetRoleStatistics(MatchParticipant participant)
	{
		return (from statistics in this.skaterStatistics
		where MatchDetails.IsOf(participant, statistics.steamId, statistics.team)
		select statistics).Concat(from statistics in this.goalieStatistics
		where MatchDetails.IsOf(participant, statistics.steamId, statistics.team)
		select statistics);
	}

	// Token: 0x060004B7 RID: 1207 RVA: 0x0000C825 File Offset: 0x0000AA25
	private static bool IsOf(MatchParticipant participant, string steamId, string team)
	{
		return participant.steamId == steamId && participant.team == team;
	}
}
