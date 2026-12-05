using System;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

// Token: 0x0200036C RID: 876
public class StickMesh : MonoBehaviour
{
	// Token: 0x170004E4 RID: 1252
	// (get) Token: 0x06001ECE RID: 7886 RVA: 0x000529B2 File Offset: 0x00050BB2
	[HideInInspector]
	public Collider ShaftCollider
	{
		get
		{
			return this.shaftCollider;
		}
	}

	// Token: 0x170004E5 RID: 1253
	// (get) Token: 0x06001ECF RID: 7887 RVA: 0x000529BA File Offset: 0x00050BBA
	[HideInInspector]
	public Collider BladeCollider
	{
		get
		{
			return this.bladeCollider;
		}
	}

	// Token: 0x06001ED0 RID: 7888 RVA: 0x000529C2 File Offset: 0x00050BC2
	private void OnDestroy()
	{
		Object.Destroy(this.stickMeshRenderer.material);
		Object.Destroy(this.shaftTapeMeshRenderer.material);
		Object.Destroy(this.bladeTapeMeshRenderer.material);
	}

	// Token: 0x06001ED1 RID: 7889 RVA: 0x000529F4 File Offset: 0x00050BF4
	public void SetSkinID(int skinID, PlayerTeam team)
	{
		StickSkin stickSkin = this.skins.Find((StickSkin s) => s.ID == skinID && s.IsForTeam(team));
		if (stickSkin == null)
		{
			StickMesh.Logger.Warning(string.Format("Tried to set invalid skinID {0}", skinID));
			return;
		}
		RendererUtils.SwapMaterial(this.stickMeshRenderer, stickSkin.Material, 0);
	}

	// Token: 0x06001ED2 RID: 7890 RVA: 0x00052A64 File Offset: 0x00050C64
	public void SetShaftTapeID(int shaftTapeID)
	{
		if (shaftTapeID == -1)
		{
			this.shaftTapeGameObject.SetActive(false);
			return;
		}
		StickTape stickTape = this.shaftTapes.Find((StickTape t) => t.ID == shaftTapeID && t.Material != null);
		if (stickTape == null)
		{
			StickMesh.Logger.Warning(string.Format("Tried to set invalid shaftTapeID {0}", shaftTapeID));
			return;
		}
		this.shaftTapeGameObject.SetActive(true);
		RendererUtils.SwapMaterial(this.shaftTapeMeshRenderer, stickTape.Material, 0);
	}

	// Token: 0x06001ED3 RID: 7891 RVA: 0x00052AF0 File Offset: 0x00050CF0
	public void SetBladeTapeID(int bladeTapeID)
	{
		if (bladeTapeID == -1)
		{
			this.bladeTapeGameObject.SetActive(false);
			return;
		}
		StickTape stickTape = this.bladeTapes.Find((StickTape t) => t.ID == bladeTapeID && t.Material != null);
		if (stickTape == null)
		{
			StickMesh.Logger.Warning(string.Format("Tried to set invalid bladeTapeID {0}", bladeTapeID));
			return;
		}
		this.bladeTapeGameObject.SetActive(true);
		RendererUtils.SwapMaterial(this.bladeTapeMeshRenderer, stickTape.Material, 0);
	}

	// Token: 0x04000B85 RID: 2949
	[NoAutoStaticsCleanup]
	private static readonly global::Logger Logger = new global::Logger("StickMesh");

	// Token: 0x04000B86 RID: 2950
	[Header("Settings")]
	[SerializeField]
	private List<StickSkin> skins = new List<StickSkin>();

	// Token: 0x04000B87 RID: 2951
	[SerializeField]
	private List<StickTape> shaftTapes = new List<StickTape>();

	// Token: 0x04000B88 RID: 2952
	[SerializeField]
	private List<StickTape> bladeTapes = new List<StickTape>();

	// Token: 0x04000B89 RID: 2953
	[Header("References")]
	[SerializeField]
	private MeshRenderer stickMeshRenderer;

	// Token: 0x04000B8A RID: 2954
	[SerializeField]
	private GameObject shaftTapeGameObject;

	// Token: 0x04000B8B RID: 2955
	[SerializeField]
	private MeshRenderer shaftTapeMeshRenderer;

	// Token: 0x04000B8C RID: 2956
	[SerializeField]
	private GameObject bladeTapeGameObject;

	// Token: 0x04000B8D RID: 2957
	[SerializeField]
	private MeshRenderer bladeTapeMeshRenderer;

	// Token: 0x04000B8E RID: 2958
	[Space(20f)]
	[SerializeField]
	private Collider shaftCollider;

	// Token: 0x04000B8F RID: 2959
	[SerializeField]
	private Collider bladeCollider;
}
