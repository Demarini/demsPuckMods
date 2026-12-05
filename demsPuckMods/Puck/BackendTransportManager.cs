using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using DG.Tweening;
using Unity.Scripting.LifecycleManagement;

// Token: 0x02000169 RID: 361
public static class BackendTransportManager
{
	// Token: 0x17000211 RID: 529
	// (get) Token: 0x06000AAB RID: 2731 RVA: 0x00015B8E File Offset: 0x00013D8E
	public static bool IsConnected
	{
		get
		{
			return BackendTransportManager.transport != null && BackendTransportManager.transport.IsConnected;
		}
	}

	// Token: 0x06000AAC RID: 2732 RVA: 0x00015BA3 File Offset: 0x00013DA3
	public static void UseTransport(IBackendTransport backendTransport)
	{
		if (BackendTransportManager.transport != null)
		{
			BackendTransportManager.DetachTransport(BackendTransportManager.transport);
		}
		BackendTransportManager.transport = backendTransport;
		BackendTransportManager.AttachTransport(BackendTransportManager.transport);
	}

	// Token: 0x06000AAD RID: 2733 RVA: 0x00015BC8 File Offset: 0x00013DC8
	public static void Initialize()
	{
		GlobalStateManager.BackendConnectionPhase = BackendConnectionPhase.Disconnected;
		if (BackendTransportManager.transport == null)
		{
			BackendTransportManager.UseTransport(new SocketIOBackendTransport());
		}
		BackendTransportManager.eventListener.Subscribe<SteamConnected>(new Action<SteamConnected>(BackendTransportManager.OnSteamConnected));
		BackendTransportManager.eventListener.Subscribe<PlayerAuthenticationPhaseChanged>(new Action<PlayerAuthenticationPhaseChanged>(BackendTransportManager.OnPlayerAuthenticationPhaseChanged));
		BackendTransportManager.eventListener.Subscribe<ServerAuthenticationPhaseChanged>(new Action<ServerAuthenticationPhaseChanged>(BackendTransportManager.OnServerAuthenticationPhaseChanged));
	}

	// Token: 0x06000AAE RID: 2734 RVA: 0x00015C2E File Offset: 0x00013E2E
	public static void Dispose()
	{
		BackendTransportManager.Disconnect();
		if (BackendTransportManager.transport != null)
		{
			BackendTransportManager.DetachTransport(BackendTransportManager.transport);
		}
		BackendTransportManager.transport = null;
		BackendTransportManager.ForgetAwaitedRequests();
		BackendTransportManager.heldQueries.Clear();
		BackendTransportManager.ForgetRecentAnswers();
		BackendTransportManager.eventListener.Dispose();
	}

	// Token: 0x06000AAF RID: 2735 RVA: 0x00015C6B File Offset: 0x00013E6B
	public static void Connect()
	{
		if (BackendTransportManager.IsConnected)
		{
			return;
		}
		BackendTransportManager.transport.Connect();
	}

	// Token: 0x06000AB0 RID: 2736 RVA: 0x00015C7F File Offset: 0x00013E7F
	public static void Disconnect()
	{
		IBackendTransport backendTransport = BackendTransportManager.transport;
		if (backendTransport == null)
		{
			return;
		}
		backendTransport.Disconnect();
	}

	// Token: 0x06000AB1 RID: 2737 RVA: 0x00015C90 File Offset: 0x00013E90
	public static void Send(BackendRequest request)
	{
		if (BackendTransportManager.TryAnswerFromRecent(request))
		{
			return;
		}
		string reason;
		if (BackendTransportManager.CanSend(request.Identity, out reason))
		{
			BackendTransportManager.Transmit(request);
			return;
		}
		if (request.IsQuery)
		{
			BackendTransportManager.Hold(request);
			return;
		}
		BackendTransportManager.Drop(request, reason);
	}

	// Token: 0x06000AB2 RID: 2738 RVA: 0x00015CD2 File Offset: 0x00013ED2
	public static void ForgetRecentAnswers()
	{
		BackendTransportManager.recentAnswers.Clear();
	}

