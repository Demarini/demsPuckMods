using System;
using UnityEngine;

// Token: 0x0200003E RID: 62
[Serializable]
public class Jersey
{
	// Token: 0x060001BC RID: 444 RVA: 0x00005CA0 File Offset: 0x00003EA0
	public bool IsForTeam(PlayerTeam team)
	{
		bool result;
		if (team != PlayerTeam.Blue)
		{
			if (team != PlayerTeam.Red)
			{
				result = ((this.Team & JerseyTeam.Any) > (JerseyTeam)0);
			}
			else
			{
				result = ((this.Team & JerseyTeam.Red) > (JerseyTeam)0);
			}
		}
		else
		{
			result = ((this.Team & JerseyTeam.Blue) > (JerseyTeam)0);
		}
		return result;
	}

	// Token: 0x040000EA RID: 234
	public int ID;

	// Token: 0x040000EB RID: 235
	public JerseyTeam Team;

	// Token: 0x040000EC RID: 236
	public Texture Texture;
}
