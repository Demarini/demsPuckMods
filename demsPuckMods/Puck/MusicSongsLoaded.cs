using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000053 RID: 83
public readonly struct MusicSongsLoaded : IEquatable<MusicSongsLoaded>
{
	// Token: 0x06000259 RID: 601 RVA: 0x00007399 File Offset: 0x00005599
	public MusicSongsLoaded(bool HasSongs)
	{
		this.HasSongs = HasSongs;
	}

	// Token: 0x17000068 RID: 104
	// (get) Token: 0x0600025A RID: 602 RVA: 0x000073A2 File Offset: 0x000055A2
	// (set) Token: 0x0600025B RID: 603 RVA: 0x00007399 File Offset: 0x00005599
	public bool HasSongs { get; set; }

	// Token: 0x0600025C RID: 604 RVA: 0x000073AC File Offset: 0x000055AC
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("MusicSongsLoaded");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x0600025D RID: 605 RVA: 0x000073F8 File Offset: 0x000055F8
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("HasSongs = ");
		builder.Append(this.HasSongs.ToString());
		return true;
	}

	// Token: 0x0600025E RID: 606 RVA: 0x0000742D File Offset: 0x0000562D
	[CompilerGenerated]
	public static bool operator !=(MusicSongsLoaded left, MusicSongsLoaded right)
	{
		return !(left == right);
	}

	// Token: 0x0600025F RID: 607 RVA: 0x00007439 File Offset: 0x00005639
	[CompilerGenerated]
	public static bool operator ==(MusicSongsLoaded left, MusicSongsLoaded right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000260 RID: 608 RVA: 0x00007443 File Offset: 0x00005643
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<bool>.Default.GetHashCode(this.<HasSongs>k__BackingField);
	}

	// Token: 0x06000261 RID: 609 RVA: 0x00007455 File Offset: 0x00005655
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is MusicSongsLoaded && this.Equals((MusicSongsLoaded)obj);
	}

	// Token: 0x06000262 RID: 610 RVA: 0x0000746D File Offset: 0x0000566D
	[CompilerGenerated]
	public bool Equals(MusicSongsLoaded other)
	{
		return EqualityComparer<bool>.Default.Equals(this.<HasSongs>k__BackingField, other.<HasSongs>k__BackingField);
	}

	// Token: 0x06000263 RID: 611 RVA: 0x00007485 File Offset: 0x00005685
	[CompilerGenerated]
	public void Deconstruct(out bool HasSongs)
	{
		HasSongs = this.HasSongs;
	}
}
