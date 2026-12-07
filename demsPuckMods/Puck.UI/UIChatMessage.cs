using DG.Tweening;
using UnityEngine.UIElements;

public class UIChatMessage
{
	public ChatMessage ChatMessage;

	public VisualElement VisualElement;

	public float ExpiryTime;

	public string Content;

	private Label label;

	private Tween blurTween;

	private double expiresAt;

	private float expiresInTime => (float)(expiresAt - TimeManager.AppTime);

	private bool isExpired => TimeManager.AppTime > expiresAt;

	public UIChatMessage(ChatMessage chatMessage, VisualElement visualElement, float expiryTime = 5f)
	{
		ChatMessage = chatMessage;
		VisualElement = visualElement;
		ExpiryTime = expiryTime;
		expiresAt = TimeManager.AppTime + GetSecondsLeftSinceSent();
		label = VisualElement.Query<Label>();
		Focus();
		StartExpiryTween();
	}

	public void Focus()
	{
		blurTween?.Kill();
		label.EnableInClassList("blurred", enable: false);
	}

	public void Blur()
	{
		if (!isExpired)
		{
			StartExpiryTween();
			return;
		}
		blurTween?.Kill();
		label.EnableInClassList("blurred", enable: true);
	}

	public void Dispose()
	{
		blurTween?.Kill();
	}

	private void StartExpiryTween()
	{
		blurTween?.Kill();
		blurTween = TimeManager.Delay(expiresInTime, delegate
		{
			Blur();
		}, Clock.App);
	}

	private double GetSecondsLeftSinceSent()
	{
		return (ChatMessage.Timestamp + (double)ExpiryTime * 1000.0 - TimeUtils.GetTimestamp()) / 1000.0;
	}
}
