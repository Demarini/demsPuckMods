using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020001E6 RID: 486
public readonly struct ReconnectionStateChanged : IEquatable<ReconnectionStateChanged>
{
	// Token: 0x06000E73 RID: 3699 RVA: 0x0001F43E File Offset: 0x0001D63E
	public ReconnectionStateChanged(ReconnectionState OldReconnectionState, ReconnectionState NewReconnectionState)
	{
		this.OldReconnectionState = OldReconnectionState;
		this.NewReconnectionState = NewReconnectionState;
	}

	// Token: 0x1700028C RID: 652
	// (get) Token: 0x06000E74 RID: 3700 RVA: 0x0001F44E File Offset: 0x0001D64E
	// (set) Token: 0x06000E75 RID: 3701 RVA: 0x0001F456 File Offset: 0x0001D656
	public ReconnectionState OldReconnectionState { get; set; }

	// Token: 0x1700028D RID: 653
	// (get) Token: 0x06000E76 RID: 3702 RVA: 0x0001F45F File Offset: 0x0001D65F
	// (set) Token: 0x06000E77 RID: 3703 RVA: 0x0001F467 File Offset: 0x0001D667
	public ReconnectionState NewReconnectionState { get; set; }

	// Token: 0x06000E78 RID: 3704 RVA: 0x0001F470 File Offset: 0x0001D670
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ReconnectionStateChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000E79 RID: 3705 RVA: 0x0001F4BC File Offset: 0x0001D6BC
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldReconnectionState = ");
		builder.Append(this.OldReconnectionState.ToString());
		builder.Append(", NewReconnectionState = ");
		builder.Append(this.NewReconnectionState.ToString());
		return true;
	}

	// Token: 0x06000E7A RID: 3706 RVA: 0x0001F518 File Offset: 0x0001D718
	[CompilerGenerated]
	public static bool operator !=(ReconnectionStateChanged left, ReconnectionStateChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06000E7B RID: 3707 RVA: 0x0001F524 File Offset: 0x0001D724
	[CompilerGenerated]
	public static bool operator ==(ReconnectionStateChanged left, ReconnectionStateChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000E7C RID: 3708 RVA: 0x0001F52E File Offset: 0x0001D72E
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<ReconnectionState>.Default.GetHashCode(this.<OldReconnectionState>k__BackingField) * -1521134295 + EqualityComparer<ReconnectionState>.Default.GetHashCode(this.<NewReconnectionState>k__BackingField);
	}

	// Token: 0x06000E7D RID: 3709 RVA: 0x0001F557 File Offset: 0x0001D757
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ReconnectionStateChanged && this.Equals((ReconnectionStateChanged)obj);
	}

	// Token: 0x06000E7E RID: 3710 RVA: 0x0001F56F File Offset: 0x0001D76F
	[CompilerGenerated]
	public bool Equals(ReconnectionStateChanged other)
	{
		return EqualityComparer<ReconnectionState>.Default.Equals(this.<OldReconnectionState>k__BackingField, other.<OldReconnectionState>k__BackingField) && EqualityComparer<ReconnectionState>.Default.Equals(this.<NewReconnectionState>k__BackingField, other.<NewReconnectionState>k__BackingField);
	}

	// Token: 0x06000E7F RID: 3711 RVA: 0x0001F5A1 File Offset: 0x0001D7A1
	[CompilerGenerated]
	public void Deconstruct(out ReconnectionState OldReconnectionState, out ReconnectionState NewReconnectionState)
	{
		OldReconnectionState = this.OldReconnectionState;
		NewReconnectionState = this.NewReconnectionState;
	}
}
