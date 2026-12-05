using System;
using UnityEngine;

// Token: 0x020002C0 RID: 704
public class LockerRoomStick : MonoBehaviour
{
	// Token: 0x060016D2 RID: 5842 RVA: 0x00037B4A File Offset: 0x00035D4A
	public void SetSkinID(int skinID, PlayerTeam team, PlayerRole role)
	{
		((role == PlayerRole.Goalie) ? this.goalieStickMesh : this.attackerStickMesh).SetSkinID(skinID, team);
	}

	// Token: 0x060016D3 RID: 5843 RVA: 0x00037B65 File Offset: 0x00035D65
	public void SetShaftTapeID(int shaftTapeID, PlayerRole role)
	{
		((role == PlayerRole.Goalie) ? this.goalieStickMesh : this.attackerStickMesh).SetShaftTapeID(shaftTapeID);
	}

	// Token: 0x060016D4 RID: 5844 RVA: 0x00037B7F File Offset: 0x00035D7F
	public void SetBladeTapeID(int bladeTapeID, PlayerRole role)
	{
		((role == PlayerRole.Goalie) ? this.goalieStickMesh : this.attackerStickMesh).SetBladeTapeID(bladeTapeID);
	}

	// Token: 0x060016D5 RID: 5845 RVA: 0x00037B99 File Offset: 0x00035D99
	private void ShowRoleStick(PlayerRole role)
	{
		this.attackerStickMesh.gameObject.SetActive(role == PlayerRole.Attacker);
		this.goalieStickMesh.gameObject.SetActive(role == PlayerRole.Goalie);
	}

	// Token: 0x060016D6 RID: 5846 RVA: 0x00037BC4 File Offset: 0x00035DC4
	private void Awake()
	{
		this.eventListener.Subscribe<TeamChanged>(new Action<TeamChanged>(this.OnTeamChanged));
		this.eventListener.Subscribe<RoleChanged>(new Action<RoleChanged>(this.OnRoleChanged));
		this.eventListener.Subscribe<StickSkinIDChanged>(new Action<StickSkinIDChanged>(this.OnStickSkinIDChanged));
		this.eventListener.Subscribe<StickShaftTapeIDChanged>(new Action<StickShaftTapeIDChanged>(this.OnStickShaftTapeIDChanged));
		this.eventListener.Subscribe<StickBladeTapeIDChanged>(new Action<StickBladeTapeIDChanged>(this.OnStickBladeTapeIDChanged));
		this.eventListener.Subscribe<AppearancePreviewChanged>(new Action<AppearancePreviewChanged>(this.OnAppearancePreviewChanged));
	}

	// Token: 0x060016D7 RID: 5847 RVA: 0x00037C5B File Offset: 0x00035E5B
	private void Start()
	{
		this.ApplySettings();
	}

	// Token: 0x060016D8 RID: 5848 RVA: 0x00037C63 File Offset: 0x00035E63
	private void OnDestroy()
	{
		this.eventListener.Dispose();
	}

	// Token: 0x060016D9 RID: 5849 RVA: 0x00037C70 File Offset: 0x00035E70
	private void ApplySettings()
	{
		int shownItemId = AppearanceUtils.GetShownItemId(AppearanceSubcategory.StickSkins);
		int shownItemId2 = AppearanceUtils.GetShownItemId(AppearanceSubcategory.StickShaftTapes);
		int shownItemId3 = AppearanceUtils.GetShownItemId(AppearanceSubcategory.StickBladeTapes);
		this.ShowRoleStick(SettingsManager.Role);
		this.SetSkinID(shownItemId, SettingsManager.Team, SettingsManager.Role);
		this.SetShaftTapeID(shownItemId2, SettingsManager.Role);
		this.SetBladeTapeID(shownItemId3, SettingsManager.Role);
	}

	// Token: 0x060016DA RID: 5850 RVA: 0x00037C5B File Offset: 0x00035E5B
	private void OnTeamChanged(TeamChanged message)
	{
		this.ApplySettings();
	}

	// Token: 0x060016DB RID: 5851 RVA: 0x00037C5B File Offset: 0x00035E5B
	private void OnRoleChanged(RoleChanged message)
	{
		this.ApplySettings();
	}

	// Token: 0x060016DC RID: 5852 RVA: 0x00037C5B File Offset: 0x00035E5B
	private void OnStickSkinIDChanged(StickSkinIDChanged message)
	{
		this.ApplySettings();
	}

	// Token: 0x060016DD RID: 5853 RVA: 0x00037C5B File Offset: 0x00035E5B
	private void OnStickShaftTapeIDChanged(StickShaftTapeIDChanged message)
	{
		this.ApplySettings();
	}

	// Token: 0x060016DE RID: 5854 RVA: 0x00037C5B File Offset: 0x00035E5B
	private void OnStickBladeTapeIDChanged(StickBladeTapeIDChanged message)
	{
		this.ApplySettings();
	}

	// Token: 0x060016DF RID: 5855 RVA: 0x00037C5B File Offset: 0x00035E5B
	private void OnAppearancePreviewChanged(AppearancePreviewChanged message)
	{
		this.ApplySettings();
	}

	// Token: 0x0400087E RID: 2174
	private readonly EventListener eventListener = new EventListener();

	// Token: 0x0400087F RID: 2175
	[Header("References")]
	[SerializeField]
	private StickMesh attackerStickMesh;

	// Token: 0x04000880 RID: 2176
	[SerializeField]
	private StickMesh goalieStickMesh;
}
