using UnityEngine;

public static class RendererUtils
{
	public static void SwapMaterial(MeshRenderer meshRenderer, Material material)
	{
		Material[] materials = meshRenderer.materials;
		Object.Destroy(materials[0]);
		materials[0] = new Material(material);
		meshRenderer.materials = materials;
	}

	public static Bounds GetBounds(Renderer[] renderers, Vector3 fallbackCenter)
	{
		if (renderers.Length == 0)
		{
			return new Bounds(fallbackCenter, Vector3.one);
		}
		Bounds bounds = renderers[0].bounds;
		for (int i = 1; i < renderers.Length; i++)
		{
			bounds.Encapsulate(renderers[i].bounds);
		}
		return bounds;
	}

	public static Bounds GetLocalBounds(Transform root, MeshFilter[] meshFilters)
	{
		Bounds result = default(Bounds);
		bool flag = true;
		for (int i = 0; i < meshFilters.Length; i++)
		{
			Mesh sharedMesh = meshFilters[i].sharedMesh;
			if (!sharedMesh)
			{
				continue;
			}
			Matrix4x4 matrix4x = root.worldToLocalMatrix * meshFilters[i].transform.localToWorldMatrix;
			Vector3[] corners = BoundsUtils.GetCorners(sharedMesh.bounds);
			foreach (Vector3 point in corners)
			{
				Vector3 vector = matrix4x.MultiplyPoint3x4(point);
				if (flag)
				{
					result = new Bounds(vector, Vector3.zero);
				}
				else
				{
					result.Encapsulate(vector);
				}
				flag = false;
			}
		}
		return result;
	}
}
