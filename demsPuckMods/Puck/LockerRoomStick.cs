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
		ShowRoleStick(SettingsManager.Role);
		ApplySkin();
		ApplyShaftTape();
		ApplyBladeTape();
	}

	private void ApplySkin()
	{
		int shownItemId = AppearanceUtils.GetShownItemId(AppearanceSubcategory.StickSkins);
		SetSkinID(shownItemId, SettingsManager.Team, SettingsManager.Role);
	}

	private void ApplyShaftTape()
	{
		int shownItemId = AppearanceUtils.GetShownItemId(AppearanceSubcategory.StickShaftTapes);
		SetShaftTapeID(shownItemId, SettingsManager.Role);
	}

	private void ApplyBladeTape()
	{
		int shownItemId = AppearanceUtils.GetShownItemId(AppearanceSubcategory.StickBladeTapes);
		SetBladeTapeID(shownItemId, SettingsManager.Role);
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
		ApplySkin();
	}

	private void OnStickShaftTapeIDChanged(StickShaftTapeIDChanged message)
	{
		ApplyShaftTape();
	}

	private void OnStickBladeTapeIDChanged(StickBladeTapeIDChanged message)
	{
		ApplyBladeTape();
	}

	private void OnAppearancePreviewChanged(AppearancePreviewChanged message)
	{
		ApplySettings();
	}
}
