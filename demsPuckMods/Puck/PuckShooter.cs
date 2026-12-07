using System;
using System.Collections.Generic;
using DG.Tweening;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

[RequireComponent(typeof(SweepingProp))]
public class PuckShooter : NetworkBehaviour, IMinimapOverlay
{
	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	public static readonly DialNotches Heights = new DialNotches("HEIGHT", new float[4] { 0f, 2.5f, 5f, 7.5f }, hasOff: false, hasRandom: true);

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	public static readonly DialNotches Speeds = new DialNotches("SPEED", new float[3] { 10f, 20f, 30f }, hasOff: false, hasRandom: true);

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	public static readonly DialNotches Rates = new DialNotches("RATE", new float[4] { 0f, 5f, 2.5f, 1f }, hasOff: true, hasRandom: true);

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	public static readonly DialNotches Sweeps = new DialNotches("SWEEP", new float[4] { 0f, 15f, 30f, 45f }, hasOff: true, hasRandom: false);

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	public static readonly DialNotches Distances = new DialNotches("DISTANCE", new float[3] { 10f, 20f, 30f }, hasOff: false, hasRandom: false);

	private readonly NetworkVariable<PuckShooterSettings> settings = new NetworkVariable<PuckShooterSettings>();

	private readonly NetworkVariable<PuckShooterShot> nextShot = new NetworkVariable<PuckShooterShot>();

	[Header("Shooting")]
	[SerializeField]
	private int maxShotPucks = 5;

	[SerializeField]
	private float shotSpin = 40f;

	[SerializeField]
	private float manualShotCooldownSeconds = 0.5f;

	[SerializeField]
	private float maxRampAngle = 50f;

	[SerializeField]
	private float rampTurnSpeed = 90f;

	[Header("Sound")]
	[SerializeField]
	private float machineVolume = 1f;

	[SerializeField]
	private AudioFade machineFadeIn = new AudioFade(1f, Ease.Linear);

	[SerializeField]
	private AudioFade machineFadeOut = new AudioFade(1f, Ease.Linear);

	[SerializeField]
	private AnimationCurve machinePitchBySpeed = AnimationCurve.Linear(10f, 0.85f, 30f, 1.15f);

	[SerializeField]
	private float machineRestPitch = 0.4f;

	[SerializeField]
	private AudioFade machineSpinUp = new AudioFade(1.4f, Ease.OutBack, 3f);

	[SerializeField]
	private AudioFade machineSpinDown = new AudioFade(1f, Ease.OutQuad);

	[SerializeField]
	private AudioFade machineSpeedChange = new AudioFade(0.8f, Ease.OutBack);

	[SerializeField]
	private float soundVolumeVariation = 0.1f;

	[SerializeField]
	private float soundPitchVariation = 0.08f;

	[Header("References")]
	[SerializeField]
	private Transform muzzle;

	[SerializeField]
	private Transform ramp;

	[SerializeField]
	private Transform panel;

	[SerializeField]
	private ToggleInteractable powerButton;

	[SerializeField]
	private DialInteractable heightDial;

	[SerializeField]
	private DialInteractable speedDial;

	[SerializeField]
	private DialInteractable rateDial;

	[SerializeField]
	private DialInteractable sweepDial;

	[SerializeField]
	private DialInteractable distanceDial;

	[SerializeField]
	private LeverInteractable shootTrigger;

	[SerializeField]
	private SynchronizedAudio switchSound;

	[SerializeField]
	private SynchronizedAudio dialSound;

	[SerializeField]
	private SynchronizedAudio machineSound;

	[SerializeField]
	private SynchronizedAudio shotSound;

	private Prop prop;

	private Interactable[] panelControls;

	private CarryableProp carryable;

	private SweepingProp sweeper;

	private SpawnedPucks shotPucks;

	private PuckShooterAimIndicator aimIndicator;

	private PuckShooterRamp launchRamp;

	private PuckShooterMachineSound machine;

	private float nextShotTime;

	private float lastShotTime;

	private float lastFiredTime = float.NegativeInfinity;

	private bool isManualShotRequested;

	private int shotSweep;

	public PuckShooterSettings Settings => settings.Value;

	public Transform Muzzle => muzzle;

	public ToggleInteractable PowerButton => powerButton;

	public DialInteractable HeightDial => heightDial;

	public DialInteractable SpeedDial => speedDial;

	public DialInteractable RateDial => rateDial;

	public DialInteractable SweepDial => sweepDial;

	public DialInteractable DistanceDial => distanceDial;

	public LeverInteractable ShootTrigger => shootTrigger;

	public SynchronizedAudio SwitchSound => switchSound;

	public SynchronizedAudio DialSound => dialSound;

	public SynchronizedAudio MachineSound => machineSound;

