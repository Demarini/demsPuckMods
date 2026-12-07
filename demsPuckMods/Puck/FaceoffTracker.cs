using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;

public class FaceoffTracker
{
	private readonly record struct Faceoff(PlayerSnapshot? BlueCenter, PlayerSnapshot? RedCenter);

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("FaceoffTracker");

	private readonly MatchStatistics statistics;

	private readonly Dictionary<Puck, Faceoff> faceoffs = new Dictionary<Puck, Faceoff>();

	public FaceoffTracker(MatchStatistics statistics)
	{
		this.statistics = statistics;
	}

	public void Clear()
	{
		faceoffs.Clear();
	}

	public void Forget(Puck puck)
	{
		faceoffs.Remove(puck);
	}

	public void Begin()
	{
		IReadOnlyList<Puck> pucks = PuckRegistry.GetPucks();
		Faceoff value = new Faceoff(FindCenter(PlayerTeam.Blue), FindCenter(PlayerTeam.Red));
		for (int i = 0; i < pucks.Count; i++)
		{
			faceoffs[pucks[i]] = value;
		}
		Logger.Info("Faceoff started between " + PlayerSnapshot.Describe(value.BlueCenter) + " and " + PlayerSnapshot.Describe(value.RedCenter));
	}

	public void HandleControlGained(Puck puck, PlayerSnapshot controller)
	{
		if (faceoffs.Remove(puck, out var value))
		{
			PlayerTeam valueOrDefault = PlayerUtils.GetOpposingTeam(controller.Team).GetValueOrDefault();
			Logger.Info($"Faceoff won by {controller.Team} when {PlayerSnapshot.Describe(controller)} gained control");
			PlayerSnapshot? center = GetCenter(value, controller.Team);
			if (center.HasValue)
			{
				PlayerSnapshot valueOrDefault2 = center.GetValueOrDefault();
				statistics.RecordFaceoffWon(valueOrDefault2);
			}
			center = GetCenter(value, valueOrDefault);
			if (center.HasValue)
			{
				PlayerSnapshot valueOrDefault3 = center.GetValueOrDefault();
				statistics.RecordFaceoffLost(valueOrDefault3);
			}
		}
	}

	private static PlayerSnapshot? GetCenter(Faceoff faceoff, PlayerTeam team)
	{
		return team switch
		{
			PlayerTeam.Blue => faceoff.BlueCenter, 
			PlayerTeam.Red => faceoff.RedCenter, 
			_ => null, 
		};
	}

	private static PlayerSnapshot? FindCenter(PlayerTeam team)
	{
		PlayerPosition playerPosition = PlayerRegistry.GetPlayerPosition(team, "C");
		if (!playerPosition || !playerPosition.IsClaimed)
		{
			return null;
		}
		return PlayerSnapshot.From(playerPosition.ClaimedByPlayer);
	}
}
