using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public class PuckControl
{
	private class Claim
	{
		public Stick Stick;

		public Player Player;

		public int Taps;

		public float? TappedEnoughAt;

		public float? HoldingSince;

		public bool IsStickOn => HoldingSince.HasValue;
	}

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("PuckControl");

	private readonly Puck puck;

	private readonly Dictionary<Stick, Claim> claims = new Dictionary<Stick, Claim>();

	private readonly List<Claim> claimsOutOfReach = new List<Claim>();

	private Claim controllingClaim;

	public Player Controller
	{
		get
		{
			if (controllingClaim == null || !controllingClaim.Player)
			{
				return null;
			}
			return controllingClaim.Player;
		}
	}

	public bool HasStickContact
	{
		get
		{
			foreach (Claim value in claims.Values)
			{
				if ((bool)value.Stick && value.IsStickOn)
				{
					return true;
				}
			}
			return false;
		}
	}

	public PuckControl(Puck puck)
	{
		this.puck = puck;
	}

	public void HandleStickContactStarted(Stick stick, Player player)
	{
		if (!puck.IsReplay && !player.IsReplay)
		{
			Claim orAddClaim = GetOrAddClaim(stick, player);
			orAddClaim.Taps++;
			orAddClaim.HoldingSince = Time.time;
			if (orAddClaim.Taps == 3)
			{
				orAddClaim.TappedEnoughAt = Time.time;
			}
		}
	}

	public void HandleStickContactEnded(Stick stick)
	{
		if (claims.TryGetValue(stick, out var value))
		{
			value.HoldingSince = null;
		}
	}

	public void Update()
	{
		RemoveClaimsOutOfReach();
		HandOverToFirstQualifiedChallenger();
	}

	public void Clear()
	{
		if (controllingClaim != null)
		{
			LoseControl(PuckControlLossReason.Despawned);
		}
		claims.Clear();
	}

	private Claim GetOrAddClaim(Stick stick, Player player)
	{
		if (!claims.TryGetValue(stick, out var value))
		{
			value = new Claim
			{
				Stick = stick,
				Player = player
			};
			claims.Add(stick, value);
		}
		return value;
	}

	private void RemoveClaimsOutOfReach()
	{
		claimsOutOfReach.Clear();
		foreach (Claim value in claims.Values)
		{
			if (!IsInReach(value))
			{
				claimsOutOfReach.Add(value);
			}
		}
		for (int i = 0; i < claimsOutOfReach.Count; i++)
		{
			RemoveClaim(claimsOutOfReach[i]);
		}
	}

	private void RemoveClaim(Claim claim)
	{
		claims.Remove(claim.Stick);
		if (claim == controllingClaim)
		{
			LoseControl(HasDeparted(claim) ? PuckControlLossReason.Departed : PuckControlLossReason.LeftReach);
		}
	}

	private bool IsInReach(Claim claim)
	{
		if (!HasDeparted(claim))
		{
			if (!claim.IsStickOn)
			{
				return IsWithinReachOf(claim.Player);
			}
			return true;
		}
		return false;
	}

	private static bool HasDeparted(Claim claim)
	{
		if ((bool)claim.Stick)
		{
			return !claim.Player;
		}
		return true;
	}

	private bool IsWithinReachOf(Player player)
	{
		StickPositioner stickPositioner = player.StickPositioner;
		if ((bool)stickPositioner)
		{
			return stickPositioner.IsWithinReach(puck.transform.position);
		}
		return false;
	}

	private void HandOverToFirstQualifiedChallenger()
	{
		if (controllingClaim != null && controllingClaim.IsStickOn)
		{
			return;
		}
		Claim claim = FindFirstQualifiedChallenger();
		if (claim != null)
		{
			if (controllingClaim != null)
			{
				LoseControl(PuckControlLossReason.Taken);
			}
			GainControl(claim);
		}
	}

	private Claim FindFirstQualifiedChallenger()
	{
		Claim result = null;
		float num = float.PositiveInfinity;
		foreach (Claim value in claims.Values)
		{
			if (value == controllingClaim)
			{
				continue;
			}
			float? qualifiedAt = GetQualifiedAt(value);
			if (qualifiedAt.HasValue)
			{
				float valueOrDefault = qualifiedAt.GetValueOrDefault();
				if (valueOrDefault < num)
				{
					result = value;
					num = valueOrDefault;
				}
			}
		}
		return result;
	}

	private static float? GetQualifiedAt(Claim claim)
	{
		return Earliest(claim.TappedEnoughAt, GetHeldEnoughAt(claim));
	}

	private static float? GetHeldEnoughAt(Claim claim)
	{
		float? num = claim.HoldingSince + 0.5f;
		if (!(num <= Time.time))
		{
			return null;
		}
		return num;
	}

	private static float? Earliest(float? first, float? second)
	{
		if (first.HasValue)
		{
			float valueOrDefault = first.GetValueOrDefault();
			if (second.HasValue)
			{
				float valueOrDefault2 = second.GetValueOrDefault();
				return Mathf.Min(valueOrDefault, valueOrDefault2);
			}
			return first;
		}
		return second;
	}

	private void GainControl(Claim claim)
	{
		controllingClaim = claim;
		Logger.Info($"{DescribePlayer(claim.Player)} gained control of puck {puck.NetworkObjectId}");
		EventManager.Trigger(new PuckControlGained(puck, claim.Player));
	}

	private void LoseControl(PuckControlLossReason reason)
	{
		Claim claim = controllingClaim;
		controllingClaim = null;
		RestartCount(claim);
		Logger.Info($"{DescribePlayer(claim.Player)} lost control of puck {puck.NetworkObjectId} ({reason})");
		EventManager.Trigger(new PuckControlLost(puck, claim.Player, reason));
	}

	private static void RestartCount(Claim claim)
	{
		claim.Taps = 0;
		claim.TappedEnoughAt = null;
		if (claim.IsStickOn)
		{
			claim.HoldingSince = Time.time;
		}
	}

	private static string DescribePlayer(Player player)
	{
		if (!player)
		{
			return "A departed player";
		}
		return player.Username;
	}
}
