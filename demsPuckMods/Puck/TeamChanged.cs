using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020004AC RID: 1196
public readonly struct TeamChanged : IEquatable<TeamChanged>
{
	// Token: 0x06002AAE RID: 10926 RVA: 0x00070254 File Offset: 0x0006E454
	public TeamChanged(PlayerTeam OldValue, PlayerTeam NewValue)
	{
		this.OldValue = OldValue;
		this.NewValue = NewValue;
	}

	// Token: 0x1700067B RID: 1659
	// (get) Token: 0x06002AAF RID: 10927 RVA: 0x00070264 File Offset: 0x0006E464
	// (set) Token: 0x06002AB0 RID: 10928 RVA: 0x0007026C File Offset: 0x0006E46C
	public PlayerTeam OldValue { get; set; }

	// Token: 0x1700067C RID: 1660
	// (get) Token: 0x06002AB1 RID: 10929 RVA: 0x00070275 File Offset: 0x0006E475
	// (set) Token: 0x06002AB2 RID: 10930 RVA: 0x0007027D File Offset: 0x0006E47D
	public PlayerTeam NewValue { get; set; }

	// Token: 0x06002AB3 RID: 10931 RVA: 0x00070288 File Offset: 0x0006E488
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("TeamChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002AB4 RID: 10932 RVA: 0x000702D4 File Offset: 0x0006E4D4
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldValue = ");
		builder.Append(this.OldValue.ToString());
		builder.Append(", NewValue = ");
		builder.Append(this.NewValue.ToString());
		return true;
	}

	// Token: 0x06002AB5 RID: 10933 RVA: 0x00070330 File Offset: 0x0006E530
	[CompilerGenerated]
	public static bool operator !=(TeamChanged left, TeamChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06002AB6 RID: 10934 RVA: 0x0007033C File Offset: 0x0006E53C
	[CompilerGenerated]
	public static bool operator ==(TeamChanged left, TeamChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002AB7 RID: 10935 RVA: 0x00070346 File Offset: 0x0006E546
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<PlayerTeam>.Default.GetHashCode(this.<OldValue>k__BackingField) * -1521134295 + EqualityComparer<PlayerTeam>.Default.GetHashCode(this.<NewValue>k__BackingField);
	}

	// Token: 0x06002AB8 RID: 10936 RVA: 0x0007036F File Offset: 0x0006E56F
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is TeamChanged && this.Equals((TeamChanged)obj);
	}

	// Token: 0x06002AB9 RID: 10937 RVA: 0x00070387 File Offset: 0x0006E587
	[CompilerGenerated]
	public bool Equals(TeamChanged other)
	{
		return EqualityComparer<PlayerTeam>.Default.Equals(this.<OldValue>k__BackingField, other.<OldValue>k__BackingField) && EqualityComparer<PlayerTeam>.Default.Equals(this.<NewValue>k__BackingField, other.<NewValue>k__BackingField);
	}

	// Token: 0x06002ABA RID: 10938 RVA: 0x000703B9 File Offset: 0x0006E5B9
	[CompilerGenerated]
	public void Deconstruct(out PlayerTeam OldValue, out PlayerTeam NewValue)
	{
		OldValue = this.OldValue;
		NewValue = this.NewValue;
	}
}
