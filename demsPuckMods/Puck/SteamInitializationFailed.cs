using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020004CE RID: 1230
public readonly struct SteamInitializationFailed : IEquatable<SteamInitializationFailed>
{
	// Token: 0x06002CC1 RID: 11457 RVA: 0x000748EE File Offset: 0x00072AEE
	public SteamInitializationFailed(int Attempts)
	{
		this.Attempts = Attempts;
	}

	// Token: 0x170006D5 RID: 1749
	// (get) Token: 0x06002CC2 RID: 11458 RVA: 0x000748F7 File Offset: 0x00072AF7
	// (set) Token: 0x06002CC3 RID: 11459 RVA: 0x000748EE File Offset: 0x00072AEE
	public int Attempts { get; set; }

	// Token: 0x06002CC4 RID: 11460 RVA: 0x00074900 File Offset: 0x00072B00
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SteamInitializationFailed");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002CC5 RID: 11461 RVA: 0x0007494C File Offset: 0x00072B4C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Attempts = ");
		builder.Append(this.Attempts.ToString());
		return true;
	}

	// Token: 0x06002CC6 RID: 11462 RVA: 0x00074981 File Offset: 0x00072B81
	[CompilerGenerated]
	public static bool operator !=(SteamInitializationFailed left, SteamInitializationFailed right)
	{
		return !(left == right);
	}

	// Token: 0x06002CC7 RID: 11463 RVA: 0x0007498D File Offset: 0x00072B8D
	[CompilerGenerated]
	public static bool operator ==(SteamInitializationFailed left, SteamInitializationFailed right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002CC8 RID: 11464 RVA: 0x00074997 File Offset: 0x00072B97
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<int>.Default.GetHashCode(this.<Attempts>k__BackingField);
	}

	// Token: 0x06002CC9 RID: 11465 RVA: 0x000749A9 File Offset: 0x00072BA9
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is SteamInitializationFailed && this.Equals((SteamInitializationFailed)obj);
	}

	// Token: 0x06002CCA RID: 11466 RVA: 0x000749C1 File Offset: 0x00072BC1
	[CompilerGenerated]
	public bool Equals(SteamInitializationFailed other)
	{
		return EqualityComparer<int>.Default.Equals(this.<Attempts>k__BackingField, other.<Attempts>k__BackingField);
	}

	// Token: 0x06002CCB RID: 11467 RVA: 0x000749D9 File Offset: 0x00072BD9
	[CompilerGenerated]
	public void Deconstruct(out int Attempts)
	{
		Attempts = this.Attempts;
	}
}
