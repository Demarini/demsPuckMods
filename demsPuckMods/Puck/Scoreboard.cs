using System;
using TMPro;
using UnityEngine;

// Token: 0x0200004E RID: 78
public class Scoreboard : MonoBehaviour
{
	// Token: 0x0600021C RID: 540 RVA: 0x00006C40 File Offset: 0x00004E40
	private void TurnOn()
	{
		this.minutesText.gameObject.SetActive(true);
		this.secondsText.gameObject.SetActive(true);
		this.periodText.gameObject.SetActive(true);
		this.blueScoreText.gameObject.SetActive(true);
		this.redScoreText.gameObject.SetActive(true);
	}

	// Token: 0x0600021D RID: 541 RVA: 0x00006CA4 File Offset: 0x00004EA4
	private void TurnOff()
	{
		this.minutesText.gameObject.SetActive(false);
		this.secondsText.gameObject.SetActive(false);
		this.periodText.gameObject.SetActive(false);
		this.blueScoreText.gameObject.SetActive(false);
		this.redScoreText.gameObject.SetActive(false);
	}

	// Token: 0x0600021E RID: 542 RVA: 0x00006D08 File Offset: 0x00004F08
	public void SetTick(int tick)
	{
		TimeSpan timeSpan = TimeSpan.FromSeconds((double)tick);
		this.minutesText.text = timeSpan.Minutes.ToString("D2");
		this.secondsText.text = timeSpan.Seconds.ToString("D2");
	}

	// Token: 0x0600021F RID: 543 RVA: 0x00006D5B File Offset: 0x00004F5B
	private void SetPeriod(int period)
	{
		this.periodText.text = period.ToString();
	}

	// Token: 0x06000220 RID: 544 RVA: 0x00006D6F File Offset: 0x00004F6F
	private void SetBlueScore(int score)
	{
		this.blueScoreText.text = score.ToString();
	}

	// Token: 0x06000221 RID: 545 RVA: 0x00006D83 File Offset: 0x00004F83
	private void SetRedScore(int score)
	{
		this.redScoreText.text = score.ToString();
	}

	// Token: 0x06000222 RID: 546 RVA: 0x00006D97 File Offset: 0x00004F97
	private void Awake()
	{
		this.eventListener.Subscribe<GameStateChanged>(new Action<GameStateChanged>(this.OnGameStateChanged));
	}

	// Token: 0x06000223 RID: 547 RVA: 0x00006DB0 File Offset: 0x00004FB0
	private void Start()
	{
		this.TurnOff();
	}

	// Token: 0x06000224 RID: 548 RVA: 0x00006DB8 File Offset: 0x00004FB8
	private void OnDestroy()
	{
		this.eventListener.Dispose();
	}

	// Token: 0x06000225 RID: 549 RVA: 0x00006DC8 File Offset: 0x00004FC8
	private void OnGameStateChanged(GameStateChanged message)
	{
		GameState newGameState = message.NewGameState;
		GamePhase phase = newGameState.Phase;
		if (phase - GamePhase.PreGame <= 8)
		{
			this.TurnOn();
		}
		else
		{
			this.TurnOff();
		}
		this.SetTick(newGameState.Tick);
		this.SetPeriod(newGameState.Period);
		this.SetBlueScore(newGameState.BlueScore);
		this.SetRedScore(newGameState.RedScore);
	}

	// Token: 0x04000126 RID: 294
	private readonly EventListener eventListener = new EventListener();

	// Token: 0x04000127 RID: 295
	[Header("References")]
	[SerializeField]
	private TMP_Text minutesText;

	// Token: 0x04000128 RID: 296
	[SerializeField]
	private TMP_Text secondsText;

	// Token: 0x04000129 RID: 297
	[SerializeField]
	private TMP_Text periodText;

	// Token: 0x0400012A RID: 298
	[SerializeField]
	private TMP_Text blueScoreText;

	// Token: 0x0400012B RID: 299
	[SerializeField]
	private TMP_Text redScoreText;
}
