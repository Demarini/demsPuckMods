using System;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;

// Token: 0x020002F5 RID: 757
public class Plugin : BasePlugin<BasePluginState>
{
	// Token: 0x170003F0 RID: 1008
	// (get) Token: 0x060018F4 RID: 6388 RVA: 0x0003CBD9 File Offset: 0x0003ADD9
	public override string Id { get; }

	// Token: 0x060018F5 RID: 6389 RVA: 0x0003CBE1 File Offset: 0x0003ADE1
	public Plugin(string id, string path) : base(new BasePluginState
	{
		Path = path,
		IsEnabled = false
	})
	{
		this.Id = id;
	}

	// Token: 0x060018F6 RID: 6390 RVA: 0x0003CC03 File Offset: 0x0003AE03
	public override void Initialize()
	{
		base.Initialize();
		this.SetState(new Dictionary<string, object>
		{
			{
				"isReady",
				true
			}
		});
	}

	// Token: 0x060018F7 RID: 6391 RVA: 0x0003CC27 File Offset: 0x0003AE27
	public override void OnEnableBlocked()
	{
		base.OnEnableBlocked();
		EventManager.Trigger<PluginEnableBlocked>(new PluginEnableBlocked(this));
	}

	// Token: 0x060018F8 RID: 6392 RVA: 0x0003CC3A File Offset: 0x0003AE3A
	public override void OnEnableFailed(Exception exception)
	{
		base.OnEnableFailed(exception);
		Plugin.Logger.Error("Failed to enable plugin " + this.Id + ": " + BasePlugin<BasePluginState>.DescribeFailure(exception));
		EventManager.Trigger<PluginEnableFailed>(new PluginEnableFailed(this));
	}

	// Token: 0x060018F9 RID: 6393 RVA: 0x0003CC73 File Offset: 0x0003AE73
	public override void OnDisableFailed(Exception exception)
	{
		base.OnDisableFailed(exception);
		Plugin.Logger.Error("Failed to disable plugin " + this.Id + ": " + BasePlugin<BasePluginState>.DescribeFailure(exception));
		EventManager.Trigger<PluginDisableFailed>(new PluginDisableFailed(this));
	}

	// Token: 0x060018FA RID: 6394 RVA: 0x0003CCAC File Offset: 0x0003AEAC
	protected override void OnStateChanged(BasePluginState oldState, BasePluginState newState)
	{
		base.OnStateChanged(oldState, newState);
		EventManager.Trigger<PluginStateChanged>(new PluginStateChanged(this, oldState, newState));
	}

	// Token: 0x04000918 RID: 2328
	[NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("Plugin");
}
