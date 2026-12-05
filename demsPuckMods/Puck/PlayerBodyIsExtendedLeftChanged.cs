using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200034E RID: 846
public readonly struct PlayerBodyIsExtendedLeftChanged : IEveryoneEvent, IEquatable<PlayerBodyIsExtendedLeftChanged>
{
	// Token: 0x06001CE5 RID: 7397 RVA: 0x0004A17B File Offset: 0x0004837B
	public PlayerBodyIsExtendedLeftChanged(PlayerBody PlayerBody, bool OldIsExtendedLeft, bool NewIsExtendedLeft)
	{
		this.PlayerBody = PlayerBody;
		this.OldIsExtendedLeft = OldIsExtendedLeft;
		this.NewIsExtendedLeft = NewIsExtendedLeft;
	}

	// Token: 0x170004A7 RID: 1191
	// (get) Token: 0x06001CE6 RID: 7398 RVA: 0x0004A192 File Offset: 0x00048392
	// (set) Token: 0x06001CE7 RID: 7399 RVA: 0x0004A19A File Offset: 0x0004839A
	public PlayerBody PlayerBody { get; set; }

	// Token: 0x170004A8 RID: 1192
	// (get) Token: 0x06001CE8 RID: 7400 RVA: 0x0004A1A3 File Offset: 0x000483A3
	// (set) Token: 0x06001CE9 RID: 7401 RVA: 0x0004A1AB File Offset: 0x000483AB
	public bool OldIsExtendedLeft { get; set; }

	// Token: 0x170004A9 RID: 1193
	// (get) Token: 0x06001CEA RID: 7402 RVA: 0x0004A1B4 File Offset: 0x000483B4
	// (set) Token: 0x06001CEB RID: 7403 RVA: 0x0004A1BC File Offset: 0x000483BC
	public bool NewIsExtendedLeft { get; set; }

	// Token: 0x06001CEC RID: 7404 RVA: 0x0004A1C8 File Offset: 0x000483C8
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerBodyIsExtendedLeftChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001CED RID: 7405 RVA: 0x0004A214 File Offset: 0x00048414
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("PlayerBody = ");
		builder.Append(this.PlayerBody);
		builder.Append(", OldIsExtendedLeft = ");
		builder.Append(this.OldIsExtendedLeft.ToString());
		builder.Append(", NewIsExtendedLeft = ");
		builder.Append(this.NewIsExtendedLeft.ToString());
		return true;
	}

	// Token: 0x06001CEE RID: 7406 RVA: 0x0004A289 File Offset: 0x00048489
	[CompilerGenerated]
	public static bool operator !=(PlayerBodyIsExtendedLeftChanged left, PlayerBodyIsExtendedLeftChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06001CEF RID: 7407 RVA: 0x0004A295 File Offset: 0x00048495
	[CompilerGenerated]
	public static bool operator ==(PlayerBodyIsExtendedLeftChanged left, PlayerBodyIsExtendedLeftChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001CF0 RID: 7408 RVA: 0x0004A29F File Offset: 0x0004849F
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<PlayerBody>.Default.GetHashCode(this.<PlayerBody>k__BackingField) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<OldIsExtendedLeft>k__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<NewIsExtendedLeft>k__BackingField);
	}

	// Token: 0x06001CF1 RID: 7409 RVA: 0x0004A2DF File Offset: 0x000484DF
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerBodyIsExtendedLeftChanged && this.Equals((PlayerBodyIsExtendedLeftChanged)obj);
	}

	// Token: 0x06001CF2 RID: 7410 RVA: 0x0004A2F8 File Offset: 0x000484F8
	[CompilerGenerated]
	public bool Equals(PlayerBodyIsExtendedLeftChanged other)
	{
		return EqualityComparer<PlayerBody>.Default.Equals(this.<PlayerBody>k__BackingField, other.<PlayerBody>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<OldIsExtendedLeft>k__BackingField, other.<OldIsExtendedLeft>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<NewIsExtendedLeft>k__BackingField, other.<NewIsExtendedLeft>k__BackingField);
	}

	// Token: 0x06001CF3 RID: 7411 RVA: 0x0004A34D File Offset: 0x0004854D
	[CompilerGenerated]
	public void Deconstruct(out PlayerBody PlayerBody, out bool OldIsExtendedLeft, out bool NewIsExtendedLeft)
	{
		PlayerBody = this.PlayerBody;
		OldIsExtendedLeft = this.OldIsExtendedLeft;
		NewIsExtendedLeft = this.NewIsExtendedLeft;
	}
}
