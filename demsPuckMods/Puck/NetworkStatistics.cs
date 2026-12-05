using System;
using System.Runtime.CompilerServices;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using Unity.Networking.Transport;
using Unity.Networking.Transport.Analytics;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

// Token: 0x020001F9 RID: 505
public class NetworkStatistics : MonoBehaviour
{
	// Token: 0x170002A6 RID: 678
	// (get) Token: 0x06000F18 RID: 3864 RVA: 0x0002097E File Offset: 0x0001EB7E
	// (set) Token: 0x06000F19 RID: 3865 RVA: 0x00020985 File Offset: 0x0001EB85
	[AutoStaticsCleanup]
	public static NetworkDiagnostics? LatestNetworkDiagnostics { get; private set; }

	// Token: 0x170002A7 RID: 679
	// (get) Token: 0x06000F1A RID: 3866 RVA: 0x0002098D File Offset: 0x0001EB8D
	private static bool IsServer
	{
		get
		{
			return NetworkManager.Singleton != null && NetworkManager.Singleton.IsServer;
		}
	}

	// Token: 0x170002A8 RID: 680
	// (get) Token: 0x06000F1B RID: 3867 RVA: 0x000209A8 File Offset: 0x0001EBA8
	private float DiagnosticsInterval
	{
		get
		{
			if (!NetworkStatistics.IsServer)
			{
				return this.clientDiagnosticsInterval;
			}
			return this.serverDiagnosticsInterval;
		}
	}

	// Token: 0x06000F1C RID: 3868 RVA: 0x000209C0 File Offset: 0x0001EBC0
	private void Awake()
	{
		NetworkStatistics.LatestNetworkDiagnostics = null;
		this.eventListener.Subscribe<ClientStopped>(new Action<ClientStopped>(this.OnClientStopped));
		this.eventListener.Subscribe<ServerStopped>(new Action<ServerStopped>(this.OnServerStopped));
	}

	// Token: 0x06000F1D RID: 3869 RVA: 0x00020A0C File Offset: 0x0001EC0C
	private void OnDestroy()
	{
		this.eventListener.Dispose();
		NetworkStatistics.LatestNetworkDiagnostics = null;
	}

	// Token: 0x06000F1E RID: 3870 RVA: 0x00020A32 File Offset: 0x0001EC32
	private void OnClientStopped(ClientStopped message)
	{
		this.ResetDiagnostics();
	}

	// Token: 0x06000F1F RID: 3871 RVA: 0x00020A32 File Offset: 0x0001EC32
	private void OnServerStopped(ServerStopped message)
	{
		this.ResetDiagnostics();
	}

	// Token: 0x06000F20 RID: 3872 RVA: 0x00020A3C File Offset: 0x0001EC3C
	private void Update()
	{
		float diagnosticsInterval = this.DiagnosticsInterval;
		if (diagnosticsInterval <= 0f)
		{
			return;
		}
		DriverStatistics driverStatistics;
		if (!NetworkStatistics.TryGetDriverStatistics(out driverStatistics))
		{
			this.ResetDiagnostics();
			return;
		}
		this.RecordStall(driverStatistics.RxTotalPackets);
		this.diagnosticsTime += Time.unscaledDeltaTime;
		if (this.diagnosticsTime < diagnosticsInterval)
		{
			return;
		}
		this.TakeDiagnostics(driverStatistics);
	}

	// Token: 0x06000F21 RID: 3873 RVA: 0x00020A9C File Offset: 0x0001EC9C
	private void ResetDiagnostics()
	{
		this.lastDriverStatistics = null;
		this.hasPolledDriver = false;
		this.diagnosticsTime = 0f;
		this.maxStallTime = 0.0;
		NetworkStatistics.LatestNetworkDiagnostics = null;
	}

	// Token: 0x06000F22 RID: 3874 RVA: 0x00020AE4 File Offset: 0x0001ECE4
	private void RecordStall(ulong receivedPacketCount)
	{
		double realtimeSinceStartupAsDouble = Time.realtimeSinceStartupAsDouble;
		if (!this.hasPolledDriver || receivedPacketCount != this.lastReceivedPacketCount)
		{
			this.lastReceivedPacketCount = receivedPacketCount;
			this.lastReceivedPacketTime = realtimeSinceStartupAsDouble;
			this.hasPolledDriver = true;
		}
		this.maxStallTime = Math.Max(this.maxStallTime, realtimeSinceStartupAsDouble - this.lastReceivedPacketTime);
	}

	// Token: 0x06000F23 RID: 3875 RVA: 0x00020B38 File Offset: 0x0001ED38
	private void TakeDiagnostics(in DriverStatistics driverStatistics)
	{
		if (this.lastDriverStatistics != null)
		{
			DriverStatistics value = this.lastDriverStatistics.Value;
			this.TriggerDiagnosticsEvent(this.GetNetworkDiagnostics(driverStatistics, value));
		}
		this.lastDriverStatistics = new DriverStatistics?(driverStatistics);
		this.diagnosticsTime = 0f;
		this.maxStallTime = 0.0;
	}

