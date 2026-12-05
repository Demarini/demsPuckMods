using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000320 RID: 800
public readonly struct PositionClaimRequested : IEquatable<PositionClaimRequested>
{
	// Token: 0x06001A6D RID: 6765 RVA: 0x0004596E File Offset: 0x00043B6E
	public PositionClaimRequested(PlayerPosition PlayerPosition)
	{
		this.PlayerPosition = PlayerPosition;
	}

	// Token: 0x1700043A RID: 1082
	// (get) Token: 0x06001A6E RID: 6766 RVA: 0x00045977 File Offset: 0x00043B77
	// (set) Token: 0x06001A6F RID: 6767 RVA: 0x0004596E File Offset: 0x00043B6E
	public PlayerPosition PlayerPosition { get; set; }

	// Token: 0x06001A70 RID: 6768 RVA: 0x00045980 File Offset: 0x00043B80
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PositionClaimRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001A71 RID: 6769 RVA: 0x000459CC File Offset: 0x00043BCC
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("PlayerPosition = ");
		builder.Append(this.PlayerPosition);
		return true;
	}

	// Token: 0x06001A72 RID: 6770 RVA: 0x000459E8 File Offset: 0x00043BE8
	[CompilerGenerated]
	public static bool operator !=(PositionClaimRequested left, PositionClaimRequested right)
	{
		return !(left == right);
	}

	// Token: 0x06001A73 RID: 6771 RVA: 0x000459F4 File Offset: 0x00043BF4
	[CompilerGenerated]
	public static bool operator ==(PositionClaimRequested left, PositionClaimRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001A74 RID: 6772 RVA: 0x000459FE File Offset: 0x00043BFE
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<PlayerPosition>.Default.GetHashCode(this.<PlayerPosition>k__BackingField);
	}

	// Token: 0x06001A75 RID: 6773 RVA: 0x00045A10 File Offset: 0x00043C10
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PositionClaimRequested && this.Equals((PositionClaimRequested)obj);
	}

	// Token: 0x06001A76 RID: 6774 RVA: 0x00045A28 File Offset: 0x00043C28
	[CompilerGenerated]
	public bool Equals(PositionClaimRequested other)
	{
		return EqualityComparer<PlayerPosition>.Default.Equals(this.<PlayerPosition>k__BackingField, other.<PlayerPosition>k__BackingField);
	}

	// Token: 0x06001A77 RID: 6775 RVA: 0x00045A40 File Offset: 0x00043C40
	[CompilerGenerated]
	public void Deconstruct(out PlayerPosition PlayerPosition)
	{
		PlayerPosition = this.PlayerPosition;
	}
}
