using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200024A RID: 586
public readonly struct PlayerEnterZone : IEveryoneEvent, IEquatable<PlayerEnterZone>
{
	// Token: 0x0600127D RID: 4733 RVA: 0x0002B809 File Offset: 0x00029A09
	public PlayerEnterZone(Zone Zone, PlayerBody PlayerBody)
	{
		this.Zone = Zone;
		this.PlayerBody = PlayerBody;
	}

	// Token: 0x17000313 RID: 787
	// (get) Token: 0x0600127E RID: 4734 RVA: 0x0002B819 File Offset: 0x00029A19
	// (set) Token: 0x0600127F RID: 4735 RVA: 0x0002B821 File Offset: 0x00029A21
	public Zone Zone { get; set; }

	// Token: 0x17000314 RID: 788
	// (get) Token: 0x06001280 RID: 4736 RVA: 0x0002B82A File Offset: 0x00029A2A
	// (set) Token: 0x06001281 RID: 4737 RVA: 0x0002B832 File Offset: 0x00029A32
	public PlayerBody PlayerBody { get; set; }

	// Token: 0x06001282 RID: 4738 RVA: 0x0002B83C File Offset: 0x00029A3C
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerEnterZone");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001283 RID: 4739 RVA: 0x0002B888 File Offset: 0x00029A88
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Zone = ");
		builder.Append(this.Zone);
		builder.Append(", PlayerBody = ");
		builder.Append(this.PlayerBody);
		return true;
	}

	// Token: 0x06001284 RID: 4740 RVA: 0x0002B8BD File Offset: 0x00029ABD
	[CompilerGenerated]
	public static bool operator !=(PlayerEnterZone left, PlayerEnterZone right)
	{
		return !(left == right);
	}

	// Token: 0x06001285 RID: 4741 RVA: 0x0002B8C9 File Offset: 0x00029AC9
	[CompilerGenerated]
	public static bool operator ==(PlayerEnterZone left, PlayerEnterZone right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001286 RID: 4742 RVA: 0x0002B8D3 File Offset: 0x00029AD3
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<Zone>.Default.GetHashCode(this.<Zone>k__BackingField) * -1521134295 + EqualityComparer<PlayerBody>.Default.GetHashCode(this.<PlayerBody>k__BackingField);
	}

	// Token: 0x06001287 RID: 4743 RVA: 0x0002B8FC File Offset: 0x00029AFC
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerEnterZone && this.Equals((PlayerEnterZone)obj);
	}

	// Token: 0x06001288 RID: 4744 RVA: 0x0002B914 File Offset: 0x00029B14
	[CompilerGenerated]
	public bool Equals(PlayerEnterZone other)
	{
		return EqualityComparer<Zone>.Default.Equals(this.<Zone>k__BackingField, other.<Zone>k__BackingField) && EqualityComparer<PlayerBody>.Default.Equals(this.<PlayerBody>k__BackingField, other.<PlayerBody>k__BackingField);
	}

	// Token: 0x06001289 RID: 4745 RVA: 0x0002B946 File Offset: 0x00029B46
	[CompilerGenerated]
	public void Deconstruct(out Zone Zone, out PlayerBody PlayerBody)
	{
		Zone = this.Zone;
		PlayerBody = this.PlayerBody;
	}
}
