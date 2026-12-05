using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x020001DC RID: 476
public readonly struct ConnectionStateChanged : IEquatable<ConnectionStateChanged>
{
	// Token: 0x06000E2B RID: 3627 RVA: 0x0001ED3E File Offset: 0x0001CF3E
	public ConnectionStateChanged(ConnectionState OldConnectionState, ConnectionState NewConnectionState)
	{
		this.OldConnectionState = OldConnectionState;
		this.NewConnectionState = NewConnectionState;
	}

	// Token: 0x17000283 RID: 643
	// (get) Token: 0x06000E2C RID: 3628 RVA: 0x0001ED4E File Offset: 0x0001CF4E
	// (set) Token: 0x06000E2D RID: 3629 RVA: 0x0001ED56 File Offset: 0x0001CF56
	public ConnectionState OldConnectionState { get; set; }

	// Token: 0x17000284 RID: 644
	// (get) Token: 0x06000E2E RID: 3630 RVA: 0x0001ED5F File Offset: 0x0001CF5F
	// (set) Token: 0x06000E2F RID: 3631 RVA: 0x0001ED67 File Offset: 0x0001CF67
	public ConnectionState NewConnectionState { get; set; }

	// Token: 0x06000E30 RID: 3632 RVA: 0x0001ED70 File Offset: 0x0001CF70
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ConnectionStateChanged");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06000E31 RID: 3633 RVA: 0x0001EDBC File Offset: 0x0001CFBC
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("OldConnectionState = ");
		builder.Append(this.OldConnectionState.ToString());
		builder.Append(", NewConnectionState = ");
		builder.Append(this.NewConnectionState.ToString());
		return true;
	}

	// Token: 0x06000E32 RID: 3634 RVA: 0x0001EE18 File Offset: 0x0001D018
	[CompilerGenerated]
	public static bool operator !=(ConnectionStateChanged left, ConnectionStateChanged right)
	{
		return !(left == right);
	}

	// Token: 0x06000E33 RID: 3635 RVA: 0x0001EE24 File Offset: 0x0001D024
	[CompilerGenerated]
	public static bool operator ==(ConnectionStateChanged left, ConnectionStateChanged right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000E34 RID: 3636 RVA: 0x0001EE2E File Offset: 0x0001D02E
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<ConnectionState>.Default.GetHashCode(this.<OldConnectionState>k__BackingField) * -1521134295 + EqualityComparer<ConnectionState>.Default.GetHashCode(this.<NewConnectionState>k__BackingField);
	}

	// Token: 0x06000E35 RID: 3637 RVA: 0x0001EE57 File Offset: 0x0001D057
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is ConnectionStateChanged && this.Equals((ConnectionStateChanged)obj);
	}

	// Token: 0x06000E36 RID: 3638 RVA: 0x0001EE6F File Offset: 0x0001D06F
	[CompilerGenerated]
	public bool Equals(ConnectionStateChanged other)
	{
		return EqualityComparer<ConnectionState>.Default.Equals(this.<OldConnectionState>k__BackingField, other.<OldConnectionState>k__BackingField) && EqualityComparer<ConnectionState>.Default.Equals(this.<NewConnectionState>k__BackingField, other.<NewConnectionState>k__BackingField);
	}

	// Token: 0x06000E37 RID: 3639 RVA: 0x0001EEA1 File Offset: 0x0001D0A1
	[CompilerGenerated]
	public void Deconstruct(out ConnectionState OldConnectionState, out ConnectionState NewConnectionState)
	{
		OldConnectionState = this.OldConnectionState;
		NewConnectionState = this.NewConnectionState;
	}
}
