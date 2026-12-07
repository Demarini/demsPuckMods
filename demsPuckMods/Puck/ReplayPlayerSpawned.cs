using Unity.Collections;

public struct ReplayPlayerSpawned
{
	public ulong OwnerClientId;

	public PlayerGameState GameState;

	public PlayerCustomizationState CustomizationState;

	public PlayerHandedness Handedness;

	public FixedString32Bytes SteamId;

	public FixedString32Bytes Username;

	public int Number;

	public int SupporterLevel;

	public int AdminLevel;

	public int Mmr;

	public bool IsSupporterLevelHidden;

	public bool IsAdminLevelHidden;

	public bool IsMuted;
}
