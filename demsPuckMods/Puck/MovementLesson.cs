using System;
using System.Linq;
using UnityEngine;

// Token: 0x020004FC RID: 1276
public class MovementLesson : TutorialLesson
{
	// Token: 0x06002E99 RID: 11929 RVA: 0x00079468 File Offset: 0x00077668
	public MovementLesson() : base("MOVEMENT", new TutorialObjective[]
	{
		new CheckpointObjective("Skate to each **checkpoint**", new Vector2[]
		{
			new Vector2(0f, 13.25f),
			new Vector2(-10f, 29.7f),
			new Vector2(10f, 29.7f)
		})
		{
			Details = new string[]
			{
				"{Move Forward} Skate forward",
				"{Turn Left} Turn left",
				"{Move Backward} Skate backward",
				"{Turn Right} Turn right"
			},
			Tips = new string[]
			{
				"{Hold,Toggle:Sprint} to skate faster while your stamina lasts"
			}
		},
		new StopInCircleObjective("{Hold,Toggle:Stop} while skating to stop quickly", 1f, 6.75f)
		{
			Details = new string[]
			{
				"Stop inside the center circle"
			}
		},
		new TurnAroundObjective("{Hold,Toggle:Slide} while turning to turn around quickly", 180f),
		new ReadObjective("A short slide in a fast turn makes the turn tighter but costs some speed")
		{
			Clips = new string[]
			{
				"slide.webm"
			}
		},
		new RouteObjective("Follow the route and stop in the last **checkpoint**", MovementLesson.GetRouteOffsets(2.3f), MovementLesson.GetRouteOffsets(4f).Append(new Vector2(0f, 39.85f)).ToArray<Vector2>())
		{
			FinalStoppedSpeed = new float?(1f),
			FinalRadius = new float?(2.7f)
		}
	})
	{
	}

	// Token: 0x1700070D RID: 1805
	// (get) Token: 0x06002E9A RID: 11930 RVA: 0x000154F1 File Offset: 0x000136F1
	public override TutorialGameUI IntroducedGameUI
	{
		get
		{
			return TutorialGameUI.Hud;
		}
	}

	// Token: 0x06002E9B RID: 11931 RVA: 0x000795DC File Offset: 0x000777DC
	private static Vector2[] GetRouteOffsets(float firstSideOffset)
	{
		Vector2[] array = new Vector2[4];
		for (int i = 0; i < array.Length; i++)
		{
			float x = (i % 2 == 0) ? firstSideOffset : (-firstSideOffset);
			array[i] = new Vector2(x, 8f * (float)(i + 1));
		}
		return array;
	}

	// Token: 0x040011B6 RID: 4534
	private const float StoppedSpeed = 1f;

	// Token: 0x040011B7 RID: 4535
	private const float TurnAroundDegrees = 180f;

	// Token: 0x040011B8 RID: 4536
	private const string SlideClip = "slide.webm";

	// Token: 0x040011B9 RID: 4537
	private const float RouteRowSpacing = 8f;

	// Token: 0x040011BA RID: 4538
	private const float RouteCheckpointOffset = 4f;

	// Token: 0x040011BB RID: 4539
	private const float RouteConeHalfWidth = 0.2f;

	// Token: 0x040011BC RID: 4540
	private const float RouteConeOffset = 2.3f;

	// Token: 0x040011BD RID: 4541
	private const int RouteRowCount = 4;
}
