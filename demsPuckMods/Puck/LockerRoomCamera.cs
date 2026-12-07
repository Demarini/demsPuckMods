public class LockerRoomCamera : BaseCamera
{
	private readonly EventListener eventListener = new EventListener();

	private SmoothPositioner smoothPositioner;

	public override void Awake()
	{
		base.Awake();
		smoothPositioner = GetComponent<SmoothPositioner>();
		eventListener.Subscribe<UINavigationChanged>(OnUINavigationChanged);
	}

	public override void Start()
	{
		base.Start();
		SetPositionForNavigation(GlobalStateManager.UINavigation);
	}

	public void SetPosition(string positionName)
	{
		smoothPositioner.SetPosition(positionName);
	}

	public override void OnDestroy()
	{
		eventListener.Dispose();
		base.OnDestroy();
	}

	private void SetPositionForNavigation(UINavigation navigation)
	{
		string positionName = GetPositionName(navigation);
		if (positionName != null)
		{
			SetPosition(positionName);
		}
	}

	private static string GetPositionName(UINavigation navigation)
	{
		return navigation.Screen switch
		{
			UIScreen.MainMenu => "default", 
			UIScreen.PlayerMenu => "bodyCloseUp", 
			UIScreen.Appearance => GetAppearancePositionName(navigation.AppearanceCategory), 
			_ => null, 
		};
	}

	private static string GetAppearancePositionName(AppearanceCategory category)
	{
		return category switch
		{
			AppearanceCategory.Head => "headCloseUp", 
			AppearanceCategory.Stick => "stickCloseUp", 
			_ => "bodyCloseUp", 
		};
	}

	private void OnUINavigationChanged(UINavigationChanged message)
	{
		SetPositionForNavigation(message.NewUINavigation);
	}

	protected override void __initializeVariables()
	{
		base.__initializeVariables();
	}

	protected override void __initializeRpcs()
	{
		base.__initializeRpcs();
	}

	protected internal override string __getTypeName()
	{
		return "LockerRoomCamera";
	}
}
