using UnityEngine;
using UnityEngine.UI;

public class ScoreWidget : MonoBehaviour
{
	[SerializeField]
	private Text TextScore; // Text UI to show the score

	// Start is called once before the first execution of Update after the MonoBehaviour is created
	void Start()
	{
		GameManager.OnScoreChanged += OnScoreChanged;
	}

	private void OnDestroy()
	{
		GameManager.OnScoreChanged -= OnScoreChanged;
	}

	private void OnScoreChanged(object sender, int score)
	{
		TextScore.text = score.ToString();
	}
}
