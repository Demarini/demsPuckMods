using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020002CD RID: 717
public class SectorMarker
{
	// Token: 0x06001769 RID: 5993 RVA: 0x00039A34 File Offset: 0x00037C34
	public SectorMarker(GameObject prefab)
	{
		this.prefab = prefab;
	}

	// Token: 0x0600176A RID: 5994 RVA: 0x00039A94 File Offset: 0x00037C94
	public void Show(MarkerSector sector)
	{
		if (this.marker == null)
		{
			this.CreateMarker();
		}
		Vector3 vector = VectorMath.Flatten(sector.Toward);
		Quaternion rotation = (vector == Vector3.zero) ? Quaternion.identity : Quaternion.LookRotation(vector, Vector3.up);
		this.marker.transform.SetPositionAndRotation(sector.Apex + Vector3.up * 0.02f, rotation);
		this.BuildQuad(sector.Radius, sector.HalfAngle);
		this.propertyBlock.Clear();
		this.propertyBlock.SetFloat(MarkerConstants.SECTOR_RADIUS_ID, sector.Radius);
		this.propertyBlock.SetFloat(MarkerConstants.SECTOR_HALF_ANGLE_ID, sector.HalfAngle * 0.017453292f);
		if (sector.Color != null)
		{
			MaterialPropertyBlock materialPropertyBlock = this.propertyBlock;
			int marker_COLOR_ID = MarkerConstants.MARKER_COLOR_ID;
			Color value = sector.Color.Value;
			value.a = this.defaultAlpha;
			materialPropertyBlock.SetColor(marker_COLOR_ID, value);
		}
		this.markerRenderer.SetPropertyBlock(this.propertyBlock);
	}

	// Token: 0x0600176B RID: 5995 RVA: 0x00039BB4 File Offset: 0x00037DB4
	public void Clear()
	{
		if (this.marker != null)
		{
			Object.Destroy(this.marker);
		}
		if (this.mesh != null)
		{
			Object.Destroy(this.mesh);
		}
		this.marker = null;
		this.markerRenderer = null;
		this.mesh = null;
		this.builtRadius = float.NaN;
		this.builtHalfAngle = float.NaN;
	}

	// Token: 0x0600176C RID: 5996 RVA: 0x00039C20 File Offset: 0x00037E20
	private void CreateMarker()
	{
		this.marker = Object.Instantiate<GameObject>(this.prefab);
		this.markerRenderer = this.marker.GetComponentInChildren<Renderer>();
		this.mesh = new Mesh();
		Material sharedMaterial = this.markerRenderer.sharedMaterial;
		this.defaultAlpha = sharedMaterial.GetColor(MarkerConstants.MARKER_COLOR_ID).a;
		this.margin = sharedMaterial.GetFloat(MarkerConstants.SECTOR_SPOT_RADIUS_ID) + sharedMaterial.GetFloat(MarkerConstants.SECTOR_LINE_WIDTH_ID);
		this.marker.GetComponentInChildren<MeshFilter>().sharedMesh = this.mesh;
	}

	// Token: 0x0600176D RID: 5997 RVA: 0x00039CB0 File Offset: 0x00037EB0
	private void BuildQuad(float radius, float halfAngle)
	{
		if (radius == this.builtRadius && halfAngle == this.builtHalfAngle)
		{
			return;
		}
		this.builtRadius = radius;
		this.builtHalfAngle = halfAngle;
		float num = radius * Mathf.Sin(Mathf.Clamp(halfAngle, 0f, 90f) * 0.017453292f) + this.margin;
		float z = -this.margin;
		float z2 = radius + this.margin;
		this.vertices.Clear();
		this.vertices.Add(new Vector3(-num, 0f, z));
		this.vertices.Add(new Vector3(-num, 0f, z2));
		this.vertices.Add(new Vector3(num, 0f, z));
		this.vertices.Add(new Vector3(num, 0f, z2));
		this.mesh.Clear();
		this.mesh.SetVertices(this.vertices);
		this.mesh.SetTriangles(this.triangles, 0);
		this.mesh.RecalculateBounds();
	}

	// Token: 0x040008C2 RID: 2242
	private readonly GameObject prefab;

	// Token: 0x040008C3 RID: 2243
	private readonly List<Vector3> vertices = new List<Vector3>(4);

	// Token: 0x040008C4 RID: 2244
	private readonly int[] triangles = new int[]
	{
		0,
		1,
		2,
		2,
		1,
		3
	};

	// Token: 0x040008C5 RID: 2245
	private readonly MaterialPropertyBlock propertyBlock = new MaterialPropertyBlock();

	// Token: 0x040008C6 RID: 2246
	private GameObject marker;

	// Token: 0x040008C7 RID: 2247
	private Renderer markerRenderer;

	// Token: 0x040008C8 RID: 2248
	private Mesh mesh;

	// Token: 0x040008C9 RID: 2249
	private float defaultAlpha;

	// Token: 0x040008CA RID: 2250
	private float margin;

	// Token: 0x040008CB RID: 2251
	private float builtRadius = float.NaN;

	// Token: 0x040008CC RID: 2252
	private float builtHalfAngle = float.NaN;
}
