using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

// Token: 0x020003E0 RID: 992
public class SynchronizedObjectClientReceiver
{
	// Token: 0x1700056B RID: 1387
	// (get) Token: 0x06002274 RID: 8820 RVA: 0x0005E437 File Offset: 0x0005C637
	// (set) Token: 0x06002275 RID: 8821 RVA: 0x0005E43E File Offset: 0x0005C63E
	[AutoStaticsCleanup]
	public static SynchronizedObjectClientDiagnosticsData? LatestDiagnosticsData { get; private set; }

	// Token: 0x1700056C RID: 1388
	// (get) Token: 0x06002276 RID: 8822 RVA: 0x0005E446 File Offset: 0x0005C646
	private double StallTime
	{
		get
		{
			if (!this.hasReceivedFirstTick)
			{
				return 0.0;
			}
			return Time.realtimeSinceStartupAsDouble - this.lastReceivedLocalTime;
		}
	}

	// Token: 0x1700056D RID: 1389
	// (get) Token: 0x06002277 RID: 8823 RVA: 0x0005E466 File Offset: 0x0005C666
	private float TickInterval
	{
		get
		{
			if (this.receivedTickInterval <= 0f)
			{
				return this.fallbackTickInterval;
			}
			return this.receivedTickInterval;
		}
	}

	// Token: 0x1700056E RID: 1390
	// (get) Token: 0x06002278 RID: 8824 RVA: 0x0005E482 File Offset: 0x0005C682
	private float TargetTimelinePosition
	{
		get
		{
			return this.smoothingSettings.TargetTimelinePosition * this.TickInterval;
		}
	}

	// Token: 0x06002279 RID: 8825 RVA: 0x0005E498 File Offset: 0x0005C698
	public SynchronizedObjectClientReceiver(SynchronizedObjectRegistry registry)
	{
		this.registry = registry;
		SynchronizedObjectClientReceiver.LatestDiagnosticsData = null;
	}

	// Token: 0x0600227A RID: 8826 RVA: 0x0005E4F7 File Offset: 0x0005C6F7
	public void Configure(SynchronizedObjectNetworkSmoothingSettings smoothingSettings, float diagnosticsInterval)
	{
		this.smoothingSettings = smoothingSettings;
		this.diagnostics.Configure(diagnosticsInterval);
	}

	// Token: 0x0600227B RID: 8827 RVA: 0x0005E50C File Offset: 0x0005C70C
	public void SetTickInterval(float tickInterval)
	{
		this.fallbackTickInterval = tickInterval;
		this.ConfigureTimeline();
	}

	// Token: 0x0600227C RID: 8828 RVA: 0x0005E51B File Offset: 0x0005C71B
	public void Forget(ulong networkObjectId)
	{
		this.receivedStates.Remove(networkObjectId);
	}

	// Token: 0x0600227D RID: 8829 RVA: 0x0005E52C File Offset: 0x0005C72C
	public void ReceiveTick(SynchronizedObjectTickHeader tickHeader, SynchronizedObjectData[] synchronizedObjectsData)
	{
		double serverTime = tickHeader.ServerTime;
		if (this.hasReceivedFirstTick && serverTime <= this.lastReceivedServerTime)
		{
			this.diagnostics.RecordOutOfOrderTick();
			return;
		}
		this.ApplyTickHeader(tickHeader);
		float serverDeltaTime;
		this.RecordTickDiagnostics(tickHeader.SequenceNumber, serverTime, out serverDeltaTime);
		this.hasPendingTimelineAdjustment = true;
		this.BufferObjects(synchronizedObjectsData, serverTime);
		this.TriggerSynchronizeEvents(serverDeltaTime);
	}

