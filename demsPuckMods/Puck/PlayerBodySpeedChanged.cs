using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000353 RID: 851
public readonly struct PlayerBodySpeedChanged : IEveryoneEvent, IEquatable<PlayerBodySpeedChanged>
{
	// Token: 0x06001D30 RID: 7472 RVA: 0x0004AB17 File Offset: 0x00048D17
	public PlayerBodySpeedChanged(PlayerBody PlayerBody, float OldSpeed, float NewSpeed)
	{
		this.PlayerBody = PlayerBody;
		this.OldSpeed = OldSpeed;
		this.NewSpeed = NewSpeed;
	}

	// Token: 0x170004B6 RID: 1206
	// (get) Token: 0x06001D31 RID: 7473 RVA: 0x0004AB2E File Offset: 0x00048D2E
	// (set) Token: 0x06001D32 RID: 7474 RVA: 0x0004AB36 File Offset: 0x00048D36
	public PlayerBody PlayerBody { get; set; }

	// Token: 0x170004B7 RID: 1207
	// (get) Token: 0x06001D33 RID: 7475 RVA: 0x0004AB3F File Offset: 0x00048D3F
	// (set) Token: 0x06001D34 RID: 7476 RVA: 0x0004AB47 File Offset: 0x00048D47
	public float OldSpeed { get; set; }

	// Token: 0x170004B8 RID: 1208
	// (get) Token: 0x06001D35 RID: 7477 RVA: 0x0004AB50 File Offset: 0x00048D50
	// (set) Token: 0x06001D36 RID: 7478 RVA: 0x0004AB58 File Offset: 0x00048D58
	public float NewSpeed { get; set; }

	// Token: 0x06001D37 RID: 7479 RVA: 0x0004AB64 File Offset: 0x00048D64
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerBodySpeedChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001D38 RID: 7480 RVA: 0x0004ABB0 File Offset: 0x00048DB0
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("PlayerBody = ");
		builder.Append(this.PlayerBody);
		builder.Append(", OldSpeed = ");
		builder.Append(this.OldSpeed.ToString());
		builder.Append(", NewSpeed = ");
		builder.Append(this.NewSpeed.ToString());
		return true;
	}

	// Token: 0x06001D39 RID: 7481 RVA: 0x0004AC25 File Offset: 0x00048E25
	[CompilerGenerated]
	public static bool operator !=(PlayerBodySpeedChanged left, PlayerBodySpeedChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06001D3A RID: 7482 RVA: 0x0004AC31 File Offset: 0x00048E31
	[CompilerGenerated]
	public static bool operator ==(PlayerBodySpeedChanged left, PlayerBodySpeedChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001D3B RID: 7483 RVA: 0x0004AC3B File Offset: 0x00048E3B
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<PlayerBody>.Default.GetHashCode(this.<PlayerBody>k__BackingField) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(this.<OldSpeed>k__BackingField)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(this.<NewSpeed>k__BackingField);
	}

	// Token: 0x06001D3C RID: 7484 RVA: 0x0004AC7B File Offset: 0x00048E7B
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerBodySpeedChanged && this.Equals((PlayerBodySpeedChanged)obj);
	}

	// Token: 0x06001D3D RID: 7485 RVA: 0x0004AC94 File Offset: 0x00048E94
	[CompilerGenerated]
	public bool Equals(PlayerBodySpeedChanged other)
	{
		return EqualityComparer<PlayerBody>.Default.Equals(this.<PlayerBody>k__BackingField, other.<PlayerBody>k__BackingField) && EqualityComparer<float>.Default.Equals(this.<OldSpeed>k__BackingField, other.<OldSpeed>k__BackingField) && EqualityComparer<float>.Default.Equals(this.<NewSpeed>k__BackingField, other.<NewSpeed>k__BackingField);
	}

	// Token: 0x06001D3E RID: 7486 RVA: 0x0004ACE9 File Offset: 0x00048EE9
	[CompilerGenerated]
	public void Deconstruct(out PlayerBody PlayerBody, out float OldSpeed, out float NewSpeed)
	{
		PlayerBody = this.PlayerBody;
		OldSpeed = this.OldSpeed;
		NewSpeed = this.NewSpeed;
	}
}
