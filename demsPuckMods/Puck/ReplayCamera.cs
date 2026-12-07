using UnityEngine;

public class ReplayCamera : BaseCamera
{
	private readonly EventListener eventListener = new EventListener();

	[Header("Settings")]
	[SerializeField]
	private float followSpeed = 10f;

	[SerializeField]
	private float followDistance = 5f;

	[SerializeField]
	private float followHeight = 5f;

	[SerializeField]
	private float rotationSpeed = 10f;

	[Header("Celly Cam")]
	[SerializeField]
	private float cellyCamFollowSpeed = 2f;

	[SerializeField]
	private float cellyCamRotationSpeed = 2f;

	[HideInInspector]
	public Transform Target;

	[HideInInspector]
	public Vector3 CenterPoint = Vector3.zero;

	[HideInInspector]
	public bool IsCellyCam { get; private set; }

	private void Update()
	{
		if ((bool)Target)
		{
			float deltaTime = Time.deltaTime;
			float num = (IsCellyCam ? cellyCamFollowSpeed : followSpeed);
			float num2 = (IsCellyCam ? cellyCamRotationSpeed : rotationSpeed);
			Vector3 normalized = (CenterPoint - Target.position).normalized;
			Vector3 b = Target.position + normalized * followDistance;
			b.y = followHeight;
			base.transform.position = Vector3.Lerp(base.transform.position, b, deltaTime * num);
			base.transform.rotation = Quaternion.Slerp(base.transform.rotation, Quaternion.LookRotation(Target.position - base.transform.position), deltaTime * num2);
		}
	}

	public override void Awake()
	{
		base.Awake();
		eventListener.Subscribe<PuckSpawned>(OnPuckSpawned);
		eventListener.Subscribe<ReplayCellyCamStarted>(OnReplayCellyCamStarted);
	}

	public override void OnDestroy()
	{
		eventListener.Dispose();
		base.OnDestroy();
	}

	private void OnPuckSpawned(PuckSpawned message)
	{
		IsCellyCam = false;
		Target = message.Puck.transform;
	}

	private void OnReplayCellyCamStarted(ReplayCellyCamStarted message)
	{
		Player replayPlayerByClientId = PlayerRegistry.GetReplayPlayerByClientId(message.ScorerClientId);
		if ((bool)replayPlayerByClientId && (bool)replayPlayerByClientId.PlayerBody)
		{
			IsCellyCam = true;
			Target = replayPlayerByClientId.PlayerBody.transform;
		}
	}

	protected override void __initializeVariables()
	{
		base.__initializeVariables();
	}

	protected override void __initializeRpcs()
	{
		base.__initializeRpcs();
	}

	protected internal override string __getTypeName()
	{
		return "ReplayCamera";
	}
}
