using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200001F RID: 31
public readonly struct ClientSceneLoadComplete : IServerEvent, IEquatable<ClientSceneLoadComplete>
{
	// Token: 0x06000121 RID: 289 RVA: 0x00004A3F File Offset: 0x00002C3F
	public ClientSceneLoadComplete(ulong ClientId)
	{
		this.ClientId = ClientId;
	}

	// Token: 0x17000034 RID: 52
	// (get) Token: 0x06000122 RID: 290 RVA: 0x00004A48 File Offset: 0x00002C48
	// (set) Token: 0x06000123 RID: 291 RVA: 0x00004A3F File Offset: 0x00002C3F
	public ulong ClientId { get; set; }

	// Token: 0x06000124 RID: 292 RVA: 0x00004A50 File Offset: 0x00002C50
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ClientSceneLoadComplete");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000125 RID: 293 RVA: 0x00004A9C File Offset: 0x00002C9C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("ClientId = ");
		builder.Append(this.ClientId.ToString());
		return true;
	}

	// Token: 0x06000126 RID: 294 RVA: 0x00004AD1 File Offset: 0x00002CD1
	[CompilerGenerated]
	public static bool operator !=(ClientSceneLoadComplete left, ClientSceneLoadComplete right)
	{
		return !(left == right);
	}

	// Token: 0x06000127 RID: 295 RVA: 0x00004ADD File Offset: 0x00002CDD
	[CompilerGenerated]
	public static bool operator ==(ClientSceneLoadComplete left, ClientSceneLoadComplete right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000128 RID: 296 RVA: 0x00004AE7 File Offset: 0x00002CE7
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<ulong>.Default.GetHashCode(this.<ClientId>k__BackingField);
	}

	// Token: 0x06000129 RID: 297 RVA: 0x00004AF9 File Offset: 0x00002CF9
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ClientSceneLoadComplete && this.Equals((ClientSceneLoadComplete)obj);
	}

	// Token: 0x0600012A RID: 298 RVA: 0x00004B11 File Offset: 0x00002D11
	[CompilerGenerated]
	public bool Equals(ClientSceneLoadComplete other)
	{
		return EqualityComparer<ulong>.Default.Equals(this.<ClientId>k__BackingField, other.<ClientId>k__BackingField);
	}

	// Token: 0x0600012B RID: 299 RVA: 0x00004B29 File Offset: 0x00002D29
	[CompilerGenerated]
	public void Deconstruct(out ulong ClientId)
	{
		ClientId = this.ClientId;
	}
}
