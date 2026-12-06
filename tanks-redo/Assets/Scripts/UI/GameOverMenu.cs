using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[RequireComponent(typeof(AudioSource))]
public class GameOverMenu : MonoBehaviour
{
	[SerializeField]
	private Button BackToMenuButton;
	[SerializeField]
	private Button RestartButton;

	private AudioSource audio;

	public void BackToMenu()
	{
		Debug.Log("Back to menu");
		SceneManager.LoadScene("MainMenuScene", LoadSceneMode.Single);
	}

	public void Restart()
	{
		Debug.Log("restart");
		SceneManager.LoadScene(SceneManager.GetActiveScene().name, LoadSceneMode.Single);
	}

	public void SetEnabled(bool isEnabled)
	{
		if (isEnabled)
		{
			gameObject.SetActive(true);
			if (audio != null)
			{
				audio.Play();
			}
		}
		else
		{
			if (audio != null)
			{
				audio.Stop();
			}
			gameObject.SetActive(false);
		}
	}

	void Start()
	{
		audio = GetComponent<AudioSource>();

		BackToMenuButton.onClick.RemoveAllListeners();
		BackToMenuButton.onClick.AddListener(BackToMenu);

		RestartButton.onClick.RemoveAllListeners();
		RestartButton.onClick.AddListener(Restart);
	}
}