	// Token: 0x0600227E RID: 8830 RVA: 0x0005E58C File Offset: 0x0005C78C
	public void ReceiveReliable(SynchronizedObjectTickHeader tickHeader, SynchronizedObjectData[] synchronizedObjectsData)
	{
		this.ApplyTickHeader(tickHeader);
		double serverTime = tickHeader.ServerTime;
		float tickInterval = this.TickInterval;
		foreach (SynchronizedObjectData synchronizedObjectData in synchronizedObjectsData)
		{
			SynchronizedObject synchronizedObject;
			SynchronizedObjectData synchronizedObjectData2;
			if (this.registry.TryGet((ulong)synchronizedObjectData.NetworkObjectId, out synchronizedObject) && !synchronizedObject.Client_HasNewerDataThan(serverTime) && this.TryMergeReceivedData(synchronizedObjectData, serverTime, out synchronizedObjectData2))
			{
				Vector3 position = synchronizedObjectData2.GetPosition();
				Quaternion rotation = synchronizedObjectData2.Rotation;
				if (this.timeline.IsInitialized)
				{
					synchronizedObject.Client_BufferSynchronizedObjectData(position, rotation, synchronizedObjectData2.LinearVelocity, synchronizedObjectData2.AngularVelocity, serverTime, tickInterval, synchronizedObjectData2.TickRateDivisor);
				}
				else
				{
					synchronizedObject.Client_ApplyReliableSynchronizedObjectData(position, rotation, serverTime);
				}
				if (synchronizedObjectData.IsAsleep)
				{
					synchronizedObject.Client_SetAsleep();
				}
			}
		}
		this.TriggerSynchronizeEvents(0f);
	}

	// Token: 0x0600227F RID: 8831 RVA: 0x0005E668 File Offset: 0x0005C868
	public void Update(float deltaTime)
	{
		float num = deltaTime * this.timeScale;
		this.AdjustTimeline();
		if (this.hasReceivedFirstTick && this.diagnostics.IsEnabled)
		{
			this.diagnostics.RecordTimeline(this.GetTimelinePosition() / (double)this.TickInterval, this.timeline.Timescale);
		}
		this.TriggerDiagnosticsEvents(deltaTime);
		if (!this.timeline.IsInitialized)
		{
			return;
		}
		this.timeline.Step((double)num);
		float targetTimelinePosition = this.TargetTimelinePosition;
		float maxPositionExtrapolationTicks = this.smoothingSettings.MaxPositionExtrapolationTicks;
		float maxRotationExtrapolationTicks = this.smoothingSettings.MaxRotationExtrapolationTicks;
		IReadOnlyList<SynchronizedObject> objects = this.registry.Objects;
		for (int i = 0; i < objects.Count; i++)
		{
			SynchronizedObject synchronizedObject = objects[i];
			if (synchronizedObject)
			{
				this.diagnostics.RecordPlayback(synchronizedObject.Client_Interpolate(this.timeline.Time, num, targetTimelinePosition, maxPositionExtrapolationTicks, maxRotationExtrapolationTicks));
			}
		}
	}

	// Token: 0x06002280 RID: 8832 RVA: 0x0005E758 File Offset: 0x0005C958
	public void Dispose()
	{
		this.receivedStates.Clear();
		this.lastReceivedSequenceNumber = 0;
		this.lastReceivedServerTime = 0.0;
		this.lastReceivedLocalTime = 0.0;
		this.hasReceivedFirstTick = false;
		this.hasPendingTimelineAdjustment = false;
		this.receivedTickInterval = 0f;
		this.timeScale = 1f;
		this.diagnostics.Reset();
		SynchronizedObjectClientReceiver.LatestDiagnosticsData = null;
		this.ConfigureTimeline();
		this.ResetInterpolationState();
	}

	// Token: 0x06002281 RID: 8833 RVA: 0x0005E7DE File Offset: 0x0005C9DE
	private void AdjustTimeline()
	{
		if (!this.hasPendingTimelineAdjustment)
		{
			return;
		}
		this.hasPendingTimelineAdjustment = false;
		if (this.timeline.Adjust(this.lastReceivedServerTime))
		{
			this.diagnostics.RecordSnap();
		}
	}

	// Token: 0x06002282 RID: 8834 RVA: 0x0005E80E File Offset: 0x0005CA0E
	private void ApplyTickHeader(SynchronizedObjectTickHeader tickHeader)
	{
		if (tickHeader.HasTimeScale)
		{
			this.timeScale = tickHeader.TimeScale;
		}
		if (tickHeader.HasTickInterval && tickHeader.TickInterval != this.receivedTickInterval)
		{
			this.receivedTickInterval = tickHeader.TickInterval;
			this.ConfigureTimeline();
		}
	}

