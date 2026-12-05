using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020001B1 RID: 433
public readonly struct PlayerCameraDisabled : IEquatable<PlayerCameraDisabled>
{
	// Token: 0x06000C89 RID: 3209 RVA: 0x0001B14E File Offset: 0x0001934E
	public PlayerCameraDisabled(PlayerCamera PlayerCamera)
	{
		this.PlayerCamera = PlayerCamera;
	}

	// Token: 0x17000240 RID: 576
	// (get) Token: 0x06000C8A RID: 3210 RVA: 0x0001B157 File Offset: 0x00019357
	// (set) Token: 0x06000C8B RID: 3211 RVA: 0x0001B14E File Offset: 0x0001934E
	public PlayerCamera PlayerCamera { get; set; }

	// Token: 0x06000C8C RID: 3212 RVA: 0x0001B160 File Offset: 0x00019360
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerCameraDisabled");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000C8D RID: 3213 RVA: 0x0001B1AC File Offset: 0x000193AC
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("PlayerCamera = ");
		builder.Append(this.PlayerCamera);
		return true;
	}

	// Token: 0x06000C8E RID: 3214 RVA: 0x0001B1C8 File Offset: 0x000193C8
	[CompilerGenerated]
	public static bool operator !=(PlayerCameraDisabled left, PlayerCameraDisabled right)
	{
		return !(left == right);
	}

	// Token: 0x06000C8F RID: 3215 RVA: 0x0001B1D4 File Offset: 0x000193D4
	[CompilerGenerated]
	public static bool operator ==(PlayerCameraDisabled left, PlayerCameraDisabled right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000C90 RID: 3216 RVA: 0x0001B1DE File Offset: 0x000193DE
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<PlayerCamera>.Default.GetHashCode(this.<PlayerCamera>k__BackingField);
	}

	// Token: 0x06000C91 RID: 3217 RVA: 0x0001B1F0 File Offset: 0x000193F0
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerCameraDisabled && this.Equals((PlayerCameraDisabled)obj);
	}

	// Token: 0x06000C92 RID: 3218 RVA: 0x0001B208 File Offset: 0x00019408
	[CompilerGenerated]
	public bool Equals(PlayerCameraDisabled other)
	{
		return EqualityComparer<PlayerCamera>.Default.Equals(this.<PlayerCamera>k__BackingField, other.<PlayerCamera>k__BackingField);
	}

	// Token: 0x06000C93 RID: 3219 RVA: 0x0001B220 File Offset: 0x00019420
	[CompilerGenerated]
	public void Deconstruct(out PlayerCamera PlayerCamera)
	{
		PlayerCamera = this.PlayerCamera;
	}
}
