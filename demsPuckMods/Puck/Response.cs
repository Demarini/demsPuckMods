using System.Text.Json.Serialization;

public abstract class Response
{
	public bool success { get; set; }

	[JsonIgnore]
	public bool IsUnanswered { get; private set; }

	[JsonIgnore]
	public bool IsRefused
	{
		get
		{
			if (!success)
			{
				return !IsUnanswered;
			}
			return false;
		}
	}

	public static TResponse CreateUnanswered<TResponse>(string reason) where TResponse : Response, new()
	{
		TResponse val = new TResponse();
		val.IsUnanswered = true;
		val.SetError(reason);
		return val;
	}

	protected abstract void SetError(string message);
}
public class Response<TSuccessData, TErrorData> : Response where TErrorData : BaseErrorResponseData, new()
{
	public TSuccessData data { get; set; }

	public TErrorData errorData { get; set; }

	protected override void SetError(string message)
	{
		errorData = new TErrorData
		{
			message = message
		};
	}
}
