using System;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

// Token: 0x020003AA RID: 938
public class PuckControl
{
	// Token: 0x1700053F RID: 1343
	// (get) Token: 0x060020EF RID: 8431 RVA: 0x00059B02 File Offset: 0x00057D02
	public Player Controller
	{
		get
		{
			if (this.controllingClaim == null || !this.controllingClaim.Player)
			{
				return null;
			}
			return this.controllingClaim.Player;
		}
	}

	// Token: 0x17000540 RID: 1344
	// (get) Token: 0x060020F0 RID: 8432 RVA: 0x00059B2C File Offset: 0x00057D2C
	public bool HasStickContact
	{
		get
		{
			foreach (PuckControl.Claim claim in this.claims.Values)
			{
				if (claim.Stick && claim.IsStickOn)
				{
					return true;
				}
			}
			return false;
		}
	}

	// Token: 0x060020F1 RID: 8433 RVA: 0x00059B9C File Offset: 0x00057D9C
	public PuckControl(Puck puck)
	{
		this.puck = puck;
	}

	// Token: 0x060020F2 RID: 8434 RVA: 0x00059BC4 File Offset: 0x00057DC4
	public void HandleStickContactStarted(Stick stick, Player player)
	{
		if (this.puck.IsReplay || player.IsReplay)
		{
			return;
		}
		PuckControl.Claim orAddClaim = this.GetOrAddClaim(stick, player);
		orAddClaim.Taps++;
		orAddClaim.HoldingSince = new float?(Time.time);
		if (orAddClaim.Taps == 3)
		{
			orAddClaim.TappedEnoughAt = new float?(Time.time);
		}
	}

	// Token: 0x060020F3 RID: 8435 RVA: 0x00059C28 File Offset: 0x00057E28
	public void HandleStickContactEnded(Stick stick)
	{
		PuckControl.Claim claim;
		if (this.claims.TryGetValue(stick, out claim))
		{
			claim.HoldingSince = null;
		}
	}

	// Token: 0x060020F4 RID: 8436 RVA: 0x00059C51 File Offset: 0x00057E51
	public void Update()
	{
		this.RemoveClaimsOutOfReach();
		this.HandOverToFirstQualifiedChallenger();
	}

	// Token: 0x060020F5 RID: 8437 RVA: 0x00059C5F File Offset: 0x00057E5F
	public void Clear()
	{
		if (this.controllingClaim != null)
		{
			this.LoseControl(PuckControlLossReason.Despawned);
		}
		this.claims.Clear();
	}

	// Token: 0x060020F6 RID: 8438 RVA: 0x00059C7C File Offset: 0x00057E7C
	private PuckControl.Claim GetOrAddClaim(Stick stick, Player player)
	{
		PuckControl.Claim claim;
		if (!this.claims.TryGetValue(stick, out claim))
		{
			claim = new PuckControl.Claim
			{
				Stick = stick,
				Player = player
			};
			this.claims.Add(stick, claim);
		}
		return claim;
	}

	// Token: 0x060020F7 RID: 8439 RVA: 0x00059CBC File Offset: 0x00057EBC
	private void RemoveClaimsOutOfReach()
	{
		this.claimsOutOfReach.Clear();
		foreach (PuckControl.Claim claim in this.claims.Values)
		{
			if (!this.IsInReach(claim))
			{
				this.claimsOutOfReach.Add(claim);
			}
		}
		for (int i = 0; i < this.claimsOutOfReach.Count; i++)
		{
			this.RemoveClaim(this.claimsOutOfReach[i]);
		}
	}

	// Token: 0x060020F8 RID: 8440 RVA: 0x00059D58 File Offset: 0x00057F58
	private void RemoveClaim(PuckControl.Claim claim)
	{
		this.claims.Remove(claim.Stick);
		if (claim == this.controllingClaim)
		{
			this.LoseControl(PuckControl.HasDeparted(claim) ? PuckControlLossReason.Departed : PuckControlLossReason.LeftReach);
		}
	}

	// Token: 0x060020F9 RID: 8441 RVA: 0x00059D87 File Offset: 0x00057F87
	private bool IsInReach(PuckControl.Claim claim)
	{
		return !PuckControl.HasDeparted(claim) && (claim.IsStickOn || this.IsWithinReachOf(claim.Player));
	}

	// Token: 0x060020FA RID: 8442 RVA: 0x00059DA9 File Offset: 0x00057FA9
	private static bool HasDeparted(PuckControl.Claim claim)
	{
		return !claim.Stick || !claim.Player;
	}

	// Token: 0x060020FB RID: 8443 RVA: 0x00059DC8 File Offset: 0x00057FC8
	private bool IsWithinReachOf(Player player)
	{
		StickPositioner stickPositioner = player.StickPositioner;
		return stickPositioner && stickPositioner.IsWithinReach(this.puck.transform.position);
	}

	// Token: 0x060020FC RID: 8444 RVA: 0x00059DFC File Offset: 0x00057FFC
	private void HandOverToFirstQualifiedChallenger()
	{
		if (this.controllingClaim != null && this.controllingClaim.IsStickOn)
		{
			return;
		}
		PuckControl.Claim claim = this.FindFirstQualifiedChallenger();
		if (claim == null)
		{
			return;
		}
		if (this.controllingClaim != null)
		{
			this.LoseControl(PuckControlLossReason.Taken);
		}
		this.GainControl(claim);
	}

