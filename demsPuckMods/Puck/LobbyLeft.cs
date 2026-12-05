using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020004DD RID: 1245
public readonly struct LobbyLeft : IEquatable<LobbyLeft>
{
	// Token: 0x06002D45 RID: 11589 RVA: 0x000756EB File Offset: 0x000738EB
	public LobbyLeft(string LobbyId)
	{
		this.LobbyId = LobbyId;
	}

	// Token: 0x170006EA RID: 1770
	// (get) Token: 0x06002D46 RID: 11590 RVA: 0x000756F4 File Offset: 0x000738F4
	// (set) Token: 0x06002D47 RID: 11591 RVA: 0x000756EB File Offset: 0x000738EB
	public string LobbyId { get; set; }

	// Token: 0x06002D48 RID: 11592 RVA: 0x000756FC File Offset: 0x000738FC
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("LobbyLeft");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002D49 RID: 11593 RVA: 0x00075748 File Offset: 0x00073948
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("LobbyId = ");
		builder.Append(this.LobbyId);
		return true;
	}

	// Token: 0x06002D4A RID: 11594 RVA: 0x00075764 File Offset: 0x00073964
	[CompilerGenerated]
	public static bool operator !=(LobbyLeft left, LobbyLeft right)
	{
		return !(left == right);
	}

	// Token: 0x06002D4B RID: 11595 RVA: 0x00075770 File Offset: 0x00073970
	[CompilerGenerated]
	public static bool operator ==(LobbyLeft left, LobbyLeft right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002D4C RID: 11596 RVA: 0x0007577A File Offset: 0x0007397A
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<string>.Default.GetHashCode(this.<LobbyId>k__BackingField);
	}

	// Token: 0x06002D4D RID: 11597 RVA: 0x0007578C File Offset: 0x0007398C
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is LobbyLeft && this.Equals((LobbyLeft)obj);
	}

	// Token: 0x06002D4E RID: 11598 RVA: 0x000757A4 File Offset: 0x000739A4
	[CompilerGenerated]
	public bool Equals(LobbyLeft other)
	{
		return EqualityComparer<string>.Default.Equals(this.<LobbyId>k__BackingField, other.<LobbyId>k__BackingField);
	}

	// Token: 0x06002D4F RID: 11599 RVA: 0x000757BC File Offset: 0x000739BC
	[CompilerGenerated]
	public void Deconstruct(out string LobbyId)
	{
		LobbyId = this.LobbyId;
	}
}
