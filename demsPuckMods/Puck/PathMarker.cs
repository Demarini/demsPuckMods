using System.Collections.Generic;
using UnityEngine;

public class PathMarker
{
	private readonly GameObject prefab;

	private readonly List<Vector3> vertices = new List<Vector3>();

	private readonly List<Vector2> uvs = new List<Vector2>();

	private readonly List<int> triangles = new List<int>();

	private readonly MaterialPropertyBlock propertyBlock = new MaterialPropertyBlock();

	private GameObject marker;

	private Renderer markerRenderer;

	private Mesh mesh;

	public PathMarker(GameObject prefab)
	{
		this.prefab = prefab;
	}

	public void Show(IReadOnlyList<Vector3> points)
	{
		bool flag = points.Count > 1;
		if (flag && marker == null)
		{
			CreateMarker();
		}
		if (flag)
		{
			BuildRibbon(points);
		}
		if (marker != null)
		{
			marker.SetActive(flag);
		}
	}

	public void Clear()
	{
		if (marker != null)
		{
			Object.Destroy(marker);
		}
		if (mesh != null)
		{
			Object.Destroy(mesh);
		}
		marker = null;
		markerRenderer = null;
		mesh = null;
	}

	private void CreateMarker()
	{
		marker = Object.Instantiate(prefab);
		markerRenderer = marker.GetComponentInChildren<Renderer>();
		mesh = new Mesh();
		marker.GetComponentInChildren<MeshFilter>().sharedMesh = mesh;
	}

	private void BuildRibbon(IReadOnlyList<Vector3> points)
	{
		float num = 0f;
		vertices.Clear();
		uvs.Clear();
		triangles.Clear();
		for (int i = 0; i < points.Count; i++)
		{
			Vector3 vector = points[Mathf.Max(i - 1, 0)];
			Vector3 vector2 = points[Mathf.Min(i + 1, points.Count - 1)];
			Vector3 vector3 = Vector3.Cross(Vector3.up, (vector2 - vector).normalized) * 0.5f;
			Vector3 vector4 = points[i] + Vector3.up * 0.02f;
			if (i > 0)
			{
				num += Vector3.Distance(points[i - 1], points[i]);
			}
			vertices.Add(vector4 - vector3);
			vertices.Add(vector4 + vector3);
			uvs.Add(new Vector2(num, 0f));
			uvs.Add(new Vector2(num, 1f));
			if (i > 0)
			{
				AddQuad(vertices.Count - 4);
			}
		}
		mesh.Clear();
		mesh.SetVertices(vertices);
		mesh.SetUVs(0, uvs);
		mesh.SetTriangles(triangles, 0);
		propertyBlock.SetFloat(MarkerConstants.PATH_LENGTH_ID, num);
		markerRenderer.SetPropertyBlock(propertyBlock);
	}

	private void AddQuad(int firstVertex)
	{
		triangles.Add(firstVertex);
		triangles.Add(firstVertex + 1);
		triangles.Add(firstVertex + 2);
		triangles.Add(firstVertex + 2);
		triangles.Add(firstVertex + 1);
		triangles.Add(firstVertex + 3);
	}
}