	// Token: 0x06000AB3 RID: 2739 RVA: 0x00015CDE File Offset: 0x00013EDE
	public static void ForgetRecentAnswers<TQuery>() where TQuery : BackendRequest
	{
		BackendTransportManager.recentAnswers.Remove(typeof(!!0));
	}

	// Token: 0x06000AB4 RID: 2740 RVA: 0x00015CF8 File Offset: 0x00013EF8
	private static bool TryAnswerFromRecent(BackendRequest request)
	{
		ExpiringCache<string, InMessage> expiringCache;
		InMessage message;
		if (!request.ReusesRecentAnswer || !BackendTransportManager.recentAnswers.TryGetValue(request.GetType(), out expiringCache) || !expiringCache.TryGet(BackendTransportManager.GetQueryKey(request), out message))
		{
			return false;
		}
		BackendTransportManager.Logger.Info("Answered query " + request.MessageName + " with a recent answer");
		BackendTransportManager.Raise(message, new Action<InMessage>(request.RaiseResponse));
		return true;
	}

	// Token: 0x06000AB5 RID: 2741 RVA: 0x00015D68 File Offset: 0x00013F68
	private static void RememberAnswer(BackendRequest request, InMessage answer)
	{
		if (!request.ReusesRecentAnswer || !answer.GetData<EmptyResponse>().success)
		{
			return;
		}
		ExpiringCache<string, InMessage> expiringCache;
		if (!BackendTransportManager.recentAnswers.TryGetValue(request.GetType(), out expiringCache))
		{
			expiringCache = new ExpiringCache<string, InMessage>(60f);
			BackendTransportManager.recentAnswers[request.GetType()] = expiringCache;
		}
		expiringCache.Set(BackendTransportManager.GetQueryKey(request), answer);
	}

	// Token: 0x06000AB6 RID: 2742 RVA: 0x00015DC8 File Offset: 0x00013FC8
	private static bool CanSend(BackendIdentity identity, out string reason)
	{
		if (!BackendTransportManager.IsConnected)
		{
			reason = "Not connected to the backend";
		}
		else if (identity == BackendIdentity.Player && !BackendTransportManager.IsAuthenticated(GlobalStateManager.PlayerState.AuthenticationPhase))
		{
			reason = "Not logged in to the backend";
		}
		else if (identity == BackendIdentity.Server && !BackendTransportManager.IsAuthenticated(GlobalStateManager.ServerState.AuthenticationPhase))
		{
			reason = "The server is not registered with the backend";
		}
		else
		{
			reason = null;
		}
		return reason == null;
	}

	// Token: 0x06000AB7 RID: 2743 RVA: 0x00015E2F File Offset: 0x0001402F
	private static bool IsAuthenticated(AuthenticationPhase authenticationPhase)
	{
		return authenticationPhase == AuthenticationPhase.Authenticated;
	}

	// Token: 0x06000AB8 RID: 2744 RVA: 0x00015E38 File Offset: 0x00014038
	private static void Transmit(BackendRequest request)
	{
		JsonElement value = JsonSerializer.SerializeToElement<object>(request, BackendTransportManager.JsonOptions);
		bool flag = !value.EnumerateObject().Any<JsonProperty>();
		string text = flag ? "null" : value.GetRawText();
		if (request.HasResponse)
		{
			BackendTransportManager.Logger.Info(string.Concat(new string[]
			{
				"Sending request message ",
				request.MessageName,
				" (",
				text,
				")"
			}));
			BackendTransportManager.awaitedRequestDeadlines[request] = (request.CanTimeOut ? DOVirtual.DelayedCall(10f, delegate
			{
				BackendTransportManager.TimeOut(request);
			}, true) : null);
		}
		else
		{
			BackendTransportManager.Logger.Info(string.Concat(new string[]
			{
				"Sending message ",
				request.MessageName,
				" (",
				text,
				")"
			}));
		}
		BackendTransportManager.transport.Send(request, flag ? null : new JsonElement?(value));
		BackendTransportManager.TriggerOnMainThread<BackendMessageSent>(new BackendMessageSent(request.MessageName));
	}

