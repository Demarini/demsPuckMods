using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200004F RID: 79
public readonly struct MusicStateChanged : IEveryoneEvent, IEquatable<MusicStateChanged>
{
	// Token: 0x06000227 RID: 551 RVA: 0x00006E3B File Offset: 0x0000503B
	public MusicStateChanged(MusicState OldMusicState, MusicState NewMusicState)
	{
		this.OldMusicState = OldMusicState;
		this.NewMusicState = NewMusicState;
	}

	// Token: 0x17000061 RID: 97
	// (get) Token: 0x06000228 RID: 552 RVA: 0x00006E4B File Offset: 0x0000504B
	// (set) Token: 0x06000229 RID: 553 RVA: 0x00006E53 File Offset: 0x00005053
	public MusicState OldMusicState { get; set; }

	// Token: 0x17000062 RID: 98
	// (get) Token: 0x0600022A RID: 554 RVA: 0x00006E5C File Offset: 0x0000505C
	// (set) Token: 0x0600022B RID: 555 RVA: 0x00006E64 File Offset: 0x00005064
	public MusicState NewMusicState { get; set; }

	// Token: 0x0600022C RID: 556 RVA: 0x00006E70 File Offset: 0x00005070
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("MusicStateChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x0600022D RID: 557 RVA: 0x00006EBC File Offset: 0x000050BC
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldMusicState = ");
		builder.Append(this.OldMusicState.ToString());
		builder.Append(", NewMusicState = ");
		builder.Append(this.NewMusicState.ToString());
		return true;
	}

	// Token: 0x0600022E RID: 558 RVA: 0x00006F18 File Offset: 0x00005118
	[CompilerGenerated]
	public static bool operator !=(MusicStateChanged left, MusicStateChanged right)
	{
		return !(left == right);
	}

	// Token: 0x0600022F RID: 559 RVA: 0x00006F24 File Offset: 0x00005124
	[CompilerGenerated]
	public static bool operator ==(MusicStateChanged left, MusicStateChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000230 RID: 560 RVA: 0x00006F2E File Offset: 0x0000512E
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<MusicState>.Default.GetHashCode(this.<OldMusicState>k__BackingField) * -1521134295 + EqualityComparer<MusicState>.Default.GetHashCode(this.<NewMusicState>k__BackingField);
	}

	// Token: 0x06000231 RID: 561 RVA: 0x00006F57 File Offset: 0x00005157
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is MusicStateChanged && this.Equals((MusicStateChanged)obj);
	}

	// Token: 0x06000232 RID: 562 RVA: 0x00006F6F File Offset: 0x0000516F
	[CompilerGenerated]
	public bool Equals(MusicStateChanged other)
	{
		return EqualityComparer<MusicState>.Default.Equals(this.<OldMusicState>k__BackingField, other.<OldMusicState>k__BackingField) && EqualityComparer<MusicState>.Default.Equals(this.<NewMusicState>k__BackingField, other.<NewMusicState>k__BackingField);
	}

	// Token: 0x06000233 RID: 563 RVA: 0x00006FA1 File Offset: 0x000051A1
	[CompilerGenerated]
	public void Deconstruct(out MusicState OldMusicState, out MusicState NewMusicState)
	{
		OldMusicState = this.OldMusicState;
		NewMusicState = this.NewMusicState;
	}
}
