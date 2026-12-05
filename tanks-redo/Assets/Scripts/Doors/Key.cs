using System.Collections.Generic;
using UnityEngine;

public class Key : MonoBehaviour
{
	[SerializeField]
	private string Name; // Name of the key
	[SerializeField]
	private List<Door> Doors = new(); // Doors that this key can open

	private GameManager gameManager;

	void Start()
	{
		UpdateDoors(Door.Status.Closed);
		gameManager = FindAnyObjectByType<GameManager>();
	}

	private void UpdateDoors(Door.Status status)
	{
		foreach (Door door in Doors)
		{
			door.SetStatus(status);
		}
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
		if (collision.CompareTag("Player"))
		{
			// If the player picks the key, open all doors
			UpdateDoors(Door.Status.Open);
			if (gameManager != null)
			{
				gameManager.OpenKey(this);
			}

			Destroy(this.gameObject);
		}
	}

	public string GetName() => Name;
}
