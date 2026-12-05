using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200042A RID: 1066
public readonly struct ConnectionApproved : IServerEvent, IEquatable<ConnectionApproved>
{
	// Token: 0x060024C1 RID: 9409 RVA: 0x00065411 File Offset: 0x00063611
	public ConnectionApproved(ulong ClientId, ConnectionApproval ConnectionApproval)
	{
		this.ClientId = ClientId;
		this.ConnectionApproval = ConnectionApproval;
	}

	// Token: 0x170005B8 RID: 1464
	// (get) Token: 0x060024C2 RID: 9410 RVA: 0x00065421 File Offset: 0x00063621
	// (set) Token: 0x060024C3 RID: 9411 RVA: 0x00065429 File Offset: 0x00063629
	public ulong ClientId { get; set; }

	// Token: 0x170005B9 RID: 1465
	// (get) Token: 0x060024C4 RID: 9412 RVA: 0x00065432 File Offset: 0x00063632
	// (set) Token: 0x060024C5 RID: 9413 RVA: 0x0006543A File Offset: 0x0006363A
	public ConnectionApproval ConnectionApproval { get; set; }

	// Token: 0x060024C6 RID: 9414 RVA: 0x00065444 File Offset: 0x00063644
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ConnectionApproved");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060024C7 RID: 9415 RVA: 0x00065490 File Offset: 0x00063690
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("ClientId = ");
		builder.Append(this.ClientId.ToString());
		builder.Append(", ConnectionApproval = ");
		builder.Append(this.ConnectionApproval);
		return true;
	}

	// Token: 0x060024C8 RID: 9416 RVA: 0x000654DE File Offset: 0x000636DE
	[CompilerGenerated]
	public static bool operator !=(ConnectionApproved left, ConnectionApproved right)
	{
		return !(left == right);
	}

	// Token: 0x060024C9 RID: 9417 RVA: 0x000654EA File Offset: 0x000636EA
	[CompilerGenerated]
	public static bool operator ==(ConnectionApproved left, ConnectionApproved right)
	{
		return left.Equals(right);
	}

	// Token: 0x060024CA RID: 9418 RVA: 0x000654F4 File Offset: 0x000636F4
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<ulong>.Default.GetHashCode(this.<ClientId>k__BackingField) * -1521134295 + EqualityComparer<ConnectionApproval>.Default.GetHashCode(this.<ConnectionApproval>k__BackingField);
	}

	// Token: 0x060024CB RID: 9419 RVA: 0x0006551D File Offset: 0x0006371D
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ConnectionApproved && this.Equals((ConnectionApproved)obj);
	}

	// Token: 0x060024CC RID: 9420 RVA: 0x00065535 File Offset: 0x00063735
	[CompilerGenerated]
	public bool Equals(ConnectionApproved other)
	{
		return EqualityComparer<ulong>.Default.Equals(this.<ClientId>k__BackingField, other.<ClientId>k__BackingField) && EqualityComparer<ConnectionApproval>.Default.Equals(this.<ConnectionApproval>k__BackingField, other.<ConnectionApproval>k__BackingField);
	}

	// Token: 0x060024CD RID: 9421 RVA: 0x00065567 File Offset: 0x00063767
	[CompilerGenerated]
	public void Deconstruct(out ulong ClientId, out ConnectionApproval ConnectionApproval)
	{
		ClientId = this.ClientId;
		ConnectionApproval = this.ConnectionApproval;
	}
}
