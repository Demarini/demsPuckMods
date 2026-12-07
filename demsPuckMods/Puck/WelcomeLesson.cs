public class WelcomeLesson : TutorialLesson
{
	public WelcomeLesson()
		: base("WELCOME", new ReadObjective("Welcome to Puck!")
		{
			Details = new string[1] { "Learn the basic controls before your first game" },
			Tips = new string[1] { "Hold {Click} to continue" }
		})
	{
	}
}
