using System;

// Token: 0x0200008E RID: 142
public struct TransactionState
{
	// Token: 0x060004BF RID: 1215 RVA: 0x00019F99 File Offset: 0x00018199
	public bool Equals(TransactionState other)
	{
		return this.Phase == other.Phase;
	}

	// Token: 0x060004C0 RID: 1216 RVA: 0x00019FAC File Offset: 0x000181AC
	public override bool Equals(object obj)
	{
		if (obj is TransactionState)
		{
			TransactionState other = (TransactionState)obj;
			return this.Equals(other);
		}
		return false;
	}

	// Token: 0x060004C1 RID: 1217 RVA: 0x00019FD1 File Offset: 0x000181D1
	public override int GetHashCode()
	{
		return HashCode.Combine<TransactionPhase>(this.Phase);
	}

	// Token: 0x060004C2 RID: 1218 RVA: 0x00019FDE File Offset: 0x000181DE
	public override string ToString()
	{
		return string.Format("Phase: {0}", this.Phase);
	}

	// Token: 0x040002F3 RID: 755
	public TransactionPhase Phase;
}
