using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020000DD RID: 221
public readonly struct ServerAuthenticationRefused : IServerEvent, IEquatable<ServerAuthenticationRefused>
{
	// Token: 0x06000741 RID: 1857 RVA: 0x000109A3 File Offset: 0x0000EBA3
	public ServerAuthenticationRefused(string Reason)
	{
		this.Reason = Reason;
	}

	// Token: 0x1700016F RID: 367
	// (get) Token: 0x06000742 RID: 1858 RVA: 0x000109AC File Offset: 0x0000EBAC
	// (set) Token: 0x06000743 RID: 1859 RVA: 0x000109A3 File Offset: 0x0000EBA3
	public string Reason { get; set; }

	// Token: 0x06000744 RID: 1860 RVA: 0x000109B4 File Offset: 0x0000EBB4
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ServerAuthenticationRefused");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000745 RID: 1861 RVA: 0x00010A00 File Offset: 0x0000EC00
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Reason = ");
		builder.Append(this.Reason);
		return true;
	}

	// Token: 0x06000746 RID: 1862 RVA: 0x00010A1C File Offset: 0x0000EC1C
	[CompilerGenerated]
	public static bool operator !=(ServerAuthenticationRefused left, ServerAuthenticationRefused right)
	{
		return !(left == right);
	}

	// Token: 0x06000747 RID: 1863 RVA: 0x00010A28 File Offset: 0x0000EC28
	[CompilerGenerated]
	public static bool operator ==(ServerAuthenticationRefused left, ServerAuthenticationRefused right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000748 RID: 1864 RVA: 0x00010A32 File Offset: 0x0000EC32
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<string>.Default.GetHashCode(this.<Reason>k__BackingField);
	}

	// Token: 0x06000749 RID: 1865 RVA: 0x00010A44 File Offset: 0x0000EC44
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ServerAuthenticationRefused && this.Equals((ServerAuthenticationRefused)obj);
	}

	// Token: 0x0600074A RID: 1866 RVA: 0x00010A5C File Offset: 0x0000EC5C
	[CompilerGenerated]
	public bool Equals(ServerAuthenticationRefused other)
	{
		return EqualityComparer<string>.Default.Equals(this.<Reason>k__BackingField, other.<Reason>k__BackingField);
	}

	// Token: 0x0600074B RID: 1867 RVA: 0x00010A74 File Offset: 0x0000EC74
	[CompilerGenerated]
	public void Deconstruct(out string Reason)
	{
		Reason = this.Reason;
	}
}
