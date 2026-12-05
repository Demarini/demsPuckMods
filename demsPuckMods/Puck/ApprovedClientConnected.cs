using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000429 RID: 1065
public readonly struct ApprovedClientConnected : IServerEvent, IEquatable<ApprovedClientConnected>
{
	// Token: 0x060024B4 RID: 9396 RVA: 0x000652A7 File Offset: 0x000634A7
	public ApprovedClientConnected(ulong ClientId, ConnectionApproval ConnectionApproval)
	{
		this.ClientId = ClientId;
		this.ConnectionApproval = ConnectionApproval;
	}

	// Token: 0x170005B6 RID: 1462
	// (get) Token: 0x060024B5 RID: 9397 RVA: 0x000652B7 File Offset: 0x000634B7
	// (set) Token: 0x060024B6 RID: 9398 RVA: 0x000652BF File Offset: 0x000634BF
	public ulong ClientId { get; set; }

	// Token: 0x170005B7 RID: 1463
	// (get) Token: 0x060024B7 RID: 9399 RVA: 0x000652C8 File Offset: 0x000634C8
	// (set) Token: 0x060024B8 RID: 9400 RVA: 0x000652D0 File Offset: 0x000634D0
	public ConnectionApproval ConnectionApproval { get; set; }

	// Token: 0x060024B9 RID: 9401 RVA: 0x000652DC File Offset: 0x000634DC
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ApprovedClientConnected");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060024BA RID: 9402 RVA: 0x00065328 File Offset: 0x00063528
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("ClientId = ");
		builder.Append(this.ClientId.ToString());
		builder.Append(", ConnectionApproval = ");
		builder.Append(this.ConnectionApproval);
		return true;
	}

	// Token: 0x060024BB RID: 9403 RVA: 0x00065376 File Offset: 0x00063576
	[CompilerGenerated]
	public static bool operator !=(ApprovedClientConnected left, ApprovedClientConnected right)
	{
		return !(left == right);
	}

	// Token: 0x060024BC RID: 9404 RVA: 0x00065382 File Offset: 0x00063582
	[CompilerGenerated]
	public static bool operator ==(ApprovedClientConnected left, ApprovedClientConnected right)
	{
		return left.Equals(right);
	}

	// Token: 0x060024BD RID: 9405 RVA: 0x0006538C File Offset: 0x0006358C
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<ulong>.Default.GetHashCode(this.<ClientId>k__BackingField) * -1521134295 + EqualityComparer<ConnectionApproval>.Default.GetHashCode(this.<ConnectionApproval>k__BackingField);
	}

	// Token: 0x060024BE RID: 9406 RVA: 0x000653B5 File Offset: 0x000635B5
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ApprovedClientConnected && this.Equals((ApprovedClientConnected)obj);
	}

	// Token: 0x060024BF RID: 9407 RVA: 0x000653CD File Offset: 0x000635CD
	[CompilerGenerated]
	public bool Equals(ApprovedClientConnected other)
	{
		return EqualityComparer<ulong>.Default.Equals(this.<ClientId>k__BackingField, other.<ClientId>k__BackingField) && EqualityComparer<ConnectionApproval>.Default.Equals(this.<ConnectionApproval>k__BackingField, other.<ConnectionApproval>k__BackingField);
	}

	// Token: 0x060024C0 RID: 9408 RVA: 0x000653FF File Offset: 0x000635FF
	[CompilerGenerated]
	public void Deconstruct(out ulong ClientId, out ConnectionApproval ConnectionApproval)
	{
		ClientId = this.ClientId;
		ConnectionApproval = this.ConnectionApproval;
	}
}
