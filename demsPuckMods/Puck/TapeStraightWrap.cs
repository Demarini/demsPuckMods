using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class TapeStraightWrap : TapeRun
{
	private readonly float edge;

	private readonly float firstTurn;

	private readonly Color32 color;

	public override int StripCount => 1;

	public override bool CanDrape => true;

	public override bool HasTail => true;

	public override float MaxTurnStep => 1f;

	protected override float LapDistance => 0f;

	public TapeStraightWrap(TapeLayer layer, TapeWinding winding, int wrap, float objectLength, float edge, IEnumerable<float> breaks)
		: base(layer, winding, layer.Width, Mathf.Max(0f, edge), Mathf.Min(objectLength, edge + layer.Width), GetColumns(layer, edge, breaks))
	{
		this.edge = edge;
		color = layer.Colors[wrap % layer.Colors.Count];
		firstTurn = GetTurn(winding.Seam);
	}

	public override Color32 GetColor(int strip)
	{
		return color;
	}

	public override float GetLift(float turn, float across)
	{
		return thickness * ((float)hiddenTurnCount + 1f + turn - firstTurn);
	}

	public override float GetEdge(int strip, float turn)
	{
		return edge;
	}

	public override void AddEndTurns(int strip, List<float> turns)
	{
		turns.Add(firstTurn);
		turns.Add(firstTurn + 1f);
	}

	public override void GetLaps(float startTurn, float endTurn, float shortestReach, float longestReach, out int firstLap, out int lastLap)
	{
		firstLap = Mathf.CeilToInt(firstTurn - Mathf.Min(startTurn, endTurn));
		lastLap = Mathf.FloorToInt(firstTurn + 1f - Mathf.Max(startTurn, endTurn));
		if (!(shortestReach <= 0f) || !(longestReach >= 0f))
		{
			lastLap = firstLap - 1;
		}
	}

	private static float[] GetColumns(TapeLayer layer, float edge, IEnumerable<float> breaks)
	{
		float num = 0.0001f / layer.Width;
		List<float> list = new List<float> { 0f };
		foreach (float item in from along in breaks
			select (along - edge) / layer.Width into across
			orderby across
			select across)
		{
			if (item > list[list.Count - 1] + num && item < 1f - num)
			{
				list.Add(item);
			}
		}
		list.Add(1f);
		return list.ToArray();
	}
}
