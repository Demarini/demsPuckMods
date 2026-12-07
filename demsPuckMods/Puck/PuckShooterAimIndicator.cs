public class PuckShooterAimIndicator
{
	private readonly string source;

	private MarkerSector? shownSector;

	public PuckShooterAimIndicator(string source)
	{
		this.source = source;
	}

	public void Show(MarkerSector sector)
	{
		if (!(shownSector == sector))
		{
			shownSector = sector;
			EventManager.Trigger(new SectorMarkerChangeRequested(source, sector));
		}
	}

	public void Hide()
	{
		if (shownSector.HasValue)
		{
			shownSector = null;
			EventManager.Trigger(new SectorMarkerChangeRequested(source, null));
		}
	}
}
