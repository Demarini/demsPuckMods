using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000525 RID: 1317
public readonly struct PlayerUIScreenReceived : IServerEvent, IEquatable<PlayerUIScreenReceived>
{
	// Token: 0x06002F48 RID: 12104 RVA: 0x0007AFCD File Offset: 0x000791CD
	public PlayerUIScreenReceived(Player Player, UIScreen Screen)
	{
		this.Player = Player;
		this.Screen = Screen;
	}

	// Token: 0x1700072B RID: 1835
	// (get) Token: 0x06002F49 RID: 12105 RVA: 0x0007AFDD File Offset: 0x000791DD
	// (set) Token: 0x06002F4A RID: 12106 RVA: 0x0007AFE5 File Offset: 0x000791E5
	public Player Player { get; set; }

	// Token: 0x1700072C RID: 1836
	// (get) Token: 0x06002F4B RID: 12107 RVA: 0x0007AFEE File Offset: 0x000791EE
	// (set) Token: 0x06002F4C RID: 12108 RVA: 0x0007AFF6 File Offset: 0x000791F6
	public UIScreen Screen { get; set; }

	// Token: 0x06002F4D RID: 12109 RVA: 0x0007B000 File Offset: 0x00079200
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerUIScreenReceived");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002F4E RID: 12110 RVA: 0x0007B04C File Offset: 0x0007924C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Player = ");
		builder.Append(this.Player);
		builder.Append(", Screen = ");
		builder.Append(this.Screen.ToString());
		return true;
	}

	// Token: 0x06002F4F RID: 12111 RVA: 0x0007B09A File Offset: 0x0007929A
	[CompilerGenerated]
	public static bool operator !=(PlayerUIScreenReceived left, PlayerUIScreenReceived right)
	{
		return !(left == right);
	}

	// Token: 0x06002F50 RID: 12112 RVA: 0x0007B0A6 File Offset: 0x000792A6
	[CompilerGenerated]
	public static bool operator ==(PlayerUIScreenReceived left, PlayerUIScreenReceived right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002F51 RID: 12113 RVA: 0x0007B0B0 File Offset: 0x000792B0
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<Player>.Default.GetHashCode(this.<Player>k__BackingField) * -1521134295 + EqualityComparer<UIScreen>.Default.GetHashCode(this.<Screen>k__BackingField);
	}

	// Token: 0x06002F52 RID: 12114 RVA: 0x0007B0D9 File Offset: 0x000792D9
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerUIScreenReceived && this.Equals((PlayerUIScreenReceived)obj);
	}

	// Token: 0x06002F53 RID: 12115 RVA: 0x0007B0F1 File Offset: 0x000792F1
	[CompilerGenerated]
	public bool Equals(PlayerUIScreenReceived other)
	{
		return EqualityComparer<Player>.Default.Equals(this.<Player>k__BackingField, other.<Player>k__BackingField) && EqualityComparer<UIScreen>.Default.Equals(this.<Screen>k__BackingField, other.<Screen>k__BackingField);
	}

	// Token: 0x06002F54 RID: 12116 RVA: 0x0007B123 File Offset: 0x00079323
	[CompilerGenerated]
	public void Deconstruct(out Player Player, out UIScreen Screen)
	{
		Player = this.Player;
		Screen = this.Screen;
	}
}
