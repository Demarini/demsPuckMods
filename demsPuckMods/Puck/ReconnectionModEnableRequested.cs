using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020001EC RID: 492
public readonly struct ReconnectionModEnableRequested : IEquatable<ReconnectionModEnableRequested>
{
	// Token: 0x06000EA1 RID: 3745 RVA: 0x0001F866 File Offset: 0x0001DA66
	public ReconnectionModEnableRequested(string ModId)
	{
		this.ModId = ModId;
	}

	// Token: 0x17000291 RID: 657
	// (get) Token: 0x06000EA2 RID: 3746 RVA: 0x0001F86F File Offset: 0x0001DA6F
	// (set) Token: 0x06000EA3 RID: 3747 RVA: 0x0001F866 File Offset: 0x0001DA66
	public string ModId { get; set; }

	// Token: 0x06000EA4 RID: 3748 RVA: 0x0001F878 File Offset: 0x0001DA78
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ReconnectionModEnableRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000EA5 RID: 3749 RVA: 0x0001F8C4 File Offset: 0x0001DAC4
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("ModId = ");
		builder.Append(this.ModId);
		return true;
	}

	// Token: 0x06000EA6 RID: 3750 RVA: 0x0001F8E0 File Offset: 0x0001DAE0
	[CompilerGenerated]
	public static bool operator !=(ReconnectionModEnableRequested left, ReconnectionModEnableRequested right)
	{
		return !(left == right);
	}

	// Token: 0x06000EA7 RID: 3751 RVA: 0x0001F8EC File Offset: 0x0001DAEC
	[CompilerGenerated]
	public static bool operator ==(ReconnectionModEnableRequested left, ReconnectionModEnableRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000EA8 RID: 3752 RVA: 0x0001F8F6 File Offset: 0x0001DAF6
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<string>.Default.GetHashCode(this.<ModId>k__BackingField);
	}

	// Token: 0x06000EA9 RID: 3753 RVA: 0x0001F908 File Offset: 0x0001DB08
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ReconnectionModEnableRequested && this.Equals((ReconnectionModEnableRequested)obj);
	}

	// Token: 0x06000EAA RID: 3754 RVA: 0x0001F920 File Offset: 0x0001DB20
	[CompilerGenerated]
	public bool Equals(ReconnectionModEnableRequested other)
	{
		return EqualityComparer<string>.Default.Equals(this.<ModId>k__BackingField, other.<ModId>k__BackingField);
	}

	// Token: 0x06000EAB RID: 3755 RVA: 0x0001F938 File Offset: 0x0001DB38
	[CompilerGenerated]
	public void Deconstruct(out string ModId)
	{
		ModId = this.ModId;
	}
}
