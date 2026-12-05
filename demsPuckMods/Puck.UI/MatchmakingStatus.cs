using System.Linq;
using UI;

public readonly record struct MatchmakingStatus(string Text, MatchmakingAction Action, string Detail = "", bool IsActionEnabled = true, MatchmakingStatusTone Tone = MatchmakingStatusTone.None, bool IsPulsing = false, string BlockedActionText = "")
{
	public bool IsOngoing => !string.IsNullOrEmpty(Text);

	public bool IsActionOfferedOutsideCompetitive
	{
		get
		{
			if (Action != MatchmakingAction.None)
			{
				return Action != MatchmakingAction.Start;
			}
			return false;
		}
	}

	public string ActionText
	{
		get
		{
			if (!string.IsNullOrEmpty(BlockedActionText))
			{
				return BlockedActionText;
			}
			return Action switch
			{
				MatchmakingAction.Stop => "CANCEL", 
				MatchmakingAction.Join => "JOIN MATCH", 
				MatchmakingAction.Reconnect => "RECONNECT", 
				_ => "FIND MATCH", 
			};
		}
	}

	public static MatchmakingStatus GetCurrent()
	{
		MatchmakingState matchmakingState = GlobalStateManager.MatchmakingState;
		return matchmakingState.Phase switch
		{
			MatchmakingPhase.Searching => new MatchmakingStatus(GetQueueStatusText(matchmakingState.QueueStatus), MatchmakingAction.Stop, TimeUtils.FormatClock(matchmakingState.Seconds), IsActionEnabled: true, MatchmakingStatusTone.Pending), 
			MatchmakingPhase.PreparingServer => GetMatchFoundStatus(matchmakingState, "PREPARING THE SERVER...", isJoinEnabled: false), 
			MatchmakingPhase.AutoJoining => GetMatchFoundStatus(matchmakingState, $"JOINING IN {matchmakingState.Seconds}..."), 
			MatchmakingPhase.AwaitingJoin => GetMatchFoundStatus(matchmakingState, TimeUtils.FormatClock(matchmakingState.Seconds), isJoinEnabled: true, matchmakingState.IsJoinWindowClosing), 
			MatchmakingPhase.InProgress => new MatchmakingStatus("MATCH IN PROGRESS", GetJoinAction(matchmakingState), "", IsActionEnabled: true, MatchmakingStatusTone.Pending), 
			MatchmakingPhase.Finalizing => new MatchmakingStatus("FINALIZING MATCH...", GetJoinAction(matchmakingState), "", IsActionEnabled: false, MatchmakingStatusTone.Pending), 
			MatchmakingPhase.InMatch => new MatchmakingStatus("", MatchmakingAction.None), 
			_ => GetIdleStatus(matchmakingState), 
		};
	}

	public void PaintAction(UniversalButton button)
	{
		button.SetEnabled(IsActionEnabled);
		button.LabelText = ActionText;
		button.ButtonStyle = ((Action != MatchmakingAction.Stop) ? UniversalButtonStyle.Primary : UniversalButtonStyle.Default);
	}

	public void RequestAction()
	{
		if (IsActionEnabled)
		{
			switch (Action)
			{
			case MatchmakingAction.Start:
				EventManager.Trigger(new MatchmakingStartRequested(BackendManager.SelectedMatchmakingPoolIds.ToArray()));
				break;
			case MatchmakingAction.Stop:
				EventManager.Trigger<MatchmakingStopRequested>();
				break;
			case MatchmakingAction.Join:
			case MatchmakingAction.Reconnect:
				EventManager.Trigger<MatchJoinRequested>();
				break;
			}
		}
	}

	private static MatchmakingStatus GetIdleStatus(MatchmakingState state)
	{
		return state.StartBlock switch
		{
			MatchmakingStartBlock.Cooldown => GetBlockedStartStatus("COOLDOWN " + TimeUtils.FormatClock(state.Seconds)), 
			MatchmakingStartBlock.NotPartyLeader => GetBlockedStartStatus("WAITING FOR LEADER"), 
			_ => new MatchmakingStatus("", MatchmakingAction.Start, "", state.CanStart), 
		};
	}

	private static MatchmakingStatus GetBlockedStartStatus(string blockedActionText)
	{
		return new MatchmakingStatus("", MatchmakingAction.Start, "", IsActionEnabled: false, MatchmakingStatusTone.None, IsPulsing: false, blockedActionText);
	}

	private static MatchmakingStatus GetMatchFoundStatus(MatchmakingState state, string detail, bool isJoinEnabled = true, bool isPulsing = false)
	{
		return new MatchmakingStatus("MATCH FOUND", GetJoinAction(state), detail, isJoinEnabled, MatchmakingStatusTone.Success, isPulsing);
	}

	private static MatchmakingAction GetJoinAction(MatchmakingState state)
	{
		if (!state.IsReconnect)
		{
			return MatchmakingAction.Join;
		}
		return MatchmakingAction.Reconnect;
	}

	private static string GetQueueStatusText(string queueStatus)
	{
		return queueStatus switch
		{
			"NoRttMap" => "LOCATING NEARBY SERVERS...", 
			"NoBalance" => "BALANCING TEAMS...", 
			"NoServer" => "WAITING FOR A SERVER...", 
			_ => "SEARCHING FOR PLAYERS...", 
		};
	}
}
