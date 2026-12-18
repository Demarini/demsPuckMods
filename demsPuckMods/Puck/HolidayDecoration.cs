using UnityEngine;

[DisallowMultipleComponent]
public class HolidayDecoration : MonoBehaviour
{
	private readonly EventListener eventListener = new EventListener();

	[SerializeField]
	private Holiday holiday;

	public Holiday Holiday => holiday;

	private void Awake()
	{
		eventListener.Subscribe<HolidayChanged>(OnHolidayChanged);
		ShowFor(GlobalStateManager.Holiday);
	}

	private void OnDestroy()
	{
		eventListener.Dispose();
	}

	private void ShowFor(Holiday shownHoliday)
	{
		base.gameObject.SetActive(shownHoliday == holiday && !ApplicationManager.IsDedicatedGameServer);
	}

	private void OnHolidayChanged(HolidayChanged message)
	{
		ShowFor(message.NewHoliday);
	}
}
