using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Unity.Scripting.LifecycleManagement;

// Token: 0x02000406 RID: 1030
public static class ServerBrowserManager
{
	// Token: 0x060023BA RID: 9146 RVA: 0x00062A84 File Offset: 0x00060C84
	public static void Initialize()
	{
		ServerBrowserManager.eventListener.Subscribe<ServerBrowserRefreshRequested>(new Action<ServerBrowserRefreshRequested>(ServerBrowserManager.OnServerBrowserRefreshRequested));
		ServerBrowserManager.eventListener.Subscribe<PlayerGetServerBrowserEndPointsResponded>(new Action<PlayerGetServerBrowserEndPointsResponded>(ServerBrowserManager.OnPlayerGetServerBrowserEndPointsResponded));
	}

	// Token: 0x060023BB RID: 9147 RVA: 0x00062AB2 File Offset: 0x00060CB2
	public static void Dispose()
	{
		ServerBrowserManager.pingWave.Cancel();
		ServerBrowserManager.eventListener.Dispose();
	}

	// Token: 0x060023BC RID: 9148 RVA: 0x00062AC8 File Offset: 0x00060CC8
	private static void OnServerBrowserRefreshRequested(ServerBrowserRefreshRequested message)
	{
		if (message.IsForced)
		{
			BackendTransportManager.ForgetRecentAnswers<PlayerGetServerBrowserEndPointsRequest>();
		}
		BackendTransportManager.Send(new PlayerGetServerBrowserEndPointsRequest());
	}

	// Token: 0x060023BD RID: 9149 RVA: 0x00062AE4 File Offset: 0x00060CE4
	private static void OnPlayerGetServerBrowserEndPointsResponded(PlayerGetServerBrowserEndPointsResponded message)
	{
		ServerBrowserEndPointsResponse response = message.Response;
		if (response.success)
		{
			ServerBrowserManager.PingEndPoints(response.data.endPoints);
		}
	}

	// Token: 0x060023BE RID: 9150 RVA: 0x00062B14 File Offset: 0x00060D14
	private static void PingEndPoints(EndPoint[] endPoints)
	{
		EventManager.Trigger<ServerBrowserEndPointsReceived>(new ServerBrowserEndPointsReceived(endPoints));
		ServerBrowserManager.pingWave.Start((CancellationToken token, Action<Action> post) => TaskUtils.RunConcurrentlyAsync<EndPoint>(endPoints.Reverse<EndPoint>(), 32, (EndPoint endPoint) => ServerBrowserManager.PingEndPointAsync(endPoint, post, token), token), delegate
		{
			EventManager.Trigger<ServerBrowserPingsCompleted>();
		});
	}

	// Token: 0x060023BF RID: 9151 RVA: 0x00062B74 File Offset: 0x00060D74
	private static Task PingEndPointAsync(EndPoint endPoint, Action<Action> post, CancellationToken token)
	{
		ServerBrowserManager.<PingEndPointAsync>d__8 <PingEndPointAsync>d__;
		<PingEndPointAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
		<PingEndPointAsync>d__.endPoint = endPoint;
		<PingEndPointAsync>d__.post = post;
		<PingEndPointAsync>d__.token = token;
		<PingEndPointAsync>d__.<>1__state = -1;
		<PingEndPointAsync>d__.<>t__builder.Start<ServerBrowserManager.<PingEndPointAsync>d__8>(ref <PingEndPointAsync>d__);
		return <PingEndPointAsync>d__.<>t__builder.Task;
	}

	// Token: 0x04000EC2 RID: 3778
	[NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("ServerBrowserManager");

	// Token: 0x04000EC3 RID: 3779
	[NoAutoStaticsCleanup]
	private static readonly EventListener eventListener = new EventListener();

	// Token: 0x04000EC4 RID: 3780
	[NoAutoStaticsCleanup]
	private static readonly BackgroundJob pingWave = new BackgroundJob(ServerBrowserManager.Logger);
}
