using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020001B0 RID: 432
public readonly struct BaseCameraStarted : IEquatable<BaseCameraStarted>
{
	// Token: 0x06000C7E RID: 3198 RVA: 0x0001B072 File Offset: 0x00019272
	public BaseCameraStarted(BaseCamera BaseCamera)
	{
		this.BaseCamera = BaseCamera;
	}

	// Token: 0x1700023F RID: 575
	// (get) Token: 0x06000C7F RID: 3199 RVA: 0x0001B07B File Offset: 0x0001927B
	// (set) Token: 0x06000C80 RID: 3200 RVA: 0x0001B072 File Offset: 0x00019272
	public BaseCamera BaseCamera { get; set; }

	// Token: 0x06000C81 RID: 3201 RVA: 0x0001B084 File Offset: 0x00019284
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("BaseCameraStarted");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000C82 RID: 3202 RVA: 0x0001B0D0 File Offset: 0x000192D0
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("BaseCamera = ");
		builder.Append(this.BaseCamera);
		return true;
	}

	// Token: 0x06000C83 RID: 3203 RVA: 0x0001B0EC File Offset: 0x000192EC
	[CompilerGenerated]
	public static bool operator !=(BaseCameraStarted left, BaseCameraStarted right)
	{
		return !(left == right);
	}

	// Token: 0x06000C84 RID: 3204 RVA: 0x0001B0F8 File Offset: 0x000192F8
	[CompilerGenerated]
	public static bool operator ==(BaseCameraStarted left, BaseCameraStarted right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000C85 RID: 3205 RVA: 0x0001B102 File Offset: 0x00019302
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<BaseCamera>.Default.GetHashCode(this.<BaseCamera>k__BackingField);
	}

	// Token: 0x06000C86 RID: 3206 RVA: 0x0001B114 File Offset: 0x00019314
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is BaseCameraStarted && this.Equals((BaseCameraStarted)obj);
	}

	// Token: 0x06000C87 RID: 3207 RVA: 0x0001B12C File Offset: 0x0001932C
	[CompilerGenerated]
	public bool Equals(BaseCameraStarted other)
	{
		return EqualityComparer<BaseCamera>.Default.Equals(this.<BaseCamera>k__BackingField, other.<BaseCamera>k__BackingField);
	}

	// Token: 0x06000C88 RID: 3208 RVA: 0x0001B144 File Offset: 0x00019344
	[CompilerGenerated]
	public void Deconstruct(out BaseCamera BaseCamera)
	{
		BaseCamera = this.BaseCamera;
	}
}
