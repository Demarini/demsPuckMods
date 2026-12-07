using System;
using UnityEngine;

[Serializable]
public class DialNotches
{
	[SerializeField]
	private string name;

	[SerializeField]
	private float[] values;

	[SerializeField]
	private bool hasOff;

	[SerializeField]
	private bool hasRandom;

	public int Count => values.Length + (hasRandom ? 1 : 0);

	public float MaxValue => Mathf.Max(values);

	public int FirstValueNotch => hasOff ? 1 : 0;

	public DialNotches(string name, float[] values, bool hasOff, bool hasRandom)
	{
		this.name = name;
		this.values = values;
		this.hasOff = hasOff;
		this.hasRandom = hasRandom;
	}

	public bool IsOff(int notch)
	{
		if (hasOff)
		{
			return notch == 0;
		}
		return false;
	}

	public bool IsRandom(int notch)
	{
		if (hasRandom)
		{
			return notch == values.Length;
		}
		return false;
	}

	public int Next(int notch)
	{
		return (notch + 1) % Count;
	}

	public int Roll(int notch)
	{
		if (!IsRandom(notch))
		{
			return notch;
		}
		return UnityEngine.Random.Range(FirstValueNotch, values.Length);
	}

	public float GetValue(int rolledNotch)
	{
		return values[rolledNotch];
	}

	public string GetLabel(int notch)
	{
		if (IsOff(notch))
		{
			return name + " OFF";
		}
		if (IsRandom(notch))
		{
			return name + " RANDOM";
		}
		return $"{name} {notch - FirstValueNotch + 1}/{values.Length - FirstValueNotch}";
	}
}
