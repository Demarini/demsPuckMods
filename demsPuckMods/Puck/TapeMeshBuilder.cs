using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;

public class TapeMeshBuilder
{
	private const float WallStretch = 100f;

	private const float TextureSize = 0.086f;

	private const int NoVertex = -1;

	private const HideFlags NeverSaved = HideFlags.DontSaveInEditor | HideFlags.DontSaveInBuild;

	private readonly MeshSleeve sleeve;

	private readonly IReadOnlyList<TapeLaidRun> runs;

	private readonly List<Material> materials;

	private readonly List<TapeTrack> covers = new List<TapeTrack>();

	private readonly List<SleevePosition> positions = new List<SleevePosition>();

	private readonly List<float> stepDistances = new List<float>();

	private readonly List<int>[] triangles;

	private readonly List<Vector3> vertices = new List<Vector3>();

	private readonly List<Vector2> textureCoordinates = new List<Vector2>();

	private readonly List<Color32> colors = new List<Color32>();

	private readonly List<Quaternion> smoothingRotations = new List<Quaternion>();

	private TapeCourse course;

	private List<int> courseTriangles;

	public TapeMeshBuilder(MeshSleeve sleeve, IReadOnlyList<TapeLayer> layers, TapeWinding winding)
	{
		this.sleeve = sleeve;
		runs = new TapeWinder(sleeve).Wind(layers, winding);
		materials = layers.Select((TapeLayer layer) => layer.Material).Distinct().ToList();
		triangles = new List<int>[materials.Count];
		for (int num = 0; num < triangles.Length; num++)
		{
			triangles[num] = new List<int>();
		}
	}

	public TapeMesh Build()
	{
		for (int i = 0; i < runs.Count; i++)
		{
			TapeCourse[] courses = runs[i].Courses;
			foreach (TapeCourse laidCourse in courses)
			{
				AddCourse(laidCourse, i);
			}
		}
		Mesh mesh = new Mesh
		{
			name = "Tape",
			hideFlags = (HideFlags.DontSaveInEditor | HideFlags.DontSaveInBuild)
		};
		mesh.indexFormat = ((vertices.Count > 65535) ? IndexFormat.UInt32 : IndexFormat.UInt16);
		mesh.SetVertices(vertices);
		mesh.SetUVs(0, textureCoordinates);
		mesh.SetColors(colors);
		mesh.subMeshCount = triangles.Length;
		for (int k = 0; k < triangles.Length; k++)
		{
			mesh.SetTriangles(triangles[k], k);
		}
		mesh.RecalculateNormals();
		SmoothNormals(mesh);
		mesh.RecalculateTangents();
		return new TapeMesh(mesh, materials.ToArray());
	}

	private void SmoothNormals(Mesh mesh)
	{
		Vector3[] normals = mesh.normals;
		for (int i = 0; i < normals.Length; i++)
		{
			normals[i] = smoothingRotations[i] * normals[i];
		}
		mesh.normals = normals;
	}

	private void AddCourse(TapeCourse laidCourse, int runIndex)
	{
		course = laidCourse;
		courseTriangles = triangles[materials.IndexOf(course.Run.Material)];
		SetCovers(runIndex);
		SetPositions();
		SetStepDistances();
		AddSurface();
		AddWall(0);
		AddWall(course.ColumnCount);
		if (course.Run.HasTail)
		{
			AddTailEnd();
		}
	}

	private void SetCovers(int runIndex)
	{
		covers.Clear();
		for (int i = runIndex + 1; i < runs.Count; i++)
		{
			TapeRun run = runs[i].Run;
			float[] array = new float[course.Turns.Length];
			for (int j = 0; j < array.Length; j++)
			{
				array[j] = run.GetTurn(course.Run.GetAround(course.Turns[j]));
			}
			covers.Add(new TapeTrack(run, 0, array));
		}
	}

	private void SetPositions()
	{
		positions.Clear();
		float[] turns = course.Turns;
		foreach (float turn in turns)
		{
			positions.Add(sleeve.GetPosition(course.Run.GetAround(turn)));
		}
	}

	private void SetStepDistances()
	{
		int column = course.ColumnCount / 2;
		float num = 0f;
		stepDistances.Clear();
		stepDistances.Add(num);
		for (int i = 0; i < course.LastStep; i++)
		{
			float along = course.GetAlong(i, column);
			Vector3 point = sleeve.GetPoint(positions[i], along, course.GetHeight(i, column));
			Vector3 point2 = sleeve.GetPoint(positions[i + 1], along, course.GetHeight(i + 1, column));
			float y = course.Edges[i + 1] - course.Edges[i];
			num += new Vector2(Vector3.Distance(point, point2), y).magnitude;
			stepDistances.Add(num);
		}
	}

