using System;
using UnityEngine.UIElements;

// Token: 0x020001B1 RID: 433
public class PopupNotificationContent : BasePopupContent
{
	// Token: 0x17000117 RID: 279
	// (get) Token: 0x06000CC2 RID: 3266 RVA: 0x0003C2AD File Offset: 0x0003A4AD
	// (set) Token: 0x06000CC3 RID: 3267 RVA: 0x0003C2B5 File Offset: 0x0003A4B5
	public string Text
	{
		get
		{
			return this.text;
		}
		set
		{
			if (this.text == value)
			{
				return;
			}
			this.text = value;
			this.Update();
		}
	}

	// Token: 0x06000CC4 RID: 3268 RVA: 0x0003C2D3 File Offset: 0x0003A4D3
	public PopupNotificationContent(VisualTreeAsset asset, string text) : base(asset)
	{
		this.text = text;
	}

	// Token: 0x06000CC5 RID: 3269 RVA: 0x0003C2E3 File Offset: 0x0003A4E3
	public override void Initialize()
	{
		base.Initialize();
		this.textLabel = base.VisualElement.Query("TextLabel", null);
		this.Update();
	}

	// Token: 0x06000CC6 RID: 3270 RVA: 0x0003C30D File Offset: 0x0003A50D
	internal override void Update()
	{
		base.Update();
		if (this.textLabel != null)
		{
			this.textLabel.text = this.Text;
		}
	}

	// Token: 0x040007A4 RID: 1956
	private string text;

	// Token: 0x040007A5 RID: 1957
	private Label textLabel;
}
