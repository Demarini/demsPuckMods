using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020001B6 RID: 438
public readonly struct CameraUnregistered : IEquatable<CameraUnregistered>
{
	// Token: 0x06000CC0 RID: 3264 RVA: 0x0001B59A File Offset: 0x0001979A
	public CameraUnregistered(BaseCamera Camera)
	{
		this.Camera = Camera;
	}

	// Token: 0x17000245 RID: 581
	// (get) Token: 0x06000CC1 RID: 3265 RVA: 0x0001B5A3 File Offset: 0x000197A3
	// (set) Token: 0x06000CC2 RID: 3266 RVA: 0x0001B59A File Offset: 0x0001979A
	public BaseCamera Camera { get; set; }

	// Token: 0x06000CC3 RID: 3267 RVA: 0x0001B5AC File Offset: 0x000197AC
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("CameraUnregistered");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000CC4 RID: 3268 RVA: 0x0001B5F8 File Offset: 0x000197F8
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Camera = ");
		builder.Append(this.Camera);
		return true;
	}

	// Token: 0x06000CC5 RID: 3269 RVA: 0x0001B614 File Offset: 0x00019814
	[CompilerGenerated]
	public static bool operator !=(CameraUnregistered left, CameraUnregistered right)
	{
		return !(left == right);
	}

	// Token: 0x06000CC6 RID: 3270 RVA: 0x0001B620 File Offset: 0x00019820
	[CompilerGenerated]
	public static bool operator ==(CameraUnregistered left, CameraUnregistered right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000CC7 RID: 3271 RVA: 0x0001B62A File Offset: 0x0001982A
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<BaseCamera>.Default.GetHashCode(this.<Camera>k__BackingField);
	}

	// Token: 0x06000CC8 RID: 3272 RVA: 0x0001B63C File Offset: 0x0001983C
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is CameraUnregistered && this.Equals((CameraUnregistered)obj);
	}

	// Token: 0x06000CC9 RID: 3273 RVA: 0x0001B654 File Offset: 0x00019854
	[CompilerGenerated]
	public bool Equals(CameraUnregistered other)
	{
		return EqualityComparer<BaseCamera>.Default.Equals(this.<Camera>k__BackingField, other.<Camera>k__BackingField);
	}

	// Token: 0x06000CCA RID: 3274 RVA: 0x0001B66C File Offset: 0x0001986C
	[CompilerGenerated]
	public void Deconstruct(out BaseCamera Camera)
	{
		Camera = this.Camera;
	}
}