	// Token: 0x06000AB9 RID: 2745 RVA: 0x00015F88 File Offset: 0x00014188
	private static void Hold(BackendRequest query)
	{
		if (BackendTransportManager.heldQueries.Any((BackendRequest heldQuery) => BackendTransportManager.IsSameQuery(heldQuery, query)))
		{
			BackendTransportManager.Logger.Info("Merged query " + query.MessageName + " into an identical held one");
			return;
		}
		BackendTransportManager.Logger.Info("Holding query " + query.MessageName + " until the backend can answer it");
		BackendTransportManager.heldQueries.Add(query);
	}

	// Token: 0x06000ABA RID: 2746 RVA: 0x00016013 File Offset: 0x00014213
	private static bool IsSameQuery(BackendRequest query, BackendRequest otherQuery)
	{
		return query.MessageName == otherQuery.MessageName && BackendTransportManager.GetQueryKey(query) == BackendTransportManager.GetQueryKey(otherQuery);
	}

	// Token: 0x06000ABB RID: 2747 RVA: 0x0001603B File Offset: 0x0001423B
	private static string GetQueryKey(BackendRequest query)
	{
		return JsonSerializer.Serialize<object>(query, BackendTransportManager.JsonOptions);
	}

	// Token: 0x06000ABC RID: 2748 RVA: 0x00016048 File Offset: 0x00014248
	private static void SendHeldQueries()
	{
		foreach (BackendRequest backendRequest in BackendTransportManager.heldQueries.Where(delegate(BackendRequest query)
		{
			string text;
			return BackendTransportManager.CanSend(query.Identity, out text);
		}).ToList<BackendRequest>())
		{
			BackendTransportManager.heldQueries.Remove(backendRequest);
			BackendTransportManager.Transmit(backendRequest);
		}
	}

	// Token: 0x06000ABD RID: 2749 RVA: 0x000160D0 File Offset: 0x000142D0
	private static void Drop(BackendRequest request, string reason)
	{
		BackendTransportManager.Logger.Info("Dropped message " + request.MessageName + ": " + reason);
		if (request.HasResponse)
		{
			MainThreadDispatcher.Enqueue(delegate
			{
				request.RaiseUnanswered(reason);
			});
		}
	}

	// Token: 0x06000ABE RID: 2750 RVA: 0x00016139 File Offset: 0x00014339
	private static void TimeOut(BackendRequest request)
	{
		MainThreadDispatcher.Enqueue(delegate
		{
			if (!BackendTransportManager.awaitedRequestDeadlines.Remove(request))
			{
				return;
			}
			BackendTransportManager.Logger.Warning("The backend did not answer request message " + request.MessageName + " in time");
			request.RaiseUnanswered("The backend did not answer in time");
		});
	}

	// Token: 0x06000ABF RID: 2751 RVA: 0x00016158 File Offset: 0x00014358
	private static void ReleaseAwaitedRequests()
	{
		foreach (BackendRequest backendRequest in BackendTransportManager.ForgetAwaitedRequests())
		{
			if (backendRequest.IsQuery)
			{
				BackendTransportManager.Hold(backendRequest);
			}
			else
			{
				BackendTransportManager.Logger.Info("Request message " + backendRequest.MessageName + " lost its answer to the disconnect");
				backendRequest.RaiseUnanswered("Lost connection to the backend");
			}
		}
	}

	// Token: 0x06000AC0 RID: 2752 RVA: 0x000161E0 File Offset: 0x000143E0
	private static List<BackendRequest> ForgetAwaitedRequests()
	{
		List<BackendRequest> result = BackendTransportManager.awaitedRequestDeadlines.Keys.ToList<BackendRequest>();
		foreach (Tween tween in BackendTransportManager.awaitedRequestDeadlines.Values)
		{
			if (tween != null)
			{
				tween.Kill(false);
			}
		}
		BackendTransportManager.awaitedRequestDeadlines.Clear();
		return result;
	}

