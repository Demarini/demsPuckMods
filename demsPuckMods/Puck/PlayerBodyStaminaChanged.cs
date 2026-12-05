using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000354 RID: 852
public readonly struct PlayerBodyStaminaChanged : IEveryoneEvent, IEquatable<PlayerBodyStaminaChanged>
{
	// Token: 0x06001D3F RID: 7487 RVA: 0x0004AD03 File Offset: 0x00048F03
	public PlayerBodyStaminaChanged(PlayerBody PlayerBody, float OldStamina, float NewStamina)
	{
		this.PlayerBody = PlayerBody;
		this.OldStamina = OldStamina;
		this.NewStamina = NewStamina;
	}

	// Token: 0x170004B9 RID: 1209
	// (get) Token: 0x06001D40 RID: 7488 RVA: 0x0004AD1A File Offset: 0x00048F1A
	// (set) Token: 0x06001D41 RID: 7489 RVA: 0x0004AD22 File Offset: 0x00048F22
	public PlayerBody PlayerBody { get; set; }

	// Token: 0x170004BA RID: 1210
	// (get) Token: 0x06001D42 RID: 7490 RVA: 0x0004AD2B File Offset: 0x00048F2B
	// (set) Token: 0x06001D43 RID: 7491 RVA: 0x0004AD33 File Offset: 0x00048F33
	public float OldStamina { get; set; }

	// Token: 0x170004BB RID: 1211
	// (get) Token: 0x06001D44 RID: 7492 RVA: 0x0004AD3C File Offset: 0x00048F3C
	// (set) Token: 0x06001D45 RID: 7493 RVA: 0x0004AD44 File Offset: 0x00048F44
	public float NewStamina { get; set; }

	// Token: 0x06001D46 RID: 7494 RVA: 0x0004AD50 File Offset: 0x00048F50
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerBodyStaminaChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001D47 RID: 7495 RVA: 0x0004AD9C File Offset: 0x00048F9C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("PlayerBody = ");
		builder.Append(this.PlayerBody);
		builder.Append(", OldStamina = ");
		builder.Append(this.OldStamina.ToString());
		builder.Append(", NewStamina = ");
		builder.Append(this.NewStamina.ToString());
		return true;
	}

	// Token: 0x06001D48 RID: 7496 RVA: 0x0004AE11 File Offset: 0x00049011
	[CompilerGenerated]
	public static bool operator !=(PlayerBodyStaminaChanged left, PlayerBodyStaminaChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06001D49 RID: 7497 RVA: 0x0004AE1D File Offset: 0x0004901D
	[CompilerGenerated]
	public static bool operator ==(PlayerBodyStaminaChanged left, PlayerBodyStaminaChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001D4A RID: 7498 RVA: 0x0004AE27 File Offset: 0x00049027
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<PlayerBody>.Default.GetHashCode(this.<PlayerBody>k__BackingField) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(this.<OldStamina>k__BackingField)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(this.<NewStamina>k__BackingField);
	}

	// Token: 0x06001D4B RID: 7499 RVA: 0x0004AE67 File Offset: 0x00049067
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerBodyStaminaChanged && this.Equals((PlayerBodyStaminaChanged)obj);
	}

	// Token: 0x06001D4C RID: 7500 RVA: 0x0004AE80 File Offset: 0x00049080
	[CompilerGenerated]
	public bool Equals(PlayerBodyStaminaChanged other)
	{
		return EqualityComparer<PlayerBody>.Default.Equals(this.<PlayerBody>k__BackingField, other.<PlayerBody>k__BackingField) && EqualityComparer<float>.Default.Equals(this.<OldStamina>k__BackingField, other.<OldStamina>k__BackingField) && EqualityComparer<float>.Default.Equals(this.<NewStamina>k__BackingField, other.<NewStamina>k__BackingField);
	}

	// Token: 0x06001D4D RID: 7501 RVA: 0x0004AED5 File Offset: 0x000490D5
	[CompilerGenerated]
	public void Deconstruct(out PlayerBody PlayerBody, out float OldStamina, out float NewStamina)
	{
		PlayerBody = this.PlayerBody;
		OldStamina = this.OldStamina;
		NewStamina = this.NewStamina;
	}
}
