using System;
using DG.Tweening;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

// Token: 0x02000417 RID: 1047
public class DeploymentManager : MonoBehaviour
{
	// Token: 0x17000597 RID: 1431
	// (get) Token: 0x06002408 RID: 9224 RVA: 0x00063D90 File Offset: 0x00061F90
	// (set) Token: 0x06002409 RID: 9225 RVA: 0x00063D98 File Offset: 0x00061F98
	public DeploymentProvider Provider { get; private set; }

	// Token: 0x17000598 RID: 1432
	// (get) Token: 0x0600240A RID: 9226 RVA: 0x00063DA1 File Offset: 0x00061FA1
	// (set) Token: 0x0600240B RID: 9227 RVA: 0x00063DA9 File Offset: 0x00061FA9
	public ushort DeploymentPort { get; private set; }

	// Token: 0x17000599 RID: 1433
	// (get) Token: 0x0600240C RID: 9228 RVA: 0x00063DB2 File Offset: 0x00061FB2
	// (set) Token: 0x0600240D RID: 9229 RVA: 0x00063DBA File Offset: 0x00061FBA
	public string DeploymentId { get; private set; }

	// Token: 0x1700059A RID: 1434
	// (get) Token: 0x0600240E RID: 9230 RVA: 0x00063DC3 File Offset: 0x00061FC3
	// (set) Token: 0x0600240F RID: 9231 RVA: 0x00063DCB File Offset: 0x00061FCB
	public bool StopWhenEmpty { get; private set; }

	// Token: 0x1700059B RID: 1435
	// (get) Token: 0x06002410 RID: 9232 RVA: 0x00063DD4 File Offset: 0x00061FD4
	public bool IsDeployment
	{
		get
		{
			return this.Provider > DeploymentProvider.None;
		}
	}

	// Token: 0x1700059C RID: 1436
	// (get) Token: 0x06002411 RID: 9233 RVA: 0x00063DDF File Offset: 0x00061FDF
	public bool BindsDeploymentPort
	{
		get
		{
			return this.Provider == DeploymentProvider.PuckOrchestrator;
		}
	}

	// Token: 0x06002412 RID: 9234 RVA: 0x00063DEC File Offset: 0x00061FEC
	private void Awake()
	{
		this.eventListener.Subscribe<ServerAuthenticationPhaseChanged>(new Action<ServerAuthenticationPhaseChanged>(this.OnServerAuthenticationPhaseChanged));
		this.eventListener.Subscribe<PlayerSpawned>(new Action<PlayerSpawned>(this.OnPlayerSpawned));
		this.eventListener.Subscribe<PlayerDespawned>(new Action<PlayerDespawned>(this.OnPlayerDespawned));
		string environmentVariable = Environment.GetEnvironmentVariable("ARBITRIUM_PORT_PUCK_EXTERNAL");
		string environmentVariable2 = Environment.GetEnvironmentVariable("PUCK_DEPLOYMENT_PORT");
		string environmentVariable3 = Environment.GetEnvironmentVariable("PUCK_DEPLOYMENT_STOP_WHEN_EMPTY");
		this.StopWhenEmpty = string.Equals(environmentVariable3, "true", StringComparison.OrdinalIgnoreCase);
		string text = Environment.GetEnvironmentVariable("PUCK_DEPLOYMENT_ID") ?? CommandLineUtils.GetCommandLineArgument("--deploymentId", null);
		this.DeploymentId = (string.IsNullOrEmpty(text) ? null : text);
		if (!string.IsNullOrEmpty(environmentVariable))
		{
			this.Provider = DeploymentProvider.Edgegap;
			this.DeploymentPort = ushort.Parse(environmentVariable);
			DeploymentManager.Logger.Info(string.Format("Running in Edgegap (Provider: {0}, DeploymentPort: {1}, StopWhenEmpty: {2})", this.Provider, this.DeploymentPort, this.StopWhenEmpty));
			return;
		}
		if (!string.IsNullOrEmpty(environmentVariable2))
		{
			this.Provider = DeploymentProvider.PuckOrchestrator;
			this.DeploymentPort = ushort.Parse(environmentVariable2);
			DeploymentManager.Logger.Info(string.Format("Running in Puck Orchestrator (Provider: {0}, DeploymentPort: {1}, StopWhenEmpty: {2})", this.Provider, this.DeploymentPort, this.StopWhenEmpty));
		}
	}

