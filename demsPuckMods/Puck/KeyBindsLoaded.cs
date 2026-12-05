using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000295 RID: 661
public readonly struct KeyBindsLoaded : IEquatable<KeyBindsLoaded>
{
	// Token: 0x06001543 RID: 5443 RVA: 0x000328E6 File Offset: 0x00030AE6
	public KeyBindsLoaded(IReadOnlyDictionary<string, KeyBind> KeyBinds)
	{
		this.KeyBinds = KeyBinds;
	}

	// Token: 0x17000366 RID: 870
	// (get) Token: 0x06001544 RID: 5444 RVA: 0x000328EF File Offset: 0x00030AEF
	// (set) Token: 0x06001545 RID: 5445 RVA: 0x000328E6 File Offset: 0x00030AE6
	public IReadOnlyDictionary<string, KeyBind> KeyBinds { get; set; }

	// Token: 0x06001546 RID: 5446 RVA: 0x000328F8 File Offset: 0x00030AF8
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("KeyBindsLoaded");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001547 RID: 5447 RVA: 0x00032944 File Offset: 0x00030B44
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("KeyBinds = ");
		builder.Append(this.KeyBinds);
		return true;
	}

	// Token: 0x06001548 RID: 5448 RVA: 0x00032960 File Offset: 0x00030B60
	[CompilerGenerated]
	public static bool operator !=(KeyBindsLoaded left, KeyBindsLoaded right)
	{
		return !(left == right);
	}

	// Token: 0x06001549 RID: 5449 RVA: 0x0003296C File Offset: 0x00030B6C
	[CompilerGenerated]
	public static bool operator ==(KeyBindsLoaded left, KeyBindsLoaded right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600154A RID: 5450 RVA: 0x00032976 File Offset: 0x00030B76
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<IReadOnlyDictionary<string, KeyBind>>.Default.GetHashCode(this.<KeyBinds>k__BackingField);
	}

	// Token: 0x0600154B RID: 5451 RVA: 0x00032988 File Offset: 0x00030B88
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is KeyBindsLoaded && this.Equals((KeyBindsLoaded)obj);
	}

	// Token: 0x0600154C RID: 5452 RVA: 0x000329A0 File Offset: 0x00030BA0
	[CompilerGenerated]
	public bool Equals(KeyBindsLoaded other)
	{
		return EqualityComparer<IReadOnlyDictionary<string, KeyBind>>.Default.Equals(this.<KeyBinds>k__BackingField, other.<KeyBinds>k__BackingField);
	}

	// Token: 0x0600154D RID: 5453 RVA: 0x000329B8 File Offset: 0x00030BB8
	[CompilerGenerated]
	public void Deconstruct(out IReadOnlyDictionary<string, KeyBind> KeyBinds)
	{
		KeyBinds = this.KeyBinds;
	}
}
