using System;
using DG.Tweening;
using Unity.Netcode;
using UnityEngine;

// Token: 0x0200036A RID: 874
public class Stick : NetworkBehaviour
{
	// Token: 0x170004DA RID: 1242
	// (get) Token: 0x06001EA2 RID: 7842 RVA: 0x00051E11 File Offset: 0x00050011
	[HideInInspector]
	public PlayerBody PlayerBody
	{
		get
		{
			if (!(this.Player == null))
			{
				return this.Player.PlayerBody;
			}
			return null;
		}
	}

	// Token: 0x170004DB RID: 1243
	// (get) Token: 0x06001EA3 RID: 7843 RVA: 0x00051E2E File Offset: 0x0005002E
	[HideInInspector]
	public StickPositioner StickPositioner
	{
		get
		{
			if (!(this.Player == null))
			{
				return this.Player.StickPositioner;
			}
			return null;
		}
	}

	// Token: 0x170004DC RID: 1244
	// (get) Token: 0x06001EA4 RID: 7844 RVA: 0x00051E4B File Offset: 0x0005004B
	[HideInInspector]
	public Puck LastTouchedPuck
	{
		get
		{
			return NetworkUtils.GetComponentFromNetworkObjectReference<Puck>(this.lastTouchedPuckReference.Value);
		}
	}

	// Token: 0x170004DD RID: 1245
	// (get) Token: 0x06001EA5 RID: 7845 RVA: 0x00051E5D File Offset: 0x0005005D
	[HideInInspector]
	public StickMesh StickMesh
	{
		get
		{
			return this.stickMesh;
		}
	}

	// Token: 0x170004DE RID: 1246
	// (get) Token: 0x06001EA6 RID: 7846 RVA: 0x00051E65 File Offset: 0x00050065
	[HideInInspector]
	public Vector3 ShaftHandleLocalPosition
	{
		get
		{
			return this.shaftHandle.transform.localPosition;
		}
	}

	// Token: 0x170004DF RID: 1247
	// (get) Token: 0x06001EA7 RID: 7847 RVA: 0x00051E77 File Offset: 0x00050077
	[HideInInspector]
	public Vector3 BladeHandleLocalPosition
	{
		get
		{
			return this.bladeHandle.transform.localPosition;
		}
	}

	// Token: 0x170004E0 RID: 1248
	// (get) Token: 0x06001EA8 RID: 7848 RVA: 0x00051E89 File Offset: 0x00050089
	[HideInInspector]
	public Vector3 ShaftHandlePosition
	{
		get
		{
			return this.shaftHandle.transform.position;
		}
	}

	// Token: 0x170004E1 RID: 1249
	// (get) Token: 0x06001EA9 RID: 7849 RVA: 0x00051E9B File Offset: 0x0005009B
	[HideInInspector]
	public Vector3 BladeHandlePosition
	{
		get
		{
			return this.bladeHandle.transform.position;
		}
	}

	// Token: 0x170004E2 RID: 1250
	// (get) Token: 0x06001EAA RID: 7850 RVA: 0x00051EAD File Offset: 0x000500AD
	[HideInInspector]
	public Quaternion BladeHandleRotation
	{
		get
		{
			return this.bladeHandle.transform.rotation;
		}
	}

	// Token: 0x170004E3 RID: 1251
	// (get) Token: 0x06001EAB RID: 7851 RVA: 0x00051EBF File Offset: 0x000500BF
	[HideInInspector]
	public float BladeAngle
	{
		get
		{
			if (!(this.Player == null))
			{
				return (float)this.Player.PlayerInput.BladeAngleInput.ServerValue * this.bladeAngleStep;
			}
			return 0f;
		}
	}

	// Token: 0x06001EAC RID: 7852 RVA: 0x00051EF2 File Offset: 0x000500F2
	public void Server_Initialize(Player player)
	{
		this.playerReference.Reset(new NetworkObjectReference(player.NetworkObject));
	}

	// Token: 0x06001EAD RID: 7853 RVA: 0x00051F0C File Offset: 0x0005010C
	private void Awake()
	{
		this.Rigidbody = base.GetComponent<Rigidbody>();
		this.SynchronizedObject = base.GetComponent<SynchronizedObject>();
		this.CollisionReporter = base.GetComponent<CollisionReporter>();
		this.CollisionReporter.ContactStarted += this.OnContactStarted;
		this.Length = Vector3.Distance(this.ShaftHandlePosition, this.BladeHandlePosition);
	}

