using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200046C RID: 1132
public readonly struct SettingChanged : IEquatable<SettingChanged>
{
	// Token: 0x060027C8 RID: 10184 RVA: 0x0006BBAB File Offset: 0x00069DAB
	public SettingChanged(string Key)
	{
		this.Key = Key;
	}

	// Token: 0x17000628 RID: 1576
	// (get) Token: 0x060027C9 RID: 10185 RVA: 0x0006BBB4 File Offset: 0x00069DB4
	// (set) Token: 0x060027CA RID: 10186 RVA: 0x0006BBAB File Offset: 0x00069DAB
	public string Key { get; set; }

	// Token: 0x060027CB RID: 10187 RVA: 0x0006BBBC File Offset: 0x00069DBC
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SettingChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060027CC RID: 10188 RVA: 0x0006BC08 File Offset: 0x00069E08
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Key = ");
		builder.Append(this.Key);
		return true;
	}

	// Token: 0x060027CD RID: 10189 RVA: 0x0006BC24 File Offset: 0x00069E24
	[CompilerGenerated]
	public static bool operator !=(SettingChanged left, SettingChanged right)
	{
		return !(left == right);
	}

	// Token: 0x060027CE RID: 10190 RVA: 0x0006BC30 File Offset: 0x00069E30
	[CompilerGenerated]
	public static bool operator ==(SettingChanged left, SettingChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x060027CF RID: 10191 RVA: 0x0006BC3A File Offset: 0x00069E3A
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<string>.Default.GetHashCode(this.<Key>k__BackingField);
	}

	// Token: 0x060027D0 RID: 10192 RVA: 0x0006BC4C File Offset: 0x00069E4C
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is SettingChanged && this.Equals((SettingChanged)obj);
	}

	// Token: 0x060027D1 RID: 10193 RVA: 0x0006BC64 File Offset: 0x00069E64
	[CompilerGenerated]
	public bool Equals(SettingChanged other)
	{
		return EqualityComparer<string>.Default.Equals(this.<Key>k__BackingField, other.<Key>k__BackingField);
	}

	// Token: 0x060027D2 RID: 10194 RVA: 0x0006BC7C File Offset: 0x00069E7C
	[CompilerGenerated]
	public void Deconstruct(out string Key)
	{
		Key = this.Key;
	}
}
