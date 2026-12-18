using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class TapeSpiral : TapeRun
{
	private readonly TapeRise rise;

	private readonly IReadOnlyList<Color32> colors;

	private readonly float origin;

	private readonly float tilt;

	public override int StripCount { get; }

	public override bool CanDrape { get; }

	public override bool HasTail => false;

	public override float MaxTurnStep { get; }

	protected override float LapDistance { get; }

	public TapeSpiral(TapeLayer layer, TapeWinding winding, MeshSleeve sleeve, float lowestAlong, float highestAlong, float stepAlong)
		: base(layer, winding, layer.Width + 0.0003f, lowestAlong, highestAlong, GetColumns(layer, stepAlong))
	{
		colors = layer.Colors;
		float num = Mathf.Tan(layer.Slant);
		LapDistance = layer.Spacing * layer.Width / base.Cosine;
		StripCount = GetSequenceCount(sleeve, num, LapDistance * (float)colors.Count) * colors.Count;
		CanDrape = layer.Spacing >= 1f;
		tilt = (CanDrape ? 0f : (base.AxialWidth / LapDistance));
		rise = new TapeRise(sleeve, base.Direction, num, (float)StripCount * LapDistance);
		MaxTurnStep = stepAlong / rise.PerTurn;
		origin = 0f - rise.GetRise(GetTurn(sleeve.FaceCenterAround));
	}

	public override Color32 GetColor(int strip)
	{
		return colors[strip % colors.Count];
	}

	public override float GetLift(float turn, float across)
	{
		return thickness * ((float)hiddenTurnCount * (1f + tilt) + 1f + tilt * (1f - across));
	}

	public override float GetEdge(int strip, float turn)
	{
		return GetStripOrigin(strip) + rise.GetRise(turn);
	}

	public override void AddEndTurns(int strip, List<float> turns)
	{
		float[] columns = base.Columns;
		foreach (float num in columns)
		{
			float num2 = GetStripOrigin(strip) + base.AxialWidth * num;
			turns.Add(rise.GetTurn(base.LowestAlong - num2));
			turns.Add(rise.GetTurn(base.HighestAlong - num2));
		}
	}

	public override void GetLaps(float startTurn, float endTurn, float shortestReach, float longestReach, out int firstLap, out int lastLap)
	{
		firstLap = Mathf.CeilToInt(shortestReach / LapDistance);
		lastLap = Mathf.FloorToInt(longestReach / LapDistance);
	}

	private float GetStripOrigin(int strip)
	{
		return (float)strip * LapDistance + origin;
	}

	private static float[] GetColumns(TapeLayer layer, float stepAlong)
	{
		int count = Mathf.CeilToInt(layer.Width / Mathf.Cos(layer.Slant) / stepAlong);
		return (from column in Enumerable.Range(0, count + 1)
			select (float)column / (float)count).ToArray();
	}

	private static int GetSequenceCount(MeshSleeve sleeve, float slope, float sequenceLength)
	{
		float num = sleeve.Perimeter * slope;
		return Mathf.Max(1, Mathf.RoundToInt(num / sequenceLength), Mathf.CeilToInt(num * sleeve.FaceShare / sequenceLength));
	}
}
