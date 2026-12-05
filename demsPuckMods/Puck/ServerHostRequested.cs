using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x0200042F RID: 1071
public readonly struct ServerHostRequested : IEquatable<ServerHostRequested>
{
	// Token: 0x060024FE RID: 9470 RVA: 0x00065A0F File Offset: 0x00063C0F
	public ServerHostRequested(ushort Port, string Password, string GameMode = "public")
	{
		this.Port = Port;
		this.Password = Password;
		this.GameMode = GameMode;
	}

	// Token: 0x170005C0 RID: 1472
	// (get) Token: 0x060024FF RID: 9471 RVA: 0x00065A26 File Offset: 0x00063C26
	// (set) Token: 0x06002500 RID: 9472 RVA: 0x00065A2E File Offset: 0x00063C2E
	public ushort Port { get; set; }

	// Token: 0x170005C1 RID: 1473
	// (get) Token: 0x06002501 RID: 9473 RVA: 0x00065A37 File Offset: 0x00063C37
	// (set) Token: 0x06002502 RID: 9474 RVA: 0x00065A3F File Offset: 0x00063C3F
	public string Password { get; set; }

	// Token: 0x170005C2 RID: 1474
	// (get) Token: 0x06002503 RID: 9475 RVA: 0x00065A48 File Offset: 0x00063C48
	// (set) Token: 0x06002504 RID: 9476 RVA: 0x00065A50 File Offset: 0x00063C50
	public string GameMode { get; set; }

	// Token: 0x06002505 RID: 9477 RVA: 0x00065A5C File Offset: 0x00063C5C
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ServerHostRequested");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06002506 RID: 9478 RVA: 0x00065AA8 File Offset: 0x00063CA8
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Port = ");
		builder.Append(this.Port.ToString());
		builder.Append(", Password = ");
		builder.Append(this.Password);
		builder.Append(", GameMode = ");
		builder.Append(this.GameMode);
		return true;
	}

	// Token: 0x06002507 RID: 9479 RVA: 0x00065B0F File Offset: 0x00063D0F
	[CompilerGenerated]
	public static bool operator !=(ServerHostRequested left, ServerHostRequested right)
	{
		return !(left == right);
	}

	// Token: 0x06002508 RID: 9480 RVA: 0x00065B1B File Offset: 0x00063D1B
	[CompilerGenerated]
	public static bool operator ==(ServerHostRequested left, ServerHostRequested right)
	{
		return left.Equals(right);
	}

	// Token: 0x06002509 RID: 9481 RVA: 0x00065B25 File Offset: 0x00063D25
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<ushort>.Default.GetHashCode(this.<Port>k__BackingField) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.<Password>k__BackingField)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.<GameMode>k__BackingField);
	}

	// Token: 0x0600250A RID: 9482 RVA: 0x00065B65 File Offset: 0x00063D65
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ServerHostRequested && this.Equals((ServerHostRequested)obj);
	}

	// Token: 0x0600250B RID: 9483 RVA: 0x00065B80 File Offset: 0x00063D80
	[CompilerGenerated]
	public bool Equals(ServerHostRequested other)
	{
		return EqualityComparer<ushort>.Default.Equals(this.<Port>k__BackingField, other.<Port>k__BackingField) && EqualityComparer<string>.Default.Equals(this.<Password>k__BackingField, other.<Password>k__BackingField) && EqualityComparer<string>.Default.Equals(this.<GameMode>k__BackingField, other.<GameMode>k__BackingField);
	}

	// Token: 0x0600250C RID: 9484 RVA: 0x00065BD5 File Offset: 0x00063DD5
	[CompilerGenerated]
	public void Deconstruct(out ushort Port, out string Password, out string GameMode)
	{
		Port = this.Port;
		Password = this.Password;
		GameMode = this.GameMode;
	}
}
