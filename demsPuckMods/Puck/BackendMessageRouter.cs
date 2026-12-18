using System;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;

public static class BackendMessageRouter
{
	[NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("BackendMessageRouter");

	[NoAutoStaticsCleanup]
	private static readonly Dictionary<string, Action<InMessage>> routes = new Dictionary<string, Action<InMessage>>
	{
		{
			"playerData",
			delegate(InMessage message)
			{
				EventManager.Trigger(new PlayerDataReceived(message.GetData<PlayerDataMessage>()));
			}
		},
		{
			"playerPartyData",
			delegate(InMessage message)
			{
				EventManager.Trigger(new PlayerPartyDataReceived(message.GetData<PlayerPartyDataMessage>()));
			}
		},
		{
			"playerGroupData",
			delegate(InMessage message)
			{
				EventManager.Trigger(new PlayerGroupDataReceived(message.GetData<PlayerGroupDataMessage>()));
			}
		},
		{
			"playerLineupServerData",
			delegate(InMessage message)
			{
				EventManager.Trigger(new PlayerLineupServerDataReceived(message.GetData<PlayerLineupServerDataMessage>()));
			}
		},
		{
			"playerOwnedServersData",
			delegate(InMessage message)
			{
				EventManager.Trigger(new PlayerOwnedServersDataReceived(message.GetData<PlayerOwnedServersDataMessage>()));
			}
		},
		{
			"playerAnnouncement",
			delegate(InMessage message)
			{
				EventManager.Trigger(new PlayerAnnouncementReceived(message.GetData<PlayerAnnouncementMessage>()));
			}
		},
		{
			"serverData",
			delegate(InMessage message)
			{
				EventManager.Trigger(new ServerDataReceived(message.GetData<ServerDataMessage>()));
			}
		},
		{
			"serverItemCatalogData",
			delegate(InMessage message)
			{
				EventManager.Trigger(new ServerItemCatalogDataReceived(message.GetData<ServerItemCatalogDataMessage>()));
			}
		},
		{
			"serverKickPlayer",
			delegate(InMessage message)
			{
				EventManager.Trigger(new ServerKickPlayerReceived(message.GetData<ServerKickPlayerMessage>()));
			}
		},
		{
			"serverMutePlayer",
			delegate(InMessage message)
			{
				EventManager.Trigger(new ServerMutePlayerReceived(message.GetData<ServerMutePlayerMessage>()));
			}
		},
		{
			"serverUnmutePlayer",
			delegate(InMessage message)
			{
				EventManager.Trigger(new ServerUnmutePlayerReceived(message.GetData<ServerUnmutePlayerMessage>()));
			}
		},
		{
			"serverTerminate",
			delegate
			{
				EventManager.Trigger<ServerTerminateReceived>();
			}
		}
	};

	public static void Raise(InMessage message)
	{
		if (routes.TryGetValue(message.MessageName, out var value))
		{
			value(message);
		}
		else
		{
			Logger.Warning("No route for backend message " + message.MessageName);
		}
	}
}
