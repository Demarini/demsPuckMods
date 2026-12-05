using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200001C RID: 28
public readonly struct ClientSceneSynchronizeComplete : IServerEvent, IEquatable<ClientSceneSynchronizeComplete>
{
	// Token: 0x060000FC RID: 252 RVA: 0x00004673 File Offset: 0x00002873
	public ClientSceneSynchronizeComplete(ulong ClientId)
	{
		this.ClientId = ClientId;
	}

	// Token: 0x1700002F RID: 47
	// (get) Token: 0x060000FD RID: 253 RVA: 0x0000467C File Offset: 0x0000287C
	// (set) Token: 0x060000FE RID: 254 RVA: 0x00004673 File Offset: 0x00002873
	public ulong ClientId { get; set; }

	// Token: 0x060000FF RID: 255 RVA: 0x00004684 File Offset: 0x00002884
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ClientSceneSynchronizeComplete");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000100 RID: 256 RVA: 0x000046D0 File Offset: 0x000028D0
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("ClientId = ");
		builder.Append(this.ClientId.ToString());
		return true;
	}

	// Token: 0x06000101 RID: 257 RVA: 0x00004705 File Offset: 0x00002905
	[CompilerGenerated]
	public static bool operator !=(ClientSceneSynchronizeComplete left, ClientSceneSynchronizeComplete right)
	{
		return !(left == right);
	}

	// Token: 0x06000102 RID: 258 RVA: 0x00004711 File Offset: 0x00002911
	[CompilerGenerated]
	public static bool operator ==(ClientSceneSynchronizeComplete left, ClientSceneSynchronizeComplete right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000103 RID: 259 RVA: 0x0000471B File Offset: 0x0000291B
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<ulong>.Default.GetHashCode(this.<ClientId>k__BackingField);
	}

	// Token: 0x06000104 RID: 260 RVA: 0x0000472D File Offset: 0x0000292D
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ClientSceneSynchronizeComplete && this.Equals((ClientSceneSynchronizeComplete)obj);
	}

	// Token: 0x06000105 RID: 261 RVA: 0x00004745 File Offset: 0x00002945
	[CompilerGenerated]
	public bool Equals(ClientSceneSynchronizeComplete other)
	{
		return EqualityComparer<ulong>.Default.Equals(this.<ClientId>k__BackingField, other.<ClientId>k__BackingField);
	}

	// Token: 0x06000106 RID: 262 RVA: 0x0000475D File Offset: 0x0000295D
	[CompilerGenerated]
	public void Deconstruct(out ulong ClientId)
	{
		ClientId = this.ClientId;
	}
}
