using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class TapeWinder
{
	private readonly MeshSleeve sleeve;

	private readonly TapeStack stack = new TapeStack();

	public TapeWinder(MeshSleeve sleeve)
	{
		this.sleeve = sleeve;
	}

	public IReadOnlyList<TapeLaidRun> Wind(IReadOnlyList<TapeLayer> layers, TapeWinding winding)
	{
		for (int i = 0; i < layers.Count; i++)
		{
			TapeLayer tapeLayer = layers[i];
			if (tapeLayer.IsStraightWrap)
			{
				LayStraightWraps(tapeLayer, winding);
			}
			else
			{
				Lay(CreateSpiral(tapeLayer, winding, layers.Skip(i + 1)));
			}
		}
		return stack.Runs;
	}

	private void LayStraightWraps(TapeLayer layer, TapeWinding winding)
	{
		for (int num = layer.WrapCount - 1; num >= 0; num--)
		{
			float wrapEdge = layer.GetWrapEdge(num, sleeve.Length);
			if (wrapEdge < sleeve.Length && wrapEdge + layer.Width > 0f)
			{
				Lay(new TapeStraightWrap(layer, winding, num, sleeve.Length, wrapEdge, sleeve.Distances.Concat(stack.Bounds)));
			}
		}
	}

	private TapeSpiral CreateSpiral(TapeLayer layer, TapeWinding winding, IEnumerable<TapeLayer> covers)
	{
		float num = Mathf.Max(0f, layer.GetBandStart(sleeve.Length));
		float num2 = Mathf.Min(sleeve.Length, layer.GetBandEnd(sleeve.Length));
		float num3 = num;
		float num4 = num2;
		foreach (TapeLayer item in covers.Where((TapeLayer cover) => !cover.HasGaps))
		{
			float bandStart = item.GetBandStart(sleeve.Length);
			float bandEnd = item.GetBandEnd(sleeve.Length);
			if (bandStart <= num3 + 0.0001f)
			{
				num3 = Mathf.Max(num3, bandEnd);
			}
			if (bandEnd >= num4 - 0.0001f)
			{
				num4 = Mathf.Min(num4, bandStart);
			}
		}
		float stepAlong = sleeve.GetStepAlong(layer.Width * 0.5f, num3, num4);
		return new TapeSpiral(layer, winding, sleeve, num, num2, stepAlong);
	}

	private void Lay(TapeRun run)
	{
		bool flag = run.CanDrape && !stack.IsEmpty;
		TapeCourse[] array = new TapeCourse[run.StripCount];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = new TapeCourse(run, i, GetTurns(run, i, flag));
		}
		if (flag)
		{
			new TapeDrape(stack, sleeve).SetHeights(array);
		}
		else
		{
			new TapeRidge(stack, sleeve, run).SetHeights(array);
		}
		stack.Lay(run, array);
	}

	private float[] GetTurns(TapeRun run, int strip, bool isDraped)
	{
		List<float> list = new List<float>();
		run.AddEndTurns(strip, list);
		list.Sort();
		float num = list[0];
		float num2 = list[list.Count - 1];
		float[] array = sleeve.GetBends(run.Height).ToArray();
		for (int i = Mathf.FloorToInt(num) - 1; i <= Mathf.CeilToInt(num2); i++)
		{
			float[] array2 = array;
			foreach (float num3 in array2)
			{
				float num4 = (float)i + ((run.Direction > 0f) ? num3 : (1f - num3));
				if (num4 >= num && num4 <= num2)
				{
					list.Add(num4);
				}
			}
		}
		list.Sort();
		float num5 = run.MaxTurnStep;
		if (isDraped)
		{
			num5 = Mathf.Min(num5, run.AxialWidth * 0.5f / sleeve.Perimeter);
		}
		return Subdivide(list, num5);
	}

	private float[] Subdivide(List<float> turns, float maxStep)
	{
		float num = 0.0001f / sleeve.Perimeter;
		List<float> list = new List<float> { turns[0] };
		foreach (float turn in turns)
		{
			float num2 = list[list.Count - 1];
			if (!(turn - num2 < num))
			{
				int num3 = Mathf.CeilToInt((turn - num2) / maxStep);
				for (int i = 1; i <= num3; i++)
				{
					list.Add(Mathf.Lerp(num2, turn, (float)i / (float)num3));
				}
			}
		}
		return list.ToArray();
	}
}
