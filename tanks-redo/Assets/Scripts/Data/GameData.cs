using UnityEngine;

[CreateAssetMenu(fileName = "GameData", menuName = "Game/GameData")]
public class GameData : ScriptableObject
{
	private float remainingTime;
	private int score;

	public float GetRemainingTime() => remainingTime;
	public void SetRemainingTime(float remainingTime)
	{
		this.remainingTime = remainingTime;
	}

	public int GetScore() => score;
	public void SetScore(int score)
	{
		this.score = score;
	}
}
