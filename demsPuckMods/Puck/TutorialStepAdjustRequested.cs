using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200052D RID: 1325
public readonly struct TutorialStepAdjustRequested : IEquatable<TutorialStepAdjustRequested>
{
	// Token: 0x06002F89 RID: 12169 RVA: 0x0007B71B File Offset: 0x0007991B
	public TutorialStepAdjustRequested(int Direction)
	{
		this.Direction = Direction;
	}

	// Token: 0x17000735 RID: 1845
	// (get) Token: 0x06002F8A RID: 12170 RVA: 0x0007B724 File Offset: 0x00079924
	// (set) Token: 0x06002F8B RID: 12171 RVA: 0x0007B71B File Offset: 0x0007991B
	public int Direction { get; set; }

	// Token: 0x06002F8C RID: 12172 RVA: 0x0007B72C File Offset: 0x0007992C
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("TutorialStepAdjustRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002F8D RID: 12173 RVA: 0x0007B778 File Offset: 0x00079978
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Direction = ");
		builder.Append(this.Direction.ToString());
		return true;
	}

	// Token: 0x06002F8E RID: 12174 RVA: 0x0007B7AD File Offset: 0x000799AD
	[CompilerGenerated]
	public static bool operator !=(TutorialStepAdjustRequested left, TutorialStepAdjustRequested right)
	{
		return !(left == right);
	}

	// Token: 0x06002F8F RID: 12175 RVA: 0x0007B7B9 File Offset: 0x000799B9
	[CompilerGenerated]
	public static bool operator ==(TutorialStepAdjustRequested left, TutorialStepAdjustRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002F90 RID: 12176 RVA: 0x0007B7C3 File Offset: 0x000799C3
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<int>.Default.GetHashCode(this.<Direction>k__BackingField);
	}

	// Token: 0x06002F91 RID: 12177 RVA: 0x0007B7D5 File Offset: 0x000799D5
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is TutorialStepAdjustRequested && this.Equals((TutorialStepAdjustRequested)obj);
	}

	// Token: 0x06002F92 RID: 12178 RVA: 0x0007B7ED File Offset: 0x000799ED
	[CompilerGenerated]
	public bool Equals(TutorialStepAdjustRequested other)
	{
		return EqualityComparer<int>.Default.Equals(this.<Direction>k__BackingField, other.<Direction>k__BackingField);
	}

	// Token: 0x06002F93 RID: 12179 RVA: 0x0007B805 File Offset: 0x00079A05
	[CompilerGenerated]
	public void Deconstruct(out int Direction)
	{
		Direction = this.Direction;
	}
}
