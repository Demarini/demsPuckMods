using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000374 RID: 884
public class MeshRendererHider : MonoBehaviour
{
	// Token: 0x06001F14 RID: 7956 RVA: 0x000543A1 File Offset: 0x000525A1
	private void Awake()
	{
		if (this.useChildrenMeshRenderers)
		{
			this.meshRenderers = new List<MeshRenderer>(base.GetComponentsInChildren<MeshRenderer>(true));
			this.meshRenderers.RemoveAll((MeshRenderer meshRenderer) => this.meshRendererBlacklist.Contains(meshRenderer));
		}
	}

	// Token: 0x06001F15 RID: 7957 RVA: 0x000543D8 File Offset: 0x000525D8
	public void HideMeshRenderers()
	{
		foreach (MeshRenderer meshRenderer in this.meshRenderers)
		{
			meshRenderer.enabled = false;
		}
	}

	// Token: 0x06001F16 RID: 7958 RVA: 0x0005442C File Offset: 0x0005262C
	public void ShowMeshRenderers()
	{
		foreach (MeshRenderer meshRenderer in this.meshRenderers)
		{
			meshRenderer.enabled = true;
		}
	}

	// Token: 0x04000BDF RID: 3039
	[Header("Settings")]
	[SerializeField]
	public List<MeshRenderer> meshRenderers;

	// Token: 0x04000BE0 RID: 3040
	[SerializeField]
	public List<MeshRenderer> meshRendererBlacklist;

	// Token: 0x04000BE1 RID: 3041
	[SerializeField]
	public bool useChildrenMeshRenderers = true;
}
