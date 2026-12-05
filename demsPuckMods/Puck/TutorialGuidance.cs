using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200052F RID: 1327
public class TutorialGuidance
{
	// Token: 0x06002F94 RID: 12180 RVA: 0x0007B810 File Offset: 0x00079A10
	public TutorialGuidance()
	{
		this.eventListener.Subscribe<TutorialProgressChanged>(new Action<TutorialProgressChanged>(this.OnTutorialProgressChanged));
		this.eventListener.Subscribe<PlayerPositionChanged>(new Action<PlayerPositionChanged>(this.OnPlayerPositionChanged));
		this.eventListener.Subscribe<PlayerBodySpawned>(new Action<PlayerBodySpawned>(this.OnPlayerBodySpawned));
	}

	// Token: 0x06002F95 RID: 12181 RVA: 0x0007B89F File Offset: 0x00079A9F
	public void Dispose()
	{
		this.eventListener.Dispose();
	}

	// Token: 0x06002F96 RID: 12182 RVA: 0x0007B8AC File Offset: 0x00079AAC
	private void Show(TutorialProgress progress)
	{
		Player localPlayer = PlayerRegistry.LocalPlayer;
		TutorialObjective openObjective = TutorialLessonCatalog.GetOpenObjective(progress);
		this.zones.Clear();
		this.stickGhostAims.Clear();
		if (openObjective != null)
		{
			openObjective.GetStickGhosts(progress, this.stickGhostAims);
		}
		if (openObjective != null && localPlayer != null && localPlayer.PlayerPosition != null)
		{
			openObjective.GetZones(localPlayer.PlayerPosition, progress, this.zones);
		}
		EventManager.Trigger<AreaMarkersChangeRequested>(new AreaMarkersChangeRequested("tutorial", this.zones));
		if (localPlayer != null)
		{
			localPlayer.StickGhosts.Show(this.stickGhostAims);
		}
		this.ShowPath((this.zones.Count > 0 && openObjective.HasPath) ? openObjective : null);
	}

	// Token: 0x06002F97 RID: 12183 RVA: 0x0007B968 File Offset: 0x00079B68
	private void ShowPath(TutorialObjective objective)
	{
		if (objective != this.pathObjective)
		{
			this.pathObjective = objective;
			this.pathPoints.Clear();
			EventManager.Trigger<PathMarkerChangeRequested>(new PathMarkerChangeRequested("tutorial", this.pathPoints));
		}
		this.LayPath();
	}

	// Token: 0x06002F98 RID: 12184 RVA: 0x0007B9A0 File Offset: 0x00079BA0
	private void LayPath()
	{
		Player localPlayer = PlayerRegistry.LocalPlayer;
		PlayerBody playerBody = (localPlayer != null) ? localPlayer.PlayerBody : null;
		if (this.pathObjective == null || this.pathPoints.Count > 0 || playerBody == null)
		{
			return;
		}
		Vector3 position = playerBody.transform.position;
		float turnRadius = playerBody.Movement.MaximumSpeed * 0.5f / playerBody.Movement.TurnMaxSpeed;
		position.y = this.zones[0].Position.y;
		this.pathWaypoints.Clear();
		for (int i = 0; i < this.zones.Count; i++)
		{
			this.pathWaypoints.Add(this.zones[i].Position);
		}
		PathMath.SampleTurningPath(position, VectorMath.Flatten(playerBody.transform.forward).normalized, turnRadius, this.pathWaypoints, this.pathPoints);
		EventManager.Trigger<PathMarkerChangeRequested>(new PathMarkerChangeRequested("tutorial", this.pathPoints));
	}

	// Token: 0x06002F99 RID: 12185 RVA: 0x0007BAB8 File Offset: 0x00079CB8
	private void OnTutorialProgressChanged(TutorialProgressChanged message)
	{
		if (!message.NewProgress.IsSameStage(message.OldProgress))
		{
			this.Show(message.NewProgress);
		}
	}

	// Token: 0x06002F9A RID: 12186 RVA: 0x0007BAEC File Offset: 0x00079CEC
	private void OnPlayerPositionChanged(PlayerPositionChanged message)
	{
		if (message.Player.IsLocalPlayer && GlobalStateManager.TutorialProgress.IsStarted)
		{
			this.Show(GlobalStateManager.TutorialProgress);
		}
	}

	// Token: 0x06002F9B RID: 12187 RVA: 0x0007BB21 File Offset: 0x00079D21
	private void OnPlayerBodySpawned(PlayerBodySpawned message)
	{
		if (message.PlayerBody.Player != null && message.PlayerBody.Player.IsLocalPlayer)
		{
			this.LayPath();
		}
	}

	// Token: 0x0400121A RID: 4634
	private const float PathSpeedShare = 0.5f;

	// Token: 0x0400121B RID: 4635
	private readonly EventListener eventListener = new EventListener();

	// Token: 0x0400121C RID: 4636
	private readonly List<MarkerArea> zones = new List<MarkerArea>();

	// Token: 0x0400121D RID: 4637
	private readonly List<Vector2> stickGhostAims = new List<Vector2>();

	// Token: 0x0400121E RID: 4638
	private readonly List<Vector3> pathWaypoints = new List<Vector3>();

	// Token: 0x0400121F RID: 4639
	private readonly List<Vector3> pathPoints = new List<Vector3>();

	// Token: 0x04001220 RID: 4640
	private TutorialObjective pathObjective;
}
