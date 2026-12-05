using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200048A RID: 1162
public readonly struct SettingsNetworkBufferingChangeRequested : IEquatable<SettingsNetworkBufferingChangeRequested>
{
	// Token: 0x06002912 RID: 10514 RVA: 0x0006D82B File Offset: 0x0006BA2B
	public SettingsNetworkBufferingChangeRequested(NetworkBuffering NetworkBuffering)
	{
		this.NetworkBuffering = NetworkBuffering;
	}

	// Token: 0x17000646 RID: 1606
	// (get) Token: 0x06002913 RID: 10515 RVA: 0x0006D834 File Offset: 0x0006BA34
	// (set) Token: 0x06002914 RID: 10516 RVA: 0x0006D82B File Offset: 0x0006BA2B
	public NetworkBuffering NetworkBuffering { get; set; }

	// Token: 0x06002915 RID: 10517 RVA: 0x0006D83C File Offset: 0x0006BA3C
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SettingsNetworkBufferingChangeRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002916 RID: 10518 RVA: 0x0006D888 File Offset: 0x0006BA88
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("NetworkBuffering = ");
		builder.Append(this.NetworkBuffering.ToString());
		return true;
	}

	// Token: 0x06002917 RID: 10519 RVA: 0x0006D8BD File Offset: 0x0006BABD
	[CompilerGenerated]
	public static bool operator !=(SettingsNetworkBufferingChangeRequested left, SettingsNetworkBufferingChangeRequested right)
	{
		return !(left == right);
	}

	// Token: 0x06002918 RID: 10520 RVA: 0x0006D8C9 File Offset: 0x0006BAC9
	[CompilerGenerated]
	public static bool operator ==(SettingsNetworkBufferingChangeRequested left, SettingsNetworkBufferingChangeRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002919 RID: 10521 RVA: 0x0006D8D3 File Offset: 0x0006BAD3
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<NetworkBuffering>.Default.GetHashCode(this.<NetworkBuffering>k__BackingField);
	}

	// Token: 0x0600291A RID: 10522 RVA: 0x0006D8E5 File Offset: 0x0006BAE5
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is SettingsNetworkBufferingChangeRequested && this.Equals((SettingsNetworkBufferingChangeRequested)obj);
	}

	// Token: 0x0600291B RID: 10523 RVA: 0x0006D8FD File Offset: 0x0006BAFD
	[CompilerGenerated]
	public bool Equals(SettingsNetworkBufferingChangeRequested other)
	{
		return EqualityComparer<NetworkBuffering>.Default.Equals(this.<NetworkBuffering>k__BackingField, other.<NetworkBuffering>k__BackingField);
	}

	// Token: 0x0600291C RID: 10524 RVA: 0x0006D915 File Offset: 0x0006BB15
	[CompilerGenerated]
	public void Deconstruct(out NetworkBuffering NetworkBuffering)
	{
		NetworkBuffering = this.NetworkBuffering;
	}
}
