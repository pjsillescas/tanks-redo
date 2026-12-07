using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(AudioSource))]
public class GameManager : MonoBehaviour
{
	public static event EventHandler<string> OnNotificationSent;
	public static event EventHandler<int> OnScoreChanged;

	[SerializeField]
	private GameData data;
	[SerializeField]
	private GameOverMenu GameOverMenu;

	private int score;
	private TimerWidget timer;
	private AudioSource audio;

	// Start is called before the first frame update
	void Start()
	{
		audio = GetComponent<AudioSource>();
		StartGame();

		score = data.GetScore();
		AddScore(0);

		timer = FindAnyObjectByType<TimerWidget>();
		timer.SetTime(data.GetRemainingTime());

		TankController.OnTankDestroyed += OnTankDestroyed;
		TimerWidget.OnTimeout += OnTimeout;
	}

	private void OnDestroy()
	{
		TankController.OnTankDestroyed -= OnTankDestroyed;
		TimerWidget.OnTimeout -= OnTimeout;
	}

	private void OnTimeout(object sender, EventArgs e)
	{
		FinishGame();
	}

	private void OnTankDestroyed(object sender, TankController tank)
	{
		if (tank.CompareTag("Player"))
		{
			FinishGame();
		}
		else
		{
			AddScore(tank.GetScore());
		}
	}

	private List<Key> keychain = new();

	public void AddKey(Key key)
	{
		if (!keychain.Contains(key))
		{
			keychain.Add(key);
		}
	}

	public void OpenDoorIfPossible(Door door)
	{
		var key = keychain.FirstOrDefault(key => key.GetDoors().Contains(door));
		if (key != null)
		{
			door.Open();
			AddNotification("Door open using key " + key.GetName());
		}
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
		data.SetScore(score);
		data.SetRemainingTime(timer.GetTime());

		SceneManager.LoadScene(newScene);
	}

	public void AddScore(int newScore)
	{
		score += newScore;
		AddNotification("Added " + newScore + " points");
		OnScoreChanged?.Invoke(this, score);
	}

	private void FinishGame()
	{
		if (GameOverMenu != null)
		{
			GameOverMenu.SetEnabled(true);
		}

		audio.Stop();
	}

	private void StartGame()
	{
		if (GameOverMenu != null)
		{
			GameOverMenu.SetEnabled(false);
		}

		audio.Play();
	}
}
