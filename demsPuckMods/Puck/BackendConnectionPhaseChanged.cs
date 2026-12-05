using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200009C RID: 156
public readonly struct BackendConnectionPhaseChanged : IEquatable<BackendConnectionPhaseChanged>
{
	// Token: 0x060004F2 RID: 1266 RVA: 0x0000CCDA File Offset: 0x0000AEDA
	public BackendConnectionPhaseChanged(BackendConnectionPhase OldBackendConnectionPhase, BackendConnectionPhase NewBackendConnectionPhase)
	{
		this.OldBackendConnectionPhase = OldBackendConnectionPhase;
		this.NewBackendConnectionPhase = NewBackendConnectionPhase;
	}

	// Token: 0x1700011B RID: 283
	// (get) Token: 0x060004F3 RID: 1267 RVA: 0x0000CCEA File Offset: 0x0000AEEA
	// (set) Token: 0x060004F4 RID: 1268 RVA: 0x0000CCF2 File Offset: 0x0000AEF2
	public BackendConnectionPhase OldBackendConnectionPhase { get; set; }

	// Token: 0x1700011C RID: 284
	// (get) Token: 0x060004F5 RID: 1269 RVA: 0x0000CCFB File Offset: 0x0000AEFB
	// (set) Token: 0x060004F6 RID: 1270 RVA: 0x0000CD03 File Offset: 0x0000AF03
	public BackendConnectionPhase NewBackendConnectionPhase { get; set; }

	// Token: 0x060004F7 RID: 1271 RVA: 0x0000CD0C File Offset: 0x0000AF0C
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("BackendConnectionPhaseChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060004F8 RID: 1272 RVA: 0x0000CD58 File Offset: 0x0000AF58
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldBackendConnectionPhase = ");
		builder.Append(this.OldBackendConnectionPhase.ToString());
		builder.Append(", NewBackendConnectionPhase = ");
		builder.Append(this.NewBackendConnectionPhase.ToString());
		return true;
	}

	// Token: 0x060004F9 RID: 1273 RVA: 0x0000CDB4 File Offset: 0x0000AFB4
	[CompilerGenerated]
	public static bool operator !=(BackendConnectionPhaseChanged left, BackendConnectionPhaseChanged right)
	{
		return !(left == right);
	}

	// Token: 0x060004FA RID: 1274 RVA: 0x0000CDC0 File Offset: 0x0000AFC0
	[CompilerGenerated]
	public static bool operator ==(BackendConnectionPhaseChanged left, BackendConnectionPhaseChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x060004FB RID: 1275 RVA: 0x0000CDCA File Offset: 0x0000AFCA
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<BackendConnectionPhase>.Default.GetHashCode(this.<OldBackendConnectionPhase>k__BackingField) * -1521134295 + EqualityComparer<BackendConnectionPhase>.Default.GetHashCode(this.<NewBackendConnectionPhase>k__BackingField);
	}

	// Token: 0x060004FC RID: 1276 RVA: 0x0000CDF3 File Offset: 0x0000AFF3
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is BackendConnectionPhaseChanged && this.Equals((BackendConnectionPhaseChanged)obj);
	}

	// Token: 0x060004FD RID: 1277 RVA: 0x0000CE0B File Offset: 0x0000B00B
	[CompilerGenerated]
	public bool Equals(BackendConnectionPhaseChanged other)
	{
		return EqualityComparer<BackendConnectionPhase>.Default.Equals(this.<OldBackendConnectionPhase>k__BackingField, other.<OldBackendConnectionPhase>k__BackingField) && EqualityComparer<BackendConnectionPhase>.Default.Equals(this.<NewBackendConnectionPhase>k__BackingField, other.<NewBackendConnectionPhase>k__BackingField);
	}

	// Token: 0x060004FE RID: 1278 RVA: 0x0000CE3D File Offset: 0x0000B03D
	[CompilerGenerated]
	public void Deconstruct(out BackendConnectionPhase OldBackendConnectionPhase, out BackendConnectionPhase NewBackendConnectionPhase)
	{
		OldBackendConnectionPhase = this.OldBackendConnectionPhase;
		NewBackendConnectionPhase = this.NewBackendConnectionPhase;
	}
}
