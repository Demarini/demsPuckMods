using UnityEngine;

public class ReplayManager : MonoBehaviourSingleton<ReplayManager>
{
	private readonly EventListener eventListener = new EventListener();

	public ReplayRecorder ReplayRecorder;

	public ReplayPlayback ReplayPlayback;

	public override void Awake()
	{
		base.Awake();
		eventListener.Subscribe<ServerStopped>(OnServerStopped);
		ReplayRecorder = GetComponent<ReplayRecorder>();
		ReplayPlayback = GetComponent<ReplayPlayback>();
	}

	public void Server_StartRecording()
	{
		ReplayRecorder.Server_StartRecording();
	}

	public void Server_StopRecording()
	{
		ReplayRecorder.Server_StopRecording();
	}

	public void Server_StartReplaying(float secondsToReplay)
	{
		ReplayRecording replayRecording = ReplayRecorder.Server_TakeRecording();
		int num = ReplayRecorder.Server_GetTicks(secondsToReplay);
		ReplayPlayback.Server_StartReplay(replayRecording, replayRecording.LastTick - num);
	}

	public float Server_GetSecondsFromReplayStartToNow(float secondsToReplay, float gameSecondsUntilReplay)
	{
		int fromTick = Mathf.Max(ReplayRecorder.Tick + ReplayRecorder.Server_GetTicks(gameSecondsUntilReplay) - ReplayRecorder.Server_GetTicks(secondsToReplay), 0);
		return ReplayRecorder.Server_GetPlaybackSeconds(fromTick, ReplayRecorder.Tick);
	}

	public void Server_StopReplaying()
	{
		ReplayPlayback.Server_StopReplay();
	}

	public void Server_ScheduleSlowMotionAtWorldTime(float worldTime, SlowMotion slowMotion)
	{
		if (ReplayRecorder.IsRecording)
		{
			int num = ReplayRecorder.Server_GetTicks(Time.time - worldTime);
			ReplayRecorder.Server_AddReplayEventAtTick(ReplayRecorder.Tick - num, ReplayEventType.SlowMotion, slowMotion);
		}
	}

	public void Server_ScheduleCellyCam(ulong ownerClientId, float delaySeconds = 0f)
	{
		if (ReplayRecorder.IsRecording)
		{
			int num = ReplayRecorder.Server_GetTicks(delaySeconds);
			ReplayRecorder.Server_AddReplayEventAtTick(ReplayRecorder.Tick + num, ReplayEventType.CellyCam, new ReplayCellyCam
			{
				OwnerClientId = ownerClientId
			});
		}
	}

	private void OnDestroy()
	{
		eventListener.Dispose();
	}

	private void OnServerStopped(ServerStopped message)
	{
		Server_StopReplaying();
		Server_StopRecording();
	}
}
