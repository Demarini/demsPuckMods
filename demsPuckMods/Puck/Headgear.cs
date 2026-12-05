using System;
using UnityEngine;

// Token: 0x02000038 RID: 56
[Serializable]
public class Headgear
{
	// Token: 0x17000045 RID: 69
	// (get) Token: 0x0600018E RID: 398 RVA: 0x000057C0 File Offset: 0x000039C0
	public MeshRendererTexturer FlagMeshRendererTexturer
	{
		get
		{
			if (!this.FlagGameObject)
			{
				return null;
			}
			return this.FlagGameObject.GetComponent<MeshRendererTexturer>();
		}
	}

	// Token: 0x0600018F RID: 399 RVA: 0x000057DC File Offset: 0x000039DC
	public bool IsForRole(PlayerRole role)
	{
		bool result;
		if (role != PlayerRole.Attacker)
		{
			if (role != PlayerRole.Goalie)
			{
				result = ((this.Role & HeadgearRole.Any) > (HeadgearRole)0);
			}
			else
			{
				result = ((this.Role & HeadgearRole.Goalie) > (HeadgearRole)0);
			}
		}
		else
		{
			result = ((this.Role & HeadgearRole.Attacker) > (HeadgearRole)0);
		}
		return result;
	}

	// Token: 0x040000D6 RID: 214
	public int ID;

	// Token: 0x040000D7 RID: 215
	public GameObject GameObject;

	// Token: 0x040000D8 RID: 216
	public GameObject FlagGameObject;

	// Token: 0x040000D9 RID: 217
	public HeadgearRole Role;
}
