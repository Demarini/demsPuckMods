using System;

// Token: 0x02000226 RID: 550
public class EndPoint : IEquatable<EndPoint>
{
	// Token: 0x17000141 RID: 321
	// (get) Token: 0x06000FB2 RID: 4018 RVA: 0x00047A68 File Offset: 0x00045C68
	// (set) Token: 0x06000FB3 RID: 4019 RVA: 0x00047A70 File Offset: 0x00045C70
	public string ipAddress { get; set; }

	// Token: 0x17000142 RID: 322
	// (get) Token: 0x06000FB4 RID: 4020 RVA: 0x00047A79 File Offset: 0x00045C79
	// (set) Token: 0x06000FB5 RID: 4021 RVA: 0x00047A81 File Offset: 0x00045C81
	public ushort port { get; set; }

	// Token: 0x06000FB6 RID: 4022 RVA: 0x00047A8A File Offset: 0x00045C8A
	public EndPoint(string ipAddress, ushort port)
	{
		this.ipAddress = ipAddress;
		this.port = port;
	}

	// Token: 0x06000FB7 RID: 4023 RVA: 0x00047AA0 File Offset: 0x00045CA0
	public bool Equals(EndPoint other)
	{
		return other != null && this.ipAddress == other.ipAddress && this.port == other.port;
	}

	// Token: 0x06000FB8 RID: 4024 RVA: 0x00047ACC File Offset: 0x00045CCC
	public override bool Equals(object obj)
	{
		EndPoint endPoint = obj as EndPoint;
		return endPoint != null && this.Equals(endPoint);
	}

	// Token: 0x06000FB9 RID: 4025 RVA: 0x00047AEC File Offset: 0x00045CEC
	public static bool operator ==(EndPoint a, EndPoint b)
	{
		if (a == null)
		{
			return b == null;
		}
		return a.Equals(b);
	}

	// Token: 0x06000FBA RID: 4026 RVA: 0x00047AFD File Offset: 0x00045CFD
	public static bool operator !=(EndPoint a, EndPoint b)
	{
		return !(a == b);
	}

	// Token: 0x06000FBB RID: 4027 RVA: 0x00047B09 File Offset: 0x00045D09
	public override int GetHashCode()
	{
		return HashCode.Combine<string, ushort>(this.ipAddress, this.port);
	}

	// Token: 0x06000FBC RID: 4028 RVA: 0x00047B1C File Offset: 0x00045D1C
	public override string ToString()
	{
		return string.Format("{0}:{1}", this.ipAddress, this.port);
	}
}
