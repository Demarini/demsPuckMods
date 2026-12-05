using System;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace SocketIO;

public class SocketIOEventContext
{
	private readonly string[] arguments;

	private readonly JsonSerializerOptions jsonOptions;

	private readonly Func<object[], CancellationToken, Task> acknowledgeSender;

	public string RawText { get; }

	public bool CanAcknowledge => acknowledgeSender != null;

	internal SocketIOEventContext(string rawText, string[] arguments, JsonSerializerOptions jsonOptions, Func<object[], CancellationToken, Task> acknowledgeSender)
	{
		RawText = rawText;
		this.arguments = arguments;
		this.jsonOptions = jsonOptions;
		this.acknowledgeSender = acknowledgeSender;
	}

	public T GetValue<T>(int index)
	{
		if (arguments == null || index < 0 || index >= arguments.Length)
		{
			return default(T);
		}
		return JsonSerializer.Deserialize<T>(arguments[index], jsonOptions);
	}

	public Task AcknowledgeAsync(object[] data, CancellationToken cancellationToken = default(CancellationToken))
	{
		if (acknowledgeSender == null)
		{
			throw new InvalidOperationException("This Socket.IO event does not expect an acknowledgement");
		}
		return acknowledgeSender(data, cancellationToken);
	}
}