	// Token: 0x06002283 RID: 8835 RVA: 0x0005E850 File Offset: 0x0005CA50
	private void RecordTickDiagnostics(ushort sequenceNumber, double serverTime, out float serverDeltaTime)
	{
		int lostTickCount = (int)(this.hasReceivedFirstTick ? (sequenceNumber - this.lastReceivedSequenceNumber - 1) : 0);
		double realtimeSinceStartupAsDouble = Time.realtimeSinceStartupAsDouble;
		serverDeltaTime = (this.hasReceivedFirstTick ? ((float)(serverTime - this.lastReceivedServerTime)) : 0f);
		float tickDeltaTime = this.hasReceivedFirstTick ? ((float)(realtimeSinceStartupAsDouble - this.lastReceivedLocalTime)) : 0f;
		this.diagnostics.RecordTick(tickDeltaTime, lostTickCount);
		this.lastReceivedSequenceNumber = sequenceNumber;
		this.lastReceivedServerTime = serverTime;
		this.lastReceivedLocalTime = realtimeSinceStartupAsDouble;
		this.hasReceivedFirstTick = true;
	}

	// Token: 0x06002284 RID: 8836 RVA: 0x0005E8D8 File Offset: 0x0005CAD8
	private double GetTimelinePosition()
	{
		double num = this.lastReceivedServerTime + this.StallTime * (double)this.timeScale;
		if (!this.timeline.IsInitialized)
		{
			return this.lastReceivedServerTime - num;
		}
		return this.timeline.Time + (double)this.TargetTimelinePosition - num;
	}

	// Token: 0x06002285 RID: 8837 RVA: 0x0005E928 File Offset: 0x0005CB28
	private void BufferObjects(SynchronizedObjectData[] synchronizedObjectsData, double serverTime)
	{
		float tickInterval = this.TickInterval;
		foreach (SynchronizedObjectData synchronizedObjectData in synchronizedObjectsData)
		{
			SynchronizedObject synchronizedObject;
			SynchronizedObjectData synchronizedObjectData2;
			if (this.registry.TryGet((ulong)synchronizedObjectData.NetworkObjectId, out synchronizedObject) && this.TryMergeReceivedData(synchronizedObjectData, serverTime, out synchronizedObjectData2))
			{
				synchronizedObject.Client_BufferSynchronizedObjectData(synchronizedObjectData2.GetPosition(), synchronizedObjectData2.Rotation, synchronizedObjectData2.LinearVelocity, synchronizedObjectData2.AngularVelocity, serverTime, tickInterval, synchronizedObjectData2.TickRateDivisor);
			}
		}
	}

	// Token: 0x06002286 RID: 8838 RVA: 0x0005E9A4 File Offset: 0x0005CBA4
	private bool TryMergeReceivedData(SynchronizedObjectData synchronizedObjectData, double serverTime, out SynchronizedObjectData mergedData)
	{
		ulong key = (ulong)synchronizedObjectData.NetworkObjectId;
		mergedData = default(SynchronizedObjectData);
		SynchronizedObjectReceivedState synchronizedObjectReceivedState;
		if (this.receivedStates.TryGetValue(key, out synchronizedObjectReceivedState))
		{
			if (serverTime <= synchronizedObjectReceivedState.ServerTime)
			{
				return false;
			}
			mergedData = synchronizedObjectReceivedState.Data.Merge(synchronizedObjectData);
		}
		else
		{
			if (!synchronizedObjectData.HasAllComponents)
			{
				return false;
			}
			mergedData = synchronizedObjectData;
		}
		this.receivedStates[key] = new SynchronizedObjectReceivedState
		{
			Data = mergedData,
			ServerTime = serverTime
		};
		return true;
	}

	// Token: 0x06002287 RID: 8839 RVA: 0x0005EA30 File Offset: 0x0005CC30
	private void ConfigureTimeline()
	{
		this.timeline.Configure(Mathf.RoundToInt(1f / this.TickInterval), this.smoothingSettings.TimescaleCorrectionGain, this.smoothingSettings.MaxTimescaleCorrection, this.smoothingSettings.DriftEmaDuration, this.smoothingSettings.MaxTimelineDriftTime);
	}

