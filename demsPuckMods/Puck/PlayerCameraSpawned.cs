using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020001B3 RID: 435
public readonly struct PlayerCameraSpawned : IEveryoneEvent, IEquatable<PlayerCameraSpawned>
{
	// Token: 0x06000C9F RID: 3231 RVA: 0x0001B306 File Offset: 0x00019506
	public PlayerCameraSpawned(PlayerCamera PlayerCamera)
	{
		this.PlayerCamera = PlayerCamera;
	}

	// Token: 0x17000242 RID: 578
	// (get) Token: 0x06000CA0 RID: 3232 RVA: 0x0001B30F File Offset: 0x0001950F
	// (set) Token: 0x06000CA1 RID: 3233 RVA: 0x0001B306 File Offset: 0x00019506
	public PlayerCamera PlayerCamera { get; set; }

	// Token: 0x06000CA2 RID: 3234 RVA: 0x0001B318 File Offset: 0x00019518
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerCameraSpawned");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000CA3 RID: 3235 RVA: 0x0001B364 File Offset: 0x00019564
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("PlayerCamera = ");
		builder.Append(this.PlayerCamera);
		return true;
	}

	// Token: 0x06000CA4 RID: 3236 RVA: 0x0001B380 File Offset: 0x00019580
	[CompilerGenerated]
	public static bool operator !=(PlayerCameraSpawned left, PlayerCameraSpawned right)
	{
		return !(left == right);
	}

	// Token: 0x06000CA5 RID: 3237 RVA: 0x0001B38C File Offset: 0x0001958C
	[CompilerGenerated]
	public static bool operator ==(PlayerCameraSpawned left, PlayerCameraSpawned right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000CA6 RID: 3238 RVA: 0x0001B396 File Offset: 0x00019596
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<PlayerCamera>.Default.GetHashCode(this.<PlayerCamera>k__BackingField);
	}

	// Token: 0x06000CA7 RID: 3239 RVA: 0x0001B3A8 File Offset: 0x000195A8
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerCameraSpawned && this.Equals((PlayerCameraSpawned)obj);
	}

	// Token: 0x06000CA8 RID: 3240 RVA: 0x0001B3C0 File Offset: 0x000195C0
	[CompilerGenerated]
	public bool Equals(PlayerCameraSpawned other)
	{
		return EqualityComparer<PlayerCamera>.Default.Equals(this.<PlayerCamera>k__BackingField, other.<PlayerCamera>k__BackingField);
	}

	// Token: 0x06000CA9 RID: 3241 RVA: 0x0001B3D8 File Offset: 0x000195D8
	[CompilerGenerated]
	public void Deconstruct(out PlayerCamera PlayerCamera)
	{
		PlayerCamera = this.PlayerCamera;
	}
}
