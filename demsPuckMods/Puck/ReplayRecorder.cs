using System;
using Unity.Netcode;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

// Token: 0x020003CD RID: 973
public class ReplayRecorder : MonoBehaviour
{
	// Token: 0x17000560 RID: 1376
	// (get) Token: 0x060021DA RID: 8666 RVA: 0x0005BD48 File Offset: 0x00059F48
	// (set) Token: 0x060021DB RID: 8667 RVA: 0x0005BD50 File Offset: 0x00059F50
	[HideInInspector]
	public bool IsRecording { get; private set; }

	// Token: 0x17000561 RID: 1377
	// (get) Token: 0x060021DC RID: 8668 RVA: 0x0005BD59 File Offset: 0x00059F59
	[HideInInspector]
	public int Tick
	{
		get
		{
			return this.recording.TickCount;
		}
	}

	// Token: 0x060021DD RID: 8669 RVA: 0x0005BD68 File Offset: 0x00059F68
	private void Awake()
	{
		this.eventListener.Subscribe<PlayerSpawned>(new Action<PlayerSpawned>(this.OnPlayerSpawned));
		this.eventListener.Subscribe<PlayerDespawned>(new Action<PlayerDespawned>(this.OnPlayerDespawned));
		this.eventListener.Subscribe<PlayerBodySpawned>(new Action<PlayerBodySpawned>(this.OnPlayerBodySpawned));
		this.eventListener.Subscribe<PlayerBodyDespawned>(new Action<PlayerBodyDespawned>(this.OnPlayerBodyDespawned));
		this.eventListener.Subscribe<StickSpawned>(new Action<StickSpawned>(this.OnStickSpawned));
		this.eventListener.Subscribe<StickDespawned>(new Action<StickDespawned>(this.OnStickDespawned));
		this.eventListener.Subscribe<PuckSpawned>(new Action<PuckSpawned>(this.OnPuckSpawned));
		this.eventListener.Subscribe<PuckDespawned>(new Action<PuckDespawned>(this.OnPuckDespawned));
		PhysicsManager.OnAfterSimulate += this.Server_OnAfterSimulate;
	}

	// Token: 0x060021DE RID: 8670 RVA: 0x0005BE3E File Offset: 0x0005A03E
	private void OnDestroy()
	{
		PhysicsManager.OnAfterSimulate -= this.Server_OnAfterSimulate;
		this.eventListener.Dispose();
	}

	// Token: 0x060021DF RID: 8671 RVA: 0x0005BE5C File Offset: 0x0005A05C
	private void Server_OnAfterSimulate(float deltaTime)
	{
		if (NetworkManager.Singleton == null || !NetworkManager.Singleton.IsServer)
		{
			return;
		}
		this.tickInterval = deltaTime;
		if (!this.IsRecording)
		{
			return;
		}
		this.Server_Tick();
		this.recording.TickCount++;
	}

