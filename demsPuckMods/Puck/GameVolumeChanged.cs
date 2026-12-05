using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200044F RID: 1103
public readonly struct GameVolumeChanged : IEquatable<GameVolumeChanged>
{
	// Token: 0x06002647 RID: 9799 RVA: 0x00068F0B File Offset: 0x0006710B
	public GameVolumeChanged(float OldValue, float NewValue)
	{
		this.OldValue = OldValue;
		this.NewValue = NewValue;
	}

	// Token: 0x170005EA RID: 1514
	// (get) Token: 0x06002648 RID: 9800 RVA: 0x00068F1B File Offset: 0x0006711B
	// (set) Token: 0x06002649 RID: 9801 RVA: 0x00068F23 File Offset: 0x00067123
	public float OldValue { get; set; }

	// Token: 0x170005EB RID: 1515
	// (get) Token: 0x0600264A RID: 9802 RVA: 0x00068F2C File Offset: 0x0006712C
	// (set) Token: 0x0600264B RID: 9803 RVA: 0x00068F34 File Offset: 0x00067134
	public float NewValue { get; set; }

	// Token: 0x0600264C RID: 9804 RVA: 0x00068F40 File Offset: 0x00067140
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("GameVolumeChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x0600264D RID: 9805 RVA: 0x00068F8C File Offset: 0x0006718C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldValue = ");
		builder.Append(this.OldValue.ToString());
		builder.Append(", NewValue = ");
		builder.Append(this.NewValue.ToString());
		return true;
	}

	// Token: 0x0600264E RID: 9806 RVA: 0x00068FE8 File Offset: 0x000671E8
	[CompilerGenerated]
	public static bool operator !=(GameVolumeChanged left, GameVolumeChanged right)
	{
		return !(left == right);
	}

	// Token: 0x0600264F RID: 9807 RVA: 0x00068FF4 File Offset: 0x000671F4
	[CompilerGenerated]
	public static bool operator ==(GameVolumeChanged left, GameVolumeChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002650 RID: 9808 RVA: 0x00068FFE File Offset: 0x000671FE
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<float>.Default.GetHashCode(this.<OldValue>k__BackingField) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(this.<NewValue>k__BackingField);
	}

	// Token: 0x06002651 RID: 9809 RVA: 0x00069027 File Offset: 0x00067227
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is GameVolumeChanged && this.Equals((GameVolumeChanged)obj);
	}

	// Token: 0x06002652 RID: 9810 RVA: 0x0006903F File Offset: 0x0006723F
	[CompilerGenerated]
	public bool Equals(GameVolumeChanged other)
	{
		return EqualityComparer<float>.Default.Equals(this.<OldValue>k__BackingField, other.<OldValue>k__BackingField) && EqualityComparer<float>.Default.Equals(this.<NewValue>k__BackingField, other.<NewValue>k__BackingField);
	}

	// Token: 0x06002653 RID: 9811 RVA: 0x00069071 File Offset: 0x00067271
	[CompilerGenerated]
	public void Deconstruct(out float OldValue, out float NewValue)
	{
		OldValue = this.OldValue;
		NewValue = this.NewValue;
	}
}
