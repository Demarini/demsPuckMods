using System;
using System.Linq;

// Token: 0x020001FB RID: 507
internal sealed class ReconnectionCoordinator
{
	// Token: 0x170002A9 RID: 681
	// (get) Token: 0x06000F32 RID: 3890 RVA: 0x00020ED2 File Offset: 0x0001F0D2
	private ReconnectionState State
	{
		get
		{
			return GlobalStateManager.ReconnectionState;
		}
	}

	// Token: 0x06000F33 RID: 3891 RVA: 0x00020EDC File Offset: 0x0001F0DC
	public ReconnectionCoordinator()
	{
		this.eventListener.Subscribe<ConnectionRejected>(new Action<ConnectionRejected>(this.OnConnectionRejected));
		this.eventListener.Subscribe<ReconnectWithPasswordRequested>(new Action<ReconnectWithPasswordRequested>(this.OnReconnectWithPasswordRequested));
		this.eventListener.Subscribe<MissingModsInstallRequested>(new Action<MissingModsInstallRequested>(this.OnMissingModsInstallRequested));
		this.eventListener.Subscribe<ReconnectionCancelRequested>(new Action<ReconnectionCancelRequested>(this.OnReconnectionCancelRequested));
		this.eventListener.Subscribe<ModStateChanged>(new Action<ModStateChanged>(this.OnModStateChanged));
		this.eventListener.Subscribe<ModEnableFailed>(new Action<ModEnableFailed>(this.OnModEnableFailed));
		this.eventListener.Subscribe<ClientStarted>(new Action<ClientStarted>(this.OnClientStarted));
	}

	// Token: 0x06000F34 RID: 3892 RVA: 0x00020F9B File Offset: 0x0001F19B
	public void Dispose()
	{
		this.eventListener.Dispose();
	}

	// Token: 0x06000F35 RID: 3893 RVA: 0x00020FA8 File Offset: 0x0001F1A8
	private void OnConnectionRejected(ConnectionRejected message)
	{
		ConnectionRejection connectionRejection = message.ConnectionRejection;
		ConnectionRejectionCode code = connectionRejection.code;
		ReconnectionState reconnectionState;
		if (code - ConnectionRejectionCode.MissingPassword <= 1)
		{
			reconnectionState = new ReconnectionState
			{
				Phase = ReconnectionPhase.AwaitingPassword
			};
			GlobalStateManager.ReconnectionState = reconnectionState;
			EventManager.Trigger<ReconnectionPasswordRequired>();
			return;
		}
		if (code != ConnectionRejectionCode.MissingMods)
		{
			return;
		}
		string[] clientRequiredModIds = connectionRejection.data.clientRequiredModIds;
		reconnectionState = new ReconnectionState
		{
			Phase = ReconnectionPhase.AwaitingMods,
			ClientRequiredModIds = clientRequiredModIds.ToArray<string>()
		};
		GlobalStateManager.ReconnectionState = reconnectionState;
		EventManager.Trigger<ReconnectionModsRequired>(new ReconnectionModsRequired(clientRequiredModIds));
	}

	// Token: 0x06000F36 RID: 3894 RVA: 0x00021024 File Offset: 0x0001F224
	private void OnReconnectWithPasswordRequested(ReconnectWithPasswordRequested message)
	{
		if (this.State.Phase != ReconnectionPhase.AwaitingPassword)
		{
			return;
		}
		this.EndFlow();
		if (!string.IsNullOrEmpty(message.Password))
		{
			EventManager.Trigger<ReconnectRequested>(new ReconnectRequested(message.Password));
		}
	}

	// Token: 0x06000F37 RID: 3895 RVA: 0x00021068 File Offset: 0x0001F268
	private void OnMissingModsInstallRequested(MissingModsInstallRequested message)
	{
		if (this.State.Phase != ReconnectionPhase.AwaitingMods)
		{
			return;
		}
		string[] second = (from mod in ModManager.GetEnabledMods()
		select mod.Id).ToArray<string>();
		string[] second2 = (from mod in ModManager.GetReadyMods()
		select mod.Id).ToArray<string>();
		string[] array = this.State.ClientRequiredModIds.Except(second2).ToArray<string>();
		string[] pendingEnablingModIds = this.State.ClientRequiredModIds.Except(array).Except(second).ToArray<string>();
		EventManager.Trigger<WorkshopItemsSubscribeRequested>(new WorkshopItemsSubscribeRequested(array));
		this.SetPendingModIds(array, pendingEnablingModIds);
	}

