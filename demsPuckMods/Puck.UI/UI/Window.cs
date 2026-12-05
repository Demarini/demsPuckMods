using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements;

namespace UI;

[UxmlElement]
public class Window : Panel
{
	[Serializable]
	[CompilerGenerated]
	public new class UxmlSerializedData : Panel.UxmlSerializedData
	{
		[SerializeField]
		private string Title;

		[SerializeField]
		private string Detail;

		[SerializeField]
		private StyleBackground HeaderIcon;

		[SerializeField]
		private WindowSurface Surface;

		[SerializeField]
		private WindowDensity Density;

		[SerializeField]
		private bool Closable;

		[SerializeField]
		private bool HeaderTint;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags Title_UxmlAttributeFlags;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags Detail_UxmlAttributeFlags;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags HeaderIcon_UxmlAttributeFlags;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags Surface_UxmlAttributeFlags;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags Density_UxmlAttributeFlags;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags Closable_UxmlAttributeFlags;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags HeaderTint_UxmlAttributeFlags;

		[RegisterUxmlCache]
		[Conditional("UNITY_EDITOR")]
		public new static void Register()
		{
			UxmlDescriptionCache.RegisterType(typeof(UxmlSerializedData), new UxmlAttributeNames[7]
			{
				new UxmlAttributeNames("Title", "title", null),
				new UxmlAttributeNames("Detail", "detail", null),
				new UxmlAttributeNames("HeaderIcon", "header-icon", null),
				new UxmlAttributeNames("Closable", "closable", null),
				new UxmlAttributeNames("HeaderTint", "header-tint", null),
				new UxmlAttributeNames("Surface", "surface", null),
				new UxmlAttributeNames("Density", "density", null)
			});
		}

		public override object CreateInstance()
		{
			return new Window();
		}

		public override void Deserialize(object obj)
		{
			base.Deserialize(obj);
			Window window = (Window)obj;
			if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(Title_UxmlAttributeFlags))
			{
				window.Title = Title;
			}
			if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(Detail_UxmlAttributeFlags))
			{
				window.Detail = Detail;
			}
			if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(HeaderIcon_UxmlAttributeFlags))
			{
				window.HeaderIcon = HeaderIcon;
			}
			if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(Closable_UxmlAttributeFlags))
			{
				window.Closable = Closable;
			}
			if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(HeaderTint_UxmlAttributeFlags))
			{
				window.HeaderTint = HeaderTint;
			}
			if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(Surface_UxmlAttributeFlags))
			{
				window.Surface = Surface;
			}
			if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(Density_UxmlAttributeFlags))
			{
				window.Density = Density;
			}
		}
	}

	private readonly ChildClassifier header = new ChildClassifier
	{
		name = "Header",
		pickingMode = PickingMode.Ignore
	};

	private readonly Icon headerIcon = new Icon
	{
		name = "HeaderIcon",
		pickingMode = PickingMode.Ignore
	};

	private readonly Label titleLabel = new Label
	{
		name = "TitleLabel",
		pickingMode = PickingMode.Ignore
	};

	private readonly Label detailLabel = new Label
	{
		name = "DetailLabel",
		pickingMode = PickingMode.Ignore
	};

	private readonly VisualElement closeButtonContainer = new VisualElement
	{
		name = "CloseIconButtonContainer",
		pickingMode = PickingMode.Ignore
	};

	private readonly IconButton closeButton = new IconButton
	{
		name = "CloseIconButton"
	};

	private bool closable;

	private WindowSurface surface;

	private WindowDensity density;

	[UxmlAttribute]
	public string Title
	{
		get
		{
			return titleLabel.text;
		}
		set
		{
			titleLabel.text = value;
			UpdateHeader();
		}
	}

	[UxmlAttribute]
	public string Detail
	{
		get
		{
			return detailLabel.text;
		}
		set
		{
			detailLabel.text = value;
			UpdateHeader();
		}
	}

	[UxmlAttribute]
	public StyleBackground HeaderIcon
	{
		get
		{
			return headerIcon.Texture;
		}
		set
		{
			headerIcon.Texture = value;
			UpdateHeader();
		}
	}

	[UxmlAttribute]
	public bool Closable
	{
		get
		{
			return closable;
		}
		set
		{
			closable = value;
			UpdateHeader();
		}
	}

	[UxmlAttribute]
	public bool HeaderTint
	{
		get
		{
			return ClassListContains("headerTint");
		}
		set
		{
			EnableInClassList("headerTint", value);
		}
	}

	[UxmlAttribute]
	public WindowSurface Surface
	{
		get
		{
			return surface;
		}
		set
		{
			surface = value;
			UpdateSurface();
		}
	}

	[UxmlAttribute]
	public WindowDensity Density
	{
		get
		{
			return density;
		}
		set
		{
			density = value;
			EnableInClassList("compact", density == WindowDensity.Compact);
		}
	}

	public event Action CloseClicked;

	public Window()
	{
		AddToClassList("window");
		closeButtonContainer.AddToClassList("danger");
		closeButton.Add(new VisualElement
		{
			name = "CloseIcon",
			pickingMode = PickingMode.Ignore
		});
		closeButton.clicked += OnCloseButtonClicked;
		closeButtonContainer.Add(closeButton);
		header.Add(headerIcon);
		header.Add(titleLabel);
		header.Add(detailLabel);
		header.Add(closeButtonContainer);
		Add(header);
		UpdateSurface();
		UpdateHeader();
	}

	private bool HasHeaderIcon()
	{
		return HeaderIcon.value != default(Background);
	}

	private void UpdateSurface()
	{
		EnableInClassList("opaque", Surface == WindowSurface.Opaque);
		base.BackdropBlur = Surface == WindowSurface.Blurred;
	}

	private void UpdateHeader()
	{
		bool flag = !string.IsNullOrEmpty(Title);
		bool flag2 = !string.IsNullOrEmpty(Detail);
		UIUtils.SetShown(headerIcon, HasHeaderIcon());
		UIUtils.SetShown(titleLabel, flag);
		UIUtils.SetShown(detailLabel, flag2);
		UIUtils.SetShown(closeButtonContainer, Closable);
		UIUtils.SetShown(header, flag || flag2 || HasHeaderIcon() || Closable);
	}

	private void OnCloseButtonClicked()
	{
		this.CloseClicked?.Invoke();
	}
}
