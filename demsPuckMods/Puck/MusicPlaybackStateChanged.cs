using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000050 RID: 80
public readonly struct MusicPlaybackStateChanged : IEquatable<MusicPlaybackStateChanged>
{
	// Token: 0x06000234 RID: 564 RVA: 0x00006FBB File Offset: 0x000051BB
	public MusicPlaybackStateChanged(MusicPlaybackState OldMusicPlaybackState, MusicPlaybackState NewMusicPlaybackState)
	{
		this.OldMusicPlaybackState = OldMusicPlaybackState;
		this.NewMusicPlaybackState = NewMusicPlaybackState;
	}

	// Token: 0x17000063 RID: 99
	// (get) Token: 0x06000235 RID: 565 RVA: 0x00006FCB File Offset: 0x000051CB
	// (set) Token: 0x06000236 RID: 566 RVA: 0x00006FD3 File Offset: 0x000051D3
	public MusicPlaybackState OldMusicPlaybackState { get; set; }

	// Token: 0x17000064 RID: 100
	// (get) Token: 0x06000237 RID: 567 RVA: 0x00006FDC File Offset: 0x000051DC
	// (set) Token: 0x06000238 RID: 568 RVA: 0x00006FE4 File Offset: 0x000051E4
	public MusicPlaybackState NewMusicPlaybackState { get; set; }

	// Token: 0x06000239 RID: 569 RVA: 0x00006FF0 File Offset: 0x000051F0
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("MusicPlaybackStateChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x0600023A RID: 570 RVA: 0x0000703C File Offset: 0x0000523C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldMusicPlaybackState = ");
		builder.Append(this.OldMusicPlaybackState.ToString());
		builder.Append(", NewMusicPlaybackState = ");
		builder.Append(this.NewMusicPlaybackState.ToString());
		return true;
	}

	// Token: 0x0600023B RID: 571 RVA: 0x00007098 File Offset: 0x00005298
	[CompilerGenerated]
	public static bool operator !=(MusicPlaybackStateChanged left, MusicPlaybackStateChanged right)
	{
		return !(left == right);
	}

	// Token: 0x0600023C RID: 572 RVA: 0x000070A4 File Offset: 0x000052A4
	[CompilerGenerated]
	public static bool operator ==(MusicPlaybackStateChanged left, MusicPlaybackStateChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600023D RID: 573 RVA: 0x000070AE File Offset: 0x000052AE
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<MusicPlaybackState>.Default.GetHashCode(this.<OldMusicPlaybackState>k__BackingField) * -1521134295 + EqualityComparer<MusicPlaybackState>.Default.GetHashCode(this.<NewMusicPlaybackState>k__BackingField);
	}

	// Token: 0x0600023E RID: 574 RVA: 0x000070D7 File Offset: 0x000052D7
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is MusicPlaybackStateChanged && this.Equals((MusicPlaybackStateChanged)obj);
	}

	// Token: 0x0600023F RID: 575 RVA: 0x000070EF File Offset: 0x000052EF
	[CompilerGenerated]
	public bool Equals(MusicPlaybackStateChanged other)
	{
		return EqualityComparer<MusicPlaybackState>.Default.Equals(this.<OldMusicPlaybackState>k__BackingField, other.<OldMusicPlaybackState>k__BackingField) && EqualityComparer<MusicPlaybackState>.Default.Equals(this.<NewMusicPlaybackState>k__BackingField, other.<NewMusicPlaybackState>k__BackingField);
	}

	// Token: 0x06000240 RID: 576 RVA: 0x00007121 File Offset: 0x00005321
	[CompilerGenerated]
	public void Deconstruct(out MusicPlaybackState OldMusicPlaybackState, out MusicPlaybackState NewMusicPlaybackState)
	{
		OldMusicPlaybackState = this.OldMusicPlaybackState;
		NewMusicPlaybackState = this.NewMusicPlaybackState;
	}
}
