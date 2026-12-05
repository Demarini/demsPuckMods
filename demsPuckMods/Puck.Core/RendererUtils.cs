using UnityEngine;

public static class RendererUtils
{
	public static void SwapMaterial(MeshRenderer meshRenderer, Material material, int index = 0)
	{
		Material[] materials = meshRenderer.materials;
		if (index < materials.Length)
		{
			Object.Destroy(materials[index]);
			materials[index] = new Material(material);
			meshRenderer.materials = materials;
		}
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
			Vector3 min = sharedMesh.bounds.min;
			Vector3 max = sharedMesh.bounds.max;
			for (int j = 0; j < 8; j++)
			{
				Vector3 vector = matrix4x.MultiplyPoint3x4(new Vector3(((j & 1) == 0) ? min.x : max.x, ((j & 2) == 0) ? min.y : max.y, ((j & 4) == 0) ? min.z : max.z));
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
