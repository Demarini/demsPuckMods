using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000061 RID: 97
public readonly struct MusicPlaybackState : IEquatable<MusicPlaybackState>
{
	// Token: 0x1700007C RID: 124
	// (get) Token: 0x060002FD RID: 765 RVA: 0x00009601 File Offset: 0x00007801
	// (set) Token: 0x060002FE RID: 766 RVA: 0x00009609 File Offset: 0x00007809
	public Song Song { get; set; }

	// Token: 0x1700007D RID: 125
	// (get) Token: 0x060002FF RID: 767 RVA: 0x00009612 File Offset: 0x00007812
	// (set) Token: 0x06000300 RID: 768 RVA: 0x0000961A File Offset: 0x0000781A
	public bool IsServerDriven { get; set; }

	// Token: 0x1700007E RID: 126
	// (get) Token: 0x06000301 RID: 769 RVA: 0x00009623 File Offset: 0x00007823
	// (set) Token: 0x06000302 RID: 770 RVA: 0x0000962B File Offset: 0x0000782B
	public bool HasSongs { get; set; }

	// Token: 0x1700007F RID: 127
	// (get) Token: 0x06000303 RID: 771 RVA: 0x00009634 File Offset: 0x00007834
	// (set) Token: 0x06000304 RID: 772 RVA: 0x0000963C File Offset: 0x0000783C
	public bool IsPlaying { get; set; }

	// Token: 0x06000305 RID: 773 RVA: 0x00009648 File Offset: 0x00007848
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("MusicPlaybackState");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000306 RID: 774 RVA: 0x00009694 File Offset: 0x00007894
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Song = ");
		builder.Append(this.Song);
		builder.Append(", IsServerDriven = ");
		builder.Append(this.IsServerDriven.ToString());
		builder.Append(", HasSongs = ");
		builder.Append(this.HasSongs.ToString());
		builder.Append(", IsPlaying = ");
		builder.Append(this.IsPlaying.ToString());
		return true;
	}

	// Token: 0x06000307 RID: 775 RVA: 0x00009730 File Offset: 0x00007930
	[CompilerGenerated]
	public static bool operator !=(MusicPlaybackState left, MusicPlaybackState right)
	{
		return !(left == right);
	}

	// Token: 0x06000308 RID: 776 RVA: 0x0000973C File Offset: 0x0000793C
	[CompilerGenerated]
	public static bool operator ==(MusicPlaybackState left, MusicPlaybackState right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000309 RID: 777 RVA: 0x00009748 File Offset: 0x00007948
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((EqualityComparer<Song>.Default.GetHashCode(this.<Song>k__BackingField) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<IsServerDriven>k__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<HasSongs>k__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<IsPlaying>k__BackingField);
	}

	// Token: 0x0600030A RID: 778 RVA: 0x000097AA File Offset: 0x000079AA
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is MusicPlaybackState && this.Equals((MusicPlaybackState)obj);
	}

	// Token: 0x0600030B RID: 779 RVA: 0x000097C4 File Offset: 0x000079C4
	[CompilerGenerated]
	public bool Equals(MusicPlaybackState other)
	{
		return EqualityComparer<Song>.Default.Equals(this.<Song>k__BackingField, other.<Song>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<IsServerDriven>k__BackingField, other.<IsServerDriven>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<HasSongs>k__BackingField, other.<HasSongs>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<IsPlaying>k__BackingField, other.<IsPlaying>k__BackingField);
	}
}
