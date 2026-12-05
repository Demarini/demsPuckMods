using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000471 RID: 1137
public readonly struct SettingsDisplayChangeRequested : IEquatable<SettingsDisplayChangeRequested>
{
	// Token: 0x060027FF RID: 10239 RVA: 0x0006C057 File Offset: 0x0006A257
	public SettingsDisplayChangeRequested(int DisplayIndex)
	{
		this.DisplayIndex = DisplayIndex;
	}

	// Token: 0x1700062D RID: 1581
	// (get) Token: 0x06002800 RID: 10240 RVA: 0x0006C060 File Offset: 0x0006A260
	// (set) Token: 0x06002801 RID: 10241 RVA: 0x0006C057 File Offset: 0x0006A257
	public int DisplayIndex { get; set; }

	// Token: 0x06002802 RID: 10242 RVA: 0x0006C068 File Offset: 0x0006A268
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SettingsDisplayChangeRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002803 RID: 10243 RVA: 0x0006C0B4 File Offset: 0x0006A2B4
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("DisplayIndex = ");
		builder.Append(this.DisplayIndex.ToString());
		return true;
	}

	// Token: 0x06002804 RID: 10244 RVA: 0x0006C0E9 File Offset: 0x0006A2E9
	[CompilerGenerated]
	public static bool operator !=(SettingsDisplayChangeRequested left, SettingsDisplayChangeRequested right)
	{
		return !(left == right);
	}

	// Token: 0x06002805 RID: 10245 RVA: 0x0006C0F5 File Offset: 0x0006A2F5
	[CompilerGenerated]
	public static bool operator ==(SettingsDisplayChangeRequested left, SettingsDisplayChangeRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002806 RID: 10246 RVA: 0x0006C0FF File Offset: 0x0006A2FF
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<int>.Default.GetHashCode(this.<DisplayIndex>k__BackingField);
	}

	// Token: 0x06002807 RID: 10247 RVA: 0x0006C111 File Offset: 0x0006A311
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is SettingsDisplayChangeRequested && this.Equals((SettingsDisplayChangeRequested)obj);
	}

	// Token: 0x06002808 RID: 10248 RVA: 0x0006C129 File Offset: 0x0006A329
	[CompilerGenerated]
	public bool Equals(SettingsDisplayChangeRequested other)
	{
		return EqualityComparer<int>.Default.Equals(this.<DisplayIndex>k__BackingField, other.<DisplayIndex>k__BackingField);
	}

	// Token: 0x06002809 RID: 10249 RVA: 0x0006C141 File Offset: 0x0006A341
	[CompilerGenerated]
	public void Deconstruct(out int DisplayIndex)
	{
		DisplayIndex = this.DisplayIndex;
	}
}
