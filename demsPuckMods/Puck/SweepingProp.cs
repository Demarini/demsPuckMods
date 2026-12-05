using System;
using Unity.Netcode;
using UnityEngine;

// Token: 0x020003A6 RID: 934
[RequireComponent(typeof(CarryableProp))]
[DefaultExecutionOrder(1)]
public class SweepingProp : NetworkBehaviour
{
	// Token: 0x1700052E RID: 1326
	// (get) Token: 0x060020B3 RID: 8371 RVA: 0x00058D22 File Offset: 0x00056F22
	public PropSweepState State
	{
		get
		{
			return this.state.Value;
		}
	}

	// Token: 0x1700052F RID: 1327
	// (get) Token: 0x060020B4 RID: 8372 RVA: 0x00058D2F File Offset: 0x00056F2F
	public bool IsSweeping
	{
		get
		{
			return this.state.Value.IsSweeping;
		}
	}

	// Token: 0x060020B5 RID: 8373 RVA: 0x00058D44 File Offset: 0x00056F44
	private void Awake()
	{
		this.sweep = new PropSweep(base.GetComponent<Rigidbody>(), this.hull, this.motorSettings, this.speed, this.acceleration, this.deceleration, this.clearance, this.turnBackLayers, this.waitLayers);
		this.carryable = base.GetComponent<CarryableProp>();
		this.carryable.PickedUp += this.OnCarryablePickedUp;
	}

	// Token: 0x060020B6 RID: 8374 RVA: 0x00058DC0 File Offset: 0x00056FC0
	private void FixedUpdate()
	{
		if (!base.IsSpawned || !base.IsServer)
		{
			return;
		}
		if (!this.carryable.IsCarried)
		{
			this.sweep.Server_Step(this.halfAngle, this.distance, this.isPaused, Time.fixedDeltaTime);
		}
		this.Server_SyncState();
	}

	// Token: 0x060020B7 RID: 8375 RVA: 0x00058E13 File Offset: 0x00057013
	public void Server_SetSweep(float halfAngle, float distance, bool isPaused)
	{
		this.halfAngle = halfAngle;
		this.distance = distance;
		this.isPaused = isPaused;
	}

	// Token: 0x060020B8 RID: 8376 RVA: 0x00058E2C File Offset: 0x0005702C
	private void Server_SyncState()
	{
		PropSweepState propSweepState = this.sweep.State;
		if (!this.state.Value.Equals(propSweepState))
		{
			this.state.Value = propSweepState;
		}
	}

	// Token: 0x060020B9 RID: 8377 RVA: 0x00058E67 File Offset: 0x00057067
	private void OnCarryablePickedUp()
	{
		this.sweep.Stop();
	}

	// Token: 0x060020BB RID: 8379 RVA: 0x00058EE0 File Offset: 0x000570E0
	protected override void __initializeVariables()
	{
		bool flag = this.state == null;
		if (flag)
		{
			throw new Exception("SweepingProp.state cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		this.state.Initialize(this);
		base.__nameNetworkVariable(this.state, "state");
		this.NetworkVariableFields.Add(this.state);
		base.__initializeVariables();
	}

	// Token: 0x060020BC RID: 8380 RVA: 0x00006A46 File Offset: 0x00004C46
	protected override void __initializeRpcs()
	{
		base.__initializeRpcs();
	}

	// Token: 0x060020BD RID: 8381 RVA: 0x00058F43 File Offset: 0x00057143
	protected internal override string __getTypeName()
	{
		return "SweepingProp";
	}

	// Token: 0x04000CC5 RID: 3269
	private readonly NetworkVariable<PropSweepState> state = new NetworkVariable<PropSweepState>(new PropSweepState
	{
		HomeRotation = Quaternion.identity
	}, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

	// Token: 0x04000CC6 RID: 3270
	[Header("Sweep")]
	[SerializeField]
	private float speed = 3f;

	// Token: 0x04000CC7 RID: 3271
	[SerializeField]
	private float acceleration = 3f;

	// Token: 0x04000CC8 RID: 3272
	[SerializeField]
	private float deceleration = 6f;

	// Token: 0x04000CC9 RID: 3273
	[SerializeField]
	private PropMotorSettings motorSettings = PropMotorSettings.Default;

	// Token: 0x04000CCA RID: 3274
	[Header("Obstacles")]
	[SerializeField]
	private LayerMask turnBackLayers;

	// Token: 0x04000CCB RID: 3275
	[SerializeField]
	private LayerMask waitLayers;

	// Token: 0x04000CCC RID: 3276
	[SerializeField]
	private float clearance = 0.25f;

	// Token: 0x04000CCD RID: 3277
	[Header("References")]
	[SerializeField]
	private BoxCollider hull;

	// Token: 0x04000CCE RID: 3278
	private PropSweep sweep;

	// Token: 0x04000CCF RID: 3279
	private CarryableProp carryable;

	// Token: 0x04000CD0 RID: 3280
	private float halfAngle;

	// Token: 0x04000CD1 RID: 3281
	private float distance;

	// Token: 0x04000CD2 RID: 3282
	private bool isPaused;
}
