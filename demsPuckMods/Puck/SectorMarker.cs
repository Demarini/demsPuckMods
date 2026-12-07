using System;
using System.Collections.Generic;
using UnityEngine;

public class SectorMarker
{
	private readonly GameObject prefab;

	private readonly List<Vector3> vertices = new List<Vector3>(4);

	private readonly int[] triangles = new int[6] { 0, 1, 2, 2, 1, 3 };

	private readonly MaterialPropertyBlock propertyBlock = new MaterialPropertyBlock();

	private GameObject marker;

	private Renderer markerRenderer;

	private Mesh mesh;

	private float defaultAlpha;

	private float margin;

	private float builtRadius = float.NaN;

	private float builtHalfAngle = float.NaN;

	public SectorMarker(GameObject prefab)
	{
		this.prefab = prefab;
	}

	public void Show(MarkerSector sector)
	{
		if (marker == null)
		{
			CreateMarker();
		}
		Vector3 vector = VectorMath.Flatten(sector.Toward);
		Quaternion rotation = ((vector == Vector3.zero) ? Quaternion.identity : Quaternion.LookRotation(vector, Vector3.up));
		marker.transform.SetPositionAndRotation(sector.Apex + Vector3.up * 0.02f, rotation);
		BuildQuad(sector.Radius, sector.HalfAngle);
		propertyBlock.Clear();
		propertyBlock.SetFloat(MarkerConstants.SECTOR_RADIUS_ID, sector.Radius);
		propertyBlock.SetFloat(MarkerConstants.SECTOR_HALF_ANGLE_ID, sector.HalfAngle * (MathF.PI / 180f));
		if (sector.Color.HasValue)
		{
			MaterialPropertyBlock materialPropertyBlock = propertyBlock;
			int mARKER_COLOR_ID = MarkerConstants.MARKER_COLOR_ID;
			Color value = sector.Color.Value;
			value.a = defaultAlpha;
			materialPropertyBlock.SetColor(mARKER_COLOR_ID, value);
		}
		markerRenderer.SetPropertyBlock(propertyBlock);
	}

	public void Clear()
	{
		if (marker != null)
		{
			UnityEngine.Object.Destroy(marker);
		}
		if (mesh != null)
		{
			UnityEngine.Object.Destroy(mesh);
		}
		marker = null;
		markerRenderer = null;
		mesh = null;
		builtRadius = float.NaN;
		builtHalfAngle = float.NaN;
	}

	private void CreateMarker()
	{
		marker = UnityEngine.Object.Instantiate(prefab);
		markerRenderer = marker.GetComponentInChildren<Renderer>();
		mesh = new Mesh();
		Material sharedMaterial = markerRenderer.sharedMaterial;
		defaultAlpha = sharedMaterial.GetColor(MarkerConstants.MARKER_COLOR_ID).a;
		margin = sharedMaterial.GetFloat(MarkerConstants.SECTOR_SPOT_RADIUS_ID) + sharedMaterial.GetFloat(MarkerConstants.SECTOR_LINE_WIDTH_ID);
		marker.GetComponentInChildren<MeshFilter>().sharedMesh = mesh;
	}

	private void BuildQuad(float radius, float halfAngle)
	{
		if (radius != builtRadius || halfAngle != builtHalfAngle)
		{
			builtRadius = radius;
			builtHalfAngle = halfAngle;
			float num = radius * Mathf.Sin(Mathf.Clamp(halfAngle, 0f, 90f) * (MathF.PI / 180f)) + margin;
			float z = 0f - margin;
			float z2 = radius + margin;
			vertices.Clear();
			vertices.Add(new Vector3(0f - num, 0f, z));
			vertices.Add(new Vector3(0f - num, 0f, z2));
			vertices.Add(new Vector3(num, 0f, z));
			vertices.Add(new Vector3(num, 0f, z2));
			mesh.Clear();
			mesh.SetVertices(vertices);
			mesh.SetTriangles(triangles, 0);
			mesh.RecalculateBounds();
		}
	}
}
