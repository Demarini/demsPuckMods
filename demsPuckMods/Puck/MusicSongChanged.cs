using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000052 RID: 82
public readonly struct MusicSongChanged : IEquatable<MusicSongChanged>
{
	// Token: 0x0600024C RID: 588 RVA: 0x0000722F File Offset: 0x0000542F
	public MusicSongChanged(Song Song, bool IsServerDriven)
	{
		this.Song = Song;
		this.IsServerDriven = IsServerDriven;
	}

	// Token: 0x17000066 RID: 102
	// (get) Token: 0x0600024D RID: 589 RVA: 0x0000723F File Offset: 0x0000543F
	// (set) Token: 0x0600024E RID: 590 RVA: 0x00007247 File Offset: 0x00005447
	public Song Song { get; set; }

	// Token: 0x17000067 RID: 103
	// (get) Token: 0x0600024F RID: 591 RVA: 0x00007250 File Offset: 0x00005450
	// (set) Token: 0x06000250 RID: 592 RVA: 0x00007258 File Offset: 0x00005458
	public bool IsServerDriven { get; set; }

	// Token: 0x06000251 RID: 593 RVA: 0x00007264 File Offset: 0x00005464
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("MusicSongChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000252 RID: 594 RVA: 0x000072B0 File Offset: 0x000054B0
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Song = ");
		builder.Append(this.Song);
		builder.Append(", IsServerDriven = ");
		builder.Append(this.IsServerDriven.ToString());
		return true;
	}

	// Token: 0x06000253 RID: 595 RVA: 0x000072FE File Offset: 0x000054FE
	[CompilerGenerated]
	public static bool operator !=(MusicSongChanged left, MusicSongChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06000254 RID: 596 RVA: 0x0000730A File Offset: 0x0000550A
	[CompilerGenerated]
	public static bool operator ==(MusicSongChanged left, MusicSongChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000255 RID: 597 RVA: 0x00007314 File Offset: 0x00005514
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<Song>.Default.GetHashCode(this.<Song>k__BackingField) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<IsServerDriven>k__BackingField);
	}

	// Token: 0x06000256 RID: 598 RVA: 0x0000733D File Offset: 0x0000553D
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is MusicSongChanged && this.Equals((MusicSongChanged)obj);
	}

	// Token: 0x06000257 RID: 599 RVA: 0x00007355 File Offset: 0x00005555
	[CompilerGenerated]
	public bool Equals(MusicSongChanged other)
	{
		return EqualityComparer<Song>.Default.Equals(this.<Song>k__BackingField, other.<Song>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<IsServerDriven>k__BackingField, other.<IsServerDriven>k__BackingField);
	}

	// Token: 0x06000258 RID: 600 RVA: 0x00007387 File Offset: 0x00005587
	[CompilerGenerated]
	public void Deconstruct(out Song Song, out bool IsServerDriven)
	{
		Song = this.Song;
		IsServerDriven = this.IsServerDriven;
	}
}
