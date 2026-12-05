using System;
using AYellowpaper.SerializedCollections;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

// Token: 0x020002BF RID: 703
public class LockerRoomPlayer : MonoBehaviour
{
	// Token: 0x060016BD RID: 5821 RVA: 0x00037580 File Offset: 0x00035780
	private void Awake()
	{
		this.eventListener.Subscribe<TeamChanged>(new Action<TeamChanged>(this.OnTeamChanged));
		this.eventListener.Subscribe<RoleChanged>(new Action<RoleChanged>(this.OnRoleChanged));
		this.eventListener.Subscribe<FlagIDChanged>(new Action<FlagIDChanged>(this.OnFlagIDChanged));
		this.eventListener.Subscribe<HeadgearIDChanged>(new Action<HeadgearIDChanged>(this.OnHeadgearIDChanged));
		this.eventListener.Subscribe<MustacheIDChanged>(new Action<MustacheIDChanged>(this.OnMustacheIDChanged));
		this.eventListener.Subscribe<BeardIDChanged>(new Action<BeardIDChanged>(this.OnBeardIDChanged));
		this.eventListener.Subscribe<JerseyIDChanged>(new Action<JerseyIDChanged>(this.OnJerseyIDChanged));
		this.eventListener.Subscribe<AppearancePreviewChanged>(new Action<AppearancePreviewChanged>(this.OnAppearancePreviewChanged));
		this.eventListener.Subscribe<UINavigationChanged>(new Action<UINavigationChanged>(this.OnUINavigationChanged));
		this.eventListener.Subscribe<PlayerDataChanged>(new Action<PlayerDataChanged>(this.OnPlayerDataChanged));
		this.eventListener.Subscribe<HideMyIdentityChanged>(new Action<HideMyIdentityChanged>(this.OnHideMyIdentityChanged));
		this.initialRotation = base.transform.rotation.eulerAngles;
		this.targetRotation = this.initialRotation;
	}

	// Token: 0x060016BE RID: 5822 RVA: 0x000376AF File Offset: 0x000358AF
	private void Start()
	{
		this.ApplySettings();
		this.SetRotationFromPreset(this.defaultRotationPreset);
	}

	// Token: 0x060016BF RID: 5823 RVA: 0x000376C4 File Offset: 0x000358C4
	private void Update()
	{
		Vector2 vector = InputManager.PointAction.ReadValue<Vector2>();
		if (this.AllowRotation)
		{
			if (InputManager.ClickAction.WasPressedThisFrame() && !GlobalStateManager.IsMouseOverUI)
			{
				this.IsRotating = true;
				this.lastPointerPosition = vector;
			}
			else if (InputManager.ClickAction.WasReleasedThisFrame())
			{
				this.IsRotating = false;
			}
			if (this.IsRotating)
			{
				Vector2 vector2 = vector - this.lastPointerPosition;
				this.lastPointerPosition = vector;
				if (this.IsRotating)
				{
					this.targetRotation.y = this.targetRotation.y + vector2.x * this.rotationSpeed * Time.deltaTime;
				}
			}
		}
		Quaternion b = Quaternion.Euler(this.targetRotation);
		base.transform.rotation = Quaternion.Slerp(base.transform.rotation, b, Time.deltaTime / this.rotationSmoothing);
		BaseCamera activeCamera = CameraManager.GetActiveCamera();
		if (activeCamera)
		{
			Plane plane = new Plane(activeCamera.transform.forward, activeCamera.transform.position + activeCamera.transform.forward);
			Ray ray = activeCamera.UnityCamera.ScreenPointToRay(vector);
			float distance;
			if (plane.Raycast(ray, out distance))
			{
				Vector3 point = ray.GetPoint(distance);
				Vector3 vector3 = activeCamera.transform.InverseTransformPoint(point);
				vector3.x *= Vector3.Dot(base.transform.forward, activeCamera.transform.forward);
				vector3.y += 0.5f;
				vector3.z *= 2f;
				Vector3 vector4 = base.transform.position + base.transform.right * vector3.x + base.transform.up * vector3.y + base.transform.forward * vector3.z;
				this.lookAtPosition = vector4;
			}
		}
		this.playerMesh.LookAt(this.lookAtPosition, Time.deltaTime, true, true);
	}

	// Token: 0x060016C0 RID: 5824 RVA: 0x000378D6 File Offset: 0x00035AD6
	private void SetRotationFromPreset(string name)
	{
		if (!this.rotationPresets.ContainsKey(name))
		{
			LockerRoomPlayer.Logger.Error("Rotation preset " + name + " does not exist");
			return;
		}
		this.targetRotation = this.rotationPresets[name];
	}

	// Token: 0x060016C1 RID: 5825 RVA: 0x00037913 File Offset: 0x00035B13
	private void OnDrawGizmos()
	{
		Gizmos.color = Color.black;
		Gizmos.DrawSphere(this.lookAtPosition, 0.05f);
	}

	// Token: 0x060016C2 RID: 5826 RVA: 0x0003792F File Offset: 0x00035B2F
	private void OnDestroy()
	{
		this.eventListener.Dispose();
	}