	public SynchronizedAudio ShotSound => shotSound;

	public bool IsSweeping => sweeper.IsSweeping;

	public float RampAngle => launchRamp.Angle;

	public float NextShotPitch => GetPitch(nextShot.Value);

	public Vector3 AimSpot => PropSweep.GetAimSpot(base.transform.position, base.transform.rotation, Distances.GetValue(settings.Value.Distance));

	public MarkerSector AimSector
	{
		get
		{
			PropSweepState state = sweeper.State;
			Vector3 vector = (state.IsSweeping ? state.HomePosition : base.transform.position);
			Quaternion rotation = (state.IsSweeping ? state.HomeRotation : base.transform.rotation);
			float value = Distances.GetValue(settings.Value.Distance);
			int sweep = settings.Value.Sweep;
			Vector3 aimSpot = PropSweep.GetAimSpot(vector, rotation, value);
			aimSpot.y = RinkUtils.GetIceHeight(vector);
			return new MarkerSector(aimSpot, vector - aimSpot, value, Sweeps.IsRandom(sweep) ? Sweeps.MaxValue : Sweeps.GetValue(sweep), PlayerUtils.GetTeamColor(prop.Team));
		}
	}

	public MarkerSector? MinimapSector => AimSector;

	private void Awake()
	{
		prop = GetComponent<Prop>();
		panelControls = panel.GetComponentsInChildren<Interactable>(includeInactive: true);
		carryable = GetComponent<CarryableProp>();
		sweeper = GetComponent<SweepingProp>();
		shotPucks = new SpawnedPucks(maxShotPucks);
		launchRamp = new PuckShooterRamp(ramp, base.transform.InverseTransformPoint(ramp.position), maxRampAngle, rampTurnSpeed);
		machine = new PuckShooterMachineSound(machineSound, machineVolume, machineFadeIn, machineFadeOut, machineSpinUp, machineSpinDown, machineSpeedChange);
		NetworkVariable<PuckShooterSettings> networkVariable = settings;
		networkVariable.OnValueChanged = (NetworkVariable<PuckShooterSettings>.OnValueChangedDelegate)Delegate.Combine(networkVariable.OnValueChanged, new NetworkVariable<PuckShooterSettings>.OnValueChangedDelegate(OnSettingsValueChanged));
		powerButton.Used += OnPowerButtonUsed;
		heightDial.Used += OnHeightDialUsed;
		speedDial.Used += OnSpeedDialUsed;
		rateDial.Used += OnRateDialUsed;
		sweepDial.Used += OnSweepDialUsed;
		distanceDial.Used += OnDistanceDialUsed;
		shootTrigger.Used += OnShootTriggerUsed;
	}

	protected override void OnNetworkPreSpawn(ref NetworkManager networkManager)
	{
		if (networkManager.IsServer)
		{
			PuckShooterSettings value = new PuckShooterSettings
			{
				IsOn = false,
				Height = 0,
				Speed = 1,
				Rate = 0,
				Sweep = 0,
				Distance = 1
			};
			settings.Reset(value);
			nextShot.Reset(Server_RollNextShot(value));
		}
		base.OnNetworkPreSpawn(ref networkManager);
	}

	protected override void OnNetworkPostSpawn()
	{
		aimIndicator = new PuckShooterAimIndicator($"Puck Shooter {base.NetworkObjectId}");
		ApplySettings(settings.Value);
		launchRamp.Turn(NextShotPitch, float.PositiveInfinity);
		if (base.IsServer)
		{
			machine.Server_SetPitch(GetMachinePitch());
		}
		base.OnNetworkPostSpawn();
	}

	public override void OnNetworkDespawn()
	{
		aimIndicator?.Hide();
		if (NetworkManager.Singleton.IsServer)
		{
			shotPucks.Server_DespawnAll();
		}
		base.OnNetworkDespawn();
	}

	private void Update()
	{
		if (base.IsSpawned)
		{
			UpdateAimIndicator();
			launchRamp.Turn(NextShotPitch, Time.deltaTime);
			bool flag = isManualShotRequested || Time.time >= nextShotTime;
			if (base.IsServer && settings.Value.IsOn && flag && launchRamp.IsInPlace(NextShotPitch))
			{
				Server_Shoot();
			}
		}
	}

	private void FixedUpdate()
	{
		if (base.IsSpawned && base.IsServer)
		{
			sweeper.Server_SetSweep(settings.Value.IsOn ? Sweeps.GetValue(shotSweep) : 0f, Distances.GetValue(settings.Value.Distance), sweeper.IsSweeping && IsPlayerAtPanel());
		}
	}

