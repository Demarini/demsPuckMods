using System;
using System.Text;
using System.Threading.Tasks;
using SuperSimpleTcp;
using Unity.Scripting.LifecycleManagement;

// Token: 0x0200020C RID: 524
public class TCPServer
{
	// Token: 0x1400000F RID: 15
	// (add) Token: 0x06000F8D RID: 3981 RVA: 0x00022BC0 File Offset: 0x00020DC0
	// (remove) Token: 0x06000F8E RID: 3982 RVA: 0x00022BF8 File Offset: 0x00020DF8
	public event Action<ushort> OnServerStarted;

	// Token: 0x14000010 RID: 16
	// (add) Token: 0x06000F8F RID: 3983 RVA: 0x00022C30 File Offset: 0x00020E30
	// (remove) Token: 0x06000F90 RID: 3984 RVA: 0x00022C68 File Offset: 0x00020E68
	public event Action<Exception> OnServerStartFailed;

	// Token: 0x14000011 RID: 17
	// (add) Token: 0x06000F91 RID: 3985 RVA: 0x00022CA0 File Offset: 0x00020EA0
	// (remove) Token: 0x06000F92 RID: 3986 RVA: 0x00022CD8 File Offset: 0x00020ED8
	public event Action<ushort> OnServerStopped;

	// Token: 0x14000012 RID: 18
	// (add) Token: 0x06000F93 RID: 3987 RVA: 0x00022D10 File Offset: 0x00020F10
	// (remove) Token: 0x06000F94 RID: 3988 RVA: 0x00022D48 File Offset: 0x00020F48
	public event Action<string> OnClientConnected;

	// Token: 0x14000013 RID: 19
	// (add) Token: 0x06000F95 RID: 3989 RVA: 0x00022D80 File Offset: 0x00020F80
	// (remove) Token: 0x06000F96 RID: 3990 RVA: 0x00022DB8 File Offset: 0x00020FB8
	public event Action<string> OnClientDisconnected;

	// Token: 0x14000014 RID: 20
	// (add) Token: 0x06000F97 RID: 3991 RVA: 0x00022DF0 File Offset: 0x00020FF0
	// (remove) Token: 0x06000F98 RID: 3992 RVA: 0x00022E28 File Offset: 0x00021028
	public event Action<string, string> OnMessageReceived;

	// Token: 0x14000015 RID: 21
	// (add) Token: 0x06000F99 RID: 3993 RVA: 0x00022E60 File Offset: 0x00021060
	// (remove) Token: 0x06000F9A RID: 3994 RVA: 0x00022E98 File Offset: 0x00021098
	public event Action<string, string> OnMessageSent;

	// Token: 0x06000F9B RID: 3995 RVA: 0x00022ED0 File Offset: 0x000210D0
	public TCPServer(ushort port)
	{
		this.Server = new SimpleTcpServer("0.0.0.0", (int)port);
		this.Server.Settings.IdleClientTimeoutMs = 1000;
		this.Server.Settings.NoDelay = true;
		this.Server.Settings.UseAsyncDataReceivedEvents = false;
		this.Server.Events.ClientConnected += delegate(object sender, ConnectionEventArgs args)
		{
			Action<string> onClientConnected = this.OnClientConnected;
			if (onClientConnected == null)
			{
				return;
			}
			onClientConnected(args.IpPort);
		};
		this.Server.Events.ClientDisconnected += delegate(object sender, ConnectionEventArgs args)
		{
			Action<string> onClientDisconnected = this.OnClientDisconnected;
			if (onClientDisconnected == null)
			{
				return;
			}
			onClientDisconnected(args.IpPort);
		};
		this.Server.Events.DataReceived += delegate(object sender, DataReceivedEventArgs args)
		{
			this.OnDataReceived(sender, args);
		};
	}

	// Token: 0x06000F9C RID: 3996 RVA: 0x00022F80 File Offset: 0x00021180
	public void Start()
	{
		try
		{
			if (!this.Server.IsListening)
			{
				this.Server.Start();
				TCPServer.Logger.Info(string.Format("Started TCP listener on {0}:{1}", "0.0.0.0", this.Server.Port));
				Action<ushort> onServerStarted = this.OnServerStarted;
				if (onServerStarted != null)
				{
					onServerStarted((ushort)this.Server.Port);
				}
			}
		}
		catch (Exception ex)
		{
			TCPServer.Logger.Error(string.Format("Server start failed on port {0}: {1}", this.Server.Port, ex.Message));
			Action<Exception> onServerStartFailed = this.OnServerStartFailed;
			if (onServerStartFailed != null)
			{
				onServerStartFailed(ex);
			}
		}
	}

	// Token: 0x06000F9D RID: 3997 RVA: 0x00023044 File Offset: 0x00021244
	public void StartAsync()
	{
		Task.Run(delegate()
		{
			this.Start();
		});
	}

	// Token: 0x06000F9E RID: 3998 RVA: 0x00023058 File Offset: 0x00021258
	public void Stop()
	{
		this.Server.Stop();
		TCPServer.Logger.Info(string.Format("Server stopped on port {0}", this.Server.Port));
		Action<ushort> onServerStopped = this.OnServerStopped;
		if (onServerStopped == null)
		{
			return;
		}
		onServerStopped((ushort)this.Server.Port);
	}

	// Token: 0x06000F9F RID: 3999 RVA: 0x000230B0 File Offset: 0x000212B0
	public void StopAsync()
	{
		Task.Run(delegate()
		{
			this.Stop();
		});
	}

	// Token: 0x06000FA0 RID: 4000 RVA: 0x000230C4 File Offset: 0x000212C4
	public void SendMessage(string ipPort, string message)
	{
		try
		{
			byte[] bytes = Encoding.UTF8.GetBytes(message);
			this.Server.Send(ipPort, bytes);
			Action<string, string> onMessageSent = this.OnMessageSent;
			if (onMessageSent != null)
			{
				onMessageSent(ipPort, message);
			}
		}
		catch (Exception ex)
		{
			TCPServer.Logger.Error("Error sending message to client " + ipPort + ": " + ex.Message);
		}
	}

	// Token: 0x06000FA1 RID: 4001 RVA: 0x00023134 File Offset: 0x00021334
	public void SendMessageAsync(string ipPort, string message)
	{
		Task.Run(delegate()
		{
			this.SendMessage(ipPort, message);
		});
	}

	// Token: 0x06000FA2 RID: 4002 RVA: 0x00023164 File Offset: 0x00021364
	public void DisconnectClient(string ipPort)
	{
		try
		{
			this.Server.DisconnectClient(ipPort);
		}
		catch (Exception ex)
		{
			TCPServer.Logger.Error("Error disconnecting client " + ipPort + ": " + ex.Message);
		}
	}

	// Token: 0x06000FA3 RID: 4003 RVA: 0x000231B4 File Offset: 0x000213B4
	private void OnDataReceived(object sender, DataReceivedEventArgs args)
	{
		try
		{
			string @string = Encoding.UTF8.GetString(args.Data);
			Action<string, string> onMessageReceived = this.OnMessageReceived;
			if (onMessageReceived != null)
			{
				onMessageReceived(args.IpPort, @string);
			}
		}
		catch (Exception ex)
		{
			TCPServer.Logger.Error("Error deserializing message from client " + args.IpPort + ": " + ex.Message);
		}
	}

	// Token: 0x040005A8 RID: 1448
	[NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("TCPServer");

	// Token: 0x040005B0 RID: 1456
	public SimpleTcpServer Server;
}
