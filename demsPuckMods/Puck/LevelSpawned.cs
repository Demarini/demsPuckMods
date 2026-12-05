using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000044 RID: 68
public readonly struct LevelSpawned : IEveryoneEvent, IEquatable<LevelSpawned>
{
	// Token: 0x060001CD RID: 461 RVA: 0x00005DFE File Offset: 0x00003FFE
	public LevelSpawned(Level Level)
	{
		this.Level = Level;
	}

	// Token: 0x1700005D RID: 93
	// (get) Token: 0x060001CE RID: 462 RVA: 0x00005E07 File Offset: 0x00004007
	// (set) Token: 0x060001CF RID: 463 RVA: 0x00005DFE File Offset: 0x00003FFE
	public Level Level { get; set; }

	// Token: 0x060001D0 RID: 464 RVA: 0x00005E10 File Offset: 0x00004010
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("LevelSpawned");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060001D1 RID: 465 RVA: 0x00005E5C File Offset: 0x0000405C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Level = ");
		builder.Append(this.Level);
		return true;
	}

	// Token: 0x060001D2 RID: 466 RVA: 0x00005E78 File Offset: 0x00004078
	[CompilerGenerated]
	public static bool operator !=(LevelSpawned left, LevelSpawned right)
	{
		return !(left == right);
	}

	// Token: 0x060001D3 RID: 467 RVA: 0x00005E84 File Offset: 0x00004084
	[CompilerGenerated]
	public static bool operator ==(LevelSpawned left, LevelSpawned right)
	{
		return left.Equals(right);
	}

	// Token: 0x060001D4 RID: 468 RVA: 0x00005E8E File Offset: 0x0000408E
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<Level>.Default.GetHashCode(this.<Level>k__BackingField);
	}

	// Token: 0x060001D5 RID: 469 RVA: 0x00005EA0 File Offset: 0x000040A0
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is LevelSpawned && this.Equals((LevelSpawned)obj);
	}

	// Token: 0x060001D6 RID: 470 RVA: 0x00005EB8 File Offset: 0x000040B8
	[CompilerGenerated]
	public bool Equals(LevelSpawned other)
	{
		return EqualityComparer<Level>.Default.Equals(this.<Level>k__BackingField, other.<Level>k__BackingField);
	}

	// Token: 0x060001D7 RID: 471 RVA: 0x00005ED0 File Offset: 0x000040D0
	[CompilerGenerated]
	public void Deconstruct(out Level Level)
	{
		Level = this.Level;
	}
}
