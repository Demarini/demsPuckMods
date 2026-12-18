using System;
using System.Text.Json.Serialization;

public class Item
{
	public int id { get; set; }

	public string name { get; set; }

	public string description { get; set; }

	public string type { get; set; }

	public string[] roles { get; set; } = new string[0];

	[JsonIgnore]
	public bool IsAttackerItem => Array.IndexOf(roles, "attacker") >= 0;

	[JsonIgnore]
	public bool IsGoalieItem => Array.IndexOf(roles, "goalie") >= 0;

	[JsonIgnore]
	public bool IsOwned => ItemManager.IsItemOwned(this, GlobalStateManager.PlayerState.PlayerData);

	[JsonIgnore]
	public string EditorDisplayName => $"{name} ({id})";
}