	// Token: 0x06001EAE RID: 7854 RVA: 0x00051F6B File Offset: 0x0005016B
	public override void OnNetworkSpawn()
	{
		this.eventListener.Subscribe<PlayerGameStateChanged>(new Action<PlayerGameStateChanged>(this.OnPlayerGameStateChanged));
		this.eventListener.Subscribe<PlayerCustomizationStateChanged>(new Action<PlayerCustomizationStateChanged>(this.OnPlayerCustomizationStateChanged));
		base.OnNetworkSpawn();
	}

	// Token: 0x06001EAF RID: 7855 RVA: 0x00051FA1 File Offset: 0x000501A1
	protected override void OnNetworkPostSpawn()
	{
		this.AttachToPlayer();
		PlayerRegistry.AddStick(this);
		EventManager.Trigger<StickSpawned>(new StickSpawned(this));
		base.OnNetworkPostSpawn();
	}

	// Token: 0x06001EB0 RID: 7856 RVA: 0x00051FC0 File Offset: 0x000501C0
	public override void OnNetworkDespawn()
	{
		PlayerRegistry.RemoveStick(this);
		EventManager.Trigger<StickDespawned>(new StickDespawned(this));
		this.DetachFromPlayer();
		this.eventListener.Dispose();
		base.OnNetworkDespawn();
	}

	// Token: 0x06001EB1 RID: 7857 RVA: 0x00051FEA File Offset: 0x000501EA
	public override void OnDestroy()
	{
		this.CollisionReporter.ContactStarted -= this.OnContactStarted;
		base.transform.DOKill(false);
		base.OnDestroy();
	}

	// Token: 0x06001EB2 RID: 7858 RVA: 0x00052018 File Offset: 0x00050218
	private void OnContactStarted(GameObject other)
	{
		if (!NetworkManager.Singleton.IsServer)
		{
			return;
		}
		Puck puck;
		if (other.TryGetComponent<Puck>(out puck))
		{
			this.Server_SetLastTouchedPuck(puck);
		}
	}

	// Token: 0x06001EB3 RID: 7859 RVA: 0x00052043 File Offset: 0x00050243
	private void Server_SetLastTouchedPuck(Puck puck)
	{
		this.lastTouchedPuckReference.Value = new NetworkObjectReference(puck.NetworkObject);
	}

	// Token: 0x06001EB4 RID: 7860 RVA: 0x0005205C File Offset: 0x0005025C
	private void FixedUpdate()
	{
		this.Server_FixedUpdate();
		if (!this.Player)
		{
			return;
		}
		float angle = (float)this.Player.PlayerInput.BladeAngleInput.ServerValue * this.bladeAngleStep;
		this.rotationContainer.transform.localRotation = Quaternion.AngleAxis(angle, Vector3.forward);
	}

	// Token: 0x06001EB5 RID: 7861 RVA: 0x000520B8 File Offset: 0x000502B8
	public void ApplyCustomizations()
	{
		if (this.Player.Team == PlayerTeam.None || this.Player.Role == PlayerRole.None)
		{
			return;
		}
		PlayerLoadout loadout = this.Player.Loadout;
		this.SetSkinID(loadout.StickSkinID, this.Player.Team);
		this.SetShaftTapeID(loadout.StickShaftTapeID);
		this.SetBladeTapeID(loadout.StickBladeTapeID);
	}

	// Token: 0x06001EB6 RID: 7862 RVA: 0x0005211E File Offset: 0x0005031E
	public void SetSkinID(int skinID, PlayerTeam team)
	{
		this.stickMesh.SetSkinID(skinID, team);
	}

	// Token: 0x06001EB7 RID: 7863 RVA: 0x0005212D File Offset: 0x0005032D
	public void SetShaftTapeID(int shaftTapeID)
	{
		this.stickMesh.SetShaftTapeID(shaftTapeID);
	}

	// Token: 0x06001EB8 RID: 7864 RVA: 0x0005213B File Offset: 0x0005033B
	public void SetBladeTapeID(int bladeTapeID)
	{
		this.stickMesh.SetBladeTapeID(bladeTapeID);
	}

	// Token: 0x06001EB9 RID: 7865 RVA: 0x00052149 File Offset: 0x00050349
	private void OnCollisionStay(Collision collision)
	{
		this.Server_OnCollisionStay(collision);
	}

