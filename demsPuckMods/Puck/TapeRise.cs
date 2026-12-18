using UnityEngine;

public class TapeRise
{
	private readonly float[] turns;

	private readonly float[] rises;

	public float PerTurn { get; }

	public TapeRise(MeshSleeve sleeve, float direction, float faceSlope, float perTurn)
	{
		float num = 1f - sleeve.FaceShare;
		float num2 = (perTurn / sleeve.Perimeter - sleeve.FaceShare * faceSlope) / num;
		turns = new float[sleeve.CornerCount + 1];
		rises = new float[sleeve.CornerCount + 1];
		for (int i = 0; i < sleeve.CornerCount; i++)
		{
			int side = ((direction > 0f) ? i : (sleeve.CornerCount - 1 - i));
			float sideShare = sleeve.GetSideShare(side);
			turns[i + 1] = turns[i] + sideShare;
			rises[i + 1] = rises[i] + sideShare * sleeve.Perimeter * (sleeve.IsFace(side) ? faceSlope : num2);
		}
		PerTurn = perTurn;
	}

	public float GetRise(float turn)
	{
		float num = Mathf.Floor(turn);
		return num * PerTurn + Convert(turns, rises, turn - num);
	}

	public float GetTurn(float rise)
	{
		float num = Mathf.Floor(rise / PerTurn);
		return num + Convert(rises, turns, rise - num * PerTurn);
	}

	private static float Convert(float[] from, float[] to, float value)
	{
		int i;
		for (i = 1; i < from.Length - 1 && from[i] < value; i++)
		{
		}
		return Mathf.Lerp(to[i - 1], to[i], Mathf.InverseLerp(from[i - 1], from[i], value));
	}
}
