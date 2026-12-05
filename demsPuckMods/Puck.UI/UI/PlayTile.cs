using System;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements;

namespace UI;

[UxmlElement]
public class PlayTile : VisualElement
{
	[Serializable]
	[CompilerGenerated]
	public new class UxmlSerializedData : VisualElement.UxmlSerializedData
	{
		[SerializeField]
		private string Text;

		[SerializeField]
		private string Subtitle;

		[SerializeField]
		private string Description;

		[SerializeField]
		private string LockedText;

		[SerializeField]
		private bool Locked;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags Text_UxmlAttributeFlags;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags Subtitle_UxmlAttributeFlags;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags Description_UxmlAttributeFlags;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags LockedText_UxmlAttributeFlags;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags Locked_UxmlAttributeFlags;

		[RegisterUxmlCache]
		[Conditional("UNITY_EDITOR")]
		public new static void Register()
		{
			UxmlDescriptionCache.RegisterType(typeof(UxmlSerializedData), new UxmlAttributeNames[5]
			{
				new UxmlAttributeNames("Text", "text", null),
				new UxmlAttributeNames("Subtitle", "subtitle", null),
				new UxmlAttributeNames("Description", "description", null),
				new UxmlAttributeNames("Locked", "locked", null),
				new UxmlAttributeNames("LockedText", "locked-text", null)
			});
		}

		public override object CreateInstance()
		{
			return new PlayTile();
		}

		public override void Deserialize(object obj)
		{
			base.Deserialize(obj);
			PlayTile playTile = (PlayTile)obj;
			if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(Text_UxmlAttributeFlags))
			{
				playTile.Text = Text;
			}
			if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(Subtitle_UxmlAttributeFlags))
			{
				playTile.Subtitle = Subtitle;
			}
			if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(Description_UxmlAttributeFlags))
			{
				playTile.Description = Description;
			}
			if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(Locked_UxmlAttributeFlags))
			{
				playTile.Locked = Locked;
			}
			if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(LockedText_UxmlAttributeFlags))
			{
				playTile.LockedText = LockedText;
			}
		}
	}

	private readonly Label textLabel = new Label
	{
		name = "TextLabel",
		pickingMode = PickingMode.Ignore
	};

	private readonly Label subtitleLabel = new Label
	{
		name = "SubtitleLabel",
		pickingMode = PickingMode.Ignore
	};

	private readonly Label descriptionLabel = new Label
	{
		name = "DescriptionLabel",
		pickingMode = PickingMode.Ignore
	};

	private readonly VisualElement footer = new VisualElement
	{
		name = "Footer",
		pickingMode = PickingMode.Ignore
	};

	private readonly LockOverlay lockOverlay = new LockOverlay();

	private readonly IndexedElementList<StatBlock> statBlocks;

	private PlayTileStat[] stats = Array.Empty<PlayTileStat>();

	[UxmlAttribute]
	public string Text
	{
		get
		{
			return textLabel.text;
		}
		set
		{
			textLabel.text = value;
		}
	}

	[UxmlAttribute]
	public string Subtitle
	{
		get
		{
			return subtitleLabel.text;
		}
		set
		{
			subtitleLabel.text = value;
			UIUtils.SetShown(subtitleLabel, !string.IsNullOrEmpty(value));
		}
	}

	[UxmlAttribute]
	public string Description
	{
		get
		{
			return descriptionLabel.text;
		}
		set
		{
			descriptionLabel.text = value;
			UpdateFooter();
		}
	}

	[UxmlAttribute]
	public bool Locked
	{
		get
		{
			return LockOverlay.IsLocked(this);
		}
		set
		{
			LockOverlay.SetLocked(this, value);
		}
	}

	[UxmlAttribute]
	public string LockedText
	{
		get
		{
			return lockOverlay.Text;
		}
		set
		{
			lockOverlay.Text = value;
		}
	}

	public PlayTile()
	{
		VisualElement visualElement = new VisualElement
		{
			name = "Header",
			pickingMode = PickingMode.Ignore
		};
		visualElement.Add(new Gradient
		{
			name = "Fade"
		});
		visualElement.Add(textLabel);
		visualElement.Add(subtitleLabel);
		ChildClassifier childClassifier = new ChildClassifier
		{
			name = "Stats",
			pickingMode = PickingMode.Ignore
		};
		footer.Add(new Gradient
		{
			name = "Fade"
		});
		footer.Add(descriptionLabel);
		footer.Add(childClassifier);
		Add(visualElement);
		Add(footer);
		Add(lockOverlay);
		statBlocks = new IndexedElementList<StatBlock>(childClassifier, (int index) => new StatBlock(), (StatBlock block) => block, UpdateStatBlock);
		Subtitle = string.Empty;
		UpdateFooter();
	}

	public void SetStats(PlayTileStat[] newStats)
	{
		if (!Enumerable.SequenceEqual(newStats, stats))
		{
			stats = newStats;
			statBlocks.Reconcile(stats.Length);
			UpdateFooter();
		}
	}

	private void UpdateStatBlock(int index, StatBlock block)
	{
		block.Value = stats[index].Value;
		block.Caption = stats[index].Caption;
	}

	private void UpdateFooter()
	{
		UIUtils.SetShown(footer, !string.IsNullOrEmpty(Description) || stats.Length != 0);
	}
}
