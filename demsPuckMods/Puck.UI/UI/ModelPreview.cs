using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.UIElements;

namespace UI;

[UxmlElement]
public class ModelPreview : VisualElement
{
	[Serializable]
	[CompilerGenerated]
	public new class UxmlSerializedData : VisualElement.UxmlSerializedData
	{
		[SerializeField]
		private float Yaw;

		[SerializeField]
		private float Pitch;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags Yaw_UxmlAttributeFlags;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags Pitch_UxmlAttributeFlags;

		[RegisterUxmlCache]
		[Conditional("UNITY_EDITOR")]
		public new static void Register()
		{
			UxmlDescriptionCache.RegisterType(typeof(UxmlSerializedData), new UxmlAttributeNames[2]
			{
				new UxmlAttributeNames("Yaw", "yaw", null),
				new UxmlAttributeNames("Pitch", "pitch", null)
			});
		}

		public override object CreateInstance()
		{
			return new ModelPreview();
		}

		public override void Deserialize(object obj)
		{
			base.Deserialize(obj);
			ModelPreview modelPreview = (ModelPreview)obj;
			if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(Yaw_UxmlAttributeFlags))
			{
				modelPreview.Yaw = Yaw;
			}
			if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(Pitch_UxmlAttributeFlags))
			{
				modelPreview.Pitch = Pitch;
			}
		}
	}

	private const int DepthBits = 24;

	private const int AntiAliasing = 4;

	private GameObject prefab;

	private ModelPreviewPose pose = ModelPreviewPose.Default;

	private RenderTexture texture;

	private bool isStale = true;

	public GameObject Prefab
	{
		get
		{
			return prefab;
		}
		set
		{
			if (!(prefab == value))
			{
				prefab = value;
				MarkStale();
			}
		}
	}

	[UxmlAttribute]
	public float Yaw
	{
		get
		{
			return pose.Yaw;
		}
		set
		{
			if (!Mathf.Approximately(pose.Yaw, value))
			{
				pose = pose with
				{
					Yaw = value
				};
				MarkStale();
			}
		}
	}

	[UxmlAttribute]
	public float Pitch
	{
		get
		{
			return pose.Pitch;
		}
		set
		{
			if (!Mathf.Approximately(pose.Pitch, value))
			{
				pose = pose with
				{
					Pitch = value
				};
				MarkStale();
			}
		}
	}

	public RenderTexture Texture => texture;

	public ModelPreview()
	{
		AddToClassList("modelPreview");
		base.pickingMode = PickingMode.Ignore;
		RegisterCallback<GeometryChangedEvent>(OnGeometryChanged);
		RegisterCallback<AttachToPanelEvent>(OnAttachToPanel);
		RegisterCallback<DetachFromPanelEvent>(OnDetachFromPanel);
	}

	public void Refresh()
	{
		if (base.panel == null || !prefab)
		{
			return;
		}
		Vector2Int pixelSize = GetPixelSize();
		if (pixelSize.x > 0 && pixelSize.y > 0)
		{
			if (!texture || !texture.IsCreated() || texture.width != pixelSize.x || texture.height != pixelSize.y)
			{
				CreateTexture(pixelSize);
			}
			if (isStale)
			{
				isStale = !ModelPreviewManager.Render(prefab, pose, texture);
				MarkDirtyRepaint();
			}
		}
	}

	private void MarkStale()
	{
		isStale = true;
		Refresh();
	}

	private Vector2Int GetPixelSize()
	{
		float num = base.scaledPixelsPerPoint;
		return new Vector2Int(Mathf.RoundToInt(base.paddingRect.width * num), Mathf.RoundToInt(base.paddingRect.height * num));
	}

	private void CreateTexture(Vector2Int size)
	{
		ReleaseTexture();
		texture = new RenderTexture(size.x, size.y, 24, GraphicsFormat.R8G8B8A8_SRGB)
		{
			name = "Model Preview",
			antiAliasing = 4
		};
		texture.Create();
		base.style.backgroundImage = Background.FromRenderTexture(texture);
		isStale = true;
	}

	private void ReleaseTexture()
	{
		if ((bool)texture)
		{
			base.style.backgroundImage = StyleKeyword.Null;
			texture.Release();
			ObjectUtils.DestroyOwned(texture);
			texture = null;
		}
	}

	private void OnGeometryChanged(GeometryChangedEvent e)
	{
		Refresh();
	}

	private void OnAttachToPanel(AttachToPanelEvent e)
	{
		MarkStale();
	}

	private void OnDetachFromPanel(DetachFromPanelEvent e)
	{
		ReleaseTexture();
	}
}
