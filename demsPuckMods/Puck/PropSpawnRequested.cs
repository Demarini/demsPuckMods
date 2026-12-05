using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;

// Token: 0x02000392 RID: 914
public readonly struct PropSpawnRequested : IServerEvent, IEquatable<PropSpawnRequested>
{
	// Token: 0x0600200E RID: 8206 RVA: 0x0005650C File Offset: 0x0005470C
	public PropSpawnRequested(PropType Type, Vector3 Position, Quaternion Rotation, Action<Prop> Spawned = null, Player Spawner = null)
	{
		this.Type = Type;
		this.Position = Position;
		this.Rotation = Rotation;
		this.Spawned = Spawned;
		this.Spawner = Spawner;
	}

	// Token: 0x1700050E RID: 1294
	// (get) Token: 0x0600200F RID: 8207 RVA: 0x00056533 File Offset: 0x00054733
	// (set) Token: 0x06002010 RID: 8208 RVA: 0x0005653B File Offset: 0x0005473B
	public PropType Type { get; set; }

	// Token: 0x1700050F RID: 1295
	// (get) Token: 0x06002011 RID: 8209 RVA: 0x00056544 File Offset: 0x00054744
	// (set) Token: 0x06002012 RID: 8210 RVA: 0x0005654C File Offset: 0x0005474C
	public Vector3 Position { get; set; }

	// Token: 0x17000510 RID: 1296
	// (get) Token: 0x06002013 RID: 8211 RVA: 0x00056555 File Offset: 0x00054755
	// (set) Token: 0x06002014 RID: 8212 RVA: 0x0005655D File Offset: 0x0005475D
	public Quaternion Rotation { get; set; }

	// Token: 0x17000511 RID: 1297
	// (get) Token: 0x06002015 RID: 8213 RVA: 0x00056566 File Offset: 0x00054766
	// (set) Token: 0x06002016 RID: 8214 RVA: 0x0005656E File Offset: 0x0005476E
	public Action<Prop> Spawned { get; set; }

	// Token: 0x17000512 RID: 1298
	// (get) Token: 0x06002017 RID: 8215 RVA: 0x00056577 File Offset: 0x00054777
	// (set) Token: 0x06002018 RID: 8216 RVA: 0x0005657F File Offset: 0x0005477F
	public Player Spawner { get; set; }

	// Token: 0x06002019 RID: 8217 RVA: 0x00056588 File Offset: 0x00054788
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PropSpawnRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x0600201A RID: 8218 RVA: 0x000565D4 File Offset: 0x000547D4
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Type = ");
		builder.Append(this.Type.ToString());
		builder.Append(", Position = ");
		builder.Append(this.Position.ToString());
		builder.Append(", Rotation = ");
		builder.Append(this.Rotation.ToString());
		builder.Append(", Spawned = ");
		builder.Append(this.Spawned);
		builder.Append(", Spawner = ");
		builder.Append(this.Spawner);
		return true;
	}

	// Token: 0x0600201B RID: 8219 RVA: 0x00056689 File Offset: 0x00054889
	[CompilerGenerated]
	public static bool operator !=(PropSpawnRequested left, PropSpawnRequested right)
	{
		return !(left == right);
	}

	// Token: 0x0600201C RID: 8220 RVA: 0x00056695 File Offset: 0x00054895
	[CompilerGenerated]
	public static bool operator ==(PropSpawnRequested left, PropSpawnRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600201D RID: 8221 RVA: 0x000566A0 File Offset: 0x000548A0
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (((EqualityComparer<PropType>.Default.GetHashCode(this.<Type>k__BackingField) * -1521134295 + EqualityComparer<Vector3>.Default.GetHashCode(this.<Position>k__BackingField)) * -1521134295 + EqualityComparer<Quaternion>.Default.GetHashCode(this.<Rotation>k__BackingField)) * -1521134295 + EqualityComparer<Action<Prop>>.Default.GetHashCode(this.<Spawned>k__BackingField)) * -1521134295 + EqualityComparer<Player>.Default.GetHashCode(this.<Spawner>k__BackingField);
	}

	// Token: 0x0600201E RID: 8222 RVA: 0x00056719 File Offset: 0x00054919
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PropSpawnRequested && this.Equals((PropSpawnRequested)obj);
	}

	// Token: 0x0600201F RID: 8223 RVA: 0x00056734 File Offset: 0x00054934
	[CompilerGenerated]
	public bool Equals(PropSpawnRequested other)
	{
		return EqualityComparer<PropType>.Default.Equals(this.<Type>k__BackingField, other.<Type>k__BackingField) && EqualityComparer<Vector3>.Default.Equals(this.<Position>k__BackingField, other.<Position>k__BackingField) && EqualityComparer<Quaternion>.Default.Equals(this.<Rotation>k__BackingField, other.<Rotation>k__BackingField) && EqualityComparer<Action<Prop>>.Default.Equals(this.<Spawned>k__BackingField, other.<Spawned>k__BackingField) && EqualityComparer<Player>.Default.Equals(this.<Spawner>k__BackingField, other.<Spawner>k__BackingField);
	}

	// Token: 0x06002020 RID: 8224 RVA: 0x000567B9 File Offset: 0x000549B9
	[CompilerGenerated]
	public void Deconstruct(out PropType Type, out Vector3 Position, out Quaternion Rotation, out Action<Prop> Spawned, out Player Spawner)
	{
		Type = this.Type;
		Position = this.Position;
		Rotation = this.Rotation;
		Spawned = this.Spawned;
		Spawner = this.Spawner;
	}
}
