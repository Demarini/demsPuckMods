using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020000A8 RID: 168
public readonly struct PendingMmrResultChanged : IEquatable<PendingMmrResultChanged>
{
	// Token: 0x0600056E RID: 1390 RVA: 0x0000D942 File Offset: 0x0000BB42
	public PendingMmrResultChanged(MmrResult? OldPendingMmrResult, MmrResult? NewPendingMmrResult)
	{
		this.OldPendingMmrResult = OldPendingMmrResult;
		this.NewPendingMmrResult = NewPendingMmrResult;
	}

	// Token: 0x1700012C RID: 300
	// (get) Token: 0x0600056F RID: 1391 RVA: 0x0000D952 File Offset: 0x0000BB52
	// (set) Token: 0x06000570 RID: 1392 RVA: 0x0000D95A File Offset: 0x0000BB5A
	public MmrResult? OldPendingMmrResult { get; set; }

	// Token: 0x1700012D RID: 301
	// (get) Token: 0x06000571 RID: 1393 RVA: 0x0000D963 File Offset: 0x0000BB63
	// (set) Token: 0x06000572 RID: 1394 RVA: 0x0000D96B File Offset: 0x0000BB6B
	public MmrResult? NewPendingMmrResult { get; set; }

	// Token: 0x06000573 RID: 1395 RVA: 0x0000D974 File Offset: 0x0000BB74
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PendingMmrResultChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000574 RID: 1396 RVA: 0x0000D9C0 File Offset: 0x0000BBC0
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldPendingMmrResult = ");
		builder.Append(this.OldPendingMmrResult.ToString());
		builder.Append(", NewPendingMmrResult = ");
		builder.Append(this.NewPendingMmrResult.ToString());
		return true;
	}

	// Token: 0x06000575 RID: 1397 RVA: 0x0000DA1C File Offset: 0x0000BC1C
	[CompilerGenerated]
	public static bool operator !=(PendingMmrResultChanged left, PendingMmrResultChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06000576 RID: 1398 RVA: 0x0000DA28 File Offset: 0x0000BC28
	[CompilerGenerated]
	public static bool operator ==(PendingMmrResultChanged left, PendingMmrResultChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000577 RID: 1399 RVA: 0x0000DA32 File Offset: 0x0000BC32
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<MmrResult?>.Default.GetHashCode(this.<OldPendingMmrResult>k__BackingField) * -1521134295 + EqualityComparer<MmrResult?>.Default.GetHashCode(this.<NewPendingMmrResult>k__BackingField);
	}

	// Token: 0x06000578 RID: 1400 RVA: 0x0000DA5B File Offset: 0x0000BC5B
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PendingMmrResultChanged && this.Equals((PendingMmrResultChanged)obj);
	}

	// Token: 0x06000579 RID: 1401 RVA: 0x0000DA73 File Offset: 0x0000BC73
	[CompilerGenerated]
	public bool Equals(PendingMmrResultChanged other)
	{
		return EqualityComparer<MmrResult?>.Default.Equals(this.<OldPendingMmrResult>k__BackingField, other.<OldPendingMmrResult>k__BackingField) && EqualityComparer<MmrResult?>.Default.Equals(this.<NewPendingMmrResult>k__BackingField, other.<NewPendingMmrResult>k__BackingField);
	}

	// Token: 0x0600057A RID: 1402 RVA: 0x0000DAA5 File Offset: 0x0000BCA5
	[CompilerGenerated]
	public void Deconstruct(out MmrResult? OldPendingMmrResult, out MmrResult? NewPendingMmrResult)
	{
		OldPendingMmrResult = this.OldPendingMmrResult;
		NewPendingMmrResult = this.NewPendingMmrResult;
	}
}
