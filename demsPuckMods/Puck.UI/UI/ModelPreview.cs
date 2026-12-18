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
		private float Fill;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags Yaw_UxmlAttributeFlags;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags Pitch_UxmlAttributeFlags;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags Fill_UxmlAttributeFlags;

		[RegisterUxmlCache]
		[Conditional("UNITY_EDITOR")]
		public new static void Register()
		{
			UxmlDescriptionCache.RegisterType(typeof(UxmlSerializedData), new UxmlAttributeNames[3]
			{
				new UxmlAttributeNames("Yaw", "yaw", null),
				new UxmlAttributeNames("Pitch", "pitch", null),
				new UxmlAttributeNames("Fill", "fill", null)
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
			if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(Fill_UxmlAttributeFlags))
			{
				modelPreview.Fill = Fill;
			}
		}
	}

	private const int DepthBits = 24;

	private const int AntiAliasing = 4;

	private const float StudioFieldOfView = 20f;

	private GameObject prefab;

	private ModelPreviewPose pose = ModelPreviewPose.Default;

	private ModelPreviewFraming framing;

	private float fill = 1f;

	private float? sceneFieldOfView;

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

	public ModelPreviewPose Pose
	{
		get
		{
			return pose;
		}
		set
		{
			if (!(pose == value))
			{
				pose = value;
				MarkStale();
			}
		}
	}

	[UxmlAttribute]
	public float Yaw
	{
		get
		{
			return Pose.Yaw;
		}
		set
		{
			Pose = Pose with
			{
				Yaw = value
			};
		}
	}

	[UxmlAttribute]
	public float Pitch
	{
		get
		{
			return Pose.Pitch;
		}
		set
		{
			Pose = Pose with
			{
				Pitch = value
			};
		}
	}

	public ModelPreviewFraming Framing
	{
		get
		{
			return framing;
		}
		set
		{
			if (framing != value)
			{
				framing = value;
				MarkStale();
			}
		}
	}

	[UxmlAttribute]
	public float Fill
	{
		get
		{
			return fill;
		}
		set
		{
			if (!Mathf.Approximately(fill, value))
			{
				fill = value;
				MarkStale();
			}
		}
	}

	public float? SceneFieldOfView
	{
		get
		{
			return sceneFieldOfView;
		}
		set
		{
			if (sceneFieldOfView != value)
			{
				sceneFieldOfView = value;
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
				isStale = !ModelPreviewManager.Render(prefab, pose, GetLens(), texture);
				MarkDirtyRepaint();
			}
		}
	}

	private void MarkStale()
	{
		isStale = true;
		Refresh();
	}

	private ModelPreviewLens GetLens()
	{
		float num = Mathf.Tan((sceneFieldOfView ?? 20f) * 0.5f * (MathF.PI / 180f));
		if (sceneFieldOfView.HasValue)
		{
			num *= base.layout.height / base.panel.visualTree.layout.height;
		}
		return new ModelPreviewLens(framing, num, fill);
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
		bool flag = e.newRect.width > 0f && e.newRect.height > 0f;
		if (!prefab && !flag)
		{
			ReleaseTexture();
		}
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
