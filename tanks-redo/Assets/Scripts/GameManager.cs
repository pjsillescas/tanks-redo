using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[RequireComponent(typeof(AudioSource))]
public class GameManager : MonoBehaviour
{
	public static event EventHandler<string> OnNotificationSent;
	public static event EventHandler<int> OnScoreChanged;

	[SerializeField]
	private GameData data;
	[SerializeField]
	private GameOverMenu GameOverMenu; // Game over menu UI object
	[SerializeField]
	private Text TextTimer; // Text UI with the time remaining in real time

	private int score;
	private float currentTime;
	private bool canCount = true;

	private AudioSource audio;

	// Start is called before the first frame update
	void Start()
	{
		audio = GetComponent<AudioSource>();
		HideGameOverMenu();

		score = data.GetScore();
		currentTime = data.GetRemainingTime();

		AddScore(0);

		TankController.OnTankDestroyed += OnTankDestroyed;
	}

	private void OnDestroy()
	{
		TankController.OnTankDestroyed -= OnTankDestroyed;
	}

	private void OnTankDestroyed(object sender, TankController tank)
	{
		AddScore(tank.GetScore());

		if (tank.CompareTag("Player"))
		{
			ShowGameOverMenu();
		}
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

		data.SetScore(score);
		data.SetRemainingTime(currentTime);

		SceneManager.LoadScene(newScene);
	}

	public void AddScore(int newScore)
	{
		score += newScore;
		AddNotification("Added " + newScore + " points");
		OnScoreChanged?.Invoke(this, score);
	}

	private void ShowGameOverMenu()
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
