using System.Linq;

internal sealed class ReconnectionCoordinator
{
	private readonly EventListener eventListener = new EventListener();

	private ReconnectionState State => GlobalStateManager.ReconnectionState;

	public ReconnectionCoordinator()
	{
		eventListener.Subscribe<ConnectionRejected>(OnConnectionRejected);
		eventListener.Subscribe<ReconnectWithPasswordRequested>(OnReconnectWithPasswordRequested);
		eventListener.Subscribe<MissingModsInstallRequested>(OnMissingModsInstallRequested);
		eventListener.Subscribe<ReconnectionCancelRequested>(OnReconnectionCancelRequested);
		eventListener.Subscribe<ModStateChanged>(OnModStateChanged);
		eventListener.Subscribe<ModEnableFailed>(OnModEnableFailed);
		eventListener.Subscribe<ClientStarted>(OnClientStarted);
	}

	public void Dispose()
	{
		eventListener.Dispose();
	}

	private void OnConnectionRejected(ConnectionRejected message)
	{
		ConnectionRejection connectionRejection = message.ConnectionRejection;
		switch (connectionRejection.code)
		{
		case ConnectionRejectionCode.MissingPassword:
		case ConnectionRejectionCode.InvalidPassword:
			GlobalStateManager.ReconnectionState = new ReconnectionState
			{
				Phase = ReconnectionPhase.AwaitingPassword
			};
			EventManager.Trigger<ReconnectionPasswordRequired>();
			break;
		case ConnectionRejectionCode.MissingMods:
		{
			string[] clientRequiredModIds = connectionRejection.data.clientRequiredModIds;
			GlobalStateManager.ReconnectionState = new ReconnectionState
			{
				Phase = ReconnectionPhase.AwaitingMods,
				ClientRequiredModIds = clientRequiredModIds.ToArray()
			};
			EventManager.Trigger(new ReconnectionModsRequired(clientRequiredModIds));
			break;
		}
		}
	}

	private void OnReconnectWithPasswordRequested(ReconnectWithPasswordRequested message)
	{
		if (State.Phase == ReconnectionPhase.AwaitingPassword)
		{
			EndFlow();
			if (!string.IsNullOrEmpty(message.Password))
			{
				EventManager.Trigger(new ReconnectRequested(message.Password));
			}
		}
	}

	private void OnMissingModsInstallRequested(MissingModsInstallRequested message)
	{
		if (State.Phase == ReconnectionPhase.AwaitingMods)
		{
			string[] second = (from mod in ModManager.GetEnabledMods()
				select mod.Id).ToArray();
			string[] second2 = (from mod in ModManager.GetReadyMods()
				select mod.Id).ToArray();
			string[] array = State.ClientRequiredModIds.Except(second2).ToArray();
			string[] pendingEnablingModIds = State.ClientRequiredModIds.Except(array).Except(second).ToArray();
			EventManager.Trigger(new WorkshopItemsSubscribeRequested(array));
			SetPendingModIds(array, pendingEnablingModIds);
		}
	}

	private void OnReconnectionCancelRequested(ReconnectionCancelRequested message)
	{
		if (State.Phase != ReconnectionPhase.None)
		{
			EndFlow();
		}
	}

	private void OnModStateChanged(ModStateChanged message)
	{
		if (State.Phase != ReconnectionPhase.AwaitingMods)
		{
			return;
		}
		Mod mod = message.Mod;
		BasePluginState oldState = message.OldState;
		BasePluginState newState = message.NewState;
		bool flag = !oldState.IsReady && newState.IsReady;
		bool flag2 = !oldState.IsEnabled && newState.IsEnabled;
		if (flag && State.PendingReadinessModIds.Contains(mod.Id))
		{
			SetPendingModIds(State.PendingReadinessModIds.Where((string id) => id != mod.Id).ToArray(), State.PendingEnablingModIds.Append(mod.Id).ToArray());
		}
		else if (flag2 && State.PendingEnablingModIds.Contains(mod.Id))
		{
			SetPendingModIds(State.PendingReadinessModIds.ToArray(), State.PendingEnablingModIds.Where((string id) => id != mod.Id).ToArray());
		}
	}

	private void OnModEnableFailed(ModEnableFailed message)
	{
		if (State.Phase == ReconnectionPhase.AwaitingMods)
		{
			EndFlow();
		}
	}

	private void OnClientStarted(ClientStarted message)
	{
		if (State.Phase != ReconnectionPhase.None)
		{
			EndFlow();
		}
	}

	private void SetPendingModIds(string[] pendingReadinessModIds, string[] pendingEnablingModIds)
	{
		ReconnectionState state = State;
		GlobalStateManager.ReconnectionState = state with
		{
			PendingReadinessModIds = pendingReadinessModIds,
			PendingEnablingModIds = pendingEnablingModIds
		};
		if (State.PendingModIds.Length == 0)
		{
			EndFlow();
			EventManager.Trigger(default(ReconnectRequested));
			return;
		}
		bool flag = !state.PendingEnablingModIds.SequenceEqual(pendingEnablingModIds);
		bool flag2 = !state.PendingReadinessModIds.SequenceEqual(pendingReadinessModIds);
		if (flag || flag2)
		{
			EventManager.Trigger(new ReconnectionModsInstalling(State.PendingModIds.Length));
			if (flag && pendingReadinessModIds.Length == 0)
			{
				EventManager.Trigger(new ReconnectionModEnableRequested(pendingEnablingModIds.First()));
			}
		}
	}

	private void EndFlow()
	{
		bool num = State.Phase == ReconnectionPhase.AwaitingMods && State.PendingModIds.Length != 0;
		GlobalStateManager.ReconnectionState = new ReconnectionState();
		if (num)
		{
			EventManager.Trigger<ModStatusesRestoreRequested>();
		}
		EventManager.Trigger<ReconnectionEnded>();
	}
}
