using System;
using Unity.Collections;
using Unity.Netcode;

// Token: 0x020001CC RID: 460
public class ChatMessage : INetworkSerializable, IEquatable<ChatMessage>
{
	// Token: 0x06000DA6 RID: 3494 RVA: 0x0001DEDB File Offset: 0x0001C0DB
	public static ChatMessage CreateSystem(string content)
	{
		return new ChatMessage
		{
			Content = content,
			Timestamp = TimeUtils.GetTimestamp(),
			IsSystem = true
		};
	}

	// Token: 0x06000DA7 RID: 3495 RVA: 0x0001DF00 File Offset: 0x0001C100
	public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
	{
		bool flag = this.SteamID != null;
		serializer.SerializeValue<bool>(ref flag, default(FastBufferWriter.ForPrimitives));
		if (flag)
		{
			FixedString32Bytes valueOrDefault = this.SteamID.GetValueOrDefault();
			serializer.SerializeValue<FixedString32Bytes>(ref valueOrDefault, default(FastBufferWriter.ForFixedStrings));
			this.SteamID = new FixedString32Bytes?(valueOrDefault);
		}
		bool flag2 = this.Username != null;
		serializer.SerializeValue<bool>(ref flag2, default(FastBufferWriter.ForPrimitives));
		if (flag2)
		{
			FixedString32Bytes valueOrDefault2 = this.Username.GetValueOrDefault();
			serializer.SerializeValue<FixedString32Bytes>(ref valueOrDefault2, default(FastBufferWriter.ForFixedStrings));
			this.Username = new FixedString32Bytes?(valueOrDefault2);
		}
		bool flag3 = this.Team != null;
		serializer.SerializeValue<bool>(ref flag3, default(FastBufferWriter.ForPrimitives));
		if (flag3)
		{
			PlayerTeam valueOrDefault3 = this.Team.GetValueOrDefault();
			serializer.SerializeValue<PlayerTeam>(ref valueOrDefault3, default(FastBufferWriter.ForEnums));
			this.Team = new PlayerTeam?(valueOrDefault3);
		}
		serializer.SerializeValue<int>(ref this.Number, default(FastBufferWriter.ForPrimitives));
		serializer.SerializeValue<FixedString512Bytes>(ref this.Content, default(FastBufferWriter.ForFixedStrings));
		serializer.SerializeValue<double>(ref this.Timestamp, default(FastBufferWriter.ForPrimitives));
		serializer.SerializeValue<bool>(ref this.IsQuickChat, default(FastBufferWriter.ForPrimitives));
		serializer.SerializeValue<bool>(ref this.IsTeamChat, default(FastBufferWriter.ForPrimitives));
		serializer.SerializeValue<bool>(ref this.IsSystem, default(FastBufferWriter.ForPrimitives));
	}

	// Token: 0x06000DA8 RID: 3496 RVA: 0x0001E07C File Offset: 0x0001C27C
	public bool Equals(ChatMessage other)
	{
		if (other != null)
		{
			FixedString32Bytes? fixedString32Bytes = this.SteamID;
			FixedString32Bytes? fixedString32Bytes2 = other.SteamID;
			bool flag;
			if (fixedString32Bytes != null != (fixedString32Bytes2 != null))
			{
				flag = false;
			}
			else if (fixedString32Bytes == null)
			{
				flag = true;
			}
			else
			{
				FixedString32Bytes valueOrDefault = fixedString32Bytes.GetValueOrDefault();
				FixedString32Bytes valueOrDefault2 = fixedString32Bytes2.GetValueOrDefault();
				flag = (valueOrDefault == valueOrDefault2);
			}
			if (flag)
			{
				fixedString32Bytes2 = this.Username;
				fixedString32Bytes = other.Username;
				bool flag2;
				if (fixedString32Bytes2 != null != (fixedString32Bytes != null))
				{
					flag2 = false;
				}
				else if (fixedString32Bytes2 == null)
				{
					flag2 = true;
				}
				else
				{
					FixedString32Bytes valueOrDefault3 = fixedString32Bytes2.GetValueOrDefault();
					FixedString32Bytes valueOrDefault4 = fixedString32Bytes.GetValueOrDefault();
					flag2 = (valueOrDefault3 == valueOrDefault4);
				}
				if (flag2 && this.Number == other.Number)
				{
					PlayerTeam? team = this.Team;
					PlayerTeam? team2 = other.Team;
					if ((team.GetValueOrDefault() == team2.GetValueOrDefault() & team != null == (team2 != null)) && this.Content == other.Content && this.Timestamp == other.Timestamp && this.IsQuickChat == other.IsQuickChat && this.IsTeamChat == other.IsTeamChat)
					{
						return this.IsSystem == other.IsSystem;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06000DA9 RID: 3497 RVA: 0x0001E1B8 File Offset: 0x0001C3B8
	public override bool Equals(object obj)
	{
		ChatMessage chatMessage = obj as ChatMessage;
		return chatMessage != null && this.Equals(chatMessage);
	}

	// Token: 0x06000DAA RID: 3498 RVA: 0x0001E1D8 File Offset: 0x0001C3D8
	public override int GetHashCode()
	{
		return HashCode.Combine<FixedString32Bytes?, FixedString32Bytes?, int, PlayerTeam?, FixedString512Bytes, double, bool, int>(this.SteamID, this.Username, this.Number, this.Team, this.Content, this.Timestamp, this.IsQuickChat, HashCode.Combine<bool, bool>(this.IsTeamChat, this.IsSystem));
	}

	// Token: 0x040004AD RID: 1197
	public FixedString32Bytes? SteamID;

	// Token: 0x040004AE RID: 1198
	public FixedString32Bytes? Username;

	// Token: 0x040004AF RID: 1199
	public int Number;

	// Token: 0x040004B0 RID: 1200
	public PlayerTeam? Team;

	// Token: 0x040004B1 RID: 1201
	public FixedString512Bytes Content;

	// Token: 0x040004B2 RID: 1202
	public double Timestamp;

	// Token: 0x040004B3 RID: 1203
	public bool IsQuickChat;

	// Token: 0x040004B4 RID: 1204
	public bool IsTeamChat;

	// Token: 0x040004B5 RID: 1205
	public bool IsSystem;
}
