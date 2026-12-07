using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class UIToasts : UIView
{
	private readonly record struct StatusToast(string Content, ToastTone Tone, ToastAction? Action = null);

	private const string SteamInitializingContent = "Initializing Steam...";

	private const string SteamConnectingContent = "Connecting to Steam...";

	private const string PlayerAuthenticatingContent = "Authenticating...";

	private const string ServerConnectingContent = "Connecting to server...";

	private const string BackendConnectingContent = "Connecting to Puck backend...";

	private const string BackendReconnectingContent = "Disconnected from Puck backend, reconnecting...";

	private const string DeployedServerStartingContent = "Starting your server...";

	private const string DeployedServerReadyContent = "Your server is ready";

	private const string DeployedServerConnectLabel = "CONNECT";

	private const float DefaultHideDelay = 3f;

	private const string SteamInitializationToast = "steamInitialization";

	private const string SteamConnectionToast = "steamConnection";

	private const string SteamAuthenticationToast = "steamAuthentication";

	private const string PlayerAuthenticationToast = "playerAuthentication";

	private const string PlayerAuthenticationRetryToast = "playerAuthenticationRetry";

	private const string ServerConnectionToast = "serverConnection";

	private const string BackendConnectionToast = "webSocketConnection";

	private const string DeployServerToast = "playerDeployServer";

	private const string ServerDeploymentToast = "serverDeployment";

	private const string FinalizeTransactionToast = "playerFinalizeTransaction";

	[Header("References")]
	[SerializeField]
	public VisualTreeAsset toastAsset;

	private Dictionary<string, Toast> nameToastMap = new Dictionary<string, Toast>();

	private VisualElement toasts;

	protected override void Initialize()
	{
		toasts = base.View.Query<VisualElement>("Toasts");
		ClearToasts();
	}

	protected override void Render()
	{
		RenderStatusToast("steamInitialization", GetSteamInitializationToast());
		RenderStatusToast("steamConnection", GetSteamConnectionToast());
		RenderStatusToast("webSocketConnection", GetBackendConnectionToast());
		RenderStatusToast("playerAuthentication", GetPlayerAuthenticationToast());
		RenderStatusToast("serverConnection", GetServerConnectionToast());
		RenderStatusToast("serverDeployment", GetServerDeploymentToast());
	}

	private void RenderStatusToast(string name, StatusToast? statusToast)
	{
		if (statusToast.HasValue)
		{
			StatusToast valueOrDefault = statusToast.GetValueOrDefault();
			if (!IsToastShowing(name, valueOrDefault.Content))
			{
				ShowToast(name, valueOrDefault.Content, valueOrDefault.Tone, float.PositiveInfinity, valueOrDefault.Action);
			}
		}
		else
		{
			HideToast(name);
		}
	}

	private bool IsToastShowing(string name, string content)
	{
		if (nameToastMap.TryGetValue(name, out var value))
		{
			return string.Equals(value.Content, content, StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	private static StatusToast? GetSteamInitializationToast()
	{
		if (SteamManager.IsInitialized)
		{
			return null;
		}
		int initializationAttempts = SteamManager.InitializationAttempts;
		if (initializationAttempts >= 3)
		{
			return new StatusToast("Can't connect to Steam. Make sure the Steam client is running and signed in, or try restarting it.", ToastTone.Error);
		}
		return (initializationAttempts > 0) ? new StatusToast("Failed to initialize Steam, retrying...", ToastTone.Warning) : new StatusToast("Initializing Steam...", ToastTone.Info);
	}

	private StatusToast? GetSteamConnectionToast()
	{
		if (!SteamManager.IsInitialized || SteamManager.IsConnected)
		{
			return null;
		}
		Toast value;
		return nameToastMap.TryGetValue("steamConnection", out value) ? new StatusToast(value.Content, value.Tone) : new StatusToast("Connecting to Steam...", ToastTone.Info);
	}

	private static StatusToast? GetBackendConnectionToast()
	{
		return GlobalStateManager.BackendConnectionPhase switch
		{
			BackendConnectionPhase.Connecting => new StatusToast("Connecting to Puck backend...", ToastTone.Info), 
			BackendConnectionPhase.Reconnecting => new StatusToast("Disconnected from Puck backend, reconnecting...", ToastTone.Warning), 
			_ => null, 
		};
	}

	private static StatusToast? GetPlayerAuthenticationToast()
	{
		if (GlobalStateManager.PlayerState.AuthenticationPhase != AuthenticationPhase.Authenticating)
		{
			return null;
		}
		return new StatusToast("Authenticating...", ToastTone.Info);
	}

	private static StatusToast? GetServerConnectionToast()
	{
		if (!GlobalStateManager.ConnectionState.IsConnecting)
		{
			return null;
		}
		return new StatusToast("Connecting to server...", ToastTone.Info);
	}

	private static StatusToast? GetServerDeploymentToast()
	{
		return GlobalStateManager.ServerDeploymentPhase switch
		{
			ServerDeploymentPhase.Starting => new StatusToast("Starting your server...", ToastTone.Info), 
			ServerDeploymentPhase.Ready => new StatusToast("Your server is ready", ToastTone.Success, new ToastAction("CONNECT", delegate
			{
				EventManager.Trigger<DeployedServerJoinRequested>();
			})), 
			_ => null, 
		};
	}

	private void ShowToast(string name, string content, ToastTone tone, float hideDelay = 3f, ToastAction? action = null)
	{
		HideToast(name);
		Toast toast = new Toast(this, toastAsset.Instantiate(), name, content.ToUpper(), tone, hideDelay, action);
		toasts.Add(toast.VisualElement);
		nameToastMap.Add(name, toast);
	}

	public void HideToast(string name)
	{
		if (nameToastMap.Remove(name, out var value))
		{
			value.Exit();
		}
	}

	public override void Awake()
	{
		base.Awake();
		Subscribe<SteamInitializationStarted>(OnSteamInitializationStarted);
		Subscribe<SteamInitializationFailed>(OnSteamInitializationFailed);
		Subscribe<SteamInitialized>(OnSteamInitialized);
		Subscribe<SteamConnectionFailed>(OnSteamConnectionFailed);
		Subscribe<SteamConnected>(OnSteamConnected);
		Subscribe<SteamDisconnected>(OnSteamDisconnected);
		Subscribe<SteamAuthenticationStarted>(OnSteamAuthenticationStarted);
		Subscribe<SteamAuthenticationStalled>(OnSteamAuthenticationStalled);
		Subscribe<WebApiAuthTicketReplacementScheduled>(OnWebApiAuthTicketReplacementScheduled);
		Subscribe<PlayerAuthenticationPhaseChanged>(OnPlayerAuthenticationPhaseChanged);
		Subscribe<TransportFailure>(OnTransportFailure);
		Subscribe<ServerStartFailed>(OnServerStartFailed);
		Subscribe<ConnectionStateChanged>(OnConnectionStateChanged);
		Subscribe<ConnectionRejected>(OnConnectionRejected);
		Subscribe<Disconnected>(OnDisconnected);
		Subscribe<PluginEnableFailed>(OnPluginEnableFailed);
		Subscribe<PluginDisableFailed>(OnPluginDisableFailed);
		Subscribe<ModEnableFailed>(OnModEnableFailed);
		Subscribe<ModDisableFailed>(OnModDisableFailed);
		Subscribe<BackendConnectionPhaseChanged>(OnBackendConnectionPhaseChanged);
		Subscribe<BackendDisconnected>(OnBackendDisconnected);
		Subscribe<TransactionStartFailed>(OnTransactionStartFailed);
		Subscribe<TransactionFinalizeFailed>(OnTransactionFinalizeFailed);
		Subscribe<TransactionFinalizeUnconfirmed>(OnTransactionFinalizeUnconfirmed);
		Subscribe<ServerDeployFailed>(OnServerDeployFailed);
		Subscribe<ServerDeploymentPhaseChanged>(OnServerDeploymentPhaseChanged);
		Subscribe<DeployedServerStartFailed>(OnDeployedServerStartFailed);
		Subscribe<ProbesRequestFailed>(OnProbesRequestFailed);
		Subscribe<IdentitySetFailed>(OnIdentitySetFailed);
		Subscribe<PatreonLinkStartFailed>(OnPatreonLinkStartFailed);
		Subscribe<PatreonUnlinkFailed>(OnPatreonUnlinkFailed);
		Subscribe<PartyJoinFailed>(OnPartyJoinFailed);
		Subscribe<MatchmakingStartFailed>(OnMatchmakingStartFailed);
	}

	private void OnSteamInitializationStarted(SteamInitializationStarted message)
	{
		MarkDirty();
	}

	private void OnSteamInitializationFailed(SteamInitializationFailed message)
	{
		MarkDirty();
	}

	private void OnSteamInitialized(SteamInitialized message)
	{
		MarkDirty();
	}

	private void OnSteamConnectionFailed(SteamConnectionFailed message)
	{
		ShowToast("steamConnection", "Failed to connect to Steam, retrying...", ToastTone.Warning, float.PositiveInfinity);
	}

	private void OnSteamConnected(SteamConnected message)
	{
		MarkDirty();
	}

	private void OnSteamDisconnected(SteamDisconnected message)
	{
		ShowToast("steamConnection", "Disconnected from Steam, reconnecting...", ToastTone.Warning, float.PositiveInfinity);
	}

	private void OnSteamAuthenticationStarted(SteamAuthenticationStarted message)
	{
		ShowToast("steamAuthentication", "Signing in to Steam...", ToastTone.Info, float.PositiveInfinity);
	}

	private void OnSteamAuthenticationStalled(SteamAuthenticationStalled message)
	{
		ShowToast("steamAuthentication", "Can't reach Steam. Try restarting the Steam client.", ToastTone.Error, float.PositiveInfinity);
	}

	private void OnWebApiAuthTicketReplacementScheduled(WebApiAuthTicketReplacementScheduled message)
	{
		ShowToast("playerAuthenticationRetry", "Failed to log in: " + message.RejectionReason + ". Retrying...", ToastTone.Warning, message.DelaySeconds);
	}

	private void OnPlayerAuthenticationPhaseChanged(PlayerAuthenticationPhaseChanged message)
	{
		if (message.NewAuthenticationPhase == AuthenticationPhase.Authenticating)
		{
			HideToast("steamAuthentication");
		}
		MarkDirty();
	}

	private void OnTransportFailure(TransportFailure message)
	{
		ShowToast("transportFailure", "Network transport failure", ToastTone.Error);
	}

	private void OnServerStartFailed(ServerStartFailed message)
	{
		ushort port = message.Port;
		ShowToast("serverStartFailed", $"Failed to start server on port {port}", ToastTone.Error, 6f);
	}

	private void OnConnectionStateChanged(ConnectionStateChanged message)
	{
		MarkDirty();
	}

	private void OnConnectionRejected(ConnectionRejected message)
	{
		ConnectionRejection connectionRejection = message.ConnectionRejection;
		if (connectionRejection.code != ConnectionRejectionCode.MissingPassword && connectionRejection.code != ConnectionRejectionCode.MissingMods && connectionRejection.code != ConnectionRejectionCode.Cancelled)
		{
			ShowToast("connectionRejected", "Connection rejected: " + ConnectionUtils.GetConnectionRejectionMessage(connectionRejection.code, connectionRejection.message), ToastTone.Error);
		}
	}

	private void OnDisconnected(Disconnected message)
	{
		Disconnection disconnection = message.Disconnection;
		if (disconnection.code != DisconnectionCode.Disconnected)
		{
			ShowToast("disconnected", "Disconnected: " + ConnectionUtils.GetDisconnectionMessage(disconnection.code, disconnection.message), ToastTone.Error);
		}
	}

	private void OnPluginEnableFailed(PluginEnableFailed message)
	{
		Plugin plugin = message.Plugin;
		ShowToast("pluginEnableFailed_" + plugin.Id, "Failed to enable plugin " + plugin.Id, ToastTone.Error);
	}

	private void OnPluginDisableFailed(PluginDisableFailed message)
	{
		Plugin plugin = message.Plugin;
		ShowToast("pluginDisableFailed_" + plugin.Id, "Failed to disable plugin " + plugin.Id, ToastTone.Error);
	}

	private void OnModEnableFailed(ModEnableFailed message)
	{
		Mod mod = message.Mod;
		string text = mod.SteamWorkshopItem.Details?.Title ?? mod.Id;
		ShowToast("modEnableFailed_" + mod.Id, "Failed to enable mod " + text, ToastTone.Error);
	}

	private void OnModDisableFailed(ModDisableFailed message)
	{
		Mod mod = message.Mod;
		string text = mod.SteamWorkshopItem.Details?.Title ?? mod.Id;
		ShowToast("modDisableFailed_" + mod.Id, "Failed to disable mod " + text, ToastTone.Error);
	}

	private void OnBackendConnectionPhaseChanged(BackendConnectionPhaseChanged message)
	{
		MarkDirty();
	}

	private void OnBackendDisconnected(BackendDisconnected message)
	{
		HideToast("steamAuthentication");
	}

	private void OnTransactionStartFailed(TransactionStartFailed message)
	{
		ShowToast("playerStartTransaction", "Failed to start transaction: " + message.Error, ToastTone.Error);
	}

	private void OnTransactionFinalizeFailed(TransactionFinalizeFailed message)
	{
		ShowToast("playerFinalizeTransaction", "Failed to complete transaction: " + message.Error, ToastTone.Error, 6f);
	}

	private void OnTransactionFinalizeUnconfirmed(TransactionFinalizeUnconfirmed message)
	{
		ShowToast("playerFinalizeTransaction", "Transaction not confirmed: " + message.Reason + ". If it went through, the item appears once you are back online.", ToastTone.Warning, 6f);
	}

	private void OnServerDeployFailed(ServerDeployFailed message)
	{
		ShowToast("playerDeployServer", "Failed to deploy server: " + message.Error, ToastTone.Error);
	}

	private void OnServerDeploymentPhaseChanged(ServerDeploymentPhaseChanged message)
	{
		MarkDirty();
	}

	private void OnDeployedServerStartFailed(DeployedServerStartFailed message)
	{
		ShowToast("playerDeployServer", "Your server failed to start", ToastTone.Error, 6f);
	}

	private void OnProbesRequestFailed(ProbesRequestFailed message)
	{
		ShowToast("playerGetProbes", "Failed to get server locations: " + message.Error, ToastTone.Error);
	}

	private void OnIdentitySetFailed(IdentitySetFailed message)
	{
		ShowToast("playerSetIdentity", "Failed to set identity: " + message.Error, ToastTone.Error);
	}

	private void OnPatreonLinkStartFailed(PatreonLinkStartFailed message)
	{
		ShowToast("patreonLinkStart", "Failed to link Patreon: " + message.Error, ToastTone.Error);
	}

	private void OnPatreonUnlinkFailed(PatreonUnlinkFailed message)
	{
		ShowToast("patreonUnlink", "Failed to unlink Patreon: " + message.Error, ToastTone.Error);
	}

	private void OnPartyJoinFailed(PartyJoinFailed message)
	{
		ShowToast("playerJoinParty", "Failed to join party: " + message.Error, ToastTone.Error);
	}

	private void OnMatchmakingStartFailed(MatchmakingStartFailed message)
	{
		ShowToast("playerStartMatchmaking", "Failed to start matchmaking: " + message.Error, ToastTone.Error);
	}

	private void ClearToasts()
	{
		foreach (Toast value in nameToastMap.Values)
		{
			value.Dispose();
		}
		nameToastMap.Clear();
		toasts.Clear();
	}
}
