using System;
using System.Net;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using SuperSimpleTcp;
using Unity.Scripting.LifecycleManagement;

// Token: 0x02000200 RID: 512
public class TCPClient
{
	// Token: 0x1400000D RID: 13
	// (add) Token: 0x06000F57 RID: 3927 RVA: 0x00021650 File Offset: 0x0001F850
	// (remove) Token: 0x06000F58 RID: 3928 RVA: 0x00021688 File Offset: 0x0001F888
	public event Action Disconnected;

	// Token: 0x1400000E RID: 14
	// (add) Token: 0x06000F59 RID: 3929 RVA: 0x000216C0 File Offset: 0x0001F8C0
	// (remove) Token: 0x06000F5A RID: 3930 RVA: 0x000216F8 File Offset: 0x0001F8F8
	public event Action<string> MessageReceived;

	// Token: 0x170002AF RID: 687
	// (get) Token: 0x06000F5B RID: 3931 RVA: 0x0002172D File Offset: 0x0001F92D
	public bool IsConnected
	{
		get
		{
			return this.client != null && this.client.IsConnected;
		}
	}

	// Token: 0x06000F5C RID: 3932 RVA: 0x00021744 File Offset: 0x0001F944
	public TCPClient(EndPoint endPoint, int connectTimeoutMs)
	{
		this.endPoint = endPoint;
		this.connectTimeoutMs = connectTimeoutMs;
	}

	// Token: 0x06000F5D RID: 3933 RVA: 0x0002175C File Offset: 0x0001F95C
	public Task ConnectAsync(CancellationToken cancellationToken)
	{
		TCPClient.<ConnectAsync>d__13 <ConnectAsync>d__;
		<ConnectAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
		<ConnectAsync>d__.<>4__this = this;
		<ConnectAsync>d__.cancellationToken = cancellationToken;
		<ConnectAsync>d__.<>1__state = -1;
		<ConnectAsync>d__.<>t__builder.Start<TCPClient.<ConnectAsync>d__13>(ref <ConnectAsync>d__);
		return <ConnectAsync>d__.<>t__builder.Task;
	}

	// Token: 0x06000F5E RID: 3934 RVA: 0x000217A7 File Offset: 0x0001F9A7
	public void SendMessage(string message)
	{
		this.client.Send(Encoding.UTF8.GetBytes(message));
	}

	// Token: 0x06000F5F RID: 3935 RVA: 0x000217C0 File Offset: 0x0001F9C0
	public Task DisconnectAsync()
	{
		TCPClient.<DisconnectAsync>d__15 <DisconnectAsync>d__;
		<DisconnectAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
		<DisconnectAsync>d__.<>4__this = this;
		<DisconnectAsync>d__.<>1__state = -1;
		<DisconnectAsync>d__.<>t__builder.Start<TCPClient.<DisconnectAsync>d__15>(ref <DisconnectAsync>d__);
		return <DisconnectAsync>d__.<>t__builder.Task;
	}

	// Token: 0x06000F60 RID: 3936 RVA: 0x00021804 File Offset: 0x0001FA04
	private Task<IPAddress> ResolveAsync(CancellationToken cancellationToken)
	{
		TCPClient.<ResolveAsync>d__16 <ResolveAsync>d__;
		<ResolveAsync>d__.<>t__builder = AsyncTaskMethodBuilder<IPAddress>.Create();
		<ResolveAsync>d__.<>4__this = this;
		<ResolveAsync>d__.cancellationToken = cancellationToken;
		<ResolveAsync>d__.<>1__state = -1;
		<ResolveAsync>d__.<>t__builder.Start<TCPClient.<ResolveAsync>d__16>(ref <ResolveAsync>d__);
		return <ResolveAsync>d__.<>t__builder.Task;
	}

	// Token: 0x06000F61 RID: 3937 RVA: 0x00021850 File Offset: 0x0001FA50
	private void OnDataReceived(object sender, DataReceivedEventArgs args)
	{
		try
		{
			Action<string> messageReceived = this.MessageReceived;
			if (messageReceived != null)
			{
				messageReceived(Encoding.UTF8.GetString(args.Data));
			}
		}
		catch (Exception ex)
		{
			TCPClient.Logger.Error(string.Format("Error handling message from server {0}: {1}", this.endPoint, ex.Message));
		}
	}

	// Token: 0x04000558 RID: 1368
	[NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("TCPClient");

	// Token: 0x0400055B RID: 1371
	private readonly EndPoint endPoint;

	// Token: 0x0400055C RID: 1372
	private readonly int connectTimeoutMs;

	// Token: 0x0400055D RID: 1373
	private SimpleTcpClient client;
}
