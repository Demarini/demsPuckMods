using System;
using System.Collections.Generic;

// Token: 0x0200021C RID: 540
public class CompetitiveGameModeConfig : StandardGameModeConfig
{
	// Token: 0x170002CC RID: 716
	// (get) Token: 0x060010B3 RID: 4275 RVA: 0x000264C6 File Offset: 0x000246C6
	// (set) Token: 0x060010B4 RID: 4276 RVA: 0x000264CE File Offset: 0x000246CE
	public Dictionary<PlayerTeam, string[]> teamAssignments { get; set; } = new Dictionary<PlayerTeam, string[]>();
}
