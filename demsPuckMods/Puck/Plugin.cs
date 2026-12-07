using System;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;

public class Plugin : BasePlugin<BasePluginState>
{
	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("Plugin");

	public override string Id { get; }

	public Plugin(string id, string path)
		: base(new BasePluginState
		{
			Path = path,
			IsEnabled = false
		})
	{
		Id = id;
	}

	public override void Initialize()
	{
		base.Initialize();
		SetState(new Dictionary<string, object> { { "isReady", true } });
	}

	public override void OnEnableBlocked()
	{
		base.OnEnableBlocked();
		EventManager.Trigger(new PluginEnableBlocked(this));
	}

	public override void OnEnableFailed(Exception exception)
	{
		base.OnEnableFailed(exception);
		Logger.Error("Failed to enable plugin " + Id + ": " + BasePlugin<BasePluginState>.DescribeFailure(exception));
		EventManager.Trigger(new PluginEnableFailed(this));
	}

	public override void OnDisableFailed(Exception exception)
	{
		base.OnDisableFailed(exception);
		Logger.Error("Failed to disable plugin " + Id + ": " + BasePlugin<BasePluginState>.DescribeFailure(exception));
		EventManager.Trigger(new PluginDisableFailed(this));
	}

	protected override void OnStateChanged(BasePluginState oldState, BasePluginState newState)
	{
		base.OnStateChanged(oldState, newState);
		EventManager.Trigger(new PluginStateChanged(this, oldState, newState));
	}
}
