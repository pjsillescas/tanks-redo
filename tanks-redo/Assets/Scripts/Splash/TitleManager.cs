using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleManager : MonoBehaviour
{
    [SerializeField]
    private string NextScene = "MainMenuScene";

	[SerializeField]
	private float WaitTimeSeconds = 0.5f;
    
    private float currentWaitingTime = 0;
    private bool canTravel = false;

    InputActions inputActions; 

	private void Awake()
	{
        inputActions = new InputActions();
	}

	private void OnEnable()
	{
        inputActions.Enable();
	}

	private void OnDisable()
	{
		inputActions.Disable();
	}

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
            if (inputActions.Player.Enter.WasPressedThisFrame())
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