	// Token: 0x06001EBA RID: 7866 RVA: 0x00052152 File Offset: 0x00050352
	private void AttachToPlayer()
	{
		this.Player = NetworkUtils.GetComponentFromNetworkObjectReference<Player>(this.playerReference.Value);
		if (!this.Player)
		{
			return;
		}
		this.Player.Stick = this;
		this.ApplyCustomizations();
	}

	// Token: 0x06001EBB RID: 7867 RVA: 0x0005218A File Offset: 0x0005038A
	private void DetachFromPlayer()
	{
		if (this.Player && this.Player.Stick == this)
		{
			this.Player.Stick = null;
		}
		this.Player = null;
	}

	// Token: 0x06001EBC RID: 7868 RVA: 0x000521C0 File Offset: 0x000503C0
	private void Server_FixedUpdate()
	{
		if (!base.IsServer)
		{
			return;
		}
		if (!this.Player || this.SynchronizedObject.IsDrivenExternally)
		{
			return;
		}
		this.Server_UpdatePidControllers(Time.fixedDeltaTime);
		this.Server_ApplyForces();
		this.Server_ClearRollVelocity();
		this.Server_ResetRoll();
		this.Server_ApplyFeedbackForces();
		this.bladeHandleProportionalGainMultiplier = 1f;
	}

	// Token: 0x06001EBD RID: 7869 RVA: 0x00052220 File Offset: 0x00050420
	private void Server_UpdatePidControllers(float deltaTime)
	{
		if (!base.IsServer)
		{
			return;
		}
		if (!this.StickPositioner)
		{
			return;
		}
		this.shaftHandlePIDController.proportionalGain = this.shaftHandleProportionalGain * this.shaftHandleProportionalGainMultiplier;
		this.shaftHandlePIDController.integralGain = this.shaftHandleIntegralGain;
		this.shaftHandlePIDController.integralSaturation = this.shaftHandleIntegralSaturation;
		this.shaftHandlePIDController.derivativeGain = this.shaftHandleDerivativeGain;
		this.shaftHandlePIDController.derivativeSmoothing = this.shaftHandleDerivativeSmoothing;
		this.bladeHandlePIDController.proportionalGain = this.bladeHandleProportionalGain * this.bladeHandleProportionalGainMultiplier;
		this.bladeHandlePIDController.integralGain = this.bladeHandleIntegralGain;
		this.bladeHandlePIDController.integralSaturation = this.bladeHandleIntegralSaturation;
		this.bladeHandlePIDController.derivativeGain = this.bladeHandleDerivativeGain;
		this.bladeHandlePIDController.derivativeSmoothing = this.bladeHandleDerivativeSmoothing;
		this.shaftHandleForce = this.shaftHandlePIDController.Update(deltaTime, this.ShaftHandlePosition, this.StickPositioner.ShaftTargetPosition);
		this.bladeHandleForce = this.bladeHandlePIDController.Update(deltaTime, this.BladeHandlePosition, this.StickPositioner.BladeTargetPosition);
	}

	// Token: 0x06001EBE RID: 7870 RVA: 0x00052344 File Offset: 0x00050544
	private void Server_ApplyForces()
	{
		if (!base.IsServer)
		{
			return;
		}
		if (!this.PlayerBody)
		{
			return;
		}
		this.Rigidbody.AddForceAtPosition(this.PlayerBody.Rigidbody.GetPointVelocity(this.shaftHandle.transform.position) * this.linearVelocityTransferMultiplier * Time.fixedDeltaTime, this.shaftHandle.transform.position, ForceMode.VelocityChange);
		this.Rigidbody.AddForceAtPosition(this.PlayerBody.Rigidbody.GetPointVelocity(this.bladeHandle.transform.position) * this.linearVelocityTransferMultiplier * Time.fixedDeltaTime, this.bladeHandle.transform.position, ForceMode.VelocityChange);
		this.Rigidbody.AddForceAtPosition(this.shaftHandleForce * Time.fixedDeltaTime, this.ShaftHandlePosition, ForceMode.VelocityChange);
		this.Rigidbody.AddForceAtPosition(this.bladeHandleForce * Time.fixedDeltaTime, this.BladeHandlePosition, ForceMode.VelocityChange);
	}

	// Token: 0x06001EBF RID: 7871 RVA: 0x00052450 File Offset: 0x00050650
	private void Server_ClearRollVelocity()
	{
		if (!base.IsServer)
		{
			return;
		}
		Vector3 direction = base.transform.InverseTransformVector(this.Rigidbody.angularVelocity);
		direction.z = 0f;
		this.Rigidbody.angularVelocity = base.transform.TransformDirection(direction);
	}

