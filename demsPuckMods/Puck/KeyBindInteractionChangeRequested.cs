using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200028B RID: 651
public readonly struct KeyBindInteractionChangeRequested : IEquatable<KeyBindInteractionChangeRequested>
{
	// Token: 0x060014CF RID: 5327 RVA: 0x00031EAA File Offset: 0x000300AA
	public KeyBindInteractionChangeRequested(string ActionName, KeyBindInteraction Interaction)
	{
		this.ActionName = ActionName;
		this.Interaction = Interaction;
	}

	// Token: 0x17000359 RID: 857
	// (get) Token: 0x060014D0 RID: 5328 RVA: 0x00031EBA File Offset: 0x000300BA
	// (set) Token: 0x060014D1 RID: 5329 RVA: 0x00031EC2 File Offset: 0x000300C2
	public string ActionName { get; set; }

	// Token: 0x1700035A RID: 858
	// (get) Token: 0x060014D2 RID: 5330 RVA: 0x00031ECB File Offset: 0x000300CB
	// (set) Token: 0x060014D3 RID: 5331 RVA: 0x00031ED3 File Offset: 0x000300D3
	public KeyBindInteraction Interaction { get; set; }

	// Token: 0x060014D4 RID: 5332 RVA: 0x00031EDC File Offset: 0x000300DC
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("KeyBindInteractionChangeRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060014D5 RID: 5333 RVA: 0x00031F28 File Offset: 0x00030128
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("ActionName = ");
		builder.Append(this.ActionName);
		builder.Append(", Interaction = ");
		builder.Append(this.Interaction.ToString());
		return true;
	}

	// Token: 0x060014D6 RID: 5334 RVA: 0x00031F76 File Offset: 0x00030176
	[CompilerGenerated]
	public static bool operator !=(KeyBindInteractionChangeRequested left, KeyBindInteractionChangeRequested right)
	{
		return !(left == right);
	}

	// Token: 0x060014D7 RID: 5335 RVA: 0x00031F82 File Offset: 0x00030182
	[CompilerGenerated]
	public static bool operator ==(KeyBindInteractionChangeRequested left, KeyBindInteractionChangeRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x060014D8 RID: 5336 RVA: 0x00031F8C File Offset: 0x0003018C
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<string>.Default.GetHashCode(this.<ActionName>k__BackingField) * -1521134295 + EqualityComparer<KeyBindInteraction>.Default.GetHashCode(this.<Interaction>k__BackingField);
	}

	// Token: 0x060014D9 RID: 5337 RVA: 0x00031FB5 File Offset: 0x000301B5
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is KeyBindInteractionChangeRequested && this.Equals((KeyBindInteractionChangeRequested)obj);
	}

	// Token: 0x060014DA RID: 5338 RVA: 0x00031FCD File Offset: 0x000301CD
	[CompilerGenerated]
	public bool Equals(KeyBindInteractionChangeRequested other)
	{
		return EqualityComparer<string>.Default.Equals(this.<ActionName>k__BackingField, other.<ActionName>k__BackingField) && EqualityComparer<KeyBindInteraction>.Default.Equals(this.<Interaction>k__BackingField, other.<Interaction>k__BackingField);
	}

	// Token: 0x060014DB RID: 5339 RVA: 0x00031FFF File Offset: 0x000301FF
	[CompilerGenerated]
	public void Deconstruct(out string ActionName, out KeyBindInteraction Interaction)
	{
		ActionName = this.ActionName;
		Interaction = this.Interaction;
	}
}
