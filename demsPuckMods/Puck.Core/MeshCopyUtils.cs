using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public static class MeshCopyUtils
{
	public static Renderer[] CopyMeshes(Transform source, Transform copy, Material material = null)
	{
		MeshFilter[] componentsInChildren = source.GetComponentsInChildren<MeshFilter>();
		List<Renderer> list = new List<Renderer>(componentsInChildren.Length);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			Material[] materials = GetMaterials(componentsInChildren[i], material);
			if (materials != null)
			{
				list.Add(CopyMesh(source, copy, componentsInChildren[i], materials));
			}
		}
		return list.ToArray();
	}

	private static Material[] GetMaterials(MeshFilter mesh, Material material)
	{
		if (mesh.sharedMesh == null)
		{
			return null;
		}
		if (material != null)
		{
			Material[] array = new Material[mesh.sharedMesh.subMeshCount];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = material;
			}
			return array;
		}
		if (!mesh.TryGetComponent<MeshRenderer>(out var component) || !component.enabled)
		{
			return null;
		}
		return component.sharedMaterials;
	}

	private static Vector3 GetInverse(Vector3 scale)
	{
		return new Vector3(1f / scale.x, 1f / scale.y, 1f / scale.z);
	}

	private static Renderer CopyMesh(Transform source, Transform copy, MeshFilter mesh, Material[] materials)
	{
		GameObject obj = new GameObject(mesh.name)
		{
			layer = copy.gameObject.layer
		};
		Transform transform = obj.transform;
		transform.SetParent(copy, worldPositionStays: false);
		transform.SetLocalPositionAndRotation(source.InverseTransformPoint(mesh.transform.position), Quaternion.Inverse(source.rotation) * mesh.transform.rotation);
		transform.localScale = Vector3.Scale(mesh.transform.lossyScale, GetInverse(source.lossyScale));
		obj.AddComponent<MeshFilter>().sharedMesh = mesh.sharedMesh;
		MeshRenderer meshRenderer = obj.AddComponent<MeshRenderer>();
		meshRenderer.sharedMaterials = materials;
		meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
		meshRenderer.receiveShadows = false;
		return meshRenderer;
	}
}
