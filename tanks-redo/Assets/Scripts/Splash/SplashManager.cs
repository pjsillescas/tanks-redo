using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SplashManager : MonoBehaviour
{
    public int SecondsToShow = 5;
    public string NextScene = "MainMenuScene";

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
