using System.Globalization;

namespace SocketIO;

internal readonly struct EngineIOFrame(EngineIOPacketType type, string payload = "")
{
	public readonly EngineIOPacketType Type = type;

	public readonly string Payload = payload ?? "";

	public override string ToString()
	{
		int type = (int)Type;
		return type.ToString(CultureInfo.InvariantCulture) + Payload;
	}

	public static bool TryParse(string text, out EngineIOFrame frame)
	{
		frame = default(EngineIOFrame);
		if (string.IsNullOrEmpty(text))
		{
			return false;
		}
		int num = text[0] - 48;
		if (num < 0 || num > 6)
		{
			return false;
		}
		frame = new EngineIOFrame((EngineIOPacketType)num, text.Substring(1));
		return true;
	}
}
