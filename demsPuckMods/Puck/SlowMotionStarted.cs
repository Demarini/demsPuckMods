using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

// Token: 0x02000244 RID: 580
public readonly struct SlowMotionStarted : IEveryoneEvent, IEquatable<SlowMotionStarted>
{
	// Token: 0x06001238 RID: 4664 RVA: 0x0002AFD3 File Offset: 0x000291D3
	public SlowMotionStarted(float Scale, float RampInSeconds, float HoldSeconds, float RampOutSeconds, float AudioPitchFloor, float CameraFovPunch)
	{
		this.Scale = Scale;
		this.RampInSeconds = RampInSeconds;
		this.HoldSeconds = HoldSeconds;
		this.RampOutSeconds = RampOutSeconds;
		this.AudioPitchFloor = AudioPitchFloor;
		this.CameraFovPunch = CameraFovPunch;
	}

	// Token: 0x17000307 RID: 775
	// (get) Token: 0x06001239 RID: 4665 RVA: 0x0002B002 File Offset: 0x00029202
	// (set) Token: 0x0600123A RID: 4666 RVA: 0x0002B00A File Offset: 0x0002920A
	public float Scale { get; set; }

	// Token: 0x17000308 RID: 776
	// (get) Token: 0x0600123B RID: 4667 RVA: 0x0002B013 File Offset: 0x00029213
	// (set) Token: 0x0600123C RID: 4668 RVA: 0x0002B01B File Offset: 0x0002921B
	public float RampInSeconds { get; set; }

	// Token: 0x17000309 RID: 777
	// (get) Token: 0x0600123D RID: 4669 RVA: 0x0002B024 File Offset: 0x00029224
	// (set) Token: 0x0600123E RID: 4670 RVA: 0x0002B02C File Offset: 0x0002922C
	public float HoldSeconds { get; set; }

	// Token: 0x1700030A RID: 778
	// (get) Token: 0x0600123F RID: 4671 RVA: 0x0002B035 File Offset: 0x00029235
	// (set) Token: 0x06001240 RID: 4672 RVA: 0x0002B03D File Offset: 0x0002923D
	public float RampOutSeconds { get; set; }

	// Token: 0x1700030B RID: 779
	// (get) Token: 0x06001241 RID: 4673 RVA: 0x0002B046 File Offset: 0x00029246
	// (set) Token: 0x06001242 RID: 4674 RVA: 0x0002B04E File Offset: 0x0002924E
	public float AudioPitchFloor { get; set; }

	// Token: 0x1700030C RID: 780
	// (get) Token: 0x06001243 RID: 4675 RVA: 0x0002B057 File Offset: 0x00029257
	// (set) Token: 0x06001244 RID: 4676 RVA: 0x0002B05F File Offset: 0x0002925F
	public float CameraFovPunch { get; set; }

	// Token: 0x06001245 RID: 4677 RVA: 0x0002B068 File Offset: 0x00029268
	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SlowMotionStarted");
		stringBuilder.Append(" { ");
		if (this.PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	// Token: 0x06001246 RID: 4678 RVA: 0x0002B0B4 File Offset: 0x000292B4
	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		builder.Append("Scale = ");
		builder.Append(this.Scale.ToString());
		builder.Append(", RampInSeconds = ");
		builder.Append(this.RampInSeconds.ToString());
		builder.Append(", HoldSeconds = ");
		builder.Append(this.HoldSeconds.ToString());
		builder.Append(", RampOutSeconds = ");
		builder.Append(this.RampOutSeconds.ToString());
		builder.Append(", AudioPitchFloor = ");
		builder.Append(this.AudioPitchFloor.ToString());
		builder.Append(", CameraFovPunch = ");
		builder.Append(this.CameraFovPunch.ToString());
		return true;
	}

	// Token: 0x06001247 RID: 4679 RVA: 0x0002B1AC File Offset: 0x000293AC
	[CompilerGenerated]
	public static bool operator !=(SlowMotionStarted left, SlowMotionStarted right)
	{
		return !(left == right);
	}

	// Token: 0x06001248 RID: 4680 RVA: 0x0002B1B8 File Offset: 0x000293B8
	[CompilerGenerated]
	public static bool operator ==(SlowMotionStarted left, SlowMotionStarted right)
	{
		return left.Equals(right);
	}

	// Token: 0x06001249 RID: 4681 RVA: 0x0002B1C4 File Offset: 0x000293C4
	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((((EqualityComparer<float>.Default.GetHashCode(this.<Scale>k__BackingField) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(this.<RampInSeconds>k__BackingField)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(this.<HoldSeconds>k__BackingField)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(this.<RampOutSeconds>k__BackingField)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(this.<AudioPitchFloor>k__BackingField)) * -1521134295 + EqualityComparer<float>.Default.GetHashCode(this.<CameraFovPunch>k__BackingField);
	}

	// Token: 0x0600124A RID: 4682 RVA: 0x0002B254 File Offset: 0x00029454
	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		return obj is SlowMotionStarted && this.Equals((SlowMotionStarted)obj);
	}

	// Token: 0x0600124B RID: 4683 RVA: 0x0002B26C File Offset: 0x0002946C
	[CompilerGenerated]
	public bool Equals(SlowMotionStarted other)
	{
		return EqualityComparer<float>.Default.Equals(this.<Scale>k__BackingField, other.<Scale>k__BackingField) && EqualityComparer<float>.Default.Equals(this.<RampInSeconds>k__BackingField, other.<RampInSeconds>k__BackingField) && EqualityComparer<float>.Default.Equals(this.<HoldSeconds>k__BackingField, other.<HoldSeconds>k__BackingField) && EqualityComparer<float>.Default.Equals(this.<RampOutSeconds>k__BackingField, other.<RampOutSeconds>k__BackingField) && EqualityComparer<float>.Default.Equals(this.<AudioPitchFloor>k__BackingField, other.<AudioPitchFloor>k__BackingField) && EqualityComparer<float>.Default.Equals(this.<CameraFovPunch>k__BackingField, other.<CameraFovPunch>k__BackingField);
	}

	// Token: 0x0600124C RID: 4684 RVA: 0x0002B309 File Offset: 0x00029509
	[CompilerGenerated]
	public void Deconstruct(out float Scale, out float RampInSeconds, out float HoldSeconds, out float RampOutSeconds, out float AudioPitchFloor, out float CameraFovPunch)
	{
		Scale = this.Scale;
		RampInSeconds = this.RampInSeconds;
		HoldSeconds = this.HoldSeconds;
		RampOutSeconds = this.RampOutSeconds;
		AudioPitchFloor = this.AudioPitchFloor;
		CameraFovPunch = this.CameraFovPunch;
	}
}
