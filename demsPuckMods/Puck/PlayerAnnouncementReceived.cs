using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020000E8 RID: 232
public readonly struct PlayerAnnouncementReceived : IEquatable<PlayerAnnouncementReceived>
{
	// Token: 0x060007E0 RID: 2016 RVA: 0x00012642 File Offset: 0x00010842
	public PlayerAnnouncementReceived(PlayerAnnouncementMessage Message)
	{
		this.Message = Message;
	}

	// Token: 0x1700017D RID: 381
	// (get) Token: 0x060007E1 RID: 2017 RVA: 0x0001264B File Offset: 0x0001084B
	// (set) Token: 0x060007E2 RID: 2018 RVA: 0x00012642 File Offset: 0x00010842
	public PlayerAnnouncementMessage Message { get; set; }

	// Token: 0x060007E3 RID: 2019 RVA: 0x00012654 File Offset: 0x00010854
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerAnnouncementReceived");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060007E4 RID: 2020 RVA: 0x000126A0 File Offset: 0x000108A0
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Message = ");
		builder.Append(this.Message);
		return true;
	}

	// Token: 0x060007E5 RID: 2021 RVA: 0x000126BC File Offset: 0x000108BC
	[CompilerGenerated]
	public static bool operator !=(PlayerAnnouncementReceived left, PlayerAnnouncementReceived right)
	{
		return !(left == right);
	}

	// Token: 0x060007E6 RID: 2022 RVA: 0x000126C8 File Offset: 0x000108C8
	[CompilerGenerated]
	public static bool operator ==(PlayerAnnouncementReceived left, PlayerAnnouncementReceived right)
	{
		return left.Equals(right);
	}

	// Token: 0x060007E7 RID: 2023 RVA: 0x000126D2 File Offset: 0x000108D2
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<PlayerAnnouncementMessage>.Default.GetHashCode(this.<Message>k__BackingField);
	}

	// Token: 0x060007E8 RID: 2024 RVA: 0x000126E4 File Offset: 0x000108E4
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerAnnouncementReceived && this.Equals((PlayerAnnouncementReceived)obj);
	}

	// Token: 0x060007E9 RID: 2025 RVA: 0x000126FC File Offset: 0x000108FC
	[CompilerGenerated]
	public bool Equals(PlayerAnnouncementReceived other)
	{
		return EqualityComparer<PlayerAnnouncementMessage>.Default.Equals(this.<Message>k__BackingField, other.<Message>k__BackingField);
	}

	// Token: 0x060007EA RID: 2026 RVA: 0x00012714 File Offset: 0x00010914
	[CompilerGenerated]
	public void Deconstruct(out PlayerAnnouncementMessage Message)
	{
		Message = this.Message;
	}
}
