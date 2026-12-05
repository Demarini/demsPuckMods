using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200042B RID: 1067
public readonly struct ServerConnectionRejected : IServerEvent, IEquatable<ServerConnectionRejected>
{
	// Token: 0x060024CE RID: 9422 RVA: 0x00065579 File Offset: 0x00063779
	public ServerConnectionRejected(ulong ClientId, ConnectionApproval ConnectionApproval, ConnectionRejectionCode RejectionCode)
	{
		this.ClientId = ClientId;
		this.ConnectionApproval = ConnectionApproval;
		this.RejectionCode = RejectionCode;
	}

	// Token: 0x170005BA RID: 1466
	// (get) Token: 0x060024CF RID: 9423 RVA: 0x00065590 File Offset: 0x00063790
	// (set) Token: 0x060024D0 RID: 9424 RVA: 0x00065598 File Offset: 0x00063798
	public ulong ClientId { get; set; }

	// Token: 0x170005BB RID: 1467
	// (get) Token: 0x060024D1 RID: 9425 RVA: 0x000655A1 File Offset: 0x000637A1
	// (set) Token: 0x060024D2 RID: 9426 RVA: 0x000655A9 File Offset: 0x000637A9
	public ConnectionApproval ConnectionApproval { get; set; }

	// Token: 0x170005BC RID: 1468
	// (get) Token: 0x060024D3 RID: 9427 RVA: 0x000655B2 File Offset: 0x000637B2
	// (set) Token: 0x060024D4 RID: 9428 RVA: 0x000655BA File Offset: 0x000637BA
	public ConnectionRejectionCode RejectionCode { get; set; }

	// Token: 0x060024D5 RID: 9429 RVA: 0x000655C4 File Offset: 0x000637C4
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ServerConnectionRejected");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060024D6 RID: 9430 RVA: 0x00065610 File Offset: 0x00063810
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("ClientId = ");
		builder.Append(this.ClientId.ToString());
		builder.Append(", ConnectionApproval = ");
		builder.Append(this.ConnectionApproval);
		builder.Append(", RejectionCode = ");
		builder.Append(this.RejectionCode.ToString());
		return true;
	}

	// Token: 0x060024D7 RID: 9431 RVA: 0x00065685 File Offset: 0x00063885
	[CompilerGenerated]
	public static bool operator !=(ServerConnectionRejected left, ServerConnectionRejected right)
	{
		return !(left == right);
	}

	// Token: 0x060024D8 RID: 9432 RVA: 0x00065691 File Offset: 0x00063891
	[CompilerGenerated]
	public static bool operator ==(ServerConnectionRejected left, ServerConnectionRejected right)
	{
		return left.Equals(right);
	}

	// Token: 0x060024D9 RID: 9433 RVA: 0x0006569B File Offset: 0x0006389B
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<ulong>.Default.GetHashCode(this.<ClientId>k__BackingField) * -1521134295 + EqualityComparer<ConnectionApproval>.Default.GetHashCode(this.<ConnectionApproval>k__BackingField)) * -1521134295 + EqualityComparer<ConnectionRejectionCode>.Default.GetHashCode(this.<RejectionCode>k__BackingField);
	}

	// Token: 0x060024DA RID: 9434 RVA: 0x000656DB File Offset: 0x000638DB
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ServerConnectionRejected && this.Equals((ServerConnectionRejected)obj);
	}

	// Token: 0x060024DB RID: 9435 RVA: 0x000656F4 File Offset: 0x000638F4
	[CompilerGenerated]
	public bool Equals(ServerConnectionRejected other)
	{
		return EqualityComparer<ulong>.Default.Equals(this.<ClientId>k__BackingField, other.<ClientId>k__BackingField) && EqualityComparer<ConnectionApproval>.Default.Equals(this.<ConnectionApproval>k__BackingField, other.<ConnectionApproval>k__BackingField) && EqualityComparer<ConnectionRejectionCode>.Default.Equals(this.<RejectionCode>k__BackingField, other.<RejectionCode>k__BackingField);
	}

	// Token: 0x060024DC RID: 9436 RVA: 0x00065749 File Offset: 0x00063949
	[CompilerGenerated]
	public void Deconstruct(out ulong ClientId, out ConnectionApproval ConnectionApproval, out ConnectionRejectionCode RejectionCode)
	{
		ClientId = this.ClientId;
		ConnectionApproval = this.ConnectionApproval;
		RejectionCode = this.RejectionCode;
	}
}
