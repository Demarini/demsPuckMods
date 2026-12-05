using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200045F RID: 1119
public readonly struct MinimapHorizontalPositionChanged : IEquatable<MinimapHorizontalPositionChanged>
{
	// Token: 0x0600271F RID: 10015 RVA: 0x0006A893 File Offset: 0x00068A93
	public MinimapHorizontalPositionChanged(float OldValue, float NewValue)
	{
		this.OldValue = OldValue;
		this.NewValue = NewValue;
	}

	// Token: 0x1700060E RID: 1550
	// (get) Token: 0x06002720 RID: 10016 RVA: 0x0006A8A3 File Offset: 0x00068AA3
	// (set) Token: 0x06002721 RID: 10017 RVA: 0x0006A8AB File Offset: 0x00068AAB
	public float OldValue { get; set; }

	// Token: 0x1700060F RID: 1551
	// (get) Token: 0x06002722 RID: 10018 RVA: 0x0006A8B4 File Offset: 0x00068AB4
	// (set) Token: 0x06002723 RID: 10019 RVA: 0x0006A8BC File Offset: 0x00068ABC
	public float NewValue { get; set; }

	// Token: 0x06002724 RID: 10020 RVA: 0x0006A8C8 File Offset: 0x00068AC8
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("MinimapHorizontalPositionChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002725 RID: 10021 RVA: 0x0006A914 File Offset: 0x00068B14
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldValue = ");
		builder.Append(this.OldValue.ToString());
		builder.Append(", NewValue = ");
		builder.Append(this.NewValue.ToString());
		return true;
	}

	// Token: 0x06002726 RID: 10022 RVA: 0x0006A970 File Offset: 0x00068B70
	[CompilerGenerated]
	public static bool operator !=(MinimapHorizontalPositionChanged left, MinimapHorizontalPositionChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06002727 RID: 10023 RVA: 0x0006A97C File Offset: 0x00068B7C
	[CompilerGenerated]
	public static bool operator ==(MinimapHorizontalPositionChanged left, MinimapHorizontalPositionChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002728 RID: 10024 RVA: 0x0006A986 File Offset: 0x00068B86
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<float>.Default.GetHashCode(this.<OldValue>k__BackingField) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(this.<NewValue>k__BackingField);
	}

	// Token: 0x06002729 RID: 10025 RVA: 0x0006A9AF File Offset: 0x00068BAF
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is MinimapHorizontalPositionChanged && this.Equals((MinimapHorizontalPositionChanged)obj);
	}

	// Token: 0x0600272A RID: 10026 RVA: 0x0006A9C7 File Offset: 0x00068BC7
	[CompilerGenerated]
	public bool Equals(MinimapHorizontalPositionChanged other)
	{
		return EqualityComparer<float>.Default.Equals(this.<OldValue>k__BackingField, other.<OldValue>k__BackingField) && EqualityComparer<float>.Default.Equals(this.<NewValue>k__BackingField, other.<NewValue>k__BackingField);
	}

	// Token: 0x0600272B RID: 10027 RVA: 0x0006A9F9 File Offset: 0x00068BF9
	[CompilerGenerated]
	public void Deconstruct(out float OldValue, out float NewValue)
	{
		OldValue = this.OldValue;
		NewValue = this.NewValue;
	}
}
