using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public class ReplayPlayback : MonoBehaviour
{
	[NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("ReplayPlayback");

	private ReplayRecording recording;

	private int tick;

	private int eventIndex;

	private ReplayBindings bindings = new ReplayBindings();

	private Dictionary<ulong, Puck> pucksByRecordedNetworkObjectId = new Dictionary<ulong, Puck>();

	private Dictionary<ulong, ReplayPlayerSpawned> seekPlayers = new Dictionary<ulong, ReplayPlayerSpawned>();

	private Dictionary<ulong, ReplayPlayerBodySpawned> seekPlayerBodies = new Dictionary<ulong, ReplayPlayerBodySpawned>();

	private Dictionary<ulong, ReplayStickSpawned> seekSticks = new Dictionary<ulong, ReplayStickSpawned>();

	private Dictionary<ulong, ReplayPuckSpawned> seekPucks = new Dictionary<ulong, ReplayPuckSpawned>();

	[HideInInspector]
	public bool IsReplaying { get; private set; }

	private void Awake()
	{
		PhysicsManager.OnBeforeSimulate += Server_OnBeforeSimulate;
	}

	private void OnDestroy()
	{
		PhysicsManager.OnBeforeSimulate -= Server_OnBeforeSimulate;
	}

	private void Server_OnBeforeSimulate(float deltaTime)
	{
		if (!(NetworkManager.Singleton == null) && NetworkManager.Singleton.IsServer && IsReplaying)
		{
			if (tick >= recording.LastTick)
			{
				Server_StopReplay();
				return;
			}
			tick++;
			Server_ApplyEvents();
			Server_ApplyStateSamples();
			Server_DrivePoses();
		}
	}

	public void Server_StartReplay(ReplayRecording replayRecording, int fromTick)
	{
		if (!NetworkManager.Singleton.IsServer || IsReplaying || replayRecording.TickCount == 0)
		{
			replayRecording.Release();
			return;
		}
		recording = replayRecording;
		tick = Mathf.Clamp(fromTick, 0, recording.LastTick);
		eventIndex = recording.GetIndexAtOrAfterTick(tick);
		IsReplaying = true;
		Server_SpawnWorldAtTick();
		Server_ApplyEvents();
		Server_ApplyStateSamples();
		Server_DrivePoses();
	}

	public void Server_StopReplay()
	{
		if (IsReplaying)
		{
			IsReplaying = false;
			EventManager.Trigger<ReplayPlaybackStopped>();
			Server_Dispose();
		}
	}

	private void Server_ApplyEvents()
	{
		while (eventIndex < recording.Events.Count && recording.Events[eventIndex].Tick <= tick)
		{
			ReplayDiscreteEvent replayDiscreteEvent = recording.Events[eventIndex];
			eventIndex++;
			Server_ReplayEvent(replayDiscreteEvent.Type, replayDiscreteEvent.Data);
		}
	}

	private void Server_ApplyStateSamples()
	{
		foreach (ReplayPlayerBodyBinding playerBodyBinding in bindings.PlayerBodyBindings)
		{
			if ((bool)playerBodyBinding.PlayerBody && (bool)playerBodyBinding.PlayerBody.Player)
			{
				if (playerBodyBinding.StateTrack.TryGetAtOrBefore(tick, out var sample))
				{
					playerBodyBinding.PlayerBody.Server_ApplyReplayState(in sample);
				}
				if (playerBodyBinding.InputTrack.TryGetAtOrBefore(tick, out var sample2))
				{
					Server_ApplyPlayerInput(playerBodyBinding.PlayerBody.Player, in sample2);
				}
			}
		}
	}

	private void Server_DrivePoses()
	{
		foreach (ReplayPoseBinding poseBinding in bindings.PoseBindings)
		{
			if ((bool)poseBinding.SynchronizedObject && poseBinding.Track.TryGetAtOrBefore(tick, out var sample))
			{
				poseBinding.SynchronizedObject.SetDrivenPose(Server_GetPose(in sample));
			}
		}
	}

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

	private static void Server_ApplyPlayerInput(Player player, in ReplayPlayerInputSample inputSample)
	{
		player.PlayerInput.LookAngleInput.ClientValue = inputSample.LookAngleInput;
		player.PlayerInput.BladeAngleInput.ClientValue = inputSample.BladeAngleInput;
		player.PlayerInput.TrackInput.ClientValue = inputSample.TrackInput;
		player.PlayerInput.LookInput.ClientValue = inputSample.LookInput;
	}

	private void Server_SpawnWorldAtTick()
	{
		Server_CollectSurvivors();
		Server_SpawnSurvivingPlayers();
		Server_SpawnSurvivingPlayerBodies();
		Server_SpawnSurvivingSticks();
		Server_SpawnSurvivingPucks();
		seekPlayers.Clear();
		seekPlayerBodies.Clear();
		seekSticks.Clear();
		seekPucks.Clear();
	}

	private void Server_CollectSurvivors()
	{
		for (int i = 0; i < eventIndex; i++)
		{
			ReplayDiscreteEvent replayDiscreteEvent = recording.Events[i];
			Server_CollectSurvivorEvent(replayDiscreteEvent.Type, replayDiscreteEvent.Data);
		}
	}

	private void Server_CollectSurvivorEvent(ReplayEventType eventType, object eventData)
	{
		switch (eventType)
		{
		case ReplayEventType.PlayerSpawned:
		{
			ReplayPlayerSpawned value4 = (ReplayPlayerSpawned)eventData;
			seekPlayers[value4.OwnerClientId] = value4;
			break;
		}
		case ReplayEventType.PlayerDespawned:
		{
			ReplayPlayerDespawned replayPlayerDespawned = (ReplayPlayerDespawned)eventData;
			seekPlayers.Remove(replayPlayerDespawned.OwnerClientId);
			seekPlayerBodies.Remove(replayPlayerDespawned.OwnerClientId);
			seekSticks.Remove(replayPlayerDespawned.OwnerClientId);
			break;
		}
		case ReplayEventType.PlayerBodySpawned:
		{
			ReplayPlayerBodySpawned value3 = (ReplayPlayerBodySpawned)eventData;
			seekPlayerBodies[value3.OwnerClientId] = value3;
			break;
		}
		case ReplayEventType.PlayerBodyDespawned:
		{
			ReplayPlayerBodyDespawned replayPlayerBodyDespawned = (ReplayPlayerBodyDespawned)eventData;
			seekPlayerBodies.Remove(replayPlayerBodyDespawned.OwnerClientId);
			break;
		}
		case ReplayEventType.StickSpawned:
		{
			ReplayStickSpawned value2 = (ReplayStickSpawned)eventData;
			seekSticks[value2.OwnerClientId] = value2;
			break;
		}
		case ReplayEventType.StickDespawned:
		{
			ReplayStickDespawned replayStickDespawned = (ReplayStickDespawned)eventData;
			seekSticks.Remove(replayStickDespawned.OwnerClientId);
			break;
		}
		case ReplayEventType.PuckSpawned:
		{
			ReplayPuckSpawned value = (ReplayPuckSpawned)eventData;
			seekPucks[value.NetworkObjectId] = value;
			break;
		}
		case ReplayEventType.PuckDespawned:
		{
			ReplayPuckDespawned replayPuckDespawned = (ReplayPuckDespawned)eventData;
			seekPucks.Remove(replayPuckDespawned.NetworkObjectId);
			break;
		}
		}
	}

	private void Server_SpawnSurvivingPlayers()
	{
		foreach (KeyValuePair<ulong, ReplayPlayerSpawned> seekPlayer in seekPlayers)
		{
			Server_ReplayPlayerSpawned(seekPlayer.Value);
		}
	}

	private void Server_SpawnSurvivingPlayerBodies()
	{
		foreach (KeyValuePair<ulong, ReplayPlayerBodySpawned> seekPlayerBody in seekPlayerBodies)
		{
			ReplayPlayerBodySpawned playerBodySpawned = seekPlayerBody.Value;
			Server_ApplyPoseAtTick(playerBodySpawned.PoseTrack, ref playerBodySpawned.Position, ref playerBodySpawned.Rotation);
			Server_ReplayPlayerBodySpawned(in playerBodySpawned);
		}
	}

	private void Server_SpawnSurvivingSticks()
	{
		foreach (KeyValuePair<ulong, ReplayStickSpawned> seekStick in seekSticks)
		{
			ReplayStickSpawned stickSpawned = seekStick.Value;
			Server_ApplyPoseAtTick(stickSpawned.PoseTrack, ref stickSpawned.Position, ref stickSpawned.Rotation);
			Server_ReplayStickSpawned(in stickSpawned);
		}
	}

	private void Server_SpawnSurvivingPucks()
	{
		foreach (KeyValuePair<ulong, ReplayPuckSpawned> seekPuck in seekPucks)
		{
			ReplayPuckSpawned puckSpawned = seekPuck.Value;
			Server_ApplyPoseAtTick(puckSpawned.PoseTrack, ref puckSpawned.Position, ref puckSpawned.Rotation);
			Server_ReplayPuckSpawned(in puckSpawned);
		}
	}

	private void Server_ApplyPoseAtTick(ReplayTrack<ReplayPoseSample> poseTrack, ref Vector3 position, ref Quaternion rotation)
	{
		if (Server_TryGetPoseSampleAtTick(poseTrack, out var poseSample))
		{
			position = poseSample.Position;
			rotation = poseSample.Rotation;
		}
	}

	private bool Server_TryGetPoseSampleAtTick(ReplayTrack<ReplayPoseSample> poseTrack, out ReplayPoseSample poseSample)
	{
		poseSample = default(ReplayPoseSample);
		return poseTrack?.TryGetAtOrBefore(tick, out poseSample) ?? false;
	}

	private void Server_ReplayEvent(ReplayEventType eventType, object eventData)
	{
		switch (eventType)
		{
		case ReplayEventType.PlayerSpawned:
			Server_ReplayPlayerSpawned((ReplayPlayerSpawned)eventData);
			break;
		case ReplayEventType.PlayerDespawned:
			Server_ReplayPlayerDespawned((ReplayPlayerDespawned)eventData);
			break;
		case ReplayEventType.PlayerBodySpawned:
			Server_ReplayPlayerBodySpawned((ReplayPlayerBodySpawned)eventData);
			break;
		case ReplayEventType.PlayerBodyDespawned:
			Server_ReplayPlayerBodyDespawned((ReplayPlayerBodyDespawned)eventData);
			break;
		case ReplayEventType.StickSpawned:
			Server_ReplayStickSpawned((ReplayStickSpawned)eventData);
			break;
		case ReplayEventType.StickDespawned:
			Server_ReplayStickDespawned((ReplayStickDespawned)eventData);
			break;
		case ReplayEventType.PuckSpawned:
			Server_ReplayPuckSpawned((ReplayPuckSpawned)eventData);
			break;
		case ReplayEventType.PuckDespawned:
			Server_ReplayPuckDespawned((ReplayPuckDespawned)eventData);
			break;
		case ReplayEventType.SlowMotion:
			Server_ReplaySlowMotion((SlowMotion)eventData);
			break;
		case ReplayEventType.CellyCam:
			Server_ReplayCellyCam((ReplayCellyCam)eventData);
			break;
		}
	}

	private void Server_ReplayPlayerSpawned(in ReplayPlayerSpawned playerSpawned)
	{
		EventManager.Trigger(new PlayerSpawnRequested(playerSpawned.OwnerClientId, playerSpawned.GameState, playerSpawned.CustomizationState, playerSpawned.Handedness, playerSpawned.SteamId.ToString(), playerSpawned.Username.ToString(), playerSpawned.Number, playerSpawned.SupporterLevel, playerSpawned.AdminLevel, playerSpawned.Mmr, playerSpawned.IsSupporterLevelHidden, playerSpawned.IsAdminLevelHidden, playerSpawned.IsMuted, IsServerAdmin: false, IsReplay: true));
	}

	private void Server_ReplayPlayerDespawned(in ReplayPlayerDespawned playerDespawned)
	{
		if (Server_TryGetReplayPlayer(playerDespawned.OwnerClientId, out var player))
		{
			bindings.RemovePlayer(player);
			player.NetworkObject.Despawn();
			Logger.Info($"Despawned replay player {player.OwnerClientId}");
		}
	}

	private void Server_ReplayPlayerBodySpawned(in ReplayPlayerBodySpawned playerBodySpawned)
	{
		if (Server_TryGetReplayPlayer(playerBodySpawned.OwnerClientId, out var player))
		{
			player.Server_ApplyReplayBodySpawn(playerBodySpawned.GameState, playerBodySpawned.CustomizationState, playerBodySpawned.Username.ToString(), playerBodySpawned.Number);
			player.Server_SpawnPlayerBody(playerBodySpawned.Position, playerBodySpawned.Rotation, player.Role);
			if ((bool)player.PlayerBody)
			{
				Server_BindDrivenPose(player.PlayerBody.SynchronizedObject, playerBodySpawned.PoseTrack);
				bindings.AddPlayerBody(player.PlayerBody, playerBodySpawned.StateTrack, playerBodySpawned.InputTrack);
			}
		}
	}

	private void Server_ReplayPlayerBodyDespawned(in ReplayPlayerBodyDespawned playerBodyDespawned)
	{
		if (Server_TryGetReplayPlayer(playerBodyDespawned.OwnerClientId, out var player) && (bool)player.PlayerBody)
		{
			bindings.RemovePlayerBody(player.PlayerBody);
			player.Server_DespawnPlayerBody();
		}
	}

	private void Server_ReplayStickSpawned(in ReplayStickSpawned stickSpawned)
	{
		if (Server_TryGetReplayPlayer(stickSpawned.OwnerClientId, out var player))
		{
			player.Server_SpawnStick(stickSpawned.Position, stickSpawned.Rotation, player.Role);
			if ((bool)player.Stick)
			{
				Server_BindDrivenPose(player.Stick.SynchronizedObject, stickSpawned.PoseTrack);
			}
		}
	}

	private void Server_ReplayStickDespawned(in ReplayStickDespawned stickDespawned)
	{
		if (Server_TryGetReplayPlayer(stickDespawned.OwnerClientId, out var player) && (bool)player.Stick)
		{
			bindings.RemovePose(player.Stick.SynchronizedObject);
			player.Server_DespawnStick();
		}
	}

	private void Server_ReplayPuckSpawned(in ReplayPuckSpawned puckSpawned)
	{
		ulong recordedNetworkObjectId = puckSpawned.NetworkObjectId;
		ReplayTrack<ReplayPoseSample> poseTrack = puckSpawned.PoseTrack;
		EventManager.Trigger(new PuckSpawnRequested(puckSpawned.Position, puckSpawned.Rotation, IsReplay: true, delegate(Puck puck)
		{
			Server_BindReplayPuck(recordedNetworkObjectId, poseTrack, puck);
		}));
	}

	private void Server_BindReplayPuck(ulong recordedNetworkObjectId, ReplayTrack<ReplayPoseSample> poseTrack, Puck puck)
	{
		pucksByRecordedNetworkObjectId[recordedNetworkObjectId] = puck;
		Server_BindDrivenPose(puck.SynchronizedObject, poseTrack);
	}

	private void Server_ReplayPuckDespawned(in ReplayPuckDespawned puckDespawned)
	{
		if (pucksByRecordedNetworkObjectId.TryGetValue(puckDespawned.NetworkObjectId, out var value) && (bool)value)
		{
			pucksByRecordedNetworkObjectId.Remove(puckDespawned.NetworkObjectId);
			bindings.RemovePose(value.SynchronizedObject);
			EventManager.Trigger(new PuckDespawnRequested(value));
		}
	}

	private static void Server_ReplaySlowMotion(in SlowMotion slowMotion)
	{
		EventManager.Trigger(new ReplaySlowMotionReached(slowMotion));
	}

	private static void Server_ReplayCellyCam(in ReplayCellyCam cellyCam)
	{
		EventManager.Trigger(new ReplayCellyCamReached(cellyCam.OwnerClientId));
	}

	private void Server_BindDrivenPose(SynchronizedObject synchronizedObject, ReplayTrack<ReplayPoseSample> poseTrack)
	{
		bindings.AddPose(synchronizedObject, poseTrack);
		synchronizedObject.DriveExternally(SynchronizedObjectDriveCadence.PerTick);
	}

	private bool Server_TryGetReplayPlayer(ulong recordedClientId, out Player player)
	{
		player = PlayerRegistry.GetReplayPlayerByClientId(recordedClientId);
		return player;
	}

	private void Server_Dispose()
	{
		Server_DespawnReplayObjects();
		recording?.Release();
		recording = null;
		tick = 0;
		eventIndex = 0;
		bindings.Clear();
		pucksByRecordedNetworkObjectId.Clear();
	}

	private void Server_DespawnReplayObjects()
	{
		foreach (Player item in PlayerRegistry.GetReplayPlayers().ToList())
		{
			if ((bool)item.PlayerBody)
			{
				item.Server_DespawnPlayerBody();
			}
			if ((bool)item.Stick)
			{
				item.Server_DespawnStick();
			}
			item.NetworkObject.Despawn();
			Logger.Info($"Despawned replay player {item.OwnerClientId}");
		}
		foreach (Puck item2 in PuckRegistry.GetReplayPucks().ToList())
		{
			ulong networkObjectId = item2.NetworkObjectId;
			EventManager.Trigger(new PuckDespawnRequested(item2));
			Logger.Info($"Despawned replay puck {networkObjectId}");
		}
	}
}
