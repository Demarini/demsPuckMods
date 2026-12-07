using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

[RequireComponent(typeof(CreaseGhostView))]
public class CreaseGhostDetector : MonoBehaviour
{
	private readonly EventListener eventListener = new EventListener();

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly HashSet<string> CreaseZoneIds = new HashSet<string> { "Crease" };

	private PlayerBody playerBody;

	private CreaseGhostView creaseGhostView;

	private bool IsLocalGoalie
	{
		get
		{
			if (playerBody != null && playerBody.IsOwner && playerBody.Player != null)
			{
				return playerBody.Player.Role == PlayerRole.Goalie;
			}
			return false;
		}
	}

	private bool IsCreaseProtectionEnabled => GlobalStateManager.GameModeClientConfig.GoalieCreaseProtection;

	private void Awake()
	{
		playerBody = GetComponent<PlayerBody>();
		creaseGhostView = GetComponent<CreaseGhostView>();
		if (!ApplicationManager.IsDedicatedGameServer)
		{
			eventListener.Subscribe<PlayerEnterZone>(OnPlayerEnterZone);
			eventListener.Subscribe<PlayerExitZone>(OnPlayerExitZone);
			eventListener.Subscribe<PlayerBodyDespawned>(OnPlayerBodyDespawned);
		}
	}

	private void OnDestroy()
	{
		if (!ApplicationManager.IsDedicatedGameServer)
		{
			creaseGhostView.ResetAll();
		}
		eventListener.Dispose();
	}

	private void OnPlayerEnterZone(PlayerEnterZone message)
	{
		Zone zone = message.Zone;
		if (!CreaseZoneIds.Contains(zone.ZoneId))
		{
			return;
		}
		PlayerBody playerBody = message.PlayerBody;
		if (!IsLocalGoalie || !IsCreaseProtectionEnabled)
		{
			return;
		}
		if (playerBody == this.playerBody)
		{
			if (!IsOwnTeamCrease(zone))
			{
				return;
			}
			creaseGhostView.EnterCrease(zone);
			{
				foreach (PlayerBody occupant in zone.Occupants)
				{
					if (IsEnemy(occupant))
					{
						creaseGhostView.AddEnemy(occupant);
					}
				}
				return;
			}
		}
		if (zone == creaseGhostView.CreaseZone && IsEnemy(playerBody))
		{
			creaseGhostView.AddEnemy(playerBody);
		}
	}

	private void OnPlayerExitZone(PlayerExitZone message)
	{
		if (!(message.Zone != creaseGhostView.CreaseZone))
		{
			PlayerBody playerBody = message.PlayerBody;
			if (playerBody == this.playerBody)
			{
				creaseGhostView.ExitCrease();
			}
			else
			{
				creaseGhostView.RemoveEnemy(playerBody);
			}
		}
	}

	private void OnPlayerBodyDespawned(PlayerBodyDespawned message)
	{
		creaseGhostView.ForgetEnemy(message.PlayerBody);
	}

	private bool IsOwnTeamCrease(Zone zone)
	{
		Goal componentInParent = zone.GetComponentInParent<Goal>();
		if (componentInParent != null)
		{
			return componentInParent.Team == playerBody.Player.Team;
		}
		return false;
	}

	private bool IsEnemy(PlayerBody body)
	{
		if (playerBody.Player != null)
		{
			return PlayerUtils.IsOpponent(body, playerBody.Player.Team);
		}
		return false;
	}
}
