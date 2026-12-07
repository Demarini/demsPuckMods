using System.Collections.Generic;
using UnityEngine;

public class TutorialGuidance
{
	private const float PathSpeedShare = 0.5f;

	private readonly EventListener eventListener = new EventListener();

	private readonly List<MarkerArea> zones = new List<MarkerArea>();

	private readonly List<Vector2> stickGhostAims = new List<Vector2>();

	private readonly List<Vector3> pathWaypoints = new List<Vector3>();

	private readonly List<Vector3> pathPoints = new List<Vector3>();

	private TutorialObjective pathObjective;

	public TutorialGuidance()
	{
		eventListener.Subscribe<TutorialProgressChanged>(OnTutorialProgressChanged);
		eventListener.Subscribe<PlayerPositionChanged>(OnPlayerPositionChanged);
		eventListener.Subscribe<PlayerBodySpawned>(OnPlayerBodySpawned);
	}

	public void Dispose()
	{
		eventListener.Dispose();
	}

	private void Show(TutorialProgress progress)
	{
		Player localPlayer = PlayerRegistry.LocalPlayer;
		TutorialObjective openObjective = TutorialLessonCatalog.GetOpenObjective(progress);
		zones.Clear();
		stickGhostAims.Clear();
		openObjective?.GetStickGhosts(progress, stickGhostAims);
		if (openObjective != null && localPlayer != null && localPlayer.PlayerPosition != null)
		{
			openObjective.GetZones(localPlayer.PlayerPosition, progress, zones);
		}
		EventManager.Trigger(new AreaMarkersChangeRequested("tutorial", zones));
		if (localPlayer != null)
		{
			localPlayer.StickGhosts.Show(stickGhostAims);
		}
		ShowPath((zones.Count > 0 && openObjective.HasPath) ? openObjective : null);
	}

	private void ShowPath(TutorialObjective objective)
	{
		if (objective != pathObjective)
		{
			pathObjective = objective;
			pathPoints.Clear();
			EventManager.Trigger(new PathMarkerChangeRequested("tutorial", pathPoints));
		}
		LayPath();
	}

	private void LayPath()
	{
		Player localPlayer = PlayerRegistry.LocalPlayer;
		PlayerBody playerBody = ((localPlayer != null) ? localPlayer.PlayerBody : null);
		if (pathObjective != null && pathPoints.Count <= 0 && !(playerBody == null))
		{
			Vector3 position = playerBody.transform.position;
			float turnRadius = playerBody.Movement.MaximumSpeed * 0.5f / playerBody.Movement.TurnMaxSpeed;
			position.y = zones[0].Position.y;
			pathWaypoints.Clear();
			for (int i = 0; i < zones.Count; i++)
			{
				pathWaypoints.Add(zones[i].Position);
			}
			PathMath.SampleTurningPath(position, VectorMath.Flatten(playerBody.transform.forward).normalized, turnRadius, pathWaypoints, pathPoints);
			EventManager.Trigger(new PathMarkerChangeRequested("tutorial", pathPoints));
		}
	}

	private void OnTutorialProgressChanged(TutorialProgressChanged message)
	{
		if (!message.NewProgress.IsSameStage(message.OldProgress))
		{
			Show(message.NewProgress);
		}
	}

	private void OnPlayerPositionChanged(PlayerPositionChanged message)
	{
		if (message.Player.IsLocalPlayer && GlobalStateManager.TutorialProgress.IsStarted)
		{
			Show(GlobalStateManager.TutorialProgress);
		}
	}

	private void OnPlayerBodySpawned(PlayerBodySpawned message)
	{
		if (message.PlayerBody.Player != null && message.PlayerBody.Player.IsLocalPlayer)
		{
			LayPath();
		}
	}
}
