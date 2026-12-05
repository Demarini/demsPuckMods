using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements;

namespace UI;

[UxmlElement]
public class VideoClip : VisualElement
{
	[Serializable]
	[CompilerGenerated]
	public new class UxmlSerializedData : VisualElement.UxmlSerializedData
	{
		[SerializeField]
		private string Path;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags Path_UxmlAttributeFlags;

		[RegisterUxmlCache]
		[Conditional("UNITY_EDITOR")]
		public new static void Register()
		{
			UxmlDescriptionCache.RegisterType(typeof(UxmlSerializedData), new UxmlAttributeNames[1]
			{
				new UxmlAttributeNames("Path", "path", null)
			});
		}

		public override object CreateInstance()
		{
			return new VideoClip();
		}

		public override void Deserialize(object obj)
		{
			base.Deserialize(obj);
			VideoClip videoClip = (VideoClip)obj;
			if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(Path_UxmlAttributeFlags))
			{
				videoClip.Path = Path;
			}
		}
	}

	private string path;

	private StreamingVideoPlayer player;

	private RenderTexture texture;

	[UxmlAttribute]
	public string Path
	{
		get
		{
			return path;
		}
		set
		{
			if (!(path == value))
			{
				path = value;
				Play();
			}
		}
	}

	public bool IsPlaying => texture;

	public VideoClip()
	{
		AddToClassList("videoClip");
		base.pickingMode = PickingMode.Ignore;
		RegisterCallback<GeometryChangedEvent>(OnGeometryChanged);
		RegisterCallback<AttachToPanelEvent>(OnAttachToPanel);
		RegisterCallback<DetachFromPanelEvent>(OnDetachFromPanel);
	}

	private void Play()
	{
		Stop();
		if (base.panel != null && !string.IsNullOrEmpty(path))
		{
			player = VideoClipManager.Play(path, OnPrepared);
		}
	}

	private void Stop()
	{
		if (player != null)
		{
			VideoClipManager.Stop(player);
			player = null;
			texture = null;
			base.style.backgroundImage = StyleKeyword.Null;
		}
	}

	private void FitHeight()
	{
		if ((bool)texture)
		{
			float num = Mathf.Round(base.layout.width * (float)texture.height / (float)texture.width);
			if (!Mathf.Approximately(base.resolvedStyle.height, num))
			{
				base.style.height = num;
			}
		}
	}

	private void OnPrepared(RenderTexture prepared)
	{
		texture = prepared;
		base.style.backgroundImage = Background.FromRenderTexture(prepared);
		FitHeight();
	}

	private void OnGeometryChanged(GeometryChangedEvent e)
	{
		FitHeight();
	}

	private void OnAttachToPanel(AttachToPanelEvent e)
	{
		Play();
	}

	private void OnDetachFromPanel(DetachFromPanelEvent e)
	{
		Stop();
	}
}
