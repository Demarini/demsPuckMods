using UnityEngine;

public class LockerRoomStick : MonoBehaviour
{
	private readonly EventListener eventListener = new EventListener();

	[Header("References")]
	[SerializeField]
	private StickMesh attackerStickMesh;

	[SerializeField]
	private StickMesh goalieStickMesh;

	public void SetSkinID(int skinID, PlayerTeam team, PlayerRole role)
	{
		((role == PlayerRole.Goalie) ? goalieStickMesh : attackerStickMesh).SetSkinID(skinID, team);
	}

	public void SetShaftTapeID(int shaftTapeID, PlayerRole role)
	{
		((role == PlayerRole.Goalie) ? goalieStickMesh : attackerStickMesh).SetShaftTapeID(shaftTapeID);
	}

	public void SetBladeTapeID(int bladeTapeID, PlayerRole role)
	{
		((role == PlayerRole.Goalie) ? goalieStickMesh : attackerStickMesh).SetBladeTapeID(bladeTapeID);
	}

	private void ShowRoleStick(PlayerRole role)
	{
		attackerStickMesh.gameObject.SetActive(role == PlayerRole.Attacker);
		goalieStickMesh.gameObject.SetActive(role == PlayerRole.Goalie);
	}

	private void Awake()
	{
		eventListener.Subscribe<TeamChanged>(OnTeamChanged);
		eventListener.Subscribe<RoleChanged>(OnRoleChanged);
		eventListener.Subscribe<StickSkinIDChanged>(OnStickSkinIDChanged);
		eventListener.Subscribe<StickShaftTapeIDChanged>(OnStickShaftTapeIDChanged);
		eventListener.Subscribe<StickBladeTapeIDChanged>(OnStickBladeTapeIDChanged);
		eventListener.Subscribe<AppearancePreviewChanged>(OnAppearancePreviewChanged);
	}

	private void Start()
	{
		ApplySettings();
	}

	private void OnDestroy()
	{
		eventListener.Dispose();
	}

	private void ApplySettings()
	{
		int shownItemId = AppearanceUtils.GetShownItemId(AppearanceSubcategory.StickSkins);
		int shownItemId2 = AppearanceUtils.GetShownItemId(AppearanceSubcategory.StickShaftTapes);
		int shownItemId3 = AppearanceUtils.GetShownItemId(AppearanceSubcategory.StickBladeTapes);
		ShowRoleStick(SettingsManager.Role);
		SetSkinID(shownItemId, SettingsManager.Team, SettingsManager.Role);
		SetShaftTapeID(shownItemId2, SettingsManager.Role);
		SetBladeTapeID(shownItemId3, SettingsManager.Role);
	}

	private void OnTeamChanged(TeamChanged message)
	{
		ApplySettings();
	}

	private void OnRoleChanged(RoleChanged message)
	{
		ApplySettings();
	}

	private void OnStickSkinIDChanged(StickSkinIDChanged message)
	{
		ApplySettings();
	}

	private void OnStickShaftTapeIDChanged(StickShaftTapeIDChanged message)
	{
		ApplySettings();
	}

	private void OnStickBladeTapeIDChanged(StickBladeTapeIDChanged message)
	{
		ApplySettings();
	}

	private void OnAppearancePreviewChanged(AppearancePreviewChanged message)
	{
		ApplySettings();
	}
}
