using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using DG.Tweening;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.UIElements;

public class UIChat : UIView
{
	private sealed class ChatMessageReferenceComparer : IEqualityComparer<ChatMessage>
	{
		[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
		public static readonly ChatMessageReferenceComparer Instance = new ChatMessageReferenceComparer();

		public bool Equals(ChatMessage a, ChatMessage b)
		{
			return a == b;
		}

		public int GetHashCode(ChatMessage chatMessage)
		{
			return RuntimeHelpers.GetHashCode(chatMessage);
		}
	}

	private const float ChatMessageMinHeight = 33f;

	[Header("References")]
	[SerializeField]
	private VisualTreeAsset messageAsset;

	[SerializeField]
	private VisualTreeAsset quickChatMessageAsset;

	private bool isTeamChat;

	private VisualElement chat;

	private VisualElement quickChat;

	private ScrollView scrollView;

	private VisualElement messages;

	private Label inputPrefix;

	private TextField textField;

	private string pendingOpenCharacter;

	private Label quickChatCategoryLabel;

	private VisualElement quickChatMessages;

	private KeyedElementList<int> quickChatRows;

	private readonly List<int> quickChatIndices = new List<int>();

	private KeyedElementList<ChatMessage, UIChatMessage> chatMessageRows;

	private bool autoScroll = true;

	private bool isScrolling;

	private Tween smoothScrollTween;

	private bool IsAvailable
	{
		get
		{
			if (GlobalStateManager.UIPhase != UIPhase.None)
			{
				return !GlobalStateManager.Server.IsTutorial;
			}
			return false;
		}
	}

	protected override bool ShouldBeVisible
	{
		get
		{
			if (IsAvailable)
			{
				if (!SettingsManager.ShowGameUserInterface)
				{
					return base.IsFocused;
				}
				return true;
			}
			return false;
		}
	}

	protected override void Initialize()
	{
		DisposeChatMessageRows();
		chat = base.View.Query<VisualElement>("Chat");
		quickChat = base.View.Query<VisualElement>("QuickChat");
		scrollView = chat.Query<ScrollView>();
		messages = scrollView.Query<VisualElement>("Messages");
		inputPrefix = chat.Query<Label>("InputPrefix");
		textField = chat.Query<TextField>();
		quickChatCategoryLabel = quickChat.Query<Label>();
		quickChatMessages = quickChat.Query<VisualElement>("Messages");
		quickChatMessages.Clear();
		textField.RegisterCallback<NavigationSubmitEvent>(delegate
		{
			SubmitMessage();
		}, TrickleDown.TrickleDown);
		textField.RegisterCallback<NavigationCancelEvent>(delegate
		{
			StopInput();
		}, TrickleDown.TrickleDown);
		chat.RegisterCallback(delegate(FocusOutEvent e)
		{
			if (!UIUtils.GetVisualElementChildren(chat, recursive: true).Contains(e.relatedTarget))
			{
				StopInput();
			}
		}, TrickleDown.TrickleDown);
		scrollView.verticalScroller.valueChanged += delegate(float value)
		{
			if (!isScrolling)
			{
				autoScroll = scrollView.verticalScroller.highValue - value <= 1f;
			}
		};
		UIUtils.GetVisualElementChildren(chat, recursive: true).ForEach(delegate(VisualElement visualElement)
		{
			visualElement.focusable = true;
		});
		chatMessageRows = new KeyedElementList<ChatMessage, UIChatMessage>(messages, CreateChatMessageRow, (UIChatMessage row) => row.VisualElement, UpdateChatMessageRow, RemoveChatMessageRow, insertAtBack: false, ChatMessageReferenceComparer.Instance);
		quickChatRows = new KeyedElementList<int>(quickChatMessages, CreateQuickChatRow, UpdateQuickChatRow);
		ResetChatMessages();
		StopInput();
	}

	protected override void HandleShown()
	{
		base.HandleShown();
		if (base.IsFocused)
		{
			textField.schedule.Execute(FocusTextField);
		}
	}

	protected override void HandleHidden()
	{
		base.HandleHidden();
		StopInput();
	}

