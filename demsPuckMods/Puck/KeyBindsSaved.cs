using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000296 RID: 662
public readonly struct KeyBindsSaved : IEquatable<KeyBindsSaved>
{
	// Token: 0x0600154E RID: 5454 RVA: 0x000329C2 File Offset: 0x00030BC2
	public KeyBindsSaved(IReadOnlyDictionary<string, KeyBind> KeyBinds)
	{
		this.KeyBinds = KeyBinds;
	}

	// Token: 0x17000367 RID: 871
	// (get) Token: 0x0600154F RID: 5455 RVA: 0x000329CB File Offset: 0x00030BCB
	// (set) Token: 0x06001550 RID: 5456 RVA: 0x000329C2 File Offset: 0x00030BC2
	public IReadOnlyDictionary<string, KeyBind> KeyBinds { get; set; }

	// Token: 0x06001551 RID: 5457 RVA: 0x000329D4 File Offset: 0x00030BD4
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("KeyBindsSaved");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001552 RID: 5458 RVA: 0x00032A20 File Offset: 0x00030C20
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("KeyBinds = ");
		builder.Append(this.KeyBinds);
		return true;
	}

	// Token: 0x06001553 RID: 5459 RVA: 0x00032A3C File Offset: 0x00030C3C
	[CompilerGenerated]
	public static bool operator !=(KeyBindsSaved left, KeyBindsSaved right)
	{
		return !(left == right);
	}

	// Token: 0x06001554 RID: 5460 RVA: 0x00032A48 File Offset: 0x00030C48
	[CompilerGenerated]
	public static bool operator ==(KeyBindsSaved left, KeyBindsSaved right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001555 RID: 5461 RVA: 0x00032A52 File Offset: 0x00030C52
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<IReadOnlyDictionary<string, KeyBind>>.Default.GetHashCode(this.<KeyBinds>k__BackingField);
	}

	// Token: 0x06001556 RID: 5462 RVA: 0x00032A64 File Offset: 0x00030C64
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is KeyBindsSaved && this.Equals((KeyBindsSaved)obj);
	}

	// Token: 0x06001557 RID: 5463 RVA: 0x00032A7C File Offset: 0x00030C7C
	[CompilerGenerated]
	public bool Equals(KeyBindsSaved other)
	{
		return EqualityComparer<IReadOnlyDictionary<string, KeyBind>>.Default.Equals(this.<KeyBinds>k__BackingField, other.<KeyBinds>k__BackingField);
	}

	// Token: 0x06001558 RID: 5464 RVA: 0x00032A94 File Offset: 0x00030C94
	[CompilerGenerated]
	public void Deconstruct(out IReadOnlyDictionary<string, KeyBind> KeyBinds)
	{
		KeyBinds = this.KeyBinds;
	}
}
