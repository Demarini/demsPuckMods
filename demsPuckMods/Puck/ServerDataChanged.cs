using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020000DE RID: 222
public readonly struct ServerDataChanged : IEquatable<ServerDataChanged>
{
	// Token: 0x0600074C RID: 1868 RVA: 0x00010A7E File Offset: 0x0000EC7E
	public ServerDataChanged(ServerData OldServerData, ServerData NewServerData)
	{
		this.OldServerData = OldServerData;
		this.NewServerData = NewServerData;
	}

	// Token: 0x17000170 RID: 368
	// (get) Token: 0x0600074D RID: 1869 RVA: 0x00010A8E File Offset: 0x0000EC8E
	// (set) Token: 0x0600074E RID: 1870 RVA: 0x00010A96 File Offset: 0x0000EC96
	public ServerData OldServerData { get; set; }

	// Token: 0x17000171 RID: 369
	// (get) Token: 0x0600074F RID: 1871 RVA: 0x00010A9F File Offset: 0x0000EC9F
	// (set) Token: 0x06000750 RID: 1872 RVA: 0x00010AA7 File Offset: 0x0000ECA7
	public ServerData NewServerData { get; set; }

	// Token: 0x06000751 RID: 1873 RVA: 0x00010AB0 File Offset: 0x0000ECB0
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ServerDataChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000752 RID: 1874 RVA: 0x00010AFC File Offset: 0x0000ECFC
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldServerData = ");
		builder.Append(this.OldServerData);
		builder.Append(", NewServerData = ");
		builder.Append(this.NewServerData);
		return true;
	}

	// Token: 0x06000753 RID: 1875 RVA: 0x00010B31 File Offset: 0x0000ED31
	[CompilerGenerated]
	public static bool operator !=(ServerDataChanged left, ServerDataChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06000754 RID: 1876 RVA: 0x00010B3D File Offset: 0x0000ED3D
	[CompilerGenerated]
	public static bool operator ==(ServerDataChanged left, ServerDataChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000755 RID: 1877 RVA: 0x00010B47 File Offset: 0x0000ED47
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<ServerData>.Default.GetHashCode(this.<OldServerData>k__BackingField) * -1521134295 + EqualityComparer<ServerData>.Default.GetHashCode(this.<NewServerData>k__BackingField);
	}

	// Token: 0x06000756 RID: 1878 RVA: 0x00010B70 File Offset: 0x0000ED70
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ServerDataChanged && this.Equals((ServerDataChanged)obj);
	}

	// Token: 0x06000757 RID: 1879 RVA: 0x00010B88 File Offset: 0x0000ED88
	[CompilerGenerated]
	public bool Equals(ServerDataChanged other)
	{
		return EqualityComparer<ServerData>.Default.Equals(this.<OldServerData>k__BackingField, other.<OldServerData>k__BackingField) && EqualityComparer<ServerData>.Default.Equals(this.<NewServerData>k__BackingField, other.<NewServerData>k__BackingField);
	}

	// Token: 0x06000758 RID: 1880 RVA: 0x00010BBA File Offset: 0x0000EDBA
	[CompilerGenerated]
	public void Deconstruct(out ServerData OldServerData, out ServerData NewServerData)
	{
		OldServerData = this.OldServerData;
		NewServerData = this.NewServerData;
	}
}
