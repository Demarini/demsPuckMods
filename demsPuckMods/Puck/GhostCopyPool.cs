using System.Collections.Generic;
using UnityEngine;

public class GhostCopyPool
{
	private readonly record struct Copy(GameObject GameObject, Renderer[] Renderers);

	private static readonly int SolidPositionId = Shader.PropertyToID("_SolidPosition");

	private static readonly int ClearPositionId = Shader.PropertyToID("_ClearPosition");

	private readonly Material material;

	private readonly string copyName;

	private readonly List<Copy> copies = new List<Copy>();

	private readonly MaterialPropertyBlock propertyBlock = new MaterialPropertyBlock();

	private GameObject copiedSource;

	public GhostCopyPool(Material material, string copyName)
	{
		this.material = material;
		this.copyName = copyName;
	}

	public void Show(GameObject source, IReadOnlyList<GhostPose> poses, Vector3 solidLocalPosition, Vector3 clearLocalPosition)
	{
		if (source != copiedSource)
		{
			Clear();
		}
		copiedSource = source;
		for (int num = copies.Count - 1; num >= poses.Count; num--)
		{
			RemoveCopy(num);
		}
		while (copies.Count < poses.Count)
		{
			AddCopy(source.transform);
		}
		for (int i = 0; i < poses.Count; i++)
		{
			PlaceCopy(copies[i], poses[i], solidLocalPosition, clearLocalPosition);
		}
	}

	public void Clear()
	{
		for (int num = copies.Count - 1; num >= 0; num--)
		{
			RemoveCopy(num);
		}
		copiedSource = null;
	}

	private void PlaceCopy(Copy copy, GhostPose pose, Vector3 solidLocalPosition, Vector3 clearLocalPosition)
	{
		copy.GameObject.transform.SetPositionAndRotation(pose.Position, pose.Rotation);
		propertyBlock.SetVector(SolidPositionId, pose.Position + pose.Rotation * solidLocalPosition);
		propertyBlock.SetVector(ClearPositionId, pose.Position + pose.Rotation * clearLocalPosition);
		for (int i = 0; i < copy.Renderers.Length; i++)
		{
			copy.Renderers[i].SetPropertyBlock(propertyBlock);
		}
	}

	private void AddCopy(Transform source)
	{
		GameObject gameObject = new GameObject(copyName);
		copies.Add(new Copy(gameObject, MeshCopyUtils.CopyMeshes(source, gameObject.transform, material)));
	}

	private void RemoveCopy(int index)
	{
		if (copies[index].GameObject != null)
		{
			Object.Destroy(copies[index].GameObject);
		}
		copies.RemoveAt(index);
	}
}
