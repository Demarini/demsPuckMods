using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000459 RID: 1113
public readonly struct HideServerIdentityChanged : IEquatable<HideServerIdentityChanged>
{
	// Token: 0x060026CD RID: 9933 RVA: 0x00069EBF File Offset: 0x000680BF
	public HideServerIdentityChanged(bool OldValue, bool NewValue)
	{
		this.OldValue = OldValue;
		this.NewValue = NewValue;
	}

	// Token: 0x17000600 RID: 1536
	// (get) Token: 0x060026CE RID: 9934 RVA: 0x00069ECF File Offset: 0x000680CF
	// (set) Token: 0x060026CF RID: 9935 RVA: 0x00069ED7 File Offset: 0x000680D7
	public bool OldValue { get; set; }

	// Token: 0x17000601 RID: 1537
	// (get) Token: 0x060026D0 RID: 9936 RVA: 0x00069EE0 File Offset: 0x000680E0
	// (set) Token: 0x060026D1 RID: 9937 RVA: 0x00069EE8 File Offset: 0x000680E8
	public bool NewValue { get; set; }

	// Token: 0x060026D2 RID: 9938 RVA: 0x00069EF4 File Offset: 0x000680F4
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("HideServerIdentityChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060026D3 RID: 9939 RVA: 0x00069F40 File Offset: 0x00068140
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldValue = ");
		builder.Append(this.OldValue.ToString());
		builder.Append(", NewValue = ");
		builder.Append(this.NewValue.ToString());
		return true;
	}

	// Token: 0x060026D4 RID: 9940 RVA: 0x00069F9C File Offset: 0x0006819C
	[CompilerGenerated]
	public static bool operator !=(HideServerIdentityChanged left, HideServerIdentityChanged right)
	{
		return !(left == right);
	}

	// Token: 0x060026D5 RID: 9941 RVA: 0x00069FA8 File Offset: 0x000681A8
	[CompilerGenerated]
	public static bool operator ==(HideServerIdentityChanged left, HideServerIdentityChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x060026D6 RID: 9942 RVA: 0x00069FB2 File Offset: 0x000681B2
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<bool>.Default.GetHashCode(this.<OldValue>k__BackingField) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<NewValue>k__BackingField);
	}

	// Token: 0x060026D7 RID: 9943 RVA: 0x00069FDB File Offset: 0x000681DB
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is HideServerIdentityChanged && this.Equals((HideServerIdentityChanged)obj);
	}

	// Token: 0x060026D8 RID: 9944 RVA: 0x00069FF3 File Offset: 0x000681F3
	[CompilerGenerated]
	public bool Equals(HideServerIdentityChanged other)
	{
		return EqualityComparer<bool>.Default.Equals(this.<OldValue>k__BackingField, other.<OldValue>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<NewValue>k__BackingField, other.<NewValue>k__BackingField);
	}

	// Token: 0x060026D9 RID: 9945 RVA: 0x0006A025 File Offset: 0x00068225
	[CompilerGenerated]
	public void Deconstruct(out bool OldValue, out bool NewValue)
	{
		OldValue = this.OldValue;
		NewValue = this.NewValue;
	}
}
