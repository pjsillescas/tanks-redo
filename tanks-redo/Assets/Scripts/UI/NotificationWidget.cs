using System;
using UnityEngine;
using UnityEngine.UI;

public class NotificationWidget : MonoBehaviour
{
	[SerializeField]
	private Text NotificationText;

	void Start()
	{
		AddNotification("");
		GameManager.OnNotificationSent += OnNotificationSent;
	}

	private void OnDestroy()
	{
		GameManager.OnNotificationSent -= OnNotificationSent;
	}

	private void OnNotificationSent(object sender, string notification)
	{
		AddNotification(notification);
	}

	public void AddNotification(string notification)
	{
		string text = NotificationText.text;
		string[] lines = text.Split(new string[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);
		NotificationText.text = lines.Length switch
		{
			0 => notification,
			1 => lines[0] + "\n" + notification,
			_ => lines[1] + "\n" + notification,
		};
	}
}
