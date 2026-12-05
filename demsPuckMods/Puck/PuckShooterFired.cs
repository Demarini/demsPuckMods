using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000391 RID: 913
public readonly struct PuckShooterFired : IServerEvent, IEquatable<PuckShooterFired>
{
	// Token: 0x06002001 RID: 8193 RVA: 0x000563BE File Offset: 0x000545BE
	public PuckShooterFired(PuckShooter PuckShooter, Puck Puck)
	{
		this.PuckShooter = PuckShooter;
		this.Puck = Puck;
	}

	// Token: 0x1700050C RID: 1292
	// (get) Token: 0x06002002 RID: 8194 RVA: 0x000563CE File Offset: 0x000545CE
	// (set) Token: 0x06002003 RID: 8195 RVA: 0x000563D6 File Offset: 0x000545D6
	public PuckShooter PuckShooter { get; set; }

	// Token: 0x1700050D RID: 1293
	// (get) Token: 0x06002004 RID: 8196 RVA: 0x000563DF File Offset: 0x000545DF
	// (set) Token: 0x06002005 RID: 8197 RVA: 0x000563E7 File Offset: 0x000545E7
	public Puck Puck { get; set; }

	// Token: 0x06002006 RID: 8198 RVA: 0x000563F0 File Offset: 0x000545F0
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PuckShooterFired");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002007 RID: 8199 RVA: 0x0005643C File Offset: 0x0005463C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("PuckShooter = ");
		builder.Append(this.PuckShooter);
		builder.Append(", Puck = ");
		builder.Append(this.Puck);
		return true;
	}

	// Token: 0x06002008 RID: 8200 RVA: 0x00056471 File Offset: 0x00054671
	[CompilerGenerated]
	public static bool operator !=(PuckShooterFired left, PuckShooterFired right)
	{
		return !(left == right);
	}

	// Token: 0x06002009 RID: 8201 RVA: 0x0005647D File Offset: 0x0005467D
	[CompilerGenerated]
	public static bool operator ==(PuckShooterFired left, PuckShooterFired right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600200A RID: 8202 RVA: 0x00056487 File Offset: 0x00054687
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<PuckShooter>.Default.GetHashCode(this.<PuckShooter>k__BackingField) * -1521134295 + EqualityComparer<Puck>.Default.GetHashCode(this.<Puck>k__BackingField);
	}

	// Token: 0x0600200B RID: 8203 RVA: 0x000564B0 File Offset: 0x000546B0
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PuckShooterFired && this.Equals((PuckShooterFired)obj);
	}

	// Token: 0x0600200C RID: 8204 RVA: 0x000564C8 File Offset: 0x000546C8
	[CompilerGenerated]
	public bool Equals(PuckShooterFired other)
	{
		return EqualityComparer<PuckShooter>.Default.Equals(this.<PuckShooter>k__BackingField, other.<PuckShooter>k__BackingField) && EqualityComparer<Puck>.Default.Equals(this.<Puck>k__BackingField, other.<Puck>k__BackingField);
	}

	// Token: 0x0600200D RID: 8205 RVA: 0x000564FA File Offset: 0x000546FA
	[CompilerGenerated]
	public void Deconstruct(out PuckShooter PuckShooter, out Puck Puck)
	{
		PuckShooter = this.PuckShooter;
		Puck = this.Puck;
	}
}
