using System;
using UnityEngine.UIElements;

// Token: 0x020001B0 RID: 432
public class BasePopupContent
{
	// Token: 0x17000116 RID: 278
	// (get) Token: 0x06000CBC RID: 3260 RVA: 0x0003C258 File Offset: 0x0003A458
	// (set) Token: 0x06000CBD RID: 3261 RVA: 0x0003C260 File Offset: 0x0003A460
	public VisualElement VisualElement { get; set; }

	// Token: 0x06000CBE RID: 3262 RVA: 0x0003C269 File Offset: 0x0003A469
	public BasePopupContent(VisualTreeAsset asset)
	{
		this.asset = asset;
	}

	// Token: 0x06000CBF RID: 3263 RVA: 0x0003C278 File Offset: 0x0003A478
	public virtual void Initialize()
	{
		this.VisualElement = this.asset.Instantiate();
		Action initialized = this.Initialized;
		if (initialized == null)
		{
			return;
		}
		initialized();
	}

	// Token: 0x06000CC0 RID: 3264 RVA: 0x0003C29B File Offset: 0x0003A49B
	public virtual void Dispose()
	{
		Action disposed = this.Disposed;
		if (disposed == null)
		{
			return;
		}
		disposed();
	}

	// Token: 0x06000CC1 RID: 3265 RVA: 0x00002111 File Offset: 0x00000311
	internal virtual void Update()
	{
	}

	// Token: 0x040007A1 RID: 1953
	public Action Initialized;

	// Token: 0x040007A2 RID: 1954
	public Action Disposed;

	// Token: 0x040007A3 RID: 1955
	private VisualTreeAsset asset;
}
