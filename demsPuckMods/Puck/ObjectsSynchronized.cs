using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020003F0 RID: 1008
public readonly struct ObjectsSynchronized : IClientEvent, IEquatable<ObjectsSynchronized>
{
	// Token: 0x06002304 RID: 8964 RVA: 0x000607AB File Offset: 0x0005E9AB
	public ObjectsSynchronized(float ServerDeltaTime)
	{
		this.ServerDeltaTime = ServerDeltaTime;
	}

	// Token: 0x17000584 RID: 1412
	// (get) Token: 0x06002305 RID: 8965 RVA: 0x000607B4 File Offset: 0x0005E9B4
	// (set) Token: 0x06002306 RID: 8966 RVA: 0x000607AB File Offset: 0x0005E9AB
	public float ServerDeltaTime { get; set; }

	// Token: 0x06002307 RID: 8967 RVA: 0x000607BC File Offset: 0x0005E9BC
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ObjectsSynchronized");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002308 RID: 8968 RVA: 0x00060808 File Offset: 0x0005EA08
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("ServerDeltaTime = ");
		builder.Append(this.ServerDeltaTime.ToString());
		return true;
	}

	// Token: 0x06002309 RID: 8969 RVA: 0x0006083D File Offset: 0x0005EA3D
	[CompilerGenerated]
	public static bool operator !=(ObjectsSynchronized left, ObjectsSynchronized right)
	{
		return !(left == right);
	}

	// Token: 0x0600230A RID: 8970 RVA: 0x00060849 File Offset: 0x0005EA49
	[CompilerGenerated]
	public static bool operator ==(ObjectsSynchronized left, ObjectsSynchronized right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600230B RID: 8971 RVA: 0x00060853 File Offset: 0x0005EA53
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<float>.Default.GetHashCode(this.<ServerDeltaTime>k__BackingField);
	}

	// Token: 0x0600230C RID: 8972 RVA: 0x00060865 File Offset: 0x0005EA65
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ObjectsSynchronized && this.Equals((ObjectsSynchronized)obj);
	}

	// Token: 0x0600230D RID: 8973 RVA: 0x0006087D File Offset: 0x0005EA7D
	[CompilerGenerated]
	public bool Equals(ObjectsSynchronized other)
	{
		return EqualityComparer<float>.Default.Equals(this.<ServerDeltaTime>k__BackingField, other.<ServerDeltaTime>k__BackingField);
	}

	// Token: 0x0600230E RID: 8974 RVA: 0x00060895 File Offset: 0x0005EA95
	[CompilerGenerated]
	public void Deconstruct(out float ServerDeltaTime)
	{
		ServerDeltaTime = this.ServerDeltaTime;
	}
}
