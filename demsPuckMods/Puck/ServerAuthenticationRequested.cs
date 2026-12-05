using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020000DA RID: 218
public readonly struct ServerAuthenticationRequested : IEquatable<ServerAuthenticationRequested>
{
	// Token: 0x06000723 RID: 1827 RVA: 0x000105CC File Offset: 0x0000E7CC
	public ServerAuthenticationRequested(ushort Port, bool IsPublic, string DeploymentId, string TrustKey)
	{
		this.Port = Port;
		this.IsPublic = IsPublic;
		this.DeploymentId = DeploymentId;
		this.TrustKey = TrustKey;
	}

	// Token: 0x17000169 RID: 361
	// (get) Token: 0x06000724 RID: 1828 RVA: 0x000105EB File Offset: 0x0000E7EB
	// (set) Token: 0x06000725 RID: 1829 RVA: 0x000105F3 File Offset: 0x0000E7F3
	public ushort Port { get; set; }

	// Token: 0x1700016A RID: 362
	// (get) Token: 0x06000726 RID: 1830 RVA: 0x000105FC File Offset: 0x0000E7FC
	// (set) Token: 0x06000727 RID: 1831 RVA: 0x00010604 File Offset: 0x0000E804
	public bool IsPublic { get; set; }

	// Token: 0x1700016B RID: 363
	// (get) Token: 0x06000728 RID: 1832 RVA: 0x0001060D File Offset: 0x0000E80D
	// (set) Token: 0x06000729 RID: 1833 RVA: 0x00010615 File Offset: 0x0000E815
	public string DeploymentId { get; set; }

	// Token: 0x1700016C RID: 364
	// (get) Token: 0x0600072A RID: 1834 RVA: 0x0001061E File Offset: 0x0000E81E
	// (set) Token: 0x0600072B RID: 1835 RVA: 0x00010626 File Offset: 0x0000E826
	public string TrustKey { get; set; }

	// Token: 0x0600072C RID: 1836 RVA: 0x00010630 File Offset: 0x0000E830
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ServerAuthenticationRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x0600072D RID: 1837 RVA: 0x0001067C File Offset: 0x0000E87C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Port = ");
		builder.Append(this.Port.ToString());
		builder.Append(", IsPublic = ");
		builder.Append(this.IsPublic.ToString());
		builder.Append(", DeploymentId = ");
		builder.Append(this.DeploymentId);
		builder.Append(", TrustKey = ");
		builder.Append(this.TrustKey);
		return true;
	}

	// Token: 0x0600072E RID: 1838 RVA: 0x0001070A File Offset: 0x0000E90A
	[CompilerGenerated]
	public static bool operator !=(ServerAuthenticationRequested left, ServerAuthenticationRequested right)
	{
		return !(left == right);
	}

	// Token: 0x0600072F RID: 1839 RVA: 0x00010716 File Offset: 0x0000E916
	[CompilerGenerated]
	public static bool operator ==(ServerAuthenticationRequested left, ServerAuthenticationRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000730 RID: 1840 RVA: 0x00010720 File Offset: 0x0000E920
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((EqualityComparer<ushort>.Default.GetHashCode(this.<Port>k__BackingField) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<IsPublic>k__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.<DeploymentId>k__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.<TrustKey>k__BackingField);
	}

	// Token: 0x06000731 RID: 1841 RVA: 0x00010782 File Offset: 0x0000E982
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ServerAuthenticationRequested && this.Equals((ServerAuthenticationRequested)obj);
	}

	// Token: 0x06000732 RID: 1842 RVA: 0x0001079C File Offset: 0x0000E99C
	[CompilerGenerated]
	public bool Equals(ServerAuthenticationRequested other)
	{
		return EqualityComparer<ushort>.Default.Equals(this.<Port>k__BackingField, other.<Port>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<IsPublic>k__BackingField, other.<IsPublic>k__BackingField) && EqualityComparer<string>.Default.Equals(this.<DeploymentId>k__BackingField, other.<DeploymentId>k__BackingField) && EqualityComparer<string>.Default.Equals(this.<TrustKey>k__BackingField, other.<TrustKey>k__BackingField);
	}

	// Token: 0x06000733 RID: 1843 RVA: 0x00010809 File Offset: 0x0000EA09
	[CompilerGenerated]
	public void Deconstruct(out ushort Port, out bool IsPublic, out string DeploymentId, out string TrustKey)
	{
		Port = this.Port;
		IsPublic = this.IsPublic;
		DeploymentId = this.DeploymentId;
		TrustKey = this.TrustKey;
	}
}
