using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PracticeGameMode<TConfig> : PublicGameMode<TConfig> where TConfig : PracticeGameModeConfig, new()
{
	private readonly record struct PuckRespawn(Puck Puck, float RespawnedAt);

	private readonly Dictionary<Player, PuckRespawn> puckRespawns = new Dictionary<Player, PuckRespawn>();

	protected override bool CanCreateMatch => false;

	protected override bool AllowSimulatedLatency => true;

	protected override PlayerPropAllowance PlayerPropAllowance => PlayerPropAllowance.Always;

	public PracticeGameMode(string defaultConfigFilePath, string configFilePathCliArgument = null, string configCliArgument = null, string configEnvVariable = null)
		: base(defaultConfigFilePath, configFilePathCliArgument, configCliArgument, configEnvVariable)
	{
	}

	public override bool Dispose()
	{
		if (!base.Dispose())
		{
			return false;
		}
		foreach (Player item in puckRespawns.Keys.ToList())
		{
			DespawnRespawnedPuck(item);
		}
		puckRespawns.Clear();
		return true;
	}

	protected override void HandlePlayerLeft(Player player)
	{
		base.HandlePlayerLeft(player);
		DespawnRespawnedPuck(player);
		puckRespawns.Remove(player);
	}

	protected override void HandlePlayerPuckRespawnRequested(Player player, PuckSpawnLocation location)
	{
		base.HandlePlayerPuckRespawnRequested(player, location);
		if ((!puckRespawns.TryGetValue(player, out var value) || !(Time.time - value.RespawnedAt < 3f)) && CanRespawnPuck(player))
		{
			float respawnedAt = Time.time;
			DespawnRespawnedPuck(player);
			puckRespawns[player] = new PuckRespawn(null, respawnedAt);
			EventManager.Trigger(new PuckSpawnRequested(PuckUtils.GetSpawnPositionAtStick(player, location), Quaternion.identity, IsReplay: false, delegate(Puck puck)
			{
				puckRespawns[player] = new PuckRespawn(puck, respawnedAt);
				PuckUtils.MatchPlayerSpawnMotion(puck, player, location);
				HandlePuckRespawned(player);
			}));
		}
	}

	protected virtual bool CanRespawnPuck(Player player)
	{
		return player.IsCharacterSpawned;
	}

	protected virtual void HandlePuckRespawned(Player player)
	{
	}

	protected void DespawnRespawnedPuck(Player player)
	{
		if (puckRespawns.TryGetValue(player, out var value))
		{
			puckRespawns[player] = value with
			{
				Puck = null
			};
			if (value.Puck != null && value.Puck.IsSpawned)
			{
				EventManager.Trigger(new PuckDespawnRequested(value.Puck));
			}
		}
	}
}
