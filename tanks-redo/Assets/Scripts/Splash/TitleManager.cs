using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleManager : MonoBehaviour
{
	[SerializeField]
	private string NextScene = "MainMenuScene";

	[SerializeField]
	private float WaitTimeSeconds = 0.5f;

	private bool canTravel;
	private InputActions inputActions;

	private void Awake()
	{
		canTravel = false;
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

	private void Start()
	{
		StartCoroutine(DelayCoroutine());
	}

	private IEnumerator DelayCoroutine()
	{
		canTravel = false;

		yield return new WaitForSeconds(WaitTimeSeconds);

		canTravel = true;
	}

	// Update is called once per frame
	void Update()
	{
		// Go to the next scene if Enter is pressed (keyboard or numpad)
		if (canTravel && inputActions.Player.Enter.WasPressedThisFrame())
		{
			SceneManager.LoadScene(NextScene);
		}
	}
}
