using System.Linq;
using UnityEngine;

public class MovementLesson : TutorialLesson
{
	private const float StoppedSpeed = 1f;

	private const float TurnAroundDegrees = 180f;

	private const string SlideClip = "slide.webm";

	private const float RouteRowSpacing = 8f;

	private const float RouteCheckpointOffset = 4f;

	private const float RouteConeHalfWidth = 0.2f;

	private const float RouteConeOffset = 2.3f;

	private const int RouteRowCount = 4;

	public override TutorialGameUI IntroducedGameUI => TutorialGameUI.Hud;

	public MovementLesson()
		: base("MOVEMENT", new CheckpointObjective("Skate to each **checkpoint**", new Vector2(0f, 13.25f), new Vector2(-10f, 29.7f), new Vector2(10f, 29.7f))
		{
			Details = new string[4] { "{Move Forward} Skate forward", "{Turn Left} Turn left", "{Move Backward} Skate backward", "{Turn Right} Turn right" },
			Tips = new string[1] { "{Hold,Toggle:Sprint} to skate faster while your stamina lasts" }
		}, new StopInCircleObjective("{Hold,Toggle:Stop} while skating to stop quickly", 1f, 6.75f)
		{
			Details = new string[1] { "Stop inside the center circle" }
		}, new TurnAroundObjective("{Hold,Toggle:Slide} while turning to turn around quickly", 180f), new ReadObjective("A short slide in a fast turn makes the turn tighter but costs some speed")
		{
			Clips = new string[1] { "slide.webm" }
		}, new RouteObjective("Follow the route and stop in the last **checkpoint**", GetRouteOffsets(2.3f), GetRouteOffsets(4f).Append(new Vector2(0f, 39.85f)).ToArray())
		{
			FinalStoppedSpeed = 1f,
			FinalRadius = 2.7f
		})
	{
	}

	private static Vector2[] GetRouteOffsets(float firstSideOffset)
	{
		Vector2[] array = new Vector2[4];
		for (int i = 0; i < array.Length; i++)
		{
			float x = ((i % 2 == 0) ? firstSideOffset : (0f - firstSideOffset));
			array[i] = new Vector2(x, 8f * (float)(i + 1));
		}
		return array;
	}
}
