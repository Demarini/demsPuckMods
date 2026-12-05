using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000425 RID: 1061
public readonly struct ServerChanged : IEveryoneEvent, IEquatable<ServerChanged>
{
	// Token: 0x0600249C RID: 9372 RVA: 0x00065033 File Offset: 0x00063233
	public ServerChanged(Server OldServer, Server NewServer)
	{
		this.OldServer = OldServer;
		this.NewServer = NewServer;
	}

	// Token: 0x170005B3 RID: 1459
	// (get) Token: 0x0600249D RID: 9373 RVA: 0x00065043 File Offset: 0x00063243
	// (set) Token: 0x0600249E RID: 9374 RVA: 0x0006504B File Offset: 0x0006324B
	public Server OldServer { get; set; }

	// Token: 0x170005B4 RID: 1460
	// (get) Token: 0x0600249F RID: 9375 RVA: 0x00065054 File Offset: 0x00063254
	// (set) Token: 0x060024A0 RID: 9376 RVA: 0x0006505C File Offset: 0x0006325C
	public Server NewServer { get; set; }

	// Token: 0x060024A1 RID: 9377 RVA: 0x00065068 File Offset: 0x00063268
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ServerChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x060024A2 RID: 9378 RVA: 0x000650B4 File Offset: 0x000632B4
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldServer = ");
		builder.Append(this.OldServer.ToString());
		builder.Append(", NewServer = ");
		builder.Append(this.NewServer.ToString());
		return true;
	}

	// Token: 0x060024A3 RID: 9379 RVA: 0x00065110 File Offset: 0x00063310
	[CompilerGenerated]
	public static bool operator !=(ServerChanged left, ServerChanged right)
	{
		return !(left == right);
	}

	// Token: 0x060024A4 RID: 9380 RVA: 0x0006511C File Offset: 0x0006331C
	[CompilerGenerated]
	public static bool operator ==(ServerChanged left, ServerChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x060024A5 RID: 9381 RVA: 0x00065126 File Offset: 0x00063326
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<Server>.Default.GetHashCode(this.<OldServer>k__BackingField) * -1521134295 + EqualityComparer<Server>.Default.GetHashCode(this.<NewServer>k__BackingField);
	}

	// Token: 0x060024A6 RID: 9382 RVA: 0x0006514F File Offset: 0x0006334F
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ServerChanged && this.Equals((ServerChanged)obj);
	}

	// Token: 0x060024A7 RID: 9383 RVA: 0x00065167 File Offset: 0x00063367
	[CompilerGenerated]
	public bool Equals(ServerChanged other)
	{
		return EqualityComparer<Server>.Default.Equals(this.<OldServer>k__BackingField, other.<OldServer>k__BackingField) && EqualityComparer<Server>.Default.Equals(this.<NewServer>k__BackingField, other.<NewServer>k__BackingField);
	}

	// Token: 0x060024A8 RID: 9384 RVA: 0x00065199 File Offset: 0x00063399
	[CompilerGenerated]
	public void Deconstruct(out Server OldServer, out Server NewServer)
	{
		OldServer = this.OldServer;
		NewServer = this.NewServer;
	}
}
