using System;
using System.Text.Json;
using System.Threading.Tasks;
using SocketIO;
using Unity.Scripting.LifecycleManagement;

public class InMessage
{
	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("InMessage");

	public readonly string MessageName;

	private readonly JsonElement payload;

	private readonly string rawText;

	private readonly Func<object, Task> acknowledge;

	public InMessage(string messageName, SocketIOEventContext eventContext)
	{
		MessageName = messageName;
		payload = eventContext.GetValue<JsonElement>(0);
		rawText = eventContext.RawText;
		if (eventContext.CanAcknowledge)
		{
			acknowledge = (object response) => eventContext.AcknowledgeAsync(new object[1] { response });
		}
	}

	public InMessage(string messageName, JsonElement payload, Func<object, Task> acknowledge = null)
	{
		MessageName = messageName;
		this.payload = payload;
		this.acknowledge = acknowledge;
		rawText = payload.GetRawText();
	}

	public T GetData<T>()
	{
		if (payload.ValueKind == JsonValueKind.Undefined)
		{
			return default(T);
		}
		return payload.Deserialize<T>(BackendTransportManager.JsonOptions);
	}

	public void Respond(object data)
	{
		try
		{
			if (acknowledge == null)
			{
				throw new Exception("Cannot send response to message without event context");
			}
			string text = JsonSerializer.Serialize(data, BackendTransportManager.JsonOptions);
			Logger.Info("WebSocket sending response to message " + MessageName + " (" + text + ")");
			acknowledge(data);
		}
		catch (Exception ex)
		{
			Logger.Error("WebSocket failed to send response to message " + MessageName + ": " + ex.Message);
		}
	}

	public override string ToString()
	{
		return rawText;
	}
}
