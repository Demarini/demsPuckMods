using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000051 RID: 81
public readonly struct MusicPlayingChanged : IEquatable<MusicPlayingChanged>
{
	// Token: 0x06000241 RID: 577 RVA: 0x0000713B File Offset: 0x0000533B
	public MusicPlayingChanged(bool IsPlaying)
	{
		this.IsPlaying = IsPlaying;
	}

	// Token: 0x17000065 RID: 101
	// (get) Token: 0x06000242 RID: 578 RVA: 0x00007144 File Offset: 0x00005344
	// (set) Token: 0x06000243 RID: 579 RVA: 0x0000713B File Offset: 0x0000533B
	public bool IsPlaying { get; set; }

	// Token: 0x06000244 RID: 580 RVA: 0x0000714C File Offset: 0x0000534C
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("MusicPlayingChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000245 RID: 581 RVA: 0x00007198 File Offset: 0x00005398
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("IsPlaying = ");
		builder.Append(this.IsPlaying.ToString());
		return true;
	}

	// Token: 0x06000246 RID: 582 RVA: 0x000071CD File Offset: 0x000053CD
	[CompilerGenerated]
	public static bool operator !=(MusicPlayingChanged left, MusicPlayingChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06000247 RID: 583 RVA: 0x000071D9 File Offset: 0x000053D9
	[CompilerGenerated]
	public static bool operator ==(MusicPlayingChanged left, MusicPlayingChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000248 RID: 584 RVA: 0x000071E3 File Offset: 0x000053E3
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<bool>.Default.GetHashCode(this.<IsPlaying>k__BackingField);
	}

	// Token: 0x06000249 RID: 585 RVA: 0x000071F5 File Offset: 0x000053F5
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is MusicPlayingChanged && this.Equals((MusicPlayingChanged)obj);
	}

	// Token: 0x0600024A RID: 586 RVA: 0x0000720D File Offset: 0x0000540D
	[CompilerGenerated]
	public bool Equals(MusicPlayingChanged other)
	{
		return EqualityComparer<bool>.Default.Equals(this.<IsPlaying>k__BackingField, other.<IsPlaying>k__BackingField);
	}

	// Token: 0x0600024B RID: 587 RVA: 0x00007225 File Offset: 0x00005425
	[CompilerGenerated]
	public void Deconstruct(out bool IsPlaying)
	{
		IsPlaying = this.IsPlaying;
	}
}
