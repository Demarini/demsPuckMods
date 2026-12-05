using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000427 RID: 1063
public readonly struct ServerStartFailed : IEquatable<ServerStartFailed>
{
	// Token: 0x060024A9 RID: 9385 RVA: 0x000651B3 File Offset: 0x000633B3
	public ServerStartFailed(ushort Port)
	{
		this.Port = Port;
	}

	// Token: 0x170005B5 RID: 1461
	// (get) Token: 0x060024AA RID: 9386 RVA: 0x000651BC File Offset: 0x000633BC
	// (set) Token: 0x060024AB RID: 9387 RVA: 0x000651B3 File Offset: 0x000633B3
	public ushort Port { get; set; }

	// Token: 0x060024AC RID: 9388 RVA: 0x000651C4 File Offset: 0x000633C4
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ServerStartFailed");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060024AD RID: 9389 RVA: 0x00065210 File Offset: 0x00063410
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Port = ");
		builder.Append(this.Port.ToString());
		return true;
	}

	// Token: 0x060024AE RID: 9390 RVA: 0x00065245 File Offset: 0x00063445
	[CompilerGenerated]
	public static bool operator !=(ServerStartFailed left, ServerStartFailed right)
	{
		return !(left == right);
	}

	// Token: 0x060024AF RID: 9391 RVA: 0x00065251 File Offset: 0x00063451
	[CompilerGenerated]
	public static bool operator ==(ServerStartFailed left, ServerStartFailed right)
	{
		return left.Equals(right);
	}

	// Token: 0x060024B0 RID: 9392 RVA: 0x0006525B File Offset: 0x0006345B
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<ushort>.Default.GetHashCode(this.<Port>k__BackingField);
	}

	// Token: 0x060024B1 RID: 9393 RVA: 0x0006526D File Offset: 0x0006346D
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ServerStartFailed && this.Equals((ServerStartFailed)obj);
	}

	// Token: 0x060024B2 RID: 9394 RVA: 0x00065285 File Offset: 0x00063485
	[CompilerGenerated]
	public bool Equals(ServerStartFailed other)
	{
		return EqualityComparer<ushort>.Default.Equals(this.<Port>k__BackingField, other.<Port>k__BackingField);
	}

	// Token: 0x060024B3 RID: 9395 RVA: 0x0006529D File Offset: 0x0006349D
	[CompilerGenerated]
	public void Deconstruct(out ushort Port)
	{
		Port = this.Port;
	}
}
