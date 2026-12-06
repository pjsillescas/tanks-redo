using System;
using UnityEngine;
using UnityEngine.UI;

public class TimerWidget : MonoBehaviour
{
	public static event EventHandler OnTimeout;
	
	[SerializeField]
	private Text TextTimer;

	private float currentTime;
	private bool canCount;

	public void SetTime(float time)
	{
		currentTime = time;
	}

	public float GetTime() => currentTime;

	public void EnableCount()
	{
		canCount = true;
	}

	public void DisableCount()
	{
		canCount = false;
	}

	// Start is called once before the first execution of Update after the MonoBehaviour is created
	void Start()
	{
		canCount = true;

	}

	// Update is called once per frame
	void Update()
	{
		if (currentTime <= 0 || !canCount)
		{
			return;
		}

		currentTime -= Time.deltaTime;

		if (TextTimer != null)
		{
			TextTimer.text = Mathf.Ceil(currentTime).ToString();
		}

		if (currentTime <= 0)
		{
			OnTimeout?.Invoke(this, EventArgs.Empty);
		}

	}
}
