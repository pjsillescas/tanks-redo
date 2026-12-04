using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    private PlayerController player; // Player controller

    public Text TextScore; // Text UI to show the score
    public GameObject ScoreWidget; // Widget to show the score
    public Text NotificationText; // Text UI to show notifications
    public GameOverMenu GameOverMenu; // Game over menu UI object
    public bool ResetScore; // Reset score at the beginning of the scene?

    private static int score = 0; // Current Score

    public int MaxTime = 1500; // Total time needed to finish the game
    public Text TextTimer; // Text UI with the time remaining in real time
    public Text TextTimerFormatted; // Text UI with the formatted level time
    private static float levelTime; // Time remaining to complete the game at the beginning of the current level (for restarts)
    private float currentTime; // current time remaining
    private bool canCount = true; // true if the time countdown is enabled

    // Start is called before the first frame update
    void Start()
    {
        if(ResetScore)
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
        if (NotificationText != null)
        {
            NotificationText.text = "";
        }

        AddNotification("");
        if(TextTimerFormatted != null)
		{
            TextTimerFormatted.text = GetFormattedTime();
		}
    }

    private void Awake()
    {
        HideGameOverMenu();
    }

    public void RegisterController(MovementController controller)
	{
        if(controller is PlayerController)
		{
            player = controller as PlayerController;
		}
	}

    public void OpenKey(Key key)
    {
        AddNotification("Open doors with " + key.Name);
    }

    public void AddSpecials(int newSpecials)
	{
        AddNotification("Added " + newSpecials + ((newSpecials > 0) ? " specials" : "special"));
	}

    public void AddNotification(string notification)
	{
        if(NotificationText != null)
		{
            string text = NotificationText.text;
            string[] lines = text.Split(new string[] { "\r\n", "\r", "\n" },StringSplitOptions.None);
            int numLines = lines.Length;
            switch(numLines)
			{
                case 0:
                    NotificationText.text = notification;
                    break;
                case 1:
                    NotificationText.text = lines[0] + "\n" + notification;
                    break;
                default:
                    NotificationText.text = lines[1] + "\n" + notification;
                    break;
			}
		}
	}

    public string GetFormattedTime()
	{
        float timeTaken = MaxTime - (int)levelTime;

        int minutes = (int) Mathf.Floor(timeTaken / 60);
        int seconds = (int)timeTaken % 60;

        string formattedTime = ((minutes == 0) ? "" : minutes + " min ") + seconds + " s";
        return formattedTime;
	}

    public void Travel(string newScene)
    {
        canCount = false;
        player.DisableInput();
        levelTime = currentTime;

        SceneManager.LoadScene(newScene);
    }

    public void AddScore(int newScore)
    {
        score += newScore;
        if (TextScore != null)
        {
            AddNotification("Added " + newScore + " points");
            TextScore.text = score.ToString();
        }

        if(score == 0 && ScoreWidget != null)
		{
            //ScoreWidget.SetActive(false);
            Text[] texts = ScoreWidget.GetComponentsInChildren<Text>();
            int k = 0;
            foreach(Text text in texts)
            {
                if (k == 0)
                {
                    text.text = "Tanks Redo";
                }
                else
				{
                    text.gameObject.SetActive(false);
				}
                k++;
            }
		}
    }

    public void ShowGameOverMenu()
    {
        if (GameOverMenu != null)
        {
            // Disable time counting and player input 
            canCount = false;
            player.DisableInput();
            
            GameOverMenu.SetEnabled(true);
            GetComponent<AudioSource>().Stop();
            GameOverMenu.GetComponent<AudioSource>().Play();
        }
    }
    public void HideGameOverMenu()
    {
        if (GameOverMenu != null)
        {
            GameOverMenu.SetEnabled(false);
            GameOverMenu.GetComponent<AudioSource>().Stop();
            GetComponent<AudioSource>().Play();
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (currentTime > 0 && canCount)
        {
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
}
