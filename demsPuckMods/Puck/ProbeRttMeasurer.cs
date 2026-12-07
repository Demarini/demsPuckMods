using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Unity.Scripting.LifecycleManagement;

public static class ProbeRttMeasurer
{
	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("ProbeRttMeasurer");

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly EventListener eventListener = new EventListener();

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly BackgroundJob pings = new BackgroundJob(Logger);

	public static void Initialize()
	{
		eventListener.Subscribe<ProbeRttsMeasureRequested>(OnProbeRttsMeasureRequested);
		eventListener.Subscribe<PlayerGetProbesResponded>(OnPlayerGetProbesResponded);
	}

	public static void Dispose()
	{
		pings.Cancel();
		eventListener.Dispose();
	}

	private static void SetMeasurement(ProbeRttMeasurementPhase phase, IReadOnlyList<ProbeRtt> rtts)
	{
		GlobalStateManager.ProbeRttMeasurement = new ProbeRttMeasurement
		{
			Phase = phase,
			Rtts = rtts
		};
	}

	private static void SetPhase(ProbeRttMeasurementPhase phase)
	{
		GlobalStateManager.ProbeRttMeasurement = GlobalStateManager.ProbeRttMeasurement with
		{
			Phase = phase
		};
	}

	private static void StartPinging(Probe[] probes)
	{
		Dictionary<string, int> probeIdRttMap = new Dictionary<string, int>();
		SetMeasurement(ProbeRttMeasurementPhase.Pinging, probes.Select(GlobalStateManager.ProbeRttMeasurement.GetRtt).ToArray());
		pings.Start(async delegate(CancellationToken token, Action<Action> post)
		{
			probeIdRttMap = await ProbePinger.MeasureAsync(probes, delegate(Probe probe, int? roundTripMs)
			{
				post(delegate
				{
					ApplyMeasuredRtt(probe.id, roundTripMs);
				});
			}, token).ConfigureAwait(continueOnCapturedContext: false);
		}, delegate
		{
			FinishPinging(probeIdRttMap);
		});
	}

	private static void ApplyMeasuredRtt(string probeId, int? roundTripMs)
	{
		SetMeasurement(ProbeRttMeasurementPhase.Pinging, GlobalStateManager.ProbeRttMeasurement.Rtts.Select((ProbeRtt probeRtt) => (!(probeRtt.Probe.id == probeId)) ? probeRtt : probeRtt with
		{
			RoundTripMs = roundTripMs,
			IsMeasured = true
		}).ToArray());
	}

	private static void FinishPinging(IReadOnlyDictionary<string, int> probeIdRttMap)
	{
		SetMeasurement(ProbeRttMeasurementPhase.Idle, GlobalStateManager.ProbeRttMeasurement.Rtts.Select((ProbeRtt probeRtt) => WithFinalRtt(probeRtt, probeIdRttMap)).ToArray());
		EventManager.Trigger(new ProbeRttsMeasured(probeIdRttMap));
	}

	private static ProbeRtt WithFinalRtt(ProbeRtt probeRtt, IReadOnlyDictionary<string, int> probeIdRttMap)
	{
		int value;
		return probeRtt with
		{
			RoundTripMs = (probeIdRttMap.TryGetValue(probeRtt.Probe.id, out value) ? new int?(value) : ((int?)null)),
			IsMeasured = true
		};
	}

	private static void OnProbeRttsMeasureRequested(ProbeRttsMeasureRequested message)
	{
		pings.Cancel();
		SetPhase(ProbeRttMeasurementPhase.LoadingProbes);
		EventManager.Trigger<ProbesRequested>();
	}

	private static void OnPlayerGetProbesResponded(PlayerGetProbesResponded message)
	{
		ProbeRttMeasurement probeRttMeasurement = GlobalStateManager.ProbeRttMeasurement;
		if (probeRttMeasurement.Phase == ProbeRttMeasurementPhase.LoadingProbes)
		{
			if (message.Response.success)
			{
				StartPinging(message.Response.data.probes);
			}
			else
			{
				SetPhase(ProbeRttMeasurementPhase.Idle);
			}
		}
		else if (!probeRttMeasurement.IsInProgress && message.Response.success && !probeRttMeasurement.HasMeasured(message.Response.data.probes))
		{
			StartPinging(message.Response.data.probes);
		}
	}
}
