using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200028D RID: 653
public readonly struct KeyBindRebindCancel : IEquatable<KeyBindRebindCancel>
{
	// Token: 0x060014E9 RID: 5353 RVA: 0x00032179 File Offset: 0x00030379
	public KeyBindRebindCancel(string ActionName)
	{
		this.ActionName = ActionName;
	}

	// Token: 0x1700035D RID: 861
	// (get) Token: 0x060014EA RID: 5354 RVA: 0x00032182 File Offset: 0x00030382
	// (set) Token: 0x060014EB RID: 5355 RVA: 0x00032179 File Offset: 0x00030379
	public string ActionName { get; set; }

	// Token: 0x060014EC RID: 5356 RVA: 0x0003218C File Offset: 0x0003038C
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("KeyBindRebindCancel");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060014ED RID: 5357 RVA: 0x000321D8 File Offset: 0x000303D8
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("ActionName = ");
		builder.Append(this.ActionName);
		return true;
	}

	// Token: 0x060014EE RID: 5358 RVA: 0x000321F4 File Offset: 0x000303F4
	[CompilerGenerated]
	public static bool operator !=(KeyBindRebindCancel left, KeyBindRebindCancel right)
	{
		return !(left == right);
	}

	// Token: 0x060014EF RID: 5359 RVA: 0x00032200 File Offset: 0x00030400
	[CompilerGenerated]
	public static bool operator ==(KeyBindRebindCancel left, KeyBindRebindCancel right)
	{
		return left.Equals(right);
	}

	// Token: 0x060014F0 RID: 5360 RVA: 0x0003220A File Offset: 0x0003040A
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<string>.Default.GetHashCode(this.<ActionName>k__BackingField);
	}

	// Token: 0x060014F1 RID: 5361 RVA: 0x0003221C File Offset: 0x0003041C
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is KeyBindRebindCancel && this.Equals((KeyBindRebindCancel)obj);
	}

	// Token: 0x060014F2 RID: 5362 RVA: 0x00032234 File Offset: 0x00030434
	[CompilerGenerated]
	public bool Equals(KeyBindRebindCancel other)
	{
		return EqualityComparer<string>.Default.Equals(this.<ActionName>k__BackingField, other.<ActionName>k__BackingField);
	}

	// Token: 0x060014F3 RID: 5363 RVA: 0x0003224C File Offset: 0x0003044C
	[CompilerGenerated]
	public void Deconstruct(out string ActionName)
	{
		ActionName = this.ActionName;
	}
}
