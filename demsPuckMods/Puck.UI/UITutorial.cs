using System;
using System.Collections.Generic;
using System.IO;
using UI;
using UnityEngine.UIElements;

public class UITutorial : UIView
{
	private const string CompletedTitle = "TUTORIAL";

	private const string CompletedHeadline = "Tutorial complete! Press {Pause} at any time to head back to the main menu";

	private const string LessonNumberFormat = "LESSON {0} / {1}";

	private const string StepCheckFlashClass = "flash";

	private const int MinimumStepsForDots = 2;

	private const string PreviewClass = "preview";

	private static readonly string[] CompletedInfoLines = new string[1] { "Hold {Use} to open the prop wheel and spawn props" };

	private Window card;

	private UITransitionPlayer cardTransitionPlayer;

	private TutorialStep shownStep;

	private bool isSwappingStep;

	private ControlText headlineText;

	private VisualElement stepCheck;

	private VisualElement detailsContainer;

	private ChoiceBar choiceBar;

	private VisualElement sliderContainer;

	private Slider slider;

	private VisualElement infoContainer;

	private VisualElement clipsContainer;

	private ProgressBar progressBar;

	private ProgressSegments progressSegments;

	private StepDots stepDots;

	private Button skipLessonButton;

	private VisualElement continuePrompt;

	private HoldPrompt continueHold;

	private IndexedElementList<ControlText> detailRows;

	private IndexedElementList<InfoRow> infoRows;

	private KeyedElementList<string, VideoClip> clips;

	private readonly InputHold continueClickHold = new InputHold(1.25f, 0.25f);

	private readonly InputRepeat adjustRepeat = new InputRepeat(0.4f, 0.05f);

	public override bool BlocksGameInput
	{
		get
		{
			if (!base.BlocksGameInput)
			{
				if (base.IsVisible)
				{
					return IsPreviewShown;
				}
				return false;
			}
			return true;
		}
	}

	public override bool ClaimsClick
	{
		get
		{
			if (!base.ClaimsClick)
			{
				if (base.IsVisible)
				{
					return CanContinue;
				}
				return false;
			}
			return true;
		}
	}

	private static TutorialObjective Objective => TutorialLessonCatalog.GetObjective(GlobalStateManager.TutorialProgress);

	private static IReadOnlyList<string> DetailLines
	{
		get
		{
			if (Objective == null)
			{
				return Array.Empty<string>();
			}
			return Objective.Details;
		}
	}

	private static IReadOnlyList<string> InfoLines
	{
		get
		{
			if (Objective == null)
			{
				return CompletedInfoLines;
			}
			return Objective.Tips;
		}
	}

	private static bool IsPreviewShown
	{
		get
		{
			if (GlobalStateManager.UINavigation.Screen == UIScreen.None)
			{
				return Objective?.IsPreview ?? false;
			}
			return false;
		}
	}

	private static bool CanContinue
	{
		get
		{
			if (GlobalStateManager.TutorialProgress.Status == TutorialStatus.AwaitingContinue)
			{
				return !GlobalStateManager.UIState.IsMouseRequired;
			}
			return false;
		}
	}

	protected override bool ShouldBeVisible
	{
		get
		{
			bool flag = GlobalStateManager.UIPhase == UIPhase.Playing && GlobalStateManager.Server.IsTutorial;
			if (flag)
			{
				UIScreen screen = GlobalStateManager.UINavigation.Screen;
				bool flag2 = ((screen == UIScreen.None || screen == UIScreen.PauseMenu) ? true : false);
				flag = flag2;
			}
			if (flag && UIView.LocalPlayerPhase == PlayerPhase.Play)
			{
				return GlobalStateManager.TutorialProgress.IsStarted;
			}
			return false;
		}
	}

	protected override UITransition ShowTransition => FadeTransition.Window;

	public override void Awake()
	{
		base.Awake();
		Subscribe<TutorialProgressChanged>(OnTutorialProgressChanged);
		Subscribe<UINavigationChanged>(OnUINavigationChanged);
		Subscribe<SettingChanged>(OnSettingChanged);
		Subscribe<TutorialStepCompleted>(OnTutorialStepCompleted);
		Subscribe<TutorialGoalReached>(OnTutorialGoalReached);
	}

	public override void OnDestroy()
	{
		cardTransitionPlayer?.Kill();
		base.OnDestroy();
	}