	// Token: 0x06001EC0 RID: 7872 RVA: 0x000524A0 File Offset: 0x000506A0
	private void Server_ResetRoll()
	{
		if (!base.IsServer)
		{
			return;
		}
		Vector3 vector = VectorMath.WrapEulerAngles(base.transform.eulerAngles);
		Quaternion rotation = Quaternion.Euler(new Vector3(vector.x, vector.y, 0f));
		this.Rigidbody.MoveRotation(rotation);
	}

	// Token: 0x06001EC1 RID: 7873 RVA: 0x000524F0 File Offset: 0x000506F0
	private void Server_ApplyFeedbackForces()
	{
		if (!base.IsServer)
		{
			return;
		}
		if (!this.PlayerBody)
		{
			return;
		}
		Vector3 a = Vector3.Scale(this.Rigidbody.angularVelocity, new Vector3(0.5f, 1f, 0f)) * this.angularVelocityTransferMultiplier;
		if (this.transferAngularVelocity)
		{
			this.PlayerBody.Rigidbody.AddTorque(-a, ForceMode.Acceleration);
		}
	}

	// Token: 0x06001EC2 RID: 7874 RVA: 0x00052564 File Offset: 0x00050764
	private void Server_OnCollisionStay(Collision collision)
	{
		if (!base.IsServer)
		{
			return;
		}
		Stick stick;
		if (!collision.gameObject.TryGetComponent<Stick>(out stick))
		{
			return;
		}
		if (collision.contactCount == 0)
		{
			return;
		}
		ContactPoint contact = collision.GetContact(0);
		Component thisCollider = contact.thisCollider;
		Collider otherCollider = contact.otherCollider;
		if (!thisCollider.CompareTag("Stick Blade") || !otherCollider.CompareTag("Stick Shaft"))
		{
			return;
		}
		Vector3 point = contact.point;
		float num = Mathf.Clamp(Vector3.Distance(stick.ShaftHandlePosition, point) / this.Length, this.minShaftHandleProportionalGainMultiplier, 1f);
		this.bladeHandleProportionalGainMultiplier = num;
	}

	// Token: 0x06001EC3 RID: 7875 RVA: 0x000525FC File Offset: 0x000507FC
	private void OnPlayerGameStateChanged(PlayerGameStateChanged message)
	{
		PlayerGameState oldGameState = message.OldGameState;
		PlayerGameState newGameState = message.NewGameState;
		if (base.OwnerClientId != message.Player.OwnerClientId)
		{
			return;
		}
		if (oldGameState.Team == newGameState.Team && oldGameState.Role == newGameState.Role)
		{
			return;
		}
		this.ApplyCustomizations();
	}

	// Token: 0x06001EC4 RID: 7876 RVA: 0x00052651 File Offset: 0x00050851
	private void OnPlayerCustomizationStateChanged(PlayerCustomizationStateChanged message)
	{
		if (base.OwnerClientId == message.Player.OwnerClientId)
		{
			this.ApplyCustomizations();
		}
	}

