using System;
using UnityEngine;

[Serializable]
public class Flag
{
	public int ID;

	public Texture2D Texture;

	public bool IsDrawable => Texture != null;
}