	protected override void Initialize()
	{
		card = base.View.Q<Window>("Tutorial");
		cardTransitionPlayer?.Kill();
		cardTransitionPlayer = new UITransitionPlayer(card);
		headlineText = card.Q<ControlText>("TutorialHeadlineText");
		stepCheck = card.Q("TutorialStepCheck");
		detailsContainer = card.Q("TutorialDetails");
		choiceBar = card.Q<ChoiceBar>("TutorialChoices");
		sliderContainer = card.Q("TutorialSlider");
		slider = sliderContainer.Q<Slider>();
		infoContainer = card.Q("TutorialInfo");
		clipsContainer = card.Q("TutorialClips");
		progressBar = card.Q<ProgressBar>("TutorialProgressBar");
		progressSegments = card.Q<ProgressSegments>("TutorialProgressSegments");
		stepDots = card.Q<StepDots>("TutorialSteps");
		skipLessonButton = card.Q<Button>("TutorialSkipLessonButton");
		skipLessonButton.clicked += OnClickSkipLesson;
		continuePrompt = base.View.Q("TutorialContinuePrompt");
		continueHold = continuePrompt.Q<HoldPrompt>();
		UIUtils.SetDisplayOnly(sliderContainer);
		detailsContainer.Clear();
		infoContainer.Clear();
		clipsContainer.Clear();
		detailRows = new IndexedElementList<ControlText>(detailsContainer, (int index) => new ControlText(), (ControlText row) => row, delegate(int index, ControlText row)
		{
			row.Text = DetailLines[index];
		});
		infoRows = new IndexedElementList<InfoRow>(infoContainer, (int index) => new InfoRow(), (InfoRow row) => row, delegate(int index, InfoRow row)
		{
			row.Text = InfoLines[index];
		});
		clips = new KeyedElementList<string, VideoClip>(clipsContainer, (string clip) => new VideoClip
		{
			Path = Path.Combine("Tutorial", clip)
		}, (VideoClip element) => element);
	}

	protected override void HandleShown()
	{
		base.HandleShown();
		cardTransitionPlayer.ShowAtOnce(FadeTransition.Window);
		shownStep = GlobalStateManager.TutorialProgress.Step;
		isSwappingStep = false;
	}

	protected override void HandleHidden()
	{
		base.HandleHidden();
		continueClickHold.Reset();
		adjustRepeat.Reset();
		clips.Clear();
	}

	private void Update()
	{
		if (base.IsVisible)
		{
			UpdateContinueHold();
			UpdateAdjustRepeat();
		}
	}

	private void UpdateContinueHold()
	{
		bool flag = continueClickHold.Update(InputManager.ClickAction, CanContinue);
		continueHold.Progress = (flag ? 1f : continueClickHold.Progress);
		if (flag)
		{
			TutorialProgress tutorialProgress = GlobalStateManager.TutorialProgress;
			EventManager.Trigger(new TutorialContinueRequested(tutorialProgress.LessonIndex, tutorialProgress.ObjectiveIndex));
		}
	}

	private void UpdateAdjustRepeat()
	{
		bool canRepeat = TutorialLessonCatalog.GetOpenObjective(GlobalStateManager.TutorialProgress) != null && !GlobalStateManager.UIState.IsMouseRequired;
		int num = adjustRepeat.Update(InputManager.ArrowLeftAction, InputManager.ArrowRightAction, canRepeat);
		if (num != 0)
		{
			EventManager.Trigger(new TutorialStepAdjustRequested(num));
		}
	}

