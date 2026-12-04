using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleManager : MonoBehaviour
{
    public string NextScene = "MainMenuScene";

    public float WaitTimeSeconds = 0.5f;
    private float currentWaitingTime = 0;
    private bool canTravel = false;

    // Start is called before the first frame update
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        // Go to the next scene if Enter is pressed (keyboard or numpad)
        if (canTravel)
        {
            if (Input.GetKey(KeyCode.Return) || Input.GetKey(KeyCode.KeypadEnter))
            {
                SceneManager.LoadScene(NextScene);
            }
        }
        else
        {
            currentWaitingTime += Time.deltaTime;
            canTravel = currentWaitingTime > WaitTimeSeconds;
        }
    }
}
