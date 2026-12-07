using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

public static class PropRegistry
{
	[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
	private static readonly List<Prop> props = new List<Prop>();

	[CompilerGenerated]
	private static readonly DelegateAutoCleanup __autoCleanup_UnityEngine_PlayModeScope_Both = DelegateAutoCleanup.CreateForPlayMode((Action)delegate
	{
		props.Clear();
	}, "PropRegistry");

	public static void Add(Prop prop)
	{
		props.Add(prop);
	}

	public static void Remove(Prop prop)
	{
		props.Remove(prop);
	}

	public static IReadOnlyList<Prop> GetProps()
	{
		return props;
	}

	public static List<Prop> GetPropsSpawnedByPlayers()
	{
		return props.FindAll((Prop prop) => prop.HasSpawner);
	}

	public static List<Prop> GetPropsSpawnedBy(Player player)
	{
		return props.FindAll((Prop prop) => prop.IsSpawnedBy(player));
	}

	public static List<Prop> GetPropsSpawnedBy(Player player, PropType type)
	{
		return props.FindAll((Prop prop) => prop.Type == type && prop.IsSpawnedBy(player));
	}

	[CompilerGenerated]
	private static void __AutoStaticsCleanup_UnityEngine_PlayModeScope_Both()
	{
		props.Clear();
	}
}
