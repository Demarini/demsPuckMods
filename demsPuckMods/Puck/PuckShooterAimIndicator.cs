using System;

// Token: 0x020003A1 RID: 929
public class PuckShooterAimIndicator
{
	// Token: 0x0600209B RID: 8347 RVA: 0x000588B5 File Offset: 0x00056AB5
	public PuckShooterAimIndicator(string source)
	{
		this.source = source;
	}

	// Token: 0x0600209C RID: 8348 RVA: 0x000588C4 File Offset: 0x00056AC4
	public void Show(MarkerSector sector)
	{
		if (this.shownSector == sector)
		{
			return;
		}
		this.shownSector = new MarkerSector?(sector);
		EventManager.Trigger<SectorMarkerChangeRequested>(new SectorMarkerChangeRequested(this.source, new MarkerSector?(sector)));
	}

	// Token: 0x0600209D RID: 8349 RVA: 0x00058918 File Offset: 0x00056B18
	public void Hide()
	{
		if (this.shownSector == null)
		{
			return;
		}
		this.shownSector = null;
		EventManager.Trigger<SectorMarkerChangeRequested>(new SectorMarkerChangeRequested(this.source, null));
	}

	// Token: 0x04000CAD RID: 3245
	private readonly string source;

	// Token: 0x04000CAE RID: 3246
	private MarkerSector? shownSector;
}
