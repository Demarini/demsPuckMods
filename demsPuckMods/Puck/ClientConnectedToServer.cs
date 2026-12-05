using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000423 RID: 1059
public readonly struct ClientConnectedToServer : IServerEvent, IEquatable<ClientConnectedToServer>
{
	// Token: 0x06002486 RID: 9350 RVA: 0x00064E48 File Offset: 0x00063048
	public ClientConnectedToServer(ulong ClientId)
	{
		this.ClientId = ClientId;
	}

	// Token: 0x170005B1 RID: 1457
	// (get) Token: 0x06002487 RID: 9351 RVA: 0x00064E51 File Offset: 0x00063051
	// (set) Token: 0x06002488 RID: 9352 RVA: 0x00064E48 File Offset: 0x00063048
	public ulong ClientId { get; set; }

	// Token: 0x06002489 RID: 9353 RVA: 0x00064E5C File Offset: 0x0006305C
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ClientConnectedToServer");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x0600248A RID: 9354 RVA: 0x00064EA8 File Offset: 0x000630A8
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("ClientId = ");
		builder.Append(this.ClientId.ToString());
		return true;
	}

	// Token: 0x0600248B RID: 9355 RVA: 0x00064EDD File Offset: 0x000630DD
	[CompilerGenerated]
	public static bool operator !=(ClientConnectedToServer left, ClientConnectedToServer right)
	{
		return !(left == right);
	}

	// Token: 0x0600248C RID: 9356 RVA: 0x00064EE9 File Offset: 0x000630E9
	[CompilerGenerated]
	public static bool operator ==(ClientConnectedToServer left, ClientConnectedToServer right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600248D RID: 9357 RVA: 0x00064EF3 File Offset: 0x000630F3
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<ulong>.Default.GetHashCode(this.<ClientId>k__BackingField);
	}

	// Token: 0x0600248E RID: 9358 RVA: 0x00064F05 File Offset: 0x00063105
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ClientConnectedToServer && this.Equals((ClientConnectedToServer)obj);
	}

	// Token: 0x0600248F RID: 9359 RVA: 0x00064F1D File Offset: 0x0006311D
	[CompilerGenerated]
	public bool Equals(ClientConnectedToServer other)
	{
		return EqualityComparer<ulong>.Default.Equals(this.<ClientId>k__BackingField, other.<ClientId>k__BackingField);
	}

	// Token: 0x06002490 RID: 9360 RVA: 0x00064F35 File Offset: 0x00063135
	[CompilerGenerated]
	public void Deconstruct(out ulong ClientId)
	{
		ClientId = this.ClientId;
	}
}
