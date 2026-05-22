using System;
using System.Collections.Generic;

// Token: 0x020001A0 RID: 416
public class UIModsController : UIViewController<UIMods>
{
	// Token: 0x06000C3C RID: 3132 RVA: 0x0003A05C File Offset: 0x0003825C
	public override void Awake()
	{
		base.Awake();
		this.uiMods = base.GetComponent<UIMods>();
		EventManager.AddEventListener("Event_OnPluginAdded", new Action<Dictionary<string, object>>(this.Event_OnPluginAdded));
		EventManager.AddEventListener("Event_OnPluginStateChanged", new Action<Dictionary<string, object>>(this.Event_OnPluginStateChanged));
		EventManager.AddEventListener("Event_OnPluginEnableFailed", new Action<Dictionary<string, object>>(this.Event_OnPluginEnableFailed));
		EventManager.AddEventListener("Event_OnPluginDisableFailed", new Action<Dictionary<string, object>>(this.Event_OnPluginDisableFailed));
		EventManager.AddEventListener("Event_OnPluginRemoved", new Action<Dictionary<string, object>>(this.Event_OnPluginRemoved));
		EventManager.AddEventListener("Event_OnModAdded", new Action<Dictionary<string, object>>(this.Event_OnModAdded));
		EventManager.AddEventListener("Event_OnModStateChanged", new Action<Dictionary<string, object>>(this.Event_OnModStateChanged));
		EventManager.AddEventListener("Event_OnModSteamWorkshopItemStateChanged", new Action<Dictionary<string, object>>(this.Event_OnModSteamWorkshopItemStateChanged));
		EventManager.AddEventListener("Event_OnModSteamWorkshopItemDetailsStateChanged", new Action<Dictionary<string, object>>(this.Event_OnModSteamWorkshopItemDetailsStateChanged));
		EventManager.AddEventListener("Event_OnModEnableFailed", new Action<Dictionary<string, object>>(this.Event_OnModEnableFailed));
		EventManager.AddEventListener("Event_OnModDisableFailed", new Action<Dictionary<string, object>>(this.Event_OnModDisableFailed));
		EventManager.AddEventListener("Event_OnModRemoved", new Action<Dictionary<string, object>>(this.Event_OnModRemoved));
	}

	// Token: 0x06000C3D RID: 3133 RVA: 0x0003A183 File Offset: 0x00038383
	private void Start()
	{
		ModManager.Plugins.ForEach(delegate(Plugin plugin)
		{
			this.uiMods.AddPlugin(plugin);
		});
		ModManager.Mods.ForEach(delegate(Mod mod)
		{
			this.uiMods.AddMod(mod);
		});
	}

	// Token: 0x06000C3E RID: 3134 RVA: 0x0003A1B4 File Offset: 0x000383B4
	public override void OnDestroy()
	{
		EventManager.RemoveEventListener("Event_OnPluginAdded", new Action<Dictionary<string, object>>(this.Event_OnPluginAdded));
		EventManager.RemoveEventListener("Event_OnPluginStateChanged", new Action<Dictionary<string, object>>(this.Event_OnPluginStateChanged));
		EventManager.RemoveEventListener("Event_OnPluginEnableFailed", new Action<Dictionary<string, object>>(this.Event_OnPluginEnableFailed));
		EventManager.RemoveEventListener("Event_OnPluginDisableFailed", new Action<Dictionary<string, object>>(this.Event_OnPluginDisableFailed));
		EventManager.RemoveEventListener("Event_OnPluginRemoved", new Action<Dictionary<string, object>>(this.Event_OnPluginRemoved));
		EventManager.RemoveEventListener("Event_OnModAdded", new Action<Dictionary<string, object>>(this.Event_OnModAdded));
		EventManager.RemoveEventListener("Event_OnModStateChanged", new Action<Dictionary<string, object>>(this.Event_OnModStateChanged));
		EventManager.RemoveEventListener("Event_OnModSteamWorkshopItemStateChanged", new Action<Dictionary<string, object>>(this.Event_OnModSteamWorkshopItemStateChanged));
		EventManager.RemoveEventListener("Event_OnModSteamWorkshopItemDetailsStateChanged", new Action<Dictionary<string, object>>(this.Event_OnModSteamWorkshopItemDetailsStateChanged));
		EventManager.RemoveEventListener("Event_OnModEnableFailed", new Action<Dictionary<string, object>>(this.Event_OnModEnableFailed));
		EventManager.RemoveEventListener("Event_OnModDisableFailed", new Action<Dictionary<string, object>>(this.Event_OnModDisableFailed));
		EventManager.RemoveEventListener("Event_OnModRemoved", new Action<Dictionary<string, object>>(this.Event_OnModRemoved));
		base.OnDestroy();
	}

