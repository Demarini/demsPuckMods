using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020003EE RID: 1006
public readonly struct SynchronizedObjectSpawned : IEveryoneEvent, IEquatable<SynchronizedObjectSpawned>
{
	// Token: 0x060022EE RID: 8942 RVA: 0x000605D6 File Offset: 0x0005E7D6
	public SynchronizedObjectSpawned(SynchronizedObject SynchronizedObject)
	{
		this.SynchronizedObject = SynchronizedObject;
	}

	// Token: 0x17000582 RID: 1410
	// (get) Token: 0x060022EF RID: 8943 RVA: 0x000605DF File Offset: 0x0005E7DF
	// (set) Token: 0x060022F0 RID: 8944 RVA: 0x000605D6 File Offset: 0x0005E7D6
	public SynchronizedObject SynchronizedObject { get; set; }

	// Token: 0x060022F1 RID: 8945 RVA: 0x000605E8 File Offset: 0x0005E7E8
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SynchronizedObjectSpawned");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060022F2 RID: 8946 RVA: 0x00060634 File Offset: 0x0005E834
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("SynchronizedObject = ");
		builder.Append(this.SynchronizedObject);
		return true;
	}

	// Token: 0x060022F3 RID: 8947 RVA: 0x00060650 File Offset: 0x0005E850
	[CompilerGenerated]
	public static bool operator !=(SynchronizedObjectSpawned left, SynchronizedObjectSpawned right)
	{
		return !(left == right);
	}

	// Token: 0x060022F4 RID: 8948 RVA: 0x0006065C File Offset: 0x0005E85C
	[CompilerGenerated]
	public static bool operator ==(SynchronizedObjectSpawned left, SynchronizedObjectSpawned right)
	{
		return left.Equals(right);
	}

	// Token: 0x060022F5 RID: 8949 RVA: 0x00060666 File Offset: 0x0005E866
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<SynchronizedObject>.Default.GetHashCode(this.<SynchronizedObject>k__BackingField);
	}

	// Token: 0x060022F6 RID: 8950 RVA: 0x00060678 File Offset: 0x0005E878
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is SynchronizedObjectSpawned && this.Equals((SynchronizedObjectSpawned)obj);
	}

	// Token: 0x060022F7 RID: 8951 RVA: 0x00060690 File Offset: 0x0005E890
	[CompilerGenerated]
	public bool Equals(SynchronizedObjectSpawned other)
	{
		return EqualityComparer<SynchronizedObject>.Default.Equals(this.<SynchronizedObject>k__BackingField, other.<SynchronizedObject>k__BackingField);
	}

	// Token: 0x060022F8 RID: 8952 RVA: 0x000606A8 File Offset: 0x0005E8A8
	[CompilerGenerated]
	public void Deconstruct(out SynchronizedObject SynchronizedObject)
	{
		SynchronizedObject = this.SynchronizedObject;
	}
}
