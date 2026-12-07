using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Unity.Scripting.LifecycleManagement;

public static class ServerBrowserManager
{
	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("ServerBrowserManager");

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly EventListener eventListener = new EventListener();

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly BackgroundJob pingWave = new BackgroundJob(Logger);

	public static void Initialize()
	{
		eventListener.Subscribe<ServerBrowserRefreshRequested>(OnServerBrowserRefreshRequested);
		eventListener.Subscribe<PlayerGetServerBrowserEndPointsResponded>(OnPlayerGetServerBrowserEndPointsResponded);
	}

	public static void Dispose()
	{
		pingWave.Cancel();
		eventListener.Dispose();
	}

	private static void OnServerBrowserRefreshRequested(ServerBrowserRefreshRequested message)
	{
		if (message.IsForced)
		{
			BackendTransportManager.ForgetRecentAnswers<PlayerGetServerBrowserEndPointsRequest>();
		}
		BackendTransportManager.Send(new PlayerGetServerBrowserEndPointsRequest());
	}

	private static void OnPlayerGetServerBrowserEndPointsResponded(PlayerGetServerBrowserEndPointsResponded message)
	{
		ServerBrowserEndPointsResponse response = message.Response;
		if (response.success)
		{
			PingEndPoints(response.data.endPoints);
		}
	}

	private static void PingEndPoints(EndPoint[] endPoints)
	{
		EventManager.Trigger(new ServerBrowserEndPointsReceived(endPoints));
		pingWave.Start((CancellationToken token, Action<Action> post) => TaskUtils.RunConcurrentlyAsync(Enumerable.Reverse(endPoints), 32, (EndPoint endPoint) => PingEndPointAsync(endPoint, post, token), token), delegate
		{
			EventManager.Trigger<ServerBrowserPingsCompleted>();
		});
	}

	private static async Task PingEndPointAsync(EndPoint endPoint, Action<Action> post, CancellationToken token)
	{
		if (!(await ServerPinger.PingAsync(endPoint, ReportPreview, token).ConfigureAwait(continueOnCapturedContext: false)))
		{
			ReportPreview(null);
		}
		void ReportPreview(ServerPreviewData previewData)
		{
			post(delegate
			{
				EventManager.Trigger(new ServerPreviewReceived(endPoint, previewData));
			});
		}
	}
}