	// Token: 0x06002288 RID: 8840 RVA: 0x0005EA88 File Offset: 0x0005CC88
	private void ResetInterpolationState()
	{
		this.timeline.Reset();
		IReadOnlyList<SynchronizedObject> objects = this.registry.Objects;
		for (int i = 0; i < objects.Count; i++)
		{
			SynchronizedObject synchronizedObject = objects[i];
			if (synchronizedObject)
			{
				synchronizedObject.Client_ResetInterpolation();
			}
		}
	}

	// Token: 0x06002289 RID: 8841 RVA: 0x0005EAD4 File Offset: 0x0005CCD4
	private void TriggerDiagnosticsEvents(float deltaTime)
	{
		SynchronizedObjectClientDiagnosticsData synchronizedObjectClientDiagnosticsData;
		if (!this.diagnostics.TryGetData(deltaTime, out synchronizedObjectClientDiagnosticsData))
		{
			return;
		}
		synchronizedObjectClientDiagnosticsData.TickInterval = this.TickInterval;
		synchronizedObjectClientDiagnosticsData.TargetTimelinePosition = (double)this.smoothingSettings.TargetTimelinePosition;
		SynchronizedObjectClientReceiver.LatestDiagnosticsData = new SynchronizedObjectClientDiagnosticsData?(synchronizedObjectClientDiagnosticsData);
		if (!EventManager.HasListeners<ClientObjectSynchronizationDiagnostics>())
		{
			return;
		}
		EventManager.Trigger<ClientObjectSynchronizationDiagnostics>(new ClientObjectSynchronizationDiagnostics(synchronizedObjectClientDiagnosticsData));
	}

	// Token: 0x0600228A RID: 8842 RVA: 0x0005EB30 File Offset: 0x0005CD30
	private void TriggerSynchronizeEvents(float serverDeltaTime)
	{
		EventManager.Trigger<ObjectsSynchronized>(new ObjectsSynchronized(serverDeltaTime));
	}

	// Token: 0x0600228B RID: 8843 RVA: 0x0005EB40 File Offset: 0x0005CD40
	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		SynchronizedObjectClientReceiver.LatestDiagnosticsData = null;
	}

	// Token: 0x04000DDB RID: 3547
	private SynchronizedObjectRegistry registry;

	// Token: 0x04000DDC RID: 3548
	private SynchronizedObjectNetworkSmoothingSettings smoothingSettings = SynchronizedObjectNetworkSmoothingSettings.Default;

	// Token: 0x04000DDD RID: 3549
	private float fallbackTickInterval;

	// Token: 0x04000DDE RID: 3550
	private Dictionary<ulong, SynchronizedObjectReceivedState> receivedStates = new Dictionary<ulong, SynchronizedObjectReceivedState>();

	// Token: 0x04000DDF RID: 3551
	private ushort lastReceivedSequenceNumber;

	// Token: 0x04000DE0 RID: 3552
	private double lastReceivedServerTime;

	// Token: 0x04000DE1 RID: 3553
	private double lastReceivedLocalTime;

	// Token: 0x04000DE2 RID: 3554
	private bool hasReceivedFirstTick;

	// Token: 0x04000DE3 RID: 3555
	private bool hasPendingTimelineAdjustment;

	// Token: 0x04000DE4 RID: 3556
	private float receivedTickInterval;

	// Token: 0x04000DE5 RID: 3557
	private float timeScale = 1f;

	// Token: 0x04000DE6 RID: 3558
	private SynchronizedObjectClientDiagnostics diagnostics = new SynchronizedObjectClientDiagnostics();

	// Token: 0x04000DE7 RID: 3559
	private SynchronizedObjectTimeline timeline = new SynchronizedObjectTimeline();

	// Token: 0x04000DE9 RID: 3561
	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode(new Action(SynchronizedObjectClientReceiver.__AutoStaticsCleanup_UnityEngine_PlayModeScope_Both), "SynchronizedObjectClientReceiver");
}
