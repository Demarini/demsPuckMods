using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

public static class TaskUtils
{
	public static Task RunConcurrentlyAsync<T>(IEnumerable<T> items, int maxConcurrency, Func<T, Task> run, CancellationToken cancellationToken)
	{
		ConcurrentQueue<T> queue = new ConcurrentQueue<T>(items);
		Task[] array = new Task[Math.Min(maxConcurrency, queue.Count)];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = Task.Run(() => RunQueueAsync(queue, run, cancellationToken));
		}
		return Task.WhenAll(array);
	}

	private static async Task RunQueueAsync<T>(ConcurrentQueue<T> queue, Func<T, Task> run, CancellationToken cancellationToken)
	{
		T result;
		while (!cancellationToken.IsCancellationRequested && queue.TryDequeue(out result))
		{
			await run(result).ConfigureAwait(continueOnCapturedContext: false);
		}
	}
}
