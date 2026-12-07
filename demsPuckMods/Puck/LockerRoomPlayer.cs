using AYellowpaper.SerializedCollections;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public class LockerRoomPlayer : MonoBehaviour
{
	private readonly EventListener eventListener = new EventListener();

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("LockerRoomPlayer");

	[Header("Settings")]
	[SerializeField]
	private float rotationSpeed = 10f;

	[SerializeField]
	private float rotationSmoothing = 0.1f;

	[SerializeField]
	private SerializedDictionary<string, Vector3> rotationPresets = new SerializedDictionary<string, Vector3>();

	[SerializeField]
	private string defaultRotationPreset = "front";

	[Header("References")]
	[SerializeField]
	private PlayerMesh playerMesh;

	[HideInInspector]
	public bool AllowRotation;

	[HideInInspector]
	public bool IsRotating;

	private Vector2 lastPointerPosition = Vector2.zero;

	private Vector3 initialRotation;

	private Vector3 targetRotation;

	private Vector3 lookAtPosition;

	private void Awake()
	{
		eventListener.Subscribe<TeamChanged>(OnTeamChanged);
		eventListener.Subscribe<RoleChanged>(OnRoleChanged);
		eventListener.Subscribe<FlagIDChanged>(OnFlagIDChanged);
		eventListener.Subscribe<HeadgearIDChanged>(OnHeadgearIDChanged);
		eventListener.Subscribe<MustacheIDChanged>(OnMustacheIDChanged);
		eventListener.Subscribe<BeardIDChanged>(OnBeardIDChanged);
		eventListener.Subscribe<JerseyIDChanged>(OnJerseyIDChanged);
		eventListener.Subscribe<AppearancePreviewChanged>(OnAppearancePreviewChanged);
		eventListener.Subscribe<UINavigationChanged>(OnUINavigationChanged);
		eventListener.Subscribe<PlayerDataChanged>(OnPlayerDataChanged);
		eventListener.Subscribe<HideMyIdentityChanged>(OnHideMyIdentityChanged);
		initialRotation = base.transform.rotation.eulerAngles;
		targetRotation = initialRotation;
	}

	private void Start()
	{
		ApplySettings();
		SetRotationFromPreset(defaultRotationPreset);
	}

	private void Update()
	{
		Vector2 vector = InputManager.PointAction.ReadValue<Vector2>();
		if (AllowRotation)
		{
			if (InputManager.ClickAction.WasPressedThisFrame() && !GlobalStateManager.IsMouseOverUI)
			{
				IsRotating = true;
				lastPointerPosition = vector;
			}
			else if (InputManager.ClickAction.WasReleasedThisFrame())
			{
				IsRotating = false;
			}
			if (IsRotating)
			{
				Vector2 vector2 = vector - lastPointerPosition;
				lastPointerPosition = vector;
				if (IsRotating)
				{
					targetRotation.y += vector2.x * rotationSpeed * Time.deltaTime;
				}
			}
		}
		Quaternion b = Quaternion.Euler(targetRotation);
		base.transform.rotation = Quaternion.Slerp(base.transform.rotation, b, Time.deltaTime / rotationSmoothing);
		BaseCamera activeCamera = CameraManager.GetActiveCamera();
		if ((bool)activeCamera)
		{
			Plane plane = new Plane(activeCamera.transform.forward, activeCamera.transform.position + activeCamera.transform.forward);
			Ray ray = activeCamera.UnityCamera.ScreenPointToRay(vector);
			if (plane.Raycast(ray, out var enter))
			{
				Vector3 point = ray.GetPoint(enter);
				Vector3 vector3 = activeCamera.transform.InverseTransformPoint(point);
				vector3.x *= Vector3.Dot(base.transform.forward, activeCamera.transform.forward);
				vector3.y += 0.5f;
				vector3.z *= 2f;
				Vector3 vector4 = base.transform.position + base.transform.right * vector3.x + base.transform.up * vector3.y + base.transform.forward * vector3.z;
				lookAtPosition = vector4;
			}
		}
		playerMesh.LookAt(lookAtPosition, Time.deltaTime);
	}

	private void SetRotationFromPreset(string name)
	{
		if (!rotationPresets.ContainsKey(name))
		{
			Logger.Error("Rotation preset " + name + " does not exist");
		}
		else
		{
			targetRotation = rotationPresets[name];
		}
	}

	private void OnDrawGizmos()
	{
		Gizmos.color = Color.black;
		Gizmos.DrawSphere(lookAtPosition, 0.05f);
	}

	private void OnDestroy()
	{
		eventListener.Dispose();
	}

	private void ApplySettings()
	{
		int shownItemId = AppearanceUtils.GetShownItemId(AppearanceSubcategory.Flags);
		int shownItemId2 = AppearanceUtils.GetShownItemId(AppearanceSubcategory.Headgear);
		int shownItemId3 = AppearanceUtils.GetShownItemId(AppearanceSubcategory.Mustaches);
		int shownItemId4 = AppearanceUtils.GetShownItemId(AppearanceSubcategory.Beards);
		int shownItemId5 = AppearanceUtils.GetShownItemId(AppearanceSubcategory.Jerseys);
		if (SettingsManager.HideMyIdentity)
		{
			playerMesh.SetUsername("PLAYER");
			playerMesh.SetNumber(1.ToString());
		}
		else if (GlobalStateManager.PlayerState.PlayerData != null)
		{
			playerMesh.SetUsername(GlobalStateManager.PlayerState.PlayerData.username);
			playerMesh.SetNumber(GlobalStateManager.PlayerState.PlayerData.number.ToString());
		}
		playerMesh.SetLegPadsActive(SettingsManager.Role == PlayerRole.Goalie);
		playerMesh.SetFlagID(shownItemId);
		playerMesh.SetHeadgearID(shownItemId2, SettingsManager.Role);
		playerMesh.SetMustacheID(shownItemId3);
		playerMesh.SetBeardID(shownItemId4);
		playerMesh.SetJerseyID(shownItemId5, SettingsManager.Team);
	}

	private void OnTeamChanged(TeamChanged message)
	{
		ApplySettings();
	}

	private void OnRoleChanged(RoleChanged message)
	{
		ApplySettings();
	}

	private void OnFlagIDChanged(FlagIDChanged message)
	{
		ApplySettings();
	}

	private void OnHeadgearIDChanged(HeadgearIDChanged message)
	{
		ApplySettings();
	}

	private void OnMustacheIDChanged(MustacheIDChanged message)
	{
		ApplySettings();
	}

	private void OnBeardIDChanged(BeardIDChanged message)
	{
		ApplySettings();
	}

	private void OnJerseyIDChanged(JerseyIDChanged message)
	{
		ApplySettings();
	}

	private void OnAppearancePreviewChanged(AppearancePreviewChanged message)
	{
		ApplySettings();
	}

	private void OnUINavigationChanged(UINavigationChanged message)
	{
		UIScreen screen = message.OldUINavigation.Screen;
		UIScreen screen2 = message.NewUINavigation.Screen;
		if (screen != screen2 && (AllowsRotation(screen) || AllowsRotation(screen2)))
		{
			AllowRotation = AllowsRotation(screen2);
			SetRotationFromPreset((screen2 == UIScreen.Identity) ? "back" : "front");
		}
	}

	private static bool AllowsRotation(UIScreen screen)
	{
		if ((uint)(screen - 6) <= 1u)
		{
			return true;
		}
		return false;
	}

	private void OnPlayerDataChanged(PlayerDataChanged message)
	{
		if (message.NewPlayerData != null)
		{
			ApplySettings();
		}
	}

	private void OnHideMyIdentityChanged(HideMyIdentityChanged message)
	{
		ApplySettings();
	}
}
