using System.Text.Json.Serialization;

public class PlayerStartTransactionResponse : EmptyResponse
{
	[JsonIgnore]
	public bool IsOfferNotFound
	{
		get
		{
			if (base.IsRefused)
			{
				return base.errorData?.message == "Offer not found";
			}
			return false;
		}
	}

	[JsonIgnore]
	public bool IsOfferNotForSale
	{
		get
		{
			if (base.IsRefused)
			{
				return base.errorData?.message == "Offer not for sale";
			}
			return false;
		}
	}

	[JsonIgnore]
	public bool IsSupporterLevelTooLow
	{
		get
		{
			if (base.IsRefused)
			{
				return base.errorData?.message == "Supporter level too low";
			}
			return false;
		}
	}

	[JsonIgnore]
	public bool IsOfferLimitReached
	{
		get
		{
			if (base.IsRefused)
			{
				return base.errorData?.message == "Offer limit reached";
			}
			return false;
		}
	}
}
