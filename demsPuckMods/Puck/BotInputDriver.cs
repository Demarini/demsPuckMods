using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

// Token: 0x02000301 RID: 769
public class BotInputDriver : MonoBehaviour
{
	// Token: 0x17000414 RID: 1044
	// (get) Token: 0x06001981 RID: 6529 RVA: 0x0003FD4B File Offset: 0x0003DF4B
	// (set) Token: 0x06001982 RID: 6530 RVA: 0x0003FD53 File Offset: 0x0003DF53
	public Player Player { get; private set; }

	// Token: 0x06001983 RID: 6531 RVA: 0x0003FD5C File Offset: 0x0003DF5C
	private void Awake()
	{
		this.Player = base.GetComponent<Player>();
		this.seed = this.Player.OwnerClientId % 100UL * 0.63f;
		this.brain = BotManager.CreateBrain(BotManager.DefaultBehavior);
	}

	// Token: 0x06001984 RID: 6532 RVA: 0x0003FD97 File Offset: 0x0003DF97
	public void SetBrain(BotBrain newBrain)
	{
		this.brain = newBrain;
	}

	// Token: 0x06001985 RID: 6533 RVA: 0x0003FDA0 File Offset: 0x0003DFA0
	private void FixedUpdate()
	{
		if (NetworkManager.Singleton == null || !NetworkManager.Singleton.IsServer)
		{
			return;
		}
		if (!this.Player || !this.Player.PlayerInput || !this.Player.IsCharacterSpawned)
		{
			return;
		}
		if (Time.fixedTime >= this.nextTargetRefreshTime)
		{
			this.RefreshContext();
			this.nextTargetRefreshTime = Time.fixedTime + 0.5f;
		}
		BotBrain botBrain = this.brain;
		if (botBrain == null)
		{
			return;
		}
		botBrain.Tick(this.context, this);
	}

	// Token: 0x06001986 RID: 6534 RVA: 0x0003FE30 File Offset: 0x0003E030
	private void RefreshContext()
	{
		this.context.Seed = this.seed;
		this.context.TargetPuck = PuckRegistry.GetPuck(false);
		if (this.Player.PlayerPosition)
		{
			this.context.HomePosition = this.Player.PlayerPosition.transform.position;
			this.context.HasHomePosition = true;
		}
		else
		{
			this.context.HasHomePosition = false;
		}
		this.context.IsClosestTeammateToPuck = false;
		this.context.TargetPlayerBody = null;
		PlayerBody playerBody = this.Player.PlayerBody;
		if (!playerBody)
		{
			return;
		}
		Vector3 position = playerBody.transform.position;
		bool flag = this.context.TargetPuck;
		Vector3 a = flag ? this.context.TargetPuck.transform.position : Vector3.zero;
		float num = flag ? (a - position).sqrMagnitude : 0f;
		bool flag2 = flag;
		float num2 = float.MaxValue;
		IReadOnlyList<Player> players = PlayerRegistry.GetPlayers(false);
		for (int i = 0; i < players.Count; i++)
		{
			Player player = players[i];
			if (!(player == this.Player) && player.IsCharacterSpawned && player.PlayerBody)
			{
				Vector3 position2 = player.PlayerBody.transform.position;
				if (!player.IsBot)
				{
					float sqrMagnitude = (position2 - position).sqrMagnitude;
					if (sqrMagnitude < num2)
					{
						num2 = sqrMagnitude;
						this.context.TargetPlayerBody = player.PlayerBody;
					}
				}
				if (flag2 && player.Team == this.Player.Team && player.Role != PlayerRole.Goalie && (a - position2).sqrMagnitude < num)
				{
					flag2 = false;
				}
			}
		}
		this.context.IsClosestTeammateToPuck = flag2;
	}

	// Token: 0x06001987 RID: 6535 RVA: 0x0004002A File Offset: 0x0003E22A
	public void Jump()
	{
		this.Player.PlayerBody.Jump();
	}

	// Token: 0x06001988 RID: 6536 RVA: 0x0004003C File Offset: 0x0003E23C
	public void MoveToward(Vector3 position, bool sprint)
	{
		PlayerInput playerInput = this.Player.PlayerInput;
		PlayerBody playerBody = this.Player.PlayerBody;
		Vector3 to = position - playerBody.transform.position;
		to.y = 0f;
		float num = Vector3.SignedAngle(playerBody.transform.forward, to, Vector3.up);
		playerInput.MoveInput.ServerValue = new Vector2(Mathf.Clamp(num / 45f, -1f, 1f), 1f);
		playerInput.SprintInput.ServerValue = sprint;
		playerInput.StopInput.ServerValue = false;
	}

