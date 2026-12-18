using UI;
using UnityEngine.UIElements;

public class SupporterLockBanner
{
	private const string SupporterText = "Thanks for being a supporter!";

	private readonly VisualElement root;

	private readonly Label headlineLabel;

	private readonly Label detailLabel;

	private readonly VisualElement linkButtonContainer;

	private readonly VisualElement pledgeButtonContainer;

	public string LockedText { get; set; }

	public int RequiredSupporterLevel { get; set; }

	public bool IsOffer { get; set; }

	public bool IsUnlocked => (GlobalStateManager.PlayerState.PlayerData?.supporterLevel ?? 0) >= RequiredSupporterLevel;

	public SupporterLockBanner(VisualElement template, string lockedText, int requiredSupporterLevel)
	{
		LockedText = lockedText;
		RequiredSupporterLevel = requiredSupporterLevel;
		root = template.Q("SupporterLockBanner");
		headlineLabel = root.Q<Label>("HeadlineLabel");
		detailLabel = root.Q<Label>("DetailLabel");
		linkButtonContainer = root.Q("LinkUniversalButtonContainer");
		linkButtonContainer.Q<UniversalButton>().clicked += OnClickLink;
		pledgeButtonContainer = root.Q("PledgeUniversalButtonContainer");
		pledgeButtonContainer.Q<UniversalButton>().clicked += OnClickPledge;
	}

	public void Paint()
	{
		bool isUnlocked = IsUnlocked;
		bool flag = GlobalStateManager.PlayerState.PlayerData?.patreonLink != null;
		root.EnableInClassList("supporter", isUnlocked);
		root.EnableInClassList("offer", IsOffer && !isUnlocked);
		headlineLabel.text = (isUnlocked ? "Thanks for being a supporter!" : LockedText);
		detailLabel.text = GetDetailText(flag);
		UIUtils.SetShown(detailLabel, !isUnlocked);
		UIUtils.SetShown(linkButtonContainer, !isUnlocked && !flag);
		UIUtils.SetShown(pledgeButtonContainer, !isUnlocked && flag);
	}

	private string GetDetailText(bool isLinked)
	{
		string supporterLevelName = PlayerUtils.GetSupporterLevelName(RequiredSupporterLevel);
		if (!isLinked)
		{
			return "Pledge " + supporterLevelName + " tier or higher on Patreon, then link your account in Settings";
		}
		return "Your linked Patreon account needs a " + supporterLevelName + " tier pledge or higher";
	}

	private static void OnClickLink()
	{
		EventManager.Trigger<PatreonLinkShowRequested>();
	}

	private static void OnClickPledge()
	{
		EventManager.Trigger<PatreonOpenRequested>();
	}
}
