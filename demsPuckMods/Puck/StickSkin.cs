using System;
using UnityEngine;

// Token: 0x02000041 RID: 65
[Serializable]
public class StickSkin
{
	// Token: 0x060001BF RID: 447 RVA: 0x00005CE0 File Offset: 0x00003EE0
	public bool IsForTeam(PlayerTeam team)
	{
		bool result;
		if (team != PlayerTeam.Blue)
		{
			if (team != PlayerTeam.Red)
			{
				result = ((this.Team & StickSkinTeam.Any) > (StickSkinTeam)0);
			}
			else
			{
				result = ((this.Team & StickSkinTeam.Red) > (StickSkinTeam)0);
			}
		}
		else
		{
			result = ((this.Team & StickSkinTeam.Blue) > (StickSkinTeam)0);
		}
		return result;
	}

	// Token: 0x040000F3 RID: 243
	public int ID;

	// Token: 0x040000F4 RID: 244
	public StickSkinTeam Team;

	// Token: 0x040000F5 RID: 245
	public Material Material;
}
