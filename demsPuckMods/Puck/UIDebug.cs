using System;
using UnityEngine.UIElements;

// Token: 0x02000188 RID: 392
public class UIDebug : UIView
{
	// Token: 0x06000B73 RID: 2931 RVA: 0x000368E6 File Offset: 0x00034AE6
	public void Initialize(VisualElement rootVisualElement)
	{
		base.View = rootVisualElement.Query("DebugView", null);
		this.buildLabel = base.View.Query("BuildLabel", null);
	}

	// Token: 0x06000B74 RID: 2932 RVA: 0x0003691B File Offset: 0x00034B1B
	public override bool Show()
	{
		return SettingsManager.Debug && base.Show();
	}

	// Token: 0x06000B75 RID: 2933 RVA: 0x00036931 File Offset: 0x00034B31
	public override bool Hide()
	{
		return !SettingsManager.Debug && base.Hide();
	}

	// Token: 0x06000B76 RID: 2934 RVA: 0x00036947 File Offset: 0x00034B47
	public void SetBuild(string text)
	{
		this.buildLabel.text = text;
	}

	// Token: 0x040006E0 RID: 1760
	private Label buildLabel;
}
