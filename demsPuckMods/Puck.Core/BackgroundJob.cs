using System;
using System.Threading;
using System.Threading.Tasks;

public class BackgroundJob
{
	private readonly Logger logger;

	private CancellationTokenSource currentCts;

	public BackgroundJob(Logger logger)
	{
		this.logger = logger;
	}

	public void Start(Func<CancellationToken, Action<Action>, Task> work, Action completed)
	{
		Cancel();
		CancellationTokenSource cts = (currentCts = new CancellationTokenSource());
		Task running = work(cts.Token, PostIfCurrent);
		Task.Run(async delegate
		{
			try
			{
				await running.ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (Exception ex)
			{
				logger.Error("Background job failed: " + ex.Message);
			}
			MainThreadDispatcher.Enqueue(delegate
			{
				Finish(cts, completed);
			});
		});
		void PostIfCurrent(Action action)
		{
			MainThreadDispatcher.Enqueue(delegate
			{
				if (currentCts == cts)
				{
					action();
				}
			});
		}
	}

	public void Cancel()
	{
		currentCts?.Cancel();
		currentCts = null;
	}

	private void Finish(CancellationTokenSource cts, Action completed)
	{
		bool num = currentCts == cts;
		if (num)
		{
			currentCts = null;
		}
		cts.Dispose();
		if (num)
		{
			completed();
		}
	}
}
