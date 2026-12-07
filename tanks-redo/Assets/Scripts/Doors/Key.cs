using System.Collections.Generic;
using UnityEngine;

public class Key : MonoBehaviour
{
	[SerializeField]
	private string Name;
	[SerializeField]
	private List<Door> Doors = new();

	private GameManager gameManager;

	void Start()
	{
		gameManager = FindAnyObjectByType<GameManager>();
	}

	public List<Door> GetDoors() => Doors;

	private void OnTriggerEnter2D(Collider2D collision)
	{
		if (collision.CompareTag("Player"))
		{
			if (gameManager != null)
			{
				gameManager.AddKey(this);
			}

			gameObject.SetActive(false);
		}
	}

	public string GetName() => Name;
}
