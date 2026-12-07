using System.Collections.Generic;
using UnityEngine;

public class StickGhosts : MonoBehaviour
{
	private readonly List<Vector2> aimAngles = new List<Vector2>();

	private readonly List<GhostPose> poses = new List<GhostPose>();

	[Header("References")]
	[SerializeField]
	private Material material;

	private Player player;

	private GhostCopyPool copies;

	private void Awake()
	{
		player = GetComponent<Player>();
		base.enabled = false;
	}

	private void Update()
	{
		Stick stick = player.Stick;
		StickPositioner stickPositioner = player.StickPositioner;
		if (stick == null || stickPositioner == null)
		{
			copies?.Clear();
			return;
		}
		poses.Clear();
		for (int i = 0; i < aimAngles.Count; i++)
		{
			if (stickPositioner.TryGetStickPose(aimAngles[i], out var position, out var rotation))
			{
				poses.Add(new GhostPose(position, rotation));
			}
		}
		if (copies == null)
		{
			copies = new GhostCopyPool(material, "Stick Ghost");
		}
		copies.Show(stick.gameObject, poses, stick.BladeHandleLocalPosition, stick.ShaftHandleLocalPosition);
	}

	private void OnDestroy()
	{
		copies?.Clear();
	}

	public void Show(IReadOnlyList<Vector2> shownAimAngles)
	{
		aimAngles.Clear();
		aimAngles.AddRange(shownAimAngles);
		base.enabled = aimAngles.Count > 0;
		if (!base.enabled)
		{
			copies?.Clear();
		}
	}
}
