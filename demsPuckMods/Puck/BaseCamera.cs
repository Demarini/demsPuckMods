using System;
using Unity.Netcode;
using UnityEngine;

// Token: 0x020001AB RID: 427
public class BaseCamera : NetworkBehaviour
{
	// Token: 0x06000C52 RID: 3154 RVA: 0x0001AC50 File Offset: 0x00018E50
	public virtual void Awake()
	{
		this.UnityCamera = base.GetComponent<Camera>();
		this.AudioListener = base.GetComponent<AudioListener>();
		this.UnityCamera.enabled = this.IsEnabled;
		this.AudioListener.enabled = this.IsEnabled;
		this.eventListener.Subscribe<FovChanged>(new Action<FovChanged>(this.OnFovChanged));
	}

	// Token: 0x06000C53 RID: 3155 RVA: 0x0001ACAE File Offset: 0x00018EAE
	public virtual void Start()
	{
		this.SetFieldOfView(SettingsManager.Fov);
		EventManager.Trigger<BaseCameraStarted>(new BaseCameraStarted(this));
	}

	// Token: 0x06000C54 RID: 3156 RVA: 0x0001ACC6 File Offset: 0x00018EC6
	public override void OnDestroy()
	{
		this.Disable();
		EventManager.Trigger<BaseCameraDestroyed>(new BaseCameraDestroyed(this));
		this.eventListener.Dispose();
		base.OnDestroy();
	}

	// Token: 0x06000C55 RID: 3157 RVA: 0x0001ACEC File Offset: 0x00018EEC
	public virtual bool Enable()
	{
		if (this.IsEnabled)
		{
			return false;
		}
		this.IsEnabled = true;
		this.UnityCamera.enabled = this.IsEnabled;
		this.AudioListener.enabled = this.IsEnabled;
		this.SetFieldOfView(SettingsManager.Fov);
		EventManager.Trigger<BaseCameraEnabled>(new BaseCameraEnabled(this));
		return true;
	}

	// Token: 0x06000C56 RID: 3158 RVA: 0x0001AD44 File Offset: 0x00018F44
	public virtual bool Disable()
	{
		if (!this.IsEnabled)
		{
			return false;
		}
		this.IsEnabled = false;
		this.UnityCamera.enabled = this.IsEnabled;
		this.AudioListener.enabled = this.IsEnabled;
		EventManager.Trigger<BaseCameraDisabled>(new BaseCameraDisabled(this));
		return true;
	}

	// Token: 0x06000C57 RID: 3159 RVA: 0x0001AD90 File Offset: 0x00018F90
	public virtual void SetFieldOfView(float fieldOfView)
	{
		this.UnityCamera.fieldOfView = fieldOfView;
	}

	// Token: 0x06000C58 RID: 3160 RVA: 0x0001AD9E File Offset: 0x00018F9E
	private void OnFovChanged(FovChanged message)
	{
		this.SetFieldOfView(message.NewValue);
	}

	// Token: 0x06000C5A RID: 3162 RVA: 0x0001ADC0 File Offset: 0x00018FC0
	protected override void __initializeVariables()
	{
		base.__initializeVariables();
	}

	// Token: 0x06000C5B RID: 3163 RVA: 0x00006A46 File Offset: 0x00004C46
	protected override void __initializeRpcs()
	{
		base.__initializeRpcs();
	}

	// Token: 0x06000C5C RID: 3164 RVA: 0x0001ADD6 File Offset: 0x00018FD6
	protected internal override string __getTypeName()
	{
		return "BaseCamera";
	}

	// Token: 0x04000453 RID: 1107
	private readonly EventListener eventListener = new EventListener();

	// Token: 0x04000454 RID: 1108
	[Header("Settings")]
	public GameCameraType Type;

	// Token: 0x04000455 RID: 1109
	[HideInInspector]
	public Camera UnityCamera;

	// Token: 0x04000456 RID: 1110
	[HideInInspector]
	public AudioListener AudioListener;

	// Token: 0x04000457 RID: 1111
	[HideInInspector]
	public bool IsEnabled;
}
