using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020001E1 RID: 481
public readonly struct ServerNetworkDiagnostics : IServerEvent, IEquatable<ServerNetworkDiagnostics>
{
	// Token: 0x06000E52 RID: 3666 RVA: 0x0001F173 File Offset: 0x0001D373
	public ServerNetworkDiagnostics(NetworkDiagnostics NetworkDiagnostics)
	{
		this.NetworkDiagnostics = NetworkDiagnostics;
	}

	// Token: 0x17000289 RID: 649
	// (get) Token: 0x06000E53 RID: 3667 RVA: 0x0001F17C File Offset: 0x0001D37C
	// (set) Token: 0x06000E54 RID: 3668 RVA: 0x0001F173 File Offset: 0x0001D373
	public NetworkDiagnostics NetworkDiagnostics { get; set; }

	// Token: 0x06000E55 RID: 3669 RVA: 0x0001F184 File Offset: 0x0001D384
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ServerNetworkDiagnostics");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000E56 RID: 3670 RVA: 0x0001F1D0 File Offset: 0x0001D3D0
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("NetworkDiagnostics = ");
		builder.Append(this.NetworkDiagnostics.ToString());
		return true;
	}

	// Token: 0x06000E57 RID: 3671 RVA: 0x0001F205 File Offset: 0x0001D405
	[CompilerGenerated]
	public static bool operator !=(ServerNetworkDiagnostics left, ServerNetworkDiagnostics right)
	{
		return !(left == right);
	}

	// Token: 0x06000E58 RID: 3672 RVA: 0x0001F211 File Offset: 0x0001D411
	[CompilerGenerated]
	public static bool operator ==(ServerNetworkDiagnostics left, ServerNetworkDiagnostics right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000E59 RID: 3673 RVA: 0x0001F21B File Offset: 0x0001D41B
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<NetworkDiagnostics>.Default.GetHashCode(this.<NetworkDiagnostics>k__BackingField);
	}

	// Token: 0x06000E5A RID: 3674 RVA: 0x0001F22D File Offset: 0x0001D42D
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ServerNetworkDiagnostics && this.Equals((ServerNetworkDiagnostics)obj);
	}

	// Token: 0x06000E5B RID: 3675 RVA: 0x0001F245 File Offset: 0x0001D445
	[CompilerGenerated]
	public bool Equals(ServerNetworkDiagnostics other)
	{
		return EqualityComparer<NetworkDiagnostics>.Default.Equals(this.<NetworkDiagnostics>k__BackingField, other.<NetworkDiagnostics>k__BackingField);
	}

	// Token: 0x06000E5C RID: 3676 RVA: 0x0001F25D File Offset: 0x0001D45D
	[CompilerGenerated]
	public void Deconstruct(out NetworkDiagnostics NetworkDiagnostics)
	{
		NetworkDiagnostics = this.NetworkDiagnostics;
	}
}
