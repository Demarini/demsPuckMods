using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020001B5 RID: 437
public readonly struct CameraRegistered : IEquatable<CameraRegistered>
{
	// Token: 0x06000CB5 RID: 3253 RVA: 0x0001B4BE File Offset: 0x000196BE
	public CameraRegistered(BaseCamera Camera)
	{
		this.Camera = Camera;
	}

	// Token: 0x17000244 RID: 580
	// (get) Token: 0x06000CB6 RID: 3254 RVA: 0x0001B4C7 File Offset: 0x000196C7
	// (set) Token: 0x06000CB7 RID: 3255 RVA: 0x0001B4BE File Offset: 0x000196BE
	public BaseCamera Camera { get; set; }

	// Token: 0x06000CB8 RID: 3256 RVA: 0x0001B4D0 File Offset: 0x000196D0
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("CameraRegistered");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000CB9 RID: 3257 RVA: 0x0001B51C File Offset: 0x0001971C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Camera = ");
		builder.Append(this.Camera);
		return true;
	}

	// Token: 0x06000CBA RID: 3258 RVA: 0x0001B538 File Offset: 0x00019738
	[CompilerGenerated]
	public static bool operator !=(CameraRegistered left, CameraRegistered right)
	{
		return !(left == right);
	}

	// Token: 0x06000CBB RID: 3259 RVA: 0x0001B544 File Offset: 0x00019744
	[CompilerGenerated]
	public static bool operator ==(CameraRegistered left, CameraRegistered right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000CBC RID: 3260 RVA: 0x0001B54E File Offset: 0x0001974E
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<BaseCamera>.Default.GetHashCode(this.<Camera>k__BackingField);
	}

	// Token: 0x06000CBD RID: 3261 RVA: 0x0001B560 File Offset: 0x00019760
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is CameraRegistered && this.Equals((CameraRegistered)obj);
	}

	// Token: 0x06000CBE RID: 3262 RVA: 0x0001B578 File Offset: 0x00019778
	[CompilerGenerated]
	public bool Equals(CameraRegistered other)
	{
		return EqualityComparer<BaseCamera>.Default.Equals(this.<Camera>k__BackingField, other.<Camera>k__BackingField);
	}

	// Token: 0x06000CBF RID: 3263 RVA: 0x0001B590 File Offset: 0x00019790
	[CompilerGenerated]
	public void Deconstruct(out BaseCamera Camera)
	{
		Camera = this.Camera;
	}
}
