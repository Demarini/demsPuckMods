using System;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

// Token: 0x02000371 RID: 881
[RequireComponent(typeof(MeshRendererTexturer))]
[ExecuteInEditMode]
public class JerseyTexturer : MonoBehaviour
{
	// Token: 0x06001F01 RID: 7937 RVA: 0x00053ACA File Offset: 0x00051CCA
	protected virtual void Awake()
	{
		this.meshRendererTexturer = base.GetComponent<MeshRendererTexturer>();
	}

	// Token: 0x06001F02 RID: 7938 RVA: 0x00053AD8 File Offset: 0x00051CD8
	public void SetJerseyID(int jerseyID, PlayerTeam team)
	{
		Jersey jersey = this.jerseys.Find((Jersey j) => j.ID == jerseyID && j.IsForTeam(team));
		if (jersey == null)
		{
			JerseyTexturer.Logger.Warning(string.Format("Tried to set invalid jerseyID {0} for team {1}", jerseyID, team));
			return;
		}
		this.meshRendererTexturer.SetTexture(jersey.Texture);
	}

	// Token: 0x04000BC0 RID: 3008
	[NoAutoStaticsCleanup]
	private static readonly global::Logger Logger = new global::Logger("JerseyTexturer");

	// Token: 0x04000BC1 RID: 3009
	[Header("References")]
	[SerializeField]
	private List<Jersey> jerseys = new List<Jersey>();

	// Token: 0x04000BC2 RID: 3010
	private MeshRendererTexturer meshRendererTexturer;
}