	private void FocusTextField()
	{
		if (base.IsFocused)
		{
			textField.Focus();
		}
	}

	protected internal override bool HandleCancel()
	{
		if (base.IsFocused)
		{
			StopInput();
			return true;
		}
		if (GlobalStateManager.UIPhase == UIPhase.Playing && ChatRegistry.OpenQuickChatCategory.HasValue)
		{
			EventManager.Trigger<QuickChatCancelRequested>();
			return true;
		}
		return false;
	}

	private void StartInput(bool isTeamChat, string openCharacter)
	{
		base.IsFocused = true;
		this.isTeamChat = isTeamChat;
		ShowTextField();
		SwallowOpenCharacter(openCharacter);
		foreach (KeyValuePair<ChatMessage, UIChatMessage> chatMessageRow in chatMessageRows)
		{
			chatMessageRow.Value.Focus();
		}
	}

	private void StopInput()
	{
		base.IsFocused = false;
		isTeamChat = false;
		HideTextField();
		foreach (KeyValuePair<ChatMessage, UIChatMessage> chatMessageRow in chatMessageRows)
		{
			chatMessageRow.Value.Blur();
		}
	}

	private void ShowTextField()
	{
		scrollView.verticalScrollerVisibility = ScrollerVisibility.AlwaysVisible;
		UIUtils.SetShown(inputPrefix, isTeamChat);
		textField.style.opacity = 1f;
		textField.pickingMode = PickingMode.Position;
		textField.value = string.Empty;
		textField.Focus();
	}

	private void HideTextField()
	{
		scrollView.verticalScrollerVisibility = ScrollerVisibility.Hidden;
		UIUtils.SetShown(inputPrefix, isShown: false);
		textField.style.opacity = 0f;
		textField.pickingMode = PickingMode.Ignore;
		textField.value = string.Empty;
		textField.Blur();
		textField.UnregisterCallback<ChangeEvent<string>>(OnTextFieldFirstChange);
		pendingOpenCharacter = null;
	}

	private void SwallowOpenCharacter(string openCharacter)
	{
		if (!string.IsNullOrEmpty(openCharacter))
		{
			pendingOpenCharacter = openCharacter;
			textField.RegisterCallback<ChangeEvent<string>>(OnTextFieldFirstChange);
		}
	}

	private void OnTextFieldFirstChange(ChangeEvent<string> e)
	{
		textField.UnregisterCallback<ChangeEvent<string>>(OnTextFieldFirstChange);
		if (string.Equals(e.newValue, pendingOpenCharacter, StringComparison.OrdinalIgnoreCase))
		{
			textField.SetValueWithoutNotify(string.Empty);
		}
		pendingOpenCharacter = null;
	}

	private VisualElement CreateQuickChatRow(int index)
	{
		return quickChatMessageAsset.Instantiate();
	}

	private void UpdateQuickChatRow(int index, VisualElement row)
	{
		row.Q<Label>().text = $"{index + 1}. {ChatRegistry.OpenQuickChats[index].Content}";
	}

	private void RenderQuickChat()
	{
		QuickChatCategory? openQuickChatCategory = ChatRegistry.OpenQuickChatCategory;
		UIUtils.SetShown(quickChat, openQuickChatCategory.HasValue);
		quickChatCategoryLabel.text = (openQuickChatCategory.HasValue ? openQuickChatCategory.Value.ToString().ToUpper() : string.Empty);
		quickChatIndices.Clear();
		for (int i = 0; i < ChatRegistry.OpenQuickChats.Count; i++)
		{
			quickChatIndices.Add(i);
		}
		quickChatRows.Reconcile(quickChatIndices);
	}

	private void PinLabelHeight(Label label)
	{
		float width = label.contentRect.width;
		if (!(width <= 1f))
		{
			float num = label.MeasureTextSize(label.text, width, VisualElement.MeasureMode.Exactly, 0f, VisualElement.MeasureMode.Undefined).y + label.resolvedStyle.paddingTop + label.resolvedStyle.paddingBottom;
			if (!(num <= 33f) && !Mathf.Approximately(label.resolvedStyle.height, num))
			{
				label.style.height = num;
			}
		}
	}

