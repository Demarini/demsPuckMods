using System;
using TMPro;
using UnityEngine;

public class Scoreboard : MonoBehaviour
{
	private readonly EventListener eventListener = new EventListener();

	[Header("References")]
	[SerializeField]
	private TMP_Text minutesText;

	[SerializeField]
	private TMP_Text secondsText;

	[SerializeField]
	private TMP_Text periodText;

	[SerializeField]
	private TMP_Text blueScoreText;

	[SerializeField]
	private TMP_Text redScoreText;

	private void TurnOn()
	{
		((Component)(object)minutesText).gameObject.SetActive(value: true);
		((Component)(object)secondsText).gameObject.SetActive(value: true);
		((Component)(object)periodText).gameObject.SetActive(value: true);
		((Component)(object)blueScoreText).gameObject.SetActive(value: true);
		((Component)(object)redScoreText).gameObject.SetActive(value: true);
	}

	private void TurnOff()
	{
		((Component)(object)minutesText).gameObject.SetActive(value: false);
		((Component)(object)secondsText).gameObject.SetActive(value: false);
		((Component)(object)periodText).gameObject.SetActive(value: false);
		((Component)(object)blueScoreText).gameObject.SetActive(value: false);
		((Component)(object)redScoreText).gameObject.SetActive(value: false);
	}

	public void SetTick(int tick)
	{
		TimeSpan timeSpan = TimeSpan.FromSeconds(tick);
		minutesText.text = timeSpan.Minutes.ToString("D2");
		secondsText.text = timeSpan.Seconds.ToString("D2");
	}

	private void SetPeriod(int period)
	{
		periodText.text = period.ToString();
	}

	private void SetBlueScore(int score)
	{
		blueScoreText.text = score.ToString();
	}

	private void SetRedScore(int score)
	{
		redScoreText.text = score.ToString();
	}

	private void Awake()
	{
		eventListener.Subscribe<GameStateChanged>(OnGameStateChanged);
	}

	private void Start()
	{
		TurnOff();
	}

	private void OnDestroy()
	{
		eventListener.Dispose();
	}

	private void OnGameStateChanged(GameStateChanged message)
	{
		GameState newGameState = message.NewGameState;
		GamePhase phase = newGameState.Phase;
		if ((uint)(phase - 2) <= 8u)
		{
			TurnOn();
		}
		else
		{
			TurnOff();
		}
		SetTick(newGameState.Tick);
		SetPeriod(newGameState.Period);
		SetBlueScore(newGameState.BlueScore);
		SetRedScore(newGameState.RedScore);
	}
}
