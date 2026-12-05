using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using UnityEngine.SceneManagement;

// Token: 0x0200001E RID: 30
public readonly struct SceneUnloaded : IEquatable<SceneUnloaded>
{
	// Token: 0x06000116 RID: 278 RVA: 0x00004947 File Offset: 0x00002B47
	public SceneUnloaded(Scene Scene)
	{
		this.Scene = Scene;
	}

	// Token: 0x17000033 RID: 51
	// (get) Token: 0x06000117 RID: 279 RVA: 0x00004950 File Offset: 0x00002B50
	// (set) Token: 0x06000118 RID: 280 RVA: 0x00004947 File Offset: 0x00002B47
	public Scene Scene { get; set; }

	// Token: 0x06000119 RID: 281 RVA: 0x00004958 File Offset: 0x00002B58
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SceneUnloaded");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x0600011A RID: 282 RVA: 0x000049A4 File Offset: 0x00002BA4
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Scene = ");
		builder.Append(this.Scene.ToString());
		return true;
	}

	// Token: 0x0600011B RID: 283 RVA: 0x000049D9 File Offset: 0x00002BD9
	[CompilerGenerated]
	public static bool operator !=(SceneUnloaded left, SceneUnloaded right)
	{
		return !(left == right);
	}

	// Token: 0x0600011C RID: 284 RVA: 0x000049E5 File Offset: 0x00002BE5
	[CompilerGenerated]
	public static bool operator ==(SceneUnloaded left, SceneUnloaded right)
	{
		return left.Equals(right);
	}

	// Token: 0x0600011D RID: 285 RVA: 0x000049EF File Offset: 0x00002BEF
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<Scene>.Default.GetHashCode(this.<Scene>k__BackingField);
	}

	// Token: 0x0600011E RID: 286 RVA: 0x00004A01 File Offset: 0x00002C01
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is SceneUnloaded && this.Equals((SceneUnloaded)obj);
	}

	// Token: 0x0600011F RID: 287 RVA: 0x00004A19 File Offset: 0x00002C19
	[CompilerGenerated]
	public bool Equals(SceneUnloaded other)
	{
		return EqualityComparer<Scene>.Default.Equals(this.<Scene>k__BackingField, other.<Scene>k__BackingField);
	}

	// Token: 0x06000120 RID: 288 RVA: 0x00004A31 File Offset: 0x00002C31
	[CompilerGenerated]
	public void Deconstruct(out Scene Scene)
	{
		Scene = this.Scene;
	}
}