	// Token: 0x06001989 RID: 6537 RVA: 0x000400D8 File Offset: 0x0003E2D8
	public void HoldFacing(Vector3 facePosition)
	{
		PlayerInput playerInput = this.Player.PlayerInput;
		PlayerBody playerBody = this.Player.PlayerBody;
		Vector3 to = facePosition - playerBody.transform.position;
		to.y = 0f;
		float num = Vector3.SignedAngle(playerBody.transform.forward, to, Vector3.up);
		playerInput.MoveInput.ServerValue = new Vector2(Mathf.Clamp(num / 45f, -1f, 1f), 0f);
		playerInput.SprintInput.ServerValue = false;
		playerInput.StopInput.ServerValue = (playerBody.Rigidbody.linearVelocity.magnitude > 1f);
	}

	// Token: 0x0600198A RID: 6538 RVA: 0x0004018C File Offset: 0x0003E38C
	public void SkateForwardWeaving()
	{
		float num = Time.fixedTime + this.seed;
		this.Player.PlayerInput.MoveInput.ServerValue = new Vector2(Mathf.Sin(num * 0.7f), 1f);
	}

	// Token: 0x0600198B RID: 6539 RVA: 0x000401D4 File Offset: 0x0003E3D4
	public void WaveStick()
	{
		float num = Time.fixedTime + this.seed;
		this.Player.PlayerInput.StickRaycastOriginAngleInput.ServerValue = new Vector2(Mathf.Lerp(20f, 70f, (Mathf.Sin(num * 1.3f) + 1f) * 0.5f), Mathf.Sin(num * 0.9f) * 80f);
	}

	// Token: 0x0600198C RID: 6540 RVA: 0x00040244 File Offset: 0x0003E444
	public void LookAround()
	{
		float num = Time.fixedTime + this.seed;
		this.Player.PlayerInput.LookAngleInput.ServerValue = new Vector2(30f, Mathf.Sin(num * 0.5f) * 90f);
	}

	// Token: 0x0600198D RID: 6541 RVA: 0x00040290 File Offset: 0x0003E490
	public void AimStickAt(Puck puck, Vector3 toPuck, float puckDistance)
	{
		PlayerInput playerInput = this.Player.PlayerInput;
		PlayerBody playerBody = this.Player.PlayerBody;
		float num = Vector3.SignedAngle(playerBody.transform.forward, toPuck, Vector3.up);
		float x = 40f;
		StickPositioner stickPositioner = this.Player.StickPositioner;
		if (stickPositioner && puck)
		{
			Vector3 raycastOriginPosition = stickPositioner.RaycastOriginPosition;
			Vector3 vector = puck.transform.position - raycastOriginPosition;
			float magnitude = new Vector2(vector.x, vector.z).magnitude;
			float num2 = Mathf.Max(raycastOriginPosition.y - puck.transform.position.y, 0.1f);
			float a = Mathf.Acos(Mathf.Clamp01(magnitude / 2.5f)) * 57.29578f;
			float b = Mathf.Asin(Mathf.Clamp01(num2 / 2.5f)) * 57.29578f + 3f;
			x = Mathf.Max(a, b);
			num = Vector3.SignedAngle(playerBody.transform.forward, new Vector3(vector.x, 0f, vector.z), Vector3.up);
		}
		float y = num;
		if (puckDistance < 3.5f)
		{
			if (Time.fixedTime >= this.nextSwingTime)
			{
				this.swingStartTime = Time.fixedTime;
				this.nextSwingTime = Time.fixedTime + 0.4f + 1.2f + Mathf.Sin(this.seed * 13f) * 0.3f;
			}
			float num3 = (Time.fixedTime - this.swingStartTime) / 0.4f;
			if (num3 <= 1f)
			{
				y = num + Mathf.Lerp(-50f, 50f, num3);
			}
		}
		Vector2 serverValue = VectorMath.Vector2Clamp(new Vector2(x, y), playerInput.MinimumStickRaycastOriginAngle, playerInput.MaximumStickRaycastOriginAngle);
		playerInput.StickRaycastOriginAngleInput.ServerValue = serverValue;
		playerInput.LookAngleInput.ServerValue = new Vector2(25f, Mathf.Clamp(num, -90f, 90f));
	}

	// Token: 0x040009B9 RID: 2489
	private const float StickMaximumReach = 2.5f;

	// Token: 0x040009BA RID: 2490
	private const float TargetRefreshIntervalSeconds = 0.5f;

	// Token: 0x040009BB RID: 2491
	private const float SwingRange = 3.5f;

	// Token: 0x040009BC RID: 2492
	private const float SwingDurationSeconds = 0.4f;

	// Token: 0x040009BD RID: 2493
	private const float SwingCooldownSeconds = 1.2f;

	// Token: 0x040009BE RID: 2494
	private const float SwingSweepAngle = 50f;

	// Token: 0x040009C0 RID: 2496
	private BotBrain brain;

	// Token: 0x040009C1 RID: 2497
	private float seed;

	// Token: 0x040009C2 RID: 2498
	private BotContext context;

	// Token: 0x040009C3 RID: 2499
	private float nextTargetRefreshTime;

	// Token: 0x040009C4 RID: 2500
	private float swingStartTime = float.MinValue;

	// Token: 0x040009C5 RID: 2501
	private float nextSwingTime;
}
