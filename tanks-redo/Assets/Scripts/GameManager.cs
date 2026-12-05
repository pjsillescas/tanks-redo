using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[RequireComponent(typeof(AudioSource))]
public class GameManager : MonoBehaviour
{
	public static event EventHandler<string> OnNotificationSent;
	public static event EventHandler<int> OnScoreChanged;

	private static int score = 0; // Current Score
	private static float levelTime; // Time remaining to complete the game at the beginning of the current level (for restarts)

	[SerializeField]
	private GameOverMenu GameOverMenu; // Game over menu UI object
	[SerializeField]
	private bool ResetScore; // Reset score at the beginning of the scene?

	[SerializeField]
	private int MaxTime = 1500; // Total time needed to finish the game
	[SerializeField]
	private Text TextTimer; // Text UI with the time remaining in real time

	private float currentTime; // current time remaining
	private bool canCount = true; // true if the time countdown is enabled

	private AudioSource audio;

	// Start is called before the first frame update
	void Start()
	{
		audio = GetComponent<AudioSource>();
		HideGameOverMenu();
		
		if (ResetScore)
		{
			score = 0;
			levelTime = MaxTime;
			currentTime = MaxTime;
		}
		else
		{
			currentTime = levelTime;
		}

		AddScore(0);
	}


	public void OpenKey(Key key)
	{
		AddNotification("Open doors with " + key.GetName());
	}

	public void AddSpecials(int newSpecials)
	{
		AddNotification("Added " + newSpecials + ((newSpecials > 0) ? " specials" : "special"));
	}

	private void AddNotification(string notification)
	{
		OnNotificationSent?.Invoke(this, notification);
	}

	public void Travel(string newScene)
	{
		canCount = false;
		levelTime = currentTime;

		SceneManager.LoadScene(newScene);
	}

	public void AddScore(int newScore)
	{
		score += newScore;
		AddNotification("Added " + newScore + " points");
		OnScoreChanged?.Invoke(this, score);
	}

	public void ShowGameOverMenu()
	{
		if (GameOverMenu != null)
		{
			GameOverMenu.SetEnabled(true);
			GameOverMenu.GetComponent<AudioSource>().Play();
		}

		// Disable time counting and player input 
		canCount = false;
		audio.Stop();
	}

	public void HideGameOverMenu()
	{
		if (GameOverMenu != null)
		{
			GameOverMenu.SetEnabled(false);
			GameOverMenu.GetComponent<AudioSource>().Stop();
		}

		audio.Play();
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
			ShowGameOverMenu();
		}
	}
}
