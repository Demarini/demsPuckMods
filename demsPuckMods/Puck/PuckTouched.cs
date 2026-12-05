using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020003B7 RID: 951
public readonly struct PuckTouched : IServerEvent, IEquatable<PuckTouched>
{
	// Token: 0x06002183 RID: 8579 RVA: 0x0005AFD4 File Offset: 0x000591D4
	public PuckTouched(Puck Puck, Player Player, bool IsStick)
	{
		this.Puck = Puck;
		this.Player = Player;
		this.IsStick = IsStick;
	}

	// Token: 0x17000557 RID: 1367
	// (get) Token: 0x06002184 RID: 8580 RVA: 0x0005AFEB File Offset: 0x000591EB
	// (set) Token: 0x06002185 RID: 8581 RVA: 0x0005AFF3 File Offset: 0x000591F3
	public Puck Puck { get; set; }

	// Token: 0x17000558 RID: 1368
	// (get) Token: 0x06002186 RID: 8582 RVA: 0x0005AFFC File Offset: 0x000591FC
	// (set) Token: 0x06002187 RID: 8583 RVA: 0x0005B004 File Offset: 0x00059204
	public Player Player { get; set; }

	// Token: 0x17000559 RID: 1369
	// (get) Token: 0x06002188 RID: 8584 RVA: 0x0005B00D File Offset: 0x0005920D
	// (set) Token: 0x06002189 RID: 8585 RVA: 0x0005B015 File Offset: 0x00059215
	public bool IsStick { get; set; }

	// Token: 0x0600218A RID: 8586 RVA: 0x0005B020 File Offset: 0x00059220
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PuckTouched");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x0600218B RID: 8587 RVA: 0x0005B06C File Offset: 0x0005926C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Puck = ");
		builder.Append(this.Puck);
		builder.Append(", Player = ");
		builder.Append(this.Player);
		builder.Append(", IsStick = ");
		builder.Append(this.IsStick.ToString());
		return true;
	}

	// Token: 0x0600218C RID: 8588 RVA: 0x0005B0D3 File Offset: 0x000592D3
	[CompilerGenerated]
	public static bool operator !=(PuckTouched left, PuckTouched right)
	{
		return !(left == right);
	}

	// Token: 0x0600218D RID: 8589 RVA: 0x0005B0DF File Offset: 0x000592DF
	[CompilerGenerated]
	public static bool operator ==(PuckTouched left, PuckTouched right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600218E RID: 8590 RVA: 0x0005B0E9 File Offset: 0x000592E9
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<Puck>.Default.GetHashCode(this.<Puck>k__BackingField) * -1521134295 + EqualityComparer<Player>.Default.GetHashCode(this.<Player>k__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<IsStick>k__BackingField);
	}

	// Token: 0x0600218F RID: 8591 RVA: 0x0005B129 File Offset: 0x00059329
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PuckTouched && this.Equals((PuckTouched)obj);
	}

	// Token: 0x06002190 RID: 8592 RVA: 0x0005B144 File Offset: 0x00059344
	[CompilerGenerated]
	public bool Equals(PuckTouched other)
	{
		return EqualityComparer<Puck>.Default.Equals(this.<Puck>k__BackingField, other.<Puck>k__BackingField) && EqualityComparer<Player>.Default.Equals(this.<Player>k__BackingField, other.<Player>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<IsStick>k__BackingField, other.<IsStick>k__BackingField);
	}

	// Token: 0x06002191 RID: 8593 RVA: 0x0005B199 File Offset: 0x00059399
	[CompilerGenerated]
	public void Deconstruct(out Puck Puck, out Player Player, out bool IsStick)
	{
		Puck = this.Puck;
		Player = this.Player;
		IsStick = this.IsStick;
	}
}
