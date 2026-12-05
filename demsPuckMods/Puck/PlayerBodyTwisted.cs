using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200032B RID: 811
public readonly struct PlayerBodyTwisted : IServerEvent, IEquatable<PlayerBodyTwisted>
{
	// Token: 0x06001AF2 RID: 6898 RVA: 0x00046624 File Offset: 0x00044824
	public PlayerBodyTwisted(PlayerBody PlayerBody, float Direction)
	{
		this.PlayerBody = PlayerBody;
		this.Direction = Direction;
	}

	// Token: 0x1700044B RID: 1099
	// (get) Token: 0x06001AF3 RID: 6899 RVA: 0x00046634 File Offset: 0x00044834
	// (set) Token: 0x06001AF4 RID: 6900 RVA: 0x0004663C File Offset: 0x0004483C
	public PlayerBody PlayerBody { get; set; }

	// Token: 0x1700044C RID: 1100
	// (get) Token: 0x06001AF5 RID: 6901 RVA: 0x00046645 File Offset: 0x00044845
	// (set) Token: 0x06001AF6 RID: 6902 RVA: 0x0004664D File Offset: 0x0004484D
	public float Direction { get; set; }

	// Token: 0x06001AF7 RID: 6903 RVA: 0x00046658 File Offset: 0x00044858
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerBodyTwisted");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001AF8 RID: 6904 RVA: 0x000466A4 File Offset: 0x000448A4
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("PlayerBody = ");
		builder.Append(this.PlayerBody);
		builder.Append(", Direction = ");
		builder.Append(this.Direction.ToString());
		return true;
	}

	// Token: 0x06001AF9 RID: 6905 RVA: 0x000466F2 File Offset: 0x000448F2
	[CompilerGenerated]
	public static bool operator !=(PlayerBodyTwisted left, PlayerBodyTwisted right)
	{
		return !(left == right);
	}

	// Token: 0x06001AFA RID: 6906 RVA: 0x000466FE File Offset: 0x000448FE
	[CompilerGenerated]
	public static bool operator ==(PlayerBodyTwisted left, PlayerBodyTwisted right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001AFB RID: 6907 RVA: 0x00046708 File Offset: 0x00044908
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<PlayerBody>.Default.GetHashCode(this.<PlayerBody>k__BackingField) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(this.<Direction>k__BackingField);
	}

	// Token: 0x06001AFC RID: 6908 RVA: 0x00046731 File Offset: 0x00044931
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerBodyTwisted && this.Equals((PlayerBodyTwisted)obj);
	}

	// Token: 0x06001AFD RID: 6909 RVA: 0x00046749 File Offset: 0x00044949
	[CompilerGenerated]
	public bool Equals(PlayerBodyTwisted other)
	{
		return EqualityComparer<PlayerBody>.Default.Equals(this.<PlayerBody>k__BackingField, other.<PlayerBody>k__BackingField) && EqualityComparer<float>.Default.Equals(this.<Direction>k__BackingField, other.<Direction>k__BackingField);
	}

	// Token: 0x06001AFE RID: 6910 RVA: 0x0004677B File Offset: 0x0004497B
	[CompilerGenerated]
	public void Deconstruct(out PlayerBody PlayerBody, out float Direction)
	{
		PlayerBody = this.PlayerBody;
		Direction = this.Direction;
	}
}
