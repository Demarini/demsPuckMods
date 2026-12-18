using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Pool;

public class ReplayRecorder : MonoBehaviour
{
	[NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("ReplayRecorder");

	private readonly EventListener eventListener = new EventListener();

	[Header("Settings")]
	[Tooltip("Seconds of motion always available to play back. Older samples are dropped as recording continues, so memory stays flat however long a period runs. Must exceed the Replay phase duration, or a replay will show objects frozen at their spawn pose. Zero keeps the entire recording, which is what writing a whole match to a file will need.")]
	[SerializeField]
	private float retainedSeconds = 20f;

	private float tickInterval;

	private ReplayRecording recording = new ReplayRecording();

	private ReplayBindings bindings = new ReplayBindings();

	private readonly ObjectPool<ReplayPoseSample[]> poseChunkPool = ReplayTrack<ReplayPoseSample>.CreateChunkPool();

	private readonly ObjectPool<ReplayPlayerBodyStateSample[]> stateChunkPool = ReplayTrack<ReplayPlayerBodyStateSample>.CreateChunkPool();

	private readonly ObjectPool<ReplayPlayerInputSample[]> inputChunkPool = ReplayTrack<ReplayPlayerInputSample>.CreateChunkPool();

	[HideInInspector]
	public bool IsRecording { get; private set; }

	[HideInInspector]
	public int Tick => recording.TickCount;

	private void Awake()
	{
		eventListener.Subscribe<PlayerSpawned>(OnPlayerSpawned);
		eventListener.Subscribe<PlayerDespawned>(OnPlayerDespawned);
		eventListener.Subscribe<PlayerBodySpawned>(OnPlayerBodySpawned);
		eventListener.Subscribe<PlayerBodyDespawned>(OnPlayerBodyDespawned);
		eventListener.Subscribe<StickSpawned>(OnStickSpawned);
		eventListener.Subscribe<StickDespawned>(OnStickDespawned);
		eventListener.Subscribe<PuckSpawned>(OnPuckSpawned);
		eventListener.Subscribe<PuckDespawned>(OnPuckDespawned);
		PhysicsManager.OnAfterSimulate += Server_OnAfterSimulate;
	}

	private void OnDestroy()
	{
		PhysicsManager.OnAfterSimulate -= Server_OnAfterSimulate;
		eventListener.Dispose();
	}

	private void Server_OnAfterSimulate(float deltaTime)
	{
		if (!(NetworkManager.Singleton == null) && NetworkManager.Singleton.IsServer)
		{
			tickInterval = deltaTime;
			if (IsRecording)
			{
				Server_Tick();
				recording.TickCount++;
			}
		}
	}

	public void Server_StartRecording()
	{
		if (NetworkManager.Singleton.IsServer && !IsRecording)
		{
			recording.Release();
			recording = new ReplayRecording();
			bindings.Clear();
			IsRecording = true;
			Logger.Info("Replay recording started");
			Server_SeedFromWorld();
		}
	}

	public void Server_StopRecording()
	{
		if (IsRecording)
		{
			Logger.Info("Replay recording stopped");
			IsRecording = false;
		}
	}

	public ReplayRecording Server_TakeRecording()
	{
		ReplayRecording result = recording;
		recording = new ReplayRecording();
		bindings.Clear();
		if (IsRecording)
		{
			Server_SeedFromWorld();
		}
		return result;
	}

	public int Server_GetTicks(float seconds)
	{
		if (tickInterval <= 0f)
		{
			return 0;
		}
		return Mathf.RoundToInt(seconds / tickInterval);
	}

	public float Server_GetPlaybackSeconds(int fromTick, int toTick)
	{
		using SlowMotionForecast slowMotionForecast = new SlowMotionForecast();
		for (int i = recording.GetIndexAtOrAfterTick(fromTick); i < recording.Events.Count; i++)
		{
			ReplayDiscreteEvent replayDiscreteEvent = recording.Events[i];
			if (replayDiscreteEvent.Tick > toTick)
			{
				break;
			}
			if (replayDiscreteEvent.Type == ReplayEventType.SlowMotion)
			{
				slowMotionForecast.AdvanceToGameSeconds((float)(replayDiscreteEvent.Tick - fromTick) * tickInterval);
				slowMotionForecast.StartSlowMotion((SlowMotion)replayDiscreteEvent.Data);
			}
		}
		slowMotionForecast.AdvanceToGameSeconds((float)(toTick - fromTick) * tickInterval);
		return slowMotionForecast.AppSeconds;
	}

	private int Server_GetRetainedTicks()
	{
		if (retainedSeconds <= 0f)
		{
			return 0;
		}
		return Server_GetTicks(retainedSeconds);
	}

	private void Server_SeedFromWorld()
	{
		foreach (Player player in PlayerRegistry.GetPlayers())
		{
			Server_AddPlayerSpawnedEvent(player);
			if ((bool)player.PlayerBody)
			{
				Server_AddPlayerBodySpawnedEvent(player.PlayerBody);
			}
			if ((bool)player.Stick)
			{
				Server_AddStickSpawnedEvent(player.Stick);
			}
		}
		foreach (Puck puck in PuckRegistry.GetPucks())
		{
			Server_AddPuckSpawnedEvent(puck);
		}
	}

	private void Server_Tick()
	{
		foreach (ReplayPoseBinding poseBinding in bindings.PoseBindings)
		{
			if ((bool)poseBinding.SynchronizedObject)
			{
				poseBinding.Track.Append(Tick, Server_GetPoseSample(poseBinding.SynchronizedObject));
			}
		}
		foreach (ReplayPlayerBodyBinding playerBodyBinding in bindings.PlayerBodyBindings)
		{
			if ((bool)playerBodyBinding.PlayerBody && (bool)playerBodyBinding.PlayerBody.Player)
			{
				playerBodyBinding.StateTrack.Append(Tick, Server_GetPlayerBodyStateSample(playerBodyBinding.PlayerBody));
				playerBodyBinding.InputTrack.Append(Tick, Server_GetPlayerInputSample(playerBodyBinding.PlayerBody.Player));
			}
		}
	}

	private static ReplayPoseSample Server_GetPoseSample(SynchronizedObject synchronizedObject)
	{
		return new ReplayPoseSample
		{
			Position = synchronizedObject.Rigidbody.position,
			Rotation = synchronizedObject.Rigidbody.rotation,
			LinearVelocity = synchronizedObject.GetLinearVelocityAtPosition(),
			AngularVelocity = synchronizedObject.Rigidbody.angularVelocity
		};
	}

	private static ReplayPlayerBodyStateSample Server_GetPlayerBodyStateSample(PlayerBody playerBody)
	{
		return new ReplayPlayerBodyStateSample
		{
			Stamina = playerBody.Stamina,
			Speed = playerBody.Speed,
			IsSprinting = playerBody.IsSprinting,
			IsSliding = playerBody.IsSliding,
			IsStopping = playerBody.IsStopping,
			IsExtendedLeft = playerBody.IsExtendedLeft,
			IsExtendedRight = playerBody.IsExtendedRight
		};
	}

	private static ReplayPlayerInputSample Server_GetPlayerInputSample(Player player)
	{
		return new ReplayPlayerInputSample
		{
			LookAngleInput = player.PlayerInput.LookAngleInput.ServerValue,
			BladeAngleInput = player.PlayerInput.BladeAngleInput.ServerValue,
			TrackInput = player.PlayerInput.TrackInput.ServerValue,
			LookInput = player.PlayerInput.LookInput.ServerValue
		};
	}

	private void Server_AddReplayEvent(ReplayEventType eventType, object eventData)
	{
		Server_AddReplayEventAtTick(Tick, eventType, eventData);
	}

	public void Server_AddReplayEventAtTick(int tick, ReplayEventType eventType, object eventData)
	{
		if (NetworkManager.Singleton.IsServer && IsRecording && tick >= 0)
		{
			recording.AddEvent(tick, eventType, eventData);
		}
	}

	private void Server_AddPlayerSpawnedEvent(Player player)
	{
		if (NetworkManager.Singleton.IsServer && IsRecording)
		{
			Server_AddReplayEvent(ReplayEventType.PlayerSpawned, new ReplayPlayerSpawned
			{
				OwnerClientId = player.OwnerClientId,
				GameState = player.GameState,
				CustomizationState = player.CustomizationState,
				Handedness = player.Handedness,
				SteamId = player.SteamId,
				Username = player.Username,
				Number = player.Number,
				SupporterLevel = player.SupporterLevel,
				AdminLevel = player.AdminLevel,
				Mmr = player.Mmr,
				IsSupporterLevelHidden = player.IsSupporterLevelHidden,
				IsAdminLevelHidden = player.IsAdminLevelHidden,
				IsMuted = player.IsMuted
			});
		}
	}

	private void Server_AddPlayerDespawnedEvent(Player player)
	{
		if (NetworkManager.Singleton.IsServer && IsRecording)
		{
			bindings.RemovePlayer(player);
			Server_AddReplayEvent(ReplayEventType.PlayerDespawned, new ReplayPlayerDespawned
			{
				OwnerClientId = player.OwnerClientId
			});
		}
	}

	private void Server_AddPlayerBodySpawnedEvent(PlayerBody playerBody)
	{
		if (NetworkManager.Singleton.IsServer && IsRecording)
		{
			int retainedTicks = Server_GetRetainedTicks();
			ReplayTrack<ReplayPoseSample> replayTrack = recording.AddTrack(retainedTicks, poseChunkPool);
			ReplayTrack<ReplayPlayerBodyStateSample> stateTrack = recording.AddTrack(retainedTicks, stateChunkPool);
			ReplayTrack<ReplayPlayerInputSample> inputTrack = recording.AddTrack(retainedTicks, inputChunkPool);
			bindings.AddPose(playerBody.SynchronizedObject, replayTrack);
			bindings.AddPlayerBody(playerBody, stateTrack, inputTrack);
			Server_AddReplayEvent(ReplayEventType.PlayerBodySpawned, new ReplayPlayerBodySpawned
			{
				OwnerClientId = playerBody.OwnerClientId,
				Position = playerBody.transform.position,
				Rotation = playerBody.transform.rotation,
				GameState = playerBody.Player.GameState,
				CustomizationState = playerBody.Player.CustomizationState,
				Username = playerBody.Player.Username,
				Number = playerBody.Player.Number,
				PoseTrack = replayTrack,
				StateTrack = stateTrack,
				InputTrack = inputTrack
			});
		}
	}

	private void Server_AddPlayerBodyDespawnedEvent(PlayerBody playerBody)
	{
		if (NetworkManager.Singleton.IsServer && IsRecording)
		{
			bindings.RemovePlayerBody(playerBody);
			Server_AddReplayEvent(ReplayEventType.PlayerBodyDespawned, new ReplayPlayerBodyDespawned
			{
				OwnerClientId = playerBody.OwnerClientId
			});
		}
	}

	private void Server_AddStickSpawnedEvent(Stick stick)
	{
		if (NetworkManager.Singleton.IsServer && IsRecording)
		{
			ReplayTrack<ReplayPoseSample> replayTrack = recording.AddTrack(Server_GetRetainedTicks(), poseChunkPool);
			bindings.AddPose(stick.SynchronizedObject, replayTrack);
			Server_AddReplayEvent(ReplayEventType.StickSpawned, new ReplayStickSpawned
			{
				OwnerClientId = stick.OwnerClientId,
				Position = stick.transform.position,
				Rotation = stick.transform.rotation,
				PoseTrack = replayTrack
			});
		}
	}

	private void Server_AddStickDespawnedEvent(Stick stick)
	{
		if (NetworkManager.Singleton.IsServer && IsRecording)
		{
			bindings.RemovePose(stick.SynchronizedObject);
			Server_AddReplayEvent(ReplayEventType.StickDespawned, new ReplayStickDespawned
			{
				OwnerClientId = stick.OwnerClientId
			});
		}
	}

	private void Server_AddPuckSpawnedEvent(Puck puck)
	{
		if (NetworkManager.Singleton.IsServer && IsRecording)
		{
			ReplayTrack<ReplayPoseSample> replayTrack = recording.AddTrack(Server_GetRetainedTicks(), poseChunkPool);
			bindings.AddPose(puck.SynchronizedObject, replayTrack);
			Server_AddReplayEvent(ReplayEventType.PuckSpawned, new ReplayPuckSpawned
			{
				NetworkObjectId = puck.NetworkObjectId,
				Position = puck.transform.position,
				Rotation = puck.transform.rotation,
				PoseTrack = replayTrack
			});
		}
	}

	private void Server_AddPuckDespawnedEvent(Puck puck)
	{
		if (NetworkManager.Singleton.IsServer && IsRecording)
		{
			bindings.RemovePose(puck.SynchronizedObject);
			Server_AddReplayEvent(ReplayEventType.PuckDespawned, new ReplayPuckDespawned
			{
				NetworkObjectId = puck.NetworkObjectId
			});
		}
	}

	private void OnPlayerSpawned(PlayerSpawned message)
	{
		Player player = message.Player;
		if (NetworkManager.Singleton.IsServer && !player.IsReplay)
		{
			Server_AddPlayerSpawnedEvent(player);
		}
	}

	private void OnPlayerDespawned(PlayerDespawned message)
	{
		Player player = message.Player;
		if (NetworkManager.Singleton.IsServer && !player.IsReplay)
		{
			Server_AddPlayerDespawnedEvent(player);
		}
	}

	private void OnPlayerBodySpawned(PlayerBodySpawned message)
	{
		PlayerBody playerBody = message.PlayerBody;
		if (NetworkManager.Singleton.IsServer && !playerBody.Player.IsReplay)
		{
			Server_AddPlayerBodySpawnedEvent(playerBody);
		}
	}

	private void OnPlayerBodyDespawned(PlayerBodyDespawned message)
	{
		PlayerBody playerBody = message.PlayerBody;
		if (NetworkManager.Singleton.IsServer && !(playerBody.Player == null) && !playerBody.Player.IsReplay)
		{
			Server_AddPlayerBodyDespawnedEvent(playerBody);
		}
	}

	private void OnStickSpawned(StickSpawned message)
	{
		Stick stick = message.Stick;
		if (NetworkManager.Singleton.IsServer && !stick.Player.IsReplay)
		{
			Server_AddStickSpawnedEvent(stick);
		}
	}

	private void OnStickDespawned(StickDespawned message)
	{
		Stick stick = message.Stick;
		if (NetworkManager.Singleton.IsServer && !(stick.Player == null) && !stick.Player.IsReplay)
		{
			Server_AddStickDespawnedEvent(stick);
		}
	}

	private void OnPuckSpawned(PuckSpawned message)
	{
		Puck puck = message.Puck;
		if (NetworkManager.Singleton.IsServer && !puck.IsReplay)
		{
			Server_AddPuckSpawnedEvent(puck);
		}
	}

	private void OnPuckDespawned(PuckDespawned message)
	{
		Puck puck = message.Puck;
		if (NetworkManager.Singleton.IsServer && !puck.IsReplay)
		{
			Server_AddPuckDespawnedEvent(puck);
		}
	}
}
