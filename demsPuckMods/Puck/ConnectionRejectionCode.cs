using System;

// Token: 0x020001D7 RID: 471
public enum ConnectionRejectionCode
{
	// Token: 0x040004EC RID: 1260
	Unreachable,
	// Token: 0x040004ED RID: 1261
	ServerFull,
	// Token: 0x040004EE RID: 1262
	KickCooldown,
	// Token: 0x040004EF RID: 1263
	Banned,
	// Token: 0x040004F0 RID: 1264
	NotWhitelisted,
	// Token: 0x040004F1 RID: 1265
	MissingPassword,
	// Token: 0x040004F2 RID: 1266
	InvalidPassword,
	// Token: 0x040004F3 RID: 1267
	MissingMods,
	// Token: 0x040004F4 RID: 1268
	ServerStarting,
	// Token: 0x040004F5 RID: 1269
	Unknown,
	// Token: 0x040004F6 RID: 1270
	ConnectionTimedOut,
	// Token: 0x040004F7 RID: 1271
	ApprovalTimedOut,
	// Token: 0x040004F8 RID: 1272
	SynchronizationTimedOut,
	// Token: 0x040004F9 RID: 1273
	IncompatibleVersion,
	// Token: 0x040004FA RID: 1274
	Cancelled
}
