using UnityEngine;

public class MeshOutlineSection
{
	public readonly float Distance;

	public readonly Vector3[] Corners;

	public readonly Vector3[] SideNormals;

	public MeshOutlineSection(float distance, Vector3[] corners, Vector3[] sideNormals)
	{
		Distance = distance;
		Corners = corners;
		SideNormals = sideNormals;
	}
}
