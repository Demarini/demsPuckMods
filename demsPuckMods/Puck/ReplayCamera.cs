using System;
using UnityEngine;

// Token: 0x020003D3 RID: 979
public class ReplayCamera : BaseCamera
{
	// Token: 0x17000565 RID: 1381
	// (get) Token: 0x0600220E RID: 8718 RVA: 0x0005CC94 File Offset: 0x0005AE94
	// (set) Token: 0x0600220F RID: 8719 RVA: 0x0005CC9C File Offset: 0x0005AE9C
	[HideInInspector]
	public bool IsCellyCam { get; private set; }

	// Token: 0x06002210 RID: 8720 RVA: 0x0005CCA8 File Offset: 0x0005AEA8
	private void Update()
	{
		if (!this.Target)
		{
			return;
		}
		float deltaTime = Time.deltaTime;
		float num = this.IsCellyCam ? this.cellyCamFollowSpeed : this.followSpeed;
		float num2 = this.IsCellyCam ? this.cellyCamRotationSpeed : this.rotationSpeed;
		Vector3 normalized = (this.CenterPoint - this.Target.position).normalized;
		Vector3 b = this.Target.position + normalized * this.followDistance;
		b.y = this.followHeight;
		base.transform.position = Vector3.Lerp(base.transform.position, b, deltaTime * num);
		base.transform.rotation = Quaternion.Slerp(base.transform.rotation, Quaternion.LookRotation(this.Target.position - base.transform.position), deltaTime * num2);
	}

	// Token: 0x06002211 RID: 8721 RVA: 0x0005CDA0 File Offset: 0x0005AFA0
	public override void Awake()
	{
		base.Awake();
		this.eventListener.Subscribe<PuckSpawned>(new Action<PuckSpawned>(this.OnPuckSpawned));
		this.eventListener.Subscribe<ReplayCellyCamStarted>(new Action<ReplayCellyCamStarted>(this.OnReplayCellyCamStarted));
	}

	// Token: 0x06002212 RID: 8722 RVA: 0x0005CDD6 File Offset: 0x0005AFD6
	public override void OnDestroy()
	{
		this.eventListener.Dispose();
		base.OnDestroy();
	}

	// Token: 0x06002213 RID: 8723 RVA: 0x0005CDE9 File Offset: 0x0005AFE9
	private void OnPuckSpawned(PuckSpawned message)
	{
		this.IsCellyCam = false;
		this.Target = message.Puck.transform;
	}

	// Token: 0x06002214 RID: 8724 RVA: 0x0005CE04 File Offset: 0x0005B004
	private void OnReplayCellyCamStarted(ReplayCellyCamStarted message)
	{
		Player replayPlayerByClientId = PlayerRegistry.GetReplayPlayerByClientId(message.ScorerClientId);
		if (replayPlayerByClientId && replayPlayerByClientId.PlayerBody)
		{
			this.IsCellyCam = true;
			this.Target = replayPlayerByClientId.PlayerBody.transform;
		}
	}

	// Token: 0x06002216 RID: 8726 RVA: 0x0005CEB8 File Offset: 0x0005B0B8
	protected override void __initializeVariables()
	{
		base.__initializeVariables();
	}

	// Token: 0x06002217 RID: 8727 RVA: 0x0001BCEF File Offset: 0x00019EEF
	protected override void __initializeRpcs()
	{
		base.__initializeRpcs();
	}

	// Token: 0x06002218 RID: 8728 RVA: 0x0005CECE File Offset: 0x0005B0CE
	protected internal override string __getTypeName()
	{
		return "ReplayCamera";
	}

	// Token: 0x04000D94 RID: 3476
	private readonly EventListener eventListener = new EventListener();

	// Token: 0x04000D95 RID: 3477
	[Header("Settings")]
	[SerializeField]
	private float followSpeed = 10f;

	// Token: 0x04000D96 RID: 3478
	[SerializeField]
	private float followDistance = 5f;

	// Token: 0x04000D97 RID: 3479
	[SerializeField]
	private float followHeight = 5f;

	// Token: 0x04000D98 RID: 3480
	[SerializeField]
	private float rotationSpeed = 10f;

	// Token: 0x04000D99 RID: 3481
	[Header("Celly Cam")]
	[SerializeField]
	private float cellyCamFollowSpeed = 2f;

	// Token: 0x04000D9A RID: 3482
	[SerializeField]
	private float cellyCamRotationSpeed = 2f;

	// Token: 0x04000D9B RID: 3483
	[HideInInspector]
	public Transform Target;

	// Token: 0x04000D9C RID: 3484
	[HideInInspector]
	public Vector3 CenterPoint = Vector3.zero;
}
