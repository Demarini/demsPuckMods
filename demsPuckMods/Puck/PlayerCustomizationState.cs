using System;
using Unity.Netcode;

// Token: 0x02000316 RID: 790
public struct PlayerCustomizationState : INetworkSerializable, IEquatable<PlayerCustomizationState>
{
	// Token: 0x06001A69 RID: 6761 RVA: 0x000451A8 File Offset: 0x000433A8
	public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
	{
		if (serializer.IsReader)
		{
			FastBufferReader fastBufferReader = serializer.GetFastBufferReader();
			fastBufferReader.ReadValueSafe<int>(out this.FlagID, default(FastBufferWriter.ForPrimitives));
			fastBufferReader.ReadValueSafe<int>(out this.HeadgearIDBlueAttacker, default(FastBufferWriter.ForPrimitives));
			fastBufferReader.ReadValueSafe<int>(out this.HeadgearIDRedAttacker, default(FastBufferWriter.ForPrimitives));
			fastBufferReader.ReadValueSafe<int>(out this.HeadgearIDBlueGoalie, default(FastBufferWriter.ForPrimitives));
			fastBufferReader.ReadValueSafe<int>(out this.HeadgearIDRedGoalie, default(FastBufferWriter.ForPrimitives));
			fastBufferReader.ReadValueSafe<int>(out this.MustacheID, default(FastBufferWriter.ForPrimitives));
			fastBufferReader.ReadValueSafe<int>(out this.BeardID, default(FastBufferWriter.ForPrimitives));
			fastBufferReader.ReadValueSafe<int>(out this.JerseyIDBlueAttacker, default(FastBufferWriter.ForPrimitives));
			fastBufferReader.ReadValueSafe<int>(out this.JerseyIDRedAttacker, default(FastBufferWriter.ForPrimitives));
			fastBufferReader.ReadValueSafe<int>(out this.JerseyIDBlueGoalie, default(FastBufferWriter.ForPrimitives));
			fastBufferReader.ReadValueSafe<int>(out this.JerseyIDRedGoalie, default(FastBufferWriter.ForPrimitives));
			fastBufferReader.ReadValueSafe<int>(out this.StickSkinIDBlueAttacker, default(FastBufferWriter.ForPrimitives));
			fastBufferReader.ReadValueSafe<int>(out this.StickSkinIDRedAttacker, default(FastBufferWriter.ForPrimitives));
			fastBufferReader.ReadValueSafe<int>(out this.StickSkinIDBlueGoalie, default(FastBufferWriter.ForPrimitives));
			fastBufferReader.ReadValueSafe<int>(out this.StickSkinIDRedGoalie, default(FastBufferWriter.ForPrimitives));
			fastBufferReader.ReadValueSafe<int>(out this.StickShaftTapeIDBlueAttacker, default(FastBufferWriter.ForPrimitives));
			fastBufferReader.ReadValueSafe<int>(out this.StickShaftTapeIDRedAttacker, default(FastBufferWriter.ForPrimitives));
			fastBufferReader.ReadValueSafe<int>(out this.StickShaftTapeIDBlueGoalie, default(FastBufferWriter.ForPrimitives));
			fastBufferReader.ReadValueSafe<int>(out this.StickShaftTapeIDRedGoalie, default(FastBufferWriter.ForPrimitives));
			fastBufferReader.ReadValueSafe<int>(out this.StickBladeTapeIDBlueAttacker, default(FastBufferWriter.ForPrimitives));
			fastBufferReader.ReadValueSafe<int>(out this.StickBladeTapeIDRedAttacker, default(FastBufferWriter.ForPrimitives));
			fastBufferReader.ReadValueSafe<int>(out this.StickBladeTapeIDBlueGoalie, default(FastBufferWriter.ForPrimitives));
			fastBufferReader.ReadValueSafe<int>(out this.StickBladeTapeIDRedGoalie, default(FastBufferWriter.ForPrimitives));
			return;
		}
		FastBufferWriter fastBufferWriter = serializer.GetFastBufferWriter();
		fastBufferWriter.WriteValueSafe<int>(this.FlagID, default(FastBufferWriter.ForPrimitives));
		fastBufferWriter.WriteValueSafe<int>(this.HeadgearIDBlueAttacker, default(FastBufferWriter.ForPrimitives));
		fastBufferWriter.WriteValueSafe<int>(this.HeadgearIDRedAttacker, default(FastBufferWriter.ForPrimitives));
		fastBufferWriter.WriteValueSafe<int>(this.HeadgearIDBlueGoalie, default(FastBufferWriter.ForPrimitives));
		fastBufferWriter.WriteValueSafe<int>(this.HeadgearIDRedGoalie, default(FastBufferWriter.ForPrimitives));
		fastBufferWriter.WriteValueSafe<int>(this.MustacheID, default(FastBufferWriter.ForPrimitives));
		fastBufferWriter.WriteValueSafe<int>(this.BeardID, default(FastBufferWriter.ForPrimitives));
		fastBufferWriter.WriteValueSafe<int>(this.JerseyIDBlueAttacker, default(FastBufferWriter.ForPrimitives));
		fastBufferWriter.WriteValueSafe<int>(this.JerseyIDRedAttacker, default(FastBufferWriter.ForPrimitives));
		fastBufferWriter.WriteValueSafe<int>(this.JerseyIDBlueGoalie, default(FastBufferWriter.ForPrimitives));
		fastBufferWriter.WriteValueSafe<int>(this.JerseyIDRedGoalie, default(FastBufferWriter.ForPrimitives));
		fastBufferWriter.WriteValueSafe<int>(this.StickSkinIDBlueAttacker, default(FastBufferWriter.ForPrimitives));
		fastBufferWriter.WriteValueSafe<int>(this.StickSkinIDRedAttacker, default(FastBufferWriter.ForPrimitives));
		fastBufferWriter.WriteValueSafe<int>(this.StickSkinIDBlueGoalie, default(FastBufferWriter.ForPrimitives));
		fastBufferWriter.WriteValueSafe<int>(this.StickSkinIDRedGoalie, default(FastBufferWriter.ForPrimitives));
		fastBufferWriter.WriteValueSafe<int>(this.StickShaftTapeIDBlueAttacker, default(FastBufferWriter.ForPrimitives));
		fastBufferWriter.WriteValueSafe<int>(this.StickShaftTapeIDRedAttacker, default(FastBufferWriter.ForPrimitives));
		fastBufferWriter.WriteValueSafe<int>(this.StickShaftTapeIDBlueGoalie, default(FastBufferWriter.ForPrimitives));
		fastBufferWriter.WriteValueSafe<int>(this.StickShaftTapeIDRedGoalie, default(FastBufferWriter.ForPrimitives));
		fastBufferWriter.WriteValueSafe<int>(this.StickBladeTapeIDBlueAttacker, default(FastBufferWriter.ForPrimitives));
		fastBufferWriter.WriteValueSafe<int>(this.StickBladeTapeIDRedAttacker, default(FastBufferWriter.ForPrimitives));
		fastBufferWriter.WriteValueSafe<int>(this.StickBladeTapeIDBlueGoalie, default(FastBufferWriter.ForPrimitives));
		fastBufferWriter.WriteValueSafe<int>(this.StickBladeTapeIDRedGoalie, default(FastBufferWriter.ForPrimitives));
	}

