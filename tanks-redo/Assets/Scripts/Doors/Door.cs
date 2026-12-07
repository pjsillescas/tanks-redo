using UnityEngine;

public class Door : MonoBehaviour
{
	public enum Status { Closed, Open };

	[SerializeField]
	private Status DoorStatus; // Current status
	[SerializeField]
	private Sprite ClosedSprite; // Doorframe sprite to show when it's closed
	[SerializeField]
	private Sprite OpenSprite; // Doorframe sprite to show when it's open
	[SerializeField]
	private SpriteRenderer Extreme1; // Doorframe on one side
	[SerializeField]
	private SpriteRenderer Extreme2; // Doorframe on the other side
	[SerializeField]
	private GameObject Door1; // Actual door first part
	[SerializeField]
	private GameObject Door2; // Actual door second part

	// Start is called before the first frame update
	void Start()
	{
		Close();
	}

	public void SetStatus(Status status)
	{
		this.DoorStatus = status;
		bool isClosed = status == Status.Closed;

		// Open/close door
		Door1.SetActive(isClosed);
		Door2.SetActive(isClosed);

		// Set corresponding sprites in the doorframe
		Extreme1.sprite = (isClosed) ? ClosedSprite : OpenSprite;
		Extreme2.sprite = (isClosed) ? ClosedSprite : OpenSprite;
	}

	public void Open()
	{
		SetStatus(Status.Open);
	}

	public void Close()
	{
		SetStatus(Status.Closed);
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
		if (collision.CompareTag("Player") && DoorStatus == Status.Closed)
		{
			FindAnyObjectByType<GameManager>().OpenDoorIfPossible(this);
		}
	}
}
