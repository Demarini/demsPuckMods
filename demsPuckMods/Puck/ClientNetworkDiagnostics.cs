using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020001E2 RID: 482
public readonly struct ClientNetworkDiagnostics : IClientEvent, IEquatable<ClientNetworkDiagnostics>
{
	// Token: 0x06000E5D RID: 3677 RVA: 0x0001F26B File Offset: 0x0001D46B
	public ClientNetworkDiagnostics(NetworkDiagnostics NetworkDiagnostics)
	{
		this.NetworkDiagnostics = NetworkDiagnostics;
	}

	// Token: 0x1700028A RID: 650
	// (get) Token: 0x06000E5E RID: 3678 RVA: 0x0001F274 File Offset: 0x0001D474
	// (set) Token: 0x06000E5F RID: 3679 RVA: 0x0001F26B File Offset: 0x0001D46B
	public NetworkDiagnostics NetworkDiagnostics { get; set; }

	// Token: 0x06000E60 RID: 3680 RVA: 0x0001F27C File Offset: 0x0001D47C
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ClientNetworkDiagnostics");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000E61 RID: 3681 RVA: 0x0001F2C8 File Offset: 0x0001D4C8
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("NetworkDiagnostics = ");
		builder.Append(this.NetworkDiagnostics.ToString());
		return true;
	}

	// Token: 0x06000E62 RID: 3682 RVA: 0x0001F2FD File Offset: 0x0001D4FD
	[CompilerGenerated]
	public static bool operator !=(ClientNetworkDiagnostics left, ClientNetworkDiagnostics right)
	{
		return !(left == right);
	}

	// Token: 0x06000E63 RID: 3683 RVA: 0x0001F309 File Offset: 0x0001D509
	[CompilerGenerated]
	public static bool operator ==(ClientNetworkDiagnostics left, ClientNetworkDiagnostics right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000E64 RID: 3684 RVA: 0x0001F313 File Offset: 0x0001D513
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<NetworkDiagnostics>.Default.GetHashCode(this.<NetworkDiagnostics>k__BackingField);
	}

	// Token: 0x06000E65 RID: 3685 RVA: 0x0001F325 File Offset: 0x0001D525
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ClientNetworkDiagnostics && this.Equals((ClientNetworkDiagnostics)obj);
	}

	// Token: 0x06000E66 RID: 3686 RVA: 0x0001F33D File Offset: 0x0001D53D
	[CompilerGenerated]
	public bool Equals(ClientNetworkDiagnostics other)
	{
		return EqualityComparer<NetworkDiagnostics>.Default.Equals(this.<NetworkDiagnostics>k__BackingField, other.<NetworkDiagnostics>k__BackingField);
	}

	// Token: 0x06000E67 RID: 3687 RVA: 0x0001F355 File Offset: 0x0001D555
	[CompilerGenerated]
	public void Deconstruct(out NetworkDiagnostics NetworkDiagnostics)
	{
		NetworkDiagnostics = this.NetworkDiagnostics;
	}
}
