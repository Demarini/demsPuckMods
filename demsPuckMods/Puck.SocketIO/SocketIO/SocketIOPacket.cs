using System.Globalization;
using System.Text;

namespace SocketIO;

internal readonly struct SocketIOPacket(SocketIOPacketType type, string packetNamespace, int? ackId, string json)
{
	public const string DefaultNamespace = "/";

	public readonly SocketIOPacketType Type = type;

	public readonly string Namespace = (string.IsNullOrEmpty(packetNamespace) ? "/" : packetNamespace);

	public readonly int? AckId = ackId;

	public readonly string Json = json ?? "";

	public string Encode()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append((char)(48 + Type));
		if (Namespace != "/")
		{
			stringBuilder.Append(Namespace).Append(',');
		}
		if (AckId.HasValue)
		{
			stringBuilder.Append(AckId.Value.ToString(CultureInfo.InvariantCulture));
		}
		stringBuilder.Append(Json);
		return stringBuilder.ToString();
	}

	public static bool TryParse(string text, out SocketIOPacket packet)
	{
		packet = default(SocketIOPacket);
		if (string.IsNullOrEmpty(text))
		{
			return false;
		}
		int index = 0;
		if (!TryReadType(text, ref index, out var type))
		{
			return false;
		}
		SkipBinaryAttachmentCount(text, ref index, type);
		string packetNamespace = ReadNamespace(text, ref index);
		int? ackId = ReadAckId(text, ref index);
		packet = new SocketIOPacket(type, packetNamespace, ackId, text.Substring(index));
		return true;
	}

	private static bool TryReadType(string text, ref int index, out SocketIOPacketType type)
	{
		type = SocketIOPacketType.Connect;
		int num = text[index] - 48;
		if (num < 0 || num > 6)
		{
			return false;
		}
		type = (SocketIOPacketType)num;
		index++;
		return true;
	}

	private static void SkipBinaryAttachmentCount(string text, ref int index, SocketIOPacketType type)
	{
		if (type == SocketIOPacketType.BinaryEvent || type == SocketIOPacketType.BinaryAck)
		{
			int num = text.IndexOf('-', index);
			if (num >= 0)
			{
				index = num + 1;
			}
		}
	}

	private static string ReadNamespace(string text, ref int index)
	{
		if (index >= text.Length || text[index] != '/')
		{
			return "/";
		}
		int num = text.IndexOf(',', index);
		if (num < 0)
		{
			string result = text.Substring(index);
			index = text.Length;
			return result;
		}
		string result2 = text.Substring(index, num - index);
		index = num + 1;
		return result2;
	}

	private static int? ReadAckId(string text, ref int index)
	{
		int num = index;
		int num2 = 0;
		while (index < text.Length && text[index] >= '0' && text[index] <= '9')
		{
			num2 = num2 * 10 + (text[index] - 48);
			index++;
		}
		if (index != num)
		{
			return num2;
		}
		return null;
	}
}
