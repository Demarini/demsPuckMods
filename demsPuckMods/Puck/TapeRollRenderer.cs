using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class TapeRollRenderer : MonoBehaviour
{
	private const float TurnDegreesPerRoll = 110f;

	private const float LeanReach = 0.75f;

	private const float MaxLeanDegrees = 72f;

	[NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("TapeRollRenderer");

	private static readonly Quaternion OnEdge = Quaternion.LookRotation(Vector3.back);

	private static readonly Quaternion LyingFlat = Quaternion.LookRotation(Vector3.up, Vector3.back);

	[SerializeField]
	[Tooltip("One roll standing on its edge, with the tape as its first submesh and the core as its second")]
	private Mesh rollMesh;

	[SerializeField]
	private Material coreMaterial;

	private Mesh stackMesh;

	private void OnDestroy()
	{
		ObjectUtils.DestroyOwned(stackMesh);
	}

	public void SetPatterns(params TapePattern[] patterns)
	{
		Stack(GetRolls(patterns));
	}

	private void Stack(List<(Material Material, Color32 Color)> rolls)
	{
		ObjectUtils.DestroyOwned(stackMesh);
		if (!rollMesh || !coreMaterial)
		{
			Logger.Error("Failed to stack tape rolls on " + base.name + ": the roll mesh or core material is missing");
			return;
		}
		List<Pose> poses = GetPoses(rolls.Count);
		List<Mesh> list = rolls.Select(((Material Material, Color32 Color) roll) => CreateColoredMesh(roll.Color)).ToList();
		List<CombineInstance> list2 = new List<CombineInstance>();
		for (int num = 0; num < rolls.Count; num++)
		{
			Quaternion quaternion = Quaternion.Euler(0f, 0f, (float)num * 110f);
			Matrix4x4 matrix4x = Matrix4x4.TRS(poses[num].position, poses[num].rotation * quaternion, Vector3.one);
			for (int num2 = 0; num2 < rollMesh.subMeshCount; num2++)
			{
				list2.Add(new CombineInstance
				{
					mesh = list[num],
					subMeshIndex = num2,
					transform = matrix4x
				});
			}
		}
		stackMesh = new Mesh
		{
			name = "Tape Rolls",
			hideFlags = HideFlags.DontSave
		};
		stackMesh.CombineMeshes(list2.ToArray(), mergeSubMeshes: false);
		stackMesh.RecalculateTangents();
		list.ForEach(ObjectUtils.DestroyOwned);
		GetComponent<MeshFilter>().sharedMesh = stackMesh;
		GetComponent<MeshRenderer>().sharedMaterials = rolls.SelectMany(((Material Material, Color32 Color) roll) => new Material[2] { roll.Material, coreMaterial }).ToArray();
	}

	private static List<(Material Material, Color32 Color)> GetRolls(TapePattern[] patterns)
	{
		return patterns.SelectMany((TapePattern pattern) => pattern.Layers).SelectMany((TapeLayer layer) => layer.Colors.Select((Color32 color) => (Material: layer.Material, color: color))).Distinct()
			.ToList();
	}

	private Mesh CreateColoredMesh(Color32 color)
	{
		Mesh mesh = UnityEngine.Object.Instantiate(rollMesh);
		mesh.colors32 = Enumerable.Repeat(color, rollMesh.vertexCount).ToArray();
		return mesh;
	}

	private List<Pose> GetPoses(int count)
	{
		float x = rollMesh.bounds.extents.x;
		float z = rollMesh.bounds.size.z;
		if (count == 1)
		{
			return new List<Pose>
			{
				new Pose(Vector3.up * x, OnEdge)
			};
		}
		List<Pose> list = new List<Pose>();
		for (int i = 0; i < count - 1; i++)
		{
			list.Add(new Pose(Vector3.up * (((float)i + 0.5f) * z), LyingFlat));
		}
		list.Add(GetLeaningPose(x, z, (float)(count - 1) * z));
		return list;
	}

	private static Pose GetLeaningPose(float radius, float width, float stackHeight)
	{
		float num = 2f * radius;
		float num2 = Mathf.Min(stackHeight / (0.75f * num), Mathf.Sin(MathF.PI * 2f / 5f));
		float num3 = Mathf.Sqrt(1f - num2 * num2);
		float num4 = Mathf.Min(stackHeight / num2, num);
		Vector3 vector = Vector3.forward * (radius + num4 * num3);
		Vector3 vector2 = new Vector3(0f, num2, 0f - num3);
		Vector3 vector3 = new Vector3(0f, num3, num2);
		return new Pose(vector + vector2 * radius + vector3 * (width / 2f), Quaternion.LookRotation(vector3, vector2));
	}
}
