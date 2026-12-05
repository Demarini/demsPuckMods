using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

// Token: 0x02000397 RID: 919
public static class PropRegistry
{
	// Token: 0x0600203C RID: 8252 RVA: 0x00056D97 File Offset: 0x00054F97
	public static void Add(Prop prop)
	{
		PropRegistry.props.Add(prop);
	}

	// Token: 0x0600203D RID: 8253 RVA: 0x00056DA4 File Offset: 0x00054FA4
	public static void Remove(Prop prop)
	{
		PropRegistry.props.Remove(prop);
	}

	// Token: 0x0600203E RID: 8254 RVA: 0x00056DB2 File Offset: 0x00054FB2
	public static IReadOnlyList<Prop> GetProps()
	{
		return PropRegistry.props;
	}

	// Token: 0x0600203F RID: 8255 RVA: 0x00056DB9 File Offset: 0x00054FB9
	public static List<Prop> GetPropsSpawnedByPlayers()
	{
		return PropRegistry.props.FindAll((Prop prop) => prop.HasSpawner);
	}

	// Token: 0x06002040 RID: 8256 RVA: 0x00056DE4 File Offset: 0x00054FE4
	public static List<Prop> GetPropsSpawnedBy(Player player)
	{
		return PropRegistry.props.FindAll((Prop prop) => prop.IsSpawnedBy(player));
	}

	// Token: 0x06002041 RID: 8257 RVA: 0x00056E14 File Offset: 0x00055014
	public static List<Prop> GetPropsSpawnedBy(Player player, PropType type)
	{
		return PropRegistry.props.FindAll((Prop prop) => prop.Type == type && prop.IsSpawnedBy(player));
	}

	// Token: 0x06002042 RID: 8258 RVA: 0x00056E4B File Offset: 0x0005504B
	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		PropRegistry.props.Clear();
	}

	// Token: 0x04000C58 RID: 3160
	[AutoStaticsCleanup]
	private static readonly List<Prop> props = new List<Prop>();

	// Token: 0x04000C59 RID: 3161
	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode(new Action(PropRegistry.__AutoStaticsCleanup_UnityEngine_PlayModeScope_Both), "PropRegistry");
}
