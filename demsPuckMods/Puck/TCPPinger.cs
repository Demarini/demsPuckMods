using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.ExceptionServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Unity.Scripting.LifecycleManagement;

public static class TCPPinger
{
	private sealed class PingConnection<TReply> where TReply : class
	{
		private readonly TCPClient tcpClient;

		private readonly Func<string, TReply> parseReply;

		private readonly StringBuilder pendingReply = new StringBuilder();

		private TaskCompletionSource<(TReply Reply, long ReceivedTimestamp)> replyReceived;

		private double handshakeMs;

		private volatile bool hasAnswered;

		public bool IsClosedAfterAnswering
		{
			get
			{
				if (hasAnswered)
				{
					return !tcpClient.IsConnected;
				}
				return false;
			}
		}

		private PingConnection(TCPClient tcpClient, Func<string, TReply> parseReply)
		{
			this.tcpClient = tcpClient;
			this.parseReply = parseReply;
			tcpClient.MessageReceived += OnMessageReceived;
			tcpClient.Disconnected += OnDisconnected;
		}

		public static async Task<PingConnection<TReply>> ConnectAsync(EndPoint endPoint, Func<string, TReply> parseReply, CancellationToken cancellationToken)
		{
			TCPClient tCPClient = new TCPClient(endPoint, 1000);
			PingConnection<TReply> connection = new PingConnection<TReply>(tCPClient, parseReply);
			using CancellationTokenSource stepTimeout = CreateStepTimeout(cancellationToken);
			long connectTimestamp = Stopwatch.GetTimestamp();
			try
			{
				await tCPClient.ConnectAsync(stepTimeout.Token).ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (Exception ex)
			{
				await connection.CloseAsync().ConfigureAwait(continueOnCapturedContext: false);
				ExceptionDispatchInfo.Capture((ex as Exception) ?? throw ex).Throw();
			}
			connection.handshakeMs = GetMilliseconds(connectTimestamp, Stopwatch.GetTimestamp());
			return connection;
		}

		public async Task<TCPPing<TReply>> SampleAsync(string request, CancellationToken cancellationToken)
		{
			TaskCompletionSource<(TReply, long)> received = (replyReceived = new TaskCompletionSource<(TReply, long)>(TaskCreationOptions.RunContinuationsAsynchronously));
			if (!tcpClient.IsConnected)
			{
				throw new IOException("The server closed the connection");
			}
			using CancellationTokenSource stepTimeout = CreateStepTimeout(cancellationToken);
			using (stepTimeout.Token.Register(delegate
			{
				received.TrySetCanceled();
			}))
			{
				long sentTimestamp = Stopwatch.GetTimestamp();
				tcpClient.SendMessage(request);
				(TReply, long) obj = await received.Task.ConfigureAwait(continueOnCapturedContext: false);
				TReply item = obj.Item1;
				long item2 = obj.Item2;
				double a = Math.Min(handshakeMs, GetMilliseconds(sentTimestamp, item2));
				return new TCPPing<TReply>(item, (int)Math.Round(a));
			}
		}

		public Task CloseAsync()
		{
			return tcpClient.DisconnectAsync();
		}

		private void OnMessageReceived(string message)
		{
			long timestamp = Stopwatch.GetTimestamp();
			TaskCompletionSource<(TReply, long)> taskCompletionSource = replyReceived;
			if (taskCompletionSource == null)
			{
				return;
			}
			pendingReply.Append(message);
			if (pendingReply.Length > 16384)
			{
				taskCompletionSource.TrySetException(new InvalidDataException("The reply is too long"));
				return;
			}
			TReply val;
			try
			{
				val = parseReply(pendingReply.ToString());
			}
			catch (Exception exception)
			{
				taskCompletionSource.TrySetException(exception);
				return;
			}
			if (val != null)
			{
				pendingReply.Clear();
				replyReceived = null;
				hasAnswered = true;
				taskCompletionSource.TrySetResult((val, timestamp));
			}
		}

		private void OnDisconnected()
		{
			replyReceived?.TrySetException(new IOException("The server closed the connection"));
		}
	}

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("TCPPinger");

	private const int StepTimeoutMs = 1000;

	private const int MaxReplyLength = 16384;

	private const string ClosedByServerMessage = "The server closed the connection";

	public static async Task<TCPPing<TReply>?> PingAsync<TReply>(EndPoint endPoint, string request, Func<string, TReply> parseReply, bool reconnectsAfterFailure, Action<TCPPing<TReply>> improved, CancellationToken cancellationToken) where TReply : class
	{
		PingConnection<TReply> connection = null;
		TCPPing<TReply>? bestPing = null;
		string failure = null;
		int takenSamples = 0;
		object obj = null;
		try
		{
			while (takenSamples < 3 && !cancellationToken.IsCancellationRequested)
			{
				TCPPing<TReply> ping;
				try
				{
					if (connection == null)
					{
						connection = await PingConnection<TReply>.ConnectAsync(endPoint, parseReply, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
					}
					ping = await connection.SampleAsync(request, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				}
				catch (Exception ex)
				{
					bool closedAfterAnswering = connection?.IsClosedAfterAnswering ?? false;
					if (connection != null)
					{
						await connection.CloseAsync().ConfigureAwait(continueOnCapturedContext: false);
					}
					connection = null;
					if (cancellationToken.IsCancellationRequested)
					{
						break;
					}
					if (!closedAfterAnswering)
					{
						takenSamples++;
						failure = ((ex is OperationCanceledException) ? "timed out" : ex.Message);
						if (!reconnectsAfterFailure)
						{
							break;
						}
					}
					continue;
				}
				takenSamples++;
				if (!bestPing.HasValue || ping.RoundTripMs < bestPing.Value.RoundTripMs)
				{
					bestPing = ping;
					improved?.Invoke(ping);
				}
			}
		}
		catch (object obj2)
		{
			obj = obj2;
		}
		if (connection != null)
		{
			await connection.CloseAsync().ConfigureAwait(continueOnCapturedContext: false);
		}
		object obj3 = obj;
		if (obj3 != null)
		{
			ExceptionDispatchInfo.Capture((obj3 as Exception) ?? throw obj3).Throw();
		}
		if (!bestPing.HasValue && failure != null)
		{
			Logger.Warning($"Ping to {endPoint} failed: {failure}");
		}
		return bestPing;
	}

	private static CancellationTokenSource CreateStepTimeout(CancellationToken cancellationToken)
	{
		CancellationTokenSource cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
		cancellationTokenSource.CancelAfter(1000);
		return cancellationTokenSource;
	}

	private static double GetMilliseconds(long startTimestamp, long endTimestamp)
	{
		return (double)(endTimestamp - startTimestamp) * 1000.0 / (double)Stopwatch.Frequency;
	}
}
