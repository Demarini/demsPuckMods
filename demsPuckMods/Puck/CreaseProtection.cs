using System;
using System.Collections.Generic;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;

// Token: 0x02000214 RID: 532
public class CreaseProtection
{
	// Token: 0x06000FD0 RID: 4048 RVA: 0x00023930 File Offset: 0x00021B30
	public void Dispose()
	{
		foreach (CreaseProtection.Crease crease in this.creases.Values)
		{
			crease.Goalie = null;
			crease.Enemies.Clear();
			this.Reconcile(crease);
		}
		this.creases.Clear();
	}

	// Token: 0x06000FD1 RID: 4049 RVA: 0x000239A8 File Offset: 0x00021BA8
	public void EnterZone(Zone zone, PlayerBody playerBody)
	{
		if (!CreaseProtection.IsServer)
		{
			return;
		}
		if (!CreaseProtection.CreaseZoneIds.Contains(zone.ZoneId))
		{
			return;
		}
		CreaseProtection.Crease orCreateCrease = this.GetOrCreateCrease(zone);
		if (orCreateCrease == null)
		{
			return;
		}
		if (CreaseProtection.IsDefendingGoalie(playerBody, orCreateCrease.DefendingTeam))
		{
			orCreateCrease.Goalie = playerBody;
		}
		else if (PlayerUtils.IsOpponent(playerBody, orCreateCrease.DefendingTeam))
		{
			orCreateCrease.Enemies.Add(playerBody);
		}
		this.Reconcile(orCreateCrease);
	}

	// Token: 0x06000FD2 RID: 4050 RVA: 0x00023A18 File Offset: 0x00021C18
	public void ExitZone(Zone zone, PlayerBody playerBody)
	{
		if (!CreaseProtection.IsServer)
		{
			return;
		}
		CreaseProtection.Crease crease;
		if (!this.creases.TryGetValue(zone, out crease))
		{
			return;
		}
		if (crease.Goalie == playerBody)
		{
			crease.Goalie = null;
		}
		else
		{
			crease.Enemies.Remove(playerBody);
		}
		this.Reconcile(crease);
	}

	// Token: 0x06000FD3 RID: 4051 RVA: 0x00023A6C File Offset: 0x00021C6C
	public void ForgetBody(PlayerBody playerBody)
	{
		if (!CreaseProtection.IsServer)
		{
			return;
		}
		foreach (CreaseProtection.Crease crease in this.creases.Values)
		{
			bool flag = crease.Enemies.Remove(playerBody);
			if (crease.Goalie == playerBody)
			{
				crease.Goalie = null;
				flag = true;
			}
			if (flag)
			{
				this.Reconcile(crease);
			}
		}
	}

	// Token: 0x06000FD4 RID: 4052 RVA: 0x00023AF4 File Offset: 0x00021CF4
	private void Reconcile(CreaseProtection.Crease crease)
	{
		this.RestoreStalePairs(crease);
		crease.PhasedGoalie = crease.Goalie;
		this.PhaseEnemiesThroughGoalie(crease);
	}

	// Token: 0x06000FD5 RID: 4053 RVA: 0x00023B10 File Offset: 0x00021D10
	private void RestoreStalePairs(CreaseProtection.Crease crease)
	{
		this.restoreScratch.Clear();
		foreach (PlayerBody item in crease.Filtered)
		{
			if (crease.PhasedGoalie != crease.Goalie || crease.Goalie == null || !crease.Enemies.Contains(item))
			{
				this.restoreScratch.Add(item);
			}
		}
		foreach (PlayerBody playerBody in this.restoreScratch)
		{
			if (crease.PhasedGoalie != null)
			{
				crease.PhasedGoalie.SetCollisionFilteredWith(playerBody, false);
			}
			crease.Filtered.Remove(playerBody);
		}
	}

	// Token: 0x06000FD6 RID: 4054 RVA: 0x00023C08 File Offset: 0x00021E08
	private void PhaseEnemiesThroughGoalie(CreaseProtection.Crease crease)
	{
		if (crease.Goalie == null)
		{
			return;
		}
		foreach (PlayerBody playerBody in crease.Enemies)
		{
			if (crease.Filtered.Add(playerBody))
			{
				crease.Goalie.SetCollisionFilteredWith(playerBody, true);
			}
		}
	}

	// Token: 0x06000FD7 RID: 4055 RVA: 0x00023C80 File Offset: 0x00021E80
	private CreaseProtection.Crease GetOrCreateCrease(Zone zone)
	{
		CreaseProtection.Crease crease;
		if (this.creases.TryGetValue(zone, out crease))
		{
			return crease;
		}
		Goal componentInParent = zone.GetComponentInParent<Goal>();
		if (componentInParent == null)
		{
			CreaseProtection.Logger.Warning("Crease zone '" + zone.name + "' is not under a Goal — can't resolve a defending team.");
			return null;
		}
		crease = new CreaseProtection.Crease
		{
			DefendingTeam = componentInParent.Team
		};
		this.creases[zone] = crease;
		return crease;
	}

	// Token: 0x06000FD8 RID: 4056 RVA: 0x00023CF0 File Offset: 0x00021EF0
	private static bool IsDefendingGoalie(PlayerBody playerBody, PlayerTeam defendingTeam)
	{
		return playerBody != null && playerBody.Player != null && playerBody.Player.Role == PlayerRole.Goalie && playerBody.Player.Team == defendingTeam;
	}

	// Token: 0x170002BC RID: 700
	// (get) Token: 0x06000FD9 RID: 4057 RVA: 0x0002098D File Offset: 0x0001EB8D
	private static bool IsServer
	{
		get
		{
			return NetworkManager.Singleton != null && NetworkManager.Singleton.IsServer;
		}
	}

	// Token: 0x040005C8 RID: 1480
	[NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("CreaseProtection");

	// Token: 0x040005C9 RID: 1481
	[NoAutoStaticsCleanup]
	private static readonly HashSet<string> CreaseZoneIds = new HashSet<string>
	{
		"Crease"
	};

	// Token: 0x040005CA RID: 1482
	private readonly Dictionary<Zone, CreaseProtection.Crease> creases = new Dictionary<Zone, CreaseProtection.Crease>();

	// Token: 0x040005CB RID: 1483
	private readonly List<PlayerBody> restoreScratch = new List<PlayerBody>();

	// Token: 0x02000215 RID: 533
	private class Crease
	{
		// Token: 0x040005CC RID: 1484
		public PlayerTeam DefendingTeam;

		// Token: 0x040005CD RID: 1485
		public PlayerBody Goalie;

		// Token: 0x040005CE RID: 1486
		public readonly HashSet<PlayerBody> Enemies = new HashSet<PlayerBody>();

		// Token: 0x040005CF RID: 1487
		public PlayerBody PhasedGoalie;

		// Token: 0x040005D0 RID: 1488
		public readonly HashSet<PlayerBody> Filtered = new HashSet<PlayerBody>();
	}
}
