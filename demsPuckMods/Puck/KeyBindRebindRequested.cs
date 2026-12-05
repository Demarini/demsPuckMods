using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200028A RID: 650
public readonly struct KeyBindRebindRequested : IEquatable<KeyBindRebindRequested>
{
	// Token: 0x060014C4 RID: 5316 RVA: 0x00031DCD File Offset: 0x0002FFCD
	public KeyBindRebindRequested(string ActionName)
	{
		this.ActionName = ActionName;
	}

	// Token: 0x17000358 RID: 856
	// (get) Token: 0x060014C5 RID: 5317 RVA: 0x00031DD6 File Offset: 0x0002FFD6
	// (set) Token: 0x060014C6 RID: 5318 RVA: 0x00031DCD File Offset: 0x0002FFCD
	public string ActionName { get; set; }

	// Token: 0x060014C7 RID: 5319 RVA: 0x00031DE0 File Offset: 0x0002FFE0
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("KeyBindRebindRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060014C8 RID: 5320 RVA: 0x00031E2C File Offset: 0x0003002C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("ActionName = ");
		builder.Append(this.ActionName);
		return true;
	}

	// Token: 0x060014C9 RID: 5321 RVA: 0x00031E48 File Offset: 0x00030048
	[CompilerGenerated]
	public static bool operator !=(KeyBindRebindRequested left, KeyBindRebindRequested right)
	{
		return !(left == right);
	}

	// Token: 0x060014CA RID: 5322 RVA: 0x00031E54 File Offset: 0x00030054
	[CompilerGenerated]
	public static bool operator ==(KeyBindRebindRequested left, KeyBindRebindRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x060014CB RID: 5323 RVA: 0x00031E5E File Offset: 0x0003005E
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<string>.Default.GetHashCode(this.<ActionName>k__BackingField);
	}

	// Token: 0x060014CC RID: 5324 RVA: 0x00031E70 File Offset: 0x00030070
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is KeyBindRebindRequested && this.Equals((KeyBindRebindRequested)obj);
	}

	// Token: 0x060014CD RID: 5325 RVA: 0x00031E88 File Offset: 0x00030088
	[CompilerGenerated]
	public bool Equals(KeyBindRebindRequested other)
	{
		return EqualityComparer<string>.Default.Equals(this.<ActionName>k__BackingField, other.<ActionName>k__BackingField);
	}

	// Token: 0x060014CE RID: 5326 RVA: 0x00031EA0 File Offset: 0x000300A0
	[CompilerGenerated]
	public void Deconstruct(out string ActionName)
	{
		ActionName = this.ActionName;
	}
}
