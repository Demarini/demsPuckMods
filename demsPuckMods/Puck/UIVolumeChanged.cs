using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020004AD RID: 1197
public readonly struct UIVolumeChanged : IEquatable<UIVolumeChanged>
{
	// Token: 0x06002ABB RID: 10939 RVA: 0x000703CB File Offset: 0x0006E5CB
	public UIVolumeChanged(float OldValue, float NewValue)
	{
		this.OldValue = OldValue;
		this.NewValue = NewValue;
	}

	// Token: 0x1700067D RID: 1661
	// (get) Token: 0x06002ABC RID: 10940 RVA: 0x000703DB File Offset: 0x0006E5DB
	// (set) Token: 0x06002ABD RID: 10941 RVA: 0x000703E3 File Offset: 0x0006E5E3
	public float OldValue { get; set; }

	// Token: 0x1700067E RID: 1662
	// (get) Token: 0x06002ABE RID: 10942 RVA: 0x000703EC File Offset: 0x0006E5EC
	// (set) Token: 0x06002ABF RID: 10943 RVA: 0x000703F4 File Offset: 0x0006E5F4
	public float NewValue { get; set; }

	// Token: 0x06002AC0 RID: 10944 RVA: 0x00070400 File Offset: 0x0006E600
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("UIVolumeChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002AC1 RID: 10945 RVA: 0x0007044C File Offset: 0x0006E64C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldValue = ");
		builder.Append(this.OldValue.ToString());
		builder.Append(", NewValue = ");
		builder.Append(this.NewValue.ToString());
		return true;
	}

	// Token: 0x06002AC2 RID: 10946 RVA: 0x000704A8 File Offset: 0x0006E6A8
	[CompilerGenerated]
	public static bool operator !=(UIVolumeChanged left, UIVolumeChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06002AC3 RID: 10947 RVA: 0x000704B4 File Offset: 0x0006E6B4
	[CompilerGenerated]
	public static bool operator ==(UIVolumeChanged left, UIVolumeChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002AC4 RID: 10948 RVA: 0x000704BE File Offset: 0x0006E6BE
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<float>.Default.GetHashCode(this.<OldValue>k__BackingField) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(this.<NewValue>k__BackingField);
	}

	// Token: 0x06002AC5 RID: 10949 RVA: 0x000704E7 File Offset: 0x0006E6E7
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is UIVolumeChanged && this.Equals((UIVolumeChanged)obj);
	}

	// Token: 0x06002AC6 RID: 10950 RVA: 0x000704FF File Offset: 0x0006E6FF
	[CompilerGenerated]
	public bool Equals(UIVolumeChanged other)
	{
		return EqualityComparer<float>.Default.Equals(this.<OldValue>k__BackingField, other.<OldValue>k__BackingField) && EqualityComparer<float>.Default.Equals(this.<NewValue>k__BackingField, other.<NewValue>k__BackingField);
	}

	// Token: 0x06002AC7 RID: 10951 RVA: 0x00070531 File Offset: 0x0006E731
	[CompilerGenerated]
	public void Deconstruct(out float OldValue, out float NewValue)
	{
		OldValue = this.OldValue;
		NewValue = this.NewValue;
	}
}
