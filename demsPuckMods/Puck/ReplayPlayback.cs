using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Collections;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

// Token: 0x020003D8 RID: 984
public class ReplayPlayback : MonoBehaviour
{
	// Token: 0x17000568 RID: 1384
	// (get) Token: 0x06002239 RID: 8761 RVA: 0x0005D276 File Offset: 0x0005B476
	// (set) Token: 0x0600223A RID: 8762 RVA: 0x0005D27E File Offset: 0x0005B47E
	[HideInInspector]
	public bool IsReplaying { get; private set; }

	// Token: 0x0600223B RID: 8763 RVA: 0x0005D287 File Offset: 0x0005B487
	private void Awake()
	{
		PhysicsManager.OnBeforeSimulate += this.Server_OnBeforeSimulate;
	}

	// Token: 0x0600223C RID: 8764 RVA: 0x0005D29A File Offset: 0x0005B49A
	private void OnDestroy()
	{
		PhysicsManager.OnBeforeSimulate -= this.Server_OnBeforeSimulate;
	}

	// Token: 0x0600223D RID: 8765 RVA: 0x0005D2B0 File Offset: 0x0005B4B0
	private void Server_OnBeforeSimulate(float deltaTime)
	{
		if (NetworkManager.Singleton == null || !NetworkManager.Singleton.IsServer)
		{
			return;
		}
		if (!this.IsReplaying)
		{
			return;
		}
		if (this.tick >= this.recording.LastTick)
		{
			this.Server_StopReplay();
			return;
		}
		this.tick++;
		this.Server_ApplyEvents();
		this.Server_ApplyStateSamples();
		this.Server_DrivePoses();
	}

