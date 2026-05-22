using System;
using System.Collections.Generic;

// Token: 0x02000198 RID: 408
public class UIMainMenuController : UIViewController<UIMainMenu>
{
	// Token: 0x06000BE4 RID: 3044 RVA: 0x000383B1 File Offset: 0x000365B1
	public override void Awake()
	{
		base.Awake();
		this.uiMainMenu = base.GetComponent<UIMainMenu>();
		EventManager.AddEventListener("Event_OnDebugChanged", new Action<Dictionary<string, object>>(this.Event_OnDebugChanged));
	}

	// Token: 0x06000BE5 RID: 3045 RVA: 0x000383DB File Offset: 0x000365DB
	private void Start()
	{
		if (SettingsManager.Debug)
		{
			this.uiMainMenu.ShowDebug();
			return;
		}
		this.uiMainMenu.HideDebug();
	}

	// Token: 0x06000BE6 RID: 3046 RVA: 0x000383FB File Offset: 0x000365FB
	public override void OnDestroy()
	{
		EventManager.RemoveEventListener("Event_OnDebugChanged", new Action<Dictionary<string, object>>(this.Event_OnDebugChanged));
		base.OnDestroy();
	}

	// Token: 0x06000BE7 RID: 3047 RVA: 0x00038419 File Offset: 0x00036619
	private void Event_OnDebugChanged(Dictionary<string, object> message)
	{
		if ((bool)message["value"])
		{
			this.uiMainMenu.ShowDebug();
			return;
		}
		this.uiMainMenu.HideDebug();
	}

	// Token: 0x04000726 RID: 1830
	private UIMainMenu uiMainMenu;
}
