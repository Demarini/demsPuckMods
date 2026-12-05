using System;
using TMPro;
using UnityEngine;

// Token: 0x0200037E RID: 894
[RequireComponent(typeof(MeshRendererTexturer))]
[ExecuteInEditMode]
public class PlayerTorso : JerseyTexturer
{
	// Token: 0x06001F4C RID: 8012 RVA: 0x00054E93 File Offset: 0x00053093
	protected override void Awake()
	{
		base.Awake();
		if (ApplicationManager.IsDedicatedGameServer)
		{
			this.usernameText.gameObject.SetActive(false);
			this.numberText.gameObject.SetActive(false);
		}
	}

	// Token: 0x06001F4D RID: 8013 RVA: 0x00054EC4 File Offset: 0x000530C4
	public void SetUsername(string username)
	{
		if (ApplicationManager.IsDedicatedGameServer)
		{
			return;
		}
		if (string.IsNullOrEmpty(username))
		{
			this.usernameText.gameObject.SetActive(false);
			return;
		}
		this.usernameText.text = username;
		this.usernameText.gameObject.SetActive(true);
	}

	// Token: 0x06001F4E RID: 8014 RVA: 0x00054F10 File Offset: 0x00053110
	public void SetNumber(string number)
	{
		if (ApplicationManager.IsDedicatedGameServer)
		{
			return;
		}
		if (string.IsNullOrEmpty(number))
		{
			this.numberText.gameObject.SetActive(false);
			return;
		}
		this.numberText.text = number;
		this.numberText.gameObject.SetActive(true);
	}

	// Token: 0x04000C0E RID: 3086
	[Header("References")]
	[SerializeField]
	private TMP_Text usernameText;

	// Token: 0x04000C0F RID: 3087
	[SerializeField]
	private TMP_Text numberText;
}