	// Token: 0x0600223E RID: 8766 RVA: 0x0005D31C File Offset: 0x0005B51C
	public void Server_StartReplay(ReplayRecording replayRecording, int fromTick)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		if (this.IsReplaying)
		{
			return;
		}
		if (replayRecording.TickCount == 0)
		{
			return;
		}
		this.recording = replayRecording;
		this.tick = Mathf.Clamp(fromTick, 0, this.recording.LastTick);
		this.eventIndex = this.recording.GetIndexAtOrAfterTick(this.tick);
		this.IsReplaying = true;
		this.Server_SpawnWorldAtTick();
		this.Server_ApplyEvents();
		this.Server_ApplyStateSamples();
		this.Server_DrivePoses();
	}

	// Token: 0x0600223F RID: 8767 RVA: 0x0005D39D File Offset: 0x0005B59D
	public void Server_StopReplay()
	{
		if (!this.IsReplaying)
		{
			return;
		}
		this.IsReplaying = false;
		EventManager.Trigger<ReplayPlaybackStopped>();
		this.Server_Dispose();
	}

	// Token: 0x06002240 RID: 8768 RVA: 0x0005D3BC File Offset: 0x0005B5BC
	private void Server_ApplyEvents()
	{
		while (this.eventIndex < this.recording.Events.Count && this.recording.Events[this.eventIndex].Tick <= this.tick)
		{
			ReplayDiscreteEvent replayDiscreteEvent = this.recording.Events[this.eventIndex];
			this.eventIndex++;
			this.Server_ReplayEvent(replayDiscreteEvent.Type, replayDiscreteEvent.Data);
		}
	}

	// Token: 0x06002241 RID: 8769 RVA: 0x0005D440 File Offset: 0x0005B640
	private void Server_ApplyStateSamples()
	{
		foreach (ReplayPlayerBodyBinding replayPlayerBodyBinding in this.bindings.PlayerBodyBindings)
		{
			if (replayPlayerBodyBinding.PlayerBody && replayPlayerBodyBinding.PlayerBody.Player)
			{
				ReplayPlayerBodyStateSample replayPlayerBodyStateSample;
				if (replayPlayerBodyBinding.StateTrack.TryGetAtOrBefore(this.tick, out replayPlayerBodyStateSample))
				{
					replayPlayerBodyBinding.PlayerBody.Server_ApplyReplayState(replayPlayerBodyStateSample);
				}
				ReplayPlayerInputSample replayPlayerInputSample;
				if (replayPlayerBodyBinding.InputTrack.TryGetAtOrBefore(this.tick, out replayPlayerInputSample))
				{
					ReplayPlayback.Server_ApplyPlayerInput(replayPlayerBodyBinding.PlayerBody.Player, replayPlayerInputSample);
				}
			}
		}
	}

	// Token: 0x06002242 RID: 8770 RVA: 0x0005D4FC File Offset: 0x0005B6FC
	private void Server_DrivePoses()
	{
		foreach (ReplayPoseBinding replayPoseBinding in this.bindings.PoseBindings)
		{
			ReplayPoseSample replayPoseSample;
			if (replayPoseBinding.SynchronizedObject && replayPoseBinding.Track.TryGetAtOrBefore(this.tick, out replayPoseSample))
			{
				SynchronizedObject synchronizedObject = replayPoseBinding.SynchronizedObject;
				SynchronizedObjectPose synchronizedObjectPose = ReplayPlayback.Server_GetPose(replayPoseSample);
				synchronizedObject.SetDrivenPose(synchronizedObjectPose);
			}
		}
	}

	// Token: 0x06002243 RID: 8771 RVA: 0x0005D584 File Offset: 0x0005B784
	private static SynchronizedObjectPose Server_GetPose(in ReplayPoseSample poseSample)
	{
		return new SynchronizedObjectPose
		{
			Position = poseSample.Position,
			Rotation = poseSample.Rotation,
			LinearVelocity = poseSample.LinearVelocity,
			AngularVelocity = poseSample.AngularVelocity
		};
	}

	// Token: 0x06002244 RID: 8772 RVA: 0x0005D5D0 File Offset: 0x0005B7D0
	private static void Server_ApplyPlayerInput(Player player, in ReplayPlayerInputSample inputSample)
	{
		player.PlayerInput.LookAngleInput.ClientValue = inputSample.LookAngleInput;
		player.PlayerInput.BladeAngleInput.ClientValue = inputSample.BladeAngleInput;
		player.PlayerInput.TrackInput.ClientValue = inputSample.TrackInput;
		player.PlayerInput.LookInput.ClientValue = inputSample.LookInput;
	}

	// Token: 0x06002245 RID: 8773 RVA: 0x0005D638 File Offset: 0x0005B838
	private void Server_SpawnWorldAtTick()
	{
		this.Server_CollectSurvivors();
		this.Server_SpawnSurvivingPlayers();
		this.Server_SpawnSurvivingPlayerBodies();
		this.Server_SpawnSurvivingSticks();
		this.Server_SpawnSurvivingPucks();
		this.seekPlayers.Clear();
		this.seekPlayerBodies.Clear();
		this.seekSticks.Clear();
		this.seekPucks.Clear();
	}

	// Token: 0x06002246 RID: 8774 RVA: 0x0005D690 File Offset: 0x0005B890
	private void Server_CollectSurvivors()
	{
		for (int i = 0; i < this.eventIndex; i++)
		{
			ReplayDiscreteEvent replayDiscreteEvent = this.recording.Events[i];
			this.Server_CollectSurvivorEvent(replayDiscreteEvent.Type, replayDiscreteEvent.Data);
		}
	}

	// Token: 0x06002247 RID: 8775 RVA: 0x0005D6D4 File Offset: 0x0005B8D4
	private void Server_CollectSurvivorEvent(ReplayEventType eventType, object eventData)
	{
		switch (eventType)
		{
		case ReplayEventType.PlayerSpawned:
		{
			ReplayPlayerSpawned replayPlayerSpawned = (ReplayPlayerSpawned)eventData;
			this.seekPlayers[replayPlayerSpawned.OwnerClientId] = replayPlayerSpawned;
			return;
		}
		case ReplayEventType.PlayerDespawned:
		{
			ReplayPlayerDespawned replayPlayerDespawned = (ReplayPlayerDespawned)eventData;
			this.seekPlayers.Remove(replayPlayerDespawned.OwnerClientId);
			this.seekPlayerBodies.Remove(replayPlayerDespawned.OwnerClientId);
			this.seekSticks.Remove(replayPlayerDespawned.OwnerClientId);
			return;
		}
		case ReplayEventType.PlayerBodySpawned:
		{
			ReplayPlayerBodySpawned replayPlayerBodySpawned = (ReplayPlayerBodySpawned)eventData;
			this.seekPlayerBodies[replayPlayerBodySpawned.OwnerClientId] = replayPlayerBodySpawned;
			return;
		}
		case ReplayEventType.PlayerBodyDespawned:
		{
			ReplayPlayerBodyDespawned replayPlayerBodyDespawned = (ReplayPlayerBodyDespawned)eventData;
			this.seekPlayerBodies.Remove(replayPlayerBodyDespawned.OwnerClientId);
			return;
		}
		case ReplayEventType.StickSpawned:
		{
			ReplayStickSpawned replayStickSpawned = (ReplayStickSpawned)eventData;
			this.seekSticks[replayStickSpawned.OwnerClientId] = replayStickSpawned;
			return;
		}
		case ReplayEventType.StickDespawned:
		{
			ReplayStickDespawned replayStickDespawned = (ReplayStickDespawned)eventData;
			this.seekSticks.Remove(replayStickDespawned.OwnerClientId);
			return;
		}
		case ReplayEventType.PuckSpawned:
		{
			ReplayPuckSpawned replayPuckSpawned = (ReplayPuckSpawned)eventData;
			this.seekPucks[replayPuckSpawned.NetworkObjectId] = replayPuckSpawned;
			return;
		}
		case ReplayEventType.PuckDespawned:
		{
			ReplayPuckDespawned replayPuckDespawned = (ReplayPuckDespawned)eventData;
			this.seekPucks.Remove(replayPuckDespawned.NetworkObjectId);
			return;
		}
		default:
			return;
		}
	}

	// Token: 0x06002248 RID: 8776 RVA: 0x0005D808 File Offset: 0x0005BA08
	private void Server_SpawnSurvivingPlayers()
	{
		foreach (KeyValuePair<ulong, ReplayPlayerSpawned> keyValuePair in this.seekPlayers)
		{
			ReplayPlayerSpawned value = keyValuePair.Value;
			this.Server_ReplayPlayerSpawned(value);
		}
	}

	// Token: 0x06002249 RID: 8777 RVA: 0x0005D864 File Offset: 0x0005BA64
	private void Server_SpawnSurvivingPlayerBodies()
	{
		foreach (KeyValuePair<ulong, ReplayPlayerBodySpawned> keyValuePair in this.seekPlayerBodies)
		{
			ReplayPlayerBodySpawned value = keyValuePair.Value;
			this.Server_ApplyPoseAtTick(value.PoseTrack, ref value.Position, ref value.Rotation);
			this.Server_ReplayPlayerBodySpawned(value);
		}
	}

	// Token: 0x0600224A RID: 8778 RVA: 0x0005D8DC File Offset: 0x0005BADC
	private void Server_SpawnSurvivingSticks()
	{
		foreach (KeyValuePair<ulong, ReplayStickSpawned> keyValuePair in this.seekSticks)
		{
			ReplayStickSpawned value = keyValuePair.Value;
			this.Server_ApplyPoseAtTick(value.PoseTrack, ref value.Position, ref value.Rotation);
			this.Server_ReplayStickSpawned(value);
		}
	}

	// Token: 0x0600224B RID: 8779 RVA: 0x0005D954 File Offset: 0x0005BB54
	private void Server_SpawnSurvivingPucks()
	{
		foreach (KeyValuePair<ulong, ReplayPuckSpawned> keyValuePair in this.seekPucks)
		{
			ReplayPuckSpawned value = keyValuePair.Value;
			this.Server_ApplyPoseAtTick(value.PoseTrack, ref value.Position, ref value.Rotation);
			this.Server_ReplayPuckSpawned(value);
		}
	}

	// Token: 0x0600224C RID: 8780 RVA: 0x0005D9CC File Offset: 0x0005BBCC
	private void Server_ApplyPoseAtTick(ReplayTrack<ReplayPoseSample> poseTrack, ref Vector3 position, ref Quaternion rotation)
	{
		ReplayPoseSample replayPoseSample;
		if (!this.Server_TryGetPoseSampleAtTick(poseTrack, out replayPoseSample))
		{
			return;
		}
		position = replayPoseSample.Position;
		rotation = replayPoseSample.Rotation;
	}

	// Token: 0x0600224D RID: 8781 RVA: 0x0005D9FD File Offset: 0x0005BBFD
	private bool Server_TryGetPoseSampleAtTick(ReplayTrack<ReplayPoseSample> poseTrack, out ReplayPoseSample poseSample)
	{
		poseSample = default(ReplayPoseSample);
		return poseTrack != null && poseTrack.TryGetAtOrBefore(this.tick, out poseSample);
	}

	// Token: 0x0600224E RID: 8782 RVA: 0x0005DA18 File Offset: 0x0005BC18
	private void Server_ReplayEvent(ReplayEventType eventType, object eventData)
	{
		switch (eventType)
		{
		case ReplayEventType.PlayerSpawned:
		{
			ReplayPlayerSpawned replayPlayerSpawned = (ReplayPlayerSpawned)eventData;
			this.Server_ReplayPlayerSpawned(replayPlayerSpawned);
			return;
		}
		case ReplayEventType.PlayerDespawned:
		{
			ReplayPlayerDespawned replayPlayerDespawned = (ReplayPlayerDespawned)eventData;
			this.Server_ReplayPlayerDespawned(replayPlayerDespawned);
			return;
		}
		case ReplayEventType.PlayerBodySpawned:
		{
			ReplayPlayerBodySpawned replayPlayerBodySpawned = (ReplayPlayerBodySpawned)eventData;
			this.Server_ReplayPlayerBodySpawned(replayPlayerBodySpawned);
			return;
		}
		case ReplayEventType.PlayerBodyDespawned:
		{
			ReplayPlayerBodyDespawned replayPlayerBodyDespawned = (ReplayPlayerBodyDespawned)eventData;
			this.Server_ReplayPlayerBodyDespawned(replayPlayerBodyDespawned);
			return;
		}
		case ReplayEventType.StickSpawned:
		{
			ReplayStickSpawned replayStickSpawned = (ReplayStickSpawned)eventData;
			this.Server_ReplayStickSpawned(replayStickSpawned);
			return;
		}
		case ReplayEventType.StickDespawned:
		{
			ReplayStickDespawned replayStickDespawned = (ReplayStickDespawned)eventData;
			this.Server_ReplayStickDespawned(replayStickDespawned);
			return;
		}
		case ReplayEventType.PuckSpawned:
		{
			ReplayPuckSpawned replayPuckSpawned = (ReplayPuckSpawned)eventData;
			this.Server_ReplayPuckSpawned(replayPuckSpawned);
			return;
		}
		case ReplayEventType.PuckDespawned:
		{
			ReplayPuckDespawned replayPuckDespawned = (ReplayPuckDespawned)eventData;
			this.Server_ReplayPuckDespawned(replayPuckDespawned);
			return;
		}
		case ReplayEventType.SlowMotion:
		{
			ReplaySlowMotion replaySlowMotion = (ReplaySlowMotion)eventData;
			ReplayPlayback.Server_ReplaySlowMotion(replaySlowMotion);
			return;
		}
		case ReplayEventType.CellyCam:
		{
			ReplayCellyCam replayCellyCam = (ReplayCellyCam)eventData;
			ReplayPlayback.Server_ReplayCellyCam(replayCellyCam);
			return;
		}
		default:
			return;
		}
	}

	// Token: 0x0600224F RID: 8783 RVA: 0x0005DAF8 File Offset: 0x0005BCF8
	private void Server_ReplayPlayerSpawned(in ReplayPlayerSpawned playerSpawned)
	{
		ulong ownerClientId = playerSpawned.OwnerClientId;
		PlayerGameState gameState = playerSpawned.GameState;
		PlayerCustomizationState customizationState = playerSpawned.CustomizationState;
		PlayerHandedness handedness = playerSpawned.Handedness;
		FixedString32Bytes fixedString32Bytes = playerSpawned.SteamId;
		string steamId = fixedString32Bytes.ToString();
		fixedString32Bytes = playerSpawned.Username;
		EventManager.Trigger<PlayerSpawnRequested>(new PlayerSpawnRequested(ownerClientId, gameState, customizationState, handedness, steamId, fixedString32Bytes.ToString(), playerSpawned.Number, playerSpawned.PatreonLevel, playerSpawned.AdminLevel, playerSpawned.Mmr, playerSpawned.IsPatreonLevelHidden, playerSpawned.IsAdminLevelHidden, playerSpawned.IsMuted, false, true, false, null));
	}

	// Token: 0x06002250 RID: 8784 RVA: 0x0005DB80 File Offset: 0x0005BD80
	private void Server_ReplayPlayerDespawned(in ReplayPlayerDespawned playerDespawned)
	{
		Player player;
		if (!this.Server_TryGetReplayPlayer(playerDespawned.OwnerClientId, out player))
		{
			return;
		}
		this.bindings.RemovePlayer(player);
		player.NetworkObject.Despawn(true);
		ReplayPlayback.Logger.Info(string.Format("Despawned replay player {0}", player.OwnerClientId));
	}

	// Token: 0x06002251 RID: 8785 RVA: 0x0005DBD8 File Offset: 0x0005BDD8
	private void Server_ReplayPlayerBodySpawned(in ReplayPlayerBodySpawned playerBodySpawned)
	{
		Player player;
		if (!this.Server_TryGetReplayPlayer(playerBodySpawned.OwnerClientId, out player))
		{
			return;
		}
		Player player2 = player;
		PlayerGameState gameState = playerBodySpawned.GameState;
		PlayerCustomizationState customizationState = playerBodySpawned.CustomizationState;
		FixedString32Bytes username = playerBodySpawned.Username;
		player2.Server_ApplyReplayBodySpawn(gameState, customizationState, username.ToString(), playerBodySpawned.Number);
		player.Server_SpawnPlayerBody(playerBodySpawned.Position, playerBodySpawned.Rotation, player.Role);
		if (!player.PlayerBody)
		{
			return;
		}
		this.Server_BindDrivenPose(player.PlayerBody.SynchronizedObject, playerBodySpawned.PoseTrack);
		this.bindings.AddPlayerBody(player.PlayerBody, playerBodySpawned.StateTrack, playerBodySpawned.InputTrack);
	}

	// Token: 0x06002252 RID: 8786 RVA: 0x0005DC7C File Offset: 0x0005BE7C
	private void Server_ReplayPlayerBodyDespawned(in ReplayPlayerBodyDespawned playerBodyDespawned)
	{
		Player player;
		if (!this.Server_TryGetReplayPlayer(playerBodyDespawned.OwnerClientId, out player))
		{
			return;
		}
		if (!player.PlayerBody)
		{
			return;
		}
		this.bindings.RemovePlayerBody(player.PlayerBody);
		player.Server_DespawnPlayerBody();
	}

	// Token: 0x06002253 RID: 8787 RVA: 0x0005DCC0 File Offset: 0x0005BEC0
	private void Server_ReplayStickSpawned(in ReplayStickSpawned stickSpawned)
	{
		Player player;
		if (!this.Server_TryGetReplayPlayer(stickSpawned.OwnerClientId, out player))
		{
			return;
		}
		player.Server_SpawnStick(stickSpawned.Position, stickSpawned.Rotation, player.Role);
		if (!player.Stick)
		{
			return;
		}
		this.Server_BindDrivenPose(player.Stick.SynchronizedObject, stickSpawned.PoseTrack);
	}

	// Token: 0x06002254 RID: 8788 RVA: 0x0005DD1C File Offset: 0x0005BF1C
	private void Server_ReplayStickDespawned(in ReplayStickDespawned stickDespawned)
	{
		Player player;
		if (!this.Server_TryGetReplayPlayer(stickDespawned.OwnerClientId, out player))
		{
			return;
		}
		if (!player.Stick)
		{
			return;
		}
		this.bindings.RemovePose(player.Stick.SynchronizedObject);
		player.Server_DespawnStick();
	}

	// Token: 0x06002255 RID: 8789 RVA: 0x0005DD64 File Offset: 0x0005BF64
	private void Server_ReplayPuckSpawned(in ReplayPuckSpawned puckSpawned)
	{
		ulong recordedNetworkObjectId = puckSpawned.NetworkObjectId;
		ReplayTrack<ReplayPoseSample> poseTrack = puckSpawned.PoseTrack;
		EventManager.Trigger<PuckSpawnRequested>(new PuckSpawnRequested(puckSpawned.Position, puckSpawned.Rotation, true, delegate(Puck puck)
		{
			this.Server_BindReplayPuck(recordedNetworkObjectId, poseTrack, puck);
		}));
	}

	// Token: 0x06002256 RID: 8790 RVA: 0x0005DDB9 File Offset: 0x0005BFB9
	private void Server_BindReplayPuck(ulong recordedNetworkObjectId, ReplayTrack<ReplayPoseSample> poseTrack, Puck puck)
	{
		this.pucksByRecordedNetworkObjectId[recordedNetworkObjectId] = puck;
		this.Server_BindDrivenPose(puck.SynchronizedObject, poseTrack);
	}

	// Token: 0x06002257 RID: 8791 RVA: 0x0005DDD8 File Offset: 0x0005BFD8
	private void Server_ReplayPuckDespawned(in ReplayPuckDespawned puckDespawned)
	{
		Puck puck;
		if (!this.pucksByRecordedNetworkObjectId.TryGetValue(puckDespawned.NetworkObjectId, out puck) || !puck)
		{
			return;
		}
		this.pucksByRecordedNetworkObjectId.Remove(puckDespawned.NetworkObjectId);
		this.bindings.RemovePose(puck.SynchronizedObject);
		EventManager.Trigger<PuckDespawnRequested>(new PuckDespawnRequested(puck));
	}

	// Token: 0x06002258 RID: 8792 RVA: 0x0005DE31 File Offset: 0x0005C031
	private static void Server_ReplaySlowMotion(in ReplaySlowMotion slowMotion)
	{
		EventManager.Trigger<ReplaySlowMotionReached>(new ReplaySlowMotionReached(slowMotion));
	}

	// Token: 0x06002259 RID: 8793 RVA: 0x0005DE43 File Offset: 0x0005C043
	private static void Server_ReplayCellyCam(in ReplayCellyCam cellyCam)
	{
		EventManager.Trigger<ReplayCellyCamReached>(new ReplayCellyCamReached(cellyCam.OwnerClientId));
	}

	// Token: 0x0600225A RID: 8794 RVA: 0x0005DE55 File Offset: 0x0005C055
	private void Server_BindDrivenPose(SynchronizedObject synchronizedObject, ReplayTrack<ReplayPoseSample> poseTrack)
	{
		this.bindings.AddPose(synchronizedObject, poseTrack);
		synchronizedObject.DriveExternally(SynchronizedObjectDriveCadence.PerTick);
	}

	// Token: 0x0600225B RID: 8795 RVA: 0x0005DE6B File Offset: 0x0005C06B
	private bool Server_TryGetReplayPlayer(ulong recordedClientId, out Player player)
	{
		player = PlayerRegistry.GetReplayPlayerByClientId(recordedClientId);
		return player;
	}

	// Token: 0x0600225C RID: 8796 RVA: 0x0005DE7C File Offset: 0x0005C07C
	private void Server_Dispose()
	{
		this.Server_DespawnReplayObjects();
		this.recording = null;
		this.tick = 0;
		this.eventIndex = 0;
		this.bindings.Clear();
		this.pucksByRecordedNetworkObjectId.Clear();
	}

	// Token: 0x0600225D RID: 8797 RVA: 0x0005DEB0 File Offset: 0x0005C0B0
	private void Server_DespawnReplayObjects()
	{
		foreach (Player player in PlayerRegistry.GetReplayPlayers().ToList<Player>())
		{
			if (player.PlayerBody)
			{
				player.Server_DespawnPlayerBody();
			}
			if (player.Stick)
			{
				player.Server_DespawnStick();
			}
			player.NetworkObject.Despawn(true);
			ReplayPlayback.Logger.Info(string.Format("Despawned replay player {0}", player.OwnerClientId));
		}
		foreach (Puck puck in PuckRegistry.GetReplayPucks().ToList<Puck>())
		{
			ulong networkObjectId = puck.NetworkObjectId;
			EventManager.Trigger<PuckDespawnRequested>(new PuckDespawnRequested(puck));
			ReplayPlayback.Logger.Info(string.Format("Despawned replay puck {0}", networkObjectId));
		}
	}

	// Token: 0x04000DA3 RID: 3491
	[NoAutoStaticsCleanup]
	private static readonly global::Logger Logger = new global::Logger("ReplayPlayback");

	// Token: 0x04000DA5 RID: 3493
	private ReplayRecording recording;

	// Token: 0x04000DA6 RID: 3494
	private int tick;

	// Token: 0x04000DA7 RID: 3495
	private int eventIndex;

	// Token: 0x04000DA8 RID: 3496
	private ReplayBindings bindings = new ReplayBindings();

	// Token: 0x04000DA9 RID: 3497
	private Dictionary<ulong, Puck> pucksByRecordedNetworkObjectId = new Dictionary<ulong, Puck>();

	// Token: 0x04000DAA RID: 3498
	private Dictionary<ulong, ReplayPlayerSpawned> seekPlayers = new Dictionary<ulong, ReplayPlayerSpawned>();

	// Token: 0x04000DAB RID: 3499
	private Dictionary<ulong, ReplayPlayerBodySpawned> seekPlayerBodies = new Dictionary<ulong, ReplayPlayerBodySpawned>();

	// Token: 0x04000DAC RID: 3500
	private Dictionary<ulong, ReplayStickSpawned> seekSticks = new Dictionary<ulong, ReplayStickSpawned>();

	// Token: 0x04000DAD RID: 3501
	private Dictionary<ulong, ReplayPuckSpawned> seekPucks = new Dictionary<ulong, ReplayPuckSpawned>();
}
