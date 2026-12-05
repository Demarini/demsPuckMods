using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000043 RID: 67
public readonly struct LevelDespawned : IEveryoneEvent, IEquatable<LevelDespawned>
{
	// Token: 0x060001C2 RID: 450 RVA: 0x00005D20 File Offset: 0x00003F20
	public LevelDespawned(Level Level)
	{
		this.Level = Level;
	}

	// Token: 0x1700005C RID: 92
	// (get) Token: 0x060001C3 RID: 451 RVA: 0x00005D29 File Offset: 0x00003F29
	// (set) Token: 0x060001C4 RID: 452 RVA: 0x00005D20 File Offset: 0x00003F20
	public Level Level { get; set; }

	// Token: 0x060001C5 RID: 453 RVA: 0x00005D34 File Offset: 0x00003F34
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("LevelDespawned");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060001C6 RID: 454 RVA: 0x00005D80 File Offset: 0x00003F80
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Level = ");
		builder.Append(this.Level);
		return true;
	}

	// Token: 0x060001C7 RID: 455 RVA: 0x00005D9C File Offset: 0x00003F9C
	[CompilerGenerated]
	public static bool operator !=(LevelDespawned left, LevelDespawned right)
	{
		return !(left == right);
	}

	// Token: 0x060001C8 RID: 456 RVA: 0x00005DA8 File Offset: 0x00003FA8
	[CompilerGenerated]
	public static bool operator ==(LevelDespawned left, LevelDespawned right)
	{
		return left.Equals(right);
	}

	// Token: 0x060001C9 RID: 457 RVA: 0x00005DB2 File Offset: 0x00003FB2
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<Level>.Default.GetHashCode(this.<Level>k__BackingField);
	}

	// Token: 0x060001CA RID: 458 RVA: 0x00005DC4 File Offset: 0x00003FC4
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is LevelDespawned && this.Equals((LevelDespawned)obj);
	}

	// Token: 0x060001CB RID: 459 RVA: 0x00005DDC File Offset: 0x00003FDC
	[CompilerGenerated]
	public bool Equals(LevelDespawned other)
	{
		return EqualityComparer<Level>.Default.Equals(this.<Level>k__BackingField, other.<Level>k__BackingField);
	}

	// Token: 0x060001CC RID: 460 RVA: 0x00005DF4 File Offset: 0x00003FF4
	[CompilerGenerated]
	public void Deconstruct(out Level Level)
	{
		Level = this.Level;
	}
}
