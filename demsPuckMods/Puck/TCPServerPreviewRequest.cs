public class TCPServerPreviewRequest : TCPServerMessage
{
	public TCPServerPreviewRequest()
	{
		base.type = TCPServerMessageType.PreviewRequest;
	}
}
