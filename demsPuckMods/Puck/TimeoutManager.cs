using System;
using System.Collections.Generic;
using DG.Tweening;

// Token: 0x0200041C RID: 1052
public class TimeoutManager : MonoBehaviourSingleton<TimeoutManager>
{
	// Token: 0x0600244A RID: 9290 RVA: 0x000646E4 File Offset: 0x000628E4
	private void ClearTimeouts()
	{
		foreach (Tween t in this.steamIdTweenMap.Values)
		{
			t.Kill(false);
		}
		this.steamIdTweenMap.Clear();
	}

	// Token: 0x0600244B RID: 9291 RVA: 0x00064748 File Offset: 0x00062948
	public void AddSteamIdTimeout(string steamId, float timeout)
	{
		if (this.steamIdTweenMap.ContainsKey(steamId))
		{
			return;
		}
		this.steamIdTweenMap[steamId] = DOVirtual.DelayedCall(timeout, delegate
		{
			this.RemoveSteamIdTimeout(steamId);
		}, true);
	}

	// Token: 0x0600244C RID: 9292 RVA: 0x000647A1 File Offset: 0x000629A1
	private void RemoveSteamIdTimeout(string steamId)
	{
		if (!this.steamIdTweenMap.ContainsKey(steamId))
		{
			return;
		}
		this.steamIdTweenMap[steamId].Kill(false);
		this.steamIdTweenMap.Remove(steamId);
	}

	// Token: 0x0600244D RID: 9293 RVA: 0x000647D1 File Offset: 0x000629D1
	public bool IsSteamIdTimedOut(string steamId)
	{
		return this.steamIdTweenMap.ContainsKey(steamId);
	}

	// Token: 0x0600244E RID: 9294 RVA: 0x000647DF File Offset: 0x000629DF
	public override void Awake()
	{
		base.Awake();
		this.eventListener.Subscribe<ServerStopped>(new Action<ServerStopped>(this.OnServerStopped));
	}

	// Token: 0x0600244F RID: 9295 RVA: 0x000647FE File Offset: 0x000629FE
	private void OnDestroy()
	{
		this.eventListener.Dispose();
	}

	// Token: 0x06002450 RID: 9296 RVA: 0x0006480B File Offset: 0x00062A0B
	private void OnServerStopped(ServerStopped message)
	{
		this.ClearTimeouts();
	}

	// Token: 0x04000F1B RID: 3867
	private readonly EventListener eventListener = new EventListener();

	// Token: 0x04000F1C RID: 3868
	private Dictionary<string, Tween> steamIdTweenMap = new Dictionary<string, Tween>();
}
