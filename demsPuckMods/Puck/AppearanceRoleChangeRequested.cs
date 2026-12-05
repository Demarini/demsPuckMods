using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020004B4 RID: 1204
public readonly struct AppearanceRoleChangeRequested : IEquatable<AppearanceRoleChangeRequested>
{
	// Token: 0x06002B14 RID: 11028 RVA: 0x00070D8F File Offset: 0x0006EF8F
	public AppearanceRoleChangeRequested(PlayerRole Role)
	{
		this.Role = Role;
	}

	// Token: 0x1700068A RID: 1674
	// (get) Token: 0x06002B15 RID: 11029 RVA: 0x00070D98 File Offset: 0x0006EF98
	// (set) Token: 0x06002B16 RID: 11030 RVA: 0x00070D8F File Offset: 0x0006EF8F
	public PlayerRole Role { get; set; }

	// Token: 0x06002B17 RID: 11031 RVA: 0x00070DA0 File Offset: 0x0006EFA0
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("AppearanceRoleChangeRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002B18 RID: 11032 RVA: 0x00070DEC File Offset: 0x0006EFEC
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Role = ");
		builder.Append(this.Role.ToString());
		return true;
	}

	// Token: 0x06002B19 RID: 11033 RVA: 0x00070E21 File Offset: 0x0006F021
	[CompilerGenerated]
	public static bool operator !=(AppearanceRoleChangeRequested left, AppearanceRoleChangeRequested right)
	{
		return !(left == right);
	}

	// Token: 0x06002B1A RID: 11034 RVA: 0x00070E2D File Offset: 0x0006F02D
	[CompilerGenerated]
	public static bool operator ==(AppearanceRoleChangeRequested left, AppearanceRoleChangeRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002B1B RID: 11035 RVA: 0x00070E37 File Offset: 0x0006F037
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<PlayerRole>.Default.GetHashCode(this.<Role>k__BackingField);
	}

	// Token: 0x06002B1C RID: 11036 RVA: 0x00070E49 File Offset: 0x0006F049
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is AppearanceRoleChangeRequested && this.Equals((AppearanceRoleChangeRequested)obj);
	}

	// Token: 0x06002B1D RID: 11037 RVA: 0x00070E61 File Offset: 0x0006F061
	[CompilerGenerated]
	public bool Equals(AppearanceRoleChangeRequested other)
	{
		return EqualityComparer<PlayerRole>.Default.Equals(this.<Role>k__BackingField, other.<Role>k__BackingField);
	}

	// Token: 0x06002B1E RID: 11038 RVA: 0x00070E79 File Offset: 0x0006F079
	[CompilerGenerated]
	public void Deconstruct(out PlayerRole Role)
	{
		Role = this.Role;
	}
}