	// Token: 0x06000F38 RID: 3896 RVA: 0x00021138 File Offset: 0x0001F338
	private void OnReconnectionCancelRequested(ReconnectionCancelRequested message)
	{
		if (this.State.Phase != ReconnectionPhase.None)
		{
			this.EndFlow();
		}
	}

	// Token: 0x06000F39 RID: 3897 RVA: 0x0002115C File Offset: 0x0001F35C
	private void OnModStateChanged(ModStateChanged message)
	{
		if (this.State.Phase != ReconnectionPhase.AwaitingMods)
		{
			return;
		}
		Mod mod = message.Mod;
		BasePluginState oldState = message.OldState;
		BasePluginState newState = message.NewState;
		bool flag = !oldState.IsReady && newState.IsReady;
		bool flag2 = !oldState.IsEnabled && newState.IsEnabled;
		if (flag && this.State.PendingReadinessModIds.Contains(mod.Id))
		{
			this.SetPendingModIds((from id in this.State.PendingReadinessModIds
			where id != mod.Id
			select id).ToArray<string>(), this.State.PendingEnablingModIds.Append(mod.Id).ToArray<string>());
			return;
		}
		if (flag2 && this.State.PendingEnablingModIds.Contains(mod.Id))
		{
			this.SetPendingModIds(this.State.PendingReadinessModIds.ToArray<string>(), (from id in this.State.PendingEnablingModIds
			where id != mod.Id
			select id).ToArray<string>());
		}
	}

	// Token: 0x06000F3A RID: 3898 RVA: 0x00021298 File Offset: 0x0001F498
	private void OnModEnableFailed(ModEnableFailed message)
	{
		if (this.State.Phase == ReconnectionPhase.AwaitingMods)
		{
			this.EndFlow();
		}
	}

	// Token: 0x06000F3B RID: 3899 RVA: 0x000212BC File Offset: 0x0001F4BC
	private void OnClientStarted(ClientStarted message)
	{
		if (this.State.Phase != ReconnectionPhase.None)
		{
			this.EndFlow();
		}
	}

	// Token: 0x06000F3C RID: 3900 RVA: 0x000212E0 File Offset: 0x0001F4E0
	private void SetPendingModIds(string[] pendingReadinessModIds, string[] pendingEnablingModIds)
	{
		ReconnectionState state = this.State;
		ReconnectionState reconnectionState = state;
		reconnectionState.PendingReadinessModIds = pendingReadinessModIds;
		reconnectionState.PendingEnablingModIds = pendingEnablingModIds;
		GlobalStateManager.ReconnectionState = reconnectionState;
		if (this.State.PendingModIds.Length == 0)
		{
			this.EndFlow();
			EventManager.Trigger<ReconnectRequested>(default(ReconnectRequested));
			return;
		}
		bool flag = !state.PendingEnablingModIds.SequenceEqual(pendingEnablingModIds);
		bool flag2 = !state.PendingReadinessModIds.SequenceEqual(pendingReadinessModIds);
		if (!flag && !flag2)
		{
			return;
		}
		EventManager.Trigger<ReconnectionModsInstalling>(new ReconnectionModsInstalling(this.State.PendingModIds.Length));
		if (flag && pendingReadinessModIds.Length == 0)
		{
			EventManager.Trigger<ReconnectionModEnableRequested>(new ReconnectionModEnableRequested(pendingEnablingModIds.First<string>()));
		}
	}

	// Token: 0x06000F3D RID: 3901 RVA: 0x00021390 File Offset: 0x0001F590
	private void EndFlow()
	{
		bool flag = this.State.Phase == ReconnectionPhase.AwaitingMods && this.State.PendingModIds.Length != 0;
		GlobalStateManager.ReconnectionState = new ReconnectionState();
		if (flag)
		{
			EventManager.Trigger<ModStatusesRestoreRequested>();
		}
		EventManager.Trigger<ReconnectionEnded>();
	}

	// Token: 0x0400054B RID: 1355
	private readonly EventListener eventListener = new EventListener();
}
