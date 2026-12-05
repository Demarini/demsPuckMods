using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000341 RID: 833
public readonly struct StickSpawned : IEveryoneEvent, IEquatable<StickSpawned>
{
	// Token: 0x06001C42 RID: 7234 RVA: 0x00049142 File Offset: 0x00047342
	public StickSpawned(Stick Stick)
	{
		this.Stick = Stick;
	}

	// Token: 0x17000490 RID: 1168
	// (get) Token: 0x06001C43 RID: 7235 RVA: 0x0004914B File Offset: 0x0004734B
	// (set) Token: 0x06001C44 RID: 7236 RVA: 0x00049142 File Offset: 0x00047342
	public Stick Stick { get; set; }

	// Token: 0x06001C45 RID: 7237 RVA: 0x00049154 File Offset: 0x00047354
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("StickSpawned");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001C46 RID: 7238 RVA: 0x000491A0 File Offset: 0x000473A0
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Stick = ");
		builder.Append(this.Stick);
		return true;
	}

	// Token: 0x06001C47 RID: 7239 RVA: 0x000491BC File Offset: 0x000473BC
	[CompilerGenerated]
	public static bool operator !=(StickSpawned left, StickSpawned right)
	{
		return !(left == right);
	}

	// Token: 0x06001C48 RID: 7240 RVA: 0x000491C8 File Offset: 0x000473C8
	[CompilerGenerated]
	public static bool operator ==(StickSpawned left, StickSpawned right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001C49 RID: 7241 RVA: 0x000491D2 File Offset: 0x000473D2
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<Stick>.Default.GetHashCode(this.<Stick>k__BackingField);
	}

	// Token: 0x06001C4A RID: 7242 RVA: 0x000491E4 File Offset: 0x000473E4
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is StickSpawned && this.Equals((StickSpawned)obj);
	}

	// Token: 0x06001C4B RID: 7243 RVA: 0x000491FC File Offset: 0x000473FC
	[CompilerGenerated]
	public bool Equals(StickSpawned other)
	{
		return EqualityComparer<Stick>.Default.Equals(this.<Stick>k__BackingField, other.<Stick>k__BackingField);
	}

	// Token: 0x06001C4C RID: 7244 RVA: 0x00049214 File Offset: 0x00047414
	[CompilerGenerated]
	public void Deconstruct(out Stick Stick)
	{
		Stick = this.Stick;
	}
}
