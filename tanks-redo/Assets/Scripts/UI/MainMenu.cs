using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
	private const int MAX_GAME_TIME = 1500;
	
	[SerializeField]
	private GameData data;

	public void StartButtonClick()
	{
		data.SetRemainingTime(MAX_GAME_TIME);
		data.SetScore(0);
		SceneManager.LoadScene("Mission1Scene");
	}

	public void CreditsButtonClick()
	{
		SceneManager.LoadScene("CreditsScene");
	}

	public void QuitButtonClick()
	{
		Application.Quit();
	}

	// Start is called before the first frame update
	void Start()
	{

	}

	// Update is called once per frame
	void Update()
	{

	}
}
