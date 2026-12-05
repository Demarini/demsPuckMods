using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020001B4 RID: 436
public readonly struct SpectatorCameraSpawned : IEveryoneEvent, IEquatable<SpectatorCameraSpawned>
{
	// Token: 0x06000CAA RID: 3242 RVA: 0x0001B3E2 File Offset: 0x000195E2
	public SpectatorCameraSpawned(SpectatorCamera SpectatorCamera)
	{
		this.SpectatorCamera = SpectatorCamera;
	}

	// Token: 0x17000243 RID: 579
	// (get) Token: 0x06000CAB RID: 3243 RVA: 0x0001B3EB File Offset: 0x000195EB
	// (set) Token: 0x06000CAC RID: 3244 RVA: 0x0001B3E2 File Offset: 0x000195E2
	public SpectatorCamera SpectatorCamera { get; set; }

	// Token: 0x06000CAD RID: 3245 RVA: 0x0001B3F4 File Offset: 0x000195F4
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SpectatorCameraSpawned");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000CAE RID: 3246 RVA: 0x0001B440 File Offset: 0x00019640
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("SpectatorCamera = ");
		builder.Append(this.SpectatorCamera);
		return true;
	}

	// Token: 0x06000CAF RID: 3247 RVA: 0x0001B45C File Offset: 0x0001965C
	[CompilerGenerated]
	public static bool operator !=(SpectatorCameraSpawned left, SpectatorCameraSpawned right)
	{
		return !(left == right);
	}

	// Token: 0x06000CB0 RID: 3248 RVA: 0x0001B468 File Offset: 0x00019668
	[CompilerGenerated]
	public static bool operator ==(SpectatorCameraSpawned left, SpectatorCameraSpawned right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000CB1 RID: 3249 RVA: 0x0001B472 File Offset: 0x00019672
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<SpectatorCamera>.Default.GetHashCode(this.<SpectatorCamera>k__BackingField);
	}

	// Token: 0x06000CB2 RID: 3250 RVA: 0x0001B484 File Offset: 0x00019684
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is SpectatorCameraSpawned && this.Equals((SpectatorCameraSpawned)obj);
	}

	// Token: 0x06000CB3 RID: 3251 RVA: 0x0001B49C File Offset: 0x0001969C
	[CompilerGenerated]
	public bool Equals(SpectatorCameraSpawned other)
	{
		return EqualityComparer<SpectatorCamera>.Default.Equals(this.<SpectatorCamera>k__BackingField, other.<SpectatorCamera>k__BackingField);
	}

	// Token: 0x06000CB4 RID: 3252 RVA: 0x0001B4B4 File Offset: 0x000196B4
	[CompilerGenerated]
	public void Deconstruct(out SpectatorCamera SpectatorCamera)
	{
		SpectatorCamera = this.SpectatorCamera;
	}
}
