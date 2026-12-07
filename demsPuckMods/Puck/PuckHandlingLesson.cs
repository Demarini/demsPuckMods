public class PuckHandlingLesson : TutorialLesson
{
	private const float TrackSeconds = 1f;

	private const string ShotLowClip = "shot_low.webm";

	private const string ShotHighClip = "shot_high.webm";

	private const string RespawnPuckText = "{Press,Press,Double-tap,Hold:Respawn Puck} to respawn the puck at your stick";

	public override bool HasPuck => true;

	public PuckHandlingLesson()
		: base("PUCK HANDLING", new HoldObjective("{Hold,Toggle:Track} to follow the puck with your camera", IsTracking, 1f), new RespawnPuckObjective("{Press,Press,Double-tap,Hold:Respawn Puck} to respawn the puck at your stick"), new PuckCarryObjective("Push or dribble the puck into either team's zone", 13.25f, 33f, 45f)
		{
			Tips = new string[1] { "{Press,Press,Double-tap,Hold:Respawn Puck} to respawn the puck at your stick" }
		}, new ReadObjective("Swing your stick into the puck to shoot")
		{
			Clips = new string[1] { "shot_low.webm" }
		}, new ScoreObjective("Put the puck in either net")
		{
			Tips = new string[1] { "{Press,Press,Double-tap,Hold:Respawn Puck} to respawn the puck at your stick" }
		}, new BladeAngleObjective("{Press,Press,Double-tap,Hold:Blade Angle Up} or {press,press,double-tap,hold:Blade Angle Down} to tilt your blade"), new ReadObjective("A tilted blade lifts the puck off the ice")
		{
			Clips = new string[1] { "shot_high.webm" }
		}, new LiftObjective("Shoot with your blade tilted to lift the puck off the ice")
		{
			Tips = new string[1] { "{Press,Press,Double-tap,Hold:Respawn Puck} to respawn the puck at your stick" }
		})
	{
	}

	private static bool IsTracking(Player player)
	{
		if (player.PlayerInput.TrackInput.ServerValue)
		{
			return !player.PlayerInput.LookInput.ServerValue;
		}
		return false;
	}
}
