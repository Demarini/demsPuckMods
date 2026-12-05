using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000020 RID: 32
public readonly struct ClientSceneUnloadComplete : IServerEvent, IEquatable<ClientSceneUnloadComplete>
{
	// Token: 0x0600012C RID: 300 RVA: 0x00004B33 File Offset: 0x00002D33
	public ClientSceneUnloadComplete(ulong ClientId)
	{
		this.ClientId = ClientId;
	}

	// Token: 0x17000035 RID: 53
	// (get) Token: 0x0600012D RID: 301 RVA: 0x00004B3C File Offset: 0x00002D3C
	// (set) Token: 0x0600012E RID: 302 RVA: 0x00004B33 File Offset: 0x00002D33
	public ulong ClientId { get; set; }

	// Token: 0x0600012F RID: 303 RVA: 0x00004B44 File Offset: 0x00002D44
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ClientSceneUnloadComplete");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000130 RID: 304 RVA: 0x00004B90 File Offset: 0x00002D90
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("ClientId = ");
		builder.Append(this.ClientId.ToString());
		return true;
	}

	// Token: 0x06000131 RID: 305 RVA: 0x00004BC5 File Offset: 0x00002DC5
	[CompilerGenerated]
	public static bool operator !=(ClientSceneUnloadComplete left, ClientSceneUnloadComplete right)
	{
		return !(left == right);
	}

	// Token: 0x06000132 RID: 306 RVA: 0x00004BD1 File Offset: 0x00002DD1
	[CompilerGenerated]
	public static bool operator ==(ClientSceneUnloadComplete left, ClientSceneUnloadComplete right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000133 RID: 307 RVA: 0x00004BDB File Offset: 0x00002DDB
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<ulong>.Default.GetHashCode(this.<ClientId>k__BackingField);
	}

	// Token: 0x06000134 RID: 308 RVA: 0x00004BED File Offset: 0x00002DED
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ClientSceneUnloadComplete && this.Equals((ClientSceneUnloadComplete)obj);
	}

	// Token: 0x06000135 RID: 309 RVA: 0x00004C05 File Offset: 0x00002E05
	[CompilerGenerated]
	public bool Equals(ClientSceneUnloadComplete other)
	{
		return EqualityComparer<ulong>.Default.Equals(this.<ClientId>k__BackingField, other.<ClientId>k__BackingField);
	}

	// Token: 0x06000136 RID: 310 RVA: 0x00004C1D File Offset: 0x00002E1D
	[CompilerGenerated]
	public void Deconstruct(out ulong ClientId)
	{
		ClientId = this.ClientId;
	}
}