	// Token: 0x06002413 RID: 9235 RVA: 0x00063F40 File Offset: 0x00062140
	private void StartEmptyTimeout()
	{
		if (!this.StopWhenEmpty)
		{
			return;
		}
		DeploymentManager.Logger.Info("Starting empty timeout");
		Tween tween = this.emptyTween;
		if (tween != null)
		{
			tween.Kill(false);
		}
		this.emptyTween = DOVirtual.DelayedCall(60f, delegate
		{
			this.StopDeployment();
		}, true);
	}

	// Token: 0x06002414 RID: 9236 RVA: 0x00063F94 File Offset: 0x00062194
	private void StopEmptyTimeout()
	{
		if (!this.StopWhenEmpty)
		{
			return;
		}
		DeploymentManager.Logger.Info("Stopping empty timeout");
		Tween tween = this.emptyTween;
		if (tween == null)
		{
			return;
		}
		tween.Kill(false);
	}

	// Token: 0x06002415 RID: 9237 RVA: 0x00063FC0 File Offset: 0x000621C0
	private void StartAuthenticationTimeout()
	{
		if (!this.IsDeployment)
		{
			return;
		}
		DeploymentManager.Logger.Info("Starting authentication timeout");
		Tween tween = this.authenticationTween;
		if (tween != null)
		{
			tween.Kill(false);
		}
		this.authenticationTween = DOVirtual.DelayedCall(60f, delegate
		{
			this.StopDeployment();
		}, true);
	}

	// Token: 0x06002416 RID: 9238 RVA: 0x00064014 File Offset: 0x00062214
	private void StopAuthenticationTimeout()
	{
		if (!this.IsDeployment)
		{
			return;
		}
		DeploymentManager.Logger.Info("Stopping authentication timeout");
		Tween tween = this.authenticationTween;
		if (tween == null)
		{
			return;
		}
		tween.Kill(false);
	}

	// Token: 0x06002417 RID: 9239 RVA: 0x0006403F File Offset: 0x0006223F
	private void StopDeployment()
	{
		if (!this.IsDeployment)
		{
			return;
		}
		DeploymentManager.Logger.Info(string.Format("Stopping deployment (Provider: {0})", this.Provider));
		EventManager.Trigger<ServerTerminationRequested>();
	}

	// Token: 0x06002418 RID: 9240 RVA: 0x0006406E File Offset: 0x0006226E
	private void Start()
	{
		this.StartEmptyTimeout();
		this.StartAuthenticationTimeout();
	}

	// Token: 0x06002419 RID: 9241 RVA: 0x0006407C File Offset: 0x0006227C
	private void OnDestroy()
	{
		this.StopEmptyTimeout();
		this.StopAuthenticationTimeout();
		this.eventListener.Dispose();
	}

	// Token: 0x0600241A RID: 9242 RVA: 0x00064095 File Offset: 0x00062295
	private void OnServerAuthenticationPhaseChanged(ServerAuthenticationPhaseChanged message)
	{
		if (message.NewAuthenticationPhase == AuthenticationPhase.Authenticated)
		{
			this.StopAuthenticationTimeout();
			return;
		}
		if (message.OldAuthenticationPhase == AuthenticationPhase.Authenticated)
		{
			this.StopDeployment();
		}
	}

	// Token: 0x0600241B RID: 9243 RVA: 0x000640B8 File Offset: 0x000622B8
	private void OnPlayerSpawned(PlayerSpawned message)
	{
		this.StopEmptyTimeout();
	}

	// Token: 0x0600241C RID: 9244 RVA: 0x000640C0 File Offset: 0x000622C0
	private void OnPlayerDespawned(PlayerDespawned message)
	{
		if (PlayerRegistry.GetPlayers(false).Count == 0)
		{
			this.StartEmptyTimeout();
		}
	}

	// Token: 0x04000F01 RID: 3841
	private readonly EventListener eventListener = new EventListener();

	// Token: 0x04000F02 RID: 3842
	[NoAutoStaticsCleanup]
	private static readonly global::Logger Logger = new global::Logger("DeploymentManager");

	// Token: 0x04000F07 RID: 3847
	private Tween emptyTween;

	// Token: 0x04000F08 RID: 3848
	private Tween authenticationTween;
}
