using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020003EF RID: 1007
public readonly struct ServerObjectSynchronizationDiagnostics : IServerEvent, IEquatable<ServerObjectSynchronizationDiagnostics>
{
	// Token: 0x060022F9 RID: 8953 RVA: 0x000606B2 File Offset: 0x0005E8B2
	public ServerObjectSynchronizationDiagnostics(SynchronizedObjectServerDiagnosticsData DiagnosticsData)
	{
		this.DiagnosticsData = DiagnosticsData;
	}

	// Token: 0x17000583 RID: 1411
	// (get) Token: 0x060022FA RID: 8954 RVA: 0x000606BB File Offset: 0x0005E8BB
	// (set) Token: 0x060022FB RID: 8955 RVA: 0x000606B2 File Offset: 0x0005E8B2
	public SynchronizedObjectServerDiagnosticsData DiagnosticsData { get; set; }

	// Token: 0x060022FC RID: 8956 RVA: 0x000606C4 File Offset: 0x0005E8C4
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ServerObjectSynchronizationDiagnostics");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060022FD RID: 8957 RVA: 0x00060710 File Offset: 0x0005E910
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("DiagnosticsData = ");
		builder.Append(this.DiagnosticsData.ToString());
		return true;
	}

	// Token: 0x060022FE RID: 8958 RVA: 0x00060745 File Offset: 0x0005E945
	[CompilerGenerated]
	public static bool operator !=(ServerObjectSynchronizationDiagnostics left, ServerObjectSynchronizationDiagnostics right)
	{
		return !(left == right);
	}

	// Token: 0x060022FF RID: 8959 RVA: 0x00060751 File Offset: 0x0005E951
	[CompilerGenerated]
	public static bool operator ==(ServerObjectSynchronizationDiagnostics left, ServerObjectSynchronizationDiagnostics right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002300 RID: 8960 RVA: 0x0006075B File Offset: 0x0005E95B
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<SynchronizedObjectServerDiagnosticsData>.Default.GetHashCode(this.<DiagnosticsData>k__BackingField);
	}

	// Token: 0x06002301 RID: 8961 RVA: 0x0006076D File Offset: 0x0005E96D
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ServerObjectSynchronizationDiagnostics && this.Equals((ServerObjectSynchronizationDiagnostics)obj);
	}

	// Token: 0x06002302 RID: 8962 RVA: 0x00060785 File Offset: 0x0005E985
	[CompilerGenerated]
	public bool Equals(ServerObjectSynchronizationDiagnostics other)
	{
		return EqualityComparer<SynchronizedObjectServerDiagnosticsData>.Default.Equals(this.<DiagnosticsData>k__BackingField, other.<DiagnosticsData>k__BackingField);
	}

	// Token: 0x06002303 RID: 8963 RVA: 0x0006079D File Offset: 0x0005E99D
	[CompilerGenerated]
	public void Deconstruct(out SynchronizedObjectServerDiagnosticsData DiagnosticsData)
	{
		DiagnosticsData = this.DiagnosticsData;
	}
}
