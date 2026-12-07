using System;
using System.Collections.Generic;
using UnityEngine;

public abstract class TutorialObjective
{
	public string Instruction { get; }

	public virtual bool RequiresContinue => false;

	public bool HasProgressBar { get; init; } = true;

	public IReadOnlyList<string> Details { get; init; } = Array.Empty<string>();

	public IReadOnlyList<string> Tips { get; init; } = Array.Empty<string>();

	public IReadOnlyList<string> Clips { get; init; } = Array.Empty<string>();

	public bool IsPreview => Clips.Count > 0;

	public virtual int GoalCount => 0;

	public virtual bool ResetsPuck => false;

	public virtual bool SoundsGoalHorn => false;

	public virtual bool HasPath => false;

	public virtual IReadOnlyList<string> Choices => Array.Empty<string>();

	public virtual int ChosenChoice => -1;

	protected TutorialObjective(string instruction)
	{
		Instruction = instruction;
	}

	public abstract TutorialObjectiveTracker CreateTracker();

	public virtual void GetZones(PlayerPosition start, TutorialProgress progress, List<MarkerArea> zones)
	{
	}

	public virtual IReadOnlyList<PropPlacement> GetProps(PlayerPosition start)
	{
		return Array.Empty<PropPlacement>();
	}

	public virtual bool TryGetSpawn(PlayerPosition start, out Vector3 position, out Quaternion rotation)
	{
		position = default(Vector3);
		rotation = default(Quaternion);
		return false;
	}

	public virtual IReadOnlyList<UIHighlight> GetHighlights(TutorialProgress progress)
	{
		return Array.Empty<UIHighlight>();
	}

	public virtual void GetStickGhosts(TutorialProgress progress, List<Vector2> aimAngles)
	{
	}

	public virtual bool TryGetSlider(out float lowValue, out float highValue, out float value)
	{
		lowValue = 0f;
		highValue = 0f;
		value = 0f;
		return false;
	}

	public virtual void HandleAdjust(int direction)
	{
	}
}
