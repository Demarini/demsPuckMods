using UI;
using UnityEngine.UIElements;

public class PatreonLinkPanel
{
	private const string LinkLabel = "LINK PATREON";

	private const string RetryLabel = "RETRY";

	private readonly VisualElement root;

	private readonly VisualElement icon;

	private readonly VisualElement spinner;

	private readonly Label headlineLabel;

	private readonly Label detailLabel;

	private readonly VisualElement linkButtonContainer;

	private readonly VisualElement cancelButtonContainer;

	private readonly VisualElement pledgeButtonContainer;

	private readonly VisualElement unlinkButtonContainer;

	private readonly UniversalButton linkButton;

	private readonly UniversalButton unlinkButton;

	public PatreonLinkPanel(VisualElement template)
	{
		root = template.Q("PatreonLinkPanel");
		icon = root.Q("Icon");
		spinner = root.Q("Spinner");
		headlineLabel = root.Q<Label>("HeadlineLabel");
		detailLabel = root.Q<Label>("DetailLabel");
		linkButtonContainer = root.Q("LinkUniversalButtonContainer");
		linkButton = linkButtonContainer.Q<UniversalButton>();
		linkButton.clicked += OnClickLink;
		cancelButtonContainer = root.Q("CancelUniversalButtonContainer");
		cancelButtonContainer.Q<UniversalButton>().clicked += OnClickCancel;
		pledgeButtonContainer = root.Q("PledgeUniversalButtonContainer");
		pledgeButtonContainer.Q<UniversalButton>().clicked += OnClickPledge;
		unlinkButtonContainer = root.Q("UnlinkUniversalButtonContainer");
		unlinkButton = unlinkButtonContainer.Q<UniversalButton>();
		unlinkButton.clicked += OnClickUnlink;
	}

	public void Paint()
	{
		PlayerData playerData = GlobalStateManager.PlayerState.PlayerData;
		PlayerPatreonLinkData playerPatreonLinkData = playerData?.patreonLink;
		PatreonLinkPhase patreonLinkPhase = GlobalStateManager.PatreonLinkPhase;
		bool flag = playerPatreonLinkData != null;
		bool flag2 = PatreonLinkUtils.IsLinking(patreonLinkPhase);
		bool flag3 = flag && PlayerUtils.IsSupporter(playerPatreonLinkData.supporterLevel);
		root.EnableInClassList("supporter", flag3);
		UIUtils.SetShown(icon, !flag2);
		UIUtils.SetShown(spinner, flag2);
		(headlineLabel.text, detailLabel.text) = GetText(playerPatreonLinkData, flag2, flag3);
		linkButton.LabelText = (flag2 ? "RETRY" : "LINK PATREON");
		UIUtils.SetShown(linkButtonContainer, !flag);
		UIUtils.SetShown(cancelButtonContainer, flag2);
		UIUtils.SetShown(pledgeButtonContainer, flag && !flag3);
		UIUtils.SetShown(unlinkButtonContainer, flag);
		linkButton.SetEnabled(playerData != null && patreonLinkPhase != PatreonLinkPhase.Starting);
		unlinkButton.SetEnabled(patreonLinkPhase != PatreonLinkPhase.Unlinking);
	}

	private static (string Headline, string Detail) GetText(PlayerPatreonLinkData patreonLink, bool isWaiting, bool hasTier)
	{
		if (isWaiting)
		{
			return (Headline: "Finish linking in your browser", Detail: "Approve Puck on Patreon, then come back here");
		}
		if (patreonLink == null)
		{
			return (Headline: "Link Patreon to get your supporter perks", Detail: "Perks follow your pledge and end when it does");
		}
		if (!hasTier)
		{
			return (Headline: "No active Patreon tier", Detail: "Your account is linked. Pledge to a tier to get supporter perks.");
		}
		return (Headline: PlayerUtils.GetSupporterLevelName(patreonLink.supporterLevel) + " tier supporter", Detail: "Patreon linked " + TimeUtils.HumanizeRelativeTime(TimeUtils.GetTime(patreonLink.linkedAt)));
	}

	private static void OnClickLink()
	{
		EventManager.Trigger<PatreonLinkStartRequested>();
	}

	private static void OnClickCancel()
	{
		EventManager.Trigger<PatreonLinkCancelRequested>();
	}

	private static void OnClickPledge()
	{
		EventManager.Trigger<PatreonOpenRequested>();
	}

	private static void OnClickUnlink()
	{
		EventManager.Trigger<PatreonLinkPanelClickUnlink>();
	}
}
