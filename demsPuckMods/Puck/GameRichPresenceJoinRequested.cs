using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020004C0 RID: 1216
public readonly struct GameRichPresenceJoinRequested : IEquatable<GameRichPresenceJoinRequested>
{
	// Token: 0x06002C56 RID: 11350 RVA: 0x00073F1A File Offset: 0x0007211A
	public GameRichPresenceJoinRequested(string[] Args)
	{
		this.Args = Args;
	}

	// Token: 0x170006C8 RID: 1736
	// (get) Token: 0x06002C57 RID: 11351 RVA: 0x00073F23 File Offset: 0x00072123
	// (set) Token: 0x06002C58 RID: 11352 RVA: 0x00073F1A File Offset: 0x0007211A
	public string[] Args { get; set; }

	// Token: 0x06002C59 RID: 11353 RVA: 0x00073F2C File Offset: 0x0007212C
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("GameRichPresenceJoinRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002C5A RID: 11354 RVA: 0x00073F78 File Offset: 0x00072178
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Args = ");
		builder.Append(this.Args);
		return true;
	}

	// Token: 0x06002C5B RID: 11355 RVA: 0x00073F94 File Offset: 0x00072194
	[CompilerGenerated]
	public static bool operator !=(GameRichPresenceJoinRequested left, GameRichPresenceJoinRequested right)
	{
		return !(left == right);
	}

	// Token: 0x06002C5C RID: 11356 RVA: 0x00073FA0 File Offset: 0x000721A0
	[CompilerGenerated]
	public static bool operator ==(GameRichPresenceJoinRequested left, GameRichPresenceJoinRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002C5D RID: 11357 RVA: 0x00073FAA File Offset: 0x000721AA
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<string[]>.Default.GetHashCode(this.<Args>k__BackingField);
	}

	// Token: 0x06002C5E RID: 11358 RVA: 0x00073FBC File Offset: 0x000721BC
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is GameRichPresenceJoinRequested && this.Equals((GameRichPresenceJoinRequested)obj);
	}

	// Token: 0x06002C5F RID: 11359 RVA: 0x00073FD4 File Offset: 0x000721D4
	[CompilerGenerated]
	public bool Equals(GameRichPresenceJoinRequested other)
	{
		return EqualityComparer<string[]>.Default.Equals(this.<Args>k__BackingField, other.<Args>k__BackingField);
	}

	// Token: 0x06002C60 RID: 11360 RVA: 0x00073FEC File Offset: 0x000721EC
	[CompilerGenerated]
	public void Deconstruct(out string[] Args)
	{
		Args = this.Args;
	}
}
