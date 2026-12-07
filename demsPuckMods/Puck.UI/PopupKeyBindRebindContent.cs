using System.Linq;
using UI;
using UnityEngine;
using UnityEngine.UIElements;

public class PopupKeyBindRebindContent : BasePopupContent
{
	private const string KeyPrompt = "Press a key";

	private const string CombinationPrompt = "Press a key or a key combination";

	private const string ReleasePrompt = "Release to confirm";

	private const string ReleaseOrAddPrompt = "Release to confirm, or add another key";

	private const string ChangePrompt = "Press another key to change it";

	private readonly EventListener eventListener = new EventListener();

	private Label promptLabel;

	private ControlText keysText;

	private VisualElement confirmBar;

	private VisualElement confirmBarFill;

	private IVisualElementScheduledItem confirmBarUpdate;

	private static KeyBindRebindState State => GlobalStateManager.KeyBindRebindState;

	public PopupKeyBindRebindContent(VisualTreeAsset asset)
		: base(asset)
	{
	}

	public override void Initialize()
	{
		base.Initialize();
		promptLabel = base.VisualElement.Q<Label>("PromptLabel");
		keysText = base.VisualElement.Q<ControlText>("KeysText");
		confirmBar = base.VisualElement.Q("ConfirmBar");
		confirmBarFill = confirmBar.Q("ConfirmBarFill");
		confirmBarUpdate = confirmBarFill.schedule.Execute(UpdateConfirmBar).Every(0L);
		eventListener.Subscribe<KeyBindRebindStateChanged>(OnKeyBindRebindStateChanged);
		Update();
	}

	public override void Dispose()
	{
		base.Dispose();
		confirmBarUpdate.Pause();
		eventListener.Dispose();
	}

	internal override void Update()
	{
		base.Update();
		bool isShown = !string.IsNullOrEmpty(State.Path);
		promptLabel.text = GetPrompt();
		keysText.Text = ControlText.FormatControls(new string[2] { State.ModifierPath, State.Path }.Where((string path) => !string.IsNullOrEmpty(path)));
		UIUtils.SetShown(keysText, isShown);
		UIUtils.SetShown(confirmBar, isShown);
		UpdateConfirmBar();
	}

	private void UpdateConfirmBar()
	{
		float x = ((State.Phase == KeyBindRebindPhase.Confirming) ? Mathf.Clamp01((float)(State.ConfirmsAt - TimeManager.AppTime) / 1f) : 1f);
		confirmBarFill.style.scale = new Scale(new Vector2(x, 1f));
	}

	private static string GetPrompt()
	{
		if (State.Phase == KeyBindRebindPhase.Confirming)
		{
			return "Press another key to change it";
		}
		if (string.IsNullOrEmpty(State.Path))
		{
			if (!State.IsComposite)
			{
				return "Press a key";
			}
			return "Press a key or a key combination";
		}
		if (!State.IsComposite || !string.IsNullOrEmpty(State.ModifierPath))
		{
			return "Release to confirm";
		}
		return "Release to confirm, or add another key";
	}

	private void OnKeyBindRebindStateChanged(KeyBindRebindStateChanged message)
	{
		Update();
	}
}
