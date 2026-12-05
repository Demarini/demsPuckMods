using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000424 RID: 1060
public readonly struct ClientDisconnectedFromServer : IServerEvent, IEquatable<ClientDisconnectedFromServer>
{
	// Token: 0x06002491 RID: 9361 RVA: 0x00064F3F File Offset: 0x0006313F
	public ClientDisconnectedFromServer(ulong ClientId)
	{
		this.ClientId = ClientId;
	}

	// Token: 0x170005B2 RID: 1458
	// (get) Token: 0x06002492 RID: 9362 RVA: 0x00064F48 File Offset: 0x00063148
	// (set) Token: 0x06002493 RID: 9363 RVA: 0x00064F3F File Offset: 0x0006313F
	public ulong ClientId { get; set; }

	// Token: 0x06002494 RID: 9364 RVA: 0x00064F50 File Offset: 0x00063150
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ClientDisconnectedFromServer");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002495 RID: 9365 RVA: 0x00064F9C File Offset: 0x0006319C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("ClientId = ");
		builder.Append(this.ClientId.ToString());
		return true;
	}

	// Token: 0x06002496 RID: 9366 RVA: 0x00064FD1 File Offset: 0x000631D1
	[CompilerGenerated]
	public static bool operator !=(ClientDisconnectedFromServer left, ClientDisconnectedFromServer right)
	{
		return !(left == right);
	}

	// Token: 0x06002497 RID: 9367 RVA: 0x00064FDD File Offset: 0x000631DD
	[CompilerGenerated]
	public static bool operator ==(ClientDisconnectedFromServer left, ClientDisconnectedFromServer right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002498 RID: 9368 RVA: 0x00064FE7 File Offset: 0x000631E7
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<ulong>.Default.GetHashCode(this.<ClientId>k__BackingField);
	}

	// Token: 0x06002499 RID: 9369 RVA: 0x00064FF9 File Offset: 0x000631F9
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ClientDisconnectedFromServer && this.Equals((ClientDisconnectedFromServer)obj);
	}

	// Token: 0x0600249A RID: 9370 RVA: 0x00065011 File Offset: 0x00063211
	[CompilerGenerated]
	public bool Equals(ClientDisconnectedFromServer other)
	{
		return EqualityComparer<ulong>.Default.Equals(this.<ClientId>k__BackingField, other.<ClientId>k__BackingField);
	}

	// Token: 0x0600249B RID: 9371 RVA: 0x00065029 File Offset: 0x00063229
	[CompilerGenerated]
	public void Deconstruct(out ulong ClientId)
	{
		ClientId = this.ClientId;
	}
}
