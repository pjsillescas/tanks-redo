using UnityEngine;

public class Goal : MonoBehaviour
{
	[SerializeField]
	private string NextScene;

    private GameManager gameManager;

    // Start is called before the first frame update
    void Start()
    {
        gameManager = FindAnyObjectByType<GameManager>();
    }

	private void OnTriggerEnter2D(Collider2D collision)
	{
        if (collision.CompareTag("Player") && gameManager != null)
        {
            gameManager.Travel(NextScene);
        }
    }
}