	// Token: 0x06000AC1 RID: 2753 RVA: 0x00016258 File Offset: 0x00014458
	private static void Resolve(BackendRequest request, InMessage response)
	{
		Tween tween;
		if (!BackendTransportManager.awaitedRequestDeadlines.Remove(request, out tween))
		{
			BackendTransportManager.Logger.Warning("Ignored a late response to message " + request.MessageName);
			return;
		}
		if (tween != null)
		{
			tween.Kill(false);
		}
		BackendTransportManager.Raise(response, new Action<InMessage>(request.RaiseResponse));
		BackendTransportManager.RememberAnswer(request, response);
	}

	// Token: 0x06000AC2 RID: 2754 RVA: 0x000162B4 File Offset: 0x000144B4
	private static void AttachTransport(IBackendTransport backendTransport)
	{
		backendTransport.Connecting += BackendTransportManager.OnTransportConnecting;
		backendTransport.Connected += BackendTransportManager.OnTransportConnected;
		backendTransport.Reconnecting += BackendTransportManager.OnTransportReconnecting;
		backendTransport.Disconnected += BackendTransportManager.OnTransportDisconnected;
		backendTransport.MessageReceived += BackendTransportManager.OnTransportMessageReceived;
		backendTransport.ResponseReceived += BackendTransportManager.OnTransportResponseReceived;
	}

	// Token: 0x06000AC3 RID: 2755 RVA: 0x00016330 File Offset: 0x00014530
	private static void DetachTransport(IBackendTransport backendTransport)
	{
		backendTransport.Connecting -= BackendTransportManager.OnTransportConnecting;
		backendTransport.Connected -= BackendTransportManager.OnTransportConnected;
		backendTransport.Reconnecting -= BackendTransportManager.OnTransportReconnecting;
		backendTransport.Disconnected -= BackendTransportManager.OnTransportDisconnected;
		backendTransport.MessageReceived -= BackendTransportManager.OnTransportMessageReceived;
		backendTransport.ResponseReceived -= BackendTransportManager.OnTransportResponseReceived;
	}

	// Token: 0x06000AC4 RID: 2756 RVA: 0x000163A9 File Offset: 0x000145A9
	private static void OnTransportConnecting(string target)
	{
		BackendTransportManager.TransitionOnMainThread<BackendConnecting>(BackendConnectionPhase.Connecting, new BackendConnecting(target));
	}

	// Token: 0x06000AC5 RID: 2757 RVA: 0x000163B7 File Offset: 0x000145B7
	private static void OnTransportConnected()
	{
		MainThreadDispatcher.Enqueue(delegate
		{
			BackendTransportManager.Transition<BackendConnected>(BackendConnectionPhase.Connected, default(BackendConnected));
			BackendTransportManager.SendHeldQueries();
		});
	}

	// Token: 0x06000AC6 RID: 2758 RVA: 0x000163DD File Offset: 0x000145DD
	private static void OnTransportReconnecting(int attempt, int delayMilliseconds)
	{
		BackendTransportManager.TransitionOnMainThread<BackendReconnecting>(BackendConnectionPhase.Reconnecting, new BackendReconnecting(attempt, delayMilliseconds));
	}

	// Token: 0x06000AC7 RID: 2759 RVA: 0x000163EC File Offset: 0x000145EC
	private static void OnTransportDisconnected(string reason)
	{
		MainThreadDispatcher.Enqueue(delegate
		{
			BackendTransportManager.ForgetRecentAnswers();
			BackendTransportManager.Transition<BackendDisconnected>(BackendConnectionPhase.Disconnected, new BackendDisconnected(reason));
			BackendTransportManager.ReleaseAwaitedRequests();
		});
	}

