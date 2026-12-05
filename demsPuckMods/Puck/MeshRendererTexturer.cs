using System;
using UnityEngine;

// Token: 0x02000375 RID: 885
[ExecuteInEditMode]
public class MeshRendererTexturer : MonoBehaviour
{
	// Token: 0x06001F19 RID: 7961 RVA: 0x0005449D File Offset: 0x0005269D
	private void Awake()
	{
		if (!this.meshRenderer)
		{
			this.meshRenderer = base.GetComponent<MeshRenderer>();
		}
	}

	// Token: 0x06001F1A RID: 7962 RVA: 0x000544B8 File Offset: 0x000526B8
	public void SetTexture(Texture texture)
	{
		if (!this.meshRenderer)
		{
			return;
		}
		if (this.propertyBlock == null)
		{
			this.propertyBlock = new MaterialPropertyBlock();
		}
		this.meshRenderer.GetPropertyBlock(this.propertyBlock, this.materialIndex);
		if (texture != null)
		{
			this.propertyBlock.SetTexture(this.texturePropertyName, texture);
		}
		else
		{
			this.propertyBlock.Clear();
		}
		this.meshRenderer.SetPropertyBlock(this.propertyBlock, this.materialIndex);
	}

	// Token: 0x04000BE2 RID: 3042
	[Header("References")]
	[SerializeField]
	private MeshRenderer meshRenderer;

	// Token: 0x04000BE3 RID: 3043
	[SerializeField]
	private string texturePropertyName = "_BaseMap";

	// Token: 0x04000BE4 RID: 3044
	[SerializeField]
	private int materialIndex;

	// Token: 0x04000BE5 RID: 3045
	private MaterialPropertyBlock propertyBlock;
}
