using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020001BD RID: 445
public sealed class ChatCommand : IEquatable<ChatCommand>
{
	// Token: 0x06000D06 RID: 3334 RVA: 0x0001C34A File Offset: 0x0001A54A
	public ChatCommand(string[] Names, string Arguments, string Description, Action<Player, string[]> Run, PlayerPermission Permission = PlayerPermission.Everyone, int MinimumArguments = 0)
	{
		this.Names = Names;
		this.Arguments = Arguments;
		this.Description = Description;
		this.Run = Run;
		this.Permission = Permission;
		this.MinimumArguments = MinimumArguments;
		base..ctor();
	}

	// Token: 0x17000247 RID: 583
	// (get) Token: 0x06000D07 RID: 3335 RVA: 0x0001C37F File Offset: 0x0001A57F
	[Nullable(1)]
	[CompilerGenerated]
	private Type EqualityContract
	{
		[NullableContext(1)]
		[CompilerGenerated]
		get
		{
			return typeof(ChatCommand);
		}
	}

	// Token: 0x17000248 RID: 584
	// (get) Token: 0x06000D08 RID: 3336 RVA: 0x0001C38B File Offset: 0x0001A58B
	// (set) Token: 0x06000D09 RID: 3337 RVA: 0x0001C393 File Offset: 0x0001A593
	public string[] Names { get; set; }

	// Token: 0x17000249 RID: 585
	// (get) Token: 0x06000D0A RID: 3338 RVA: 0x0001C39C File Offset: 0x0001A59C
	// (set) Token: 0x06000D0B RID: 3339 RVA: 0x0001C3A4 File Offset: 0x0001A5A4
	public string Arguments { get; set; }

	// Token: 0x1700024A RID: 586
	// (get) Token: 0x06000D0C RID: 3340 RVA: 0x0001C3AD File Offset: 0x0001A5AD
	// (set) Token: 0x06000D0D RID: 3341 RVA: 0x0001C3B5 File Offset: 0x0001A5B5
	public string Description { get; set; }

	// Token: 0x1700024B RID: 587
	// (get) Token: 0x06000D0E RID: 3342 RVA: 0x0001C3BE File Offset: 0x0001A5BE
	// (set) Token: 0x06000D0F RID: 3343 RVA: 0x0001C3C6 File Offset: 0x0001A5C6
	public Action<Player, string[]> Run { get; set; }

	// Token: 0x1700024C RID: 588
	// (get) Token: 0x06000D10 RID: 3344 RVA: 0x0001C3CF File Offset: 0x0001A5CF
	// (set) Token: 0x06000D11 RID: 3345 RVA: 0x0001C3D7 File Offset: 0x0001A5D7
	public PlayerPermission Permission { get; set; }

	// Token: 0x1700024D RID: 589
	// (get) Token: 0x06000D12 RID: 3346 RVA: 0x0001C3E0 File Offset: 0x0001A5E0
	// (set) Token: 0x06000D13 RID: 3347 RVA: 0x0001C3E8 File Offset: 0x0001A5E8
	public int MinimumArguments { get; set; }

	// Token: 0x1700024E RID: 590
	// (get) Token: 0x06000D14 RID: 3348 RVA: 0x0001C3F4 File Offset: 0x0001A5F4
	public string Usage
	{
		get
		{
			if (this.Arguments.Length <= 0)
			{
				return string.Join(", ", this.Names);
			}
			return string.Join(", ", this.Names) + " " + this.Arguments;
		}
	}

	// Token: 0x06000D15 RID: 3349 RVA: 0x0001C440 File Offset: 0x0001A640
	public bool IsAllowedFor(Player player)
	{
		return PlayerUtils.HasPermission(player, this.Permission);
	}

