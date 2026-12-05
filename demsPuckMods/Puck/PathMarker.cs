using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020002CC RID: 716
public class PathMarker
{
	// Token: 0x06001763 RID: 5987 RVA: 0x00039701 File Offset: 0x00037901
	public PathMarker(GameObject prefab)
	{
		this.prefab = prefab;
	}

	// Token: 0x06001764 RID: 5988 RVA: 0x0003973C File Offset: 0x0003793C
	public void Show(IReadOnlyList<Vector3> points)
	{
		bool flag = points.Count > 1;
		if (flag && this.marker == null)
		{
			this.CreateMarker();
		}
		if (flag)
		{
			this.BuildRibbon(points);
		}
		if (this.marker != null)
		{
			this.marker.SetActive(flag);
		}
	}

	// Token: 0x06001765 RID: 5989 RVA: 0x00039790 File Offset: 0x00037990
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
	}

	// Token: 0x06001766 RID: 5990 RVA: 0x000397E4 File Offset: 0x000379E4
	private void CreateMarker()
	{
		this.marker = Object.Instantiate<GameObject>(this.prefab);
		this.markerRenderer = this.marker.GetComponentInChildren<Renderer>();
		this.mesh = new Mesh();
		this.marker.GetComponentInChildren<MeshFilter>().sharedMesh = this.mesh;
	}

	// Token: 0x06001767 RID: 5991 RVA: 0x00039834 File Offset: 0x00037A34
	private void BuildRibbon(IReadOnlyList<Vector3> points)
	{
		float num = 0f;
		this.vertices.Clear();
		this.uvs.Clear();
		this.triangles.Clear();
		for (int i = 0; i < points.Count; i++)
		{
			Vector3 b = points[Mathf.Max(i - 1, 0)];
			Vector3 a = points[Mathf.Min(i + 1, points.Count - 1)];
			Vector3 b2 = Vector3.Cross(Vector3.up, (a - b).normalized) * 0.5f;
			Vector3 a2 = points[i] + Vector3.up * 0.02f;
			if (i > 0)
			{
				num += Vector3.Distance(points[i - 1], points[i]);
			}
			this.vertices.Add(a2 - b2);
			this.vertices.Add(a2 + b2);
			this.uvs.Add(new Vector2(num, 0f));
			this.uvs.Add(new Vector2(num, 1f));
			if (i > 0)
			{
				this.AddQuad(this.vertices.Count - 4);
			}
		}
		this.mesh.Clear();
		this.mesh.SetVertices(this.vertices);
		this.mesh.SetUVs(0, this.uvs);
		this.mesh.SetTriangles(this.triangles, 0);
		this.propertyBlock.SetFloat(MarkerConstants.PATH_LENGTH_ID, num);
		this.markerRenderer.SetPropertyBlock(this.propertyBlock);
	}

	// Token: 0x06001768 RID: 5992 RVA: 0x000399D4 File Offset: 0x00037BD4
	private void AddQuad(int firstVertex)
	{
		this.triangles.Add(firstVertex);
		this.triangles.Add(firstVertex + 1);
		this.triangles.Add(firstVertex + 2);
		this.triangles.Add(firstVertex + 2);
		this.triangles.Add(firstVertex + 1);
		this.triangles.Add(firstVertex + 3);
	}

	// Token: 0x040008BA RID: 2234
	private readonly GameObject prefab;

	// Token: 0x040008BB RID: 2235
	private readonly List<Vector3> vertices = new List<Vector3>();

	// Token: 0x040008BC RID: 2236
	private readonly List<Vector2> uvs = new List<Vector2>();

	// Token: 0x040008BD RID: 2237
	private readonly List<int> triangles = new List<int>();

	// Token: 0x040008BE RID: 2238
	private readonly MaterialPropertyBlock propertyBlock = new MaterialPropertyBlock();

	// Token: 0x040008BF RID: 2239
	private GameObject marker;

	// Token: 0x040008C0 RID: 2240
	private Renderer markerRenderer;

	// Token: 0x040008C1 RID: 2241
	private Mesh mesh;
}
