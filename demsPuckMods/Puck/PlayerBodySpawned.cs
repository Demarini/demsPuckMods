using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000329 RID: 809
public readonly struct PlayerBodySpawned : IEveryoneEvent, IEquatable<PlayerBodySpawned>
{
	// Token: 0x06001ADA RID: 6874 RVA: 0x000463FA File Offset: 0x000445FA
	public PlayerBodySpawned(PlayerBody PlayerBody)
	{
		this.PlayerBody = PlayerBody;
	}

	// Token: 0x17000448 RID: 1096
	// (get) Token: 0x06001ADB RID: 6875 RVA: 0x00046403 File Offset: 0x00044603
	// (set) Token: 0x06001ADC RID: 6876 RVA: 0x000463FA File Offset: 0x000445FA
	public PlayerBody PlayerBody { get; set; }

	// Token: 0x06001ADD RID: 6877 RVA: 0x0004640C File Offset: 0x0004460C
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerBodySpawned");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001ADE RID: 6878 RVA: 0x00046458 File Offset: 0x00044658
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("PlayerBody = ");
		builder.Append(this.PlayerBody);
		return true;
	}

	// Token: 0x06001ADF RID: 6879 RVA: 0x00046474 File Offset: 0x00044674
	[CompilerGenerated]
	public static bool operator !=(PlayerBodySpawned left, PlayerBodySpawned right)
	{
		return !(left == right);
	}

	// Token: 0x06001AE0 RID: 6880 RVA: 0x00046480 File Offset: 0x00044680
	[CompilerGenerated]
	public static bool operator ==(PlayerBodySpawned left, PlayerBodySpawned right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001AE1 RID: 6881 RVA: 0x0004648A File Offset: 0x0004468A
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<PlayerBody>.Default.GetHashCode(this.<PlayerBody>k__BackingField);
	}

	// Token: 0x06001AE2 RID: 6882 RVA: 0x0004649C File Offset: 0x0004469C
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PlayerBodySpawned && this.Equals((PlayerBodySpawned)obj);
	}

	// Token: 0x06001AE3 RID: 6883 RVA: 0x000464B4 File Offset: 0x000446B4
	[CompilerGenerated]
	public bool Equals(PlayerBodySpawned other)
	{
		return EqualityComparer<PlayerBody>.Default.Equals(this.<PlayerBody>k__BackingField, other.<PlayerBody>k__BackingField);
	}

	// Token: 0x06001AE4 RID: 6884 RVA: 0x000464CC File Offset: 0x000446CC
	[CompilerGenerated]
	public void Deconstruct(out PlayerBody PlayerBody)
	{
		PlayerBody = this.PlayerBody;
	}
}