	// Token: 0x060021E0 RID: 8672 RVA: 0x0005BEAC File Offset: 0x0005A0AC
	public void Server_StartRecording()
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		if (this.IsRecording)
		{
			return;
		}
		this.recording = new ReplayRecording();
		this.bindings.Clear();
		this.IsRecording = true;
		ReplayRecorder.Logger.Info("Replay recording started");
		this.Server_SeedFromWorld();
	}

	// Token: 0x060021E1 RID: 8673 RVA: 0x0005BF01 File Offset: 0x0005A101
	public void Server_StopRecording()
	{
		if (!this.IsRecording)
		{
			return;
		}
		ReplayRecorder.Logger.Info("Replay recording stopped");
		this.IsRecording = false;
	}

	// Token: 0x060021E2 RID: 8674 RVA: 0x0005BF22 File Offset: 0x0005A122
	public ReplayRecording Server_TakeRecording()
	{
		ReplayRecording result = this.recording;
		this.recording = new ReplayRecording();
		this.bindings.Clear();
		if (this.IsRecording)
		{
			this.Server_SeedFromWorld();
		}
		return result;
	}

	// Token: 0x060021E3 RID: 8675 RVA: 0x0005BF4E File Offset: 0x0005A14E
	public int Server_GetTicks(float seconds)
	{
		if (this.tickInterval <= 0f)
		{
			return 0;
		}
		return Mathf.RoundToInt(seconds / this.tickInterval);
	}

	// Token: 0x060021E4 RID: 8676 RVA: 0x0005BF6C File Offset: 0x0005A16C
	private int Server_GetRetainedTicks()
	{
		if (this.retainedSeconds <= 0f)
		{
			return 0;
		}
		return this.Server_GetTicks(this.retainedSeconds);
	}

	// Token: 0x060021E5 RID: 8677 RVA: 0x0005BF8C File Offset: 0x0005A18C
	private void Server_SeedFromWorld()
	{
		foreach (Player player in PlayerRegistry.GetPlayers(false))
		{
			this.Server_AddPlayerSpawnedEvent(player);
			if (player.PlayerBody)
			{
				this.Server_AddPlayerBodySpawnedEvent(player.PlayerBody);
			}
			if (player.Stick)
			{
				this.Server_AddStickSpawnedEvent(player.Stick);
			}
		}
		foreach (Puck puck in PuckRegistry.GetPucks(false))
		{
			this.Server_AddPuckSpawnedEvent(puck);
		}
	}

	// Token: 0x060021E6 RID: 8678 RVA: 0x0005C048 File Offset: 0x0005A248
	private void Server_Tick()
	{
		foreach (ReplayPoseBinding replayPoseBinding in this.bindings.PoseBindings)
		{
			if (replayPoseBinding.SynchronizedObject)
			{
				ReplayTrack<ReplayPoseSample> track = replayPoseBinding.Track;
				int tick = this.Tick;
				ReplayPoseSample replayPoseSample = ReplayRecorder.Server_GetPoseSample(replayPoseBinding.SynchronizedObject);
				track.Append(tick, replayPoseSample);
			}
		}
		foreach (ReplayPlayerBodyBinding replayPlayerBodyBinding in this.bindings.PlayerBodyBindings)
		{
			if (replayPlayerBodyBinding.PlayerBody && replayPlayerBodyBinding.PlayerBody.Player)
			{
				ReplayTrack<ReplayPlayerBodyStateSample> stateTrack = replayPlayerBodyBinding.StateTrack;
				int tick2 = this.Tick;
				ReplayPlayerBodyStateSample replayPlayerBodyStateSample = ReplayRecorder.Server_GetPlayerBodyStateSample(replayPlayerBodyBinding.PlayerBody);
				stateTrack.Append(tick2, replayPlayerBodyStateSample);
				ReplayTrack<ReplayPlayerInputSample> inputTrack = replayPlayerBodyBinding.InputTrack;
				int tick3 = this.Tick;
				ReplayPlayerInputSample replayPlayerInputSample = ReplayRecorder.Server_GetPlayerInputSample(replayPlayerBodyBinding.PlayerBody.Player);
				inputTrack.Append(tick3, replayPlayerInputSample);
			}
		}
	}

	// Token: 0x060021E7 RID: 8679 RVA: 0x0005C170 File Offset: 0x0005A370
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

	// Token: 0x060021E8 RID: 8680 RVA: 0x0005C1CC File Offset: 0x0005A3CC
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

	// Token: 0x060021E9 RID: 8681 RVA: 0x0005C240 File Offset: 0x0005A440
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

	// Token: 0x060021EA RID: 8682 RVA: 0x0005C2B2 File Offset: 0x0005A4B2
	private void Server_AddReplayEvent(ReplayEventType eventType, object eventData)
	{
		this.Server_AddReplayEventAtTick(this.Tick, eventType, eventData);
	}

	// Token: 0x060021EB RID: 8683 RVA: 0x0005C2C2 File Offset: 0x0005A4C2
	public void Server_AddReplayEventAtTick(int tick, ReplayEventType eventType, object eventData)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		if (!this.IsRecording)
		{
			return;
		}
		if (tick < 0)
		{
			return;
		}
		this.recording.AddEvent(tick, eventType, eventData);
	}

	// Token: 0x060021EC RID: 8684 RVA: 0x0005C2F0 File Offset: 0x0005A4F0
	private void Server_AddPlayerSpawnedEvent(Player player)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		if (!this.IsRecording)
		{
			return;
		}
		this.Server_AddReplayEvent(ReplayEventType.PlayerSpawned, new ReplayPlayerSpawned
		{
			OwnerClientId = player.OwnerClientId,
			GameState = player.GameState,
			CustomizationState = player.CustomizationState,
			Handedness = player.Handedness,
			SteamId = player.SteamId,
			Username = player.Username,
			Number = player.Number,
			PatreonLevel = player.PatreonLevel,
			AdminLevel = player.AdminLevel,
			Mmr = player.Mmr,
			IsPatreonLevelHidden = player.IsPatreonLevelHidden,
			IsAdminLevelHidden = player.IsAdminLevelHidden,
			IsMuted = player.IsMuted
		});
	}

	// Token: 0x060021ED RID: 8685 RVA: 0x0005C3DC File Offset: 0x0005A5DC
	private void Server_AddPlayerDespawnedEvent(Player player)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		if (!this.IsRecording)
		{
			return;
		}
		this.bindings.RemovePlayer(player);
		this.Server_AddReplayEvent(ReplayEventType.PlayerDespawned, new ReplayPlayerDespawned
		{
			OwnerClientId = player.OwnerClientId
		});
	}

	// Token: 0x060021EE RID: 8686 RVA: 0x0005C430 File Offset: 0x0005A630
	private void Server_AddPlayerBodySpawnedEvent(PlayerBody playerBody)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		if (!this.IsRecording)
		{
			return;
		}
		int retainedTicks = this.Server_GetRetainedTicks();
		ReplayTrack<ReplayPoseSample> replayTrack = new ReplayTrack<ReplayPoseSample>(retainedTicks);
		ReplayTrack<ReplayPlayerBodyStateSample> stateTrack = new ReplayTrack<ReplayPlayerBodyStateSample>(retainedTicks);
		ReplayTrack<ReplayPlayerInputSample> inputTrack = new ReplayTrack<ReplayPlayerInputSample>(retainedTicks);
		this.bindings.AddPose(playerBody.SynchronizedObject, replayTrack);
		this.bindings.AddPlayerBody(playerBody, stateTrack, inputTrack);
		this.Server_AddReplayEvent(ReplayEventType.PlayerBodySpawned, new ReplayPlayerBodySpawned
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

	// Token: 0x060021EF RID: 8687 RVA: 0x0005C538 File Offset: 0x0005A738
	private void Server_AddPlayerBodyDespawnedEvent(PlayerBody playerBody)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		if (!this.IsRecording)
		{
			return;
		}
		this.bindings.RemovePlayerBody(playerBody);
		this.Server_AddReplayEvent(ReplayEventType.PlayerBodyDespawned, new ReplayPlayerBodyDespawned
		{
			OwnerClientId = playerBody.OwnerClientId
		});
	}

	// Token: 0x060021F0 RID: 8688 RVA: 0x0005C58C File Offset: 0x0005A78C
	private void Server_AddStickSpawnedEvent(Stick stick)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		if (!this.IsRecording)
		{
			return;
		}
		ReplayTrack<ReplayPoseSample> replayTrack = new ReplayTrack<ReplayPoseSample>(this.Server_GetRetainedTicks());
		this.bindings.AddPose(stick.SynchronizedObject, replayTrack);
		this.Server_AddReplayEvent(ReplayEventType.StickSpawned, new ReplayStickSpawned
		{
			OwnerClientId = stick.OwnerClientId,
			Position = stick.transform.position,
			Rotation = stick.transform.rotation,
			PoseTrack = replayTrack
		});
	}

	// Token: 0x060021F1 RID: 8689 RVA: 0x0005C61C File Offset: 0x0005A81C
	private void Server_AddStickDespawnedEvent(Stick stick)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		if (!this.IsRecording)
		{
			return;
		}
		this.bindings.RemovePose(stick.SynchronizedObject);
		this.Server_AddReplayEvent(ReplayEventType.StickDespawned, new ReplayStickDespawned
		{
			OwnerClientId = stick.OwnerClientId
		});
	}

	// Token: 0x060021F2 RID: 8690 RVA: 0x0005C674 File Offset: 0x0005A874
	private void Server_AddPuckSpawnedEvent(Puck puck)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		if (!this.IsRecording)
		{
			return;
		}
		ReplayTrack<ReplayPoseSample> replayTrack = new ReplayTrack<ReplayPoseSample>(this.Server_GetRetainedTicks());
		this.bindings.AddPose(puck.SynchronizedObject, replayTrack);
		this.Server_AddReplayEvent(ReplayEventType.PuckSpawned, new ReplayPuckSpawned
		{
			NetworkObjectId = puck.NetworkObjectId,
			Position = puck.transform.position,
			Rotation = puck.transform.rotation,
			PoseTrack = replayTrack
		});
	}

	// Token: 0x060021F3 RID: 8691 RVA: 0x0005C704 File Offset: 0x0005A904
	private void Server_AddPuckDespawnedEvent(Puck puck)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		if (!this.IsRecording)
		{
			return;
		}
		this.bindings.RemovePose(puck.SynchronizedObject);
		this.Server_AddReplayEvent(ReplayEventType.PuckDespawned, new ReplayPuckDespawned
		{
			NetworkObjectId = puck.NetworkObjectId
		});
	}

	// Token: 0x060021F4 RID: 8692 RVA: 0x0005C75C File Offset: 0x0005A95C
	private void OnPlayerSpawned(PlayerSpawned message)
	{
		Player player = message.Player;
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		if (player.IsReplay)
		{
			return;
		}
		this.Server_AddPlayerSpawnedEvent(player);
	}

	// Token: 0x060021F5 RID: 8693 RVA: 0x0005C790 File Offset: 0x0005A990
	private void OnPlayerDespawned(PlayerDespawned message)
	{
		Player player = message.Player;
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		if (player.IsReplay)
		{
			return;
		}
		this.Server_AddPlayerDespawnedEvent(player);
	}

	// Token: 0x060021F6 RID: 8694 RVA: 0x0005C7C4 File Offset: 0x0005A9C4
	private void OnPlayerBodySpawned(PlayerBodySpawned message)
	{
		PlayerBody playerBody = message.PlayerBody;
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		if (playerBody.Player.IsReplay)
		{
			return;
		}
		this.Server_AddPlayerBodySpawnedEvent(playerBody);
	}

	// Token: 0x060021F7 RID: 8695 RVA: 0x0005C7FC File Offset: 0x0005A9FC
	private void OnPlayerBodyDespawned(PlayerBodyDespawned message)
	{
		PlayerBody playerBody = message.PlayerBody;
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		if (playerBody.Player == null || playerBody.Player.IsReplay)
		{
			return;
		}
		this.Server_AddPlayerBodyDespawnedEvent(playerBody);
	}

	// Token: 0x060021F8 RID: 8696 RVA: 0x0005C844 File Offset: 0x0005AA44
	private void OnStickSpawned(StickSpawned message)
	{
		Stick stick = message.Stick;
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		if (stick.Player.IsReplay)
		{
			return;
		}
		this.Server_AddStickSpawnedEvent(stick);
	}

	// Token: 0x060021F9 RID: 8697 RVA: 0x0005C87C File Offset: 0x0005AA7C
	private void OnStickDespawned(StickDespawned message)
	{
		Stick stick = message.Stick;
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		if (stick.Player == null || stick.Player.IsReplay)
		{
			return;
		}
		this.Server_AddStickDespawnedEvent(stick);
	}

	// Token: 0x060021FA RID: 8698 RVA: 0x0005C8C4 File Offset: 0x0005AAC4
	private void OnPuckSpawned(PuckSpawned message)
	{
		Puck puck = message.Puck;
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		if (puck.IsReplay)
		{
			return;
		}
		this.Server_AddPuckSpawnedEvent(puck);
	}

	// Token: 0x060021FB RID: 8699 RVA: 0x0005C8F8 File Offset: 0x0005AAF8
	private void OnPuckDespawned(PuckDespawned message)
	{
		Puck puck = message.Puck;
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		if (puck.IsReplay)
		{
			return;
		}
		this.Server_AddPuckDespawnedEvent(puck);
	}

	// Token: 0x04000D7A RID: 3450
	[NoAutoStaticsCleanup]
	private static readonly global::Logger Logger = new global::Logger("ReplayRecorder");

	// Token: 0x04000D7B RID: 3451
	private readonly EventListener eventListener = new EventListener();

	// Token: 0x04000D7C RID: 3452
	[Header("Settings")]
	[Tooltip("Seconds of motion always available to play back. Older samples are dropped as recording continues, so memory stays flat however long a period runs. Must exceed the Replay phase duration, or a replay will show objects frozen at their spawn pose. Zero keeps the entire recording, which is what writing a whole match to a file will need.")]
	[SerializeField]
	private float retainedSeconds = 20f;

	// Token: 0x04000D7E RID: 3454
	private float tickInterval;

	// Token: 0x04000D7F RID: 3455
	private ReplayRecording recording = new ReplayRecording();

	// Token: 0x04000D80 RID: 3456
	private ReplayBindings bindings = new ReplayBindings();
}
