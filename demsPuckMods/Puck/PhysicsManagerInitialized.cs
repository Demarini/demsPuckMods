using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000246 RID: 582
public readonly struct PhysicsManagerInitialized : IEquatable<PhysicsManagerInitialized>
{
	// Token: 0x0600124D RID: 4685 RVA: 0x0002B33E File Offset: 0x0002953E
	public PhysicsManagerInitialized(int TickRate)
	{
		this.TickRate = TickRate;
	}

	// Token: 0x1700030D RID: 781
	// (get) Token: 0x0600124E RID: 4686 RVA: 0x0002B347 File Offset: 0x00029547
	// (set) Token: 0x0600124F RID: 4687 RVA: 0x0002B33E File Offset: 0x0002953E
	public int TickRate { get; set; }

	// Token: 0x06001250 RID: 4688 RVA: 0x0002B350 File Offset: 0x00029550
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PhysicsManagerInitialized");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001251 RID: 4689 RVA: 0x0002B39C File Offset: 0x0002959C
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("TickRate = ");
		builder.Append(this.TickRate.ToString());
		return true;
	}

	// Token: 0x06001252 RID: 4690 RVA: 0x0002B3D1 File Offset: 0x000295D1
	[CompilerGenerated]
	public static bool operator !=(PhysicsManagerInitialized left, PhysicsManagerInitialized right)
	{
		return !(left == right);
	}

	// Token: 0x06001253 RID: 4691 RVA: 0x0002B3DD File Offset: 0x000295DD
	[CompilerGenerated]
	public static bool operator ==(PhysicsManagerInitialized left, PhysicsManagerInitialized right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001254 RID: 4692 RVA: 0x0002B3E7 File Offset: 0x000295E7
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<int>.Default.GetHashCode(this.<TickRate>k__BackingField);
	}

	// Token: 0x06001255 RID: 4693 RVA: 0x0002B3F9 File Offset: 0x000295F9
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is PhysicsManagerInitialized && this.Equals((PhysicsManagerInitialized)obj);
	}

	// Token: 0x06001256 RID: 4694 RVA: 0x0002B411 File Offset: 0x00029611
	[CompilerGenerated]
	public bool Equals(PhysicsManagerInitialized other)
	{
		return EqualityComparer<int>.Default.Equals(this.<TickRate>k__BackingField, other.<TickRate>k__BackingField);
	}

	// Token: 0x06001257 RID: 4695 RVA: 0x0002B429 File Offset: 0x00029629
	[CompilerGenerated]
	public void Deconstruct(out int TickRate)
	{
		TickRate = this.TickRate;
	}
}