	protected override void Render()
	{
		if (isSwappingStep)
		{
			return;
		}
		TutorialProgress tutorialProgress = GlobalStateManager.TutorialProgress;
		if (tutorialProgress.Step != shownStep)
		{
			isSwappingStep = true;
			cardTransitionPlayer.Hide(FadeTransition.Window, OnStepFadedOut);
			return;
		}
		TutorialObjective objective = Objective;
		TutorialLesson lesson = TutorialLessonCatalog.GetLesson(tutorialProgress.LessonIndex);
		UIScreen screen = GlobalStateManager.UINavigation.Screen;
		bool flag = objective != null;
		TutorialStatus status = tutorialProgress.Status;
		bool flag2 = (uint)(status - 3) <= 1u;
		bool flag3 = flag2;
		bool flag4 = flag && objective.HasProgressBar && !objective.RequiresContinue;
		bool flag5 = flag4 && objective.GoalCount > 0;
		bool flag6 = flag && lesson.Objectives.Count >= 2;
		IReadOnlyList<string> detailLines = DetailLines;
		IReadOnlyList<string> infoLines = InfoLines;
		IReadOnlyList<string> readOnlyList2;
		if (!flag)
		{
			IReadOnlyList<string> readOnlyList = Array.Empty<string>();
			readOnlyList2 = readOnlyList;
		}
		else
		{
			readOnlyList2 = objective.Choices;
		}
		IReadOnlyList<string> readOnlyList3 = readOnlyList2;
		IReadOnlyList<string> readOnlyList4;
		if (!flag)
		{
			IReadOnlyList<string> readOnlyList = Array.Empty<string>();
			readOnlyList4 = readOnlyList;
		}
		else
		{
			readOnlyList4 = objective.Clips;
		}
		IReadOnlyList<string> readOnlyList5 = readOnlyList4;
		card.EnableInClassList("preview", IsPreviewShown);
		stepCheck.EnableInClassList("flash", flag3);
		card.Title = (flag ? lesson.Title : "TUTORIAL");
		headlineText.Text = (flag ? objective.Instruction : "Tutorial complete! Press {Pause} at any time to head back to the main menu");
		card.Detail = (flag ? $"LESSON {tutorialProgress.LessonIndex + 1} / {TutorialLessonCatalog.Lessons.Count}" : string.Empty);
		UIUtils.SetShown(detailsContainer, detailLines.Count > 0);
		detailRows.Reconcile(detailLines.Count);
		choiceBar.SetChoices(readOnlyList3);
		choiceBar.ChosenIndex = (flag ? objective.ChosenChoice : (-1));
		UIUtils.SetShown(choiceBar, readOnlyList3.Count > 0);
		PaintSlider(objective);
		UIUtils.SetShown(infoContainer, infoLines.Count > 0);
		infoRows.Reconcile(infoLines.Count);
		UIUtils.SetShown(clipsContainer, readOnlyList5.Count > 0);
		clips.Reconcile(readOnlyList5);
		progressBar.value = (int)tutorialProgress.ObjectivePercent;
		UIUtils.SetShown(progressBar, flag4 && !flag5);
		progressSegments.Count = (flag5 ? objective.GoalCount : 0);
		progressSegments.FilledCount = tutorialProgress.ObjectiveStage;
		UIUtils.SetShown(progressSegments, flag5);
		stepDots.Count = (flag6 ? lesson.Objectives.Count : 0);
		stepDots.DoneCount = tutorialProgress.ObjectiveIndex + (flag3 ? 1 : 0);
		stepDots.CurrentIndex = (flag3 ? (-1) : tutorialProgress.ObjectiveIndex);
		UIUtils.SetShown(stepDots, flag6);
		UIUtils.SetShown(skipLessonButton, screen == UIScreen.PauseMenu && tutorialProgress.IsInLesson);
		UIUtils.SetShown(continuePrompt, tutorialProgress.Status == TutorialStatus.AwaitingContinue && screen == UIScreen.None);
	}

	private void PaintSlider(TutorialObjective objective)
	{
		if (objective == null || !objective.TryGetSlider(out var lowValue, out var highValue, out var value))
		{
			UIUtils.SetShown(sliderContainer, isShown: false);
			return;
		}
		UIUtils.SetShown(sliderContainer, isShown: true);
		slider.lowValue = lowValue;
		slider.highValue = highValue;
		slider.SetValueWithoutNotify(value);
	}

	private void OnStepFadedOut()
	{
		isSwappingStep = false;
		shownStep = GlobalStateManager.TutorialProgress.Step;
		cardTransitionPlayer.Show(FadeTransition.Window);
		MarkDirty();
	}

	private void OnClickSkipLesson()
	{
		EventManager.Trigger<TutorialLessonSkipRequested>();
	}

	private void OnTutorialProgressChanged(TutorialProgressChanged message)
	{
		MarkDirty();
	}

	private void OnUINavigationChanged(UINavigationChanged message)
	{
		MarkDirty();
	}

	private void OnSettingChanged(SettingChanged message)
	{
		MarkDirty();
	}

	private void OnTutorialStepCompleted(TutorialStepCompleted message)
	{
		EventManager.Trigger(new UISoundPlayRequested(UISound.Success));
	}

	private void OnTutorialGoalReached(TutorialGoalReached message)
	{
		EventManager.Trigger(new UISoundPlayRequested(UISound.Success));
	}
}
