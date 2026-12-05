using System;

// Token: 0x020004FD RID: 1277
public class PuckHandlingLesson : TutorialLesson
{
	// Token: 0x06002E9C RID: 11932 RVA: 0x00079624 File Offset: 0x00077824
	public PuckHandlingLesson() : base("PUCK HANDLING", new TutorialObjective[]
	{
		new HoldObjective("{Hold,Toggle:Track} to follow the puck with your camera", new Func<Player, bool>(PuckHandlingLesson.IsTracking), 1f),
		new RespawnPuckObjective("{Press,Press,Double-tap,Hold:Respawn Puck} to respawn the puck at your stick"),
		new PuckCarryObjective("Push or dribble the puck into either team's zone", 13.25f, 33f, 45f)
		{
			Tips = new string[]
			{
				"{Press,Press,Double-tap,Hold:Respawn Puck} to respawn the puck at your stick"
			}
		},
		new ReadObjective("Swing your stick into the puck to shoot")
		{
			Clips = new string[]
			{
				"shot_low.webm"
			}
		},
		new ScoreObjective("Put the puck in either net")
		{
			Tips = new string[]
			{
				"{Press,Press,Double-tap,Hold:Respawn Puck} to respawn the puck at your stick"
			}
		},
		new BladeAngleObjective("{Press,Press,Double-tap,Hold:Blade Angle Up} or {press,press,double-tap,hold:Blade Angle Down} to tilt your blade"),
		new ReadObjective("A tilted blade lifts the puck off the ice")
		{
			Clips = new string[]
			{
				"shot_high.webm"
			}
		},
		new LiftObjective("Shoot with your blade tilted to lift the puck off the ice")
		{
			Tips = new string[]
			{
				"{Press,Press,Double-tap,Hold:Respawn Puck} to respawn the puck at your stick"
			}
		}
	})
	{
	}

	// Token: 0x1700070E RID: 1806
	// (get) Token: 0x06002E9D RID: 11933 RVA: 0x000154F1 File Offset: 0x000136F1
	public override bool HasPuck
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06002E9E RID: 11934 RVA: 0x00079738 File Offset: 0x00077938
	private static bool IsTracking(Player player)
	{
		return player.PlayerInput.TrackInput.ServerValue && !player.PlayerInput.LookInput.ServerValue;
	}

	// Token: 0x040011BE RID: 4542
	private const float TrackSeconds = 1f;

	// Token: 0x040011BF RID: 4543
	private const string ShotLowClip = "shot_low.webm";

	// Token: 0x040011C0 RID: 4544
	private const string ShotHighClip = "shot_high.webm";

	// Token: 0x040011C1 RID: 4545
	private const string RespawnPuckText = "{Press,Press,Double-tap,Hold:Respawn Puck} to respawn the puck at your stick";
}
