using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200000B RID: 11
public readonly struct IsMouseOverUIChanged : IEquatable<IsMouseOverUIChanged>
{
	// Token: 0x06000045 RID: 69 RVA: 0x00002793 File Offset: 0x00000993
	public IsMouseOverUIChanged(bool OldIsMouseOverUI, bool NewIsMouseOverUI)
	{
		this.OldIsMouseOverUI = OldIsMouseOverUI;
		this.NewIsMouseOverUI = NewIsMouseOverUI;
	}

	// Token: 0x1700000A RID: 10
	// (get) Token: 0x06000046 RID: 70 RVA: 0x000027A3 File Offset: 0x000009A3
	// (set) Token: 0x06000047 RID: 71 RVA: 0x000027AB File Offset: 0x000009AB
	public bool OldIsMouseOverUI { get; set; }

	// Token: 0x1700000B RID: 11
	// (get) Token: 0x06000048 RID: 72 RVA: 0x000027B4 File Offset: 0x000009B4
	// (set) Token: 0x06000049 RID: 73 RVA: 0x000027BC File Offset: 0x000009BC
	public bool NewIsMouseOverUI { get; set; }

	// Token: 0x0600004A RID: 74 RVA: 0x000027C8 File Offset: 0x000009C8
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("IsMouseOverUIChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x0600004B RID: 75 RVA: 0x00002814 File Offset: 0x00000A14
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldIsMouseOverUI = ");
		builder.Append(this.OldIsMouseOverUI.ToString());
		builder.Append(", NewIsMouseOverUI = ");
		builder.Append(this.NewIsMouseOverUI.ToString());
		return true;
	}

	// Token: 0x0600004C RID: 76 RVA: 0x00002870 File Offset: 0x00000A70
	[CompilerGenerated]
	public static bool operator !=(IsMouseOverUIChanged left, IsMouseOverUIChanged right)
	{
		return !(left == right);
	}

	// Token: 0x0600004D RID: 77 RVA: 0x0000287C File Offset: 0x00000A7C
	[CompilerGenerated]
	public static bool operator ==(IsMouseOverUIChanged left, IsMouseOverUIChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600004E RID: 78 RVA: 0x00002886 File Offset: 0x00000A86
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<bool>.Default.GetHashCode(this.<OldIsMouseOverUI>k__BackingField) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<NewIsMouseOverUI>k__BackingField);
	}

	// Token: 0x0600004F RID: 79 RVA: 0x000028AF File Offset: 0x00000AAF
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is IsMouseOverUIChanged && this.Equals((IsMouseOverUIChanged)obj);
	}

	// Token: 0x06000050 RID: 80 RVA: 0x000028C7 File Offset: 0x00000AC7
	[CompilerGenerated]
	public bool Equals(IsMouseOverUIChanged other)
	{
		return EqualityComparer<bool>.Default.Equals(this.<OldIsMouseOverUI>k__BackingField, other.<OldIsMouseOverUI>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<NewIsMouseOverUI>k__BackingField, other.<NewIsMouseOverUI>k__BackingField);
	}

	// Token: 0x06000051 RID: 81 RVA: 0x000028F9 File Offset: 0x00000AF9
	[CompilerGenerated]
	public void Deconstruct(out bool OldIsMouseOverUI, out bool NewIsMouseOverUI)
	{
		OldIsMouseOverUI = this.OldIsMouseOverUI;
		NewIsMouseOverUI = this.NewIsMouseOverUI;
	}
}
