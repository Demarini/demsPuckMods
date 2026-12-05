using UI;
using UnityEngine.UIElements;

public class UIMatchmaking : UIView
{
	private VisualElement status;

	private Pulse glowPulse;

	private Label statusLabel;

	private Label detailLabel;

	private VisualElement actionButtonContainer;

	private UniversalButton actionButton;

	public override void Awake()
	{
		base.Awake();
		Subscribe<UIPhaseChanged>(OnUIPhaseChanged);
		Subscribe<UINavigationChanged>(OnUINavigationChanged);
		Subscribe<MatchmakingStateChanged>(OnMatchmakingStateChanged);
	}

	protected override void Initialize()
	{
		status = base.View.Query<VisualElement>("Status");
		glowPulse = new Pulse();
		status.Q("Glow").AddManipulator(glowPulse);
		statusLabel = status.Query<Label>("StatusLabel");
		detailLabel = status.Query<Label>("DetailLabel");
		actionButtonContainer = status.Query<VisualElement>("ActionUniversalButtonContainer");
		actionButton = actionButtonContainer.Q<UniversalButton>();
		actionButton.clicked += OnClickAction;
	}

	protected override void Render()
	{
		MatchmakingStatus current = MatchmakingStatus.GetCurrent();
		glowPulse.SetPulsing(current.IsPulsing);
		UIUtils.SetShown(status, current.IsOngoing);
		if (current.IsOngoing)
		{
			bool flag = GlobalStateManager.UINavigation.Screen == UIScreen.PauseMenu && current.IsActionOfferedOutsideCompetitive;
			status.EnableInClassList("bottom", UIFooter.IsShownInPhase(GlobalStateManager.UIPhase));
			status.EnableInClassList("pending", current.Tone == MatchmakingStatusTone.Pending);
			status.EnableInClassList("success", current.Tone == MatchmakingStatusTone.Success);
			status.EnableInClassList("failure", current.Tone == MatchmakingStatusTone.Failure);
			statusLabel.text = current.Text;
			detailLabel.text = current.Detail;
			UIUtils.SetShown(detailLabel, !string.IsNullOrEmpty(current.Detail));
			UIUtils.SetShown(actionButtonContainer, flag);
			if (flag)
			{
				current.PaintAction(actionButton);
			}
		}
	}

	private static bool IsWaitingForMatch(MatchmakingPhase phase)
	{
		if (phase != MatchmakingPhase.Idle)
		{
			return phase == MatchmakingPhase.Searching;
		}
		return true;
	}

	private static bool IsMatchOffered(MatchmakingPhase phase)
	{
		if ((uint)(phase - 2) <= 3u)
		{
			return true;
		}
		return false;
	}

	private static bool IsJoinCountdown(MatchmakingPhase phase)
	{
		if (phase != MatchmakingPhase.AutoJoining)
		{
			return phase == MatchmakingPhase.AwaitingJoin;
		}
		return true;
	}

	private void OnUIPhaseChanged(UIPhaseChanged message)
	{
		MarkDirty();
	}

	private void OnUINavigationChanged(UINavigationChanged message)
	{
		MarkDirty();
	}

	private void OnMatchmakingStateChanged(MatchmakingStateChanged message)
	{
		MarkDirty();
		MatchmakingState oldMatchmakingState = message.OldMatchmakingState;
		MatchmakingState newMatchmakingState = message.NewMatchmakingState;
		bool flag = newMatchmakingState.IsJoinWindowClosing && newMatchmakingState.Seconds != oldMatchmakingState.Seconds;
		bool num = IsMatchOffered(newMatchmakingState.Phase) && IsWaitingForMatch(oldMatchmakingState.Phase);
		bool num2 = IsJoinCountdown(newMatchmakingState.Phase) && newMatchmakingState.Phase == oldMatchmakingState.Phase && newMatchmakingState.Seconds != oldMatchmakingState.Seconds;
		bool flag2 = newMatchmakingState.IsJoinWindowClosing && !oldMatchmakingState.IsJoinWindowClosing;
		if (flag)
		{
			glowPulse.Beat();
		}
		if (num2)
		{
			EventManager.Trigger(new UISoundPlayRequested(UISound.Tick));
		}
		if (num || flag2)
		{
			EventManager.Trigger(new UISoundPlayRequested(UISound.Whoosh));
		}
	}

	private void OnClickAction()
	{
		MatchmakingStatus.GetCurrent().RequestAction();
	}
}
