using System;
using System.Runtime.CompilerServices;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using Unity.Networking.Transport;
using Unity.Networking.Transport.Analytics;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public class NetworkStatistics : MonoBehaviour
{
	private const string ServerDiagnosticsIntervalEnvironmentVariable = "PUCK_NETWORK_DIAGNOSTICS_INTERVAL";

	private const string ServerDiagnosticsIntervalArgument = "--networkDiagnosticsInterval";

	[Header("Settings")]
	[SerializeField]
	[Tooltip("Seconds between ClientNetworkDiagnostics events measuring transport traffic while running as a client, for UI display. 0 disables diagnostics.")]
	private float clientDiagnosticsInterval = 1f;

	private readonly EventListener eventListener = new EventListener();

	private float serverDiagnosticsInterval;

	private float diagnosticsTime;

	private DriverStatistics? lastDriverStatistics;

	private ulong lastReceivedPacketCount;

	private double lastReceivedPacketTime;

	private bool hasPolledDriver;

	private double maxStallTime;

	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode(delegate
	{
		LatestNetworkDiagnostics = null;
	}, "NetworkStatistics");

	[AutoStaticsCleanup]
	public static NetworkDiagnostics? LatestNetworkDiagnostics { get; private set; }

	private static bool IsServer
	{
		get
		{
			if (NetworkManager.Singleton != null)
			{
				return NetworkManager.Singleton.IsServer;
			}
			return false;
		}
	}

	private float DiagnosticsInterval
	{
		get
		{
			if (!IsServer)
			{
				return clientDiagnosticsInterval;
			}
			return serverDiagnosticsInterval;
		}
	}

	private void Awake()
	{
		LatestNetworkDiagnostics = null;
		serverDiagnosticsInterval = DiagnosticsUtils.ReadInterval("PUCK_NETWORK_DIAGNOSTICS_INTERVAL", "--networkDiagnosticsInterval");
		eventListener.Subscribe<ClientStopped>(OnClientStopped);
		eventListener.Subscribe<ServerStopped>(OnServerStopped);
	}

	private void OnDestroy()
	{
		eventListener.Dispose();
		LatestNetworkDiagnostics = null;
	}

	private void OnClientStopped(ClientStopped message)
	{
		ResetDiagnostics();
	}

	private void OnServerStopped(ServerStopped message)
	{
		ResetDiagnostics();
	}

	private void Update()
	{
		float diagnosticsInterval = DiagnosticsInterval;
		if (diagnosticsInterval <= 0f)
		{
			return;
		}
		if (!TryGetDriverStatistics(out var driverStatistics))
		{
			ResetDiagnostics();
			return;
		}
		RecordStall(driverStatistics.RxTotalPackets);
		diagnosticsTime += Time.unscaledDeltaTime;
		if (!(diagnosticsTime < diagnosticsInterval))
		{
			TakeDiagnostics(in driverStatistics);
		}
	}

	private void ResetDiagnostics()
	{
		lastDriverStatistics = null;
		hasPolledDriver = false;
		diagnosticsTime = 0f;
		maxStallTime = 0.0;
		LatestNetworkDiagnostics = null;
	}

	private void RecordStall(ulong receivedPacketCount)
	{
		double realtimeSinceStartupAsDouble = Time.realtimeSinceStartupAsDouble;
		if (!hasPolledDriver || receivedPacketCount != lastReceivedPacketCount)
		{
			lastReceivedPacketCount = receivedPacketCount;
			lastReceivedPacketTime = realtimeSinceStartupAsDouble;
			hasPolledDriver = true;
		}
		maxStallTime = Math.Max(maxStallTime, realtimeSinceStartupAsDouble - lastReceivedPacketTime);
	}

	private void TakeDiagnostics(in DriverStatistics driverStatistics)
	{
		if (lastDriverStatistics.HasValue)
		{
			TriggerDiagnosticsEvent(GetNetworkDiagnostics(in driverStatistics, lastDriverStatistics.Value));
		}
		lastDriverStatistics = driverStatistics;
		diagnosticsTime = 0f;
		maxStallTime = 0.0;
	}

	private NetworkDiagnostics GetNetworkDiagnostics(in DriverStatistics driverStatistics, in DriverStatistics lastStatistics)
	{
		return new NetworkDiagnostics
		{
			WindowTime = diagnosticsTime,
			MaxStallTime = maxStallTime,
			SentWireByteCount = GetDelta(driverStatistics.TxTotalBytes, lastStatistics.TxTotalBytes),
			ReceivedWireByteCount = GetDelta(driverStatistics.RxTotalBytes, lastStatistics.RxTotalBytes),
			SentPacketCount = GetDelta(driverStatistics.TxTotalPackets, lastStatistics.TxTotalPackets),
			ReceivedPacketCount = GetDelta(driverStatistics.RxTotalPackets, lastStatistics.RxTotalPackets)
		};
	}

	private void TriggerDiagnosticsEvent(NetworkDiagnostics networkDiagnostics)
	{
		LatestNetworkDiagnostics = networkDiagnostics;
		if (IsServer)
		{
			if (EventManager.HasListeners<ServerNetworkDiagnostics>())
			{
				EventManager.Trigger(new ServerNetworkDiagnostics(networkDiagnostics));
			}
		}
		else if (EventManager.HasListeners<ClientNetworkDiagnostics>())
		{
			EventManager.Trigger(new ClientNetworkDiagnostics(networkDiagnostics));
		}
	}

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

	private static ulong GetDelta(ulong current, ulong last)
	{
		if (current < last)
		{
			return current;
		}
		return current - last;
	}

	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		LatestNetworkDiagnostics = null;
	}
}
