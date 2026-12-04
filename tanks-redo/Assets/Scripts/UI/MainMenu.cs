using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void StartButtonClick()
    {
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