	// Token: 0x06000AC8 RID: 2760 RVA: 0x0001640C File Offset: 0x0001460C
	private static void OnTransportMessageReceived(InMessage message)
	{
		BackendTransportManager.Logger.Info(string.Format("Received message {0} ({1})", message.MessageName, message));
		MainThreadDispatcher.Enqueue(delegate
		{
			BackendTransportManager.Raise(message, new Action<InMessage>(BackendMessageRouter.Raise));
		});
	}

	// Token: 0x06000AC9 RID: 2761 RVA: 0x0001645C File Offset: 0x0001465C
	private static void OnTransportResponseReceived(BackendRequest request, InMessage message)
	{
		BackendTransportManager.Logger.Info(string.Format("Received response to message {0} ({1})", request.MessageName, message));
		MainThreadDispatcher.Enqueue(delegate
		{
			BackendTransportManager.Resolve(request, message);
		});
	}

	// Token: 0x06000ACA RID: 2762 RVA: 0x000164B4 File Offset: 0x000146B4
	private static void Raise(InMessage message, Action<InMessage> raise)
	{
		try
		{
			raise(message);
		}
		catch (Exception exception)
		{
			BackendTransportManager.Logger.Exception(string.Format("Failed to handle message {0} ({1})", message.MessageName, message), exception);
		}
	}

	// Token: 0x06000ACB RID: 2763 RVA: 0x000164FC File Offset: 0x000146FC
	private static void TriggerOnMainThread<T>(T message)
	{
		MainThreadDispatcher.Enqueue(delegate
		{
			EventManager.Trigger<T>(message);
		});
	}

	// Token: 0x06000ACC RID: 2764 RVA: 0x0001651A File Offset: 0x0001471A
	private static void TransitionOnMainThread<T>(BackendConnectionPhase phase, T message)
	{
		MainThreadDispatcher.Enqueue(delegate
		{
			BackendTransportManager.Transition<T>(phase, message);
		});
	}

	// Token: 0x06000ACD RID: 2765 RVA: 0x0001653F File Offset: 0x0001473F
	private static void Transition<T>(BackendConnectionPhase phase, T message)
	{
		GlobalStateManager.BackendConnectionPhase = phase;
		EventManager.Trigger<T>(message);
	}

	// Token: 0x06000ACE RID: 2766 RVA: 0x0001654D File Offset: 0x0001474D
	private static void OnSteamConnected(SteamConnected message)
	{
		BackendTransportManager.Connect();
	}

	// Token: 0x06000ACF RID: 2767 RVA: 0x00016554 File Offset: 0x00014754
	private static void OnPlayerAuthenticationPhaseChanged(PlayerAuthenticationPhaseChanged message)
	{
		BackendTransportManager.SendHeldQueries();
	}

	// Token: 0x06000AD0 RID: 2768 RVA: 0x00016554 File Offset: 0x00014754
	private static void OnServerAuthenticationPhaseChanged(ServerAuthenticationPhaseChanged message)
	{
		BackendTransportManager.SendHeldQueries();
	}

	// Token: 0x04000372 RID: 882
	[NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("BackendTransportManager");

	// Token: 0x04000373 RID: 883
	[NoAutoStaticsCleanup]
	private static readonly EventListener eventListener = new EventListener();

	// Token: 0x04000374 RID: 884
	[NoAutoStaticsCleanup]
	public static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
	{
		Converters = 
		{
			new JsonStringEnumConverter()
		}
	};

	// Token: 0x04000375 RID: 885
	[NoAutoStaticsCleanup]
	private static readonly Dictionary<BackendRequest, Tween> awaitedRequestDeadlines = new Dictionary<BackendRequest, Tween>();

	// Token: 0x04000376 RID: 886
	[NoAutoStaticsCleanup]
	private static readonly List<BackendRequest> heldQueries = new List<BackendRequest>();

	// Token: 0x04000377 RID: 887
	[NoAutoStaticsCleanup]
	private static readonly Dictionary<Type, ExpiringCache<string, InMessage>> recentAnswers = new Dictionary<Type, ExpiringCache<string, InMessage>>();

	// Token: 0x04000378 RID: 888
	[NoAutoStaticsCleanup]
	private static IBackendTransport transport = null;
}
