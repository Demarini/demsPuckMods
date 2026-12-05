using System;
using UnityEngine;

// Token: 0x020003D7 RID: 983
public class ReplayManager : MonoBehaviourSingleton<ReplayManager>
{
	// Token: 0x0600222F RID: 8751 RVA: 0x0005D0C3 File Offset: 0x0005B2C3
	public override void Awake()
	{
		base.Awake();
		this.eventListener.Subscribe<ServerStopped>(new Action<ServerStopped>(this.OnServerStopped));
		this.ReplayRecorder = base.GetComponent<ReplayRecorder>();
		this.ReplayPlayback = base.GetComponent<ReplayPlayback>();
	}

	// Token: 0x06002230 RID: 8752 RVA: 0x0005D0FA File Offset: 0x0005B2FA
	public void Server_StartRecording()
	{
		this.ReplayRecorder.Server_StartRecording();
	}

	// Token: 0x06002231 RID: 8753 RVA: 0x0005D107 File Offset: 0x0005B307
	public void Server_StopRecording()
	{
		this.ReplayRecorder.Server_StopRecording();
	}

	// Token: 0x06002232 RID: 8754 RVA: 0x0005D114 File Offset: 0x0005B314
	public void Server_StartReplaying(float secondsToReplay)
	{
		ReplayRecording replayRecording = this.ReplayRecorder.Server_TakeRecording();
		if (replayRecording.TickCount == 0)
		{
			return;
		}
		int num = this.ReplayRecorder.Server_GetTicks(secondsToReplay);
		this.ReplayPlayback.Server_StartReplay(replayRecording, replayRecording.LastTick - num);
	}

	// Token: 0x06002233 RID: 8755 RVA: 0x0005D157 File Offset: 0x0005B357
	public void Server_StopReplaying()
	{
		this.ReplayPlayback.Server_StopReplay();
	}

	// Token: 0x06002234 RID: 8756 RVA: 0x0005D164 File Offset: 0x0005B364
	public void Server_ScheduleSlowMotionAtWorldTime(float worldTime, float scale, float rampInSeconds, float holdSeconds, float rampOutSeconds, float audioPitchFloor = 1f, float cameraFovPunch = 0f)
	{
		if (!this.ReplayRecorder.IsRecording)
		{
			return;
		}
		int num = this.ReplayRecorder.Server_GetTicks(Time.time - worldTime);
		int tick = this.ReplayRecorder.Tick - num;
		this.ReplayRecorder.Server_AddReplayEventAtTick(tick, ReplayEventType.SlowMotion, new ReplaySlowMotion
		{
			Scale = scale,
			RampInSeconds = rampInSeconds,
			HoldSeconds = holdSeconds,
			RampOutSeconds = rampOutSeconds,
			AudioPitchFloor = audioPitchFloor,
			CameraFovPunch = cameraFovPunch
		});
	}

	// Token: 0x06002235 RID: 8757 RVA: 0x0005D1F0 File Offset: 0x0005B3F0
	public void Server_ScheduleCellyCam(ulong ownerClientId, float delaySeconds = 0f)
	{
		if (!this.ReplayRecorder.IsRecording)
		{
			return;
		}
		int num = this.ReplayRecorder.Server_GetTicks(delaySeconds);
		this.ReplayRecorder.Server_AddReplayEventAtTick(this.ReplayRecorder.Tick + num, ReplayEventType.CellyCam, new ReplayCellyCam
		{
			OwnerClientId = ownerClientId
		});
	}

	// Token: 0x06002236 RID: 8758 RVA: 0x0005D248 File Offset: 0x0005B448
	private void OnDestroy()
	{
		this.eventListener.Dispose();
	}

	// Token: 0x06002237 RID: 8759 RVA: 0x0005D255 File Offset: 0x0005B455
	private void OnServerStopped(ServerStopped message)
	{
		this.Server_StopReplaying();
		this.Server_StopRecording();
	}

	// Token: 0x04000DA0 RID: 3488
	private readonly EventListener eventListener = new EventListener();

	// Token: 0x04000DA1 RID: 3489
	public ReplayRecorder ReplayRecorder;

	// Token: 0x04000DA2 RID: 3490
	public ReplayPlayback ReplayPlayback;
}
