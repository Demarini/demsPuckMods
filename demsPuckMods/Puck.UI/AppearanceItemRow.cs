using System;
using System.Globalization;
using UI;
using Unity.Scripting.LifecycleManagement;
using UnityEngine.UIElements;

public class AppearanceItemRow
{
	private const double CentsPerDollar = 100.0;

	private const double WholePercent = 100.0;

	[NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("AppearanceItemRow");

	private readonly Button purchaseButton;

	private readonly VisualElement offerDetails;

	private readonly VisualElement discount;

	private readonly Badge discountBadge;

	private readonly Label originalPriceLabel;

	private readonly Label countdownLabel;

	private readonly VisualElement lockedLevel;

	private readonly Label supporterLevelLabel;

	private readonly Label supporterNoteLabel;

	private string paintedName;

	public RadioButton Root { get; }

	public AppearanceItemRow(VisualTreeAsset asset, int itemId, Action clicked, Action purchaseClicked)
	{
		Root = asset.Instantiate().Q<RadioButton>("AppearanceItemRadioButton");
		Root.userData = itemId;
		Root.RegisterCallback<ClickEvent>(delegate
		{
			clicked();
		});
		PlaceOverlayBeforeInput();
		purchaseButton = Root.Q<Button>("PurchaseButton");
		purchaseButton.RegisterCallback<ClickEvent>(delegate
		{
			purchaseClicked();
		});
		offerDetails = Root.Q("Offer");
		discount = offerDetails.Q("Discount");
		discountBadge = discount.Q<Badge>("DiscountBadge");
		originalPriceLabel = discount.Q<Label>("OriginalPriceLabel");
		countdownLabel = offerDetails.Q<Label>("CountdownLabel");
		lockedLevel = Root.Q("LockedLevel");
		supporterLevelLabel = lockedLevel.Q<Label>("LevelLabel");
		supporterNoteLabel = Root.Q<Label>("SupporterNoteLabel");
		ClearPlaceholders();
	}

	public static string FormatPrice(long cents)
	{
		return "$" + ((double)cents / 100.0).ToString("F2", CultureInfo.InvariantCulture);
	}

	public void Paint(Item item, bool isShown, double now)
	{
		bool isOwned = item.IsOwned;
		if (item.name != paintedName)
		{
			paintedName = item.name;
			Root.label = item.name.ToUpper();
		}
		Root.EnableInClassList("owned", isOwned);
		UIUtils.SetShown(Root, isShown);
		ShopOffer shopOffer = (isOwned ? null : ItemManager.GetBuyOffer(item));
		PaintShop(shopOffer, now);
		PaintSupporterLevel(item, isOwned, shopOffer != null);
	}

	private void PlaceOverlayBeforeInput()
	{
		VisualElement visualElement = Root.Q("Overlay");
		if (visualElement == null || Root.labelElement == null)
		{
			Logger.Error("Appearance item row has no overlay or label, leaving its shop details after the toggle");
			return;
		}
		visualElement.RemoveFromHierarchy();
		Root.hierarchy.Insert(Root.hierarchy.IndexOf(Root.labelElement) + 1, visualElement);
	}

	private void ClearPlaceholders()
	{
		purchaseButton.text = string.Empty;
		discountBadge.text = string.Empty;
		originalPriceLabel.text = string.Empty;
		countdownLabel.text = string.Empty;
		supporterLevelLabel.text = string.Empty;
		supporterNoteLabel.text = string.Empty;
	}

	private void PaintShop(ShopOffer offer, double now)
	{
		bool flag = offer?.IsDiscounted ?? false;
		double? num = ((offer == null) ? ((double?)null) : GetCountdownEndsAt(offer));
		UIUtils.SetShown(purchaseButton, offer != null);
		UIUtils.SetShown(offerDetails, flag || num.HasValue);
		UIUtils.SetShown(discount, flag);
		UIUtils.SetShown(countdownLabel, num.HasValue);
		if (offer != null)
		{
			purchaseButton.text = "BUY " + FormatPrice(offer.price);
			if (flag)
			{
				discountBadge.text = $"-{GetDiscountPercent(offer)}%";
				originalPriceLabel.text = "<s>" + FormatPrice(offer.originalPrice) + "</s>";
			}
			if (num.HasValue)
			{
				double valueOrDefault = num.GetValueOrDefault();
				countdownLabel.text = FormatCountdown(valueOrDefault, now);
			}
		}
	}

	private void PaintSupporterLevel(Item item, bool isOwned, bool isForSale)
	{
		int? num = (isOwned ? ((int?)null) : ItemManager.GetAccessSupporterLevel(item.id));
		bool hasValue = num.HasValue;
		bool flag = hasValue && !isForSale;
		bool isShown = hasValue && isForSale;
		UIUtils.SetShown(lockedLevel, flag);
		UIUtils.SetShown(supporterNoteLabel, isShown);
		if (hasValue)
		{
			string text = PlayerUtils.GetSupporterLevelName(num.Value).ToUpper();
			if (flag)
			{
				supporterLevelLabel.text = text;
			}
			else
			{
				supporterNoteLabel.text = "FREE FOR " + text;
			}
		}
	}

	private static double? GetCountdownEndsAt(ShopOffer offer)
	{
		double? endsAt = offer.endsAt;
		if (endsAt.HasValue)
		{
			double valueOrDefault = endsAt.GetValueOrDefault();
			endsAt = offer.discountEndsAt;
			if (endsAt.HasValue)
			{
				double valueOrDefault2 = endsAt.GetValueOrDefault();
				return Math.Min(valueOrDefault, valueOrDefault2);
			}
		}
		return offer.endsAt ?? offer.discountEndsAt;
	}

	private static long GetDiscountPercent(ShopOffer offer)
	{
		return (long)Math.Round((double)(offer.originalPrice - offer.price) * 100.0 / (double)offer.originalPrice, MidpointRounding.AwayFromZero);
	}

	private static string FormatCountdown(double endsAt, double now)
	{
		return TimeUtils.HumanizeCountdown(TimeSpan.FromMilliseconds(Math.Max(0.0, endsAt - now)));
	}
}
