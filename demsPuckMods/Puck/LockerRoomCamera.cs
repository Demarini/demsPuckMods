using System;

// Token: 0x020002B5 RID: 693
public class LockerRoomCamera : BaseCamera
{
	// Token: 0x06001677 RID: 5751 RVA: 0x00036D0D File Offset: 0x00034F0D
	public override void Awake()
	{
		base.Awake();
		this.smoothPositioner = base.GetComponent<SmoothPositioner>();
		this.eventListener.Subscribe<UINavigationChanged>(new Action<UINavigationChanged>(this.OnUINavigationChanged));
	}

	// Token: 0x06001678 RID: 5752 RVA: 0x00036D38 File Offset: 0x00034F38
	public override void Start()
	{
		base.Start();
		this.SetPositionForNavigation(GlobalStateManager.UINavigation);
	}

	// Token: 0x06001679 RID: 5753 RVA: 0x00036D4B File Offset: 0x00034F4B
	public void SetPosition(string positionName)
	{
		this.smoothPositioner.SetPosition(positionName, false);
	}

	// Token: 0x0600167A RID: 5754 RVA: 0x00036D5A File Offset: 0x00034F5A
	public override void OnDestroy()
	{
		this.eventListener.Dispose();
		base.OnDestroy();
	}

	// Token: 0x0600167B RID: 5755 RVA: 0x00036D70 File Offset: 0x00034F70
	private void SetPositionForNavigation(UINavigation navigation)
	{
		string positionName = LockerRoomCamera.GetPositionName(navigation);
		if (positionName != null)
		{
			this.SetPosition(positionName);
		}
	}

	// Token: 0x0600167C RID: 5756 RVA: 0x00036D90 File Offset: 0x00034F90
	private static string GetPositionName(UINavigation navigation)
	{
		UIScreen screen = navigation.Screen;
		if (screen == UIScreen.MainMenu)
		{
			return "default";
		}
		if (screen == UIScreen.PlayerMenu)
		{
			return "bodyCloseUp";
		}
		if (screen != UIScreen.Appearance)
		{
			return null;
		}
		return LockerRoomCamera.GetAppearancePositionName(navigation.AppearanceCategory);
	}

	// Token: 0x0600167D RID: 5757 RVA: 0x00036DCD File Offset: 0x00034FCD
	private static string GetAppearancePositionName(AppearanceCategory category)
	{
		if (category == AppearanceCategory.Head)
		{
			return "headCloseUp";
		}
		if (category != AppearanceCategory.Stick)
		{
			return "bodyCloseUp";
		}
		return "stickCloseUp";
	}

	// Token: 0x0600167E RID: 5758 RVA: 0x00036DE9 File Offset: 0x00034FE9
	private void OnUINavigationChanged(UINavigationChanged message)
	{
		this.SetPositionForNavigation(message.NewUINavigation);
	}

	// Token: 0x06001680 RID: 5760 RVA: 0x00036E0C File Offset: 0x0003500C
	protected override void __initializeVariables()
	{
		base.__initializeVariables();
	}

	// Token: 0x06001681 RID: 5761 RVA: 0x0001BCEF File Offset: 0x00019EEF
	protected override void __initializeRpcs()
	{
		base.__initializeRpcs();
	}

	// Token: 0x06001682 RID: 5762 RVA: 0x00036E22 File Offset: 0x00035022
	protected internal override string __getTypeName()
	{
		return "LockerRoomCamera";
	}

	// Token: 0x04000864 RID: 2148
	private readonly EventListener eventListener = new EventListener();

	// Token: 0x04000865 RID: 2149
	private SmoothPositioner smoothPositioner;
}
