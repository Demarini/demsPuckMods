using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020001DA RID: 474
public readonly struct ClientStopped : IClientEvent, IEquatable<ClientStopped>
{
	// Token: 0x06000E15 RID: 3605 RVA: 0x0001EB6E File Offset: 0x0001CD6E
	public ClientStopped(bool WasHost)
	{
		this.WasHost = WasHost;
	}

	// Token: 0x17000281 RID: 641
	// (get) Token: 0x06000E16 RID: 3606 RVA: 0x0001EB77 File Offset: 0x0001CD77
	// (set) Token: 0x06000E17 RID: 3607 RVA: 0x0001EB6E File Offset: 0x0001CD6E
	public bool WasHost { get; set; }

	// Token: 0x06000E18 RID: 3608 RVA: 0x0001EB80 File Offset: 0x0001CD80
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ClientStopped");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000E19 RID: 3609 RVA: 0x0001EBCC File Offset: 0x0001CDCC
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("WasHost = ");
		builder.Append(this.WasHost.ToString());
		return true;
	}

	// Token: 0x06000E1A RID: 3610 RVA: 0x0001EC01 File Offset: 0x0001CE01
	[CompilerGenerated]
	public static bool operator !=(ClientStopped left, ClientStopped right)
	{
		return !(left == right);
	}

	// Token: 0x06000E1B RID: 3611 RVA: 0x0001EC0D File Offset: 0x0001CE0D
	[CompilerGenerated]
	public static bool operator ==(ClientStopped left, ClientStopped right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000E1C RID: 3612 RVA: 0x0001EC17 File Offset: 0x0001CE17
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<bool>.Default.GetHashCode(this.<WasHost>k__BackingField);
	}

	// Token: 0x06000E1D RID: 3613 RVA: 0x0001EC29 File Offset: 0x0001CE29
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ClientStopped && this.Equals((ClientStopped)obj);
	}

	// Token: 0x06000E1E RID: 3614 RVA: 0x0001EC41 File Offset: 0x0001CE41
	[CompilerGenerated]
	public bool Equals(ClientStopped other)
	{
		return EqualityComparer<bool>.Default.Equals(this.<WasHost>k__BackingField, other.<WasHost>k__BackingField);
	}

	// Token: 0x06000E1F RID: 3615 RVA: 0x0001EC59 File Offset: 0x0001CE59
	[CompilerGenerated]
	public void Deconstruct(out bool WasHost)
	{
		WasHost = this.WasHost;
	}
}
