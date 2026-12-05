using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020001AF RID: 431
public readonly struct BaseCameraEnabled : IEquatable<BaseCameraEnabled>
{
	// Token: 0x06000C73 RID: 3187 RVA: 0x0001AF96 File Offset: 0x00019196
	public BaseCameraEnabled(BaseCamera BaseCamera)
	{
		this.BaseCamera = BaseCamera;
	}

	// Token: 0x1700023E RID: 574
	// (get) Token: 0x06000C74 RID: 3188 RVA: 0x0001AF9F File Offset: 0x0001919F
	// (set) Token: 0x06000C75 RID: 3189 RVA: 0x0001AF96 File Offset: 0x00019196
	public BaseCamera BaseCamera { get; set; }

	// Token: 0x06000C76 RID: 3190 RVA: 0x0001AFA8 File Offset: 0x000191A8
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("BaseCameraEnabled");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000C77 RID: 3191 RVA: 0x0001AFF4 File Offset: 0x000191F4
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("BaseCamera = ");
		builder.Append(this.BaseCamera);
		return true;
	}

	// Token: 0x06000C78 RID: 3192 RVA: 0x0001B010 File Offset: 0x00019210
	[CompilerGenerated]
	public static bool operator !=(BaseCameraEnabled left, BaseCameraEnabled right)
	{
		return !(left == right);
	}

	// Token: 0x06000C79 RID: 3193 RVA: 0x0001B01C File Offset: 0x0001921C
	[CompilerGenerated]
	public static bool operator ==(BaseCameraEnabled left, BaseCameraEnabled right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000C7A RID: 3194 RVA: 0x0001B026 File Offset: 0x00019226
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<BaseCamera>.Default.GetHashCode(this.<BaseCamera>k__BackingField);
	}

	// Token: 0x06000C7B RID: 3195 RVA: 0x0001B038 File Offset: 0x00019238
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is BaseCameraEnabled && this.Equals((BaseCameraEnabled)obj);
	}

	// Token: 0x06000C7C RID: 3196 RVA: 0x0001B050 File Offset: 0x00019250
	[CompilerGenerated]
	public bool Equals(BaseCameraEnabled other)
	{
		return EqualityComparer<BaseCamera>.Default.Equals(this.<BaseCamera>k__BackingField, other.<BaseCamera>k__BackingField);
	}

	// Token: 0x06000C7D RID: 3197 RVA: 0x0001B068 File Offset: 0x00019268
	[CompilerGenerated]
	public void Deconstruct(out BaseCamera BaseCamera)
	{
		BaseCamera = this.BaseCamera;
	}
}
