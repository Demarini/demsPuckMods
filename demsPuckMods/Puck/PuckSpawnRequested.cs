using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;

// Token: 0x020003B6 RID: 950
public readonly struct PuckSpawnRequested : IServerEvent, IEquatable<PuckSpawnRequested>
{
	// Token: 0x06002172 RID: 8562 RVA: 0x0005AD5A File Offset: 0x00058F5A
	public PuckSpawnRequested(Vector3 Position, Quaternion Rotation, bool IsReplay = false, Action<Puck> Spawned = null)
	{
		this.Position = Position;
		this.Rotation = Rotation;
		this.IsReplay = IsReplay;
		this.Spawned = Spawned;
	}

	// Token: 0x17000553 RID: 1363
	// (get) Token: 0x06002173 RID: 8563 RVA: 0x0005AD79 File Offset: 0x00058F79
	// (set) Token: 0x06002174 RID: 8564 RVA: 0x0005AD81 File Offset: 0x00058F81
	public Vector3 Position { get; set; }

	// Token: 0x17000554 RID: 1364
	// (get) Token: 0x06002175 RID: 8565 RVA: 0x0005AD8A File Offset: 0x00058F8A
	// (set) Token: 0x06002176 RID: 8566 RVA: 0x0005AD92 File Offset: 0x00058F92
	public Quaternion Rotation { get; set; }

	// Token: 0x17000555 RID: 1365
	// (get) Token: 0x06002177 RID: 8567 RVA: 0x0005AD9B File Offset: 0x00058F9B
	// (set) Token: 0x06002178 RID: 8568 RVA: 0x0005ADA3 File Offset: 0x00058FA3
	public bool IsReplay { get; set; }

	// Token: 0x17000556 RID: 1366
	// (get) Token: 0x06002179 RID: 8569 RVA: 0x0005ADAC File Offset: 0x00058FAC
	// (set) Token: 0x0600217A RID: 8570 RVA: 0x0005ADB4 File Offset: 0x00058FB4
	public Action<Puck> Spawned { get; set; }

	// Token: 0x0600217B RID: 8571 RVA: 0x0005ADC0 File Offset: 0x00058FC0
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PuckSpawnRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x0600217C RID: 8572 RVA: 0x0005AE0C File Offset: 0x0005900C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Position = ");
		builder.Append(this.Position.ToString());
		builder.Append(", Rotation = ");
		builder.Append(this.Rotation.ToString());
		builder.Append(", IsReplay = ");
		builder.Append(this.IsReplay.ToString());
		builder.Append(", Spawned = ");
		builder.Append(this.Spawned);
		return true;
	}

	// Token: 0x0600217D RID: 8573 RVA: 0x0005AEA8 File Offset: 0x000590A8
	[CompilerGenerated]
	public static bool operator !=(PuckSpawnRequested left, PuckSpawnRequested right)
	{
		return !(left == right);
	}

	// Token: 0x0600217E RID: 8574 RVA: 0x0005AEB4 File Offset: 0x000590B4
	[CompilerGenerated]
	public static bool operator ==(PuckSpawnRequested left, PuckSpawnRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600217F RID: 8575 RVA: 0x0005AEC0 File Offset: 0x000590C0
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((EqualityComparer<Vector3>.Default.GetHashCode(this.<Position>k__BackingField) * -1521134295 + EqualityComparer<Quaternion>.Default.GetHashCode(this.<Rotation>k__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<IsReplay>k__BackingField)) * -1521134295 + EqualityComparer<Action<Puck>>.Default.GetHashCode(this.<Spawned>k__BackingField);
	}

	// Token: 0x06002180 RID: 8576 RVA: 0x0005AF22 File Offset: 0x00059122
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PuckSpawnRequested && this.Equals((PuckSpawnRequested)obj);
	}

	// Token: 0x06002181 RID: 8577 RVA: 0x0005AF3C File Offset: 0x0005913C
	[CompilerGenerated]
	public bool Equals(PuckSpawnRequested other)
	{
		return EqualityComparer<Vector3>.Default.Equals(this.<Position>k__BackingField, other.<Position>k__BackingField) && EqualityComparer<Quaternion>.Default.Equals(this.<Rotation>k__BackingField, other.<Rotation>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<IsReplay>k__BackingField, other.<IsReplay>k__BackingField) && EqualityComparer<Action<Puck>>.Default.Equals(this.<Spawned>k__BackingField, other.<Spawned>k__BackingField);
	}

	// Token: 0x06002182 RID: 8578 RVA: 0x0005AFA9 File Offset: 0x000591A9
	[CompilerGenerated]
	public void Deconstruct(out Vector3 Position, out Quaternion Rotation, out bool IsReplay, out Action<Puck> Spawned)
	{
		Position = this.Position;
		Rotation = this.Rotation;
		IsReplay = this.IsReplay;
		Spawned = this.Spawned;
	}
}
