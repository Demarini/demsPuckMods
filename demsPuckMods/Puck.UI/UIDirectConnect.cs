using UI;
using UnityEngine;
using UnityEngine.UIElements;

public class UIDirectConnect : UIView
{
	private Window directConnect;

	private Button connectButton;

	private TextField ipAddressTextField;

	private IntegerField portIntegerField;

	private string ipAddress = string.Empty;

	private int port = 30609;

	protected override bool ShouldBeVisible => GlobalStateManager.UINavigation.Screen == UIScreen.DirectConnect;

	protected override UITransition ShowTransition => FadeTransition.Window;

	public override bool DimsScene => true;

	protected override void Initialize()
	{
		directConnect = base.View.Q<Window>("DirectConnect");
		directConnect.CloseClicked += OnClickClose;
		connectButton = directConnect.Query<Button>("ConnectButton");
		connectButton.clicked += OnClickConnect;
		ipAddressTextField = directConnect.Q("IpAddressTextFieldInput").Q<TextField>();
		ipAddressTextField.RegisterValueChangedCallback(OnIpAddressChanged);
		ipAddressTextField.value = ipAddress;
		portIntegerField = directConnect.Q("PortIntegerFieldInput").Q<IntegerField>();
		portIntegerField.RegisterValueChangedCallback(OnPortChanged);
		portIntegerField.value = port;
	}

	protected override void Render()
	{
		RefreshConnectButton();
	}

	private void RefreshConnectButton()
	{
		connectButton.SetEnabled(!string.IsNullOrWhiteSpace(ipAddress));
	}

	private void OnClickClose()
	{
		EventManager.Trigger<DirectConnectClickClose>();
	}

	private void OnClickConnect()
	{
		if (!string.IsNullOrWhiteSpace(ipAddress))
		{
			EventManager.Trigger(new ServerJoinRequested(ipAddress.Trim(), (ushort)port));
		}
	}

	private void OnIpAddressChanged(ChangeEvent<string> changeEvent)
	{
		ipAddress = changeEvent.newValue;
		RefreshConnectButton();
	}

	private void OnPortChanged(ChangeEvent<int> changeEvent)
	{
		port = Mathf.Clamp(changeEvent.newValue, 1, 65535);
		portIntegerField.SetValueWithoutNotify(port);
	}
}
