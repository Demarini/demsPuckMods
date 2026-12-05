using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Unity.Scripting.LifecycleManagement;

// Token: 0x02000193 RID: 403
public static class ProbeRttMeasurer
{
	// Token: 0x06000BD5 RID: 3029 RVA: 0x00018CCD File Offset: 0x00016ECD
	public static void Initialize()
	{
		ProbeRttMeasurer.eventListener.Subscribe<ProbeRttsMeasureRequested>(new Action<ProbeRttsMeasureRequested>(ProbeRttMeasurer.OnProbeRttsMeasureRequested));
		ProbeRttMeasurer.eventListener.Subscribe<PlayerGetProbesResponded>(new Action<PlayerGetProbesResponded>(ProbeRttMeasurer.OnPlayerGetProbesResponded));
	}

	// Token: 0x06000BD6 RID: 3030 RVA: 0x00018CFB File Offset: 0x00016EFB
	public static void Dispose()
	{
		ProbeRttMeasurer.pings.Cancel();
		ProbeRttMeasurer.eventListener.Dispose();
	}

	// Token: 0x06000BD7 RID: 3031 RVA: 0x00018D14 File Offset: 0x00016F14
	private static void SetMeasurement(ProbeRttMeasurementPhase phase, IReadOnlyList<ProbeRtt> rtts)
	{
		GlobalStateManager.ProbeRttMeasurement = new ProbeRttMeasurement
		{
			Phase = phase,
			Rtts = rtts
		};
	}

	// Token: 0x06000BD8 RID: 3032 RVA: 0x00018D40 File Offset: 0x00016F40
	private static void SetPhase(ProbeRttMeasurementPhase phase)
	{
		ProbeRttMeasurement probeRttMeasurement = GlobalStateManager.ProbeRttMeasurement;
		probeRttMeasurement.Phase = phase;
		GlobalStateManager.ProbeRttMeasurement = probeRttMeasurement;
	}

	// Token: 0x06000BD9 RID: 3033 RVA: 0x00018D64 File Offset: 0x00016F64
	private static void StartPinging(Probe[] probes)
	{
		ProbeRttMeasurer.<>c__DisplayClass7_0 CS$<>8__locals1 = new ProbeRttMeasurer.<>c__DisplayClass7_0();
		CS$<>8__locals1.probes = probes;
		CS$<>8__locals1.probeIdRttMap = new Dictionary<string, int>();
		ProbeRttMeasurer.SetMeasurement(ProbeRttMeasurementPhase.Pinging, CS$<>8__locals1.probes.Select(new Func<Probe, ProbeRtt>(GlobalStateManager.ProbeRttMeasurement.GetRtt)).ToArray<ProbeRtt>());
		ProbeRttMeasurer.pings.Start(delegate(CancellationToken token, Action<Action> post)
		{
			ProbeRttMeasurer.<>c__DisplayClass7_0.<<StartPinging>b__0>d <<StartPinging>b__0>d;
			<<StartPinging>b__0>d.<>t__builder = AsyncTaskMethodBuilder.Create();
			<<StartPinging>b__0>d.<>4__this = CS$<>8__locals1;
			<<StartPinging>b__0>d.token = token;
			<<StartPinging>b__0>d.post = post;
			<<StartPinging>b__0>d.<>1__state = -1;
			<<StartPinging>b__0>d.<>t__builder.Start<ProbeRttMeasurer.<>c__DisplayClass7_0.<<StartPinging>b__0>d>(ref <<StartPinging>b__0>d);
			return <<StartPinging>b__0>d.<>t__builder.Task;
		}, delegate
		{
			ProbeRttMeasurer.FinishPinging(CS$<>8__locals1.probeIdRttMap);
		});
	}

	// Token: 0x06000BDA RID: 3034 RVA: 0x00018DD8 File Offset: 0x00016FD8
	private static void ApplyMeasuredRtt(string probeId, int? roundTripMs)
	{
		ProbeRttMeasurer.SetMeasurement(ProbeRttMeasurementPhase.Pinging, GlobalStateManager.ProbeRttMeasurement.Rtts.Select(delegate(ProbeRtt probeRtt)
		{
			if (!(probeRtt.Probe.id == probeId))
			{
				return probeRtt;
			}
			ProbeRtt result = probeRtt;
			result.RoundTripMs = roundTripMs;
			result.IsMeasured = true;
			return result;
		}).ToArray<ProbeRtt>());
	}

	// Token: 0x06000BDB RID: 3035 RVA: 0x00018E24 File Offset: 0x00017024
	private static void FinishPinging(IReadOnlyDictionary<string, int> probeIdRttMap)
	{
		ProbeRttMeasurer.SetMeasurement(ProbeRttMeasurementPhase.Idle, (from probeRtt in GlobalStateManager.ProbeRttMeasurement.Rtts
		select ProbeRttMeasurer.WithFinalRtt(probeRtt, probeIdRttMap)).ToArray<ProbeRtt>());
		EventManager.Trigger<ProbeRttsMeasured>(new ProbeRttsMeasured(probeIdRttMap));
	}

	// Token: 0x06000BDC RID: 3036 RVA: 0x00018E78 File Offset: 0x00017078
	private static ProbeRtt WithFinalRtt(ProbeRtt probeRtt, IReadOnlyDictionary<string, int> probeIdRttMap)
	{
		ProbeRtt result = probeRtt;
		int value;
		result.RoundTripMs = (probeIdRttMap.TryGetValue(probeRtt.Probe.id, out value) ? new int?(value) : null);
		result.IsMeasured = true;
		return result;
	}

	// Token: 0x06000BDD RID: 3037 RVA: 0x00018EBE File Offset: 0x000170BE
	private static void OnProbeRttsMeasureRequested(ProbeRttsMeasureRequested message)
	{
		ProbeRttMeasurer.pings.Cancel();
		ProbeRttMeasurer.SetPhase(ProbeRttMeasurementPhase.LoadingProbes);
		EventManager.Trigger<ProbesRequested>();
	}

	// Token: 0x06000BDE RID: 3038 RVA: 0x00018ED8 File Offset: 0x000170D8
	private static void OnPlayerGetProbesResponded(PlayerGetProbesResponded message)
	{
		ProbeRttMeasurement probeRttMeasurement = GlobalStateManager.ProbeRttMeasurement;
		if (probeRttMeasurement.Phase != ProbeRttMeasurementPhase.LoadingProbes)
		{
			if (!probeRttMeasurement.IsInProgress && message.Response.success && !probeRttMeasurement.HasMeasured(message.Response.data.probes))
			{
				ProbeRttMeasurer.StartPinging(message.Response.data.probes);
			}
			return;
		}
		if (message.Response.success)
		{
			ProbeRttMeasurer.StartPinging(message.Response.data.probes);
			return;
		}
		ProbeRttMeasurer.SetPhase(ProbeRttMeasurementPhase.Idle);
	}

	// Token: 0x040003F4 RID: 1012
	[NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("ProbeRttMeasurer");

	// Token: 0x040003F5 RID: 1013
	[NoAutoStaticsCleanup]
	private static readonly EventListener eventListener = new EventListener();

	// Token: 0x040003F6 RID: 1014
	[NoAutoStaticsCleanup]
	private static readonly BackgroundJob pings = new BackgroundJob(ProbeRttMeasurer.Logger);
}