	// Token: 0x06001A6A RID: 6762 RVA: 0x000455C8 File Offset: 0x000437C8
	public PlayerLoadout GetLoadout(PlayerTeam team, PlayerRole role)
	{
		bool flag = role == PlayerRole.Attacker;
		if (team != PlayerTeam.Blue)
		{
			if (team != PlayerTeam.Red)
			{
				return default(PlayerLoadout);
			}
			if (!flag)
			{
				return new PlayerLoadout(this.HeadgearIDRedGoalie, this.JerseyIDRedGoalie, this.StickSkinIDRedGoalie, this.StickShaftTapeIDRedGoalie, this.StickBladeTapeIDRedGoalie);
			}
			return new PlayerLoadout(this.HeadgearIDRedAttacker, this.JerseyIDRedAttacker, this.StickSkinIDRedAttacker, this.StickShaftTapeIDRedAttacker, this.StickBladeTapeIDRedAttacker);
		}
		else
		{
			if (!flag)
			{
				return new PlayerLoadout(this.HeadgearIDBlueGoalie, this.JerseyIDBlueGoalie, this.StickSkinIDBlueGoalie, this.StickShaftTapeIDBlueGoalie, this.StickBladeTapeIDBlueGoalie);
			}
			return new PlayerLoadout(this.HeadgearIDBlueAttacker, this.JerseyIDBlueAttacker, this.StickSkinIDBlueAttacker, this.StickShaftTapeIDBlueAttacker, this.StickBladeTapeIDBlueAttacker);
		}
	}

