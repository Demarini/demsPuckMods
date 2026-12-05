using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020001C5 RID: 453
public readonly struct ChatCommandReceived : IServerEvent, IEquatable<ChatCommandReceived>
{
	// Token: 0x06000D4C RID: 3404 RVA: 0x0001CD91 File Offset: 0x0001AF91
	public ChatCommandReceived(ulong ClientId, string Command, string[] Args)
	{
		this.ClientId = ClientId;
		this.Command = Command;
		this.Args = Args;
	}

	// Token: 0x17000253 RID: 595
	// (get) Token: 0x06000D4D RID: 3405 RVA: 0x0001CDA8 File Offset: 0x0001AFA8
	// (set) Token: 0x06000D4E RID: 3406 RVA: 0x0001CDB0 File Offset: 0x0001AFB0
	public ulong ClientId { get; set; }

	// Token: 0x17000254 RID: 596
	// (get) Token: 0x06000D4F RID: 3407 RVA: 0x0001CDB9 File Offset: 0x0001AFB9
	// (set) Token: 0x06000D50 RID: 3408 RVA: 0x0001CDC1 File Offset: 0x0001AFC1
	public string Command { get; set; }

	// Token: 0x17000255 RID: 597
	// (get) Token: 0x06000D51 RID: 3409 RVA: 0x0001CDCA File Offset: 0x0001AFCA
	// (set) Token: 0x06000D52 RID: 3410 RVA: 0x0001CDD2 File Offset: 0x0001AFD2
	public string[] Args { get; set; }

	// Token: 0x06000D53 RID: 3411 RVA: 0x0001CDDC File Offset: 0x0001AFDC
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ChatCommandReceived");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000D54 RID: 3412 RVA: 0x0001CE28 File Offset: 0x0001B028
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("ClientId = ");
		builder.Append(this.ClientId.ToString());
		builder.Append(", Command = ");
		builder.Append(this.Command);
		builder.Append(", Args = ");
		builder.Append(this.Args);
		return true;
	}

	// Token: 0x06000D55 RID: 3413 RVA: 0x0001CE8F File Offset: 0x0001B08F
	[CompilerGenerated]
	public static bool operator !=(ChatCommandReceived left, ChatCommandReceived right)
	{
		return !(left == right);
	}

	// Token: 0x06000D56 RID: 3414 RVA: 0x0001CE9B File Offset: 0x0001B09B
	[CompilerGenerated]
	public static bool operator ==(ChatCommandReceived left, ChatCommandReceived right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000D57 RID: 3415 RVA: 0x0001CEA5 File Offset: 0x0001B0A5
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<ulong>.Default.GetHashCode(this.<ClientId>k__BackingField) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.<Command>k__BackingField)) * -1521134295 + EqualityComparer<string[]>.Default.GetHashCode(this.<Args>k__BackingField);
	}

	// Token: 0x06000D58 RID: 3416 RVA: 0x0001CEE5 File Offset: 0x0001B0E5
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ChatCommandReceived && this.Equals((ChatCommandReceived)obj);
	}

	// Token: 0x06000D59 RID: 3417 RVA: 0x0001CF00 File Offset: 0x0001B100
	[CompilerGenerated]
	public bool Equals(ChatCommandReceived other)
	{
		return EqualityComparer<ulong>.Default.Equals(this.<ClientId>k__BackingField, other.<ClientId>k__BackingField) && EqualityComparer<string>.Default.Equals(this.<Command>k__BackingField, other.<Command>k__BackingField) && EqualityComparer<string[]>.Default.Equals(this.<Args>k__BackingField, other.<Args>k__BackingField);
	}

	// Token: 0x06000D5A RID: 3418 RVA: 0x0001CF55 File Offset: 0x0001B155
	[CompilerGenerated]
	public void Deconstruct(out ulong ClientId, out string Command, out string[] Args)
	{
		ClientId = this.ClientId;
		Command = this.Command;
		Args = this.Args;
	}
}
