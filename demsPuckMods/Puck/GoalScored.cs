public readonly record struct GoalScored(PlayerTeam ByTeam, Player GoalPlayer, Player AssistPlayer, Player SecondAssistPlayer, Puck Puck) : IEveryoneEvent;
