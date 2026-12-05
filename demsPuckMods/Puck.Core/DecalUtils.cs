using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public static class DecalUtils
{
	private readonly struct DecalVertex(Vector3 position, Vector3 normal, Vector2 lightmapUv, Vector2 coordinate)
	{
		public readonly Vector3 Position = position;

		public readonly Vector3 Normal = normal;

		public readonly Vector2 LightmapUv = lightmapUv;

		public readonly Vector2 Coordinate = coordinate;

		public static DecalVertex Lerp(DecalVertex from, DecalVertex to, float fraction)
		{
			return new DecalVertex(Vector3.Lerp(from.Position, to.Position, fraction), Vector3.Lerp(from.Normal, to.Normal, fraction), Vector2.Lerp(from.LightmapUv, to.LightmapUv, fraction), Vector2.Lerp(from.Coordinate, to.Coordinate, fraction));
		}
	}

	private const int DecalUvChannel = 0;

	private const int LightmapUvChannel = 1;

	private const int AlongAxis = 0;

	private const int AcrossAxis = 1;

	private const int StripAnisoLevel = 16;

	public static Mesh CreateDecalMesh(Mesh source, DecalProjectionResult result, Matrix4x4 sourceToDecal)
	{
		Vector3[] sourcePositions = source.vertices;
		Vector3[] sourceNormals = source.normals;
		List<Vector2> sourceLightmapUvs = new List<Vector2>();
		source.GetUVs(1, sourceLightmapUvs);
		if (sourceLightmapUvs.Count == 0)
		{
			source.GetUVs(0, sourceLightmapUvs);
		}
		bool hasLightmapUvs = sourceLightmapUvs.Count > 0;
		bool flag = result.Layout == DecalLayout.Wrap;
		float wrapLength = result.Size.x;
		List<Vector3> list = new List<Vector3>();
		List<Vector3> list2 = new List<Vector3>();
		List<Vector2> list3 = new List<Vector2>();
		List<Vector2> list4 = new List<Vector2>();
		List<int> list5 = new List<int>();
		List<int> list6 = new List<int>();
		List<DecalVertex> list7 = new List<DecalVertex>();
		List<DecalVertex> clippedPolygon = new List<DecalVertex>();
		for (int i = 0; i < source.subMeshCount; i++)
		{
			if (source.GetTopology(i) != MeshTopology.Triangles)
			{
				continue;
			}
			source.GetTriangles(list6, i);
			for (int j = 0; j < list6.Count; j += 3)
			{
				int num = list6[j];
				int num2 = list6[j + 1];
				int num3 = list6[j + 2];
				if (!result.IsFacing[num] || !result.IsFacing[num2] || !result.IsFacing[num3])
				{
					continue;
				}
				float x = result.Coordinates[num].x;
				float x2 = result.Coordinates[num2].x;
				float x3 = result.Coordinates[num3].x;
				float num4 = Mathf.Max(x, x2, x3) - Mathf.Min(x, x2, x3);
				bool continuesPastWrap = flag && num4 > wrapLength * 0.5f;
				list7.Clear();
				list7.Add(CreateVertex(num, continuesPastWrap));
				list7.Add(CreateVertex(num2, continuesPastWrap));
				list7.Add(CreateVertex(num3, continuesPastWrap));
				ClipToHalfPlane(list7, clippedPolygon, 1, 0f, keepsAbove: true);
				ClipToHalfPlane(list7, clippedPolygon, 1, result.Size.y, keepsAbove: false);
				if (!flag)
				{
					ClipToHalfPlane(list7, clippedPolygon, 0, 0f, keepsAbove: true);
					ClipToHalfPlane(list7, clippedPolygon, 0, result.Size.x, keepsAbove: false);
				}
				if (list7.Count < 3)
				{
					continue;
				}
				int count = list.Count;
				foreach (DecalVertex item in list7)
				{
					list.Add(item.Position);
					list2.Add(item.Normal.normalized);
					list3.Add(item.Coordinate);
					list4.Add(item.LightmapUv);
				}
				for (int k = 1; k < list7.Count - 1; k++)
				{
					list5.Add(count);
					list5.Add(count + k);
					list5.Add(count + k + 1);
				}
			}
		}
		Mesh mesh = new Mesh
		{
			name = source.name + " Decal",
			hideFlags = HideFlags.HideAndDontSave,
			indexFormat = ((list.Count > 65535) ? IndexFormat.UInt32 : IndexFormat.UInt16)
		};
		mesh.SetVertices(list);
		mesh.SetNormals(list2);
		mesh.SetUVs(0, list3);
		if (hasLightmapUvs)
		{
			mesh.SetUVs(1, list4);
		}
		mesh.SetTriangles(list5, 0);
		return mesh;
		DecalVertex CreateVertex(int sourceIndex, bool flag2)
		{
			Vector2 coordinate = result.Coordinates[sourceIndex];
			if (flag2 && coordinate.x < wrapLength * 0.5f)
			{
				coordinate.x += wrapLength;
			}
			return new DecalVertex(sourceToDecal.MultiplyPoint3x4(sourcePositions[sourceIndex]), sourceToDecal.MultiplyVector(sourceNormals[sourceIndex]), hasLightmapUvs ? sourceLightmapUvs[sourceIndex] : Vector2.zero, coordinate);
		}
	}

	private static void ClipToHalfPlane(List<DecalVertex> polygon, List<DecalVertex> clippedPolygon, int axis, float limit, bool keepsAbove)
	{
		float num = (keepsAbove ? 1f : (-1f));
		clippedPolygon.Clear();
		for (int i = 0; i < polygon.Count; i++)
		{
			DecalVertex decalVertex = polygon[i];
			DecalVertex to = polygon[(i + 1) % polygon.Count];
			float num2 = num * (decalVertex.Coordinate[axis] - limit);
			float num3 = num * (to.Coordinate[axis] - limit);
			if (num2 >= 0f)
			{
				clippedPolygon.Add(decalVertex);
			}
			if ((num2 > 0f && num3 < 0f) || (num2 < 0f && num3 > 0f))
			{
				clippedPolygon.Add(DecalVertex.Lerp(decalVertex, to, num2 / (num2 - num3)));
			}
		}
		polygon.Clear();
		polygon.AddRange(clippedPolygon);
	}

	public static RenderTexture BuildStrip(IReadOnlyList<Texture> textures, int maxHeight, float gap, bool wraps)
	{
		int num = (wraps ? textures.Count : (textures.Count - 1));
		float[] array = new float[textures.Count];
		float num2 = gap * (float)num;
		int num3 = 1;
		for (int i = 0; i < textures.Count; i++)
		{
			array[i] = (float)textures[i].width / (float)textures[i].height;
			num2 += array[i];
			num3 = Mathf.Max(num3, textures[i].height);
		}
		int num4 = Mathf.Max(1, Mathf.Min(maxHeight, num3, Mathf.FloorToInt((float)SystemInfo.maxTextureSize / num2)));
		int num5 = Mathf.FloorToInt((float)num4 * gap);
		int[] array2 = new int[textures.Count];
		int num6 = num5 * num;
		for (int j = 0; j < textures.Count; j++)
		{
			array2[j] = Mathf.Max(1, Mathf.FloorToInt((float)num4 * array[j]));
			num6 += array2[j];
		}
		RenderTextureDescriptor desc = new RenderTextureDescriptor(num6, num4, RenderTextureFormat.ARGB32, 0);
		desc.sRGB = true;
		desc.useMipMap = true;
		desc.autoGenerateMips = false;
		RenderTexture renderTexture = new RenderTexture(desc)
		{
			name = "Decal Strip",
			hideFlags = HideFlags.HideAndDontSave,
			wrapModeU = ((!wraps) ? TextureWrapMode.Clamp : TextureWrapMode.Repeat),
			wrapModeV = TextureWrapMode.Clamp,
			filterMode = FilterMode.Trilinear,
			anisoLevel = 16
		};
		renderTexture.Create();
		RenderTexture active = RenderTexture.active;
		RenderTexture.active = renderTexture;
		GL.Clear(clearDepth: false, clearColor: true, Color.clear);
		int num7 = 0;
		for (int k = 0; k < textures.Count; k++)
		{
			desc = new RenderTextureDescriptor(array2[k], num4, RenderTextureFormat.ARGB32, 0);
			desc.sRGB = true;
			RenderTexture temporary = RenderTexture.GetTemporary(desc);
			Graphics.Blit(textures[k], temporary);
			Graphics.CopyTexture(temporary, 0, 0, 0, 0, array2[k], num4, renderTexture, 0, 0, num7, 0);
			RenderTexture.ReleaseTemporary(temporary);
			num7 += array2[k] + num5;
		}
		RenderTexture.active = active;
		renderTexture.GenerateMips();
		return renderTexture;
	}

	public static Vector4 CalculateScaleOffset(DecalProjectionResult result, float imageAspect)
	{
		Vector2 size = result.Size;
		if (result.Layout == DecalLayout.Stretch)
		{
			return new Vector4(1f / size.x, 1f / size.y, 0f, 0f);
		}
		if (result.Layout == DecalLayout.Wrap)
		{
			return new Vector4((float)Mathf.Max(1, Mathf.RoundToInt(size.x / (size.y * imageAspect))) / size.x, 1f / size.y, 0f, 0f);
		}
		float num = Mathf.Min(size.x, size.y * imageAspect);
		float num2 = num / imageAspect;
		return new Vector4(1f / num, 1f / num2, (num - size.x) * 0.5f / num, (num2 - size.y) * 0.5f / num2);
	}
}
