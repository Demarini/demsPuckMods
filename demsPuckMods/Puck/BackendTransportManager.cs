using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using DG.Tweening;
using Unity.Scripting.LifecycleManagement;

public static class BackendTransportManager
{
	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Logger Logger = new Logger("BackendTransportManager");

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly EventListener eventListener = new EventListener();

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	public static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
	{
		Converters = { (JsonConverter)new JsonStringEnumConverter() }
	};

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Dictionary<BackendRequest, Tween> awaitedRequestDeadlines = new Dictionary<BackendRequest, Tween>();

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly List<BackendRequest> heldQueries = new List<BackendRequest>();

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static readonly Dictionary<Type, ExpiringCache<string, InMessage>> recentAnswers = new Dictionary<Type, ExpiringCache<string, InMessage>>();

	[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
	private static IBackendTransport transport = null;

	public static bool IsConnected
	{
		get
		{
			if (transport != null)
			{
				return transport.IsConnected;
			}
			return false;
		}
	}

	public static void UseTransport(IBackendTransport backendTransport)
	{
		if (transport != null)
		{
			DetachTransport(transport);
		}
		transport = backendTransport;
		AttachTransport(transport);
	}

	public static void Initialize()
	{
		GlobalStateManager.BackendConnectionPhase = BackendConnectionPhase.Disconnected;
		if (transport == null)
		{
			UseTransport(new SocketIOBackendTransport(BackendTimings.Current));
		}
		eventListener.Subscribe<SteamConnected>(OnSteamConnected);
		eventListener.Subscribe<PlayerAuthenticationPhaseChanged>(OnPlayerAuthenticationPhaseChanged);
		eventListener.Subscribe<ServerAuthenticationPhaseChanged>(OnServerAuthenticationPhaseChanged);
	}

	public static void Dispose()
	{
		Disconnect();
		if (transport != null)
		{
			DetachTransport(transport);
		}
		transport = null;
		ForgetAwaitedRequests();
		heldQueries.Clear();
		ForgetRecentAnswers();
		eventListener.Dispose();
	}

	public static void Connect()
	{
		if (!IsConnected)
		{
			transport.Connect();
		}
	}

	public static void Disconnect()
	{
		transport?.Disconnect();
	}

	public static void Send(BackendRequest request)
	{
		if (!TryAnswerFromRecent(request))
		{
			if (CanSend(request.Identity, out var reason))
			{
				Transmit(request);
			}
			else if (request.IsQuery)
			{
				Hold(request);
			}
			else
			{
				Drop(request, reason);
			}
		}
	}

	public static void ForgetRecentAnswers()
	{
		recentAnswers.Clear();
	}

	public static void ForgetRecentAnswers<TQuery>() where TQuery : BackendRequest
	{
		recentAnswers.Remove(typeof(TQuery));
	}

	private static bool TryAnswerFromRecent(BackendRequest request)
	{
		if (!request.ReusesRecentAnswer || !recentAnswers.TryGetValue(request.GetType(), out var value) || !value.TryGet(GetQueryKey(request), out var value2))
		{
			return false;
		}
		Logger.Info("Answered query " + request.MessageName + " with a recent answer");
		Raise(value2, request.RaiseResponse);
		return true;
	}

	private static void RememberAnswer(BackendRequest request, InMessage answer)
	{
		if (request.ReusesRecentAnswer && answer.GetData<EmptyResponse>().success)
		{
			if (!recentAnswers.TryGetValue(request.GetType(), out var value))
			{
				value = new ExpiringCache<string, InMessage>();
				recentAnswers[request.GetType()] = value;
			}
			value.Set(GetQueryKey(request), answer, BackendTimings.Current.DataMaxAgeSeconds);
		}
	}

	private static bool CanSend(BackendIdentity identity, out string reason)
	{
		if (!IsConnected)
		{
			reason = "Not connected to the backend";
		}
		else if (identity == BackendIdentity.Player && !IsAuthenticated(GlobalStateManager.PlayerState.AuthenticationPhase))
		{
			reason = "Not logged in to the backend";
		}
		else if (identity == BackendIdentity.Server && !IsAuthenticated(GlobalStateManager.ServerState.AuthenticationPhase))
		{
			reason = "The server is not registered with the backend";
		}
		else
		{
			reason = null;
		}
		return reason == null;
	}

	private static bool IsAuthenticated(AuthenticationPhase authenticationPhase)
	{
		return authenticationPhase == AuthenticationPhase.Authenticated;
	}

	private static void Transmit(BackendRequest request)
	{
		JsonElement value = JsonSerializer.SerializeToElement((object)request, JsonOptions);
		bool flag = !value.EnumerateObject().Any();
		string text = (flag ? "null" : value.GetRawText());
		if (request.HasResponse)
		{
			Logger.Info("Sending request message " + request.MessageName + " (" + text + ")");
			awaitedRequestDeadlines[request] = (request.CanTimeOut ? TimeManager.Delay(BackendTimings.Current.RequestTimeoutSeconds, delegate
			{
				TimeOut(request);
			}, Clock.Real) : null);
		}
		else
		{
			Logger.Info("Sending message " + request.MessageName + " (" + text + ")");
		}
		transport.Send(request, flag ? ((JsonElement?)null) : new JsonElement?(value));
		TriggerOnMainThread(new BackendMessageSent(request.MessageName));
	}

	private static void Hold(BackendRequest query)
	{
		if (heldQueries.Any((BackendRequest heldQuery) => IsSameQuery(heldQuery, query)))
		{
			Logger.Info("Merged query " + query.MessageName + " into an identical held one");
			return;
		}
		Logger.Info("Holding query " + query.MessageName + " until the backend can answer it");
		heldQueries.Add(query);
	}

	private static bool IsSameQuery(BackendRequest query, BackendRequest otherQuery)
	{
		if (query.MessageName == otherQuery.MessageName)
		{
			return GetQueryKey(query) == GetQueryKey(otherQuery);
		}
		return false;
	}

	private static string GetQueryKey(BackendRequest query)
	{
		return JsonSerializer.Serialize((object)query, JsonOptions);
	}

	private static void SendHeldQueries()
	{
		foreach (BackendRequest item in heldQueries.Where((BackendRequest query) => CanSend(query.Identity, out var _)).ToList())
		{
			heldQueries.Remove(item);
			Transmit(item);
		}
	}

	private static void Drop(BackendRequest request, string reason)
	{
		Logger.Info("Dropped message " + request.MessageName + ": " + reason);
		if (request.HasResponse)
		{
			MainThreadDispatcher.Enqueue(delegate
			{
				request.RaiseUnanswered(reason);
			});
		}
	}

	private static void TimeOut(BackendRequest request)
	{
		MainThreadDispatcher.Enqueue(delegate
		{
			if (awaitedRequestDeadlines.Remove(request))
			{
				Logger.Warning("The backend did not answer request message " + request.MessageName + " in time");
				request.RaiseUnanswered("The backend did not answer in time");
			}
		});
	}

	private static void ReleaseAwaitedRequests()
	{
		foreach (BackendRequest item in ForgetAwaitedRequests())
		{
			if (item.IsQuery)
			{
				Hold(item);
				continue;
			}
			Logger.Info("Request message " + item.MessageName + " lost its answer to the disconnect");
			item.RaiseUnanswered("Lost connection to the backend");
		}
	}

	private static List<BackendRequest> ForgetAwaitedRequests()
	{
		List<BackendRequest> result = awaitedRequestDeadlines.Keys.ToList();
		foreach (Tween value in awaitedRequestDeadlines.Values)
		{
			value?.Kill();
		}
		awaitedRequestDeadlines.Clear();
		return result;
	}

	private static void Resolve(BackendRequest request, InMessage response)
	{
		if (!awaitedRequestDeadlines.Remove(request, out var value))
		{
			Logger.Warning("Ignored a late response to message " + request.MessageName);
			return;
		}
		value?.Kill();
		Raise(response, request.RaiseResponse);
		RememberAnswer(request, response);
	}

	private static void AttachTransport(IBackendTransport backendTransport)
	{
		backendTransport.Connecting += OnTransportConnecting;
		backendTransport.Connected += OnTransportConnected;
		backendTransport.Reconnecting += OnTransportReconnecting;
		backendTransport.Disconnected += OnTransportDisconnected;
		backendTransport.MessageReceived += OnTransportMessageReceived;
		backendTransport.ResponseReceived += OnTransportResponseReceived;
	}

	private static void DetachTransport(IBackendTransport backendTransport)
	{
		backendTransport.Connecting -= OnTransportConnecting;
		backendTransport.Connected -= OnTransportConnected;
		backendTransport.Reconnecting -= OnTransportReconnecting;
		backendTransport.Disconnected -= OnTransportDisconnected;
		backendTransport.MessageReceived -= OnTransportMessageReceived;
		backendTransport.ResponseReceived -= OnTransportResponseReceived;
	}

	private static void OnTransportConnecting(string target)
	{
		TransitionOnMainThread(BackendConnectionPhase.Connecting, new BackendConnecting(target));
	}

	private static void OnTransportConnected()
	{
		MainThreadDispatcher.Enqueue(delegate
		{
			Transition(BackendConnectionPhase.Connected, default(BackendConnected));
			SendHeldQueries();
		});
	}

	private static void OnTransportReconnecting(int attempt, int delayMilliseconds)
	{
		TransitionOnMainThread(BackendConnectionPhase.Reconnecting, new BackendReconnecting(attempt, delayMilliseconds));
	}

	private static void OnTransportDisconnected(string reason)
	{
		MainThreadDispatcher.Enqueue(delegate
		{
			ForgetRecentAnswers();
			Transition(BackendConnectionPhase.Disconnected, new BackendDisconnected(reason));
			ReleaseAwaitedRequests();
		});
	}

	private static void OnTransportMessageReceived(InMessage message)
	{
		Logger.Info($"Received message {message.MessageName} ({message})");
		MainThreadDispatcher.Enqueue(delegate
		{
			Raise(message, BackendMessageRouter.Raise);
		});
	}

	private static void OnTransportResponseReceived(BackendRequest request, InMessage message)
	{
		Logger.Info($"Received response to message {request.MessageName} ({message})");
		MainThreadDispatcher.Enqueue(delegate
		{
			Resolve(request, message);
		});
	}

	private static void Raise(InMessage message, Action<InMessage> raise)
	{
		try
		{
			raise(message);
		}
		catch (Exception exception)
		{
			Logger.Exception($"Failed to handle message {message.MessageName} ({message})", exception);
		}
	}

	private static void TriggerOnMainThread<T>(T message)
	{
		MainThreadDispatcher.Enqueue(delegate
		{
			EventManager.Trigger(message);
		});
	}

	private static void TransitionOnMainThread<T>(BackendConnectionPhase phase, T message)
	{
		MainThreadDispatcher.Enqueue(delegate
		{
			Transition(phase, message);
		});
	}

	private static void Transition<T>(BackendConnectionPhase phase, T message)
	{
		GlobalStateManager.BackendConnectionPhase = phase;
		EventManager.Trigger(message);
	}

	private static void OnSteamConnected(SteamConnected message)
	{
		Connect();
	}

	private static void OnPlayerAuthenticationPhaseChanged(PlayerAuthenticationPhaseChanged message)
	{
		SendHeldQueries();
	}

	private static void OnServerAuthenticationPhaseChanged(ServerAuthenticationPhaseChanged message)
	{
		SendHeldQueries();
	}
}
