using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000008 RID: 8
public readonly struct UIStateChanged : IEquatable<UIStateChanged>
{
	// Token: 0x0600001E RID: 30 RVA: 0x0000231B File Offset: 0x0000051B
	public UIStateChanged(UIState OldUIState, UIState NewUIState)
	{
		this.OldUIState = OldUIState;
		this.NewUIState = NewUIState;
	}

	// Token: 0x17000004 RID: 4
	// (get) Token: 0x0600001F RID: 31 RVA: 0x0000232B File Offset: 0x0000052B
	// (set) Token: 0x06000020 RID: 32 RVA: 0x00002333 File Offset: 0x00000533
	public UIState OldUIState { get; set; }

	// Token: 0x17000005 RID: 5
	// (get) Token: 0x06000021 RID: 33 RVA: 0x0000233C File Offset: 0x0000053C
	// (set) Token: 0x06000022 RID: 34 RVA: 0x00002344 File Offset: 0x00000544
	public UIState NewUIState { get; set; }

	// Token: 0x06000023 RID: 35 RVA: 0x00002350 File Offset: 0x00000550
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("UIStateChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000024 RID: 36 RVA: 0x0000239C File Offset: 0x0000059C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldUIState = ");
		builder.Append(this.OldUIState.ToString());
		builder.Append(", NewUIState = ");
		builder.Append(this.NewUIState.ToString());
		return true;
	}

	// Token: 0x06000025 RID: 37 RVA: 0x000023F8 File Offset: 0x000005F8
	[CompilerGenerated]
	public static bool operator !=(UIStateChanged left, UIStateChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06000026 RID: 38 RVA: 0x00002404 File Offset: 0x00000604
	[CompilerGenerated]
	public static bool operator ==(UIStateChanged left, UIStateChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000027 RID: 39 RVA: 0x0000240E File Offset: 0x0000060E
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<UIState>.Default.GetHashCode(this.<OldUIState>k__BackingField) * -1521134295 + EqualityComparer<UIState>.Default.GetHashCode(this.<NewUIState>k__BackingField);
	}

	// Token: 0x06000028 RID: 40 RVA: 0x00002437 File Offset: 0x00000637
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is UIStateChanged && this.Equals((UIStateChanged)obj);
	}

	// Token: 0x06000029 RID: 41 RVA: 0x0000244F File Offset: 0x0000064F
	[CompilerGenerated]
	public bool Equals(UIStateChanged other)
	{
		return EqualityComparer<UIState>.Default.Equals(this.<OldUIState>k__BackingField, other.<OldUIState>k__BackingField) && EqualityComparer<UIState>.Default.Equals(this.<NewUIState>k__BackingField, other.<NewUIState>k__BackingField);
	}

	// Token: 0x0600002A RID: 42 RVA: 0x00002481 File Offset: 0x00000681
	[CompilerGenerated]
	public void Deconstruct(out UIState OldUIState, out UIState NewUIState)
	{
		OldUIState = this.OldUIState;
		NewUIState = this.NewUIState;
	}
}
