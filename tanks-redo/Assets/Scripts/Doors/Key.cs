using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Key : MonoBehaviour
{
    public string Name; // Name of the key
    public List<Door> Doors = new List<Door>(); // Doors that this key can open

    private GameManager gameManager;

    // Start is called before the first frame update
    void Start()
    {
        updateDoors(Door.Status.Closed);
        gameManager = FindObjectOfType<GameManager>();
    }

    private void updateDoors(Door.Status status)
    {
        foreach (Door door in Doors)
        {
            door.SetStatus(status);
        }
    }

    // Update is called once per frame
    void Update()
    {

    }

	private void OnTriggerEnter2D(Collider2D collision)
	{
        if (collision.gameObject.tag == "Player")
        {
            // If the player picks the key, open all doors
            updateDoors(Door.Status.Open);
            if (gameManager != null)
            {
                gameManager.OpenKey(this);
            }
            Destroy(this.gameObject);
        }
    }
}
