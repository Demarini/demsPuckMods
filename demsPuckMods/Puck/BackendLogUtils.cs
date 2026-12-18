using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using Unity.Scripting.LifecycleManagement;

public static class BackendLogUtils
{
	[NoAutoStaticsCleanup]
	private static readonly JsonWriterOptions WriterOptions = new JsonWriterOptions
	{
		Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
	};

	public static string Redact(string json)
	{
		if (string.IsNullOrEmpty(json))
		{
			return json;
		}
		try
		{
			using JsonDocument jsonDocument = JsonDocument.Parse(json);
			return Redact(jsonDocument.RootElement);
		}
		catch (JsonException)
		{
			return json;
		}
	}

	public static string Redact(JsonElement element)
	{
		using MemoryStream memoryStream = new MemoryStream();
		using (Utf8JsonWriter writer = new Utf8JsonWriter(memoryStream, WriterOptions))
		{
			WriteRedacted(writer, element);
		}
		return Encoding.UTF8.GetString(memoryStream.ToArray());
	}

	private static void WriteRedacted(Utf8JsonWriter writer, JsonElement element)
	{
		switch (element.ValueKind)
		{
		case JsonValueKind.Object:
			writer.WriteStartObject();
			foreach (JsonProperty item in element.EnumerateObject())
			{
				writer.WritePropertyName(item.Name);
				if (IsRedactedKey(item.Name) && item.Value.ValueKind == JsonValueKind.String)
				{
					writer.WriteStringValue("[redacted]");
				}
				else
				{
					WriteRedacted(writer, item.Value);
				}
			}
			writer.WriteEndObject();
			break;
		case JsonValueKind.Array:
			writer.WriteStartArray();
			foreach (JsonElement item2 in element.EnumerateArray())
			{
				WriteRedacted(writer, item2);
			}
			writer.WriteEndArray();
			break;
		default:
			element.WriteTo(writer);
			break;
		}
	}

	private static bool IsRedactedKey(string key)
	{
		return BackendConstants.LOG_REDACTED_KEYS.Any((string redactedKey) => string.Equals(redactedKey, key, StringComparison.OrdinalIgnoreCase));
	}
}
