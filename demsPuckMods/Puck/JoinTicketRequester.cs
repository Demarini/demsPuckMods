using System;
using Unity.Scripting.LifecycleManagement;

// Token: 0x020001F7 RID: 503
internal sealed class JoinTicketRequester
{
	// Token: 0x170002A1 RID: 673
	// (get) Token: 0x06000F07 RID: 3847 RVA: 0x00020708 File Offset: 0x0001E908
	public bool IsRequesting
	{
		get
		{
			return this.request != null;
		}
	}

	// Token: 0x06000F08 RID: 3848 RVA: 0x00020713 File Offset: 0x0001E913
	public JoinTicketRequester(Action<string> issued, Action<string> refused)
	{
		this.issued = issued;
		this.refused = refused;
		this.eventListener.Subscribe<PlayerJoinTicketResponded>(new Action<PlayerJoinTicketResponded>(this.OnPlayerJoinTicketResponded));
	}

	// Token: 0x06000F09 RID: 3849 RVA: 0x0002074B File Offset: 0x0001E94B
	public void Dispose()
	{
		this.eventListener.Dispose();
	}

	// Token: 0x06000F0A RID: 3850 RVA: 0x00020758 File Offset: 0x0001E958
	public void Request(EndPoint endPoint)
	{
		JoinTicketRequester.Logger.Info(string.Format("Requesting join ticket for {0}:{1}", endPoint.ipAddress, endPoint.port));
		this.request = new PlayerJoinTicketRequest
		{
			ipAddress = endPoint.ipAddress,
			port = endPoint.port
		};
		BackendTransportManager.Send(this.request);
	}

	// Token: 0x06000F0B RID: 3851 RVA: 0x000207B8 File Offset: 0x0001E9B8
	public void Cancel()
	{
		this.request = null;
	}

	// Token: 0x06000F0C RID: 3852 RVA: 0x000207C4 File Offset: 0x0001E9C4
	private void OnPlayerJoinTicketResponded(PlayerJoinTicketResponded message)
	{
		if (message.Request != this.request)
		{
			return;
		}
		this.Cancel();
		if (message.Response.success)
		{
			this.issued(message.Response.data.ticket);
			return;
		}
		this.refused(message.Response.errorData.message);
	}

	// Token: 0x04000532 RID: 1330
	[NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("JoinTicketRequester");

	// Token: 0x04000533 RID: 1331
	private readonly EventListener eventListener = new EventListener();

	// Token: 0x04000534 RID: 1332
	private readonly Action<string> issued;

	// Token: 0x04000535 RID: 1333
	private readonly Action<string> refused;

	// Token: 0x04000536 RID: 1334
	private PlayerJoinTicketRequest request;
}
