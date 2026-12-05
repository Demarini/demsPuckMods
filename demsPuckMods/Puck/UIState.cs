using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000027 RID: 39
public readonly struct UIState : IEquatable<UIState>
{
	// Token: 0x1700003B RID: 59
	// (get) Token: 0x06000150 RID: 336 RVA: 0x000050C9 File Offset: 0x000032C9
	// (set) Token: 0x06000151 RID: 337 RVA: 0x000050D1 File Offset: 0x000032D1
	public bool IsMouseRequired { get; set; }

	// Token: 0x1700003C RID: 60
	// (get) Token: 0x06000152 RID: 338 RVA: 0x000050DA File Offset: 0x000032DA
	// (set) Token: 0x06000153 RID: 339 RVA: 0x000050E2 File Offset: 0x000032E2
	public bool IsGameInputBlocked { get; set; }

	// Token: 0x1700003D RID: 61
	// (get) Token: 0x06000154 RID: 340 RVA: 0x000050EB File Offset: 0x000032EB
	// (set) Token: 0x06000155 RID: 341 RVA: 0x000050F3 File Offset: 0x000032F3
	public bool IsClickClaimed { get; set; }

	// Token: 0x1700003E RID: 62
	// (get) Token: 0x06000156 RID: 342 RVA: 0x000050FC File Offset: 0x000032FC
	public bool IsGameMouseInputBlocked
	{
		get
		{
			return this.IsMouseRequired || this.IsGameInputBlocked;
		}
	}

	// Token: 0x06000157 RID: 343 RVA: 0x00005110 File Offset: 0x00003310
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("UIState");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000158 RID: 344 RVA: 0x0000515C File Offset: 0x0000335C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("IsMouseRequired = ");
		builder.Append(this.IsMouseRequired.ToString());
		builder.Append(", IsGameInputBlocked = ");
		builder.Append(this.IsGameInputBlocked.ToString());
		builder.Append(", IsClickClaimed = ");
		builder.Append(this.IsClickClaimed.ToString());
		builder.Append(", IsGameMouseInputBlocked = ");
		builder.Append(this.IsGameMouseInputBlocked.ToString());
		return true;
	}

	// Token: 0x06000159 RID: 345 RVA: 0x00005206 File Offset: 0x00003406
	[CompilerGenerated]
	public static bool operator !=(UIState left, UIState right)
	{
		return !(left == right);
	}

	// Token: 0x0600015A RID: 346 RVA: 0x00005212 File Offset: 0x00003412
	[CompilerGenerated]
	public static bool operator ==(UIState left, UIState right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600015B RID: 347 RVA: 0x0000521C File Offset: 0x0000341C
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<bool>.Default.GetHashCode(this.<IsMouseRequired>k__BackingField) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<IsGameInputBlocked>k__BackingField)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.<IsClickClaimed>k__BackingField);
	}

	// Token: 0x0600015C RID: 348 RVA: 0x0000525C File Offset: 0x0000345C
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is UIState && this.Equals((UIState)obj);
	}

	// Token: 0x0600015D RID: 349 RVA: 0x00005274 File Offset: 0x00003474
	[CompilerGenerated]
	public bool Equals(UIState other)
	{
		return EqualityComparer<bool>.Default.Equals(this.<IsMouseRequired>k__BackingField, other.<IsMouseRequired>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<IsGameInputBlocked>k__BackingField, other.<IsGameInputBlocked>k__BackingField) && EqualityComparer<bool>.Default.Equals(this.<IsClickClaimed>k__BackingField, other.<IsClickClaimed>k__BackingField);
	}
}