	// Token: 0x06000C3F RID: 3135 RVA: 0x0003A2D0 File Offset: 0x000384D0
	private void Event_OnPluginAdded(Dictionary<string, object> message)
	{
		Plugin plugin = (Plugin)message["plugin"];
		this.uiMods.AddPlugin(plugin);
	}

	// Token: 0x06000C40 RID: 3136 RVA: 0x0003A2FC File Offset: 0x000384FC
	private void Event_OnPluginStateChanged(Dictionary<string, object> message)
	{
		Plugin plugin = (Plugin)message["plugin"];
		this.uiMods.UpdatePlugin(plugin);
	}

	// Token: 0x06000C41 RID: 3137 RVA: 0x0003A328 File Offset: 0x00038528
	private void Event_OnPluginEnableFailed(Dictionary<string, object> message)
	{
		Plugin plugin = (Plugin)message["plugin"];
		this.uiMods.UpdatePlugin(plugin);
	}

	// Token: 0x06000C42 RID: 3138 RVA: 0x0003A354 File Offset: 0x00038554
	private void Event_OnPluginDisableFailed(Dictionary<string, object> message)
	{
		Plugin plugin = (Plugin)message["plugin"];
		this.uiMods.UpdatePlugin(plugin);
	}

	// Token: 0x06000C43 RID: 3139 RVA: 0x0003A380 File Offset: 0x00038580
	private void Event_OnPluginRemoved(Dictionary<string, object> message)
	{
		Plugin plugin = (Plugin)message["plugin"];
		this.uiMods.RemovePlugin(plugin);
	}

	// Token: 0x06000C44 RID: 3140 RVA: 0x0003A3AC File Offset: 0x000385AC
	private void Event_OnModAdded(Dictionary<string, object> message)
	{
		Mod mod = (Mod)message["mod"];
		this.uiMods.AddMod(mod);
	}

	// Token: 0x06000C45 RID: 3141 RVA: 0x0003A3D8 File Offset: 0x000385D8
	private void Event_OnModStateChanged(Dictionary<string, object> message)
	{
		Mod mod = (Mod)message["mod"];
		this.uiMods.UpdateMod(mod);
	}

	// Token: 0x06000C46 RID: 3142 RVA: 0x0003A404 File Offset: 0x00038604
	private void Event_OnModSteamWorkshopItemStateChanged(Dictionary<string, object> message)
	{
		Mod mod = (Mod)message["mod"];
		this.uiMods.UpdateMod(mod);
	}

	// Token: 0x06000C47 RID: 3143 RVA: 0x0003A430 File Offset: 0x00038630
	private void Event_OnModSteamWorkshopItemDetailsStateChanged(Dictionary<string, object> message)
	{
		Mod mod = (Mod)message["mod"];
		this.uiMods.UpdateMod(mod);
	}

	// Token: 0x06000C48 RID: 3144 RVA: 0x0003A45C File Offset: 0x0003865C
	private void Event_OnModEnableFailed(Dictionary<string, object> message)
	{
		Mod mod = (Mod)message["mod"];
		this.uiMods.UpdateMod(mod);
	}

	// Token: 0x06000C49 RID: 3145 RVA: 0x0003A488 File Offset: 0x00038688
	private void Event_OnModDisableFailed(Dictionary<string, object> message)
	{
		Mod mod = (Mod)message["mod"];
		this.uiMods.UpdateMod(mod);
	}

	// Token: 0x06000C4A RID: 3146 RVA: 0x0003A4B4 File Offset: 0x000386B4
	private void Event_OnModRemoved(Dictionary<string, object> message)
	{
		Mod mod = (Mod)message["mod"];
		this.uiMods.RemoveMod(mod);
	}

	// Token: 0x0400074F RID: 1871
	private UIMods uiMods;
}
