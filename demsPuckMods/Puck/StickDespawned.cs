using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000340 RID: 832
public readonly struct StickDespawned : IEveryoneEvent, IEquatable<StickDespawned>
{
	// Token: 0x06001C37 RID: 7223 RVA: 0x00049067 File Offset: 0x00047267
	public StickDespawned(Stick Stick)
	{
		this.Stick = Stick;
	}

	// Token: 0x1700048F RID: 1167
	// (get) Token: 0x06001C38 RID: 7224 RVA: 0x00049070 File Offset: 0x00047270
	// (set) Token: 0x06001C39 RID: 7225 RVA: 0x00049067 File Offset: 0x00047267
	public Stick Stick { get; set; }

	// Token: 0x06001C3A RID: 7226 RVA: 0x00049078 File Offset: 0x00047278
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("StickDespawned");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001C3B RID: 7227 RVA: 0x000490C4 File Offset: 0x000472C4
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Stick = ");
		builder.Append(this.Stick);
		return true;
	}

	// Token: 0x06001C3C RID: 7228 RVA: 0x000490E0 File Offset: 0x000472E0
	[CompilerGenerated]
	public static bool operator !=(StickDespawned left, StickDespawned right)
	{
		return !(left == right);
	}

	// Token: 0x06001C3D RID: 7229 RVA: 0x000490EC File Offset: 0x000472EC
	[CompilerGenerated]
	public static bool operator ==(StickDespawned left, StickDespawned right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001C3E RID: 7230 RVA: 0x000490F6 File Offset: 0x000472F6
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<Stick>.Default.GetHashCode(this.<Stick>k__BackingField);
	}

	// Token: 0x06001C3F RID: 7231 RVA: 0x00049108 File Offset: 0x00047308
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is StickDespawned && this.Equals((StickDespawned)obj);
	}

	// Token: 0x06001C40 RID: 7232 RVA: 0x00049120 File Offset: 0x00047320
	[CompilerGenerated]
	public bool Equals(StickDespawned other)
	{
		return EqualityComparer<Stick>.Default.Equals(this.<Stick>k__BackingField, other.<Stick>k__BackingField);
	}

	// Token: 0x06001C41 RID: 7233 RVA: 0x00049138 File Offset: 0x00047338
	[CompilerGenerated]
	public void Deconstruct(out Stick Stick)
	{
		Stick = this.Stick;
	}
}