	// Token: 0x06001EC6 RID: 7878 RVA: 0x00052790 File Offset: 0x00050990
	protected override void __initializeVariables()
	{
		bool flag = this.playerReference == null;
		if (flag)
		{
			throw new Exception("Stick.playerReference cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		this.playerReference.Initialize(this);
		base.__nameNetworkVariable(this.playerReference, "playerReference");
		this.NetworkVariableFields.Add(this.playerReference);
		flag = (this.lastTouchedPuckReference == null);
		if (flag)
		{
			throw new Exception("Stick.lastTouchedPuckReference cannot be null. All NetworkVariableBase instances must be initialized.");
		}
		this.lastTouchedPuckReference.Initialize(this);
		base.__nameNetworkVariable(this.lastTouchedPuckReference, "lastTouchedPuckReference");
		this.NetworkVariableFields.Add(this.lastTouchedPuckReference);
		base.__initializeVariables();
	}

	// Token: 0x06001EC7 RID: 7879 RVA: 0x00006A46 File Offset: 0x00004C46
	protected override void __initializeRpcs()
	{
		base.__initializeRpcs();
	}

	// Token: 0x06001EC8 RID: 7880 RVA: 0x00052840 File Offset: 0x00050A40
	protected internal override string __getTypeName()
	{
		return "Stick";
	}

	// Token: 0x04000B5F RID: 2911
	private readonly EventListener eventListener = new EventListener();

	// Token: 0x04000B60 RID: 2912
	[Header("Settings")]
	[SerializeField]
	private float bladeAngleStep = 12.5f;

	// Token: 0x04000B61 RID: 2913
	[Space(20f)]
	[SerializeField]
	private bool transferAngularVelocity = true;

	// Token: 0x04000B62 RID: 2914
	[SerializeField]
	private float angularVelocityTransferMultiplier = 0.25f;

	// Token: 0x04000B63 RID: 2915
	[Space(20f)]
	[SerializeField]
	private float shaftHandleProportionalGain = 500f;

	// Token: 0x04000B64 RID: 2916
	[SerializeField]
	private float shaftHandleIntegralGain;

	// Token: 0x04000B65 RID: 2917
	[SerializeField]
	private float shaftHandleIntegralSaturation;

	// Token: 0x04000B66 RID: 2918
	[SerializeField]
	private float shaftHandleDerivativeGain = 20f;

	// Token: 0x04000B67 RID: 2919
	[SerializeField]
	private float shaftHandleDerivativeSmoothing = 0.1f;

	// Token: 0x04000B68 RID: 2920
	[SerializeField]
	private float minShaftHandleProportionalGainMultiplier = 0.25f;

	// Token: 0x04000B69 RID: 2921
	[Space(20f)]
	[SerializeField]
	private float bladeHandleProportionalGain = 500f;

	// Token: 0x04000B6A RID: 2922
	[SerializeField]
	private float bladeHandleIntegralGain;

	// Token: 0x04000B6B RID: 2923
	[SerializeField]
	private float bladeHandleIntegralSaturation;

	// Token: 0x04000B6C RID: 2924
	[SerializeField]
	private float bladeHandleDerivativeGain = 20f;

	// Token: 0x04000B6D RID: 2925
	[SerializeField]
	private float bladeHandleDerivativeSmoothing = 0.1f;

	// Token: 0x04000B6E RID: 2926
	[Space(20f)]
	[SerializeField]
	private float linearVelocityTransferMultiplier = 0.25f;

	// Token: 0x04000B6F RID: 2927
	[Header("References")]
	[SerializeField]
	private GameObject shaftHandle;

	// Token: 0x04000B70 RID: 2928
	[SerializeField]
	private GameObject bladeHandle;

	// Token: 0x04000B71 RID: 2929
	[SerializeField]
	private GameObject rotationContainer;

	// Token: 0x04000B72 RID: 2930
	[SerializeField]
	private StickMesh stickMesh;

	// Token: 0x04000B73 RID: 2931
	private readonly NetworkVariable<NetworkObjectReference> playerReference = new NetworkVariable<NetworkObjectReference>(default(NetworkObjectReference), NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

	// Token: 0x04000B74 RID: 2932
	private readonly NetworkVariable<NetworkObjectReference> lastTouchedPuckReference = new NetworkVariable<NetworkObjectReference>(default(NetworkObjectReference), NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

	// Token: 0x04000B75 RID: 2933
	[HideInInspector]
	public Player Player;

	// Token: 0x04000B76 RID: 2934
	[HideInInspector]
	public Rigidbody Rigidbody;

	// Token: 0x04000B77 RID: 2935
	[HideInInspector]
	public SynchronizedObject SynchronizedObject;

	// Token: 0x04000B78 RID: 2936
	[HideInInspector]
	public CollisionReporter CollisionReporter;

	// Token: 0x04000B79 RID: 2937
	[HideInInspector]
	public float Length;

	// Token: 0x04000B7A RID: 2938
	private Vector3PIDController shaftHandlePIDController = new Vector3PIDController(0f, 0f, 0f);

	// Token: 0x04000B7B RID: 2939
	private Vector3PIDController bladeHandlePIDController = new Vector3PIDController(0f, 0f, 0f);

	// Token: 0x04000B7C RID: 2940
	private float shaftHandleProportionalGainMultiplier = 1f;

	// Token: 0x04000B7D RID: 2941
	private float bladeHandleProportionalGainMultiplier = 1f;

	// Token: 0x04000B7E RID: 2942
	private Vector3 shaftHandleForce = Vector3.zero;

	// Token: 0x04000B7F RID: 2943
	private Vector3 bladeHandleForce = Vector3.zero;
}
