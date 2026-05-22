using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200001B RID: 27
public class MeshRendererHider : MonoBehaviour
{
	// Token: 0x0600008F RID: 143 RVA: 0x000039B6 File Offset: 0x00001BB6
	private void Awake()
	{
		if (this.useChildrenMeshRenderers)
		{
			this.meshRenderers = new List<MeshRenderer>(base.GetComponentsInChildren<MeshRenderer>(true));
			this.meshRenderers.RemoveAll((MeshRenderer meshRenderer) => this.meshRendererBlacklist.Contains(meshRenderer));
		}
	}

	// Token: 0x06000090 RID: 144 RVA: 0x000039EC File Offset: 0x00001BEC
	public void HideMeshRenderers()
	{
		foreach (MeshRenderer meshRenderer in this.meshRenderers)
		{
			meshRenderer.enabled = false;
		}
	}

	// Token: 0x06000091 RID: 145 RVA: 0x00003A40 File Offset: 0x00001C40
	public void ShowMeshRenderers()
	{
		foreach (MeshRenderer meshRenderer in this.meshRenderers)
		{
			meshRenderer.enabled = true;
		}
	}

	// Token: 0x04000040 RID: 64
	[Header("Settings")]
	[SerializeField]
	public List<MeshRenderer> meshRenderers;

	// Token: 0x04000041 RID: 65
	[SerializeField]
	public List<MeshRenderer> meshRendererBlacklist;

	// Token: 0x04000042 RID: 66
	[SerializeField]
	public bool useChildrenMeshRenderers = true;
}