	// Token: 0x060016C3 RID: 5827 RVA: 0x0003793C File Offset: 0x00035B3C
	private void ApplySettings()
	{
		int shownItemId = AppearanceUtils.GetShownItemId(AppearanceSubcategory.Flags);
		int shownItemId2 = AppearanceUtils.GetShownItemId(AppearanceSubcategory.Headgear);
		int shownItemId3 = AppearanceUtils.GetShownItemId(AppearanceSubcategory.Mustaches);
		int shownItemId4 = AppearanceUtils.GetShownItemId(AppearanceSubcategory.Beards);
		int shownItemId5 = AppearanceUtils.GetShownItemId(AppearanceSubcategory.Jerseys);
		if (SettingsManager.HideMyIdentity)
		{
			this.playerMesh.SetUsername("PLAYER");
			this.playerMesh.SetNumber(1.ToString());
		}
		else if (GlobalStateManager.PlayerState.PlayerData != null)
		{
			this.playerMesh.SetUsername(GlobalStateManager.PlayerState.PlayerData.username);
			this.playerMesh.SetNumber(GlobalStateManager.PlayerState.PlayerData.number.ToString());
		}
		this.playerMesh.SetLegPadsActive(SettingsManager.Role == PlayerRole.Goalie);
		this.playerMesh.SetFlagID(shownItemId);
		this.playerMesh.SetHeadgearID(shownItemId2, SettingsManager.Role);
		this.playerMesh.SetMustacheID(shownItemId3);
		this.playerMesh.SetBeardID(shownItemId4);
		this.playerMesh.SetJerseyID(shownItemId5, SettingsManager.Team);
	}

	// Token: 0x060016C4 RID: 5828 RVA: 0x00037A4A File Offset: 0x00035C4A
	private void OnTeamChanged(TeamChanged message)
	{
		this.ApplySettings();
	}

	// Token: 0x060016C5 RID: 5829 RVA: 0x00037A4A File Offset: 0x00035C4A
	private void OnRoleChanged(RoleChanged message)
	{
		this.ApplySettings();
	}

	// Token: 0x060016C6 RID: 5830 RVA: 0x00037A4A File Offset: 0x00035C4A
	private void OnFlagIDChanged(FlagIDChanged message)
	{
		this.ApplySettings();
	}

	// Token: 0x060016C7 RID: 5831 RVA: 0x00037A4A File Offset: 0x00035C4A
	private void OnHeadgearIDChanged(HeadgearIDChanged message)
	{
		this.ApplySettings();
	}

	// Token: 0x060016C8 RID: 5832 RVA: 0x00037A4A File Offset: 0x00035C4A
	private void OnMustacheIDChanged(MustacheIDChanged message)
	{
		this.ApplySettings();
	}

	// Token: 0x060016C9 RID: 5833 RVA: 0x00037A4A File Offset: 0x00035C4A
	private void OnBeardIDChanged(BeardIDChanged message)
	{
		this.ApplySettings();
	}

	// Token: 0x060016CA RID: 5834 RVA: 0x00037A4A File Offset: 0x00035C4A
	private void OnJerseyIDChanged(JerseyIDChanged message)
	{
		this.ApplySettings();
	}

	// Token: 0x060016CB RID: 5835 RVA: 0x00037A4A File Offset: 0x00035C4A
	private void OnAppearancePreviewChanged(AppearancePreviewChanged message)
	{
		this.ApplySettings();
	}

	// Token: 0x060016CC RID: 5836 RVA: 0x00037A54 File Offset: 0x00035C54
	private void OnUINavigationChanged(UINavigationChanged message)
	{
		UIScreen screen = message.OldUINavigation.Screen;
		UIScreen screen2 = message.NewUINavigation.Screen;
		if (screen == screen2 || (!LockerRoomPlayer.AllowsRotation(screen) && !LockerRoomPlayer.AllowsRotation(screen2)))
		{
			return;
		}
		this.AllowRotation = LockerRoomPlayer.AllowsRotation(screen2);
		this.SetRotationFromPreset((screen2 == UIScreen.Identity) ? "back" : "front");
	}

	// Token: 0x060016CD RID: 5837 RVA: 0x00037AB8 File Offset: 0x00035CB8
	private static bool AllowsRotation(UIScreen screen)
	{
		return screen - UIScreen.Identity <= 1;
	}

	// Token: 0x060016CE RID: 5838 RVA: 0x00037AD2 File Offset: 0x00035CD2
	private void OnPlayerDataChanged(PlayerDataChanged message)
	{
		if (message.NewPlayerData == null)
		{
			return;
		}
		this.ApplySettings();
	}

	// Token: 0x060016CF RID: 5839 RVA: 0x00037A4A File Offset: 0x00035C4A
	private void OnHideMyIdentityChanged(HideMyIdentityChanged message)
	{
		this.ApplySettings();
	}

	// Token: 0x04000871 RID: 2161
	private readonly EventListener eventListener = new EventListener();

	// Token: 0x04000872 RID: 2162
	[NoAutoStaticsCleanup]
	private static readonly global::Logger Logger = new global::Logger("LockerRoomPlayer");

	// Token: 0x04000873 RID: 2163
	[Header("Settings")]
	[SerializeField]
	private float rotationSpeed = 10f;

	// Token: 0x04000874 RID: 2164
	[SerializeField]
	private float rotationSmoothing = 0.1f;

	// Token: 0x04000875 RID: 2165
	[SerializeField]
	private SerializedDictionary<string, Vector3> rotationPresets = new SerializedDictionary<string, Vector3>();

	// Token: 0x04000876 RID: 2166
	[SerializeField]
	private string defaultRotationPreset = "front";

	// Token: 0x04000877 RID: 2167
	[Header("References")]
	[SerializeField]
	private PlayerMesh playerMesh;

	// Token: 0x04000878 RID: 2168
	[HideInInspector]
	public bool AllowRotation;

	// Token: 0x04000879 RID: 2169
	[HideInInspector]
	public bool IsRotating;

	// Token: 0x0400087A RID: 2170
	private Vector2 lastPointerPosition = Vector2.zero;

	// Token: 0x0400087B RID: 2171
	private Vector3 initialRotation;

	// Token: 0x0400087C RID: 2172
	private Vector3 targetRotation;

	// Token: 0x0400087D RID: 2173
	private Vector3 lookAtPosition;
}
