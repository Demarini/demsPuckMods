using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000453 RID: 1107
public readonly struct PracticePuckSpawnLocationChanged : IEquatable<PracticePuckSpawnLocationChanged>
{
	// Token: 0x0600267B RID: 9851 RVA: 0x000694EB File Offset: 0x000676EB
	public PracticePuckSpawnLocationChanged(PuckSpawnLocation OldValue, PuckSpawnLocation NewValue)
	{
		this.OldValue = OldValue;
		this.NewValue = NewValue;
	}

	// Token: 0x170005F2 RID: 1522
	// (get) Token: 0x0600267C RID: 9852 RVA: 0x000694FB File Offset: 0x000676FB
	// (set) Token: 0x0600267D RID: 9853 RVA: 0x00069503 File Offset: 0x00067703
	public PuckSpawnLocation OldValue { get; set; }

	// Token: 0x170005F3 RID: 1523
	// (get) Token: 0x0600267E RID: 9854 RVA: 0x0006950C File Offset: 0x0006770C
	// (set) Token: 0x0600267F RID: 9855 RVA: 0x00069514 File Offset: 0x00067714
	public PuckSpawnLocation NewValue { get; set; }

	// Token: 0x06002680 RID: 9856 RVA: 0x00069520 File Offset: 0x00067720
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PracticePuckSpawnLocationChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002681 RID: 9857 RVA: 0x0006956C File Offset: 0x0006776C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldValue = ");
		builder.Append(this.OldValue.ToString());
		builder.Append(", NewValue = ");
		builder.Append(this.NewValue.ToString());
		return true;
	}

	// Token: 0x06002682 RID: 9858 RVA: 0x000695C8 File Offset: 0x000677C8
	[CompilerGenerated]
	public static bool operator !=(PracticePuckSpawnLocationChanged left, PracticePuckSpawnLocationChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06002683 RID: 9859 RVA: 0x000695D4 File Offset: 0x000677D4
	[CompilerGenerated]
	public static bool operator ==(PracticePuckSpawnLocationChanged left, PracticePuckSpawnLocationChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002684 RID: 9860 RVA: 0x000695DE File Offset: 0x000677DE
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<PuckSpawnLocation>.Default.GetHashCode(this.<OldValue>k__BackingField) * -1521134295 + EqualityComparer<PuckSpawnLocation>.Default.GetHashCode(this.<NewValue>k__BackingField);
	}

	// Token: 0x06002685 RID: 9861 RVA: 0x00069607 File Offset: 0x00067807
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PracticePuckSpawnLocationChanged && this.Equals((PracticePuckSpawnLocationChanged)obj);
	}

	// Token: 0x06002686 RID: 9862 RVA: 0x0006961F File Offset: 0x0006781F
	[CompilerGenerated]
	public bool Equals(PracticePuckSpawnLocationChanged other)
	{
		return EqualityComparer<PuckSpawnLocation>.Default.Equals(this.<OldValue>k__BackingField, other.<OldValue>k__BackingField) && EqualityComparer<PuckSpawnLocation>.Default.Equals(this.<NewValue>k__BackingField, other.<NewValue>k__BackingField);
	}

	// Token: 0x06002687 RID: 9863 RVA: 0x00069651 File Offset: 0x00067851
	[CompilerGenerated]
	public void Deconstruct(out PuckSpawnLocation OldValue, out PuckSpawnLocation NewValue)
	{
		OldValue = this.OldValue;
		NewValue = this.NewValue;
	}
}
