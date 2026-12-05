using UnityEngine.UIElements;

public class UITraining : UIView
{
	private VisualElement training;

	private Button tutorialButton;

	private Button practiceButton;

	protected override bool ShouldBeVisible => GlobalStateManager.UINavigation.Screen == UIScreen.Training;

	protected override void Initialize()
	{
		training = base.View.Query<VisualElement>("Training");
		UIUtils.BindCloseButton(base.View, OnClickClose);
		tutorialButton = training.Q("TutorialPlayTile").Q<Button>();
		tutorialButton.clicked += OnClickTutorial;
		practiceButton = training.Q("PracticePlayTile").Q<Button>();
		practiceButton.clicked += OnClickPractice;
	}

	private void OnClickClose()
	{
		EventManager.Trigger<TrainingClickClose>();
	}

	private void OnClickTutorial()
	{
		EventManager.Trigger<TutorialHostRequested>();
	}

	private void OnClickPractice()
	{
		EventManager.Trigger<PracticeHostRequested>();
	}
}
