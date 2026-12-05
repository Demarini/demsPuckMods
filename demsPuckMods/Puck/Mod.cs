using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Unity.Scripting.LifecycleManagement;

// Token: 0x020002D8 RID: 728
public class Mod : BasePlugin<BasePluginState>
{
	// Token: 0x170003CD RID: 973
	// (get) Token: 0x060017BA RID: 6074 RVA: 0x0003A7E5 File Offset: 0x000389E5
	public override string Id
	{
		get
		{
			return this.SteamWorkshopItem.Id;
		}
	}

	// Token: 0x170003CE RID: 974
	// (get) Token: 0x060017BB RID: 6075 RVA: 0x0003A7F2 File Offset: 0x000389F2
	public override string Title
	{
		get
		{
			SteamWorkshopItem steamWorkshopItem = this.SteamWorkshopItem;
			string text;
			if (steamWorkshopItem == null)
			{
				text = null;
			}
			else
			{
				SteamWorkshopItemDetails details = steamWorkshopItem.Details;
				text = ((details != null) ? details.Title : null);
			}
			return text ?? this.Id;
		}
	}

	// Token: 0x170003CF RID: 975
	// (get) Token: 0x060017BC RID: 6076 RVA: 0x0003A81C File Offset: 0x00038A1C
	public bool HasLocalFiles
	{
		get
		{
			return !string.IsNullOrEmpty(base.Path) && Directory.Exists(base.Path) && Directory.EnumerateFileSystemEntries(base.Path).Any<string>();
		}
	}

	// Token: 0x060017BD RID: 6077 RVA: 0x0003A84A File Offset: 0x00038A4A
	public Mod(SteamWorkshopItem steamWorkshopItem) : base(new BasePluginState
	{
		Path = null,
		IsReady = false,
		IsEnabled = false
	})
	{
		this.SteamWorkshopItem = steamWorkshopItem;
	}

	// Token: 0x060017BE RID: 6078 RVA: 0x0003A874 File Offset: 0x00038A74
	public override void Initialize()
	{
		base.Initialize();
		SteamWorkshopItem steamWorkshopItem = this.SteamWorkshopItem;
		steamWorkshopItem.StateChanged = (Action<SteamWorkshopItemState, SteamWorkshopItemState>)Delegate.Combine(steamWorkshopItem.StateChanged, new Action<SteamWorkshopItemState, SteamWorkshopItemState>(this.OnSteamWorkshopItemStateChanged));
		SteamWorkshopItem steamWorkshopItem2 = this.SteamWorkshopItem;
		steamWorkshopItem2.DetailsStateChanged = (Action<SteamWorkshopItemDetailsState, SteamWorkshopItemDetailsState>)Delegate.Combine(steamWorkshopItem2.DetailsStateChanged, new Action<SteamWorkshopItemDetailsState, SteamWorkshopItemDetailsState>(this.OnSteamWorkshopItemDetailsStateChanged));
		this.SetState(new Dictionary<string, object>
		{
			{
				"path",
				this.SteamWorkshopItem.Path
			},
			{
				"isReady",
				this.SteamWorkshopItem.Phase == SteamWorkshopItemPhase.Installed
			}
		});
	}

	// Token: 0x060017BF RID: 6079 RVA: 0x0003A914 File Offset: 0x00038B14
	public override void OnEnableBlocked()
	{
		base.OnEnableBlocked();
		EventManager.Trigger<ModEnableBlocked>(new ModEnableBlocked(this));
	}

	// Token: 0x060017C0 RID: 6080 RVA: 0x0003A927 File Offset: 0x00038B27
	public override void OnEnableFailed(Exception exception)
	{
		base.OnEnableFailed(exception);
		Mod.Logger.Error("Failed to enable mod " + this.Id + ": " + BasePlugin<BasePluginState>.DescribeFailure(exception));
		EventManager.Trigger<ModEnableFailed>(new ModEnableFailed(this));
	}

	// Token: 0x060017C1 RID: 6081 RVA: 0x0003A960 File Offset: 0x00038B60
	public override void OnDisableFailed(Exception exception)
	{
		base.OnDisableFailed(exception);
		Mod.Logger.Error("Failed to disable mod " + this.Id + ": " + BasePlugin<BasePluginState>.DescribeFailure(exception));
		EventManager.Trigger<ModDisableFailed>(new ModDisableFailed(this));
	}

	// Token: 0x060017C2 RID: 6082 RVA: 0x0003A999 File Offset: 0x00038B99
	protected override void OnStateChanged(BasePluginState oldState, BasePluginState newState)
	{
		base.OnStateChanged(oldState, newState);
		EventManager.Trigger<ModStateChanged>(new ModStateChanged(this, oldState, newState));
	}

	// Token: 0x060017C3 RID: 6083 RVA: 0x0003A9B0 File Offset: 0x00038BB0
	private void OnSteamWorkshopItemStateChanged(SteamWorkshopItemState oldState, SteamWorkshopItemState newState)
	{
		EventManager.Trigger<ModSteamWorkshopItemStateChanged>(new ModSteamWorkshopItemStateChanged(this, oldState, newState));
		this.SetState(new Dictionary<string, object>
		{
			{
				"path",
				newState.Path
			},
			{
				"isReady",
				newState.Phase == SteamWorkshopItemPhase.Installed
			}
		});
	}

	// Token: 0x060017C4 RID: 6084 RVA: 0x0003A9FF File Offset: 0x00038BFF
	private void OnSteamWorkshopItemDetailsStateChanged(SteamWorkshopItemDetailsState oldState, SteamWorkshopItemDetailsState newState)
	{
		EventManager.Trigger<ModSteamWorkshopItemDetailsStateChanged>(new ModSteamWorkshopItemDetailsStateChanged(this, oldState, newState));
	}

	// Token: 0x040008E8 RID: 2280
	[NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("Mod");

	// Token: 0x040008E9 RID: 2281
	public readonly SteamWorkshopItem SteamWorkshopItem;
}