	private void RefreshContentAndScroll()
	{
		if (messages.childCount == 0)
		{
			messages.style.height = StyleKeyword.Null;
			return;
		}
		float num = 0f;
		for (int i = 0; i < messages.childCount; i++)
		{
			num += messages[i].resolvedStyle.height;
		}
		if (float.IsNaN(num))
		{
			return;
		}
		if (!autoScroll)
		{
			if (!Mathf.Approximately(messages.resolvedStyle.height, num))
			{
				messages.style.height = num;
			}
			return;
		}
		isScrolling = true;
		if (!Mathf.Approximately(messages.resolvedStyle.height, num))
		{
			messages.style.height = num;
		}
		float num2 = Mathf.Max(0f, num - scrollView.contentViewport.resolvedStyle.height);
		scrollView.verticalScroller.highValue = num2;
		Vector2 endValue = new Vector2(scrollView.scrollOffset.x, num2);
		smoothScrollTween?.Kill();
		smoothScrollTween = DOTween.To(() => scrollView.scrollOffset, delegate(Vector2 x)
		{
			scrollView.scrollOffset = x;
		}, endValue, 0.2f).OnComplete(delegate
		{
			isScrolling = false;
		}).SetEase(Ease.Linear)
			.SetClock(Clock.App);
	}

	private void SubmitMessage()
	{
		EventManager.Trigger(new ChatMessageSendRequested(textField.value, isTeamChat));
		StopInput();
	}

	private UIChatMessage CreateChatMessageRow(ChatMessage chatMessage)
	{
		VisualElement visualElement = messageAsset.Instantiate();
		visualElement.focusable = true;
		Label label = visualElement.Query<Label>();
		label.focusable = true;
		label.RegisterCallback<GeometryChangedEvent>(OnRowGeometryChanged);
		return new UIChatMessage(chatMessage, visualElement)
		{
			Content = ParseChatContent(chatMessage.Content.ToString(), chatMessage.IsSystem)
		};
		void OnRowGeometryChanged(GeometryChangedEvent e)
		{
			PinLabelHeight(label);
			RefreshContentAndScroll();
		}
	}

	private void UpdateChatMessageRow(ChatMessage chatMessage, UIChatMessage uiChatMessage)
	{
		Label label = uiChatMessage.VisualElement.Query<Label>();
		string chatMessagePrefix = GetChatMessagePrefix(chatMessage);
		string text = (chatMessage.IsSystem ? PlayerUtils.ResolvePlayerTags(uiChatMessage.Content) : uiChatMessage.Content);
		label.text = chatMessagePrefix + text;
		UIUtils.SetShown(label, text.Length > 0);
	}

	private void RemoveChatMessageRow(ChatMessage chatMessage, UIChatMessage uiChatMessage)
	{
		float height = uiChatMessage.VisualElement.resolvedStyle.height;
		uiChatMessage.Dispose();
		HoldReadingPositionAfterTopRowRemoved(height);
		scrollView.schedule.Execute(RefreshContentAndScroll);
	}

	private void HoldReadingPositionAfterTopRowRemoved(float removedHeight)
	{
		if (!autoScroll)
		{
			scrollView.scrollOffset = new Vector2(scrollView.scrollOffset.x, Mathf.Max(0f, scrollView.scrollOffset.y - removedHeight));
		}
	}

	private void DisposeChatMessageRows()
	{
		if (chatMessageRows == null)
		{
			return;
		}
		foreach (KeyValuePair<ChatMessage, UIChatMessage> chatMessageRow in chatMessageRows)
		{
			chatMessageRow.Value.Dispose();
		}
	}

	private void ResetChatMessages()
	{
		messages.Clear();
		smoothScrollTween?.Kill();
		autoScroll = true;
		isScrolling = false;
	}

	private void RenderChatMessages()
	{
		chatMessageRows.Reconcile(ChatRegistry.ChatMessages);
		if (chatMessageRows.Count == 0)
		{
			autoScroll = true;
		}
	}

	private void SetOpacity(float opacity)
	{
		chat.style.opacity = new StyleFloat(opacity);
	}

	private void SetScale(float scale)
	{
		chat.style.scale = new StyleScale(new Scale(new Vector2(scale, scale)));
	}

