using UnityEngine;
using UnityEngine.UI;

public class GameResultWidget : MonoBehaviour
{
	[SerializeField]
	private GameData data;

	[SerializeField]
	private Text ScoreText;
	[SerializeField]
	private Text TimeText;

	// Start is called once before the first execution of Update after the MonoBehaviour is created
	void Start()
	{
		ScoreText.text = data.GetScore().ToString();

		TimeText.text = FormatTime(1500f - data.GetRemainingTime());
	}

	private string FormatTime(float time)
	{
		int mins = (int)Mathf.Floor(time / 60f);
		int secs = (int)Mathf.Floor(time - mins * 60f);
		return $"{mins} min {secs} s";
	}

	// Update is called once per frame
	void Update()
	{

	}
}
