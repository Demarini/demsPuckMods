using System;
using System.IO;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

public static class ServerPinger
{
	private static readonly string PreviewRequest = JsonSerializer.Serialize(new TCPServerPreviewRequest());

	public static async Task<bool> PingAsync(EndPoint endPoint, Action<ServerPreviewData> previewImproved, CancellationToken cancellationToken)
	{
		return (await TCPPinger.PingAsync(endPoint, PreviewRequest, ParsePreviewResponse, reconnectsAfterFailure: false, delegate(TCPPing<TCPServerPreviewResponse> improvedPing)
		{
			previewImproved(CreatePreviewData(improvedPing));
		}, cancellationToken).ConfigureAwait(continueOnCapturedContext: false)).HasValue;
	}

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

	private static TCPServerPreviewResponse ParsePreviewResponse(string json)
	{
		if (!json.TrimEnd().EndsWith("}", StringComparison.Ordinal))
		{
			return null;
		}
		TCPServerPreviewResponse tCPServerPreviewResponse;
		try
		{
			tCPServerPreviewResponse = JsonSerializer.Deserialize<TCPServerPreviewResponse>(json);
		}
		catch (JsonException)
		{
			return null;
		}
		if (tCPServerPreviewResponse == null || tCPServerPreviewResponse.type != TCPServerMessageType.PreviewResponse)
		{
			throw new InvalidDataException("The server replied without a preview");
		}
		return tCPServerPreviewResponse;
	}
}
