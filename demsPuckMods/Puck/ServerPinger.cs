using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

// Token: 0x0200040D RID: 1037
public static class ServerPinger
{
	// Token: 0x060023CE RID: 9166 RVA: 0x00062DEC File Offset: 0x00060FEC
	public static Task<bool> PingAsync(EndPoint endPoint, Action<ServerPreviewData> previewImproved, CancellationToken cancellationToken)
	{
		ServerPinger.<PingAsync>d__1 <PingAsync>d__;
		<PingAsync>d__.<>t__builder = AsyncTaskMethodBuilder<bool>.Create();
		<PingAsync>d__.endPoint = endPoint;
		<PingAsync>d__.previewImproved = previewImproved;
		<PingAsync>d__.cancellationToken = cancellationToken;
		<PingAsync>d__.<>1__state = -1;
		<PingAsync>d__.<>t__builder.Start<ServerPinger.<PingAsync>d__1>(ref <PingAsync>d__);
		return <PingAsync>d__.<>t__builder.Task;
	}

	// Token: 0x060023CF RID: 9167 RVA: 0x00062E40 File Offset: 0x00061040
	private static ServerPreviewData CreatePreviewData(TCPPing<TCPServerPreviewResponse> ping)
	{
		TCPServerPreviewResponse reply = ping.Reply;
		return new ServerPreviewData
		{
			name = reply.name,
			players = reply.players,
			maxPlayers = reply.maxPlayers,
			isPasswordProtected = reply.isPasswordProtected,
			clientRequiredModIds = (reply.clientRequiredModIds ?? Array.Empty<string>()),
			ping = ping.RoundTripMs
		};
	}

	// Token: 0x060023D0 RID: 9168 RVA: 0x00062EAC File Offset: 0x000610AC
	private static TCPServerPreviewResponse ParsePreviewResponse(string json)
	{
		if (!json.TrimEnd().EndsWith("}", StringComparison.Ordinal))
		{
			return null;
		}
		TCPServerPreviewResponse tcpserverPreviewResponse;
		try
		{
			tcpserverPreviewResponse = JsonSerializer.Deserialize<TCPServerPreviewResponse>(json, null);
		}
		catch (JsonException)
		{
			return null;
		}
		if (tcpserverPreviewResponse == null || tcpserverPreviewResponse.type != TCPServerMessageType.PreviewResponse)
		{
			throw new InvalidDataException("The server replied without a preview");
		}
		return tcpserverPreviewResponse;
	}

	// Token: 0x04000ED5 RID: 3797
	private static readonly string PreviewRequest = JsonSerializer.Serialize<TCPServerPreviewRequest>(new TCPServerPreviewRequest(), null);
}
