using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using SuperSimpleTcp;
using Unity.Scripting.LifecycleManagement;

public class TCPClient
{
	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("TCPClient");

	private readonly EndPoint endPoint;

	private readonly int connectTimeoutMs;

	private SimpleTcpClient client;

	public bool IsConnected
	{
		get
		{
			if (client != null)
			{
				return client.IsConnected;
			}
			return false;
		}
	}

	public event Action Disconnected;

	public event Action<string> MessageReceived;

	public TCPClient(EndPoint endPoint, int connectTimeoutMs)
	{
		this.endPoint = endPoint;
		this.connectTimeoutMs = connectTimeoutMs;
	}

	public async Task ConnectAsync(CancellationToken cancellationToken)
	{
		client = new SimpleTcpClient(await ResolveAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false), endPoint.port);
		client.Settings.NoDelay = true;
		client.Settings.UseAsyncDataReceivedEvents = false;
		client.Settings.ConnectTimeoutMs = connectTimeoutMs;
		client.Events.Disconnected += delegate
		{
			this.Disconnected?.Invoke();
		};
		client.Events.DataReceived += OnDataReceived;
		await client.ConnectAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
	}

	public void SendMessage(string message)
	{
		client.Send(Encoding.UTF8.GetBytes(message));
	}

	public async Task DisconnectAsync()
	{
		if (client != null)
		{
			try
			{
				await client.DisconnectAsync().ConfigureAwait(continueOnCapturedContext: false);
			}
			catch (Exception ex)
			{
				Logger.Error($"Error disconnecting from server {endPoint}: {ex.Message}");
			}
			client.Dispose();
			client = null;
		}
	}

	private async Task<IPAddress> ResolveAsync(CancellationToken cancellationToken)
	{
		if (IPAddress.TryParse(endPoint.ipAddress, out var address))
		{
			return address;
		}
		Task<IPAddress[]> lookup = Dns.GetHostAddressesAsync(endPoint.ipAddress);
		await Task.WhenAny(lookup, Task.Delay(-1, cancellationToken)).ConfigureAwait(continueOnCapturedContext: false);
		if (!lookup.IsCompleted)
		{
			lookup.ContinueWith((Task<IPAddress[]> task) => task.Exception, TaskContinuationOptions.OnlyOnFaulted);
			cancellationToken.ThrowIfCancellationRequested();
		}
		IPAddress[] obj = await lookup.ConfigureAwait(continueOnCapturedContext: false);
		if (obj.Length == 0)
		{
			throw new SocketException(11001);
		}
		return obj[0];
	}

	private void OnDataReceived(object sender, DataReceivedEventArgs args)
	{
		try
		{
			this.MessageReceived?.Invoke(Encoding.UTF8.GetString(args.Data));
		}
		catch (Exception ex)
		{
			Logger.Error($"Error handling message from server {endPoint}: {ex.Message}");
		}
	}
}
