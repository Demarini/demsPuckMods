using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200046B RID: 1131
public readonly struct RoleChanged : IEquatable<RoleChanged>
{
	// Token: 0x060027BB RID: 10171 RVA: 0x0006BA33 File Offset: 0x00069C33
	public RoleChanged(PlayerRole OldValue, PlayerRole NewValue)
	{
		this.OldValue = OldValue;
		this.NewValue = NewValue;
	}

	// Token: 0x17000626 RID: 1574
	// (get) Token: 0x060027BC RID: 10172 RVA: 0x0006BA43 File Offset: 0x00069C43
	// (set) Token: 0x060027BD RID: 10173 RVA: 0x0006BA4B File Offset: 0x00069C4B
	public PlayerRole OldValue { get; set; }

	// Token: 0x17000627 RID: 1575
	// (get) Token: 0x060027BE RID: 10174 RVA: 0x0006BA54 File Offset: 0x00069C54
	// (set) Token: 0x060027BF RID: 10175 RVA: 0x0006BA5C File Offset: 0x00069C5C
	public PlayerRole NewValue { get; set; }

	// Token: 0x060027C0 RID: 10176 RVA: 0x0006BA68 File Offset: 0x00069C68
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("RoleChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060027C1 RID: 10177 RVA: 0x0006BAB4 File Offset: 0x00069CB4
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldValue = ");
		builder.Append(this.OldValue.ToString());
		builder.Append(", NewValue = ");
		builder.Append(this.NewValue.ToString());
		return true;
	}

	// Token: 0x060027C2 RID: 10178 RVA: 0x0006BB10 File Offset: 0x00069D10
	[CompilerGenerated]
	public static bool operator !=(RoleChanged left, RoleChanged right)
	{
		return !(left == right);
	}

	// Token: 0x060027C3 RID: 10179 RVA: 0x0006BB1C File Offset: 0x00069D1C
	[CompilerGenerated]
	public static bool operator ==(RoleChanged left, RoleChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x060027C4 RID: 10180 RVA: 0x0006BB26 File Offset: 0x00069D26
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<PlayerRole>.Default.GetHashCode(this.<OldValue>k__BackingField) * -1521134295 + EqualityComparer<PlayerRole>.Default.GetHashCode(this.<NewValue>k__BackingField);
	}

	// Token: 0x060027C5 RID: 10181 RVA: 0x0006BB4F File Offset: 0x00069D4F
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is RoleChanged && this.Equals((RoleChanged)obj);
	}

	// Token: 0x060027C6 RID: 10182 RVA: 0x0006BB67 File Offset: 0x00069D67
	[CompilerGenerated]
	public bool Equals(RoleChanged other)
	{
		return EqualityComparer<PlayerRole>.Default.Equals(this.<OldValue>k__BackingField, other.<OldValue>k__BackingField) && EqualityComparer<PlayerRole>.Default.Equals(this.<NewValue>k__BackingField, other.<NewValue>k__BackingField);
	}

	// Token: 0x060027C7 RID: 10183 RVA: 0x0006BB99 File Offset: 0x00069D99
	[CompilerGenerated]
	public void Deconstruct(out PlayerRole OldValue, out PlayerRole NewValue)
	{
		OldValue = this.OldValue;
		NewValue = this.NewValue;
	}
}
