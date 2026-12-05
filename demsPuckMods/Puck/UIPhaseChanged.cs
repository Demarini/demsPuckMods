using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000009 RID: 9
public readonly struct UIPhaseChanged : IEquatable<UIPhaseChanged>
{
	// Token: 0x0600002B RID: 43 RVA: 0x0000249B File Offset: 0x0000069B
	public UIPhaseChanged(UIPhase OldUIPhase, UIPhase NewUIPhase)
	{
		this.OldUIPhase = OldUIPhase;
		this.NewUIPhase = NewUIPhase;
	}

	// Token: 0x17000006 RID: 6
	// (get) Token: 0x0600002C RID: 44 RVA: 0x000024AB File Offset: 0x000006AB
	// (set) Token: 0x0600002D RID: 45 RVA: 0x000024B3 File Offset: 0x000006B3
	public UIPhase OldUIPhase { get; set; }

	// Token: 0x17000007 RID: 7
	// (get) Token: 0x0600002E RID: 46 RVA: 0x000024BC File Offset: 0x000006BC
	// (set) Token: 0x0600002F RID: 47 RVA: 0x000024C4 File Offset: 0x000006C4
	public UIPhase NewUIPhase { get; set; }

	// Token: 0x06000030 RID: 48 RVA: 0x000024D0 File Offset: 0x000006D0
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("UIPhaseChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000031 RID: 49 RVA: 0x0000251C File Offset: 0x0000071C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldUIPhase = ");
		builder.Append(this.OldUIPhase.ToString());
		builder.Append(", NewUIPhase = ");
		builder.Append(this.NewUIPhase.ToString());
		return true;
	}

	// Token: 0x06000032 RID: 50 RVA: 0x00002578 File Offset: 0x00000778
	[CompilerGenerated]
	public static bool operator !=(UIPhaseChanged left, UIPhaseChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06000033 RID: 51 RVA: 0x00002584 File Offset: 0x00000784
	[CompilerGenerated]
	public static bool operator ==(UIPhaseChanged left, UIPhaseChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000034 RID: 52 RVA: 0x0000258E File Offset: 0x0000078E
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<UIPhase>.Default.GetHashCode(this.<OldUIPhase>k__BackingField) * -1521134295 + EqualityComparer<UIPhase>.Default.GetHashCode(this.<NewUIPhase>k__BackingField);
	}

	// Token: 0x06000035 RID: 53 RVA: 0x000025B7 File Offset: 0x000007B7
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is UIPhaseChanged && this.Equals((UIPhaseChanged)obj);
	}

	// Token: 0x06000036 RID: 54 RVA: 0x000025CF File Offset: 0x000007CF
	[CompilerGenerated]
	public bool Equals(UIPhaseChanged other)
	{
		return EqualityComparer<UIPhase>.Default.Equals(this.<OldUIPhase>k__BackingField, other.<OldUIPhase>k__BackingField) && EqualityComparer<UIPhase>.Default.Equals(this.<NewUIPhase>k__BackingField, other.<NewUIPhase>k__BackingField);
	}

	// Token: 0x06000037 RID: 55 RVA: 0x00002601 File Offset: 0x00000801
	[CompilerGenerated]
	public void Deconstruct(out UIPhase OldUIPhase, out UIPhase NewUIPhase)
	{
		OldUIPhase = this.OldUIPhase;
		NewUIPhase = this.NewUIPhase;
	}
}
