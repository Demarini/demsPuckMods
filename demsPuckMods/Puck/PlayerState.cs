using System.Collections.Generic;
using System.Linq;

public readonly record struct PlayerState
{
	public AuthenticationPhase AuthenticationPhase { get; init; }

	public PlayerData PlayerData { get; init; }

	public PlayerPartyData PartyData { get; init; }

	public PlayerGroupData GroupData { get; init; }

	public PlayerLineupServerData LineupServerData { get; init; }

	public IReadOnlyList<PlayerOwnedServerData> OwnedServers { get; init; }

	public PlayerStatistics PlayerStatistics { get; init; }

	public bool IsPartyOwner
	{
		get
		{
			if (PartyData != null && PlayerData != null)
			{
				return PartyData.ownerSteamId == PlayerData.steamId;
			}
			return false;
		}
	}

	public int PartySize
	{
		get
		{
			if (PartyData == null)
			{
				return 1;
			}
			return PartyData.memberSteamIds.Length;
		}
	}

	public bool CanStartMatchmaking
	{
		get
		{
			if (PlayerData != null && (PartyData == null || IsPartyOwner) && GroupData == null)
			{
				return LineupServerData == null;
			}
			return false;
		}
	}

	public bool HasLiveOwnedServer
	{
		get
		{
			if (OwnedServers != null)
			{
				return OwnedServers.Any((PlayerOwnedServerData server) => server.phase != ServerPhase.Terminating);
			}
			return false;
		}
	}

	public bool DoesPartyFit(int teamSize)
	{
		return PartySize <= teamSize;
	}
}
