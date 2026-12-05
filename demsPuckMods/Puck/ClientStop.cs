using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Unity.Netcode;

// Token: 0x020001D1 RID: 465
public readonly struct ClientStop : IEquatable<ClientStop>
{
	// Token: 0x06000DB9 RID: 3513 RVA: 0x0001E36D File Offset: 0x0001C56D
	public ClientStop(bool IsDisconnectRequested, NetworkTransport.DisconnectEvents? DisconnectEvent, string TransportMessage, string Reason)
	{
		this.IsDisconnectRequested = IsDisconnectRequested;
		this.DisconnectEvent = DisconnectEvent;
		this.TransportMessage = TransportMessage;
		this.Reason = Reason;
	}

	// Token: 0x1700025D RID: 605
	// (get) Token: 0x06000DBA RID: 3514 RVA: 0x0001E38C File Offset: 0x0001C58C
	// (set) Token: 0x06000DBB RID: 3515 RVA: 0x0001E394 File Offset: 0x0001C594
	public bool IsDisconnectRequested { get; set; }

	// Token: 0x1700025E RID: 606
	// (get) Token: 0x06000DBC RID: 3516 RVA: 0x0001E39D File Offset: 0x0001C59D
	// (set) Token: 0x06000DBD RID: 3517 RVA: 0x0001E3A5 File Offset: 0x0001C5A5
	public NetworkTransport.DisconnectEvents? DisconnectEvent { get; set; }

	// Token: 0x1700025F RID: 607
	// (get) Token: 0x06000DBE RID: 3518 RVA: 0x0001E3AE File Offset: 0x0001C5AE
	// (set) Token: 0x06000DBF RID: 3519 RVA: 0x0001E3B6 File Offset: 0x0001C5B6
	public string TransportMessage { get; set; }

	// Token: 0x17000260 RID: 608
	// (get) Token: 0x06000DC0 RID: 3520 RVA: 0x0001E3BF File Offset: 0x0001C5BF
	// (set) Token: 0x06000DC1 RID: 3521 RVA: 0x0001E3C7 File Offset: 0x0001C5C7
	public string Reason { get; set; }

	// Token: 0x06000DC2 RID: 3522 RVA: 0x0001E3D0 File Offset: 0x0001C5D0
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ClientStop");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000DC3 RID: 3523 RVA: 0x0001E41C File Offset: 0x0001C61C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("IsDisconnectRequested = ");
		builder.Append(this.IsDisconnectRequested.ToString());
		builder.Append(", DisconnectEvent = ");
		builder.Append(this.DisconnectEvent.ToString());
		builder.Append(", TransportMessage = ");
		builder.Append(this.TransportMessage);
		builder.Append(", Reason = ");
		builder.Append(this.Reason);
		return true;
	}

	// Token: 0x06000DC4 RID: 3524 RVA: 0x0001E4AA File Offset: 0x0001C6AA
	[CompilerGenerated]
	public static bool operator !=(ClientStop left, ClientStop right)
	{
		return !(left == right);
	}

	// Token: 0x06000DC5 RID: 3525 RVA: 0x0001E4B6 File Offset: 0x0001C6B6
	[CompilerGenerated]
	public static bool operator ==(ClientStop left, ClientStop right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000DC6 RID: 3526 RVA: 0x0001E4C0 File Offset: 0x0001C6C0
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((EqualityComparer<bool>.Default.GetHashCode(this.<IsDisconnectRequested>k__BackingField) * -1521134295 + EqualityComparer<NetworkTransport.DisconnectEvents?>.Default.GetHashCode(this.<DisconnectEvent>k__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.<TransportMessage>k__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.<Reason>k__BackingField);
	}

	// Token: 0x06000DC7 RID: 3527 RVA: 0x0001E522 File Offset: 0x0001C722
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ClientStop && this.Equals((ClientStop)obj);
	}

	// Token: 0x06000DC8 RID: 3528 RVA: 0x0001E53C File Offset: 0x0001C73C
	[CompilerGenerated]
	public bool Equals(ClientStop other)
	{
		return EqualityComparer<bool>.Default.Equals(this.<IsDisconnectRequested>k__BackingField, other.<IsDisconnectRequested>k__BackingField) && EqualityComparer<NetworkTransport.DisconnectEvents?>.Default.Equals(this.<DisconnectEvent>k__BackingField, other.<DisconnectEvent>k__BackingField) && EqualityComparer<string>.Default.Equals(this.<TransportMessage>k__BackingField, other.<TransportMessage>k__BackingField) && EqualityComparer<string>.Default.Equals(this.<Reason>k__BackingField, other.<Reason>k__BackingField);
	}

	// Token: 0x06000DC9 RID: 3529 RVA: 0x0001E5A9 File Offset: 0x0001C7A9
	[CompilerGenerated]
	public void Deconstruct(out bool IsDisconnectRequested, out NetworkTransport.DisconnectEvents? DisconnectEvent, out string TransportMessage, out string Reason)
	{
		IsDisconnectRequested = this.IsDisconnectRequested;
		DisconnectEvent = this.DisconnectEvent;
		TransportMessage = this.TransportMessage;
		Reason = this.Reason;
	}
}
