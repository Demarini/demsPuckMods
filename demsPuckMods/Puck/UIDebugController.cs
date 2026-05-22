using System;
using System.Collections.Generic;

// Token: 0x02000189 RID: 393
public class UIDebugController : UIViewController<UIDebug>
{
	// Token: 0x06000B78 RID: 2936 RVA: 0x00036955 File Offset: 0x00034B55
	public override void Awake()
	{
		base.Awake();
		this.uiDebug = base.GetComponent<UIDebug>();
		EventManager.AddEventListener("Event_OnDebugChanged", new Action<Dictionary<string, object>>(this.Event_OnDebugChanged));
	}

	// Token: 0x06000B79 RID: 2937 RVA: 0x0003697F File Offset: 0x00034B7F
	private void Start()
	{
		this.uiDebug.SetBuild(string.Format("PUCK B{0} {1:yyyy-MM-dd HH:mm:ss}", ApplicationManager.Version, DateTime.UtcNow));
	}

	// Token: 0x06000B7A RID: 2938 RVA: 0x000369AA File Offset: 0x00034BAA
	public override void OnDestroy()
	{
		EventManager.RemoveEventListener("Event_OnDebugChanged", new Action<Dictionary<string, object>>(this.Event_OnDebugChanged));
		base.OnDestroy();
	}

	// Token: 0x06000B7B RID: 2939 RVA: 0x000369C8 File Offset: 0x00034BC8
	private void Event_OnDebugChanged(Dictionary<string, object> message)
	{
		if ((bool)message["value"])
		{
			this.uiDebug.Show();
			return;
		}
		this.uiDebug.Hide();
	}

	// Token: 0x040006E1 RID: 1761
	private UIDebug uiDebug;
}
