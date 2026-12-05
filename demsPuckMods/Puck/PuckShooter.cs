using System;
using System.Collections.Generic;
using DG.Tweening;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

// Token: 0x0200039F RID: 927
[RequireComponent(typeof(SweepingProp))]
public class PuckShooter : NetworkBehaviour, IMinimapOverlay
{
	// Token: 0x1700051A RID: 1306
	// (get) Token: 0x06002065 RID: 8293 RVA: 0x0005775B File Offset: 0x0005595B
	public PuckShooterSettings Settings
	{
		get
		{
			return this.settings.Value;
		}
	}

	// Token: 0x1700051B RID: 1307
	// (get) Token: 0x06002066 RID: 8294 RVA: 0x00057768 File Offset: 0x00055968
	public Transform Muzzle
	{
		get
		{
			return this.muzzle;
		}
	}

	// Token: 0x1700051C RID: 1308
	// (get) Token: 0x06002067 RID: 8295 RVA: 0x00057770 File Offset: 0x00055970
	public ToggleInteractable PowerButton
	{
		get
		{
			return this.powerButton;
		}
	}

	// Token: 0x1700051D RID: 1309
	// (get) Token: 0x06002068 RID: 8296 RVA: 0x00057778 File Offset: 0x00055978
	public DialInteractable HeightDial
	{
		get
		{
			return this.heightDial;
		}
	}

	// Token: 0x1700051E RID: 1310
	// (get) Token: 0x06002069 RID: 8297 RVA: 0x00057780 File Offset: 0x00055980
	public DialInteractable SpeedDial
	{
		get
		{
			return this.speedDial;
		}
	}

	// Token: 0x1700051F RID: 1311
	// (get) Token: 0x0600206A RID: 8298 RVA: 0x00057788 File Offset: 0x00055988
	public DialInteractable RateDial
	{
		get
		{
			return this.rateDial;
		}
	}

	// Token: 0x17000520 RID: 1312
	// (get) Token: 0x0600206B RID: 8299 RVA: 0x00057790 File Offset: 0x00055990
	public DialInteractable SweepDial
	{
		get
		{
			return this.sweepDial;
		}
	}

	// Token: 0x17000521 RID: 1313
	// (get) Token: 0x0600206C RID: 8300 RVA: 0x00057798 File Offset: 0x00055998
	public DialInteractable DistanceDial
	{
		get
		{
			return this.distanceDial;
		}
	}

	// Token: 0x17000522 RID: 1314
	// (get) Token: 0x0600206D RID: 8301 RVA: 0x000577A0 File Offset: 0x000559A0
	public LeverInteractable ShootTrigger
	{
		get
		{
			return this.shootTrigger;
		}
	}

	// Token: 0x17000523 RID: 1315
	// (get) Token: 0x0600206E RID: 8302 RVA: 0x000577A8 File Offset: 0x000559A8
	public SynchronizedAudio SwitchSound
	{
		get
		{
			return this.switchSound;
		}
	}

	// Token: 0x17000524 RID: 1316
	// (get) Token: 0x0600206F RID: 8303 RVA: 0x000577B0 File Offset: 0x000559B0
	public SynchronizedAudio DialSound
	{
		get
		{
			return this.dialSound;
		}
	}

	// Token: 0x17000525 RID: 1317
	// (get) Token: 0x06002070 RID: 8304 RVA: 0x000577B8 File Offset: 0x000559B8
	public SynchronizedAudio MachineSound
	{
		get
		{
			return this.machineSound;
		}
	}

	// Token: 0x17000526 RID: 1318
	// (get) Token: 0x06002071 RID: 8305 RVA: 0x000577C0 File Offset: 0x000559C0
	public SynchronizedAudio ShotSound
	{
		get
		{
			return this.shotSound;
		}
	}

	// Token: 0x17000527 RID: 1319
	// (get) Token: 0x06002072 RID: 8306 RVA: 0x000577C8 File Offset: 0x000559C8
	public bool IsSweeping
	{
		get
		{
			return this.sweeper.IsSweeping;
		}
	}

	// Token: 0x17000528 RID: 1320
	// (get) Token: 0x06002073 RID: 8307 RVA: 0x000577D5 File Offset: 0x000559D5
	public float RampAngle
	{
		get
		{
			return this.launchRamp.Angle;
		}
	}

