using System;
using UnityEngine;

// Token: 0x02000365 RID: 869
public class PlayerSpawnCustomizationBuilder : MonoBehaviour
{
	// Token: 0x06001E63 RID: 7779 RVA: 0x000512EF File Offset: 0x0004F4EF
	private void Awake()
	{
		this.eventListener.Subscribe<ApprovedClientConnected>(new Action<ApprovedClientConnected>(this.OnApprovedClientConnected));
	}

	// Token: 0x06001E64 RID: 7780 RVA: 0x00051308 File Offset: 0x0004F508
	private void OnDestroy()
	{
		this.eventListener.Dispose();
	}

	// Token: 0x06001E65 RID: 7781 RVA: 0x00051318 File Offset: 0x0004F518
	private void OnApprovedClientConnected(ApprovedClientConnected message)
	{
		ulong clientId = message.ClientId;
		ConnectionApproval connectionApproval = message.ConnectionApproval;
		ConnectionData connectionData = connectionApproval.ConnectionData;
		PlayerData playerData = connectionApproval.PlayerData;
		PlayerGameState gameState = new PlayerGameState
		{
			Phase = PlayerPhase.TeamSelect,
			Team = PlayerTeam.None,
			Role = PlayerRole.None
		};
		PlayerCustomizationState playerCustomizationState = default(PlayerCustomizationState);
		playerCustomizationState.FlagID = ItemManager.ValidateEquippedItem(connectionData.FlagID, -1, (Item item) => item.IsFlag, playerData);
		playerCustomizationState.HeadgearIDBlueAttacker = ItemManager.ValidateEquippedItem(connectionData.HeadgearIDBlueAttacker, 513, (Item item) => item.IsHeadgear && item.IsAttackerItem, playerData);
		playerCustomizationState.HeadgearIDRedAttacker = ItemManager.ValidateEquippedItem(connectionData.HeadgearIDRedAttacker, 513, (Item item) => item.IsHeadgear && item.IsAttackerItem, playerData);
		playerCustomizationState.HeadgearIDBlueGoalie = ItemManager.ValidateEquippedItem(connectionData.HeadgearIDBlueGoalie, 527, (Item item) => item.IsHeadgear && item.IsGoalieItem, playerData);
		playerCustomizationState.HeadgearIDRedGoalie = ItemManager.ValidateEquippedItem(connectionData.HeadgearIDRedGoalie, 527, (Item item) => item.IsHeadgear && item.IsGoalieItem, playerData);
		playerCustomizationState.MustacheID = ItemManager.ValidateEquippedItem(connectionData.MustacheID, -1, (Item item) => item.IsMustache, playerData);
		playerCustomizationState.BeardID = ItemManager.ValidateEquippedItem(connectionData.BeardID, -1, (Item item) => item.IsBeard, playerData);
		playerCustomizationState.JerseyIDBlueAttacker = ItemManager.ValidateEquippedItem(connectionData.JerseyIDBlueAttacker, 2048, (Item item) => item.IsJersey && item.IsAttackerItem, playerData);
		playerCustomizationState.JerseyIDRedAttacker = ItemManager.ValidateEquippedItem(connectionData.JerseyIDRedAttacker, 2048, (Item item) => item.IsJersey && item.IsAttackerItem, playerData);
		playerCustomizationState.JerseyIDBlueGoalie = ItemManager.ValidateEquippedItem(connectionData.JerseyIDBlueGoalie, 2048, (Item item) => item.IsJersey && item.IsGoalieItem, playerData);
		playerCustomizationState.JerseyIDRedGoalie = ItemManager.ValidateEquippedItem(connectionData.JerseyIDRedGoalie, 2048, (Item item) => item.IsJersey && item.IsGoalieItem, playerData);
		playerCustomizationState.StickSkinIDBlueAttacker = ItemManager.ValidateEquippedItem(connectionData.StickSkinIDBlueAttacker, 2621, (Item item) => item.IsStickSkin && item.IsAttackerItem, playerData);
		playerCustomizationState.StickSkinIDRedAttacker = ItemManager.ValidateEquippedItem(connectionData.StickSkinIDRedAttacker, 2621, (Item item) => item.IsStickSkin && item.IsAttackerItem, playerData);
		playerCustomizationState.StickSkinIDBlueGoalie = ItemManager.ValidateEquippedItem(connectionData.StickSkinIDBlueGoalie, 2621, (Item item) => item.IsStickSkin && item.IsGoalieItem, playerData);
		playerCustomizationState.StickSkinIDRedGoalie = ItemManager.ValidateEquippedItem(connectionData.StickSkinIDRedGoalie, 2621, (Item item) => item.IsStickSkin && item.IsGoalieItem, playerData);
		playerCustomizationState.StickShaftTapeIDBlueAttacker = ItemManager.ValidateEquippedItem(connectionData.StickShaftTapeIDBlueAttacker, -1, (Item item) => item.IsStickShaftTape && item.IsAttackerItem, playerData);
		playerCustomizationState.StickShaftTapeIDRedAttacker = ItemManager.ValidateEquippedItem(connectionData.StickShaftTapeIDRedAttacker, -1, (Item item) => item.IsStickShaftTape && item.IsAttackerItem, playerData);
		playerCustomizationState.StickShaftTapeIDBlueGoalie = ItemManager.ValidateEquippedItem(connectionData.StickShaftTapeIDBlueGoalie, -1, (Item item) => item.IsStickShaftTape && item.IsGoalieItem, playerData);
		playerCustomizationState.StickShaftTapeIDRedGoalie = ItemManager.ValidateEquippedItem(connectionData.StickShaftTapeIDRedGoalie, -1, (Item item) => item.IsStickShaftTape && item.IsGoalieItem, playerData);
		playerCustomizationState.StickBladeTapeIDBlueAttacker = ItemManager.ValidateEquippedItem(connectionData.StickBladeTapeIDBlueAttacker, -1, (Item item) => item.IsStickBladeTape && item.IsAttackerItem, playerData);
		playerCustomizationState.StickBladeTapeIDRedAttacker = ItemManager.ValidateEquippedItem(connectionData.StickBladeTapeIDRedAttacker, -1, (Item item) => item.IsStickBladeTape && item.IsAttackerItem, playerData);
		playerCustomizationState.StickBladeTapeIDBlueGoalie = ItemManager.ValidateEquippedItem(connectionData.StickBladeTapeIDBlueGoalie, -1, (Item item) => item.IsStickBladeTape && item.IsGoalieItem, playerData);
		playerCustomizationState.StickBladeTapeIDRedGoalie = ItemManager.ValidateEquippedItem(connectionData.StickBladeTapeIDRedGoalie, -1, (Item item) => item.IsStickBladeTape && item.IsGoalieItem, playerData);
		PlayerCustomizationState customizationState = playerCustomizationState;
		bool isMuted = ModerationUtils.GetActivePlayerDataMute(playerData) != null;
		EventManager.Trigger<PlayerSpawnRequested>(new PlayerSpawnRequested(clientId, gameState, customizationState, connectionData.Handedness, playerData.steamId, playerData.username, playerData.number, playerData.patreonLevel, playerData.adminLevel, playerData.mmr, connectionData.IsPatreonLevelHidden, connectionData.IsAdminLevelHidden, isMuted, connectionApproval.IsServerAdmin, false, false, null));
	}

	// Token: 0x04000B44 RID: 2884
	private readonly EventListener eventListener = new EventListener();
}
