using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020001AE RID: 430
public readonly struct BaseCameraDisabled : IEquatable<BaseCameraDisabled>
{
	// Token: 0x06000C68 RID: 3176 RVA: 0x0001AEBA File Offset: 0x000190BA
	public BaseCameraDisabled(BaseCamera BaseCamera)
	{
		this.BaseCamera = BaseCamera;
	}

	// Token: 0x1700023D RID: 573
	// (get) Token: 0x06000C69 RID: 3177 RVA: 0x0001AEC3 File Offset: 0x000190C3
	// (set) Token: 0x06000C6A RID: 3178 RVA: 0x0001AEBA File Offset: 0x000190BA
	public BaseCamera BaseCamera { get; set; }

	// Token: 0x06000C6B RID: 3179 RVA: 0x0001AECC File Offset: 0x000190CC
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("BaseCameraDisabled");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000C6C RID: 3180 RVA: 0x0001AF18 File Offset: 0x00019118
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("BaseCamera = ");
		builder.Append(this.BaseCamera);
		return true;
	}

	// Token: 0x06000C6D RID: 3181 RVA: 0x0001AF34 File Offset: 0x00019134
	[CompilerGenerated]
	public static bool operator !=(BaseCameraDisabled left, BaseCameraDisabled right)
	{
		return !(left == right);
	}

	// Token: 0x06000C6E RID: 3182 RVA: 0x0001AF40 File Offset: 0x00019140
	[CompilerGenerated]
	public static bool operator ==(BaseCameraDisabled left, BaseCameraDisabled right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000C6F RID: 3183 RVA: 0x0001AF4A File Offset: 0x0001914A
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<BaseCamera>.Default.GetHashCode(this.<BaseCamera>k__BackingField);
	}

	// Token: 0x06000C70 RID: 3184 RVA: 0x0001AF5C File Offset: 0x0001915C
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is BaseCameraDisabled && this.Equals((BaseCameraDisabled)obj);
	}

	// Token: 0x06000C71 RID: 3185 RVA: 0x0001AF74 File Offset: 0x00019174
	[CompilerGenerated]
	public bool Equals(BaseCameraDisabled other)
	{
		return EqualityComparer<BaseCamera>.Default.Equals(this.<BaseCamera>k__BackingField, other.<BaseCamera>k__BackingField);
	}

	// Token: 0x06000C72 RID: 3186 RVA: 0x0001AF8C File Offset: 0x0001918C
	[CompilerGenerated]
	public void Deconstruct(out BaseCamera BaseCamera)
	{
		BaseCamera = this.BaseCamera;
	}
}
