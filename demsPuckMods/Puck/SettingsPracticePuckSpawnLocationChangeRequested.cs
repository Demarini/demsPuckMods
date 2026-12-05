using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200047A RID: 1146
public readonly struct SettingsPracticePuckSpawnLocationChangeRequested : IEquatable<SettingsPracticePuckSpawnLocationChangeRequested>
{
	// Token: 0x06002862 RID: 10338 RVA: 0x0006C8EB File Offset: 0x0006AAEB
	public SettingsPracticePuckSpawnLocationChangeRequested(PuckSpawnLocation Value)
	{
		this.Value = Value;
	}

	// Token: 0x17000636 RID: 1590
	// (get) Token: 0x06002863 RID: 10339 RVA: 0x0006C8F4 File Offset: 0x0006AAF4
	// (set) Token: 0x06002864 RID: 10340 RVA: 0x0006C8EB File Offset: 0x0006AAEB
	public PuckSpawnLocation Value { get; set; }

	// Token: 0x06002865 RID: 10341 RVA: 0x0006C8FC File Offset: 0x0006AAFC
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SettingsPracticePuckSpawnLocationChangeRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002866 RID: 10342 RVA: 0x0006C948 File Offset: 0x0006AB48
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Value = ");
		builder.Append(this.Value.ToString());
		return true;
	}

	// Token: 0x06002867 RID: 10343 RVA: 0x0006C97D File Offset: 0x0006AB7D
	[CompilerGenerated]
	public static bool operator !=(SettingsPracticePuckSpawnLocationChangeRequested left, SettingsPracticePuckSpawnLocationChangeRequested right)
	{
		return !(left == right);
	}

	// Token: 0x06002868 RID: 10344 RVA: 0x0006C989 File Offset: 0x0006AB89
	[CompilerGenerated]
	public static bool operator ==(SettingsPracticePuckSpawnLocationChangeRequested left, SettingsPracticePuckSpawnLocationChangeRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002869 RID: 10345 RVA: 0x0006C993 File Offset: 0x0006AB93
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<PuckSpawnLocation>.Default.GetHashCode(this.<Value>k__BackingField);
	}

	// Token: 0x0600286A RID: 10346 RVA: 0x0006C9A5 File Offset: 0x0006ABA5
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is SettingsPracticePuckSpawnLocationChangeRequested && this.Equals((SettingsPracticePuckSpawnLocationChangeRequested)obj);
	}

	// Token: 0x0600286B RID: 10347 RVA: 0x0006C9BD File Offset: 0x0006ABBD
	[CompilerGenerated]
	public bool Equals(SettingsPracticePuckSpawnLocationChangeRequested other)
	{
		return EqualityComparer<PuckSpawnLocation>.Default.Equals(this.<Value>k__BackingField, other.<Value>k__BackingField);
	}

	// Token: 0x0600286C RID: 10348 RVA: 0x0006C9D5 File Offset: 0x0006ABD5
	[CompilerGenerated]
	public void Deconstruct(out PuckSpawnLocation Value)
	{
		Value = this.Value;
	}
}
