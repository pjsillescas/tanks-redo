using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameOverMenu : MonoBehaviour
{
    [SerializeField]
    private Button BackToMenuButton;
	[SerializeField]
	private Button RestartButton;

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
        if (this.gameObject != null)
        {
            this.gameObject.SetActive(isEnabled);
        }
    }

    void Start()
    {
        BackToMenuButton.onClick.RemoveAllListeners();
        BackToMenuButton.onClick.AddListener(BackToMenu);
		
        RestartButton.onClick.RemoveAllListeners();
		RestartButton.onClick.AddListener(Restart);
	}
}