	// Token: 0x06000D16 RID: 3350 RVA: 0x0001C450 File Offset: 0x0001A650
	[NullableContext(1)]
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ChatCommand");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000D17 RID: 3351 RVA: 0x0001C49C File Offset: 0x0001A69C
	[NullableContext(1)]
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		builder.Append("Names = ");
		builder.Append(this.Names);
		builder.Append(", Arguments = ");
		builder.Append(this.Arguments);
		builder.Append(", Description = ");
		builder.Append(this.Description);
		builder.Append(", Run = ");
		builder.Append(this.Run);
		builder.Append(", Permission = ");
		builder.Append(this.Permission.ToString());
		builder.Append(", MinimumArguments = ");
		builder.Append(this.MinimumArguments.ToString());
		builder.Append(", Usage = ");
		builder.Append(this.Usage);
		return true;
	}

	// Token: 0x06000D18 RID: 3352 RVA: 0x0001C57A File Offset: 0x0001A77A
	[NullableContext(2)]
	[CompilerGenerated]
	public static bool operator !=(ChatCommand left, ChatCommand right)
	{
		return !(left == right);
	}

	// Token: 0x06000D19 RID: 3353 RVA: 0x0001C586 File Offset: 0x0001A786
	[NullableContext(2)]
	[CompilerGenerated]
	public static bool operator ==(ChatCommand left, ChatCommand right)
	{
		return left == right || (left != null && left.Equals(right));
	}

	// Token: 0x06000D1A RID: 3354 RVA: 0x0001C59C File Offset: 0x0001A79C
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (((((EqualityComparer<Type>.Default.GetHashCode(this.EqualityContract) * -1521134295 + EqualityComparer<string[]>.Default.GetHashCode(this.<Names>k__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.<Arguments>k__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.<Description>k__BackingField)) * -1521134295 + EqualityComparer<Action<Player, string[]>>.Default.GetHashCode(this.<Run>k__BackingField)) * -1521134295 + EqualityComparer<PlayerPermission>.Default.GetHashCode(this.<Permission>k__BackingField)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.<MinimumArguments>k__BackingField);
	}

	// Token: 0x06000D1B RID: 3355 RVA: 0x0001C643 File Offset: 0x0001A843
	[NullableContext(2)]
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return this.Equals(obj as ChatCommand);
	}

	// Token: 0x06000D1C RID: 3356 RVA: 0x0001C654 File Offset: 0x0001A854
	[NullableContext(2)]
	[CompilerGenerated]
	public bool Equals(ChatCommand other)
	{
		return this == other || (other != null && this.EqualityContract == other.EqualityContract && EqualityComparer<string[]>.Default.Equals(this.<Names>k__BackingField, other.<Names>k__BackingField) && EqualityComparer<string>.Default.Equals(this.<Arguments>k__BackingField, other.<Arguments>k__BackingField) && EqualityComparer<string>.Default.Equals(this.<Description>k__BackingField, other.<Description>k__BackingField) && EqualityComparer<Action<Player, string[]>>.Default.Equals(this.<Run>k__BackingField, other.<Run>k__BackingField) && EqualityComparer<PlayerPermission>.Default.Equals(this.<Permission>k__BackingField, other.<Permission>k__BackingField) && EqualityComparer<int>.Default.Equals(this.<MinimumArguments>k__BackingField, other.<MinimumArguments>k__BackingField));
	}

	// Token: 0x06000D1E RID: 3358 RVA: 0x0001C720 File Offset: 0x0001A920
	[CompilerGenerated]
	private ChatCommand([Nullable(1)] ChatCommand original)
	{
		this.Names = original.<Names>k__BackingField;
		this.Arguments = original.<Arguments>k__BackingField;
		this.Description = original.<Description>k__BackingField;
		this.Run = original.<Run>k__BackingField;
		this.Permission = original.<Permission>k__BackingField;
		this.MinimumArguments = original.<MinimumArguments>k__BackingField;
	}

	// Token: 0x06000D1F RID: 3359 RVA: 0x0001C77B File Offset: 0x0001A97B
	[CompilerGenerated]
	public void Deconstruct(out string[] Names, out string Arguments, out string Description, out Action<Player, string[]> Run, out PlayerPermission Permission, out int MinimumArguments)
	{
		Names = this.Names;
		Arguments = this.Arguments;
		Description = this.Description;
		Run = this.Run;
		Permission = this.Permission;
		MinimumArguments = this.MinimumArguments;
	}
}
