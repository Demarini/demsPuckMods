using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Unity.Scripting.LifecycleManagement;

// Token: 0x02000187 RID: 391
public static class ProbePinger
{
	// Token: 0x06000B9C RID: 2972 RVA: 0x00018174 File Offset: 0x00016374
	public static Task<Dictionary<string, int>> MeasureAsync(IReadOnlyList<Probe> probes, Action<Probe, int?> measured, CancellationToken cancellationToken)
	{
		ProbePinger.<MeasureAsync>d__3 <MeasureAsync>d__;
		<MeasureAsync>d__.<>t__builder = AsyncTaskMethodBuilder<Dictionary<string, int>>.Create();
		<MeasureAsync>d__.probes = probes;
		<MeasureAsync>d__.measured = measured;
		<MeasureAsync>d__.cancellationToken = cancellationToken;
		<MeasureAsync>d__.<>1__state = -1;
		<MeasureAsync>d__.<>t__builder.Start<ProbePinger.<MeasureAsync>d__3>(ref <MeasureAsync>d__);
		return <MeasureAsync>d__.<>t__builder.Task;
	}

	// Token: 0x06000B9D RID: 2973 RVA: 0x000181C8 File Offset: 0x000163C8
	private static Task PingUntilDeadlineAsync(IReadOnlyList<Probe> probes, ConcurrentDictionary<string, int> probeIdRttMap, Action<Probe, int?> measured, CancellationTokenSource deadline)
	{
		ProbePinger.<PingUntilDeadlineAsync>d__4 <PingUntilDeadlineAsync>d__;
		<PingUntilDeadlineAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
		<PingUntilDeadlineAsync>d__.probes = probes;
		<PingUntilDeadlineAsync>d__.probeIdRttMap = probeIdRttMap;
		<PingUntilDeadlineAsync>d__.measured = measured;
		<PingUntilDeadlineAsync>d__.deadline = deadline;
		<PingUntilDeadlineAsync>d__.<>1__state = -1;
		<PingUntilDeadlineAsync>d__.<>t__builder.Start<ProbePinger.<PingUntilDeadlineAsync>d__4>(ref <PingUntilDeadlineAsync>d__);
		return <PingUntilDeadlineAsync>d__.<>t__builder.Task;
	}

	// Token: 0x06000B9E RID: 2974 RVA: 0x00018224 File Offset: 0x00016424
	private static Task PingProbeAsync(Probe probe, ConcurrentDictionary<string, int> probeIdRttMap, Action<Probe, int?> measured, CancellationToken cancellationToken)
	{
		ProbePinger.<PingProbeAsync>d__5 <PingProbeAsync>d__;
		<PingProbeAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
		<PingProbeAsync>d__.probe = probe;
		<PingProbeAsync>d__.probeIdRttMap = probeIdRttMap;
		<PingProbeAsync>d__.measured = measured;
		<PingProbeAsync>d__.cancellationToken = cancellationToken;
		<PingProbeAsync>d__.<>1__state = -1;
		<PingProbeAsync>d__.<>t__builder.Start<ProbePinger.<PingProbeAsync>d__5>(ref <PingProbeAsync>d__);
		return <PingProbeAsync>d__.<>t__builder.Task;
	}

	// Token: 0x040003C6 RID: 966
	[NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("ProbePinger");

	// Token: 0x040003C7 RID: 967
	private const string PingRequest = "ping";

	// Token: 0x040003C8 RID: 968
	private static readonly TimeSpan MeasureTimeout = TimeSpan.FromSeconds(5.0);
}
