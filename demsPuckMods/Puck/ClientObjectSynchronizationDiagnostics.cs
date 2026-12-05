using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020003EC RID: 1004
public readonly struct ClientObjectSynchronizationDiagnostics : IClientEvent, IEquatable<ClientObjectSynchronizationDiagnostics>
{
	// Token: 0x060022D8 RID: 8920 RVA: 0x00060403 File Offset: 0x0005E603
	public ClientObjectSynchronizationDiagnostics(SynchronizedObjectClientDiagnosticsData DiagnosticsData)
	{
		this.DiagnosticsData = DiagnosticsData;
	}

	// Token: 0x17000580 RID: 1408
	// (get) Token: 0x060022D9 RID: 8921 RVA: 0x0006040C File Offset: 0x0005E60C
	// (set) Token: 0x060022DA RID: 8922 RVA: 0x00060403 File Offset: 0x0005E603
	public SynchronizedObjectClientDiagnosticsData DiagnosticsData { get; set; }

	// Token: 0x060022DB RID: 8923 RVA: 0x00060414 File Offset: 0x0005E614
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ClientObjectSynchronizationDiagnostics");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060022DC RID: 8924 RVA: 0x00060460 File Offset: 0x0005E660
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("DiagnosticsData = ");
		builder.Append(this.DiagnosticsData.ToString());
		return true;
	}

	// Token: 0x060022DD RID: 8925 RVA: 0x00060495 File Offset: 0x0005E695
	[CompilerGenerated]
	public static bool operator !=(ClientObjectSynchronizationDiagnostics left, ClientObjectSynchronizationDiagnostics right)
	{
		return !(left == right);
	}

	// Token: 0x060022DE RID: 8926 RVA: 0x000604A1 File Offset: 0x0005E6A1
	[CompilerGenerated]
	public static bool operator ==(ClientObjectSynchronizationDiagnostics left, ClientObjectSynchronizationDiagnostics right)
	{
		return left.Equals(right);
	}

	// Token: 0x060022DF RID: 8927 RVA: 0x000604AB File Offset: 0x0005E6AB
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<SynchronizedObjectClientDiagnosticsData>.Default.GetHashCode(this.<DiagnosticsData>k__BackingField);
	}

	// Token: 0x060022E0 RID: 8928 RVA: 0x000604BD File Offset: 0x0005E6BD
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ClientObjectSynchronizationDiagnostics && this.Equals((ClientObjectSynchronizationDiagnostics)obj);
	}

	// Token: 0x060022E1 RID: 8929 RVA: 0x000604D5 File Offset: 0x0005E6D5
	[CompilerGenerated]
	public bool Equals(ClientObjectSynchronizationDiagnostics other)
	{
		return EqualityComparer<SynchronizedObjectClientDiagnosticsData>.Default.Equals(this.<DiagnosticsData>k__BackingField, other.<DiagnosticsData>k__BackingField);
	}

	// Token: 0x060022E2 RID: 8930 RVA: 0x000604ED File Offset: 0x0005E6ED
	[CompilerGenerated]
	public void Deconstruct(out SynchronizedObjectClientDiagnosticsData DiagnosticsData)
	{
		DiagnosticsData = this.DiagnosticsData;
	}
}
