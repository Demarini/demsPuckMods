using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000240 RID: 576
public readonly struct GameModeClientConfigChanged : IEveryoneEvent, IEquatable<GameModeClientConfigChanged>
{
	// Token: 0x06001200 RID: 4608 RVA: 0x0002A91F File Offset: 0x00028B1F
	public GameModeClientConfigChanged(GameModeClientConfig OldClientConfig, GameModeClientConfig NewClientConfig)
	{
		this.OldClientConfig = OldClientConfig;
		this.NewClientConfig = NewClientConfig;
	}

	// Token: 0x170002FD RID: 765
	// (get) Token: 0x06001201 RID: 4609 RVA: 0x0002A92F File Offset: 0x00028B2F
	// (set) Token: 0x06001202 RID: 4610 RVA: 0x0002A937 File Offset: 0x00028B37
	public GameModeClientConfig OldClientConfig { get; set; }

	// Token: 0x170002FE RID: 766
	// (get) Token: 0x06001203 RID: 4611 RVA: 0x0002A940 File Offset: 0x00028B40
	// (set) Token: 0x06001204 RID: 4612 RVA: 0x0002A948 File Offset: 0x00028B48
	public GameModeClientConfig NewClientConfig { get; set; }

	// Token: 0x06001205 RID: 4613 RVA: 0x0002A954 File Offset: 0x00028B54
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("GameModeClientConfigChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001206 RID: 4614 RVA: 0x0002A9A0 File Offset: 0x00028BA0
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldClientConfig = ");
		builder.Append(this.OldClientConfig.ToString());
		builder.Append(", NewClientConfig = ");
		builder.Append(this.NewClientConfig.ToString());
		return true;
	}

	// Token: 0x06001207 RID: 4615 RVA: 0x0002A9FC File Offset: 0x00028BFC
	[CompilerGenerated]
	public static bool operator !=(GameModeClientConfigChanged left, GameModeClientConfigChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06001208 RID: 4616 RVA: 0x0002AA08 File Offset: 0x00028C08
	[CompilerGenerated]
	public static bool operator ==(GameModeClientConfigChanged left, GameModeClientConfigChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001209 RID: 4617 RVA: 0x0002AA12 File Offset: 0x00028C12
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<GameModeClientConfig>.Default.GetHashCode(this.<OldClientConfig>k__BackingField) * -1521134295 + EqualityComparer<GameModeClientConfig>.Default.GetHashCode(this.<NewClientConfig>k__BackingField);
	}

	// Token: 0x0600120A RID: 4618 RVA: 0x0002AA3B File Offset: 0x00028C3B
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is GameModeClientConfigChanged && this.Equals((GameModeClientConfigChanged)obj);
	}

	// Token: 0x0600120B RID: 4619 RVA: 0x0002AA53 File Offset: 0x00028C53
	[CompilerGenerated]
	public bool Equals(GameModeClientConfigChanged other)
	{
		return EqualityComparer<GameModeClientConfig>.Default.Equals(this.<OldClientConfig>k__BackingField, other.<OldClientConfig>k__BackingField) && EqualityComparer<GameModeClientConfig>.Default.Equals(this.<NewClientConfig>k__BackingField, other.<NewClientConfig>k__BackingField);
	}

	// Token: 0x0600120C RID: 4620 RVA: 0x0002AA85 File Offset: 0x00028C85
	[CompilerGenerated]
	public void Deconstruct(out GameModeClientConfig OldClientConfig, out GameModeClientConfig NewClientConfig)
	{
		OldClientConfig = this.OldClientConfig;
		NewClientConfig = this.NewClientConfig;
	}
}
