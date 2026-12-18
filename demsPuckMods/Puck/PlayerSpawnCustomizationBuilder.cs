using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public class PlayerSpawnCustomizationBuilder : MonoBehaviour
{
	[NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("PlayerSpawnCustomizationBuilder");

	private readonly EventListener eventListener = new EventListener();

	private void Awake()
	{
		eventListener.Subscribe<ApprovedClientConnected>(OnApprovedClientConnected);
	}

	private void OnDestroy()
	{
		eventListener.Dispose();
	}

	private void OnApprovedClientConnected(ApprovedClientConnected message)
	{
		ulong clientId = message.ClientId;
		ConnectionApproval connectionApproval = message.ConnectionApproval;
		ConnectionData connectionData = connectionApproval.ConnectionData;
		PlayerData playerData = connectionApproval.PlayerData;
		if (!ItemManager.HasServerItems)
		{
			Logger.Warning("No item catalog when player " + playerData.steamId + " spawned, using the default items");
		}
		EventManager.Trigger(new PlayerSpawnRequested(GameState: new PlayerGameState
		{
			Phase = PlayerPhase.TeamSelect,
			Team = PlayerTeam.None,
			Role = PlayerRole.None
		}, CustomizationState: new PlayerCustomizationState
		{
			FlagID = ItemManager.ValidateEquippedItem(connectionData.FlagID, -1, (Item item) => ItemUtils.IsForSubcategory(item, AppearanceSubcategory.Flags), playerData),
			HeadgearIDBlueAttacker = ItemManager.ValidateEquippedItem(connectionData.HeadgearIDBlueAttacker, 513, (Item item) => ItemUtils.IsForSubcategory(item, AppearanceSubcategory.Headgear) && item.IsAttackerItem, playerData),
			HeadgearIDRedAttacker = ItemManager.ValidateEquippedItem(connectionData.HeadgearIDRedAttacker, 513, (Item item) => ItemUtils.IsForSubcategory(item, AppearanceSubcategory.Headgear) && item.IsAttackerItem, playerData),
			HeadgearIDBlueGoalie = ItemManager.ValidateEquippedItem(connectionData.HeadgearIDBlueGoalie, 527, (Item item) => ItemUtils.IsForSubcategory(item, AppearanceSubcategory.Headgear) && item.IsGoalieItem, playerData),
			HeadgearIDRedGoalie = ItemManager.ValidateEquippedItem(connectionData.HeadgearIDRedGoalie, 527, (Item item) => ItemUtils.IsForSubcategory(item, AppearanceSubcategory.Headgear) && item.IsGoalieItem, playerData),
			MustacheID = ItemManager.ValidateEquippedItem(connectionData.MustacheID, -1, (Item item) => ItemUtils.IsForSubcategory(item, AppearanceSubcategory.Mustaches), playerData),
			BeardID = ItemManager.ValidateEquippedItem(connectionData.BeardID, -1, (Item item) => ItemUtils.IsForSubcategory(item, AppearanceSubcategory.Beards), playerData),
			JerseyIDBlueAttacker = ItemManager.ValidateEquippedItem(connectionData.JerseyIDBlueAttacker, 2048, (Item item) => ItemUtils.IsForSubcategory(item, AppearanceSubcategory.Jerseys) && item.IsAttackerItem, playerData),
			JerseyIDRedAttacker = ItemManager.ValidateEquippedItem(connectionData.JerseyIDRedAttacker, 2048, (Item item) => ItemUtils.IsForSubcategory(item, AppearanceSubcategory.Jerseys) && item.IsAttackerItem, playerData),
			JerseyIDBlueGoalie = ItemManager.ValidateEquippedItem(connectionData.JerseyIDBlueGoalie, 2048, (Item item) => ItemUtils.IsForSubcategory(item, AppearanceSubcategory.Jerseys) && item.IsGoalieItem, playerData),
			JerseyIDRedGoalie = ItemManager.ValidateEquippedItem(connectionData.JerseyIDRedGoalie, 2048, (Item item) => ItemUtils.IsForSubcategory(item, AppearanceSubcategory.Jerseys) && item.IsGoalieItem, playerData),
			StickSkinIDBlueAttacker = ItemManager.ValidateEquippedItem(connectionData.StickSkinIDBlueAttacker, 2621, (Item item) => ItemUtils.IsForSubcategory(item, AppearanceSubcategory.StickSkins) && item.IsAttackerItem, playerData),
			StickSkinIDRedAttacker = ItemManager.ValidateEquippedItem(connectionData.StickSkinIDRedAttacker, 2621, (Item item) => ItemUtils.IsForSubcategory(item, AppearanceSubcategory.StickSkins) && item.IsAttackerItem, playerData),
			StickSkinIDBlueGoalie = ItemManager.ValidateEquippedItem(connectionData.StickSkinIDBlueGoalie, 2621, (Item item) => ItemUtils.IsForSubcategory(item, AppearanceSubcategory.StickSkins) && item.IsGoalieItem, playerData),
			StickSkinIDRedGoalie = ItemManager.ValidateEquippedItem(connectionData.StickSkinIDRedGoalie, 2621, (Item item) => ItemUtils.IsForSubcategory(item, AppearanceSubcategory.StickSkins) && item.IsGoalieItem, playerData),
			StickShaftTapeIDBlueAttacker = ItemManager.ValidateEquippedItem(connectionData.StickShaftTapeIDBlueAttacker, -1, (Item item) => ItemUtils.IsForSubcategory(item, AppearanceSubcategory.StickShaftTapes) && item.IsAttackerItem, playerData),
			StickShaftTapeIDRedAttacker = ItemManager.ValidateEquippedItem(connectionData.StickShaftTapeIDRedAttacker, -1, (Item item) => ItemUtils.IsForSubcategory(item, AppearanceSubcategory.StickShaftTapes) && item.IsAttackerItem, playerData),
			StickShaftTapeIDBlueGoalie = ItemManager.ValidateEquippedItem(connectionData.StickShaftTapeIDBlueGoalie, -1, (Item item) => ItemUtils.IsForSubcategory(item, AppearanceSubcategory.StickShaftTapes) && item.IsGoalieItem, playerData),
			StickShaftTapeIDRedGoalie = ItemManager.ValidateEquippedItem(connectionData.StickShaftTapeIDRedGoalie, -1, (Item item) => ItemUtils.IsForSubcategory(item, AppearanceSubcategory.StickShaftTapes) && item.IsGoalieItem, playerData),
			StickBladeTapeIDBlueAttacker = ItemManager.ValidateEquippedItem(connectionData.StickBladeTapeIDBlueAttacker, -1, (Item item) => ItemUtils.IsForSubcategory(item, AppearanceSubcategory.StickBladeTapes) && item.IsAttackerItem, playerData),
			StickBladeTapeIDRedAttacker = ItemManager.ValidateEquippedItem(connectionData.StickBladeTapeIDRedAttacker, -1, (Item item) => ItemUtils.IsForSubcategory(item, AppearanceSubcategory.StickBladeTapes) && item.IsAttackerItem, playerData),
			StickBladeTapeIDBlueGoalie = ItemManager.ValidateEquippedItem(connectionData.StickBladeTapeIDBlueGoalie, -1, (Item item) => ItemUtils.IsForSubcategory(item, AppearanceSubcategory.StickBladeTapes) && item.IsGoalieItem, playerData),
			StickBladeTapeIDRedGoalie = ItemManager.ValidateEquippedItem(connectionData.StickBladeTapeIDRedGoalie, -1, (Item item) => ItemUtils.IsForSubcategory(item, AppearanceSubcategory.StickBladeTapes) && item.IsGoalieItem, playerData)
		}, IsMuted: ModerationUtils.GetActivePlayerDataMute(playerData) != null, ClientId: clientId, Handedness: connectionData.Handedness, SteamId: playerData.steamId, Username: playerData.username, Number: playerData.number, SupporterLevel: playerData.supporterLevel, AdminLevel: playerData.adminLevel, Mmr: playerData.mmr, IsSupporterLevelHidden: connectionData.IsSupporterLevelHidden, IsAdminLevelHidden: connectionData.IsAdminLevelHidden, IsServerAdmin: connectionApproval.IsServerAdmin));
	}
}
