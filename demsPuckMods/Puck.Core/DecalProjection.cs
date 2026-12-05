using System;
using UnityEngine;

[Serializable]
public abstract class DecalProjection
{
	public abstract DecalProjectionResult Project(Mesh mesh);
}