	private void AddSurface()
	{
		int[] array = CreateStepVertices();
		int[] array2 = CreateStepVertices();
		for (int i = 0; i < course.LastStep; i++)
		{
			for (int j = 0; j < course.ColumnCount; j++)
			{
				TapeCell cell = course.GetCell(i, j, j + 1);
				if (!(cell.Length < 0.0001f) && !IsCovered(i, in cell))
				{
					AddQuad(GetSurfaceVertex(array, i, j), GetSurfaceVertex(array2, i + 1, j), GetSurfaceVertex(array2, i + 1, j + 1), GetSurfaceVertex(array, i, j + 1));
				}
			}
			int[] array3 = array2;
			array2 = array;
			array = array3;
			Array.Fill(array2, -1);
		}
	}

	private int[] CreateStepVertices()
	{
		int[] array = new int[course.ColumnCount + 1];
		Array.Fill(array, -1);
		return array;
	}

	private int GetSurfaceVertex(int[] stepVertices, int step, int column)
	{
		if (stepVertices[column] == -1)
		{
			stepVertices[column] = AddSurfaceVertex(step, column);
		}
		return stepVertices[column];
	}

	private void AddWall(int column)
	{
		bool flag = column == 0;
		int num = -1;
		for (int i = 0; i < course.LastStep; i++)
		{
			if (IsWallHidden(i, column))
			{
				num = -1;
				continue;
			}
			int num2 = ((num == -1) ? AddWallVertices(i, column) : num);
			int num3 = AddWallVertices(i + 1, column);
			num = num3;
			if (flag)
			{
				AddQuad(num2 - 1, num3 - 1, num3, num2);
			}
			else
			{
				AddQuad(num2, num3, num3 - 1, num2 - 1);
			}
		}
	}

	private int AddWallVertices(int step, int column)
	{
		AddWallVertex(step, column, -0.0003f);
		return AddWallVertex(step, column, course.GetHeight(step, column));
	}

	private void AddTailEnd()
	{
		int lastStep = course.LastStep;
		for (int i = 0; i < course.ColumnCount; i++)
		{
			AddQuad(AddWallVertex(lastStep, i, course.GetHeight(lastStep, i)), AddWallVertex(lastStep, i, -0.0003f), AddWallVertex(lastStep, i + 1, -0.0003f), AddWallVertex(lastStep, i + 1, course.GetHeight(lastStep, i + 1)));
		}
	}

	private bool IsWallHidden(int step, int column)
	{
		bool num = column == 0;
		float num2 = (course.Edges[step] + course.Edges[step + 1]) * 0.5f + course.Run.AxialWidth * course.GetAcross(column);
		if (!(num ? (num2 > course.Run.HighestAlong) : (num2 < course.Run.LowestAlong)))
		{
			return IsCovered(step, course.GetCell(step, column, column));
		}
		return true;
	}

	private bool IsCovered(int step, in TapeCell cell)
	{
		if (course.CoversWithLaterLap(in cell, step))
		{
			return true;
		}
		foreach (TapeTrack cover in covers)
		{
			if (cover.Covers(in cell, step))
			{
				return true;
			}
		}
		return false;
	}

	private int AddSurfaceVertex(int step, int column)
	{
		TapeRun run = course.Run;
		float num = course.GetAlong(step, column) - course.Edges[step];
		return AddVertex(tapePoint: new Vector2(stepDistances[step] + num * run.Sine, num * run.Cosine), step: step, column: column, height: course.GetHeight(step, column));
	}

	private int AddWallVertex(int step, int column, float height)
	{
		float num = course.GetAlong(step, column) - course.Edges[step];
		return AddVertex(step, column, height, new Vector2((stepDistances[step] + num) / 100f, height));
	}

	private int AddVertex(int step, int column, float height, Vector2 tapePoint)
	{
		float along = course.GetAlong(step, column);
		vertices.Add(sleeve.GetPoint(positions[step], along, height));
		textureCoordinates.Add(tapePoint / 0.086f);
		colors.Add(course.Run.GetColor(course.Strip));
		smoothingRotations.Add(sleeve.GetSmoothingRotation(positions[step], along));
		return vertices.Count - 1;
	}

	private void AddQuad(int a, int b, int c, int d)
	{
		if (course.Run.Direction > 0f)
		{
			int num = d;
			d = b;
			b = num;
		}
		courseTriangles.Add(a);
		courseTriangles.Add(b);
		courseTriangles.Add(c);
		courseTriangles.Add(a);
		courseTriangles.Add(c);
		courseTriangles.Add(d);
	}
}
