using System;
using DG.Tweening;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public class DeploymentManager : MonoBehaviour
{
	private readonly EventListener eventListener = new EventListener();

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("DeploymentManager");

	private Tween emptyTween;

	private Tween authenticationTween;

	public DeploymentProvider Provider { get; private set; }

	public ushort DeploymentPort { get; private set; }

	public string DeploymentId { get; private set; }

	public bool StopWhenEmpty { get; private set; }

	public bool IsDeployment => Provider != DeploymentProvider.None;

	public bool BindsDeploymentPort => Provider == DeploymentProvider.PuckOrchestrator;

	private void Awake()
	{
		eventListener.Subscribe<ServerAuthenticationPhaseChanged>(OnServerAuthenticationPhaseChanged);
		eventListener.Subscribe<PlayerSpawned>(OnPlayerSpawned);
		eventListener.Subscribe<PlayerDespawned>(OnPlayerDespawned);
		string environmentVariable = Environment.GetEnvironmentVariable("ARBITRIUM_PORT_PUCK_EXTERNAL");
		string environmentVariable2 = Environment.GetEnvironmentVariable("PUCK_DEPLOYMENT_PORT");
		string environmentVariable3 = Environment.GetEnvironmentVariable("PUCK_DEPLOYMENT_STOP_WHEN_EMPTY");
		StopWhenEmpty = string.Equals(environmentVariable3, "true", StringComparison.OrdinalIgnoreCase);
		string text = Environment.GetEnvironmentVariable("PUCK_DEPLOYMENT_ID") ?? CommandLineUtils.GetCommandLineArgument("--deploymentId");
		DeploymentId = (string.IsNullOrEmpty(text) ? null : text);
		if (!string.IsNullOrEmpty(environmentVariable))
		{
			Provider = DeploymentProvider.Edgegap;
			DeploymentPort = ushort.Parse(environmentVariable);
			Logger.Info($"Running in Edgegap (Provider: {Provider}, DeploymentPort: {DeploymentPort}, StopWhenEmpty: {StopWhenEmpty})");
		}
		else if (!string.IsNullOrEmpty(environmentVariable2))
		{
			Provider = DeploymentProvider.PuckOrchestrator;
			DeploymentPort = ushort.Parse(environmentVariable2);
			Logger.Info($"Running in Puck Orchestrator (Provider: {Provider}, DeploymentPort: {DeploymentPort}, StopWhenEmpty: {StopWhenEmpty})");
		}
	}

	private void StartEmptyTimeout()
	{
		if (StopWhenEmpty)
		{
			Logger.Info("Starting empty timeout");
			emptyTween?.Kill();
			emptyTween = TimeManager.Delay(ServerHostingTimings.Current.DeploymentEmptyTimeoutSeconds, delegate
			{
				StopDeployment();
			}, Clock.App);
		}
	}

	private void StopEmptyTimeout()
	{
		if (StopWhenEmpty)
		{
			Logger.Info("Stopping empty timeout");
			emptyTween?.Kill();
		}
	}

	private void StartAuthenticationTimeout()
	{
		if (IsDeployment)
		{
			Logger.Info("Starting authentication timeout");
			authenticationTween?.Kill();
			authenticationTween = TimeManager.Delay(ServerHostingTimings.Current.DeploymentAuthenticationTimeoutSeconds, delegate
			{
				StopDeployment();
			}, Clock.Real);
		}
	}

	private void StopAuthenticationTimeout()
	{
		if (IsDeployment)
		{
			Logger.Info("Stopping authentication timeout");
			authenticationTween?.Kill();
		}
	}

	private void StopDeployment()
	{
		if (IsDeployment)
		{
			Logger.Info($"Stopping deployment (Provider: {Provider})");
			EventManager.Trigger<ServerTerminationRequested>();
		}
	}

	private void Start()
	{
		StartEmptyTimeout();
		StartAuthenticationTimeout();
	}

	private void OnDestroy()
	{
		StopEmptyTimeout();
		StopAuthenticationTimeout();
		eventListener.Dispose();
	}

	private void OnServerAuthenticationPhaseChanged(ServerAuthenticationPhaseChanged message)
	{
		if (message.NewAuthenticationPhase == AuthenticationPhase.Authenticated)
		{
			StopAuthenticationTimeout();
		}
		else if (message.OldAuthenticationPhase == AuthenticationPhase.Authenticated)
		{
			StopDeployment();
		}
	}

	private void OnPlayerSpawned(PlayerSpawned message)
	{
		StopEmptyTimeout();
	}

	private void OnPlayerDespawned(PlayerDespawned message)
	{
		if (PlayerRegistry.GetPlayers().Count == 0)
		{
			StartEmptyTimeout();
		}
	}
}
