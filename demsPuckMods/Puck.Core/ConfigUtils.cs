using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using Unity.Scripting.LifecycleManagement;

public static class ConfigUtils
{
	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("ConfigUtils");

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
	{
		WriteIndented = true,
		Converters = { (JsonConverter)new JsonStringEnumConverter() }
	};

	public static T LoadConfigFromFile<T>(string filePath, bool createIfNotExists = true, bool saveMissingFields = true) where T : class, new()
	{
		if (string.IsNullOrEmpty(filePath))
		{
			return null;
		}
		if (!File.Exists(filePath) && createIfNotExists)
		{
			SaveConfigToFile(filePath, new T());
		}
		if (!TryReadFile(filePath, out var contents))
		{
			return null;
		}
		if (!TryDeserialize<T>(contents, filePath, out var result))
		{
			return null;
		}
		JsonObject completedJson;
		List<string> missingFields;
		T result2 = CompleteWithDefaults(result, contents, filePath, out completedJson, out missingFields);
		if (saveMissingFields && missingFields.Count > 0)
		{
			SaveMissingFields(filePath, completedJson, missingFields);
		}
		return result2;
	}

	public static T LoadConfigFromSerializedString<T>(string serializedString, string source = "serialized string") where T : class, new()
	{
		if (string.IsNullOrEmpty(serializedString))
		{
			return null;
		}
		if (!TryDeserialize<T>(serializedString, source, out var result))
		{
			return null;
		}
		JsonObject completedJson;
		List<string> missingFields;
		return CompleteWithDefaults(result, serializedString, source, out completedJson, out missingFields);
	}

	public static bool TryLoadFromFile<T>(string filePath, out T result)
	{
		result = default(T);
		if (!TryReadFile(filePath, out var contents))
		{
			return false;
		}
		return TryDeserialize<T>(contents, filePath, out result);
	}

	private static bool TryDeserialize<T>(string serializedString, string source, out T result)
	{
		result = default(T);
		try
		{
			result = JsonSerializer.Deserialize<T>(serializedString, JsonOptions);
			return true;
		}
		catch (JsonException exception)
		{
			Logger.Error("Malformed JSON in " + source + ": " + DescribeJsonError(exception));
			return false;
		}
		catch (Exception ex)
		{
			Logger.Error("Error loading config from " + source + ": " + ex.Message);
			return false;
		}
	}

	private static T CompleteWithDefaults<T>(T config, string serializedConfig, string source, out JsonObject completedJson, out List<string> missingFields) where T : class, new()
	{
		completedJson = null;
		missingFields = new List<string>();
		if (config == null)
		{
			return null;
		}
		try
		{
			if (!(JsonNode.Parse(serializedConfig) is JsonObject jsonObject))
			{
				return config;
			}
			JsonObject defaultJson = JsonSerializer.SerializeToNode(new T(), JsonOptions).AsObject();
			List<string> list = new List<string>();
			AddMissingFields(jsonObject, defaultJson, "", list);
			if (list.Count == 0)
			{
				return config;
			}
			T? result = jsonObject.Deserialize<T>(JsonOptions);
			completedJson = jsonObject;
			missingFields = list;
			return result;
		}
		catch (Exception ex)
		{
			Logger.Warning("Could not fill missing fields of " + source + " with their defaults: " + ex.Message);
			return config;
		}
	}

	private static void AddMissingFields(JsonObject json, JsonObject defaultJson, string path, List<string> addedFields)
	{
		foreach (KeyValuePair<string, JsonNode> item in defaultJson)
		{
			string text = (string.IsNullOrEmpty(path) ? item.Key : (path + "." + item.Key));
			if (!json.TryGetPropertyValue(item.Key, out JsonNode jsonNode))
			{
				json[item.Key] = item.Value?.DeepClone();
				addedFields.Add(text);
			}
			else if (jsonNode is JsonObject json2 && item.Value is JsonObject defaultJson2)
			{
				AddMissingFields(json2, defaultJson2, text, addedFields);
			}
		}
	}

	private static void SaveMissingFields(string filePath, JsonObject completedJson, List<string> missingFields)
	{
		string text = string.Join(", ", missingFields);
		try
		{
			File.WriteAllText(filePath, completedJson.ToJsonString(JsonOptions));
			Logger.Info("Added missing fields to config file " + filePath + " with their defaults (" + text + ")");
		}
		catch (Exception ex)
		{
			Logger.Warning("Could not add missing fields to config file " + filePath + ", using their defaults (" + text + "): " + ex.Message);
		}
	}

	private static bool TryReadFile(string filePath, out string contents)
	{
		contents = null;
		try
		{
			contents = File.ReadAllText(filePath);
			return true;
		}
		catch (Exception ex)
		{
			Logger.Error("Could not read config file " + filePath + ": " + ex.Message);
			return false;
		}
	}

	private static string DescribeJsonError(JsonException exception)
	{
		string text = "";
		if (exception.LineNumber.HasValue)
		{
			text = $"line {exception.LineNumber + 1}";
			if (exception.BytePositionInLine.HasValue)
			{
				text += $", position {exception.BytePositionInLine + 1}";
			}
		}
		if (!string.IsNullOrEmpty(exception.Path) && exception.Path != "$")
		{
			text += (string.IsNullOrEmpty(text) ? ("at " + exception.Path) : (" (at " + exception.Path + ")"));
		}
		if (!string.IsNullOrEmpty(text))
		{
			return text + ": " + exception.Message;
		}
		return exception.Message;
	}

	private static void SaveConfigToFile<T>(string filePath, T config)
	{
		try
		{
			string text = JsonSerializer.Serialize(config, JsonOptions);
			Logger.Info("Serialized config " + typeof(T).Name + ": " + text);
			File.WriteAllText(filePath, text);
		}
		catch (Exception ex)
		{
			Logger.Error("Error saving config to " + filePath + ": " + ex.Message);
		}
	}
}
