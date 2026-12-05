using System;

// Token: 0x02000210 RID: 528
public class TCPServerPreviewRequest : TCPServerMessage
{
	// Token: 0x06000FAF RID: 4015 RVA: 0x000232B1 File Offset: 0x000214B1
	public TCPServerPreviewRequest()
	{
		base.type = TCPServerMessageType.PreviewRequest;
	}
}
