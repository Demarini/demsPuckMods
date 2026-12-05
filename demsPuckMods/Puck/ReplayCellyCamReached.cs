using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020003D5 RID: 981
public readonly struct ReplayCellyCamReached : IServerEvent, IEquatable<ReplayCellyCamReached>
{
	// Token: 0x06002224 RID: 8740 RVA: 0x0005CFCF File Offset: 0x0005B1CF
	public ReplayCellyCamReached(ulong OwnerClientId)
	{
		this.OwnerClientId = OwnerClientId;
	}

	// Token: 0x17000567 RID: 1383
	// (get) Token: 0x06002225 RID: 8741 RVA: 0x0005CFD8 File Offset: 0x0005B1D8
	// (set) Token: 0x06002226 RID: 8742 RVA: 0x0005CFCF File Offset: 0x0005B1CF
	public ulong OwnerClientId { get; set; }

	// Token: 0x06002227 RID: 8743 RVA: 0x0005CFE0 File Offset: 0x0005B1E0
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ReplayCellyCamReached");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002228 RID: 8744 RVA: 0x0005D02C File Offset: 0x0005B22C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OwnerClientId = ");
		builder.Append(this.OwnerClientId.ToString());
		return true;
	}

	// Token: 0x06002229 RID: 8745 RVA: 0x0005D061 File Offset: 0x0005B261
	[CompilerGenerated]
	public static bool operator !=(ReplayCellyCamReached left, ReplayCellyCamReached right)
	{
		return !(left == right);
	}

	// Token: 0x0600222A RID: 8746 RVA: 0x0005D06D File Offset: 0x0005B26D
	[CompilerGenerated]
	public static bool operator ==(ReplayCellyCamReached left, ReplayCellyCamReached right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600222B RID: 8747 RVA: 0x0005D077 File Offset: 0x0005B277
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<ulong>.Default.GetHashCode(this.<OwnerClientId>k__BackingField);
	}

	// Token: 0x0600222C RID: 8748 RVA: 0x0005D089 File Offset: 0x0005B289
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ReplayCellyCamReached && this.Equals((ReplayCellyCamReached)obj);
	}

	// Token: 0x0600222D RID: 8749 RVA: 0x0005D0A1 File Offset: 0x0005B2A1
	[CompilerGenerated]
	public bool Equals(ReplayCellyCamReached other)
	{
		return EqualityComparer<ulong>.Default.Equals(this.<OwnerClientId>k__BackingField, other.<OwnerClientId>k__BackingField);
	}

	// Token: 0x0600222E RID: 8750 RVA: 0x0005D0B9 File Offset: 0x0005B2B9
	[CompilerGenerated]
	public void Deconstruct(out ulong OwnerClientId)
	{
		OwnerClientId = this.OwnerClientId;
	}
}
