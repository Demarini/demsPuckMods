using System;
using UnityEngine;

// Token: 0x020002A9 RID: 681
[Serializable]
public class DialNotches
{
	// Token: 0x06001605 RID: 5637 RVA: 0x0003593C File Offset: 0x00033B3C
	public DialNotches(string name, float[] values, bool hasOff, bool hasRandom)
	{
		this.name = name;
		this.values = values;
		this.hasOff = hasOff;
		this.hasRandom = hasRandom;
	}

	// Token: 0x17000381 RID: 897
	// (get) Token: 0x06001606 RID: 5638 RVA: 0x00035961 File Offset: 0x00033B61
	public int Count
	{
		get
		{
			return this.values.Length + ((this.hasRandom > false) ? 1 : 0);
		}
	}

	// Token: 0x17000382 RID: 898
	// (get) Token: 0x06001607 RID: 5639 RVA: 0x00035975 File Offset: 0x00033B75
	public float MaxValue
	{
		get
		{
			return Mathf.Max(this.values);
		}
	}

	// Token: 0x17000383 RID: 899
	// (get) Token: 0x06001608 RID: 5640 RVA: 0x00035982 File Offset: 0x00033B82
	public int FirstValueNotch
	{
		get
		{
			return (this.hasOff > false) ? 1 : 0;
		}
	}

	// Token: 0x06001609 RID: 5641 RVA: 0x0003598D File Offset: 0x00033B8D
	public bool IsOff(int notch)
	{
		return this.hasOff && notch == 0;
	}

	// Token: 0x0600160A RID: 5642 RVA: 0x0003599D File Offset: 0x00033B9D
	public bool IsRandom(int notch)
	{
		return this.hasRandom && notch == this.values.Length;
	}

	// Token: 0x0600160B RID: 5643 RVA: 0x000359B4 File Offset: 0x00033BB4
	public int Next(int notch)
	{
		return (notch + 1) % this.Count;
	}

	// Token: 0x0600160C RID: 5644 RVA: 0x000359C0 File Offset: 0x00033BC0
	public int Roll(int notch)
	{
		if (!this.IsRandom(notch))
		{
			return notch;
		}
		return Random.Range(this.FirstValueNotch, this.values.Length);
	}

	// Token: 0x0600160D RID: 5645 RVA: 0x000359E0 File Offset: 0x00033BE0
	public float GetValue(int rolledNotch)
	{
		return this.values[rolledNotch];
	}

	// Token: 0x0600160E RID: 5646 RVA: 0x000359EC File Offset: 0x00033BEC
	public string GetLabel(int notch)
	{
		if (this.IsOff(notch))
		{
			return this.name + " OFF";
		}
		if (this.IsRandom(notch))
		{
			return this.name + " RANDOM";
		}
		return string.Format("{0} {1}/{2}", this.name, notch - this.FirstValueNotch + 1, this.values.Length - this.FirstValueNotch);
	}

	// Token: 0x04000828 RID: 2088
	[SerializeField]
	private string name;

	// Token: 0x04000829 RID: 2089
	[SerializeField]
	private float[] values;

	// Token: 0x0400082A RID: 2090
	[SerializeField]
	private bool hasOff;

	// Token: 0x0400082B RID: 2091
	[SerializeField]
	private bool hasRandom;
}
