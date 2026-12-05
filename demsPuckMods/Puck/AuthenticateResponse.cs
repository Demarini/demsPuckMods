using System;
using System.Text.Json.Serialization;

// Token: 0x02000110 RID: 272
public abstract class AuthenticateResponse : EmptyResponse
{
	// Token: 0x170001C0 RID: 448
	// (get) Token: 0x060009A4 RID: 2468 RVA: 0x00015258 File Offset: 0x00013458
	[JsonIgnore]
	public bool IsGameOutdated
	{
		get
		{
			if (base.IsRefused)
			{
				BaseErrorResponseData errorData = base.errorData;
				return ((errorData != null) ? errorData.message : null) == "Game outdated";
			}
			return false;
		}
	}
}
