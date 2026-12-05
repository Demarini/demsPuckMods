using System;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

// Token: 0x02000212 RID: 530
[RequireComponent(typeof(CreaseGhostView))]
public class CreaseGhostDetector : MonoBehaviour
{
	// Token: 0x170002B9 RID: 697
	// (get) Token: 0x06000FBB RID: 4027 RVA: 0x00023324 File Offset: 0x00021524
	private bool IsLocalGoalie
	{
		get
		{
			return this.playerBody != null && this.playerBody.IsOwner && this.playerBody.Player != null && this.playerBody.Player.Role == PlayerRole.Goalie;
		}
	}

	// Token: 0x170002BA RID: 698
	// (get) Token: 0x06000FBC RID: 4028 RVA: 0x00023374 File Offset: 0x00021574
	private bool IsCreaseProtectionEnabled
	{
		get
		{
			return GlobalStateManager.GameModeClientConfig.GoalieCreaseProtection;
		}
	}

	// Token: 0x06000FBD RID: 4029 RVA: 0x00023380 File Offset: 0x00021580
	private void Awake()
	{
		this.playerBody = base.GetComponent<PlayerBody>();
		this.creaseGhostView = base.GetComponent<CreaseGhostView>();
		if (ApplicationManager.IsDedicatedGameServer)
		{
			return;
		}
		this.eventListener.Subscribe<PlayerEnterZone>(new Action<PlayerEnterZone>(this.OnPlayerEnterZone));
		this.eventListener.Subscribe<PlayerExitZone>(new Action<PlayerExitZone>(this.OnPlayerExitZone));
		this.eventListener.Subscribe<PlayerBodyDespawned>(new Action<PlayerBodyDespawned>(this.OnPlayerBodyDespawned));
	}

	// Token: 0x06000FBE RID: 4030 RVA: 0x000233F2 File Offset: 0x000215F2
	private void OnDestroy()
	{
		if (!ApplicationManager.IsDedicatedGameServer)
		{
			this.creaseGhostView.ResetAll();
		}
		this.eventListener.Dispose();
	}

	// Token: 0x06000FBF RID: 4031 RVA: 0x00023414 File Offset: 0x00021614
	private void OnPlayerEnterZone(PlayerEnterZone message)
	{
		Zone zone = message.Zone;
		if (!CreaseGhostDetector.CreaseZoneIds.Contains(zone.ZoneId))
		{
			return;
		}
		PlayerBody playerBody = message.PlayerBody;
		if (!this.IsLocalGoalie || !this.IsCreaseProtectionEnabled)
		{
			return;
		}
		if (playerBody == this.playerBody)
		{
			if (!this.IsOwnTeamCrease(zone))
			{
				return;
			}
			this.creaseGhostView.EnterCrease(zone);
			using (IEnumerator<PlayerBody> enumerator = zone.Occupants.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					PlayerBody playerBody2 = enumerator.Current;
					if (this.IsEnemy(playerBody2))
					{
						this.creaseGhostView.AddEnemy(playerBody2);
					}
				}
				return;
			}
		}
		if (zone == this.creaseGhostView.CreaseZone && this.IsEnemy(playerBody))
		{
			this.creaseGhostView.AddEnemy(playerBody);
		}
	}

	// Token: 0x06000FC0 RID: 4032 RVA: 0x000234F0 File Offset: 0x000216F0
	private void OnPlayerExitZone(PlayerExitZone message)
	{
		if (message.Zone != this.creaseGhostView.CreaseZone)
		{
			return;
		}
		PlayerBody playerBody = message.PlayerBody;
		if (playerBody == this.playerBody)
		{
			this.creaseGhostView.ExitCrease();
			return;
		}
		this.creaseGhostView.RemoveEnemy(playerBody);
	}

	// Token: 0x06000FC1 RID: 4033 RVA: 0x00023545 File Offset: 0x00021745
	private void OnPlayerBodyDespawned(PlayerBodyDespawned message)
	{
		this.creaseGhostView.ForgetEnemy(message.PlayerBody);
	}

	// Token: 0x06000FC2 RID: 4034 RVA: 0x0002355C File Offset: 0x0002175C
	private bool IsOwnTeamCrease(Zone zone)
	{
		Goal componentInParent = zone.GetComponentInParent<Goal>();
		return componentInParent != null && componentInParent.Team == this.playerBody.Player.Team;
	}

	// Token: 0x06000FC3 RID: 4035 RVA: 0x00023593 File Offset: 0x00021793
	private bool IsEnemy(PlayerBody body)
	{
		return this.playerBody.Player != null && PlayerUtils.IsOpponent(body, this.playerBody.Player.Team);
	}

	// Token: 0x040005BD RID: 1469
	private readonly EventListener eventListener = new EventListener();

	// Token: 0x040005BE RID: 1470
	[NoAutoStaticsCleanup]
	private static readonly HashSet<string> CreaseZoneIds = new HashSet<string>
	{
		"Crease"
	};

	// Token: 0x040005BF RID: 1471
	private PlayerBody playerBody;

	// Token: 0x040005C0 RID: 1472
	private CreaseGhostView creaseGhostView;
}
