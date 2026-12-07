using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements;

namespace UI;

[UxmlElement]
public class ResultBadge : Label
{
	[Serializable]
	[CompilerGenerated]
	public new class UxmlSerializedData : Label.UxmlSerializedData
	{
		[SerializeField]
		private MatchResult Result;

		[SerializeField]
		[UxmlIgnore]
		[HideInInspector]
		private UxmlAttributeFlags Result_UxmlAttributeFlags;

		[RegisterUxmlCache]
		[Conditional("UNITY_EDITOR")]
		public new static void Register()
		{
			UxmlDescriptionCache.RegisterType(typeof(UxmlSerializedData), new UxmlAttributeNames[1]
			{
				new UxmlAttributeNames("Result", "result", null)
			});
		}

		public override object CreateInstance()
		{
			return new ResultBadge();
		}

		public override void Deserialize(object obj)
		{
			base.Deserialize(obj);
			ResultBadge resultBadge = (ResultBadge)obj;
			if (UnityEngine.UIElements.UxmlSerializedData.ShouldWriteAttributeValue(Result_UxmlAttributeFlags))
			{
				resultBadge.Result = Result;
			}
		}
	}

	private const string WinClass = "win";

	private const string LossClass = "loss";

	private const string DrawClass = "draw";

	private MatchResult result;

	[UxmlAttribute]
	public MatchResult Result
	{
		get
		{
			return result;
		}
		set
		{
			result = value;
			Paint();
		}
	}

	public ResultBadge()
	{
		AddToClassList("resultBadge");
		base.pickingMode = PickingMode.Ignore;
		Paint();
	}

	public static void SetResultClass(VisualElement element, MatchResult result)
	{
		element.EnableInClassList("win", result == MatchResult.Win);
		element.EnableInClassList("loss", result == MatchResult.Loss);
		element.EnableInClassList("draw", result == MatchResult.Draw);
	}

	private void Paint()
	{
		text = result switch
		{
			MatchResult.Win => "W", 
			MatchResult.Loss => "L", 
			MatchResult.Draw => "D", 
			_ => "-", 
		};
		SetResultClass(this, result);
	}
}
