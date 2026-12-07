public class MinimapLesson : TutorialLesson
{
	public override TutorialGameUI IntroducedGameUI => TutorialGameUI.Minimap;

	public MinimapLesson()
		: base("MINIMAP", new ReadObjective("Use the minimap to track the puck and the players around you")
		{
			Tips = new string[1] { "{Hold,Toggle:Look} to look around freely" }
		})
	{
	}
}
