using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200028F RID: 655
public readonly struct KeyBindRebindStart : IEquatable<KeyBindRebindStart>
{
	// Token: 0x060014FF RID: 5375 RVA: 0x00032332 File Offset: 0x00030532
	public KeyBindRebindStart(string ActionName, bool IsComposite)
	{
		this.ActionName = ActionName;
		this.IsComposite = IsComposite;
	}

	// Token: 0x1700035F RID: 863
	// (get) Token: 0x06001500 RID: 5376 RVA: 0x00032342 File Offset: 0x00030542
	// (set) Token: 0x06001501 RID: 5377 RVA: 0x0003234A File Offset: 0x0003054A
	public string ActionName { get; set; }

	// Token: 0x17000360 RID: 864
	// (get) Token: 0x06001502 RID: 5378 RVA: 0x00032353 File Offset: 0x00030553
	// (set) Token: 0x06001503 RID: 5379 RVA: 0x0003235B File Offset: 0x0003055B
	public bool IsComposite { get; set; }

	// Token: 0x06001504 RID: 5380 RVA: 0x00032364 File Offset: 0x00030564
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("KeyBindRebindStart");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001505 RID: 5381 RVA: 0x000323B0 File Offset: 0x000305B0
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("ActionName = ");
		builder.Append(this.ActionName);
		builder.Append(", IsComposite = ");
		builder.Append(this.IsComposite.ToString());
		return true;
	}

	// Token: 0x06001506 RID: 5382 RVA: 0x000323FE File Offset: 0x000305FE
	[CompilerGenerated]
	public static bool operator !=(KeyBindRebindStart left, KeyBindRebindStart right)
	{
		return !(left == right);
	}

	// Token: 0x06001507 RID: 5383 RVA: 0x0003240A File Offset: 0x0003060A
	[CompilerGenerated]
	public static bool operator ==(KeyBindRebindStart left, KeyBindRebindStart right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001508 RID: 5384 RVA: 0x00032414 File Offset: 0x00030614
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<string>.Default.GetHashCode(this.<ActionName>k__BackingField) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<IsComposite>k__BackingField);
	}

	// Token: 0x06001509 RID: 5385 RVA: 0x0003243D File Offset: 0x0003063D
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is KeyBindRebindStart && this.Equals((KeyBindRebindStart)obj);
	}

	// Token: 0x0600150A RID: 5386 RVA: 0x00032455 File Offset: 0x00030655
	[CompilerGenerated]
	public bool Equals(KeyBindRebindStart other)
	{
		return EqualityComparer<string>.Default.Equals(this.<ActionName>k__BackingField, other.<ActionName>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<IsComposite>k__BackingField, other.<IsComposite>k__BackingField);
	}

	// Token: 0x0600150B RID: 5387 RVA: 0x00032487 File Offset: 0x00030687
	[CompilerGenerated]
	public void Deconstruct(out string ActionName, out bool IsComposite)
	{
		ActionName = this.ActionName;
		IsComposite = this.IsComposite;
	}
}
