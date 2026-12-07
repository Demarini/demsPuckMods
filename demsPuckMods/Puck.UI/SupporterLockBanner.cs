using UI;
using UnityEngine.UIElements;

public class SupporterLockBanner
{
	private const string SupporterText = "Thanks for being a supporter!";

	private const string LockedDetailText = "Link your Patreon account in Settings to unlock them";

	private readonly string lockedText;

	private readonly VisualElement root;

	private readonly Label headlineLabel;

	private readonly Label detailLabel;

	private readonly VisualElement linkButtonContainer;

	public SupporterLockBanner(VisualElement template, string lockedText)
	{
		this.lockedText = lockedText;
		root = template.Q("SupporterLockBanner");
		headlineLabel = root.Q<Label>("HeadlineLabel");
		detailLabel = root.Q<Label>("DetailLabel");
		detailLabel.text = "Link your Patreon account in Settings to unlock them";
		linkButtonContainer = root.Q("LinkUniversalButtonContainer");
		linkButtonContainer.Q<UniversalButton>().clicked += OnClickLink;
	}

	public void Paint()
	{
		bool flag = PlayerUtils.IsSupporter(GlobalStateManager.PlayerState.PlayerData?.supporterLevel ?? 0);
		root.EnableInClassList("supporter", flag);
		headlineLabel.text = (flag ? "Thanks for being a supporter!" : lockedText);
		UIUtils.SetShown(detailLabel, !flag);
		UIUtils.SetShown(linkButtonContainer, !flag);
	}

	private static void OnClickLink()
	{
		EventManager.Trigger<PatreonLinkShowRequested>();
	}
}
