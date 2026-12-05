using System;
using System.Collections.Generic;

// Token: 0x020003C1 RID: 961
public class ReplayBindings
{
	// Token: 0x1700055E RID: 1374
	// (get) Token: 0x060021D1 RID: 8657 RVA: 0x0005BBB5 File Offset: 0x00059DB5
	public List<ReplayPoseBinding> PoseBindings
	{
		get
		{
			return this.poseBindings;
		}
	}

	// Token: 0x1700055F RID: 1375
	// (get) Token: 0x060021D2 RID: 8658 RVA: 0x0005BBBD File Offset: 0x00059DBD
	public List<ReplayPlayerBodyBinding> PlayerBodyBindings
	{
		get
		{
			return this.playerBodyBindings;
		}
	}

	// Token: 0x060021D3 RID: 8659 RVA: 0x0005BBC8 File Offset: 0x00059DC8
	public void AddPose(SynchronizedObject synchronizedObject, ReplayTrack<ReplayPoseSample> track)
	{
		this.poseBindings.Add(new ReplayPoseBinding
		{
			SynchronizedObject = synchronizedObject,
			Track = track
		});
	}

	// Token: 0x060021D4 RID: 8660 RVA: 0x0005BBFC File Offset: 0x00059DFC
	public void AddPlayerBody(PlayerBody playerBody, ReplayTrack<ReplayPlayerBodyStateSample> stateTrack, ReplayTrack<ReplayPlayerInputSample> inputTrack)
	{
		this.playerBodyBindings.Add(new ReplayPlayerBodyBinding
		{
			PlayerBody = playerBody,
			StateTrack = stateTrack,
			InputTrack = inputTrack
		});
	}

	// Token: 0x060021D5 RID: 8661 RVA: 0x0005BC38 File Offset: 0x00059E38
	public void RemovePose(SynchronizedObject synchronizedObject)
	{
		for (int i = 0; i < this.poseBindings.Count; i++)
		{
			if (!(this.poseBindings[i].SynchronizedObject != synchronizedObject))
			{
				this.poseBindings.RemoveAt(i);
				return;
			}
		}
	}

	// Token: 0x060021D6 RID: 8662 RVA: 0x0005BC84 File Offset: 0x00059E84
	public void RemovePlayerBody(PlayerBody playerBody)
	{
		this.RemovePose(playerBody.SynchronizedObject);
		for (int i = 0; i < this.playerBodyBindings.Count; i++)
		{
			if (!(this.playerBodyBindings[i].PlayerBody != playerBody))
			{
				this.playerBodyBindings.RemoveAt(i);
				return;
			}
		}
	}

	// Token: 0x060021D7 RID: 8663 RVA: 0x0005BCD9 File Offset: 0x00059ED9
	public void RemovePlayer(Player player)
	{
		if (player.PlayerBody)
		{
			this.RemovePlayerBody(player.PlayerBody);
		}
		if (player.Stick)
		{
			this.RemovePose(player.Stick.SynchronizedObject);
		}
	}

	// Token: 0x060021D8 RID: 8664 RVA: 0x0005BD12 File Offset: 0x00059F12
	public void Clear()
	{
		this.poseBindings.Clear();
		this.playerBodyBindings.Clear();
	}

	// Token: 0x04000D46 RID: 3398
	private List<ReplayPoseBinding> poseBindings = new List<ReplayPoseBinding>();

	// Token: 0x04000D47 RID: 3399
	private List<ReplayPlayerBodyBinding> playerBodyBindings = new List<ReplayPlayerBodyBinding>();
}
