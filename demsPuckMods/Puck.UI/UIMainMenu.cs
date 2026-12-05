using UnityEngine.UIElements;

public class UIMainMenu : UIView
{
	private VisualElement mainMenu;

	private VisualElement debug;

	private TextField ipAddressTextField;

	private IntegerField portIntegerField;

	private TextField passwordTextField;

	private Button joinServerButton;

	private Button hostServerButton;

	private Button playButton;

	private Button playerButton;

	private Button settingsButton;

	private Button modsButton;

	private Button exitGameButton;

	private VisualElement social;

	private Button discordButton;

	private Button patreonButton;

	private string ipAddress = "127.0.0.1";

	private ushort port = 30609;

	private string password;

	protected override bool ShouldBeVisible => GlobalStateManager.UINavigation.Screen == UIScreen.MainMenu;

	protected override void Initialize()
	{
		mainMenu = base.View.Query<VisualElement>("MainMenu");
		debug = base.View.Query<VisualElement>("Debug");
		social = base.View.Query<VisualElement>("Social");
		playButton = mainMenu.Query<Button>("PlayButton");
		playButton.clicked += OnClickPlay;
		playerButton = mainMenu.Query<Button>("PlayerButton");
		playerButton.clicked += OnClickPlayer;
		settingsButton = mainMenu.Query<Button>("SettingsButton");
		settingsButton.clicked += OnClickSettings;
		modsButton = mainMenu.Query<Button>("ModsButton");
		modsButton.clicked += OnClickMods;
		exitGameButton = mainMenu.Query<Button>("ExitGameButton");
		exitGameButton.clicked += OnClickExitGame;
		discordButton = social.Query<Button>("DiscordButton");
		discordButton.clicked += OnClickDiscord;
		patreonButton = social.Query<Button>("PatreonButton");
		patreonButton.clicked += OnClickPatreon;
		ipAddressTextField = debug.Q("IpAddressTextField").Q<TextField>();
		ipAddressTextField.RegisterValueChangedCallback(OnIpAddressChanged);
		ipAddressTextField.value = ipAddress;
		portIntegerField = debug.Q("PortIntegerField").Q<IntegerField>();
		portIntegerField.RegisterValueChangedCallback(OnPortChanged);
		portIntegerField.value = port;
		passwordTextField = debug.Q("PasswordTextField").Q<TextField>();
		passwordTextField.RegisterValueChangedCallback(OnPasswordChanged);
		passwordTextField.value = password;
		joinServerButton = debug.Query<Button>("JoinServerButton");
		joinServerButton.clicked += OnClickJoinServer;
		hostServerButton = debug.Query<Button>("HostServerButton");
		hostServerButton.clicked += OnClickHostServer;
	}

	protected override void HandleShown()
	{
		EventManager.Trigger<MainMenuShown>();
	}

	protected override void HandleHidden()
	{
		EventManager.Trigger<MainMenuHide>();
	}

	private void ShowDebug()
	{
		debug.style.display = DisplayStyle.Flex;
	}

	private void HideDebug()
	{
		debug.style.display = DisplayStyle.None;
	}

	private void OnIpAddressChanged(ChangeEvent<string> changeEvent)
	{
		ipAddress = changeEvent.newValue;
	}

	private void OnPortChanged(ChangeEvent<int> changeEvent)
	{
		port = (ushort)changeEvent.newValue;
	}

	private void OnPasswordChanged(ChangeEvent<string> changeEvent)
	{
		password = changeEvent.newValue;
	}

	private void OnClickJoinServer()
	{
		EventManager.Trigger(new ServerJoinRequested(ipAddress, port, password));
	}

	private void OnClickHostServer()
	{
		EventManager.Trigger(new ServerHostRequested(port, password));
	}

	private void OnClickPlay()
	{
		EventManager.Trigger<MainMenuClickPlay>();
	}

	private void OnClickPlayer()
	{
		EventManager.Trigger<MainMenuClickPlayer>();
	}

	private void OnClickSettings()
	{
		EventManager.Trigger<MainMenuClickSettings>();
	}

	private void OnClickMods()
	{
		EventManager.Trigger<MainMenuClickMods>();
	}

	private void OnClickExitGame()
	{
		EventManager.Trigger<MainMenuClickExitGame>();
	}

	private void OnClickDiscord()
	{
		EventManager.Trigger<DiscordOpenRequested>();
	}

	private void OnClickPatreon()
	{
		EventManager.Trigger<PatreonOpenRequested>();
	}

	public override void Awake()
	{
		base.Awake();
		Subscribe<DebugChanged>(OnDebugChanged);
	}

	private void OnDebugChanged(DebugChanged message)
	{
		MarkDirty();
	}

	protected override void Render()
	{
		if (SettingsManager.Debug != DebugMode.Off)
		{
			ShowDebug();
		}
		else
		{
			HideDebug();
		}
	}
}
