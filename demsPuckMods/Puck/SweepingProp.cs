using System;
using Unity.Netcode;
using UnityEngine;

[RequireComponent(typeof(CarryableProp))]
[DefaultExecutionOrder(1)]
public class SweepingProp : NetworkBehaviour
{
	private readonly NetworkVariable<PropSweepState> state = new NetworkVariable<PropSweepState>(new PropSweepState
	{
		HomeRotation = Quaternion.identity
	});

	[Header("Sweep")]
	[SerializeField]
	private float speed = 3f;

	[SerializeField]
	private float acceleration = 3f;

	[SerializeField]
	private float deceleration = 6f;

	[SerializeField]
	private PropMotorSettings motorSettings = PropMotorSettings.Default;

	[Header("Obstacles")]
	[SerializeField]
	private LayerMask turnBackLayers;

	[SerializeField]
	private LayerMask waitLayers;

	[SerializeField]
	private float clearance = 0.25f;

	[Header("References")]
	[SerializeField]
	private BoxCollider hull;

	private PropSweep sweep;

	private CarryableProp carryable;

	private float halfAngle;

	private float distance;

	private bool isPaused;

	public PropSweepState State => state.Value;

	public bool IsSweeping => state.Value.IsSweeping;

	private void Awake()
	{
		sweep = new PropSweep(GetComponent<Rigidbody>(), hull, motorSettings, speed, acceleration, deceleration, clearance, turnBackLayers, waitLayers);
		carryable = GetComponent<CarryableProp>();
		carryable.PickedUp += OnCarryablePickedUp;
	}

	private void FixedUpdate()
	{
		if (base.IsSpawned && base.IsServer)
		{
			if (!carryable.IsCarried)
			{
				sweep.Server_Step(halfAngle, distance, isPaused, Time.fixedDeltaTime);
			}
			Server_SyncState();
		}
	}

	public void Server_SetSweep(float halfAngle, float distance, bool isPaused)
	{
		this.halfAngle = halfAngle;
		this.distance = distance;
		this.isPaused = isPaused;
	}

	private void Server_SyncState()
	{
		PropSweepState propSweepState = sweep.State;
		if (!state.Value.Equals(propSweepState))
		{
			state.Value = propSweepState;
		}
	}

	private void OnCarryablePickedUp()
	{
		sweep.Stop();
	}

	protected override void __initializeVariables()
	{
		if (state == null)
		{
			throw new Exception("SweepingProp.state cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		state.Initialize(this);
		__nameNetworkVariable(state, "state");
		NetworkVariableFields.Add(state);
		base.__initializeVariables();
	}

	protected override void __initializeRpcs()
	{
		base.__initializeRpcs();
	}

	protected internal override string __getTypeName()
	{
		return "SweepingProp";
	}
}
