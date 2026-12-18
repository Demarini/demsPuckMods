using System.Collections.Generic;
using UnityEngine;

public abstract class TapeRun
{
	protected readonly float thickness;

	protected readonly int hiddenTurnCount;

	public float LowestAlong { get; }

	public float HighestAlong { get; }

	public Material Material { get; }

	public float Direction { get; }

	public float AxialWidth { get; }

	public float Height { get; }

	public float[] Columns { get; }

	public float Cosine { get; }

	public float Sine { get; }

	public abstract int StripCount { get; }

	public abstract bool CanDrape { get; }

	public abstract bool HasTail { get; }

	public abstract float MaxTurnStep { get; }

	protected abstract float LapDistance { get; }

	protected TapeRun(TapeLayer layer, TapeWinding winding, float width, float lowestAlong, float highestAlong, float[] columns)
	{
		thickness = layer.Thickness;
		hiddenTurnCount = layer.TurnCount - 1;
		LowestAlong = lowestAlong;
		HighestAlong = highestAlong;
		Material = layer.Material;
		Direction = Mathf.Sign(layer.Angle) * (winding.IsMirrored ? (-1f) : 1f);
		Cosine = Mathf.Cos(layer.Slant);
		Sine = Mathf.Sqrt(1f - Cosine * Cosine);
		AxialWidth = width / Cosine;
		Height = layer.Thickness * (float)layer.TurnCount;
		Columns = columns;
	}

	public abstract Color32 GetColor(int strip);

	public abstract float GetLift(float turn, float across);

	public abstract float GetEdge(int strip, float turn);

	public abstract void AddEndTurns(int strip, List<float> turns);

	public abstract void GetLaps(float startTurn, float endTurn, float shortestReach, float longestReach, out int firstLap, out int lastLap);

	public float GetAround(float turn)
	{
		return turn * Direction;
	}

	public float GetTurn(float around)
	{
		return around * Direction;
	}

	public float GetAlong(float edge, float across)
	{
		return Mathf.Clamp(edge + AxialWidth * across, LowestAlong, HighestAlong);
	}

	public float GetAcross(float edge, int lap, float along)
	{
		return (along - edge - (float)lap * LapDistance) / AxialWidth;
	}

	public bool IsWithin(float along)
	{
		if (along >= LowestAlong)
		{
			return along <= HighestAlong;
		}
		return false;
	}

	public bool TryGetLapsAt(float turn, float edge, float along, out int firstLap, out int lastLap)
	{
		GetLaps(turn, turn, along - AxialWidth - edge, along - edge, out firstLap, out lastLap);
		if (IsWithin(along))
		{
			return firstLap <= lastLap;
		}
		return false;
	}
}
