using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000404 RID: 1028
public readonly struct ServerPreviewReceived : IEquatable<ServerPreviewReceived>
{
	// Token: 0x060023AD RID: 9133 RVA: 0x00062936 File Offset: 0x00060B36
	public ServerPreviewReceived(EndPoint EndPoint, ServerPreviewData PreviewData)
	{
		this.EndPoint = EndPoint;
		this.PreviewData = PreviewData;
	}

	// Token: 0x17000591 RID: 1425
	// (get) Token: 0x060023AE RID: 9134 RVA: 0x00062946 File Offset: 0x00060B46
	// (set) Token: 0x060023AF RID: 9135 RVA: 0x0006294E File Offset: 0x00060B4E
	public EndPoint EndPoint { get; set; }

	// Token: 0x17000592 RID: 1426
	// (get) Token: 0x060023B0 RID: 9136 RVA: 0x00062957 File Offset: 0x00060B57
	// (set) Token: 0x060023B1 RID: 9137 RVA: 0x0006295F File Offset: 0x00060B5F
	public ServerPreviewData PreviewData { get; set; }

	// Token: 0x060023B2 RID: 9138 RVA: 0x00062968 File Offset: 0x00060B68
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ServerPreviewReceived");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060023B3 RID: 9139 RVA: 0x000629B4 File Offset: 0x00060BB4
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("EndPoint = ");
		builder.Append(this.EndPoint);
		builder.Append(", PreviewData = ");
		builder.Append(this.PreviewData);
		return true;
	}

	// Token: 0x060023B4 RID: 9140 RVA: 0x000629E9 File Offset: 0x00060BE9
	[CompilerGenerated]
	public static bool operator !=(ServerPreviewReceived left, ServerPreviewReceived right)
	{
		return !(left == right);
	}

	// Token: 0x060023B5 RID: 9141 RVA: 0x000629F5 File Offset: 0x00060BF5
	[CompilerGenerated]
	public static bool operator ==(ServerPreviewReceived left, ServerPreviewReceived right)
	{
		return left.Equals(right);
	}

	// Token: 0x060023B6 RID: 9142 RVA: 0x000629FF File Offset: 0x00060BFF
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<EndPoint>.Default.GetHashCode(this.<EndPoint>k__BackingField) * -1521134295 + EqualityComparer<ServerPreviewData>.Default.GetHashCode(this.<PreviewData>k__BackingField);
	}

	// Token: 0x060023B7 RID: 9143 RVA: 0x00062A28 File Offset: 0x00060C28
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ServerPreviewReceived && this.Equals((ServerPreviewReceived)obj);
	}

	// Token: 0x060023B8 RID: 9144 RVA: 0x00062A40 File Offset: 0x00060C40
	[CompilerGenerated]
	public bool Equals(ServerPreviewReceived other)
	{
		return EqualityComparer<EndPoint>.Default.Equals(this.<EndPoint>k__BackingField, other.<EndPoint>k__BackingField) && EqualityComparer<ServerPreviewData>.Default.Equals(this.<PreviewData>k__BackingField, other.<PreviewData>k__BackingField);
	}

	// Token: 0x060023B9 RID: 9145 RVA: 0x00062A72 File Offset: 0x00060C72
	[CompilerGenerated]
	public void Deconstruct(out EndPoint EndPoint, out ServerPreviewData PreviewData)
	{
		EndPoint = this.EndPoint;
		PreviewData = this.PreviewData;
	}
}
