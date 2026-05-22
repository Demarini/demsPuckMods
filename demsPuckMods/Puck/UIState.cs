using System;
using System.Collections.Generic;
using System.Linq;

// Token: 0x020000AC RID: 172
public struct UIState
{
	// Token: 0x17000083 RID: 131
	// (get) Token: 0x06000583 RID: 1411 RVA: 0x0001E0F2 File Offset: 0x0001C2F2
	public bool IsInteracting
	{
		get
		{
			return this.InteractingViews != null && this.InteractingViews.Count > 0;
		}
	}

	// Token: 0x06000584 RID: 1412 RVA: 0x0001E10C File Offset: 0x0001C30C
	public UIState()
	{
		this.Phase = UIPhase.None;
		this.IsMouseRequired = false;
		this.IsMouseOverUI = false;
		this.InteractingViews = new List<UIView>();
	}

	// Token: 0x06000585 RID: 1413 RVA: 0x0001E130 File Offset: 0x0001C330
	public bool IsViewInteracting<T>() where T : UIView
	{
		if (this.InteractingViews == null)
		{
			return false;
		}
		using (List<UIView>.Enumerator enumerator = this.InteractingViews.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current is T)
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x06000586 RID: 1414 RVA: 0x0001E194 File Offset: 0x0001C394
	public bool IsViewTopmostInteracting<T>() where T : UIView
	{
		return this.InteractingViews != null && this.InteractingViews.Count != 0 && this.InteractingViews[this.InteractingViews.Count - 1] is T;
	}

	// Token: 0x06000587 RID: 1415 RVA: 0x0001E1CD File Offset: 0x0001C3CD
	public UIView GetTopmostInteractingView()
	{
		if (this.InteractingViews == null || this.InteractingViews.Count == 0)
		{
			return null;
		}
		return this.InteractingViews[this.InteractingViews.Count - 1];
	}

	// Token: 0x06000588 RID: 1416 RVA: 0x0001E1FE File Offset: 0x0001C3FE
	public bool Equals(UIState other)
	{
		return this.Phase == other.Phase && this.IsMouseRequired == other.IsMouseRequired && this.IsMouseOverUI == other.IsMouseOverUI && this.InteractingViews.SequenceEqual(other.InteractingViews);
	}

	// Token: 0x06000589 RID: 1417 RVA: 0x0001E240 File Offset: 0x0001C440
	public override bool Equals(object obj)
	{
		if (obj is UIState)
		{
			UIState other = (UIState)obj;
			return this.Equals(other);
		}
		return false;
	}

	// Token: 0x0600058A RID: 1418 RVA: 0x0001E265 File Offset: 0x0001C465
	public override int GetHashCode()
	{
		return HashCode.Combine<UIPhase, bool, bool, List<UIView>>(this.Phase, this.IsMouseRequired, this.IsMouseOverUI, this.InteractingViews);
	}

	// Token: 0x0600058B RID: 1419 RVA: 0x0001E284 File Offset: 0x0001C484
	public override string ToString()
	{
		return string.Format("Phase: {0}, IsMouseRequired: {1}, IsMouseOverUI: {2}, IsInteracting: {3}", new object[]
		{
			this.Phase,
			this.IsMouseRequired,
			this.IsMouseOverUI,
			this.IsInteracting
		});
	}

	// Token: 0x04000364 RID: 868
	public UIPhase Phase;

	// Token: 0x04000365 RID: 869
	public bool IsMouseRequired;

	// Token: 0x04000366 RID: 870
	public bool IsMouseOverUI;

	// Token: 0x04000367 RID: 871
	public List<UIView> InteractingViews;
}