	private string GetChatMessagePrefix(ChatMessage chatMessage)
	{
		string text = string.Empty;
		if (!chatMessage.IsSystem)
		{
			if (chatMessage.IsTeamChat)
			{
				text += "[TEAM] ";
			}
			string text2 = PlayerUtils.WrapInTeamColor(PlayerUtils.GetDisplayName(chatMessage.SteamID.ToString(), chatMessage.Number, chatMessage.Username.ToString()), chatMessage.Team.Value);
			text = text + text2 + ": ";
		}
		return text;
	}

	private string ParseChatContent(string content, bool isSystem)
	{
		if (isSystem)
		{
			Units units = SettingsManager.Units;
			content = Regex.Replace(content, "<united>([^<]+)</united>", delegate(Match match)
			{
				string value = match.Groups[1].Value;
				float result;
				return float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out result) ? ((units == Units.Metric) ? SettingsUtils.GameUnitsToMetric(result) : SettingsUtils.GameUnitsToImperial(result)).ToString("F1", CultureInfo.InvariantCulture) : value;
			});
			content = Regex.Replace(content, "&units", (units == Units.Metric) ? "KPH" : "MPH");
		}
		else
		{
			bool filterChatProfanity = SettingsManager.FilterChatProfanity;
			content = StringUtils.FilterStringSpecialCharacters(content, ChatConstants.CHAT_WHITELIST, filterChatProfanity ? ChatConstants.CHAT_BLACKLIST : null);
			if (filterChatProfanity)
			{
				content = ProfanityUtils.CensorProfanity(content);
			}
			content = StringUtils.EscapeRichText(content);
		}
		return content;
	}

	public override void Awake()
	{
		base.Awake();
		Subscribe<ChatMessageAdded>(OnChatMessageAdded);
		Subscribe<ChatMessageRemoved>(OnChatMessageRemoved);
		Subscribe<ChatMessagesCleared>(OnChatMessagesCleared);
		Subscribe<QuickChatEnabled>(OnQuickChatEnabled);
		Subscribe<QuickChatDisabled>(OnQuickChatDisabled);
		Subscribe<ChatOpacityChanged>(OnChatOpacityChanged);
		Subscribe<ChatScaleChanged>(OnChatScaleChanged);
		Subscribe<HideMyIdentityChanged>(OnHideMyIdentityChanged);
		Subscribe<HideOthersIdentityChanged>(OnHideOthersIdentityChanged);
		Subscribe<ClientStopped>(OnClientStopped);
		Subscribe<ChatInputRequested>(OnChatInputRequested);
	}

	private void OnChatMessageAdded(ChatMessageAdded message)
	{
		MarkDirty();
		EventManager.Trigger(new UISoundPlayRequested(UISound.Notification));
	}

	private void OnChatMessageRemoved(ChatMessageRemoved message)
	{
		MarkDirty();
	}

	private void OnChatMessagesCleared(ChatMessagesCleared message)
	{
		MarkDirty();
	}

	private void OnChatInputRequested(ChatInputRequested message)
	{
		if (IsAvailable)
		{
			StartInput(message.IsTeamChat, message.OpenCharacter);
		}
	}

	private void OnQuickChatEnabled(QuickChatEnabled message)
	{
		MarkDirty();
	}

	private void OnQuickChatDisabled(QuickChatDisabled message)
	{
		MarkDirty();
	}

	private void OnChatOpacityChanged(ChatOpacityChanged message)
	{
		MarkDirty();
	}

	private void OnChatScaleChanged(ChatScaleChanged message)
	{
		MarkDirty();
	}

	private void OnHideMyIdentityChanged(HideMyIdentityChanged message)
	{
		MarkDirty();
	}

	private void OnHideOthersIdentityChanged(HideOthersIdentityChanged message)
	{
		MarkDirty();
	}

	private void OnClientStopped(ClientStopped message)
	{
		MarkDirty();
	}

	protected override void Render()
	{
		SetOpacity(SettingsManager.ChatOpacity);
		SetScale(SettingsManager.ChatScale);
		RenderChatMessages();
		RenderQuickChat();
	}
}
