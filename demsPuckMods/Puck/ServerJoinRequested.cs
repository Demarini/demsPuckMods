using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020001DE RID: 478
public readonly struct ServerJoinRequested : IEquatable<ServerJoinRequested>
{
	// Token: 0x06000E43 RID: 3651 RVA: 0x0001EF96 File Offset: 0x0001D196
	public ServerJoinRequested(string IpAddress, ushort Port, string Password = null)
	{
		this.IpAddress = IpAddress;
		this.Port = Port;
		this.Password = Password;
	}

	// Token: 0x17000286 RID: 646
	// (get) Token: 0x06000E44 RID: 3652 RVA: 0x0001EFAD File Offset: 0x0001D1AD
	// (set) Token: 0x06000E45 RID: 3653 RVA: 0x0001EFB5 File Offset: 0x0001D1B5
	public string IpAddress { get; set; }

	// Token: 0x17000287 RID: 647
	// (get) Token: 0x06000E46 RID: 3654 RVA: 0x0001EFBE File Offset: 0x0001D1BE
	// (set) Token: 0x06000E47 RID: 3655 RVA: 0x0001EFC6 File Offset: 0x0001D1C6
	public ushort Port { get; set; }

	// Token: 0x17000288 RID: 648
	// (get) Token: 0x06000E48 RID: 3656 RVA: 0x0001EFCF File Offset: 0x0001D1CF
	// (set) Token: 0x06000E49 RID: 3657 RVA: 0x0001EFD7 File Offset: 0x0001D1D7
	public string Password { get; set; }

	// Token: 0x06000E4A RID: 3658 RVA: 0x0001EFE0 File Offset: 0x0001D1E0
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ServerJoinRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000E4B RID: 3659 RVA: 0x0001F02C File Offset: 0x0001D22C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("IpAddress = ");
		builder.Append(this.IpAddress);
		builder.Append(", Port = ");
		builder.Append(this.Port.ToString());
		builder.Append(", Password = ");
		builder.Append(this.Password);
		return true;
	}

	// Token: 0x06000E4C RID: 3660 RVA: 0x0001F093 File Offset: 0x0001D293
	[CompilerGenerated]
	public static bool operator !=(ServerJoinRequested left, ServerJoinRequested right)
	{
		return !(left == right);
	}

	// Token: 0x06000E4D RID: 3661 RVA: 0x0001F09F File Offset: 0x0001D29F
	[CompilerGenerated]
	public static bool operator ==(ServerJoinRequested left, ServerJoinRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000E4E RID: 3662 RVA: 0x0001F0A9 File Offset: 0x0001D2A9
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<string>.Default.GetHashCode(this.<IpAddress>k__BackingField) * -1521134295 + EqualityComparer<ushort>.Default.GetHashCode(this.<Port>k__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.<Password>k__BackingField);
	}

	// Token: 0x06000E4F RID: 3663 RVA: 0x0001F0E9 File Offset: 0x0001D2E9
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ServerJoinRequested && this.Equals((ServerJoinRequested)obj);
	}

	// Token: 0x06000E50 RID: 3664 RVA: 0x0001F104 File Offset: 0x0001D304
	[CompilerGenerated]
	public bool Equals(ServerJoinRequested other)
	{
		return EqualityComparer<string>.Default.Equals(this.<IpAddress>k__BackingField, other.<IpAddress>k__BackingField) && EqualityComparer<ushort>.Default.Equals(this.<Port>k__BackingField, other.<Port>k__BackingField) && EqualityComparer<string>.Default.Equals(this.<Password>k__BackingField, other.<Password>k__BackingField);
	}

	// Token: 0x06000E51 RID: 3665 RVA: 0x0001F159 File Offset: 0x0001D359
	[CompilerGenerated]
	public void Deconstruct(out string IpAddress, out ushort Port, out string Password)
	{
		IpAddress = this.IpAddress;
		Port = this.Port;
		Password = this.Password;
	}
}
