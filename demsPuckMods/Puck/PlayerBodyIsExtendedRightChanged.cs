using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200034F RID: 847
public readonly struct PlayerBodyIsExtendedRightChanged : IEveryoneEvent, IEquatable<PlayerBodyIsExtendedRightChanged>
{
	// Token: 0x06001CF4 RID: 7412 RVA: 0x0004A367 File Offset: 0x00048567
	public PlayerBodyIsExtendedRightChanged(PlayerBody PlayerBody, bool OldIsExtendedRight, bool NewIsExtendedRight)
	{
		this.PlayerBody = PlayerBody;
		this.OldIsExtendedRight = OldIsExtendedRight;
		this.NewIsExtendedRight = NewIsExtendedRight;
	}

	// Token: 0x170004AA RID: 1194
	// (get) Token: 0x06001CF5 RID: 7413 RVA: 0x0004A37E File Offset: 0x0004857E
	// (set) Token: 0x06001CF6 RID: 7414 RVA: 0x0004A386 File Offset: 0x00048586
	public PlayerBody PlayerBody { get; set; }

	// Token: 0x170004AB RID: 1195
	// (get) Token: 0x06001CF7 RID: 7415 RVA: 0x0004A38F File Offset: 0x0004858F
	// (set) Token: 0x06001CF8 RID: 7416 RVA: 0x0004A397 File Offset: 0x00048597
	public bool OldIsExtendedRight { get; set; }

	// Token: 0x170004AC RID: 1196
	// (get) Token: 0x06001CF9 RID: 7417 RVA: 0x0004A3A0 File Offset: 0x000485A0
	// (set) Token: 0x06001CFA RID: 7418 RVA: 0x0004A3A8 File Offset: 0x000485A8
	public bool NewIsExtendedRight { get; set; }

	// Token: 0x06001CFB RID: 7419 RVA: 0x0004A3B4 File Offset: 0x000485B4
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerBodyIsExtendedRightChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001CFC RID: 7420 RVA: 0x0004A400 File Offset: 0x00048600
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("PlayerBody = ");
		builder.Append(this.PlayerBody);
		builder.Append(", OldIsExtendedRight = ");
		builder.Append(this.OldIsExtendedRight.ToString());
		builder.Append(", NewIsExtendedRight = ");
		builder.Append(this.NewIsExtendedRight.ToString());
		return true;
	}

	// Token: 0x06001CFD RID: 7421 RVA: 0x0004A475 File Offset: 0x00048675
	[CompilerGenerated]
	public static bool operator !=(PlayerBodyIsExtendedRightChanged left, PlayerBodyIsExtendedRightChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06001CFE RID: 7422 RVA: 0x0004A481 File Offset: 0x00048681
	[CompilerGenerated]
	public static bool operator ==(PlayerBodyIsExtendedRightChanged left, PlayerBodyIsExtendedRightChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001CFF RID: 7423 RVA: 0x0004A48B File Offset: 0x0004868B
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<PlayerBody>.Default.GetHashCode(this.<PlayerBody>k__BackingField) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<OldIsExtendedRight>k__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<NewIsExtendedRight>k__BackingField);
	}

	// Token: 0x06001D00 RID: 7424 RVA: 0x0004A4CB File Offset: 0x000486CB
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerBodyIsExtendedRightChanged && this.Equals((PlayerBodyIsExtendedRightChanged)obj);
	}

	// Token: 0x06001D01 RID: 7425 RVA: 0x0004A4E4 File Offset: 0x000486E4
	[CompilerGenerated]
	public bool Equals(PlayerBodyIsExtendedRightChanged other)
	{
		return EqualityComparer<PlayerBody>.Default.Equals(this.<PlayerBody>k__BackingField, other.<PlayerBody>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<OldIsExtendedRight>k__BackingField, other.<OldIsExtendedRight>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<NewIsExtendedRight>k__BackingField, other.<NewIsExtendedRight>k__BackingField);
	}

	// Token: 0x06001D02 RID: 7426 RVA: 0x0004A539 File Offset: 0x00048739
	[CompilerGenerated]
	public void Deconstruct(out PlayerBody PlayerBody, out bool OldIsExtendedRight, out bool NewIsExtendedRight)
	{
		PlayerBody = this.PlayerBody;
		OldIsExtendedRight = this.OldIsExtendedRight;
		NewIsExtendedRight = this.NewIsExtendedRight;
	}
}
