using System.Collections.Generic;
using DG.Tweening;

public class TimeoutManager : MonoBehaviourSingleton<TimeoutManager>
{
	private readonly EventListener eventListener = new EventListener();

	private Dictionary<string, Tween> steamIdTweenMap = new Dictionary<string, Tween>();

	private void ClearTimeouts()
	{
		foreach (Tween value in steamIdTweenMap.Values)
		{
			value.Kill();
		}
		steamIdTweenMap.Clear();
	}

	public void AddSteamIdTimeout(string steamId, float timeout)
	{
		if (!steamIdTweenMap.ContainsKey(steamId))
		{
			steamIdTweenMap[steamId] = TimeManager.Delay(timeout, delegate
			{
				RemoveSteamIdTimeout(steamId);
			}, Clock.App);
		}
	}

	private void RemoveSteamIdTimeout(string steamId)
	{
		if (steamIdTweenMap.ContainsKey(steamId))
		{
			steamIdTweenMap[steamId].Kill();
			steamIdTweenMap.Remove(steamId);
		}
	}

	public bool IsSteamIdTimedOut(string steamId)
	{
		return steamIdTweenMap.ContainsKey(steamId);
	}

	public override void Awake()
	{
		base.Awake();
		eventListener.Subscribe<ServerStopped>(OnServerStopped);
	}

	private void OnDestroy()
	{
		eventListener.Dispose();
	}

	private void OnServerStopped(ServerStopped message)
	{
		ClearTimeouts();
	}
}
