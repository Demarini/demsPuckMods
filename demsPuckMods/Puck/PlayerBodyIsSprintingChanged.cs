using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000351 RID: 849
public readonly struct PlayerBodyIsSprintingChanged : IEveryoneEvent, IEquatable<PlayerBodyIsSprintingChanged>
{
	// Token: 0x06001D12 RID: 7442 RVA: 0x0004A73F File Offset: 0x0004893F
	public PlayerBodyIsSprintingChanged(PlayerBody PlayerBody, bool OldIsSprinting, bool NewIsSprinting)
	{
		this.PlayerBody = PlayerBody;
		this.OldIsSprinting = OldIsSprinting;
		this.NewIsSprinting = NewIsSprinting;
	}

	// Token: 0x170004B0 RID: 1200
	// (get) Token: 0x06001D13 RID: 7443 RVA: 0x0004A756 File Offset: 0x00048956
	// (set) Token: 0x06001D14 RID: 7444 RVA: 0x0004A75E File Offset: 0x0004895E
	public PlayerBody PlayerBody { get; set; }

	// Token: 0x170004B1 RID: 1201
	// (get) Token: 0x06001D15 RID: 7445 RVA: 0x0004A767 File Offset: 0x00048967
	// (set) Token: 0x06001D16 RID: 7446 RVA: 0x0004A76F File Offset: 0x0004896F
	public bool OldIsSprinting { get; set; }

	// Token: 0x170004B2 RID: 1202
	// (get) Token: 0x06001D17 RID: 7447 RVA: 0x0004A778 File Offset: 0x00048978
	// (set) Token: 0x06001D18 RID: 7448 RVA: 0x0004A780 File Offset: 0x00048980
	public bool NewIsSprinting { get; set; }

	// Token: 0x06001D19 RID: 7449 RVA: 0x0004A78C File Offset: 0x0004898C
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerBodyIsSprintingChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001D1A RID: 7450 RVA: 0x0004A7D8 File Offset: 0x000489D8
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("PlayerBody = ");
		builder.Append(this.PlayerBody);
		builder.Append(", OldIsSprinting = ");
		builder.Append(this.OldIsSprinting.ToString());
		builder.Append(", NewIsSprinting = ");
		builder.Append(this.NewIsSprinting.ToString());
		return true;
	}

	// Token: 0x06001D1B RID: 7451 RVA: 0x0004A84D File Offset: 0x00048A4D
	[CompilerGenerated]
	public static bool operator !=(PlayerBodyIsSprintingChanged left, PlayerBodyIsSprintingChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06001D1C RID: 7452 RVA: 0x0004A859 File Offset: 0x00048A59
	[CompilerGenerated]
	public static bool operator ==(PlayerBodyIsSprintingChanged left, PlayerBodyIsSprintingChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001D1D RID: 7453 RVA: 0x0004A863 File Offset: 0x00048A63
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<PlayerBody>.Default.GetHashCode(this.<PlayerBody>k__BackingField) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<OldIsSprinting>k__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<NewIsSprinting>k__BackingField);
	}

	// Token: 0x06001D1E RID: 7454 RVA: 0x0004A8A3 File Offset: 0x00048AA3
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerBodyIsSprintingChanged && this.Equals((PlayerBodyIsSprintingChanged)obj);
	}

	// Token: 0x06001D1F RID: 7455 RVA: 0x0004A8BC File Offset: 0x00048ABC
	[CompilerGenerated]
	public bool Equals(PlayerBodyIsSprintingChanged other)
	{
		return EqualityComparer<PlayerBody>.Default.Equals(this.<PlayerBody>k__BackingField, other.<PlayerBody>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<OldIsSprinting>k__BackingField, other.<OldIsSprinting>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<NewIsSprinting>k__BackingField, other.<NewIsSprinting>k__BackingField);
	}

	// Token: 0x06001D20 RID: 7456 RVA: 0x0004A911 File Offset: 0x00048B11
	[CompilerGenerated]
	public void Deconstruct(out PlayerBody PlayerBody, out bool OldIsSprinting, out bool NewIsSprinting)
	{
		PlayerBody = this.PlayerBody;
		OldIsSprinting = this.OldIsSprinting;
		NewIsSprinting = this.NewIsSprinting;
	}
}
