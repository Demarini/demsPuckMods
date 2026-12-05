using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine;

// Token: 0x020002C4 RID: 708
public readonly struct MarkerArea : IEquatable<MarkerArea>
{
	// Token: 0x06001703 RID: 5891 RVA: 0x0003861D File Offset: 0x0003681D
	public MarkerArea(MarkerShape Shape, Vector3 Position, Quaternion Rotation, Vector2 Size, float Opacity = 1f, Color? Color = null, float? Height = null)
	{
		this.Shape = Shape;
		this.Position = Position;
		this.Rotation = Rotation;
		this.Size = Size;
		this.Opacity = Opacity;
		this.Color = Color;
		this.Height = Height;
	}

	// Token: 0x170003A9 RID: 937
	// (get) Token: 0x06001704 RID: 5892 RVA: 0x00038654 File Offset: 0x00036854
	// (set) Token: 0x06001705 RID: 5893 RVA: 0x0003865C File Offset: 0x0003685C
	public MarkerShape Shape { get; set; }

	// Token: 0x170003AA RID: 938
	// (get) Token: 0x06001706 RID: 5894 RVA: 0x00038665 File Offset: 0x00036865
	// (set) Token: 0x06001707 RID: 5895 RVA: 0x0003866D File Offset: 0x0003686D
	public Vector3 Position { get; set; }

	// Token: 0x170003AB RID: 939
	// (get) Token: 0x06001708 RID: 5896 RVA: 0x00038676 File Offset: 0x00036876
	// (set) Token: 0x06001709 RID: 5897 RVA: 0x0003867E File Offset: 0x0003687E
	public Quaternion Rotation { get; set; }

	// Token: 0x170003AC RID: 940
	// (get) Token: 0x0600170A RID: 5898 RVA: 0x00038687 File Offset: 0x00036887
	// (set) Token: 0x0600170B RID: 5899 RVA: 0x0003868F File Offset: 0x0003688F
	public Vector2 Size { get; set; }

	// Token: 0x170003AD RID: 941
	// (get) Token: 0x0600170C RID: 5900 RVA: 0x00038698 File Offset: 0x00036898
	// (set) Token: 0x0600170D RID: 5901 RVA: 0x000386A0 File Offset: 0x000368A0
	public float Opacity { get; set; }

	// Token: 0x170003AE RID: 942
	// (get) Token: 0x0600170E RID: 5902 RVA: 0x000386A9 File Offset: 0x000368A9
	// (set) Token: 0x0600170F RID: 5903 RVA: 0x000386B1 File Offset: 0x000368B1
	public Color? Color { get; set; }

	// Token: 0x170003AF RID: 943
	// (get) Token: 0x06001710 RID: 5904 RVA: 0x000386BA File Offset: 0x000368BA
	// (set) Token: 0x06001711 RID: 5905 RVA: 0x000386C2 File Offset: 0x000368C2
	public float? Height { get; set; }

	// Token: 0x170003B0 RID: 944
	// (get) Token: 0x06001712 RID: 5906 RVA: 0x000386CB File Offset: 0x000368CB
	public Vector3 Forward
	{
		get
		{
			return this.Rotation * Vector3.forward;
		}
	}

	// Token: 0x170003B1 RID: 945
	// (get) Token: 0x06001713 RID: 5907 RVA: 0x000386DD File Offset: 0x000368DD
	public float Radius
	{
		get
		{
			return this.Size.x * 0.5f;
		}
	}

	// Token: 0x06001714 RID: 5908 RVA: 0x000386F0 File Offset: 0x000368F0
	public static MarkerArea Cylinder(Vector3 position, float radius)
	{
		float num = radius * 2f;
		return new MarkerArea(MarkerShape.Cylinder, position, Quaternion.identity, new Vector2(num, num), 1f, null, null);
	}

	// Token: 0x06001715 RID: 5909 RVA: 0x00038730 File Offset: 0x00036930
	public static MarkerArea Box(Vector3 position, Vector3 forward, float width, float depth)
	{
		Quaternion rotation = Quaternion.LookRotation(VectorMath.Flatten(forward), Vector3.up);
		return new MarkerArea(MarkerShape.Box, position, rotation, new Vector2(width, depth), 1f, null, null);
	}

	// Token: 0x06001716 RID: 5910 RVA: 0x00038774 File Offset: 0x00036974
	public static MarkerArea FromBounds(Bounds bounds, float minimumDepth = 0f)
	{
		Vector3 position = new Vector3(bounds.center.x, bounds.min.y, bounds.center.z);
		float depth = Mathf.Max(bounds.size.z, minimumDepth);
		MarkerArea result = MarkerArea.Box(position, Vector3.forward, bounds.size.x, depth);
		result.Height = new float?(bounds.size.y);
		return result;
	}

	// Token: 0x06001717 RID: 5911 RVA: 0x000387F0 File Offset: 0x000369F0
	public bool Contains(Vector3 point)
	{
		Vector3 vector = Quaternion.Inverse(this.Rotation) * (point - this.Position);
		Vector2 vector2 = this.Size * 0.5f;
		if (this.Shape == MarkerShape.Cylinder)
		{
			return VectorMath.Flatten(vector).magnitude <= this.Radius;
		}
		return Mathf.Abs(vector.x) <= vector2.x && Mathf.Abs(vector.z) <= vector2.y;
	}

	// Token: 0x06001718 RID: 5912 RVA: 0x00038878 File Offset: 0x00036A78
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("MarkerArea");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001719 RID: 5913 RVA: 0x000388C4 File Offset: 0x00036AC4
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Shape = ");
		builder.Append(this.Shape.ToString());
		builder.Append(", Position = ");
		builder.Append(this.Position.ToString());
		builder.Append(", Rotation = ");
		builder.Append(this.Rotation.ToString());
		builder.Append(", Size = ");
		builder.Append(this.Size.ToString());
		builder.Append(", Opacity = ");
		builder.Append(this.Opacity.ToString());
		builder.Append(", Color = ");
		builder.Append(this.Color.ToString());
		builder.Append(", Height = ");
		builder.Append(this.Height.ToString());
		builder.Append(", Forward = ");
		builder.Append(this.Forward.ToString());
		builder.Append(", Radius = ");
		builder.Append(this.Radius.ToString());
		return true;
	}

	// Token: 0x0600171A RID: 5914 RVA: 0x00038A35 File Offset: 0x00036C35
	[CompilerGenerated]
	public static bool operator !=(MarkerArea left, MarkerArea right)
	{
		return !(left == right);
	}

	// Token: 0x0600171B RID: 5915 RVA: 0x00038A41 File Offset: 0x00036C41
	[CompilerGenerated]
	public static bool operator ==(MarkerArea left, MarkerArea right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600171C RID: 5916 RVA: 0x00038A4C File Offset: 0x00036C4C
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (((((EqualityComparer<MarkerShape>.Default.GetHashCode(this.<Shape>k__BackingField) * -1521134295 + EqualityComparer<Vector3>.Default.GetHashCode(this.<Position>k__BackingField)) * -1521134295 + EqualityComparer<Quaternion>.Default.GetHashCode(this.<Rotation>k__BackingField)) * -1521134295 + EqualityComparer<Vector2>.Default.GetHashCode(this.<Size>k__BackingField)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(this.<Opacity>k__BackingField)) * -1521134295 + EqualityComparer<UnityEngine.Color?>.Default.GetHashCode(this.<Color>k__BackingField)) * -1521134295 + EqualityComparer<float?>.Default.GetHashCode(this.<Height>k__BackingField);
	}

	// Token: 0x0600171D RID: 5917 RVA: 0x00038AF3 File Offset: 0x00036CF3
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is MarkerArea && this.Equals((MarkerArea)obj);
	}

	// Token: 0x0600171E RID: 5918 RVA: 0x00038B0C File Offset: 0x00036D0C
	[CompilerGenerated]
	public bool Equals(MarkerArea other)
	{
		return EqualityComparer<MarkerShape>.Default.Equals(this.<Shape>k__BackingField, other.<Shape>k__BackingField) && EqualityComparer<Vector3>.Default.Equals(this.<Position>k__BackingField, other.<Position>k__BackingField) && EqualityComparer<Quaternion>.Default.Equals(this.<Rotation>k__BackingField, other.<Rotation>k__BackingField) && EqualityComparer<Vector2>.Default.Equals(this.<Size>k__BackingField, other.<Size>k__BackingField) && EqualityComparer<float>.Default.Equals(this.<Opacity>k__BackingField, other.<Opacity>k__BackingField) && EqualityComparer<UnityEngine.Color?>.Default.Equals(this.<Color>k__BackingField, other.<Color>k__BackingField) && EqualityComparer<float?>.Default.Equals(this.<Height>k__BackingField, other.<Height>k__BackingField);
	}

	// Token: 0x0600171F RID: 5919 RVA: 0x00038BC4 File Offset: 0x00036DC4
	[CompilerGenerated]
	public void Deconstruct(out MarkerShape Shape, out Vector3 Position, out Quaternion Rotation, out Vector2 Size, out float Opacity, out Color? Color, out float? Height)
	{
		Shape = this.Shape;
		Position = this.Position;
		Rotation = this.Rotation;
		Size = this.Size;
		Opacity = this.Opacity;
		Color = this.Color;
		Height = this.Height;
	}
}