	// Token: 0x17000529 RID: 1321
	// (get) Token: 0x06002074 RID: 8308 RVA: 0x000577E2 File Offset: 0x000559E2
	public float NextShotPitch
	{
		get
		{
			return this.GetPitch(this.nextShot.Value);
		}
	}

	// Token: 0x1700052A RID: 1322
	// (get) Token: 0x06002075 RID: 8309 RVA: 0x000577F5 File Offset: 0x000559F5
	public Vector3 AimSpot
	{
		get
		{
			return PropSweep.GetAimSpot(base.transform.position, base.transform.rotation, PuckShooter.Distances.GetValue(this.settings.Value.Distance));
		}
	}

	// Token: 0x1700052B RID: 1323
	// (get) Token: 0x06002076 RID: 8310 RVA: 0x0005782C File Offset: 0x00055A2C
	public MarkerSector AimSector
	{
		get
		{
			PropSweepState state = this.sweeper.State;
			Vector3 vector = state.IsSweeping ? state.HomePosition : base.transform.position;
			Quaternion rotation = state.IsSweeping ? state.HomeRotation : base.transform.rotation;
			float value = PuckShooter.Distances.GetValue(this.settings.Value.Distance);
			int sweep = this.settings.Value.Sweep;
			Vector3 aimSpot = PropSweep.GetAimSpot(vector, rotation, value);
			aimSpot.y = RinkUtils.GetIceHeight(vector);
			return new MarkerSector(aimSpot, vector - aimSpot, value, PuckShooter.Sweeps.IsRandom(sweep) ? PuckShooter.Sweeps.MaxValue : PuckShooter.Sweeps.GetValue(sweep), new Color?(PlayerUtils.GetTeamColor(this.prop.Team)));
		}
	}

	// Token: 0x1700052C RID: 1324
	// (get) Token: 0x06002077 RID: 8311 RVA: 0x0005790C File Offset: 0x00055B0C
	public MarkerSector? MinimapSector
	{
		get
		{
			return new MarkerSector?(this.AimSector);
		}
	}

	// Token: 0x06002078 RID: 8312 RVA: 0x0005791C File Offset: 0x00055B1C
	private void Awake()
	{
		this.prop = base.GetComponent<Prop>();
		this.carryable = base.GetComponent<CarryableProp>();
		this.sweeper = base.GetComponent<SweepingProp>();
		this.shotPucks = new SpawnedPucks(this.maxShotPucks);
		this.launchRamp = new PuckShooterRamp(this.ramp, base.transform.InverseTransformPoint(this.ramp.position), this.maxRampAngle, this.rampTurnSpeed);
		this.machine = new PuckShooterMachineSound(this.machineSound, this.machineVolume, this.machineFadeIn, this.machineFadeOut, this.machineSpinUp, this.machineSpinDown, this.machineSpeedChange);
		NetworkVariable<PuckShooterSettings> networkVariable = this.settings;
		networkVariable.OnValueChanged = (NetworkVariable<PuckShooterSettings>.OnValueChangedDelegate)Delegate.Combine(networkVariable.OnValueChanged, new NetworkVariable<PuckShooterSettings>.OnValueChangedDelegate(this.OnSettingsValueChanged));
		this.powerButton.Used += this.OnPowerButtonUsed;
		this.heightDial.Used += this.OnHeightDialUsed;
		this.speedDial.Used += this.OnSpeedDialUsed;
		this.rateDial.Used += this.OnRateDialUsed;
		this.sweepDial.Used += this.OnSweepDialUsed;
		this.distanceDial.Used += this.OnDistanceDialUsed;
		this.shootTrigger.Used += this.OnShootTriggerUsed;
	}

