using System;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

[Serializable]
public class TapeLayer
{
	[Tooltip("Winds the layer along the whole object. Without it, the layer is a band at one position")]
	public bool CoversWholeObject = true;

	[Range(0f, 1f)]
	[Tooltip("Where the band lies, from 0 at the start of the object's spline to 1 at its end")]
	public float Position;

	[Range(1f, 12f)]
	[Tooltip("Wraps laid side by side, which sets how much of the object's length the band covers")]
	public int WrapCount = 1;

	[Range(1f, 20f)]
	[Tooltip("How many times the layer is wound over itself, which builds it up like a knob")]
	public int TurnCount = 1;

	[Tooltip("The type of tape, such as cloth or electrical")]
	public Material Material;

	[RequiredListLength(MinLength = 1)]
	[Tooltip("Colours that take turns lap by lap, as if one roll of each was wound side by side")]
	public List<Color32> Colors = new List<Color32>
	{
		new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue)
	};

	[Range(0.01f, 0.2f)]
	[Tooltip("Width of the tape in metres")]
	public float Width = 0.086f;

	[Range(0.001f, 0.01f)]
	[Tooltip("Thickness of the tape in metres")]
	public float Thickness = 0.001f;

	[Range(0.3f, 6f)]
	[Tooltip("Distance from each lap to the next in tape widths, whatever their colours. Below 1 the laps overlap, at 1 they lie side by side, above 1 they leave a gap that shows what is underneath")]
	public float Spacing = 0.65f;

	[Range(-75f, 75f)]
	[Tooltip("Slant of the tape on the broad sides of the object in degrees, where 0 is straight across. The tape moves on to its next lap over the narrow edges, so it slants more there")]
	public float Angle;

	public bool IsDrawable
	{
		get
		{
			if (Material != null)
			{
				return Colors.Count > 0;
			}
			return false;
		}
	}

	public bool IsStraightWrap
	{
		get
		{
			if (!CoversWholeObject)
			{
				return Angle == 0f;
			}
			return false;
		}
	}

	public bool HasGaps => Spacing > 1f;

	public float Slant => Mathf.Abs(Angle) * (MathF.PI / 180f);

	private float BandLength => Width * (1f + (float)(WrapCount - 1) * Spacing);

	public float GetBandStart(float objectLength)
	{
		if (!CoversWholeObject)
		{
			return Position * (objectLength - BandLength);
		}
		return 0f;
	}

	public float GetBandEnd(float objectLength)
	{
		if (!CoversWholeObject)
		{
			return GetBandStart(objectLength) + BandLength;
		}
		return objectLength;
	}

	public float GetWrapEdge(int wrap, float objectLength)
	{
		float num = (float)wrap * Spacing * Width;
		if (!(Position < 0.5f))
		{
			return GetBandEnd(objectLength) - Width - num;
		}
		return GetBandStart(objectLength) + num;
	}
}
