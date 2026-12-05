using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020001B2 RID: 434
public readonly struct PlayerCameraEnabled : IEquatable<PlayerCameraEnabled>
{
	// Token: 0x06000C94 RID: 3220 RVA: 0x0001B22A File Offset: 0x0001942A
	public PlayerCameraEnabled(PlayerCamera PlayerCamera)
	{
		this.PlayerCamera = PlayerCamera;
	}

	// Token: 0x17000241 RID: 577
	// (get) Token: 0x06000C95 RID: 3221 RVA: 0x0001B233 File Offset: 0x00019433
	// (set) Token: 0x06000C96 RID: 3222 RVA: 0x0001B22A File Offset: 0x0001942A
	public PlayerCamera PlayerCamera { get; set; }

	// Token: 0x06000C97 RID: 3223 RVA: 0x0001B23C File Offset: 0x0001943C
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerCameraEnabled");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000C98 RID: 3224 RVA: 0x0001B288 File Offset: 0x00019488
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("PlayerCamera = ");
		builder.Append(this.PlayerCamera);
		return true;
	}

	// Token: 0x06000C99 RID: 3225 RVA: 0x0001B2A4 File Offset: 0x000194A4
	[CompilerGenerated]
	public static bool operator !=(PlayerCameraEnabled left, PlayerCameraEnabled right)
	{
		return !(left == right);
	}

	// Token: 0x06000C9A RID: 3226 RVA: 0x0001B2B0 File Offset: 0x000194B0
	[CompilerGenerated]
	public static bool operator ==(PlayerCameraEnabled left, PlayerCameraEnabled right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000C9B RID: 3227 RVA: 0x0001B2BA File Offset: 0x000194BA
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<PlayerCamera>.Default.GetHashCode(this.<PlayerCamera>k__BackingField);
	}

	// Token: 0x06000C9C RID: 3228 RVA: 0x0001B2CC File Offset: 0x000194CC
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerCameraEnabled && this.Equals((PlayerCameraEnabled)obj);
	}

	// Token: 0x06000C9D RID: 3229 RVA: 0x0001B2E4 File Offset: 0x000194E4
	[CompilerGenerated]
	public bool Equals(PlayerCameraEnabled other)
	{
		return EqualityComparer<PlayerCamera>.Default.Equals(this.<PlayerCamera>k__BackingField, other.<PlayerCamera>k__BackingField);
	}

	// Token: 0x06000C9E RID: 3230 RVA: 0x0001B2FC File Offset: 0x000194FC
	[CompilerGenerated]
	public void Deconstruct(out PlayerCamera PlayerCamera)
	{
		PlayerCamera = this.PlayerCamera;
	}
}
