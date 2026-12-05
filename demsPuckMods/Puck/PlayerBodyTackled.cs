using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200032A RID: 810
public readonly struct PlayerBodyTackled : IServerEvent, IEquatable<PlayerBodyTackled>
{
	// Token: 0x06001AE5 RID: 6885 RVA: 0x000464D6 File Offset: 0x000446D6
	public PlayerBodyTackled(PlayerBody PlayerBody, PlayerBody TargetPlayerBody)
	{
		this.PlayerBody = PlayerBody;
		this.TargetPlayerBody = TargetPlayerBody;
	}

	// Token: 0x17000449 RID: 1097
	// (get) Token: 0x06001AE6 RID: 6886 RVA: 0x000464E6 File Offset: 0x000446E6
	// (set) Token: 0x06001AE7 RID: 6887 RVA: 0x000464EE File Offset: 0x000446EE
	public PlayerBody PlayerBody { get; set; }

	// Token: 0x1700044A RID: 1098
	// (get) Token: 0x06001AE8 RID: 6888 RVA: 0x000464F7 File Offset: 0x000446F7
	// (set) Token: 0x06001AE9 RID: 6889 RVA: 0x000464FF File Offset: 0x000446FF
	public PlayerBody TargetPlayerBody { get; set; }

	// Token: 0x06001AEA RID: 6890 RVA: 0x00046508 File Offset: 0x00044708
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerBodyTackled");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001AEB RID: 6891 RVA: 0x00046554 File Offset: 0x00044754
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("PlayerBody = ");
		builder.Append(this.PlayerBody);
		builder.Append(", TargetPlayerBody = ");
		builder.Append(this.TargetPlayerBody);
		return true;
	}

	// Token: 0x06001AEC RID: 6892 RVA: 0x00046589 File Offset: 0x00044789
	[CompilerGenerated]
	public static bool operator !=(PlayerBodyTackled left, PlayerBodyTackled right)
	{
		return !(left == right);
	}

	// Token: 0x06001AED RID: 6893 RVA: 0x00046595 File Offset: 0x00044795
	[CompilerGenerated]
	public static bool operator ==(PlayerBodyTackled left, PlayerBodyTackled right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001AEE RID: 6894 RVA: 0x0004659F File Offset: 0x0004479F
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<PlayerBody>.Default.GetHashCode(this.<PlayerBody>k__BackingField) * -1521134295 + EqualityComparer<PlayerBody>.Default.GetHashCode(this.<TargetPlayerBody>k__BackingField);
	}

	// Token: 0x06001AEF RID: 6895 RVA: 0x000465C8 File Offset: 0x000447C8
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerBodyTackled && this.Equals((PlayerBodyTackled)obj);
	}

	// Token: 0x06001AF0 RID: 6896 RVA: 0x000465E0 File Offset: 0x000447E0
	[CompilerGenerated]
	public bool Equals(PlayerBodyTackled other)
	{
		return EqualityComparer<PlayerBody>.Default.Equals(this.<PlayerBody>k__BackingField, other.<PlayerBody>k__BackingField) && EqualityComparer<PlayerBody>.Default.Equals(this.<TargetPlayerBody>k__BackingField, other.<TargetPlayerBody>k__BackingField);
	}

	// Token: 0x06001AF1 RID: 6897 RVA: 0x00046612 File Offset: 0x00044812
	[CompilerGenerated]
	public void Deconstruct(out PlayerBody PlayerBody, out PlayerBody TargetPlayerBody)
	{
		PlayerBody = this.PlayerBody;
		TargetPlayerBody = this.TargetPlayerBody;
	}
}
