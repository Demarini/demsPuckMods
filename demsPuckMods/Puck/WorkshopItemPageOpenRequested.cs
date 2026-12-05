using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020004D8 RID: 1240
public readonly struct WorkshopItemPageOpenRequested : IEquatable<WorkshopItemPageOpenRequested>
{
	// Token: 0x06002D20 RID: 11552 RVA: 0x00075366 File Offset: 0x00073566
	public WorkshopItemPageOpenRequested(string Id)
	{
		this.Id = Id;
	}

	// Token: 0x170006E5 RID: 1765
	// (get) Token: 0x06002D21 RID: 11553 RVA: 0x0007536F File Offset: 0x0007356F
	// (set) Token: 0x06002D22 RID: 11554 RVA: 0x00075366 File Offset: 0x00073566
	public string Id { get; set; }

	// Token: 0x06002D23 RID: 11555 RVA: 0x00075378 File Offset: 0x00073578
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("WorkshopItemPageOpenRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002D24 RID: 11556 RVA: 0x000753C4 File Offset: 0x000735C4
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Id = ");
		builder.Append(this.Id);
		return true;
	}

	// Token: 0x06002D25 RID: 11557 RVA: 0x000753E0 File Offset: 0x000735E0
	[CompilerGenerated]
	public static bool operator !=(WorkshopItemPageOpenRequested left, WorkshopItemPageOpenRequested right)
	{
		return !(left == right);
	}

	// Token: 0x06002D26 RID: 11558 RVA: 0x000753EC File Offset: 0x000735EC
	[CompilerGenerated]
	public static bool operator ==(WorkshopItemPageOpenRequested left, WorkshopItemPageOpenRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002D27 RID: 11559 RVA: 0x000753F6 File Offset: 0x000735F6
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<string>.Default.GetHashCode(this.<Id>k__BackingField);
	}

	// Token: 0x06002D28 RID: 11560 RVA: 0x00075408 File Offset: 0x00073608
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is WorkshopItemPageOpenRequested && this.Equals((WorkshopItemPageOpenRequested)obj);
	}

	// Token: 0x06002D29 RID: 11561 RVA: 0x00075420 File Offset: 0x00073620
	[CompilerGenerated]
	public bool Equals(WorkshopItemPageOpenRequested other)
	{
		return EqualityComparer<string>.Default.Equals(this.<Id>k__BackingField, other.<Id>k__BackingField);
	}

	// Token: 0x06002D2A RID: 11562 RVA: 0x00075438 File Offset: 0x00073638
	[CompilerGenerated]
	public void Deconstruct(out string Id)
	{
		Id = this.Id;
	}
}
