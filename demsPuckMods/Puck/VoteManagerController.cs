using System;
using UnityEngine;

// Token: 0x02000159 RID: 345
public class VoteManagerController : MonoBehaviour
{
	// Token: 0x06000A77 RID: 2679 RVA: 0x00031EE9 File Offset: 0x000300E9
	private void Awake()
	{
		this.voteManager = base.GetComponent<VoteManager>();
	}

	// Token: 0x06000A78 RID: 2680 RVA: 0x00002111 File Offset: 0x00000311
	private void Start()
	{
	}

	// Token: 0x06000A79 RID: 2681 RVA: 0x00002111 File Offset: 0x00000311
	private void OnDestroy()
	{
	}

	// Token: 0x0400061C RID: 1564
	private static readonly global::Logger Logger = new global::Logger("VoteManagerController");

	// Token: 0x0400061D RID: 1565
	private VoteManager voteManager;
}
