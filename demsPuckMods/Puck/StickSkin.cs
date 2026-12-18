using System;
using UnityEngine;

[Serializable]
public class StickSkin
{
	public int ID;

	public StickSkinTeam Team;

	public Material Material;

	public bool IsDrawable
	{
		get
		{
			if (Material != null)
			{
				return Team != (StickSkinTeam)0;
			}
			return false;
		}
	}

	public bool IsForTeam(PlayerTeam team)
	{
		return team switch
		{
			PlayerTeam.Blue => (Team & StickSkinTeam.Blue) != 0, 
			PlayerTeam.Red => (Team & StickSkinTeam.Red) != 0, 
			_ => (Team & StickSkinTeam.Any) != 0, 
		};
	}
}