	// Token: 0x06001A6B RID: 6763 RVA: 0x00045688 File Offset: 0x00043888
	public bool Equals(PlayerCustomizationState other)
	{
		return this.FlagID == other.FlagID && this.HeadgearIDBlueAttacker == other.HeadgearIDBlueAttacker && this.HeadgearIDRedAttacker == other.HeadgearIDRedAttacker && this.HeadgearIDBlueGoalie == other.HeadgearIDBlueGoalie && this.HeadgearIDRedGoalie == other.HeadgearIDRedGoalie && this.MustacheID == other.MustacheID && this.BeardID == other.BeardID && this.JerseyIDBlueAttacker == other.JerseyIDBlueAttacker && this.JerseyIDRedAttacker == other.JerseyIDRedAttacker && this.JerseyIDBlueGoalie == other.JerseyIDBlueGoalie && this.JerseyIDRedGoalie == other.JerseyIDRedGoalie && this.StickSkinIDBlueAttacker == other.StickSkinIDBlueAttacker && this.StickSkinIDRedAttacker == other.StickSkinIDRedAttacker && this.StickSkinIDBlueGoalie == other.StickSkinIDBlueGoalie && this.StickSkinIDRedGoalie == other.StickSkinIDRedGoalie && this.StickShaftTapeIDBlueAttacker == other.StickShaftTapeIDBlueAttacker && this.StickShaftTapeIDRedAttacker == other.StickShaftTapeIDRedAttacker && this.StickShaftTapeIDBlueGoalie == other.StickShaftTapeIDBlueGoalie && this.StickShaftTapeIDRedGoalie == other.StickShaftTapeIDRedGoalie && this.StickBladeTapeIDBlueAttacker == other.StickBladeTapeIDBlueAttacker && this.StickBladeTapeIDRedAttacker == other.StickBladeTapeIDRedAttacker && this.StickBladeTapeIDBlueGoalie == other.StickBladeTapeIDBlueGoalie && this.StickBladeTapeIDRedGoalie == other.StickBladeTapeIDRedGoalie;
	}

	// Token: 0x06001A6C RID: 6764 RVA: 0x00045800 File Offset: 0x00043A00
	public override string ToString()
	{
		return string.Format("FlagID: {0}, HeadgearIDs: [{1}, {2}, {3}, {4}], MustacheID: {5}, BeardID: {6}, JerseyIDs: [{7}, {8}, {9}, {10}], StickSkinIDs: [{11}, {12}, {13}, {14}], StickShaftTapeIDs: [{15}, {16}, {17}, {18}], StickBladeTapeIDs: [{19}, {20}, {21}, {22}]", new object[]
		{
			this.FlagID,
			this.HeadgearIDBlueAttacker,
			this.HeadgearIDRedAttacker,
			this.HeadgearIDBlueGoalie,
			this.HeadgearIDRedGoalie,
			this.MustacheID,
			this.BeardID,
			this.JerseyIDBlueAttacker,
			this.JerseyIDRedAttacker,
			this.JerseyIDBlueGoalie,
			this.JerseyIDRedGoalie,
			this.StickSkinIDBlueAttacker,
			this.StickSkinIDRedAttacker,
			this.StickSkinIDBlueGoalie,
			this.StickSkinIDRedGoalie,
			this.StickShaftTapeIDBlueAttacker,
			this.StickShaftTapeIDRedAttacker,
			this.StickShaftTapeIDBlueGoalie,
			this.StickShaftTapeIDRedGoalie,
			this.StickBladeTapeIDBlueAttacker,
			this.StickBladeTapeIDRedAttacker,
			this.StickBladeTapeIDBlueGoalie,
			this.StickBladeTapeIDRedGoalie
		});
	}

	// Token: 0x04000A38 RID: 2616
	public int FlagID;

	// Token: 0x04000A39 RID: 2617
	public int HeadgearIDBlueAttacker;

	// Token: 0x04000A3A RID: 2618
	public int HeadgearIDRedAttacker;

	// Token: 0x04000A3B RID: 2619
	public int HeadgearIDBlueGoalie;

	// Token: 0x04000A3C RID: 2620
	public int HeadgearIDRedGoalie;

	// Token: 0x04000A3D RID: 2621
	public int MustacheID;

	// Token: 0x04000A3E RID: 2622
	public int BeardID;

	// Token: 0x04000A3F RID: 2623
	public int JerseyIDBlueAttacker;

	// Token: 0x04000A40 RID: 2624
	public int JerseyIDRedAttacker;

	// Token: 0x04000A41 RID: 2625
	public int JerseyIDBlueGoalie;

	// Token: 0x04000A42 RID: 2626
	public int JerseyIDRedGoalie;

	// Token: 0x04000A43 RID: 2627
	public int StickSkinIDBlueAttacker;

	// Token: 0x04000A44 RID: 2628
	public int StickSkinIDRedAttacker;

	// Token: 0x04000A45 RID: 2629
	public int StickSkinIDBlueGoalie;

	// Token: 0x04000A46 RID: 2630
	public int StickSkinIDRedGoalie;

	// Token: 0x04000A47 RID: 2631
	public int StickShaftTapeIDBlueAttacker;

	// Token: 0x04000A48 RID: 2632
	public int StickShaftTapeIDRedAttacker;

	// Token: 0x04000A49 RID: 2633
	public int StickShaftTapeIDBlueGoalie;

	// Token: 0x04000A4A RID: 2634
	public int StickShaftTapeIDRedGoalie;

	// Token: 0x04000A4B RID: 2635
	public int StickBladeTapeIDBlueAttacker;

	// Token: 0x04000A4C RID: 2636
	public int StickBladeTapeIDRedAttacker;

	// Token: 0x04000A4D RID: 2637
	public int StickBladeTapeIDBlueGoalie;

	// Token: 0x04000A4E RID: 2638
	public int StickBladeTapeIDRedGoalie;
}
