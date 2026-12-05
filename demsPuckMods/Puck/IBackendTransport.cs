using System;
using System.Text.Json;

// Token: 0x02000175 RID: 373
public interface IBackendTransport
{
	// Token: 0x14000001 RID: 1
	// (add) Token: 0x06000AF5 RID: 2805
	// (remove) Token: 0x06000AF6 RID: 2806
	event Action<string> Connecting;

	// Token: 0x14000002 RID: 2
	// (add) Token: 0x06000AF7 RID: 2807
	// (remove) Token: 0x06000AF8 RID: 2808
	event Action Connected;

	// Token: 0x14000003 RID: 3
	// (add) Token: 0x06000AF9 RID: 2809
	// (remove) Token: 0x06000AFA RID: 2810
	event Action<int, int> Reconnecting;

	// Token: 0x14000004 RID: 4
	// (add) Token: 0x06000AFB RID: 2811
	// (remove) Token: 0x06000AFC RID: 2812
	event Action<string> Disconnected;

	// Token: 0x14000005 RID: 5
	// (add) Token: 0x06000AFD RID: 2813
	// (remove) Token: 0x06000AFE RID: 2814
	event Action<InMessage> MessageReceived;

	// Token: 0x14000006 RID: 6
	// (add) Token: 0x06000AFF RID: 2815
	// (remove) Token: 0x06000B00 RID: 2816
	event Action<BackendRequest, InMessage> ResponseReceived;

	// Token: 0x17000214 RID: 532
	// (get) Token: 0x06000B01 RID: 2817
	bool IsConnected { get; }

	// Token: 0x06000B02 RID: 2818
	void Connect();

	// Token: 0x06000B03 RID: 2819
	void Disconnect();

	// Token: 0x06000B04 RID: 2820
	void Send(BackendRequest request, JsonElement? payload);
}
