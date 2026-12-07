using System.Text.Json.Serialization;

public class Disconnection
{
	public const string CodePropertyName = "disconnectionCode";

	[JsonPropertyName("disconnectionCode")]
	public DisconnectionCode code { get; set; }

	public string message { get; set; }
}
