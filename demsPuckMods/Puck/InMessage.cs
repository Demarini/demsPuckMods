using System;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using SocketIO;
using Unity.Scripting.LifecycleManagement;

// Token: 0x02000177 RID: 375
public class InMessage
{
	// Token: 0x06000B0B RID: 2827 RVA: 0x00016A44 File Offset: 0x00014C44
	public InMessage(string messageName, SocketIOEventContext eventContext)
	{
		this.MessageName = messageName;
		this.payload = eventContext.GetValue<JsonElement>(0);
		this.rawText = eventContext.RawText;
		if (eventContext.CanAcknowledge)
		{
			this.acknowledge = ((object response) => eventContext.AcknowledgeAsync(new object[]
			{
				response
			}, default(CancellationToken)));
		}
	}

	// Token: 0x06000B0C RID: 2828 RVA: 0x00016AAD File Offset: 0x00014CAD
	public InMessage(string messageName, JsonElement payload, Func<object, Task> acknowledge = null)
	{
		this.MessageName = messageName;
		this.payload = payload;
		this.acknowledge = acknowledge;
		this.rawText = payload.GetRawText();
	}

	// Token: 0x06000B0D RID: 2829 RVA: 0x00016AD8 File Offset: 0x00014CD8
	public T GetData<T>()
	{
		if (this.payload.ValueKind == JsonValueKind.Undefined)
		{
			return default(!!0);
		}
		return this.payload.Deserialize(BackendTransportManager.JsonOptions);
	}

	// Token: 0x06000B0E RID: 2830 RVA: 0x00016B0C File Offset: 0x00014D0C
	public void Respond(object data)
	{
		try
		{
			if (this.acknowledge == null)
			{
				throw new Exception("Cannot send response to message without event context");
			}
			string text = JsonSerializer.Serialize<object>(data, BackendTransportManager.JsonOptions);
			InMessage.Logger.Info(string.Concat(new string[]
			{
				"WebSocket sending response to message ",
				this.MessageName,
				" (",
				text,
				")"
			}));
			this.acknowledge(data);
		}
		catch (Exception ex)
		{
			InMessage.Logger.Error("WebSocket failed to send response to message " + this.MessageName + ": " + ex.Message);
		}
	}

	// Token: 0x06000B0F RID: 2831 RVA: 0x00016BBC File Offset: 0x00014DBC
	public override string ToString()
	{
		return this.rawText;
	}

	// Token: 0x0400038A RID: 906
	[NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("InMessage");

	// Token: 0x0400038B RID: 907
	public readonly string MessageName;

	// Token: 0x0400038C RID: 908
	private readonly JsonElement payload;

	// Token: 0x0400038D RID: 909
	private readonly string rawText;

	// Token: 0x0400038E RID: 910
	private readonly Func<object, Task> acknowledge;
}
