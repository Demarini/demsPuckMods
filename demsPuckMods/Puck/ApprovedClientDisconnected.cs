using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000435 RID: 1077
public readonly struct ApprovedClientDisconnected : IServerEvent, IEquatable<ApprovedClientDisconnected>
{
	// Token: 0x06002520 RID: 9504 RVA: 0x00065EC9 File Offset: 0x000640C9
	public ApprovedClientDisconnected(ulong ClientId, ConnectionApproval ConnectionApproval)
	{
		this.ClientId = ClientId;
		this.ConnectionApproval = ConnectionApproval;
	}

	// Token: 0x170005C8 RID: 1480
	// (get) Token: 0x06002521 RID: 9505 RVA: 0x00065ED9 File Offset: 0x000640D9
	// (set) Token: 0x06002522 RID: 9506 RVA: 0x00065EE1 File Offset: 0x000640E1
	public ulong ClientId { get; set; }

	// Token: 0x170005C9 RID: 1481
	// (get) Token: 0x06002523 RID: 9507 RVA: 0x00065EEA File Offset: 0x000640EA
	// (set) Token: 0x06002524 RID: 9508 RVA: 0x00065EF2 File Offset: 0x000640F2
	public ConnectionApproval ConnectionApproval { get; set; }

	// Token: 0x06002525 RID: 9509 RVA: 0x00065EFC File Offset: 0x000640FC
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ApprovedClientDisconnected");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002526 RID: 9510 RVA: 0x00065F48 File Offset: 0x00064148
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("ClientId = ");
		builder.Append(this.ClientId.ToString());
		builder.Append(", ConnectionApproval = ");
		builder.Append(this.ConnectionApproval);
		return true;
	}

	// Token: 0x06002527 RID: 9511 RVA: 0x00065F96 File Offset: 0x00064196
	[CompilerGenerated]
	public static bool operator !=(ApprovedClientDisconnected left, ApprovedClientDisconnected right)
	{
		return !(left == right);
	}

	// Token: 0x06002528 RID: 9512 RVA: 0x00065FA2 File Offset: 0x000641A2
	[CompilerGenerated]
	public static bool operator ==(ApprovedClientDisconnected left, ApprovedClientDisconnected right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002529 RID: 9513 RVA: 0x00065FAC File Offset: 0x000641AC
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<ulong>.Default.GetHashCode(this.<ClientId>k__BackingField) * -1521134295 + EqualityComparer<ConnectionApproval>.Default.GetHashCode(this.<ConnectionApproval>k__BackingField);
	}

	// Token: 0x0600252A RID: 9514 RVA: 0x00065FD5 File Offset: 0x000641D5
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ApprovedClientDisconnected && this.Equals((ApprovedClientDisconnected)obj);
	}

	// Token: 0x0600252B RID: 9515 RVA: 0x00065FED File Offset: 0x000641ED
	[CompilerGenerated]
	public bool Equals(ApprovedClientDisconnected other)
	{
		return EqualityComparer<ulong>.Default.Equals(this.<ClientId>k__BackingField, other.<ClientId>k__BackingField) && EqualityComparer<ConnectionApproval>.Default.Equals(this.<ConnectionApproval>k__BackingField, other.<ConnectionApproval>k__BackingField);
	}

	// Token: 0x0600252C RID: 9516 RVA: 0x0006601F File Offset: 0x0006421F
	[CompilerGenerated]
	public void Deconstruct(out ulong ClientId, out ConnectionApproval ConnectionApproval)
	{
		ClientId = this.ClientId;
		ConnectionApproval = this.ConnectionApproval;
	}
}
