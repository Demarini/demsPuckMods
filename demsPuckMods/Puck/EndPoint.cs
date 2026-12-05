using System;

// Token: 0x020001F5 RID: 501
public class EndPoint : IEquatable<EndPoint>
{
	// Token: 0x1700029F RID: 671
	// (get) Token: 0x06000EF6 RID: 3830 RVA: 0x00020507 File Offset: 0x0001E707
	// (set) Token: 0x06000EF7 RID: 3831 RVA: 0x0002050F File Offset: 0x0001E70F
	public string ipAddress { get; set; }

	// Token: 0x170002A0 RID: 672
	// (get) Token: 0x06000EF8 RID: 3832 RVA: 0x00020518 File Offset: 0x0001E718
	// (set) Token: 0x06000EF9 RID: 3833 RVA: 0x00020520 File Offset: 0x0001E720
	public ushort port { get; set; }

	// Token: 0x06000EFA RID: 3834 RVA: 0x00020529 File Offset: 0x0001E729
	public EndPoint(string ipAddress, ushort port)
	{
		this.ipAddress = ipAddress;
		this.port = port;
	}

	// Token: 0x06000EFB RID: 3835 RVA: 0x0002053F File Offset: 0x0001E73F
	public bool Equals(EndPoint other)
	{
		return other != null && this.ipAddress == other.ipAddress && this.port == other.port;
	}

	// Token: 0x06000EFC RID: 3836 RVA: 0x0002056C File Offset: 0x0001E76C
	public override bool Equals(object obj)
	{
		EndPoint endPoint = obj as EndPoint;
		return endPoint != null && this.Equals(endPoint);
	}

	// Token: 0x06000EFD RID: 3837 RVA: 0x0002058C File Offset: 0x0001E78C
	public static bool operator ==(EndPoint a, EndPoint b)
	{
		if (a == null)
		{
			return b == null;
		}
		return a.Equals(b);
	}

	// Token: 0x06000EFE RID: 3838 RVA: 0x0002059D File Offset: 0x0001E79D
	public static bool operator !=(EndPoint a, EndPoint b)
	{
		return !(a == b);
	}

	// Token: 0x06000EFF RID: 3839 RVA: 0x000205A9 File Offset: 0x0001E7A9
	public override int GetHashCode()
	{
		return HashCode.Combine<string, ushort>(this.ipAddress, this.port);
	}

	// Token: 0x06000F00 RID: 3840 RVA: 0x000205BC File Offset: 0x0001E7BC
	public override string ToString()
	{
		return string.Format("{0}:{1}", this.ipAddress, this.port);
	}
}
