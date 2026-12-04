using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SplashManager : MonoBehaviour
{
    [SerializeField]
    private int SecondsToShow = 5;
	[SerializeField]
	private string NextScene = "MainMenuScene";

    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(DoSplash());
    }

    private IEnumerator DoSplash()
	{
        yield return new WaitForSeconds(SecondsToShow);

        SceneManager.LoadScene(NextScene);
	}

    // Update is called once per frame
    void Update()
    {
        
    }
}
