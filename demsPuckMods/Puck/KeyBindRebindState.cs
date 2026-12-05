using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020002A3 RID: 675
public readonly struct KeyBindRebindState : IEquatable<KeyBindRebindState>
{
	// Token: 0x060015C2 RID: 5570 RVA: 0x00034B9F File Offset: 0x00032D9F
	public KeyBindRebindState(KeyBindRebindPhase Phase = KeyBindRebindPhase.None, string ActionName = null, bool IsComposite = false, string ModifierPath = null, string Path = null, float ConfirmsAt = 0f)
	{
		this.Phase = Phase;
		this.ActionName = ActionName;
		this.IsComposite = IsComposite;
		this.ModifierPath = ModifierPath;
		this.Path = Path;
		this.ConfirmsAt = ConfirmsAt;
	}

	// Token: 0x17000379 RID: 889
	// (get) Token: 0x060015C3 RID: 5571 RVA: 0x00034BCE File Offset: 0x00032DCE
	// (set) Token: 0x060015C4 RID: 5572 RVA: 0x00034BD6 File Offset: 0x00032DD6
	public KeyBindRebindPhase Phase { get; set; }

	// Token: 0x1700037A RID: 890
	// (get) Token: 0x060015C5 RID: 5573 RVA: 0x00034BDF File Offset: 0x00032DDF
	// (set) Token: 0x060015C6 RID: 5574 RVA: 0x00034BE7 File Offset: 0x00032DE7
	public string ActionName { get; set; }

	// Token: 0x1700037B RID: 891
	// (get) Token: 0x060015C7 RID: 5575 RVA: 0x00034BF0 File Offset: 0x00032DF0
	// (set) Token: 0x060015C8 RID: 5576 RVA: 0x00034BF8 File Offset: 0x00032DF8
	public bool IsComposite { get; set; }

	// Token: 0x1700037C RID: 892
	// (get) Token: 0x060015C9 RID: 5577 RVA: 0x00034C01 File Offset: 0x00032E01
	// (set) Token: 0x060015CA RID: 5578 RVA: 0x00034C09 File Offset: 0x00032E09
	public string ModifierPath { get; set; }

	// Token: 0x1700037D RID: 893
	// (get) Token: 0x060015CB RID: 5579 RVA: 0x00034C12 File Offset: 0x00032E12
	// (set) Token: 0x060015CC RID: 5580 RVA: 0x00034C1A File Offset: 0x00032E1A
	public string Path { get; set; }

	// Token: 0x1700037E RID: 894
	// (get) Token: 0x060015CD RID: 5581 RVA: 0x00034C23 File Offset: 0x00032E23
	// (set) Token: 0x060015CE RID: 5582 RVA: 0x00034C2B File Offset: 0x00032E2B
	public float ConfirmsAt { get; set; }

	// Token: 0x060015CF RID: 5583 RVA: 0x00034C34 File Offset: 0x00032E34
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("KeyBindRebindState");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060015D0 RID: 5584 RVA: 0x00034C80 File Offset: 0x00032E80
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Phase = ");
		builder.Append(this.Phase.ToString());
		builder.Append(", ActionName = ");
		builder.Append(this.ActionName);
		builder.Append(", IsComposite = ");
		builder.Append(this.IsComposite.ToString());
		builder.Append(", ModifierPath = ");
		builder.Append(this.ModifierPath);
		builder.Append(", Path = ");
		builder.Append(this.Path);
		builder.Append(", ConfirmsAt = ");
		builder.Append(this.ConfirmsAt.ToString());
		return true;
	}

	// Token: 0x060015D1 RID: 5585 RVA: 0x00034D4E File Offset: 0x00032F4E
	[CompilerGenerated]
	public static bool operator !=(KeyBindRebindState left, KeyBindRebindState right)
	{
		return !(left == right);
	}

	// Token: 0x060015D2 RID: 5586 RVA: 0x00034D5A File Offset: 0x00032F5A
	[CompilerGenerated]
	public static bool operator ==(KeyBindRebindState left, KeyBindRebindState right)
	{
		return left.Equals(right);
	}

	// Token: 0x060015D3 RID: 5587 RVA: 0x00034D64 File Offset: 0x00032F64
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((((EqualityComparer<KeyBindRebindPhase>.Default.GetHashCode(this.<Phase>k__BackingField) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.<ActionName>k__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<IsComposite>k__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.<ModifierPath>k__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.<Path>k__BackingField)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(this.<ConfirmsAt>k__BackingField);
	}

	// Token: 0x060015D4 RID: 5588 RVA: 0x00034DF4 File Offset: 0x00032FF4
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is KeyBindRebindState && this.Equals((KeyBindRebindState)obj);
	}

	// Token: 0x060015D5 RID: 5589 RVA: 0x00034E0C File Offset: 0x0003300C
	[CompilerGenerated]
	public bool Equals(KeyBindRebindState other)
	{
		return EqualityComparer<KeyBindRebindPhase>.Default.Equals(this.<Phase>k__BackingField, other.<Phase>k__BackingField) && EqualityComparer<string>.Default.Equals(this.<ActionName>k__BackingField, other.<ActionName>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<IsComposite>k__BackingField, other.<IsComposite>k__BackingField) && EqualityComparer<string>.Default.Equals(this.<ModifierPath>k__BackingField, other.<ModifierPath>k__BackingField) && EqualityComparer<string>.Default.Equals(this.<Path>k__BackingField, other.<Path>k__BackingField) && EqualityComparer<float>.Default.Equals(this.<ConfirmsAt>k__BackingField, other.<ConfirmsAt>k__BackingField);
	}

	// Token: 0x060015D6 RID: 5590 RVA: 0x00034EA9 File Offset: 0x000330A9
	[CompilerGenerated]
	public void Deconstruct(out KeyBindRebindPhase Phase, out string ActionName, out bool IsComposite, out string ModifierPath, out string Path, out float ConfirmsAt)
	{
		Phase = this.Phase;
		ActionName = this.ActionName;
		IsComposite = this.IsComposite;
		ModifierPath = this.ModifierPath;
		Path = this.Path;
		ConfirmsAt = this.ConfirmsAt;
	}
}
