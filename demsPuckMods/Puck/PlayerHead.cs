using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

// Token: 0x02000376 RID: 886
[ExecuteInEditMode]
public class PlayerHead : MonoBehaviour
{
	// Token: 0x06001F1C RID: 7964 RVA: 0x00054550 File Offset: 0x00052750
	public void SetFlagID(int flagID)
	{
		this.headgear.ForEach(delegate(Headgear h)
		{
			if (h.FlagGameObject != null)
			{
				h.FlagGameObject.SetActive(false);
			}
		});
		if (flagID == -1)
		{
			return;
		}
		Flag flag = this.flags.FirstOrDefault((Flag f) => f.ID == flagID);
		if (flag == null)
		{
			PlayerHead.Logger.Warning(string.Format("Tried to set invalid flagID {0}", flagID));
			return;
		}
		this.headgear.ForEach(delegate(Headgear h)
		{
			if (h.FlagGameObject != null)
			{
				h.FlagGameObject.SetActive(true);
				if (h.FlagMeshRendererTexturer != null)
				{
					h.FlagMeshRendererTexturer.SetTexture(flag.Texture);
				}
			}
		});
	}

	// Token: 0x06001F1D RID: 7965 RVA: 0x000545FC File Offset: 0x000527FC
	public void SetHeadgearID(int headgearID, PlayerRole role)
	{
		this.headgear.ForEach(delegate(Headgear h)
		{
			h.GameObject.SetActive(false);
		});
		if (headgearID == -1)
		{
			return;
		}
		Headgear headgear = this.headgear.FirstOrDefault((Headgear h) => h.ID == headgearID && h.IsForRole(role));
		if (headgear == null)
		{
			PlayerHead.Logger.Warning(string.Format("Tried to set invalid headgearID {0} for role {1}", headgearID, role));
			return;
		}
		headgear.GameObject.SetActive(true);
	}

	// Token: 0x06001F1E RID: 7966 RVA: 0x000546A4 File Offset: 0x000528A4
	public void SetMustacheID(int mustacheID)
	{
		this.mustaches.ForEach(delegate(Mustache m)
		{
			m.GameObject.SetActive(false);
		});
		if (mustacheID == -1)
		{
			return;
		}
		Mustache mustache = this.mustaches.FirstOrDefault((Mustache m) => m.ID == mustacheID);
		if (mustache == null)
		{
			PlayerHead.Logger.Warning(string.Format("Tried to set invalid mustacheID {0}", mustacheID));
			return;
		}
		mustache.GameObject.SetActive(true);
	}

	// Token: 0x06001F1F RID: 7967 RVA: 0x0005473C File Offset: 0x0005293C
	public void SetBeardID(int beardID)
	{
		this.beards.ForEach(delegate(Beard b)
		{
			b.GameObject.SetActive(false);
		});
		if (beardID == -1)
		{
			return;
		}
		Beard beard = this.beards.FirstOrDefault((Beard b) => b.ID == beardID);
		if (beard == null)
		{
			PlayerHead.Logger.Warning(string.Format("Tried to set invalid beardID {0}", beardID));
			return;
		}
		beard.GameObject.SetActive(true);
	}

	// Token: 0x04000BE6 RID: 3046
	[NoAutoStaticsCleanup]
	private static readonly global::Logger Logger = new global::Logger("PlayerHead");

	// Token: 0x04000BE7 RID: 3047
	[Header("References")]
	[SerializeField]
	private List<Flag> flags = new List<Flag>();

	// Token: 0x04000BE8 RID: 3048
	[SerializeField]
	private List<Headgear> headgear = new List<Headgear>();

	// Token: 0x04000BE9 RID: 3049
	[SerializeField]
	private List<Mustache> mustaches = new List<Mustache>();

	// Token: 0x04000BEA RID: 3050
	[SerializeField]
	private List<Beard> beards = new List<Beard>();
}
