using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements;

namespace UI;

[UxmlElement]
public class Mod : VisualElement
{
	[Serializable]
	[CompilerGenerated]
	public new class UxmlSerializedData : VisualElement.UxmlSerializedData
	{
		[SerializeField]
		private string Description;

		[SerializeField]
		private StyleBackground PreviewTexture;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags Description_UxmlAttributeFlags;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags PreviewTexture_UxmlAttributeFlags;

		[RegisterUxmlCache]
		[Conditional("UNITY_EDITOR")]
		public new static void Register()
		{
			UxmlDescriptionCache.RegisterType(typeof(UxmlSerializedData), new UxmlAttributeNames[2]
			{
				new UxmlAttributeNames("Description", "description", null),
				new UxmlAttributeNames("PreviewTexture", "preview-texture", null)
			});
		}

		public override object CreateInstance()
		{
			return new Mod();
		}

		public override void Deserialize(object obj)
		{
			base.Deserialize(obj);
			Mod mod = (Mod)obj;
			if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(Description_UxmlAttributeFlags))
			{
				mod.Description = Description;
			}
			if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(PreviewTexture_UxmlAttributeFlags))
			{
				mod.PreviewTexture = PreviewTexture;
			}
		}
	}

	private string description;

	private StyleBackground previewTexture;

	private bool hasFiles = true;

	private bool isCompatible = true;

	private bool isEnabled;

	private string enableError;

	private bool canToggle = true;

	private VisualElement previewVisualElement;

	private Label descriptionLabel;

	private Label statusLabel;

	private Label errorLabel;

	private VisualElement warningIcon;

	private Toggle toggle;

	private ModPreview modPreview;

	[UxmlAttribute]
	public string Description
	{
		get
		{
			return description;
		}
		set
		{
			if (!(description == value))
			{
				description = value;
				Update();
			}
		}
	}

	[UxmlAttribute]
	public StyleBackground PreviewTexture
	{
		get
		{
			return previewTexture;
		}
		set
		{
			if (!(previewTexture == value))
			{
				previewTexture = value;
				Update();
			}
		}
	}

	public bool HasFiles
	{
		get
		{
			return hasFiles;
		}
		set
		{
			if (hasFiles != value)
			{
				hasFiles = value;
				Refresh();
			}
		}
	}

	public bool IsCompatible
	{
		get
		{
			return isCompatible;
		}
		set
		{
			if (isCompatible != value)
			{
				isCompatible = value;
				Refresh();
			}
		}
	}

	public bool IsEnabled
	{
		get
		{
			return isEnabled;
		}
		set
		{
			if (isEnabled != value)
			{
				isEnabled = value;
				Refresh();
			}
		}
	}

	public string EnableError
	{
		get
		{
			return enableError;
		}
		set
		{
			if (!(enableError == value))
			{
				enableError = value;
				Refresh();
				if (enableError == null)
				{
					HideErrorTooltip();
				}
			}
		}
	}

	public bool CanToggle
	{
		get
		{
			return canToggle;
		}
		set
		{
			if (canToggle != value)
			{
				canToggle = value;
				Refresh();
			}
		}
	}

	public event Action<bool> ToggleChanged;

	public event Action LinkClicked;

	public Mod()
	{
		RegisterCallback<AttachToPanelEvent>(OnAttachToPanel);
		RegisterCallback<DetachFromPanelEvent>(OnDetachFromPanel);
	}

	private void OnAttachToPanel(AttachToPanelEvent e)
	{
		descriptionLabel = this.Query<Label>("DescriptionLabel");
		previewVisualElement = this.Query<VisualElement>("Preview");
		statusLabel = this.Query<Label>("Status");
		errorLabel = this.Query<Label>("ErrorLabel");
		errorLabel.RegisterCallback<PointerEnterEvent>(OnErrorLabelPointerEnter);
		errorLabel.RegisterCallback<PointerLeaveEvent>(OnErrorLabelPointerLeave);
		warningIcon = this.Query<VisualElement>("WarningIcon");
		toggle = this.Query<Toggle>();
		toggle.RegisterValueChangedCallback(OnToggleValueChanged);
		modPreview = this.Q("ModPreviewContainer").Q<ModPreview>();
		modPreview.Clicked += OnModPreviewClicked;
		Update();
		Refresh();
	}

	private void OnDetachFromPanel(DetachFromPanelEvent e)
	{
		if (toggle != null)
		{
			toggle.UnregisterValueChangedCallback(OnToggleValueChanged);
		}
		if (modPreview != null)
		{
			modPreview.Clicked -= OnModPreviewClicked;
		}
		if (errorLabel != null)
		{
			errorLabel.UnregisterCallback<PointerEnterEvent>(OnErrorLabelPointerEnter);
			errorLabel.UnregisterCallback<PointerLeaveEvent>(OnErrorLabelPointerLeave);
			HideErrorTooltip();
		}
	}

	private void Update()
	{
		if (descriptionLabel != null)
		{
			descriptionLabel.text = Description;
		}
		if (previewVisualElement != null)
		{
			previewVisualElement.style.backgroundImage = PreviewTexture;
		}
	}

	private void Refresh()
	{
		if (toggle != null)
		{
			toggle.SetValueWithoutNotify(isEnabled);
			toggle.SetEnabled(canToggle);
			bool flag = enableError != null;
			bool flag2 = canToggle && !isEnabled;
			bool enable = !hasFiles || (flag2 && isCompatible);
			toggle.label = (flag ? "FAILED" : (isEnabled ? "ENABLED" : "DISABLED"));
			toggle.EnableInClassList("enabled", isEnabled && !flag);
			toggle.EnableInClassList("failed", flag);
			EnableInClassList("disabled", enable);
			if (statusLabel != null)
			{
				UIUtils.SetShown(statusLabel, !hasFiles);
			}
			if (errorLabel != null)
			{
				errorLabel.text = (flag ? ("FAILED TO LOAD: " + enableError) : string.Empty);
				UIUtils.SetShown(errorLabel, flag);
			}
			if (warningIcon != null)
			{
				UIUtils.SetShown(warningIcon, hasFiles && (flag || !isCompatible));
			}
		}
	}

	private void HideErrorTooltip()
	{
		if (errorLabel != null)
		{
			EventManager.Trigger(new TooltipHideRequested(errorLabel));
		}
	}

	private void OnToggleValueChanged(ChangeEvent<bool> e)
	{
		isEnabled = e.newValue;
		Refresh();
		this.ToggleChanged?.Invoke(e.newValue);
	}

	private void OnModPreviewClicked()
	{
		this.LinkClicked?.Invoke();
	}

	private void OnErrorLabelPointerEnter(PointerEnterEvent e)
	{
		if (enableError != null)
		{
			EventManager.Trigger(new TooltipShowRequested(errorLabel, enableError, Array.Empty<TooltipOption>(), null));
		}
	}

	private void OnErrorLabelPointerLeave(PointerLeaveEvent e)
	{
		HideErrorTooltip();
	}
}