	public void Server_Shoot()
	{
		if (NetworkManager.Singleton.IsServer)
		{
			PuckShooterShot value = nextShot.Value;
			Pose launchPose = launchRamp.GetLaunchPose(base.transform, muzzle.localPosition, GetPitch(value));
			Vector3 velocity = base.transform.forward * Speeds.GetValue(value.Speed) + base.transform.up * Heights.GetValue(value.Height);
			Vector3 spin = launchPose.rotation * Vector3.up * shotSpin;
			EventManager.Trigger(new PuckSpawnRequested(launchPose.position, launchPose.rotation, IsReplay: false, delegate(Puck puck)
			{
				puck.Rigidbody.linearVelocity = velocity;
				puck.Rigidbody.angularVelocity = spin;
				shotPucks.Server_Add(puck);
				EventManager.Trigger(new PuckShooterFired(this, puck));
			}));
			Server_PlayVaried(shotSound);
			lastShotTime = Time.time;
			lastFiredTime = Time.time;
			isManualShotRequested = false;
			Server_ScheduleNextShot(settings.Value);
			machine.Server_Tune(GetMachinePitch());
			Server_NotifyShotRpc();
		}
	}

	public void Server_ChangeSettings(PuckShooterSettings newValue)
	{
		Server_ChangeSettings(newValue, switchSound);
	}

