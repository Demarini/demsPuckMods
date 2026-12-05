using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020003ED RID: 1005
public readonly struct SynchronizedObjectDespawned : IEveryoneEvent, IEquatable<SynchronizedObjectDespawned>
{
	// Token: 0x060022E3 RID: 8931 RVA: 0x000604FB File Offset: 0x0005E6FB
	public SynchronizedObjectDespawned(SynchronizedObject SynchronizedObject)
	{
		this.SynchronizedObject = SynchronizedObject;
	}

	// Token: 0x17000581 RID: 1409
	// (get) Token: 0x060022E4 RID: 8932 RVA: 0x00060504 File Offset: 0x0005E704
	// (set) Token: 0x060022E5 RID: 8933 RVA: 0x000604FB File Offset: 0x0005E6FB
	public SynchronizedObject SynchronizedObject { get; set; }

	// Token: 0x060022E6 RID: 8934 RVA: 0x0006050C File Offset: 0x0005E70C
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SynchronizedObjectDespawned");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060022E7 RID: 8935 RVA: 0x00060558 File Offset: 0x0005E758
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("SynchronizedObject = ");
		builder.Append(this.SynchronizedObject);
		return true;
	}

	// Token: 0x060022E8 RID: 8936 RVA: 0x00060574 File Offset: 0x0005E774
	[CompilerGenerated]
	public static bool operator !=(SynchronizedObjectDespawned left, SynchronizedObjectDespawned right)
	{
		return !(left == right);
	}

	// Token: 0x060022E9 RID: 8937 RVA: 0x00060580 File Offset: 0x0005E780
	[CompilerGenerated]
	public static bool operator ==(SynchronizedObjectDespawned left, SynchronizedObjectDespawned right)
	{
		return left.Equals(right);
	}

	// Token: 0x060022EA RID: 8938 RVA: 0x0006058A File Offset: 0x0005E78A
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<SynchronizedObject>.Default.GetHashCode(this.<SynchronizedObject>k__BackingField);
	}

	// Token: 0x060022EB RID: 8939 RVA: 0x0006059C File Offset: 0x0005E79C
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is SynchronizedObjectDespawned && this.Equals((SynchronizedObjectDespawned)obj);
	}

	// Token: 0x060022EC RID: 8940 RVA: 0x000605B4 File Offset: 0x0005E7B4
	[CompilerGenerated]
	public bool Equals(SynchronizedObjectDespawned other)
	{
		return EqualityComparer<SynchronizedObject>.Default.Equals(this.<SynchronizedObject>k__BackingField, other.<SynchronizedObject>k__BackingField);
	}

	// Token: 0x060022ED RID: 8941 RVA: 0x000605CC File Offset: 0x0005E7CC
	[CompilerGenerated]
	public void Deconstruct(out SynchronizedObject SynchronizedObject)
	{
		SynchronizedObject = this.SynchronizedObject;
	}
}
