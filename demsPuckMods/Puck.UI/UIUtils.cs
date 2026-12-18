using System;
using System.Collections.Generic;
using System.Globalization;
using UI;
using UnityEngine;
using UnityEngine.UIElements;

public static class UIUtils
{
	private static readonly PlayerTeam[] Teams = (PlayerTeam[])Enum.GetValues(typeof(PlayerTeam));

	private static readonly string[] TeamClasses = Array.ConvertAll(Teams, (PlayerTeam team) => $"team{team}");

	public static void SetTeamClass(VisualElement element, PlayerTeam team)
	{
		for (int i = 0; i < Teams.Length; i++)
		{
			element.EnableInClassList(TeamClasses[i], Teams[i] == team);
		}
	}

	public static void SetStatusClasses(VisualElement element, int supporterLevel, int adminLevel)
	{
		element.EnableInClassList("supporter", PlayerUtils.IsSupporter(supporterLevel));
		element.EnableInClassList("moderator", adminLevel == 1);
		element.EnableInClassList("admin", adminLevel == 2);
		element.EnableInClassList("developer", adminLevel == 3);
	}

	public static string FormatPing(long ping)
	{
		return string.Format("{0}{1}{2}", ping, "\u00a0", "ms");
	}

	public static string FormatCount(int count)
	{
		return count.ToString(CultureInfo.InvariantCulture);
	}

	public static string FormatPercentage(int part, int whole)
	{
		if (whole != 0)
		{
			return $"{Mathf.FloorToInt(100f * (float)part / (float)whole)}%";
		}
		return "-";
	}

	public static string FormatSavePercentage(int saves, int goalsAgainst)
	{
		return FormatPercentage(saves, saves + goalsAgainst);
	}

	public static string FormatRoundTrip(ProbeRtt probeRtt)
	{
		if (!probeRtt.IsMeasured)
		{
			return "?";
		}
		if (!probeRtt.RoundTripMs.HasValue)
		{
			return "-";
		}
		return FormatPing(probeRtt.RoundTripMs.Value);
	}

	public static void SetShown(VisualElement element, bool isShown)
	{
		element.style.display = ((!isShown) ? DisplayStyle.None : DisplayStyle.Flex);
	}

	public static void SetDisplayOnly(VisualElement control)
	{
		control.Query().ForEach(delegate(VisualElement part)
		{
			part.focusable = false;
			part.pickingMode = PickingMode.Ignore;
		});
	}

	public static void BindCloseButton(VisualElement parent, Action onClick)
	{
		parent.Q("CloseIconButtonContainer").Q<IconButton>().clicked += onClick;
	}

	public static bool IsBeingEdited(VisualElement control)
	{
		IPanel panel = control.panel;
		if (panel == null)
		{
			return false;
		}
		if (panel.GetCapturingElement(PointerId.mousePointerId) is VisualElement element)
		{
			return IsWithin(element, control);
		}
		if ((control is TextField || control is IntegerField) ? true : false)
		{
			return IsWithin(panel.focusController.focusedElement as VisualElement, control);
		}
		return false;
	}

	public static bool IsWithin(VisualElement element, VisualElement control)
	{
		if (element != null)
		{
			if (element != control)
			{
				return control.Contains(element);
			}
			return true;
		}
		return false;
	}

	public static void SortIfNeeded(VisualElement container, Comparison<VisualElement> comparison)
	{
		if (!IsSorted(container, comparison))
		{
			container.hierarchy.Sort(comparison);
		}
	}

	private static bool IsSorted(VisualElement container, Comparison<VisualElement> comparison)
	{
		for (int i = 1; i < container.hierarchy.childCount; i++)
		{
			if (comparison(container.hierarchy[i - 1], container.hierarchy[i]) > 0)
			{
				return false;
			}
		}
		return true;
	}

	public static Vector2 WorldToPanel(IPanel panel, Camera camera, Vector3 worldPosition, out bool isBehindCamera)
	{
		Vector3 vector = camera.WorldToScreenPoint(worldPosition);
		isBehindCamera = vector.z < 0f;
		return ScreenToPanel(panel, vector);
	}

	public static Vector2 ScreenToPanel(IPanel panel, Vector2 screenPosition)
	{
		return RuntimePanelUtils.ScreenToPanel(panel, new Vector2(screenPosition.x, (float)Screen.height - screenPosition.y));
	}

	public static void FillCircle(Painter2D painter, Vector2 center, float radius, Color color)
	{
		painter.fillColor = color;
		painter.BeginPath();
		painter.Arc(center, radius, new Angle(0f, AngleUnit.Degree), new Angle(360f, AngleUnit.Degree));
		painter.Fill();
	}

	public static Vector2 MeasureSingleLine(TextElement element, string text)
	{
		return element.MeasureTextSize(text, 0f, VisualElement.MeasureMode.Undefined, 0f, VisualElement.MeasureMode.Undefined);
	}

	public static Vector2 GetPointerPanelPosition(IPanel panel)
	{
		return ScreenToPanel(panel, InputManager.PointAction.ReadValue<Vector2>());
	}

	public static List<VisualElement> GetVisualElementChildren(VisualElement element, bool recursive = false)
	{
		if (recursive)
		{
			List<VisualElement> list = new List<VisualElement>();
			{
				foreach (VisualElement item in element.hierarchy.Children())
				{
					list.Add(item);
					list.AddRange(GetVisualElementChildren(item, recursive: true));
				}
				return list;
			}
		}
		return new List<VisualElement>(element.hierarchy.Children());
	}
}
