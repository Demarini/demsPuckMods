using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020001DD RID: 477
public readonly struct Disconnected : IClientEvent, IEquatable<Disconnected>
{
	// Token: 0x06000E38 RID: 3640 RVA: 0x0001EEBB File Offset: 0x0001D0BB
	public Disconnected(Disconnection Disconnection)
	{
		this.Disconnection = Disconnection;
	}

	// Token: 0x17000285 RID: 645
	// (get) Token: 0x06000E39 RID: 3641 RVA: 0x0001EEC4 File Offset: 0x0001D0C4
	// (set) Token: 0x06000E3A RID: 3642 RVA: 0x0001EEBB File Offset: 0x0001D0BB
	public Disconnection Disconnection { get; set; }

	// Token: 0x06000E3B RID: 3643 RVA: 0x0001EECC File Offset: 0x0001D0CC
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("Disconnected");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000E3C RID: 3644 RVA: 0x0001EF18 File Offset: 0x0001D118
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Disconnection = ");
		builder.Append(this.Disconnection);
		return true;
	}

	// Token: 0x06000E3D RID: 3645 RVA: 0x0001EF34 File Offset: 0x0001D134
	[CompilerGenerated]
	public static bool operator !=(Disconnected left, Disconnected right)
	{
		return !(left == right);
	}

	// Token: 0x06000E3E RID: 3646 RVA: 0x0001EF40 File Offset: 0x0001D140
	[CompilerGenerated]
	public static bool operator ==(Disconnected left, Disconnected right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000E3F RID: 3647 RVA: 0x0001EF4A File Offset: 0x0001D14A
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<Disconnection>.Default.GetHashCode(this.<Disconnection>k__BackingField);
	}

	// Token: 0x06000E40 RID: 3648 RVA: 0x0001EF5C File Offset: 0x0001D15C
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is Disconnected && this.Equals((Disconnected)obj);
	}

	// Token: 0x06000E41 RID: 3649 RVA: 0x0001EF74 File Offset: 0x0001D174
	[CompilerGenerated]
	public bool Equals(Disconnected other)
	{
		return EqualityComparer<Disconnection>.Default.Equals(this.<Disconnection>k__BackingField, other.<Disconnection>k__BackingField);
	}

	// Token: 0x06000E42 RID: 3650 RVA: 0x0001EF8C File Offset: 0x0001D18C
	[CompilerGenerated]
	public void Deconstruct(out Disconnection Disconnection)
	{
		Disconnection = this.Disconnection;
	}
}