	// Token: 0x060020FD RID: 8445 RVA: 0x00059E40 File Offset: 0x00058040
	private PuckControl.Claim FindFirstQualifiedChallenger()
	{
		PuckControl.Claim result = null;
		float num = float.PositiveInfinity;
		foreach (PuckControl.Claim claim in this.claims.Values)
		{
			if (claim != this.controllingClaim)
			{
				float? qualifiedAt = PuckControl.GetQualifiedAt(claim);
				if (qualifiedAt != null)
				{
					float valueOrDefault = qualifiedAt.GetValueOrDefault();
					if (valueOrDefault < num)
					{
						result = claim;
						num = valueOrDefault;
					}
				}
			}
		}
		return result;
	}

	// Token: 0x060020FE RID: 8446 RVA: 0x00059EC8 File Offset: 0x000580C8
	private static float? GetQualifiedAt(PuckControl.Claim claim)
	{
		return PuckControl.Earliest(claim.TappedEnoughAt, PuckControl.GetHeldEnoughAt(claim));
	}

	// Token: 0x060020FF RID: 8447 RVA: 0x00059EDC File Offset: 0x000580DC
	private static float? GetHeldEnoughAt(PuckControl.Claim claim)
	{
		float? num = claim.HoldingSince + 0.5f;
		float? num2 = num;
		float time = Time.time;
		if (!(num2.GetValueOrDefault() <= time & num2 != null))
		{
			return null;
		}
		return num;
	}

	// Token: 0x06002100 RID: 8448 RVA: 0x00059F44 File Offset: 0x00058144
	private static float? Earliest(float? first, float? second)
	{
		if (first == null)
		{
			return second;
		}
		float valueOrDefault = first.GetValueOrDefault();
		if (second != null)
		{
			float valueOrDefault2 = second.GetValueOrDefault();
			return new float?(Mathf.Min(valueOrDefault, valueOrDefault2));
		}
		return first;
	}

	// Token: 0x06002101 RID: 8449 RVA: 0x00059F88 File Offset: 0x00058188
	private void GainControl(PuckControl.Claim claim)
	{
		this.controllingClaim = claim;
		PuckControl.Logger.Info(string.Format("{0} gained control of puck {1}", PuckControl.DescribePlayer(claim.Player), this.puck.NetworkObjectId));
		EventManager.Trigger<PuckControlGained>(new PuckControlGained(this.puck, claim.Player));
	}

	// Token: 0x06002102 RID: 8450 RVA: 0x00059FE4 File Offset: 0x000581E4
	private void LoseControl(PuckControlLossReason reason)
	{
		PuckControl.Claim claim = this.controllingClaim;
		this.controllingClaim = null;
		PuckControl.RestartCount(claim);
		PuckControl.Logger.Info(string.Format("{0} lost control of puck {1} ({2})", PuckControl.DescribePlayer(claim.Player), this.puck.NetworkObjectId, reason));
		EventManager.Trigger<PuckControlLost>(new PuckControlLost(this.puck, claim.Player, reason));
	}

	// Token: 0x06002103 RID: 8451 RVA: 0x0005A051 File Offset: 0x00058251
	private static void RestartCount(PuckControl.Claim claim)
	{
		claim.Taps = 0;
		claim.TappedEnoughAt = null;
		if (claim.IsStickOn)
		{
			claim.HoldingSince = new float?(Time.time);
		}
	}

	// Token: 0x06002104 RID: 8452 RVA: 0x0005A07E File Offset: 0x0005827E
	private static string DescribePlayer(Player player)
	{
		if (!player)
		{
			return "A departed player";
		}
		return player.Username;
	}

	// Token: 0x04000CFF RID: 3327
	[NoAutoStaticsCleanup]
	private static readonly global::Logger Logger = new global::Logger("PuckControl");

	// Token: 0x04000D00 RID: 3328
	private readonly Puck puck;

	// Token: 0x04000D01 RID: 3329
	private readonly Dictionary<Stick, PuckControl.Claim> claims = new Dictionary<Stick, PuckControl.Claim>();

	// Token: 0x04000D02 RID: 3330
	private readonly List<PuckControl.Claim> claimsOutOfReach = new List<PuckControl.Claim>();

	// Token: 0x04000D03 RID: 3331
	private PuckControl.Claim controllingClaim;

	// Token: 0x020003AB RID: 939
	private class Claim
	{
		// Token: 0x17000541 RID: 1345
		// (get) Token: 0x06002106 RID: 8454 RVA: 0x0005A0A5 File Offset: 0x000582A5
		public bool IsStickOn
		{
			get
			{
				return this.HoldingSince != null;
			}
		}

		// Token: 0x04000D04 RID: 3332
		public Stick Stick;

		// Token: 0x04000D05 RID: 3333
		public Player Player;

		// Token: 0x04000D06 RID: 3334
		public int Taps;

		// Token: 0x04000D07 RID: 3335
		public float? TappedEnoughAt;

		// Token: 0x04000D08 RID: 3336
		public float? HoldingSince;
	}
}
