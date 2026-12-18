using System;
using System.Linq;
using Unity.Scripting.LifecycleManagement;

public static class NewItemRevealer
{
	[NoAutoStaticsCleanup]
	private static readonly EventListener eventListener = new EventListener();

	public static void Initialize()
	{
		eventListener.Subscribe<PlayerDataChanged>(OnPlayerDataChanged);
	}

	public static void Dispose()
	{
		eventListener.Dispose();
	}

	private static void OnPlayerDataChanged(PlayerDataChanged message)
	{
		if (message.OldPlayerData == null || message.NewPlayerData == null)
		{
			return;
		}
		PlayerItem[] oldItems = message.OldPlayerData.items ?? Array.Empty<PlayerItem>();
		int[] array = (from playerItem in message.NewPlayerData.items ?? Array.Empty<PlayerItem>()
			where !Array.Exists(oldItems, (PlayerItem oldItem) => oldItem.id == playerItem.id)
			select playerItem.itemId).ToArray();
		if (array.Length != 0)
		{
			EventManager.Trigger(new ItemRevealRequested(array));
		}
	}
}
