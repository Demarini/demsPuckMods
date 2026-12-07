using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Unity.Scripting.LifecycleManagement;

public static class ProbePinger
{
	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("ProbePinger");

	private const string PingRequest = "ping";

	private static readonly TimeSpan MeasureTimeout = TimeSpan.FromSeconds(5.0);

	public static async Task<Dictionary<string, int>> MeasureAsync(IReadOnlyList<Probe> probes, Action<Probe, int?> measured, CancellationToken cancellationToken)
	{
		ConcurrentDictionary<string, int> probeIdRttMap = new ConcurrentDictionary<string, int>();
		CancellationTokenSource cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
		cancellationTokenSource.CancelAfter(MeasureTimeout);
		Task task = PingUntilDeadlineAsync(probes, probeIdRttMap, measured, cancellationTokenSource);
		await Task.WhenAny(task, Task.Delay(MeasureTimeout, cancellationToken)).ConfigureAwait(continueOnCapturedContext: false);
		return new Dictionary<string, int>(probeIdRttMap);
	}

	private static async Task PingUntilDeadlineAsync(IReadOnlyList<Probe> probes, ConcurrentDictionary<string, int> probeIdRttMap, Action<Probe, int?> measured, CancellationTokenSource deadline)
	{
		using (deadline)
		{
			try
			{
				await TaskUtils.RunConcurrentlyAsync(probes, 32, (Probe probe) => PingProbeAsync(probe, probeIdRttMap, measured, deadline.Token), deadline.Token).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (Exception exception)
			{
				Logger.Exception("Failed to ping probes", exception);
			}
		}
	}

	private static async Task PingProbeAsync(Probe probe, ConcurrentDictionary<string, int> probeIdRttMap, Action<Probe, int?> measured, CancellationToken cancellationToken)
	{
		TCPPing<string>? tCPPing = await TCPPinger.PingAsync(new EndPoint(probe.host, probe.port), "ping", (string echo) => echo, reconnectsAfterFailure: true, delegate(TCPPing<string> improvedPing)
		{
			probeIdRttMap[probe.id] = improvedPing.RoundTripMs;
		}, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		measured?.Invoke(probe, tCPPing?.RoundTripMs);
	}
}
