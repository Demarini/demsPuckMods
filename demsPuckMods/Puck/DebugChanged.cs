using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000448 RID: 1096
public readonly struct DebugChanged : IEquatable<DebugChanged>
{
	// Token: 0x060025EC RID: 9708 RVA: 0x000684C3 File Offset: 0x000666C3
	public DebugChanged(DebugMode OldValue, DebugMode NewValue)
	{
		this.OldValue = OldValue;
		this.NewValue = NewValue;
	}

	// Token: 0x170005DC RID: 1500
	// (get) Token: 0x060025ED RID: 9709 RVA: 0x000684D3 File Offset: 0x000666D3
	// (set) Token: 0x060025EE RID: 9710 RVA: 0x000684DB File Offset: 0x000666DB
	public DebugMode OldValue { get; set; }

	// Token: 0x170005DD RID: 1501
	// (get) Token: 0x060025EF RID: 9711 RVA: 0x000684E4 File Offset: 0x000666E4
	// (set) Token: 0x060025F0 RID: 9712 RVA: 0x000684EC File Offset: 0x000666EC
	public DebugMode NewValue { get; set; }

	// Token: 0x060025F1 RID: 9713 RVA: 0x000684F8 File Offset: 0x000666F8
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("DebugChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060025F2 RID: 9714 RVA: 0x00068544 File Offset: 0x00066744
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldValue = ");
		builder.Append(this.OldValue.ToString());
		builder.Append(", NewValue = ");
		builder.Append(this.NewValue.ToString());
		return true;
	}

	// Token: 0x060025F3 RID: 9715 RVA: 0x000685A0 File Offset: 0x000667A0
	[CompilerGenerated]
	public static bool operator !=(DebugChanged left, DebugChanged right)
	{
		return !(left == right);
	}

	// Token: 0x060025F4 RID: 9716 RVA: 0x000685AC File Offset: 0x000667AC
	[CompilerGenerated]
	public static bool operator ==(DebugChanged left, DebugChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x060025F5 RID: 9717 RVA: 0x000685B6 File Offset: 0x000667B6
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<DebugMode>.Default.GetHashCode(this.<OldValue>k__BackingField) * -1521134295 + EqualityComparer<DebugMode>.Default.GetHashCode(this.<NewValue>k__BackingField);
	}

	// Token: 0x060025F6 RID: 9718 RVA: 0x000685DF File Offset: 0x000667DF
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is DebugChanged && this.Equals((DebugChanged)obj);
	}

	// Token: 0x060025F7 RID: 9719 RVA: 0x000685F7 File Offset: 0x000667F7
	[CompilerGenerated]
	public bool Equals(DebugChanged other)
	{
		return EqualityComparer<DebugMode>.Default.Equals(this.<OldValue>k__BackingField, other.<OldValue>k__BackingField) && EqualityComparer<DebugMode>.Default.Equals(this.<NewValue>k__BackingField, other.<NewValue>k__BackingField);
	}

	// Token: 0x060025F8 RID: 9720 RVA: 0x00068629 File Offset: 0x00066829
	[CompilerGenerated]
	public void Deconstruct(out DebugMode OldValue, out DebugMode NewValue)
	{
		OldValue = this.OldValue;
		NewValue = this.NewValue;
	}
}
