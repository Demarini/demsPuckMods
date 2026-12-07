using TMPro;
using UnityEngine;

[RequireComponent(typeof(MeshRendererTexturer))]
[ExecuteInEditMode]
public class PlayerTorso : JerseyTexturer
{
	[Header("References")]
	[SerializeField]
	private TMP_Text usernameText;

	[SerializeField]
	private TMP_Text numberText;

	protected override void Awake()
	{
		base.Awake();
		if (ApplicationManager.IsDedicatedGameServer)
		{
			((Component)(object)usernameText).gameObject.SetActive(value: false);
			((Component)(object)numberText).gameObject.SetActive(value: false);
		}
	}

	public void SetUsername(string username)
	{
		if (!ApplicationManager.IsDedicatedGameServer)
		{
			if (string.IsNullOrEmpty(username))
			{
				((Component)(object)usernameText).gameObject.SetActive(value: false);
				return;
			}
			usernameText.text = username;
			((Component)(object)usernameText).gameObject.SetActive(value: true);
		}
	}

	public void SetNumber(string number)
	{
		if (!ApplicationManager.IsDedicatedGameServer)
		{
			if (string.IsNullOrEmpty(number))
			{
				((Component)(object)numberText).gameObject.SetActive(value: false);
				return;
			}
			numberText.text = number;
			((Component)(object)numberText).gameObject.SetActive(value: true);
		}
	}
}
