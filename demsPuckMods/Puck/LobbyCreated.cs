using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020004C5 RID: 1221
public readonly struct LobbyCreated : IEquatable<LobbyCreated>
{
	// Token: 0x06002C8F RID: 11407 RVA: 0x000743F2 File Offset: 0x000725F2
	public LobbyCreated(string LobbyId)
	{
		this.LobbyId = LobbyId;
	}

	// Token: 0x170006CE RID: 1742
	// (get) Token: 0x06002C90 RID: 11408 RVA: 0x000743FB File Offset: 0x000725FB
	// (set) Token: 0x06002C91 RID: 11409 RVA: 0x000743F2 File Offset: 0x000725F2
	public string LobbyId { get; set; }

	// Token: 0x06002C92 RID: 11410 RVA: 0x00074404 File Offset: 0x00072604
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("LobbyCreated");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002C93 RID: 11411 RVA: 0x00074450 File Offset: 0x00072650
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("LobbyId = ");
		builder.Append(this.LobbyId);
		return true;
	}

	// Token: 0x06002C94 RID: 11412 RVA: 0x0007446C File Offset: 0x0007266C
	[CompilerGenerated]
	public static bool operator !=(LobbyCreated left, LobbyCreated right)
	{
		return !(left == right);
	}

	// Token: 0x06002C95 RID: 11413 RVA: 0x00074478 File Offset: 0x00072678
	[CompilerGenerated]
	public static bool operator ==(LobbyCreated left, LobbyCreated right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002C96 RID: 11414 RVA: 0x00074482 File Offset: 0x00072682
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<string>.Default.GetHashCode(this.<LobbyId>k__BackingField);
	}

	// Token: 0x06002C97 RID: 11415 RVA: 0x00074494 File Offset: 0x00072694
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is LobbyCreated && this.Equals((LobbyCreated)obj);
	}

	// Token: 0x06002C98 RID: 11416 RVA: 0x000744AC File Offset: 0x000726AC
	[CompilerGenerated]
	public bool Equals(LobbyCreated other)
	{
		return EqualityComparer<string>.Default.Equals(this.<LobbyId>k__BackingField, other.<LobbyId>k__BackingField);
	}

	// Token: 0x06002C99 RID: 11417 RVA: 0x000744C4 File Offset: 0x000726C4
	[CompilerGenerated]
	public void Deconstruct(out string LobbyId)
	{
		LobbyId = this.LobbyId;
	}
}
