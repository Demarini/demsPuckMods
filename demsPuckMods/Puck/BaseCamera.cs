using Unity.Netcode;
using UnityEngine;

public class BaseCamera : NetworkBehaviour
{
	private readonly EventListener eventListener = new EventListener();

	[Header("Settings")]
	public GameCameraType Type;

	[HideInInspector]
	public Camera UnityCamera;

	[HideInInspector]
	public AudioListener AudioListener;

	[HideInInspector]
	public bool IsEnabled;

	public virtual void Awake()
	{
		UnityCamera = GetComponent<Camera>();
		AudioListener = GetComponent<AudioListener>();
		UnityCamera.enabled = IsEnabled;
		AudioListener.enabled = IsEnabled;
		eventListener.Subscribe<FovChanged>(OnFovChanged);
	}

	public virtual void Start()
	{
		SetFieldOfView(SettingsManager.Fov);
		EventManager.Trigger(new BaseCameraStarted(this));
	}

	public override void OnDestroy()
	{
		Disable();
		EventManager.Trigger(new BaseCameraDestroyed(this));
		eventListener.Dispose();
		base.OnDestroy();
	}

	public virtual bool Enable()
	{
		if (IsEnabled)
		{
			return false;
		}
		IsEnabled = true;
		UnityCamera.enabled = IsEnabled;
		AudioListener.enabled = IsEnabled;
		SetFieldOfView(SettingsManager.Fov);
		EventManager.Trigger(new BaseCameraEnabled(this));
		return true;
	}

	public virtual bool Disable()
	{
		if (!IsEnabled)
		{
			return false;
		}
		IsEnabled = false;
		UnityCamera.enabled = IsEnabled;
		AudioListener.enabled = IsEnabled;
		EventManager.Trigger(new BaseCameraDisabled(this));
		return true;
	}

	public virtual void SetFieldOfView(float fieldOfView)
	{
		UnityCamera.fieldOfView = fieldOfView;
	}

	private void OnFovChanged(FovChanged message)
	{
		SetFieldOfView(message.NewValue);
	}

	protected override void __initializeVariables()
	{
		base.__initializeVariables();
	}

	protected override void __initializeRpcs()
	{
		base.__initializeRpcs();
	}

	protected internal override string __getTypeName()
	{
		return "BaseCamera";
	}
}
