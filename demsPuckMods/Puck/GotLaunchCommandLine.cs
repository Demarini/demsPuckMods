using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020004C4 RID: 1220
public readonly struct GotLaunchCommandLine : IEquatable<GotLaunchCommandLine>
{
	// Token: 0x06002C84 RID: 11396 RVA: 0x00074315 File Offset: 0x00072515
	public GotLaunchCommandLine(string[] Args)
	{
		this.Args = Args;
	}

	// Token: 0x170006CD RID: 1741
	// (get) Token: 0x06002C85 RID: 11397 RVA: 0x0007431E File Offset: 0x0007251E
	// (set) Token: 0x06002C86 RID: 11398 RVA: 0x00074315 File Offset: 0x00072515
	public string[] Args { get; set; }

	// Token: 0x06002C87 RID: 11399 RVA: 0x00074328 File Offset: 0x00072528
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("GotLaunchCommandLine");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002C88 RID: 11400 RVA: 0x00074374 File Offset: 0x00072574
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Args = ");
		builder.Append(this.Args);
		return true;
	}

	// Token: 0x06002C89 RID: 11401 RVA: 0x00074390 File Offset: 0x00072590
	[CompilerGenerated]
	public static bool operator !=(GotLaunchCommandLine left, GotLaunchCommandLine right)
	{
		return !(left == right);
	}

	// Token: 0x06002C8A RID: 11402 RVA: 0x0007439C File Offset: 0x0007259C
	[CompilerGenerated]
	public static bool operator ==(GotLaunchCommandLine left, GotLaunchCommandLine right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002C8B RID: 11403 RVA: 0x000743A6 File Offset: 0x000725A6
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<string[]>.Default.GetHashCode(this.<Args>k__BackingField);
	}

	// Token: 0x06002C8C RID: 11404 RVA: 0x000743B8 File Offset: 0x000725B8
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is GotLaunchCommandLine && this.Equals((GotLaunchCommandLine)obj);
	}

	// Token: 0x06002C8D RID: 11405 RVA: 0x000743D0 File Offset: 0x000725D0
	[CompilerGenerated]
	public bool Equals(GotLaunchCommandLine other)
	{
		return EqualityComparer<string[]>.Default.Equals(this.<Args>k__BackingField, other.<Args>k__BackingField);
	}

	// Token: 0x06002C8E RID: 11406 RVA: 0x000743E8 File Offset: 0x000725E8
	[CompilerGenerated]
	public void Deconstruct(out string[] Args)
	{
		Args = this.Args;
	}
}
