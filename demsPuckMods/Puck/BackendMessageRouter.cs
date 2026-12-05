using System;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;

// Token: 0x0200010A RID: 266
public static class BackendMessageRouter
{
	// Token: 0x06000983 RID: 2435 RVA: 0x00014F4C File Offset: 0x0001314C
	public static void Raise(InMessage message)
	{
		Action<InMessage> action;
		if (BackendMessageRouter.routes.TryGetValue(message.MessageName, out action))
		{
			action(message);
			return;
		}
		BackendMessageRouter.Logger.Warning("No route for backend message " + message.MessageName);
	}

	// Token: 0x0400032A RID: 810
	[NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("BackendMessageRouter");

	// Token: 0x0400032B RID: 811
	[NoAutoStaticsCleanup]
	private static readonly Dictionary<string, Action<InMessage>> routes = new Dictionary<string, Action<InMessage>>
	{
		{
			"playerData",
			delegate(InMessage message)
			{
				EventManager.Trigger<PlayerDataReceived>(new PlayerDataReceived(message.GetData<PlayerDataMessage>()));
			}
		},
		{
			"playerPartyData",
			delegate(InMessage message)
			{
				EventManager.Trigger<PlayerPartyDataReceived>(new PlayerPartyDataReceived(message.GetData<PlayerPartyDataMessage>()));
			}
		},
		{
			"playerGroupData",
			delegate(InMessage message)
			{
				EventManager.Trigger<PlayerGroupDataReceived>(new PlayerGroupDataReceived(message.GetData<PlayerGroupDataMessage>()));
			}
		},
		{
			"playerLineupServerData",
			delegate(InMessage message)
			{
				EventManager.Trigger<PlayerLineupServerDataReceived>(new PlayerLineupServerDataReceived(message.GetData<PlayerLineupServerDataMessage>()));
			}
		},
		{
			"playerOwnedServersData",
			delegate(InMessage message)
			{
				EventManager.Trigger<PlayerOwnedServersDataReceived>(new PlayerOwnedServersDataReceived(message.GetData<PlayerOwnedServersDataMessage>()));
			}
		},
		{
			"playerAnnouncement",
			delegate(InMessage message)
			{
				EventManager.Trigger<PlayerAnnouncementReceived>(new PlayerAnnouncementReceived(message.GetData<PlayerAnnouncementMessage>()));
			}
		},
		{
			"serverData",
			delegate(InMessage message)
			{
				EventManager.Trigger<ServerDataReceived>(new ServerDataReceived(message.GetData<ServerDataMessage>()));
			}
		},
		{
			"serverKickPlayer",
			delegate(InMessage message)
			{
				EventManager.Trigger<ServerKickPlayerReceived>(new ServerKickPlayerReceived(message.GetData<ServerKickPlayerMessage>()));
			}
		},
		{
			"serverMutePlayer",
			delegate(InMessage message)
			{
				EventManager.Trigger<ServerMutePlayerReceived>(new ServerMutePlayerReceived(message.GetData<ServerMutePlayerMessage>()));
			}
		},
		{
			"serverUnmutePlayer",
			delegate(InMessage message)
			{
				EventManager.Trigger<ServerUnmutePlayerReceived>(new ServerUnmutePlayerReceived(message.GetData<ServerUnmutePlayerMessage>()));
			}
		},
		{
			"serverTerminate",
			delegate(InMessage message)
			{
				EventManager.Trigger<ServerTerminateReceived>();
			}
		}
	};
}
