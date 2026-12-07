public readonly record struct MatchmakingState(MatchmakingPhase Phase, MatchmakingStartBlock StartBlock = MatchmakingStartBlock.None, string QueueStatus = null, int Seconds = 0, bool IsReconnect = false)
{
	public bool CanStart
	{
		get
		{
			if (Phase == MatchmakingPhase.Idle)
			{
				return StartBlock == MatchmakingStartBlock.None;
			}
			return false;
		}
	}

	public bool IsJoinWindowClosing
	{
		get
		{
			if (Phase == MatchmakingPhase.AwaitingJoin)
			{
				return Seconds <= 10;
			}
			return false;
		}
	}
}