	[Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server, DeferLocal = true)]
	private void Server_NotifyShotRpc()
	{
		NetworkManager networkManager = base.NetworkManager;
		if ((object)networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (__rpc_exec_stage != __RpcExecStage.Execute)
		{
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				InvokePermission = RpcInvokePermission.Server,
				DeferLocal = true
			};
			RpcParams rpcParams = default(RpcParams);
			FastBufferWriter bufferWriter = __beginSendRpc(2191720306u, rpcParams, attributeParams, SendTo.Everyone, RpcDelivery.Reliable);
			__endSendRpc(ref bufferWriter, 2191720306u, rpcParams, attributeParams, SendTo.Everyone, RpcDelivery.Reliable);
		}
		if (__rpc_exec_stage == __RpcExecStage.Execute)
		{
			__rpc_exec_stage = __RpcExecStage.Send;
			shootTrigger.Pull();
		}
	}

	private void Server_ScheduleNextShot(PuckShooterSettings value)
	{
		nextShot.Value = Server_RollNextShot(value);
	}

	private PuckShooterShot Server_RollNextShot(PuckShooterSettings value)
	{
		bool flag = Rates.IsOff(value.Rate);
		float value2 = Rates.GetValue(Rates.Roll(value.Rate));
		shotSweep = Sweeps.Roll(value.Sweep);
		nextShotTime = (flag ? float.PositiveInfinity : (lastShotTime + value2));
		return new PuckShooterShot
		{
			Height = Heights.Roll(value.Height),
			Speed = Speeds.Roll(value.Speed),
			Cooldown = (flag ? manualShotCooldownSeconds : value2)
		};
	}

	private void Server_ChangeSettings(PuckShooterSettings newValue, SynchronizedAudio sound)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		PuckShooterSettings value = settings.Value;
		if (!newValue.Equals(value))
		{
			settings.Value = newValue;
			Server_PlayVaried(sound);
			bool num = newValue.IsOn && !value.IsOn;
			bool flag = !newValue.IsOn && value.IsOn;
			bool flag2 = !Rates.IsOff(newValue.Rate) && Rates.IsOff(value.Rate);
			bool flag3 = newValue.Height != value.Height || newValue.Speed != value.Speed || newValue.Rate != value.Rate || newValue.Sweep != value.Sweep;
			if (!newValue.IsOn)
			{
				isManualShotRequested = false;
			}
			if (num || flag2)
			{
				lastShotTime = Time.time;
			}
			if (num || flag3)
			{
				Server_ScheduleNextShot(newValue);
			}
			if (num)
			{
				machine.Server_Start(GetMachinePitch());
			}
			else if (flag)
			{
				machine.Server_Stop(machineRestPitch);
			}
			else
			{
				machine.Server_Tune(GetMachinePitch());
			}
		}
	}

	private float GetMachinePitch()
	{
		if (!settings.Value.IsOn)
		{
			return machineRestPitch;
		}
		return machinePitchBySpeed.Evaluate(Speeds.GetValue(nextShot.Value.Speed));
	}

	private void Server_PlayVaried(SynchronizedAudio sound)
	{
		float volumeVariation = soundVolumeVariation;
		float pitchVariation = soundPitchVariation;
		sound.Server_Play(-1f, -1f, isOneShot: true, -1, 0f, randomClip: false, randomTime: false, default(AudioFade), default(AudioFade), -1f, volumeVariation, pitchVariation);
	}

	private bool IsPlayerAtPanel()
	{
		IReadOnlyList<Player> players = PlayerRegistry.GetPlayers();
		for (int i = 0; i < players.Count; i++)
		{
			if (IsAtPanel(players[i]))
			{
				return true;
			}
		}
		return false;
	}

	private bool IsAtPanel(Player player)
	{
		if (!player || !player.IsCharacterSpawned)
		{
			return false;
		}
		Vector3 position = player.PlayerBody.transform.position;
		for (int i = 0; i < panelControls.Length; i++)
		{
			if (panelControls[i].isActiveAndEnabled && VectorMath.Flatten(panelControls[i].Collider.ClosestPoint(position) - position).magnitude <= 3f)
			{
				return true;
			}
		}
		return false;
	}

	private void UpdateAimIndicator()
	{
		Player localPlayer = PlayerRegistry.LocalPlayer;
		bool flag = carryable.IsCarriedBy(localPlayer);
		if (!NetworkManager.Singleton.IsClient || !localPlayer || (!flag && (carryable.IsCarried || !IsAtPanel(localPlayer))))
		{
			aimIndicator.Hide();
		}
		else
		{
			aimIndicator.Show(AimSector);
		}
	}

	private float GetPitch(PuckShooterShot shot)
	{
		return Mathf.Atan2(Heights.GetValue(shot.Height), Speeds.GetValue(shot.Speed)) * 57.29578f;
	}

	private void ApplySettings(PuckShooterSettings value)
	{
		powerButton.SetOn(value.IsOn);
		heightDial.Show(Heights, value.Height);
		speedDial.Show(Speeds, value.Speed);
		rateDial.Show(Rates, value.Rate);
		sweepDial.Show(Sweeps, value.Sweep);
		distanceDial.Show(Distances, value.Distance);
	}

	private void OnSettingsValueChanged(PuckShooterSettings oldValue, PuckShooterSettings newValue)
	{
		ApplySettings(newValue);
	}

	private void OnPowerButtonUsed(Player player)
	{
		PuckShooterSettings value = settings.Value;
		value.IsOn = !settings.Value.IsOn;
		Server_ChangeSettings(value, switchSound);
	}

	private void OnHeightDialUsed(Player player)
	{
		PuckShooterSettings value = settings.Value;
		value.Height = Heights.Next(settings.Value.Height);
		Server_ChangeSettings(value, dialSound);
	}

	private void OnSpeedDialUsed(Player player)
	{
		PuckShooterSettings value = settings.Value;
		value.Speed = Speeds.Next(settings.Value.Speed);
		Server_ChangeSettings(value, dialSound);
	}

	private void OnRateDialUsed(Player player)
	{
		PuckShooterSettings value = settings.Value;
		value.Rate = Rates.Next(settings.Value.Rate);
		Server_ChangeSettings(value, dialSound);
	}

	private void OnSweepDialUsed(Player player)
	{
		PuckShooterSettings value = settings.Value;
		value.Sweep = Sweeps.Next(settings.Value.Sweep);
		Server_ChangeSettings(value, dialSound);
	}

	private void OnDistanceDialUsed(Player player)
	{
		PuckShooterSettings value = settings.Value;
		value.Distance = Distances.Next(settings.Value.Distance);
		Server_ChangeSettings(value, dialSound);
	}

	private void OnShootTriggerUsed(Player player)
	{
		if (NetworkManager.Singleton.IsServer)
		{
			bool flag = Time.time - lastFiredTime < nextShot.Value.Cooldown;
			if (!(!settings.Value.IsOn || isManualShotRequested || flag))
			{
				isManualShotRequested = true;
			}
		}
	}

	protected override void __initializeVariables()
	{
		if (settings == null)
		{
			throw new Exception("PuckShooter.settings cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		settings.Initialize(this);
		__nameNetworkVariable(settings, "settings");
		NetworkVariableFields.Add(settings);
		if (nextShot == null)
		{
			throw new Exception("PuckShooter.nextShot cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		nextShot.Initialize(this);
		__nameNetworkVariable(nextShot, "nextShot");
		NetworkVariableFields.Add(nextShot);
		base.__initializeVariables();
	}

	protected override void __initializeRpcs()
	{
		__registerRpc(2191720306u, __rpc_handler_2191720306, "Server_NotifyShotRpc", RpcInvokePermission.Server);
		base.__initializeRpcs();
	}

	private static void __rpc_handler_2191720306(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if ((object)networkManager != null && networkManager.IsListening)
		{
			target.__rpc_exec_stage = __RpcExecStage.Execute;
			((PuckShooter)target).Server_NotifyShotRpc();
			target.__rpc_exec_stage = __RpcExecStage.Send;
		}
	}

	protected internal override string __getTypeName()
	{
		return "PuckShooter";
	}
}