	// Token: 0x06000F24 RID: 3876 RVA: 0x00020B98 File Offset: 0x0001ED98
	private NetworkDiagnostics GetNetworkDiagnostics(in DriverStatistics driverStatistics, in DriverStatistics lastStatistics)
	{
		return new NetworkDiagnostics
		{
			WindowTime = this.diagnosticsTime,
			MaxStallTime = this.maxStallTime,
			SentWireByteCount = NetworkStatistics.GetDelta(driverStatistics.TxTotalBytes, lastStatistics.TxTotalBytes),
			ReceivedWireByteCount = NetworkStatistics.GetDelta(driverStatistics.RxTotalBytes, lastStatistics.RxTotalBytes),
			SentPacketCount = NetworkStatistics.GetDelta(driverStatistics.TxTotalPackets, lastStatistics.TxTotalPackets),
			ReceivedPacketCount = NetworkStatistics.GetDelta(driverStatistics.RxTotalPackets, lastStatistics.RxTotalPackets)
		};
	}

	// Token: 0x06000F25 RID: 3877 RVA: 0x00020C28 File Offset: 0x0001EE28
	private void TriggerDiagnosticsEvent(NetworkDiagnostics networkDiagnostics)
	{
		NetworkStatistics.LatestNetworkDiagnostics = new NetworkDiagnostics?(networkDiagnostics);
		if (NetworkStatistics.IsServer)
		{
			if (EventManager.HasListeners<ServerNetworkDiagnostics>())
			{
				EventManager.Trigger<ServerNetworkDiagnostics>(new ServerNetworkDiagnostics(networkDiagnostics));
			}
			return;
		}
		if (EventManager.HasListeners<ClientNetworkDiagnostics>())
		{
			EventManager.Trigger<ClientNetworkDiagnostics>(new ClientNetworkDiagnostics(networkDiagnostics));
		}
	}

	// Token: 0x06000F26 RID: 3878 RVA: 0x00020C64 File Offset: 0x0001EE64
	private static bool TryGetDriverStatistics(out DriverStatistics driverStatistics)
	{
		driverStatistics = default(DriverStatistics);
		NetworkManager singleton = NetworkManager.Singleton;
		if (singleton == null || !singleton.IsListening)
		{
			return false;
		}
		UnityTransport unityTransport = singleton.NetworkConfig.NetworkTransport as UnityTransport;
		if (!unityTransport)
		{
			return false;
		}
		ref NetworkDriver networkDriver = ref unityTransport.GetNetworkDriver();
		if (!networkDriver.IsCreated)
		{
			return false;
		}
		driverStatistics = networkDriver.GetStatistics();
		return true;
	}

	// Token: 0x06000F27 RID: 3879 RVA: 0x00020CCA File Offset: 0x0001EECA
	private static ulong GetDelta(ulong current, ulong last)
	{
		if (current < last)
		{
			return current;
		}
		return current - last;
	}

	// Token: 0x06000F28 RID: 3880 RVA: 0x00020CD8 File Offset: 0x0001EED8
	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		NetworkStatistics.LatestNetworkDiagnostics = null;
	}

	// Token: 0x0400053E RID: 1342
	[Header("Settings")]
	[SerializeField]
	[Tooltip("Seconds between ServerNetworkDiagnostics events measuring transport traffic while running as the server. 0 disables diagnostics.")]
	private float serverDiagnosticsInterval;

	// Token: 0x0400053F RID: 1343
	[SerializeField]
	[Tooltip("Seconds between ClientNetworkDiagnostics events measuring transport traffic while running as a client, for UI display. 0 disables diagnostics.")]
	private float clientDiagnosticsInterval = 1f;

	// Token: 0x04000540 RID: 1344
	private readonly EventListener eventListener = new EventListener();

	// Token: 0x04000541 RID: 1345
	private float diagnosticsTime;

	// Token: 0x04000542 RID: 1346
	private DriverStatistics? lastDriverStatistics;

	// Token: 0x04000543 RID: 1347
	private ulong lastReceivedPacketCount;

	// Token: 0x04000544 RID: 1348
	private double lastReceivedPacketTime;

	// Token: 0x04000545 RID: 1349
	private bool hasPolledDriver;

	// Token: 0x04000546 RID: 1350
	private double maxStallTime;

	// Token: 0x04000548 RID: 1352
	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode(new Action(NetworkStatistics.__AutoStaticsCleanup_UnityEngine_PlayModeScope_Both), "NetworkStatistics");
}
