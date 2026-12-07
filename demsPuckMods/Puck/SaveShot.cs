public class SaveShot
{
	public Puck Puck { get; }

	public float Seconds { get; set; }

	public float? SavedAtSeconds { get; set; }

	public SaveShot(Puck puck)
	{
		Puck = puck;
	}
}
