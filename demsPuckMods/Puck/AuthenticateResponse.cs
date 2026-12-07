using System.Text.Json.Serialization;

public abstract class AuthenticateResponse : EmptyResponse
{
	[JsonIgnore]
	public bool IsGameOutdated
	{
		get
		{
			if (base.IsRefused)
			{
				return base.errorData?.message == "Game outdated";
			}
			return false;
		}
	}
}