	// Token: 0x06002079 RID: 8313 RVA: 0x00057A90 File Offset: 0x00055C90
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
			this.settings.Reset(value);
			this.nextShot.Reset(this.Server_RollNextShot(value));
		}
		base.OnNetworkPreSpawn(ref networkManager);
	}

	// Token: 0x0600207A RID: 8314 RVA: 0x00057B08 File Offset: 0x00055D08
	protected override void OnNetworkPostSpawn()
	{
		this.aimIndicator = new PuckShooterAimIndicator(string.Format("Puck Shooter {0}", base.NetworkObjectId));
		this.ApplySettings(this.settings.Value);
		this.launchRamp.Turn(this.NextShotPitch, float.PositiveInfinity);
		if (base.IsServer)
		{
			this.machine.Server_SetPitch(this.GetMachinePitch());
		}
		base.OnNetworkPostSpawn();
	}

	// Token: 0x0600207B RID: 8315 RVA: 0x00057B7B File Offset: 0x00055D7B
	public override void OnNetworkDespawn()
	{
		PuckShooterAimIndicator puckShooterAimIndicator = this.aimIndicator;
		if (puckShooterAimIndicator != null)
		{
			puckShooterAimIndicator.Hide();
		}
		if (NetworkManager.Singleton.IsServer)
		{
			this.shotPucks.Server_DespawnAll();
		}
		base.OnNetworkDespawn();
	}

	// Token: 0x0600207C RID: 8316 RVA: 0x00057BAC File Offset: 0x00055DAC
	private void Update()
	{
		if (!base.IsSpawned)
		{
			return;
		}
		this.UpdateAimIndicator();
		this.launchRamp.Turn(this.NextShotPitch, Time.deltaTime);
		bool flag = this.isManualShotRequested || Time.time >= this.nextShotTime;
		if (base.IsServer && this.settings.Value.IsOn && flag && this.launchRamp.IsInPlace(this.NextShotPitch))
		{
			this.Server_Shoot();
		}
	}

	// Token: 0x0600207D RID: 8317 RVA: 0x00057C34 File Offset: 0x00055E34
	private void FixedUpdate()
	{
		if (!base.IsSpawned || !base.IsServer)
		{
			return;
		}
		this.sweeper.Server_SetSweep(this.settings.Value.IsOn ? PuckShooter.Sweeps.GetValue(this.shotSweep) : 0f, PuckShooter.Distances.GetValue(this.settings.Value.Distance), this.sweeper.IsSweeping && this.IsPlayerAtPanel());
	}

	// Token: 0x0600207E RID: 8318 RVA: 0x00057CB8 File Offset: 0x00055EB8
	public void Server_Shoot()
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		PuckShooterShot value = this.nextShot.Value;
		Pose launchPose = this.launchRamp.GetLaunchPose(base.transform, this.muzzle.localPosition, this.GetPitch(value));
		Vector3 velocity = base.transform.forward * PuckShooter.Speeds.GetValue(value.Speed) + base.transform.up * PuckShooter.Heights.GetValue(value.Height);
		Vector3 spin = launchPose.rotation * Vector3.up * this.shotSpin;
		EventManager.Trigger<PuckSpawnRequested>(new PuckSpawnRequested(launchPose.position, launchPose.rotation, false, delegate(Puck puck)
		{
			puck.Rigidbody.linearVelocity = velocity;
			puck.Rigidbody.angularVelocity = spin;
			this.shotPucks.Server_Add(puck);
			EventManager.Trigger<PuckShooterFired>(new PuckShooterFired(this, puck));
		}));
		this.Server_PlayVaried(this.shotSound);
		this.lastShotTime = Time.time;
		this.lastFiredTime = Time.time;
		this.isManualShotRequested = false;
		this.Server_ScheduleNextShot(this.settings.Value);
		this.machine.Server_Tune(this.GetMachinePitch());
		this.Server_NotifyShotRpc();
	}

	// Token: 0x0600207F RID: 8319 RVA: 0x00057DEF File Offset: 0x00055FEF
	public void Server_ChangeSettings(PuckShooterSettings newValue)
	{
		this.Server_ChangeSettings(newValue, this.switchSound);
	}

	// Token: 0x06002080 RID: 8320 RVA: 0x00057E00 File Offset: 0x00056000
	[Rpc(SendTo.Everyone, InvokePermission = RpcInvokePermission.Server, DeferLocal = true)]
	private void Server_NotifyShotRpc()
	{
		NetworkManager networkManager = base.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			Debug.LogError("Rpc methods can only be invoked after starting the NetworkManager!");
			return;
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			uint rpcMethodId = 2191720306U;
			RpcParams rpcParams2;
			RpcParams rpcParams = rpcParams2;
			RpcAttribute.RpcAttributeParams attributeParams = new RpcAttribute.RpcAttributeParams
			{
				InvokePermission = RpcInvokePermission.Server,
				DeferLocal = true
			};
			FastBufferWriter fastBufferWriter = base.__beginSendRpc(rpcMethodId, rpcParams, attributeParams, SendTo.Everyone, RpcDelivery.Reliable);
			base.__endSendRpc(ref fastBufferWriter, 2191720306U, rpcParams2, attributeParams, SendTo.Everyone, RpcDelivery.Reliable);
		}
		if (this.__rpc_exec_stage != NetworkBehaviour.__RpcExecStage.Execute)
		{
			return;
		}
		this.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
		this.shootTrigger.Pull();
	}

	// Token: 0x06002081 RID: 8321 RVA: 0x00057EE3 File Offset: 0x000560E3
	private void Server_ScheduleNextShot(PuckShooterSettings value)
	{
		this.nextShot.Value = this.Server_RollNextShot(value);
	}

	// Token: 0x06002082 RID: 8322 RVA: 0x00057EF8 File Offset: 0x000560F8
	private PuckShooterShot Server_RollNextShot(PuckShooterSettings value)
	{
		bool flag = PuckShooter.Rates.IsOff(value.Rate);
		float value2 = PuckShooter.Rates.GetValue(PuckShooter.Rates.Roll(value.Rate));
		this.shotSweep = PuckShooter.Sweeps.Roll(value.Sweep);
		this.nextShotTime = (flag ? float.PositiveInfinity : (this.lastShotTime + value2));
		return new PuckShooterShot
		{
			Height = PuckShooter.Heights.Roll(value.Height),
			Speed = PuckShooter.Speeds.Roll(value.Speed),
			Cooldown = (flag ? this.manualShotCooldownSeconds : value2)
		};
	}

	// Token: 0x06002083 RID: 8323 RVA: 0x00057FAC File Offset: 0x000561AC
	private void Server_ChangeSettings(PuckShooterSettings newValue, SynchronizedAudio sound)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		PuckShooterSettings value = this.settings.Value;
		if (newValue.Equals(value))
		{
			return;
		}
		this.settings.Value = newValue;
		this.Server_PlayVaried(sound);
		object obj = newValue.IsOn && !value.IsOn;
		bool flag = !newValue.IsOn && value.IsOn;
		bool flag2 = !PuckShooter.Rates.IsOff(newValue.Rate) && PuckShooter.Rates.IsOff(value.Rate);
		bool flag3 = newValue.Height != value.Height || newValue.Speed != value.Speed || newValue.Rate != value.Rate || newValue.Sweep != value.Sweep;
		if (!newValue.IsOn)
		{
			this.isManualShotRequested = false;
		}
		object obj2 = obj;
		if ((obj2 | flag2) != null)
		{
			this.lastShotTime = Time.time;
		}
		if ((obj2 | flag3) != null)
		{
			this.Server_ScheduleNextShot(newValue);
		}
		if (obj2 != null)
		{
			this.machine.Server_Start(this.GetMachinePitch());
			return;
		}
		if (flag)
		{
			this.machine.Server_Stop(this.machineRestPitch);
			return;
		}
		this.machine.Server_Tune(this.GetMachinePitch());
	}

	// Token: 0x06002084 RID: 8324 RVA: 0x000580E0 File Offset: 0x000562E0
	private float GetMachinePitch()
	{
		if (!this.settings.Value.IsOn)
		{
			return this.machineRestPitch;
		}
		return this.machinePitchBySpeed.Evaluate(PuckShooter.Speeds.GetValue(this.nextShot.Value.Speed));
	}

	// Token: 0x06002085 RID: 8325 RVA: 0x00058120 File Offset: 0x00056320
	private void Server_PlayVaried(SynchronizedAudio sound)
	{
		float volume = -1f;
		float pitch = -1f;
		bool isOneShot = true;
		int clipIndex = -1;
		float time = 0f;
		bool randomClip = false;
		bool randomTime = false;
		float volumeVariation = this.soundVolumeVariation;
		float pitchVariation = this.soundPitchVariation;
		sound.Server_Play(volume, pitch, isOneShot, clipIndex, time, randomClip, randomTime, default(AudioFade), default(AudioFade), -1f, volumeVariation, pitchVariation);
	}

	// Token: 0x06002086 RID: 8326 RVA: 0x00058170 File Offset: 0x00056370
	private bool IsPlayerAtPanel()
	{
		IReadOnlyList<Player> players = PlayerRegistry.GetPlayers(false);
		for (int i = 0; i < players.Count; i++)
		{
			if (this.IsAtPanel(players[i]))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06002087 RID: 8327 RVA: 0x000581A8 File Offset: 0x000563A8
	private bool IsAtPanel(Player player)
	{
		return player && player.IsCharacterSpawned && VectorMath.Flatten(player.PlayerBody.transform.position - this.panel.position).magnitude <= 3f;
	}

	// Token: 0x06002088 RID: 8328 RVA: 0x00058200 File Offset: 0x00056400
	private void UpdateAimIndicator()
	{
		Player localPlayer = PlayerRegistry.LocalPlayer;
		bool flag = this.carryable.IsCarriedBy(localPlayer);
		if (!NetworkManager.Singleton.IsClient || !localPlayer || (!flag && (this.carryable.IsCarried || !this.IsAtPanel(localPlayer))))
		{
			this.aimIndicator.Hide();
			return;
		}
		this.aimIndicator.Show(this.AimSector);
	}

	// Token: 0x06002089 RID: 8329 RVA: 0x00058273 File Offset: 0x00056473
	private float GetPitch(PuckShooterShot shot)
	{
		return Mathf.Atan2(PuckShooter.Heights.GetValue(shot.Height), PuckShooter.Speeds.GetValue(shot.Speed)) * 57.29578f;
	}

	// Token: 0x0600208A RID: 8330 RVA: 0x000582A0 File Offset: 0x000564A0
	private void ApplySettings(PuckShooterSettings value)
	{
		this.powerButton.SetOn(value.IsOn);
		this.heightDial.Show(PuckShooter.Heights, value.Height);
		this.speedDial.Show(PuckShooter.Speeds, value.Speed);
		this.rateDial.Show(PuckShooter.Rates, value.Rate);
		this.sweepDial.Show(PuckShooter.Sweeps, value.Sweep);
		this.distanceDial.Show(PuckShooter.Distances, value.Distance);
	}

	// Token: 0x0600208B RID: 8331 RVA: 0x0005832C File Offset: 0x0005652C
	private void OnSettingsValueChanged(PuckShooterSettings oldValue, PuckShooterSettings newValue)
	{
		this.ApplySettings(newValue);
	}

	// Token: 0x0600208C RID: 8332 RVA: 0x00058338 File Offset: 0x00056538
	private void OnPowerButtonUsed(Player player)
	{
		PuckShooterSettings value = this.settings.Value;
		value.IsOn = !this.settings.Value.IsOn;
		this.Server_ChangeSettings(value, this.switchSound);
	}

	// Token: 0x0600208D RID: 8333 RVA: 0x00058378 File Offset: 0x00056578
	private void OnHeightDialUsed(Player player)
	{
		PuckShooterSettings value = this.settings.Value;
		value.Height = PuckShooter.Heights.Next(this.settings.Value.Height);
		this.Server_ChangeSettings(value, this.dialSound);
	}

	// Token: 0x0600208E RID: 8334 RVA: 0x000583C0 File Offset: 0x000565C0
	private void OnSpeedDialUsed(Player player)
	{
		PuckShooterSettings value = this.settings.Value;
		value.Speed = PuckShooter.Speeds.Next(this.settings.Value.Speed);
		this.Server_ChangeSettings(value, this.dialSound);
	}

	// Token: 0x0600208F RID: 8335 RVA: 0x00058408 File Offset: 0x00056608
	private void OnRateDialUsed(Player player)
	{
		PuckShooterSettings value = this.settings.Value;
		value.Rate = PuckShooter.Rates.Next(this.settings.Value.Rate);
		this.Server_ChangeSettings(value, this.dialSound);
	}

	// Token: 0x06002090 RID: 8336 RVA: 0x00058450 File Offset: 0x00056650
	private void OnSweepDialUsed(Player player)
	{
		PuckShooterSettings value = this.settings.Value;
		value.Sweep = PuckShooter.Sweeps.Next(this.settings.Value.Sweep);
		this.Server_ChangeSettings(value, this.dialSound);
	}

	// Token: 0x06002091 RID: 8337 RVA: 0x00058498 File Offset: 0x00056698
	private void OnDistanceDialUsed(Player player)
	{
		PuckShooterSettings value = this.settings.Value;
		value.Distance = PuckShooter.Distances.Next(this.settings.Value.Distance);
		this.Server_ChangeSettings(value, this.dialSound);
	}

	// Token: 0x06002092 RID: 8338 RVA: 0x000584E0 File Offset: 0x000566E0
	private void OnShootTriggerUsed(Player player)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		bool flag = Time.time - this.lastFiredTime < this.nextShot.Value.Cooldown;
		if (!this.settings.Value.IsOn || this.isManualShotRequested || flag)
		{
			return;
		}
		this.isManualShotRequested = true;
	}

	// Token: 0x06002095 RID: 8341 RVA: 0x00058730 File Offset: 0x00056930
	protected override void __initializeVariables()
	{
		bool flag = this.settings == null;
		if (flag)
		{
			throw new Exception("PuckShooter.settings cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		this.settings.Initialize(this);
		base.__nameNetworkVariable(this.settings, "settings");
		this.NetworkVariableFields.Add(this.settings);
		flag = (this.nextShot == null);
		if (flag)
		{
			throw new Exception("PuckShooter.nextShot cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		this.nextShot.Initialize(this);
		base.__nameNetworkVariable(this.nextShot, "nextShot");
		this.NetworkVariableFields.Add(this.nextShot);
		base.__initializeVariables();
	}

	// Token: 0x06002096 RID: 8342 RVA: 0x000587E0 File Offset: 0x000569E0
	protected override void __initializeRpcs()
	{
		base.__registerRpc(2191720306U, new NetworkBehaviour.RpcReceiveHandler(PuckShooter.__rpc_handler_2191720306), "Server_NotifyShotRpc", RpcInvokePermission.Server);
		base.__initializeRpcs();
	}

	// Token: 0x06002097 RID: 8343 RVA: 0x0005880C File Offset: 0x00056A0C
	private static void __rpc_handler_2191720306(NetworkBehaviour target, FastBufferReader reader, __RpcParams rpcParams)
	{
		NetworkManager networkManager = target.NetworkManager;
		if (networkManager == null || !networkManager.IsListening)
		{
			return;
		}
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Execute;
		((PuckShooter)target).Server_NotifyShotRpc();
		target.__rpc_exec_stage = NetworkBehaviour.__RpcExecStage.Send;
	}

	// Token: 0x06002098 RID: 8344 RVA: 0x0005885D File Offset: 0x00056A5D
	protected internal override string __getTypeName()
	{
		return "PuckShooter";
	}

	// Token: 0x04000C7A RID: 3194
	[NoAutoStaticsCleanup]
	public static readonly DialNotches Heights = new DialNotches("HEIGHT", new float[]
	{
		0f,
		2.5f,
		5f,
		7.5f
	}, false, true);

	// Token: 0x04000C7B RID: 3195
	[NoAutoStaticsCleanup]
	public static readonly DialNotches Speeds = new DialNotches("SPEED", new float[]
	{
		10f,
		20f,
		30f
	}, false, true);

	// Token: 0x04000C7C RID: 3196
	[NoAutoStaticsCleanup]
	public static readonly DialNotches Rates = new DialNotches("RATE", new float[]
	{
		0f,
		5f,
		2.5f,
		1f
	}, true, true);

	// Token: 0x04000C7D RID: 3197
	[NoAutoStaticsCleanup]
	public static readonly DialNotches Sweeps = new DialNotches("SWEEP", new float[]
	{
		0f,
		15f,
		30f,
		45f
	}, true, false);

	// Token: 0x04000C7E RID: 3198
	[NoAutoStaticsCleanup]
	public static readonly DialNotches Distances = new DialNotches("DISTANCE", new float[]
	{
		10f,
		20f,
		30f
	}, false, false);

	// Token: 0x04000C7F RID: 3199
	private readonly NetworkVariable<PuckShooterSettings> settings = new NetworkVariable<PuckShooterSettings>(default(PuckShooterSettings), NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

	// Token: 0x04000C80 RID: 3200
	private readonly NetworkVariable<PuckShooterShot> nextShot = new NetworkVariable<PuckShooterShot>(default(PuckShooterShot), NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

	// Token: 0x04000C81 RID: 3201
	[Header("Shooting")]
	[SerializeField]
	private int maxShotPucks = 5;

	// Token: 0x04000C82 RID: 3202
	[SerializeField]
	private float shotSpin = 40f;

	// Token: 0x04000C83 RID: 3203
	[SerializeField]
	private float manualShotCooldownSeconds = 0.5f;

	// Token: 0x04000C84 RID: 3204
	[SerializeField]
	private float maxRampAngle = 50f;

	// Token: 0x04000C85 RID: 3205
	[SerializeField]
	private float rampTurnSpeed = 90f;

	// Token: 0x04000C86 RID: 3206
	[Header("Sound")]
	[SerializeField]
	private float machineVolume = 1f;

	// Token: 0x04000C87 RID: 3207
	[SerializeField]
	private AudioFade machineFadeIn = new AudioFade(1f, Ease.Linear, 0f);

	// Token: 0x04000C88 RID: 3208
	[SerializeField]
	private AudioFade machineFadeOut = new AudioFade(1f, Ease.Linear, 0f);

	// Token: 0x04000C89 RID: 3209
	[SerializeField]
	private AnimationCurve machinePitchBySpeed = AnimationCurve.Linear(10f, 0.85f, 30f, 1.15f);

	// Token: 0x04000C8A RID: 3210
	[SerializeField]
	private float machineRestPitch = 0.4f;

	// Token: 0x04000C8B RID: 3211
	[SerializeField]
	private AudioFade machineSpinUp = new AudioFade(1.4f, Ease.OutBack, 3f);

	// Token: 0x04000C8C RID: 3212
	[SerializeField]
	private AudioFade machineSpinDown = new AudioFade(1f, Ease.OutQuad, 0f);

	// Token: 0x04000C8D RID: 3213
	[SerializeField]
	private AudioFade machineSpeedChange = new AudioFade(0.8f, Ease.OutBack, 0f);

	// Token: 0x04000C8E RID: 3214
	[SerializeField]
	private float soundVolumeVariation = 0.1f;

	// Token: 0x04000C8F RID: 3215
	[SerializeField]
	private float soundPitchVariation = 0.08f;

	// Token: 0x04000C90 RID: 3216
	[Header("References")]
	[SerializeField]
	private Transform muzzle;

	// Token: 0x04000C91 RID: 3217
	[SerializeField]
	private Transform ramp;

	// Token: 0x04000C92 RID: 3218
	[SerializeField]
	private Transform panel;

	// Token: 0x04000C93 RID: 3219
	[SerializeField]
	private ToggleInteractable powerButton;

	// Token: 0x04000C94 RID: 3220
	[SerializeField]
	private DialInteractable heightDial;

	// Token: 0x04000C95 RID: 3221
	[SerializeField]
	private DialInteractable speedDial;

	// Token: 0x04000C96 RID: 3222
	[SerializeField]
	private DialInteractable rateDial;

	// Token: 0x04000C97 RID: 3223
	[SerializeField]
	private DialInteractable sweepDial;

	// Token: 0x04000C98 RID: 3224
	[SerializeField]
	private DialInteractable distanceDial;

	// Token: 0x04000C99 RID: 3225
	[SerializeField]
	private LeverInteractable shootTrigger;

	// Token: 0x04000C9A RID: 3226
	[SerializeField]
	private SynchronizedAudio switchSound;

	// Token: 0x04000C9B RID: 3227
	[SerializeField]
	private SynchronizedAudio dialSound;

	// Token: 0x04000C9C RID: 3228
	[SerializeField]
	private SynchronizedAudio machineSound;

	// Token: 0x04000C9D RID: 3229
	[SerializeField]
	private SynchronizedAudio shotSound;

	// Token: 0x04000C9E RID: 3230
	private Prop prop;

	// Token: 0x04000C9F RID: 3231
	private CarryableProp carryable;

	// Token: 0x04000CA0 RID: 3232
	private SweepingProp sweeper;

	// Token: 0x04000CA1 RID: 3233
	private SpawnedPucks shotPucks;

	// Token: 0x04000CA2 RID: 3234
	private PuckShooterAimIndicator aimIndicator;

	// Token: 0x04000CA3 RID: 3235
	private PuckShooterRamp launchRamp;

	// Token: 0x04000CA4 RID: 3236
	private PuckShooterMachineSound machine;

	// Token: 0x04000CA5 RID: 3237
	private float nextShotTime;

	// Token: 0x04000CA6 RID: 3238
	private float lastShotTime;

	// Token: 0x04000CA7 RID: 3239
	private float lastFiredTime = float.NegativeInfinity;

	// Token: 0x04000CA8 RID: 3240
	private bool isManualShotRequested;

	// Token: 0x04000CA9 RID: 3241
	private int shotSweep;
}
