using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200027C RID: 636
public readonly struct VoteProposal : IEquatable<VoteProposal>
{
	// Token: 0x0600147D RID: 5245 RVA: 0x00031144 File Offset: 0x0002F344
	public VoteProposal(string Name, string Title, string Description, string Question, PlayerTeam[] Teams, Action Enact, string Data = "")
	{
		this.Name = Name;
		this.Title = Title;
		this.Description = Description;
		this.Question = Question;
		this.Teams = Teams;
		this.Enact = Enact;
		this.Data = Data;
	}

	// Token: 0x1700034C RID: 844
	// (get) Token: 0x0600147E RID: 5246 RVA: 0x0003117B File Offset: 0x0002F37B
	// (set) Token: 0x0600147F RID: 5247 RVA: 0x00031183 File Offset: 0x0002F383
	public string Name { get; set; }

	// Token: 0x1700034D RID: 845
	// (get) Token: 0x06001480 RID: 5248 RVA: 0x0003118C File Offset: 0x0002F38C
	// (set) Token: 0x06001481 RID: 5249 RVA: 0x00031194 File Offset: 0x0002F394
	public string Title { get; set; }

	// Token: 0x1700034E RID: 846
	// (get) Token: 0x06001482 RID: 5250 RVA: 0x0003119D File Offset: 0x0002F39D
	// (set) Token: 0x06001483 RID: 5251 RVA: 0x000311A5 File Offset: 0x0002F3A5
	public string Description { get; set; }

	// Token: 0x1700034F RID: 847
	// (get) Token: 0x06001484 RID: 5252 RVA: 0x000311AE File Offset: 0x0002F3AE
	// (set) Token: 0x06001485 RID: 5253 RVA: 0x000311B6 File Offset: 0x0002F3B6
	public string Question { get; set; }

	// Token: 0x17000350 RID: 848
	// (get) Token: 0x06001486 RID: 5254 RVA: 0x000311BF File Offset: 0x0002F3BF
	// (set) Token: 0x06001487 RID: 5255 RVA: 0x000311C7 File Offset: 0x0002F3C7
	public PlayerTeam[] Teams { get; set; }

	// Token: 0x17000351 RID: 849
	// (get) Token: 0x06001488 RID: 5256 RVA: 0x000311D0 File Offset: 0x0002F3D0
	// (set) Token: 0x06001489 RID: 5257 RVA: 0x000311D8 File Offset: 0x0002F3D8
	public Action Enact { get; set; }

	// Token: 0x17000352 RID: 850
	// (get) Token: 0x0600148A RID: 5258 RVA: 0x000311E1 File Offset: 0x0002F3E1
	// (set) Token: 0x0600148B RID: 5259 RVA: 0x000311E9 File Offset: 0x0002F3E9
	public string Data { get; set; }

	// Token: 0x0600148C RID: 5260 RVA: 0x000311F4 File Offset: 0x0002F3F4
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("VoteProposal");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x0600148D RID: 5261 RVA: 0x00031240 File Offset: 0x0002F440
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Name = ");
		builder.Append(this.Name);
		builder.Append(", Title = ");
		builder.Append(this.Title);
		builder.Append(", Description = ");
		builder.Append(this.Description);
		builder.Append(", Question = ");
		builder.Append(this.Question);
		builder.Append(", Teams = ");
		builder.Append(this.Teams);
		builder.Append(", Enact = ");
		builder.Append(this.Enact);
		builder.Append(", Data = ");
		builder.Append(this.Data);
		return true;
	}

	// Token: 0x0600148E RID: 5262 RVA: 0x000312FD File Offset: 0x0002F4FD
	[CompilerGenerated]
	public static bool operator !=(VoteProposal left, VoteProposal right)
	{
		return !(left == right);
	}

	// Token: 0x0600148F RID: 5263 RVA: 0x00031309 File Offset: 0x0002F509
	[CompilerGenerated]
	public static bool operator ==(VoteProposal left, VoteProposal right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001490 RID: 5264 RVA: 0x00031314 File Offset: 0x0002F514
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (((((EqualityComparer<string>.Default.GetHashCode(this.<Name>k__BackingField) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.<Title>k__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.<Description>k__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.<Question>k__BackingField)) * -1521134295 + EqualityComparer<PlayerTeam[]>.Default.GetHashCode(this.<Teams>k__BackingField)) * -1521134295 + EqualityComparer<Action>.Default.GetHashCode(this.<Enact>k__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.<Data>k__BackingField);
	}

	// Token: 0x06001491 RID: 5265 RVA: 0x000313BB File Offset: 0x0002F5BB
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is VoteProposal && this.Equals((VoteProposal)obj);
	}

	// Token: 0x06001492 RID: 5266 RVA: 0x000313D4 File Offset: 0x0002F5D4
	[CompilerGenerated]
	public bool Equals(VoteProposal other)
	{
		return EqualityComparer<string>.Default.Equals(this.<Name>k__BackingField, other.<Name>k__BackingField) && EqualityComparer<string>.Default.Equals(this.<Title>k__BackingField, other.<Title>k__BackingField) && EqualityComparer<string>.Default.Equals(this.<Description>k__BackingField, other.<Description>k__BackingField) && EqualityComparer<string>.Default.Equals(this.<Question>k__BackingField, other.<Question>k__BackingField) && EqualityComparer<PlayerTeam[]>.Default.Equals(this.<Teams>k__BackingField, other.<Teams>k__BackingField) && EqualityComparer<Action>.Default.Equals(this.<Enact>k__BackingField, other.<Enact>k__BackingField) && EqualityComparer<string>.Default.Equals(this.<Data>k__BackingField, other.<Data>k__BackingField);
	}

	// Token: 0x06001493 RID: 5267 RVA: 0x0003148C File Offset: 0x0002F68C
	[CompilerGenerated]
	public void Deconstruct(out string Name, out string Title, out string Description, out string Question, out PlayerTeam[] Teams, out Action Enact, out string Data)
	{
		Name = this.Name;
		Title = this.Title;
		Description = this.Description;
		Question = this.Question;
		Teams = this.Teams;
		Enact = this.Enact;
		Data = this.Data;
	}
}
