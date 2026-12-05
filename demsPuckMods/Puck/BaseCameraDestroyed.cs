using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020001AD RID: 429
public readonly struct BaseCameraDestroyed : IEquatable<BaseCameraDestroyed>
{
	// Token: 0x06000C5D RID: 3165 RVA: 0x0001ADDD File Offset: 0x00018FDD
	public BaseCameraDestroyed(BaseCamera BaseCamera)
	{
		this.BaseCamera = BaseCamera;
	}

	// Token: 0x1700023C RID: 572
	// (get) Token: 0x06000C5E RID: 3166 RVA: 0x0001ADE6 File Offset: 0x00018FE6
	// (set) Token: 0x06000C5F RID: 3167 RVA: 0x0001ADDD File Offset: 0x00018FDD
	public BaseCamera BaseCamera { get; set; }

	// Token: 0x06000C60 RID: 3168 RVA: 0x0001ADF0 File Offset: 0x00018FF0
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("BaseCameraDestroyed");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000C61 RID: 3169 RVA: 0x0001AE3C File Offset: 0x0001903C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("BaseCamera = ");
		builder.Append(this.BaseCamera);
		return true;
	}

	// Token: 0x06000C62 RID: 3170 RVA: 0x0001AE58 File Offset: 0x00019058
	[CompilerGenerated]
	public static bool operator !=(BaseCameraDestroyed left, BaseCameraDestroyed right)
	{
		return !(left == right);
	}

	// Token: 0x06000C63 RID: 3171 RVA: 0x0001AE64 File Offset: 0x00019064
	[CompilerGenerated]
	public static bool operator ==(BaseCameraDestroyed left, BaseCameraDestroyed right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000C64 RID: 3172 RVA: 0x0001AE6E File Offset: 0x0001906E
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<BaseCamera>.Default.GetHashCode(this.<BaseCamera>k__BackingField);
	}

	// Token: 0x06000C65 RID: 3173 RVA: 0x0001AE80 File Offset: 0x00019080
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is BaseCameraDestroyed && this.Equals((BaseCameraDestroyed)obj);
	}

	// Token: 0x06000C66 RID: 3174 RVA: 0x0001AE98 File Offset: 0x00019098
	[CompilerGenerated]
	public bool Equals(BaseCameraDestroyed other)
	{
		return EqualityComparer<BaseCamera>.Default.Equals(this.<BaseCamera>k__BackingField, other.<BaseCamera>k__BackingField);
	}

	// Token: 0x06000C67 RID: 3175 RVA: 0x0001AEB0 File Offset: 0x000190B0
	[CompilerGenerated]
	public void Deconstruct(out BaseCamera BaseCamera)
	{
		BaseCamera = this.BaseCamera;
	}
}
