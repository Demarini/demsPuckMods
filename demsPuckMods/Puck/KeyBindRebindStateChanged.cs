using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000297 RID: 663
public readonly struct KeyBindRebindStateChanged : IEquatable<KeyBindRebindStateChanged>
{
	// Token: 0x06001559 RID: 5465 RVA: 0x00032A9E File Offset: 0x00030C9E
	public KeyBindRebindStateChanged(KeyBindRebindState OldKeyBindRebindState, KeyBindRebindState NewKeyBindRebindState)
	{
		this.OldKeyBindRebindState = OldKeyBindRebindState;
		this.NewKeyBindRebindState = NewKeyBindRebindState;
	}

	// Token: 0x17000368 RID: 872
	// (get) Token: 0x0600155A RID: 5466 RVA: 0x00032AAE File Offset: 0x00030CAE
	// (set) Token: 0x0600155B RID: 5467 RVA: 0x00032AB6 File Offset: 0x00030CB6
	public KeyBindRebindState OldKeyBindRebindState { get; set; }

	// Token: 0x17000369 RID: 873
	// (get) Token: 0x0600155C RID: 5468 RVA: 0x00032ABF File Offset: 0x00030CBF
	// (set) Token: 0x0600155D RID: 5469 RVA: 0x00032AC7 File Offset: 0x00030CC7
	public KeyBindRebindState NewKeyBindRebindState { get; set; }

	// Token: 0x0600155E RID: 5470 RVA: 0x00032AD0 File Offset: 0x00030CD0
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("KeyBindRebindStateChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x0600155F RID: 5471 RVA: 0x00032B1C File Offset: 0x00030D1C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldKeyBindRebindState = ");
		builder.Append(this.OldKeyBindRebindState.ToString());
		builder.Append(", NewKeyBindRebindState = ");
		builder.Append(this.NewKeyBindRebindState.ToString());
		return true;
	}

	// Token: 0x06001560 RID: 5472 RVA: 0x00032B78 File Offset: 0x00030D78
	[CompilerGenerated]
	public static bool operator !=(KeyBindRebindStateChanged left, KeyBindRebindStateChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06001561 RID: 5473 RVA: 0x00032B84 File Offset: 0x00030D84
	[CompilerGenerated]
	public static bool operator ==(KeyBindRebindStateChanged left, KeyBindRebindStateChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001562 RID: 5474 RVA: 0x00032B8E File Offset: 0x00030D8E
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<KeyBindRebindState>.Default.GetHashCode(this.<OldKeyBindRebindState>k__BackingField) * -1521134295 + EqualityComparer<KeyBindRebindState>.Default.GetHashCode(this.<NewKeyBindRebindState>k__BackingField);
	}

	// Token: 0x06001563 RID: 5475 RVA: 0x00032BB7 File Offset: 0x00030DB7
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is KeyBindRebindStateChanged && this.Equals((KeyBindRebindStateChanged)obj);
	}

	// Token: 0x06001564 RID: 5476 RVA: 0x00032BCF File Offset: 0x00030DCF
	[CompilerGenerated]
	public bool Equals(KeyBindRebindStateChanged other)
	{
		return EqualityComparer<KeyBindRebindState>.Default.Equals(this.<OldKeyBindRebindState>k__BackingField, other.<OldKeyBindRebindState>k__BackingField) && EqualityComparer<KeyBindRebindState>.Default.Equals(this.<NewKeyBindRebindState>k__BackingField, other.<NewKeyBindRebindState>k__BackingField);
	}

	// Token: 0x06001565 RID: 5477 RVA: 0x00032C01 File Offset: 0x00030E01
	[CompilerGenerated]
	public void Deconstruct(out KeyBindRebindState OldKeyBindRebindState, out KeyBindRebindState NewKeyBindRebindState)
	{
		OldKeyBindRebindState = this.OldKeyBindRebindState;
		NewKeyBindRebindState = this.NewKeyBindRebindState;
	}
}
