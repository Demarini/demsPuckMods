using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000328 RID: 808
public readonly struct PlayerBodyDespawned : IEveryoneEvent, IEquatable<PlayerBodyDespawned>
{
	// Token: 0x06001ACF RID: 6863 RVA: 0x0004631F File Offset: 0x0004451F
	public PlayerBodyDespawned(PlayerBody PlayerBody)
	{
		this.PlayerBody = PlayerBody;
	}

	// Token: 0x17000447 RID: 1095
	// (get) Token: 0x06001AD0 RID: 6864 RVA: 0x00046328 File Offset: 0x00044528
	// (set) Token: 0x06001AD1 RID: 6865 RVA: 0x0004631F File Offset: 0x0004451F
	public PlayerBody PlayerBody { get; set; }

	// Token: 0x06001AD2 RID: 6866 RVA: 0x00046330 File Offset: 0x00044530
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerBodyDespawned");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001AD3 RID: 6867 RVA: 0x0004637C File Offset: 0x0004457C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("PlayerBody = ");
		builder.Append(this.PlayerBody);
		return true;
	}

	// Token: 0x06001AD4 RID: 6868 RVA: 0x00046398 File Offset: 0x00044598
	[CompilerGenerated]
	public static bool operator !=(PlayerBodyDespawned left, PlayerBodyDespawned right)
	{
		return !(left == right);
	}

	// Token: 0x06001AD5 RID: 6869 RVA: 0x000463A4 File Offset: 0x000445A4
	[CompilerGenerated]
	public static bool operator ==(PlayerBodyDespawned left, PlayerBodyDespawned right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001AD6 RID: 6870 RVA: 0x000463AE File Offset: 0x000445AE
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<PlayerBody>.Default.GetHashCode(this.<PlayerBody>k__BackingField);
	}

	// Token: 0x06001AD7 RID: 6871 RVA: 0x000463C0 File Offset: 0x000445C0
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerBodyDespawned && this.Equals((PlayerBodyDespawned)obj);
	}

	// Token: 0x06001AD8 RID: 6872 RVA: 0x000463D8 File Offset: 0x000445D8
	[CompilerGenerated]
	public bool Equals(PlayerBodyDespawned other)
	{
		return EqualityComparer<PlayerBody>.Default.Equals(this.<PlayerBody>k__BackingField, other.<PlayerBody>k__BackingField);
	}

	// Token: 0x06001AD9 RID: 6873 RVA: 0x000463F0 File Offset: 0x000445F0
	[CompilerGenerated]
	public void Deconstruct(out PlayerBody PlayerBody)
	{
		PlayerBody = this.PlayerBody;
	}
}
