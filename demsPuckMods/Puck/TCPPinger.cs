using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Unity.Scripting.LifecycleManagement;

// Token: 0x02000206 RID: 518
public static class TCPPinger
{
	// Token: 0x06000F7A RID: 3962 RVA: 0x00021F78 File Offset: 0x00020178
	public static Task<TCPPing<TReply>?> PingAsync<TReply>(EndPoint endPoint, string request, Func<string, TReply> parseReply, bool reconnectsAfterFailure, Action<TCPPing<TReply>> improved, CancellationToken cancellationToken) where TReply : class
	{
		TCPPinger.<PingAsync>d__4<TReply> <PingAsync>d__;
		<PingAsync>d__.<>t__builder = AsyncTaskMethodBuilder<TCPPing<!!0>?>.Create();
		<PingAsync>d__.endPoint = endPoint;
		<PingAsync>d__.request = request;
		<PingAsync>d__.parseReply = parseReply;
		<PingAsync>d__.reconnectsAfterFailure = reconnectsAfterFailure;
		<PingAsync>d__.improved = improved;
		<PingAsync>d__.cancellationToken = cancellationToken;
		<PingAsync>d__.<>1__state = -1;
		<PingAsync>d__.<>t__builder.Start<TCPPinger.<PingAsync>d__4<TReply>>(ref <PingAsync>d__);
		return <PingAsync>d__.<>t__builder.Task;
	}

	// Token: 0x06000F7B RID: 3963 RVA: 0x00021FE5 File Offset: 0x000201E5
	private static CancellationTokenSource CreateStepTimeout(CancellationToken cancellationToken)
	{
		CancellationTokenSource cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(new CancellationToken[]
		{
			cancellationToken
		});
		cancellationTokenSource.CancelAfter(1000);
		return cancellationTokenSource;
	}

	// Token: 0x06000F7C RID: 3964 RVA: 0x00022005 File Offset: 0x00020205
	private static double GetMilliseconds(long startTimestamp, long endTimestamp)
	{
		return (double)(endTimestamp - startTimestamp) * 1000.0 / (double)Stopwatch.Frequency;
	}

	// Token: 0x04000573 RID: 1395
	[NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("TCPPinger");

	// Token: 0x04000574 RID: 1396
	private const int StepTimeoutMs = 1000;

	// Token: 0x04000575 RID: 1397
	private const int MaxReplyLength = 16384;

	// Token: 0x04000576 RID: 1398
	private const string ClosedByServerMessage = "The server closed the connection";

	// Token: 0x02000207 RID: 519
	private sealed class PingConnection<TReply> where TReply : class
	{
		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x06000F7E RID: 3966 RVA: 0x0002202D File Offset: 0x0002022D
		public bool IsClosedAfterAnswering
		{
			get
			{
				return this.hasAnswered && !this.tcpClient.IsConnected;
			}
		}

		// Token: 0x06000F7F RID: 3967 RVA: 0x0002204C File Offset: 0x0002024C
		private PingConnection(TCPClient tcpClient, Func<string, TReply> parseReply)
		{
			this.tcpClient = tcpClient;
			this.parseReply = parseReply;
			tcpClient.MessageReceived += this.OnMessageReceived;
			tcpClient.Disconnected += this.OnDisconnected;
		}

		// Token: 0x06000F80 RID: 3968 RVA: 0x0002209C File Offset: 0x0002029C
		public static Task<TCPPinger.PingConnection<TReply>> ConnectAsync(EndPoint endPoint, Func<string, TReply> parseReply, CancellationToken cancellationToken)
		{
			TCPPinger.PingConnection<TReply>.<ConnectAsync>d__9 <ConnectAsync>d__;
			<ConnectAsync>d__.<>t__builder = AsyncTaskMethodBuilder<TCPPinger.PingConnection<!0>>.Create();
			<ConnectAsync>d__.endPoint = endPoint;
			<ConnectAsync>d__.parseReply = parseReply;
			<ConnectAsync>d__.cancellationToken = cancellationToken;
			<ConnectAsync>d__.<>1__state = -1;
			<ConnectAsync>d__.<>t__builder.Start<TCPPinger.PingConnection<TReply>.<ConnectAsync>d__9>(ref <ConnectAsync>d__);
			return <ConnectAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06000F81 RID: 3969 RVA: 0x000220F0 File Offset: 0x000202F0
		public Task<TCPPing<TReply>> SampleAsync(string request, CancellationToken cancellationToken)
		{
			TCPPinger.PingConnection<TReply>.<SampleAsync>d__10 <SampleAsync>d__;
			<SampleAsync>d__.<>t__builder = AsyncTaskMethodBuilder<TCPPing<!0>>.Create();
			<SampleAsync>d__.<>4__this = this;
			<SampleAsync>d__.request = request;
			<SampleAsync>d__.cancellationToken = cancellationToken;
			<SampleAsync>d__.<>1__state = -1;
			<SampleAsync>d__.<>t__builder.Start<TCPPinger.PingConnection<TReply>.<SampleAsync>d__10>(ref <SampleAsync>d__);
			return <SampleAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06000F82 RID: 3970 RVA: 0x00022143 File Offset: 0x00020343
		public Task CloseAsync()
		{
			return this.tcpClient.DisconnectAsync();
		}

		// Token: 0x06000F83 RID: 3971 RVA: 0x00022150 File Offset: 0x00020350
		private void OnMessageReceived(string message)
		{
			long timestamp = Stopwatch.GetTimestamp();
			TaskCompletionSource<ValueTuple<TReply, long>> taskCompletionSource = this.replyReceived;
			if (taskCompletionSource == null)
			{
				return;
			}
			this.pendingReply.Append(message);
			if (this.pendingReply.Length > 16384)
			{
				taskCompletionSource.TrySetException(new InvalidDataException("The reply is too long"));
				return;
			}
			TReply treply;
			try
			{
				treply = this.parseReply(this.pendingReply.ToString());
			}
			catch (Exception exception)
			{
				taskCompletionSource.TrySetException(exception);
				return;
			}
			if (treply == null)
			{
				return;
			}
			this.pendingReply.Clear();
			this.replyReceived = null;
			this.hasAnswered = true;
			taskCompletionSource.TrySetResult(new ValueTuple<!0, long>(treply, timestamp));
		}

		// Token: 0x06000F84 RID: 3972 RVA: 0x00022208 File Offset: 0x00020408
		private void OnDisconnected()
		{
			TaskCompletionSource<ValueTuple<!0, long>> taskCompletionSource = this.replyReceived;
			if (taskCompletionSource == null)
			{
				return;
			}
			taskCompletionSource.TrySetException(new IOException("The server closed the connection"));
		}

		// Token: 0x04000577 RID: 1399
		private readonly TCPClient tcpClient;

		// Token: 0x04000578 RID: 1400
		private readonly Func<string, TReply> parseReply;

		// Token: 0x04000579 RID: 1401
		private readonly StringBuilder pendingReply = new StringBuilder();

		// Token: 0x0400057A RID: 1402
		[TupleElementNames(new string[]
		{
			"Reply",
			"ReceivedTimestamp"
		})]
		private TaskCompletionSource<ValueTuple<TReply, long>> replyReceived;

		// Token: 0x0400057B RID: 1403
		private double handshakeMs;

		// Token: 0x0400057C RID: 1404
		private volatile bool hasAnswered;
	}
}
