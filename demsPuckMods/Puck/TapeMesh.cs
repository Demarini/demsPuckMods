using UnityEngine;

public class TapeMesh
{
	public readonly Mesh Mesh;

	public readonly Material[] Materials;

	public TapeMesh(Mesh mesh, Material[] materials)
	{
		Mesh = mesh;
		Materials = materials;
	}
}
